using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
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
namespace MOS.MANAGER.Vietinbank.NotifyBill
{
    class VietinbankNotifyBill : BusinessBase
    {
        public VietinbankNotifyBill()
            : base()
        {

        }

        public VietinbankNotifyBill(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Khoa theo ma yeu cau thanh toan (chia 256 ngan): ngan hang goi trung cung luc va tien trinh bu giao dich
        /// (HisTransReqBankRecover) chay tren cung 1 MOS khong xu ly song song cung 1 yeu cau => khong tao 2 giao dich.
        /// </summary>
        private static readonly object[] TRANS_REQ_LOCKS = InitTransReqLocks(256);

        private static object[] InitTransReqLocks(int size)
        {
            object[] locks = new object[size];
            for (int i = 0; i < size; i++)
            {
                locks[i] = new object();
            }
            return locks;
        }

        private static object GetTransReqLock(VietinbankV1NotifyBillTDO data)
        {
            string key = (data != null && data.custCode != null) ? data.custCode : "";
            if (key.Length > 12)
            {
                key = key.Substring(key.Length - 12);
            }
            return TRANS_REQ_LOCKS[(key.GetHashCode() & 0x7fffffff) % TRANS_REQ_LOCKS.Length];
        }

        internal VietinbankV1NotifyBillResultTDO Run(VietinbankV1NotifyBillTDO data)
        {
            lock (GetTransReqLock(data))
            {
                return this.ProcessNotify(data);
            }
        }

        private VietinbankV1NotifyBillResultTDO ProcessNotify(VietinbankV1NotifyBillTDO data)
        {
            VietinbankV1NotifyBillResultTDO result = null;
            HIS_TRANS_REQ raw = null;
            bool isVerified = false;
            try
            {
                bool valid = true;
                VietinbankNotifyBillCheck check = new VietinbankNotifyBillCheck(param);
                BillCheck billChecker = new BillCheck(param);
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                //Loi he thong/cau hinh (khong phai loi nghiep vu): khong chot "That bai", giu trang thai "Yeu cau"
                //va luu callback co chu ky de ngan hang goi lai hoac tien trinh bu tu ghi nhan khi he thong on dinh
                string pendingMessage = null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));

                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(data, ref result);
                valid = valid && check.VerifyConfig(ref result);
                valid = valid && check.VerifySignature(data, ref result);
                valid = valid && check.VerifyTransReq(data, ref raw, ref result);
                if (valid)
                {
                    isVerified = true;
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            result = this.MakeDataResult(data, BankUtil.Fail, "Khong xac dinh duoc phong tao yeu cau thanh toan");
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            this.SavePendingBankData(raw, data, "Khong xac dinh duoc phong tao yeu cau thanh toan (REQUEST_ROOM_ID: " + raw.REQUEST_ROOM_ID + ")");
                            return result;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            result = this.MakeDataResult(data, BankUtil.Fail, "Phong tao yeu cau thanh toan chua thiet lap thong tin phong thu ngan");
                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            this.SavePendingBankData(raw, data, String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return result;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        result = this.MakeDataResult(data, BankUtil.Fail, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode));
                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    if (raw.TREATMENT_ID.HasValue && !billChecker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                    {
                        result = this.MakeDataResult(data, BankUtil.Fail, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode));
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich TreatmentFee");
                        this.SavePendingBankData(raw, data, "Khong lay duoc thong tin vien phi cua ho so (TREATMENT_ID: " + raw.TREATMENT_ID + ")");
                        return result;
                    }
                    decimal? amount = decimal.Parse(data.amount);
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
                        result = this.MakeDataResult(data, BankUtil.Fail, string.Format(mess, treatmentFee.TREATMENT_CODE));
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (amount != raw.AMOUNT)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        result = this.MakeDataResult(data, BankUtil.Fail, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode));
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã tranId = {0} có số tiền thanh toán không khớp. Bank_Amount: {1}, HIS_TRANS_REQ.AMOUNT: {2}", data.transId, data.amount, raw.AMOUNT));
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Join(", ", param.Messages));
                        result = this.MakeDataResult(data, BankUtil.Fail, string.Join(", ", param.Messages));
                        return result;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }

