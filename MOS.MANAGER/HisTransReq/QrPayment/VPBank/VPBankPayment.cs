using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using MOS.BankHub.VPBank;
using System.Linq;
using System.Text;
using MOS.MANAGER.HisGender;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.Exam.Register.Dkk;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.UTILITY;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.QrPayment;
namespace MOS.MANAGER.HisTransReq.QrPayment.VPBank
{
    class VPBankPayment : BusinessBase
    {
        public VPBankPayment()
            : base()
        {

        }

        public VPBankPayment(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Nhan thong bao ket qua thanh toan tu VPBank (tai lieu v1.7 muc 2.5):
        /// - Header X-API-Key (neu co cau hinh MOS.MANAGER.VPBank.NotiApiKey), x-jws-signature
        /// - Body {"data": ma hoa}. Verify chu ky bang public key VPBank, giai ma bang private key benh vien
        /// - Response 200: ma hoa bang public key VPBank, ky bang private key benh vien. Khac 2xx: khong ma hoa
        /// </summary>
        internal QrPaymentVPBankNotiHttpResultTDO Receive(string rawBody, string signature, string apiKey)
        {
            QrPaymentVPBankTDO data = null;
            try
            {
                if (!BankUtil.IsVPBankCryptoConfigured())
                {
                    LogSystem.Error("Thieu cau hinh MOS.MANAGER.VPBank.PartnerPrivateKeyPath/PublicKeyPath");
                    return PlainResult(HttpStatusCode.InternalServerError, "INTERNAL_CRYPTO_ERROR", "Internal crypto error");
                }

                if (!String.IsNullOrWhiteSpace(BankUtil.VPBankNotiApiKey) && !FixedTimeEquals(BankUtil.VPBankNotiApiKey, apiKey))
                {
                    LogSystem.Error("VPBank noti: X-API-Key khong hop le");
                    return PlainResult(HttpStatusCode.Unauthorized, "UNAUTHORIZED", "Invalid API key");
                }

                if (String.IsNullOrWhiteSpace(signature))
                {
                    LogSystem.Error("VPBank noti: thieu header X-JWS-Signature");
                    return PlainResult(HttpStatusCode.Unauthorized, "MISSING_SIGNATURE", "Missing X-JWS-Signature header");
                }

                try
                {
                    VPBankCrypto.GetWireBytes(rawBody);
                }
                catch (Exception ex)
                {
                    LogSystem.Error("VPBank noti: body khong dung dinh dang {\"data\": ...}. " + ex.Message);
                    return PlainResult(HttpStatusCode.BadRequest, "INVALID_PAYLOAD", "Invalid payload");
                }

                string plainText = null;
                try
                {
                    plainText = VPBankCrypto.VerifyAndDecrypt(rawBody, signature, BankUtil.VPBankPublicKeyPath, BankUtil.VPBankPartnerPrivateKeyPath);
                }
                catch (System.Security.SecurityException ex)
                {
                    LogSystem.Error("VPBank noti: " + ex.Message);
                    return PlainResult(HttpStatusCode.Unauthorized, "INVALID_SIGNATURE", "Signature verification failed");
                }
                catch (Exception ex)
                {
                    LogSystem.Error("VPBank noti: giai ma du lieu that bai");
                    LogSystem.Error(ex);
                    return PlainResult(HttpStatusCode.BadRequest, "DECRYPTION_FAILED", "Decryption failed");
                }
                LogSystem.Info("VPBank noti plaintext: " + plainText);

                try
                {
                    //Khong validate cung cac truong la (forward compatibility)
                    data = Newtonsoft.Json.JsonConvert.DeserializeObject<QrPaymentVPBankTDO>(plainText);
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                }
                if (data == null)
                {
                    return PlainResult(HttpStatusCode.BadRequest, "INVALID_PAYLOAD", "Invalid payload");
                }

                QrPaymentVPBankResultTDO resultData = this.Run(data);
                string responsePlain = Newtonsoft.Json.JsonConvert.SerializeObject(resultData);
                string responseSignature = null;
                string responseBody = VPBankCrypto.EncryptAndSign(responsePlain, BankUtil.VPBankPublicKeyPath, BankUtil.VPBankPartnerPrivateKeyPath, out responseSignature);

                QrPaymentVPBankNotiHttpResultTDO result = new QrPaymentVPBankNotiHttpResultTDO();
                result.HttpStatus = (int)HttpStatusCode.OK;
                result.Body = responseBody;
                result.Signature = responseSignature;
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return PlainResult(HttpStatusCode.InternalServerError, "INTERNAL_ERROR", "Internal server error");
            }
        }

        //So sanh khong phu thuoc vi tri ky tu sai dau tien (tranh do key qua thoi gian phan hoi)
        private static bool FixedTimeEquals(string expected, string actual)
        {
            if (actual == null) return false;
            byte[] a = Encoding.UTF8.GetBytes(expected);
            byte[] b = Encoding.UTF8.GetBytes(actual);
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ (i < b.Length ? b[i] : 0);
            }
            return diff == 0;
        }