                        if (check.CheckSeseTransReq(hisSeseTransReq))
                        {
                            V_HIS_TREATMENT_FEE_1 hisTreatmentFee = null;
                            if (raw.TREATMENT_ID.HasValue)
                            {
                                hisTreatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                            }
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (check.CheckAmount(hisTreatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                            {
                                string tranDateNow = Inventec.Common.DateTime.Get.Now().ToString();
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, data.transId, tranDateNow))
                                {
                                    result = this.MakeDataResult(data, BankUtil.Fail, "Tao giao dich that bai");
                                    //Truoc day chot ID__FAILED => cac lan ngan hang goi lai deu bi chan "Giao dich da that bai/bi huy"
                                    //(su co QR Da lieu TW 07/11/2026: 64 giao dich mat vi thieu cau hinh so thu trong RAM).
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
                                    pendingMessage = "Tao giao dich that bai (loi he thong/cau hinh), cho ngan hang goi lai hoac tien trinh bu"
                                        + (param.Messages != null && param.Messages.Count > 0 ? ": " + string.Join("; ", param.Messages) : "");
                                    Inventec.Common.Logging.LogSystem.Error("Tạo Giao dịch thất bại. Giữ trạng thái Yêu cầu và lưu dữ liệu ngân hàng để xử lý lại. TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE + ", transId: " + data.transId);
                                    //throw new Exception("Tạo Giao dịch thất bại");
                                }
                                else
                                {
                                    result = new VietinbankV1NotifyBillResultTDO(BankUtil.Success, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DatHangThanhCong, param.LanguageCode));
                                    result = this.MakeDataResult(data, BankUtil.Success, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DatHangThanhCong, param.LanguageCode));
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
                                result = this.MakeDataResult(data, BankUtil.Fail, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransaction_SoTienKhongHopLe, param.LanguageCode));
                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            }
                        }
                        else
                        {
                            result = this.MakeDataResult(data, BankUtil.Fail, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaDuocThanhToanTruocDo, param.LanguageCode));
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã transId = {0} đã được thanh toán ", data.transId));
                        }
                    }
                    string failMessage = null;
                    if (raw.TRANS_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        failMessage = pendingMessage ?? this.lastFailDesc;
                    }
                    this.SetBankData(raw, data, failMessage);
                    if (!DAOWorker.HisTransReqDAO.Update(raw))
                    {
                        result = this.MakeDataResult(data,BankUtil.Fail, "Cap nhat thong tin giao dich that bai") ;
                        throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("data", data));
                    }
                }
                else
                {
                    result = this.MakeDataResult(data, result.errorCode, result.errorDesc);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                if (isVerified)
                {
                    this.SavePendingBankData(raw, data, "Loi he thong khi xu ly thong bao thanh toan: " + ex.Message);
                }
                result = this.MakeDataResult(data, result != null && !String.IsNullOrWhiteSpace(result.errorCode) ? result.errorCode : BankUtil.Fail, result != null && !String.IsNullOrWhiteSpace(result.errorDesc) ? result.errorDesc : "Co loi xay ra");
                return result;
            }
            finally
            {
                if (!IsNotNull(result)|| String.IsNullOrWhiteSpace(result.errorCode))
                {
                    result = this.MakeDataResult(data, BankUtil.Fail, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_TimeoutChuaXacDinhDuoc, param.LanguageCode));
                }
                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", result));
            }
            return result;

        }

        private const int BANK_JSON_DATA_MAX_BYTES = 4000;
        private const int BANK_MESSAGE_MAX_LENGTH = 2000;

        /// <summary>
        /// Ghi thong tin ngan hang vao yeu cau: ma giao dich ngan hang, callback goc (co chu ky ngan hang - la bang chung
        /// da thanh toan, dung de tien trinh bu xu ly lai) va ly do loi gan nhat (null neu thanh cong).
        /// </summary>
        private void SetBankData(HIS_TRANS_REQ raw, VietinbankV1NotifyBillTDO data, string failMessage)
        {
            raw.BANK = BankUtil.BANK_CTG_STR;
            raw.BANK_TRANS_CODE = data.transId;
            try
            {
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                if (Encoding.UTF8.GetByteCount(json) <= BANK_JSON_DATA_MAX_BYTES)
                {
                    raw.BANK_JSON_DATA = json;
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Warn("Du lieu callback ngan hang vuot do dai cot BANK_JSON_DATA, khong luu. TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            if (!String.IsNullOrWhiteSpace(failMessage))
            {
                string message = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " " + failMessage;
                raw.BANK_MESSAGE = message.Length > BANK_MESSAGE_MAX_LENGTH ? message.Substring(0, BANK_MESSAGE_MAX_LENGTH) : message;
            }
            else
            {
                raw.BANK_MESSAGE = null;
            }
        }

        /// <summary>
        /// Ngan hang da bao thanh toan (chu ky hop le) nhung HIS chua ghi nhan duoc do loi he thong/cau hinh:
        /// giu (hoac dua ve) trang thai "Yeu cau" va luu callback de xu ly lai, khong chot "That bai".
        /// </summary>
        private void SavePendingBankData(HIS_TRANS_REQ raw, VietinbankV1NotifyBillTDO data, string message)
        {
            try
            {
                if (raw == null || data == null || raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                {
                    return;
                }
                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
                this.SetBankData(raw, data, message);
                if (!DAOWorker.HisTransReqDAO.Update(raw))
                {
                    Inventec.Common.Logging.LogSystem.Error("Luu du lieu ngan hang cho yeu cau dang cho ghi nhan that bai. TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE + ", transId: " + data.transId);
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Warn("Ngan hang da bao thanh toan nhung HIS chua ghi nhan duoc giao dich, da luu du lieu ngan hang de xu ly lai. TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE + ", transId: " + data.transId + ". Ly do: " + message);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Mo ta loi gan nhat (ghi vao BANK_MESSAGE). Khong lay tu ket qua tra ngan hang vi constructor
        /// VietinbankV1NotifyBillResultTDO gan errorDesc = errorCode.
        /// </summary>
        private string lastFailDesc;

        private VietinbankV1NotifyBillResultTDO MakeDataResult(VietinbankV1NotifyBillTDO tdo, string errorCode, string errorDesc)
        {
            if (errorCode != BankUtil.Success)
            {
                this.lastFailDesc = errorDesc;
            }
            VietinbankV1NotifyBillResultTDO result = new VietinbankV1NotifyBillResultTDO(errorCode, errorDesc);
            result.transId = tdo.transId;
            result.providerId = tdo.providerId;
            result.signature = this.MakeSignature(result);
            return result;
        }

        private string MakeSignature(VietinbankV1NotifyBillResultTDO tdo)
        {
            string transId = !String.IsNullOrEmpty(tdo.transId) ? tdo.transId : "";
            string errorCode = !String.IsNullOrEmpty(tdo.errorCode) ? tdo.errorCode : "";
            string errorDesc = !String.IsNullOrEmpty(tdo.errorDesc) ? tdo.errorDesc : "";
            string signData = transId + errorCode + errorDesc;
            return Crypto.Sign(signData, BankUtil.CTGPrivateCertPath, BankUtil.CTGPrivateCertPass, BankUtil.CTG_HASH_ALG);
        }
    }
}