        //Response loi khong ma hoa, dinh dang theo VPBank Crypto Integration Guide muc 6.2.3/7
        private QrPaymentVPBankNotiHttpResultTDO PlainResult(HttpStatusCode status, string error, string message)
        {
            QrPaymentVPBankNotiHttpResultTDO result = new QrPaymentVPBankNotiHttpResultTDO();
            result.HttpStatus = (int)status;
            result.Body = Newtonsoft.Json.JsonConvert.SerializeObject(new { error = error, message = message });
            return result;
        }

        internal QrPaymentVPBankResultTDO Run(QrPaymentVPBankTDO data)
        {
            QrPaymentVPBankResultTDO result = new QrPaymentVPBankResultTDO();
            try
            {
                bool valid = true;
                VPBankPaymentCheck check = new VPBankPaymentCheck(param);
                BillCheck billChecker = new BillCheck(param);
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                HIS_TRANS_REQ raw = null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("QrPaymentVPBankTDO: ", data));

                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(data, ref result);
                //valid = valid && check.VerifyConfig(ref result);
                valid = valid && check.VerifyTransReq(data, ref raw, ref result);
                if (valid)
                {
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            return result;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return result;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    if (raw.TREATMENT_ID.HasValue && !billChecker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                    {
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich TreatmentFee");
                        return result;
                    }
                    decimal? amount = decimal.Parse(data.amount, NumberStyles.Number, CultureInfo.InvariantCulture);
                    List<HIS_TRANSACTION> transactions = null;
                    bool checkTransaction = true;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                    {
                        checkTransaction = billChecker.VerifyTransaction(raw.ID, ref transactions, amount);
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_ACTIVE != Constant.IS_TRUE && (!treatmentFee.IS_LOCK_HEIN.HasValue || treatmentFee.IS_LOCK_HEIN.Value != Constant.IS_TRUE))
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        string mess = MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh, param.LanguageCode);
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (amount != raw.AMOUNT)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã billId = {0} có số tiền thanh toán không khớp. Bank_Amount: {1}, HIS_TRANS_REQ.AMOUNT: {2}", data.billNumber, data.amount, raw.AMOUNT));
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Join(", ", param.Messages));
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                        return result;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }

                        if (check.CheckSeseTransReq(data, hisSeseTransReq, ref result))
                        {
                            V_HIS_TREATMENT_FEE_1 hisTreatmentFee = null;
                            if (raw.TREATMENT_ID.HasValue)
                            {
                                hisTreatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                            }
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (check.CheckAmount(data, hisTreatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq, ref result))
                            {
                                string tranDateNow = Inventec.Common.DateTime.Get.Now().ToString();
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, data.ourReference, tranDateNow))
                                {
                                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.VALIDATION_ERROR.ToCodeString(), VPBTransactionStatus.VALIDATION_ERROR.ToDescriptionString(), data.ourReference);
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                    Inventec.Common.Logging.LogSystem.Error("Tạo Giao dịch thất bại");
                                    //throw new Exception("Tạo Giao dịch thất bại");
                                }
                                else
                                {
                                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.SUCCESSFUL.ToCodeString(), VPBTransactionStatus.SUCCESSFUL.ToDescriptionString(), data.ourReference);
                                    try
                                    {
                                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                                        raw.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                                    }
                                    catch (Exception ex)
                                    {
                                        Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                                        Inventec.Common.Logging.LogSystem.Error(ex);
                                    }
                                }
                            }
                            else
                            {
                                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.INVALID_AMOUNT.ToCodeString(), VPBTransactionStatus.INVALID_AMOUNT.ToDescriptionString(), data.ourReference);
                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            }
                        }
                        else
                        {
                            result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.PAID.ToCodeString(), VPBTransactionStatus.PAID.ToDescriptionString(), data.ourReference);
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã billId = {0} đã được thanh toán ", data.billNumber));
                        }
                    }
                    raw.BANK = BankUtil.BANK_VPBank_STR;
                    raw.BANK_TRANS_CODE = data.ourReference;
                    if (!DAOWorker.HisTransReqDAO.Update(raw))
                    {
                        result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), data.ourReference);
                        throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("data", data));
                    }
                }
                //valid = false: giu nguyen ma loi da gan o cac buoc kiem tra (finally xu ly truong hop chua co ket qua)
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.EXCEPTION.ToCodeString(), VPBTransactionStatus.EXCEPTION.ToDescriptionString(), data.ourReference);
                return result;
            }
            finally
            {
                if (!IsNotNull(result) || String.IsNullOrWhiteSpace(result.status))
                {
                    result = new QrPaymentVPBankResultTDO(VPBTransactionStatus.TIMEOUT.ToCodeString(), VPBTransactionStatus.TIMEOUT.ToDescriptionString(), data.ourReference);
                }
                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", result));
            }
            return result;

        }
    }
}
