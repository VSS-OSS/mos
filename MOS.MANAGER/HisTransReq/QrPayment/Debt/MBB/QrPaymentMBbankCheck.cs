using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;
using MOS.MANAGER.HisTreatment;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.MBB
{
    class QrPaymentMBbankCheck : BusinessBase
    {
        internal QrPaymentMBbankCheck(CommonParam param)
            : base(param)
        {

        }
        internal bool VerifyValid(QrPaymentMBbankTDO tdo, TDO.QrPaymentMBbankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("QrPaymentCancelTDO");
                if (string.IsNullOrWhiteSpace(tdo.pg_amount)) throw new ArgumentNullException("tdo.pg_amount");
                if (string.IsNullOrWhiteSpace(tdo.pg_currency)) throw new ArgumentNullException("tdo.pg_currency");
                if (string.IsNullOrWhiteSpace(tdo.pg_merchant_id)) throw new ArgumentNullException("tdo.pg_merchant_id");
                if (string.IsNullOrWhiteSpace(tdo.pg_order_info)) throw new ArgumentNullException("tdo.pg_order_info");
                if (string.IsNullOrWhiteSpace(tdo.pg_order_reference)) throw new ArgumentNullException("tdo.pg_order_reference");
                if (string.IsNullOrWhiteSpace(tdo.pg_payment_method)) throw new ArgumentNullException("tdo.pg_payment_method");
                if (string.IsNullOrWhiteSpace(tdo.pg_payment_channel)) throw new ArgumentNullException("tdo.pg_payment_channel");
                if (string.IsNullOrWhiteSpace(tdo.pg_transaction_number)) throw new ArgumentNullException("tdo.pg_transaction_number");
                if (string.IsNullOrWhiteSpace(tdo.pg_issuer_txn_reference)) throw new ArgumentNullException("tdo.pg_issuer_txn_reference");
                if (string.IsNullOrWhiteSpace(tdo.pg_issuer_code)) throw new ArgumentNullException("tdo.pg_issuer_code");
                if (string.IsNullOrWhiteSpace(tdo.error_code)) throw new ArgumentNullException("tdo.error_code");
                if (string.IsNullOrWhiteSpace(tdo.pg_issuer_response_code)) throw new ArgumentNullException("tdo.pg_issuer_response_code");
                if (string.IsNullOrWhiteSpace(tdo.pg_paytime)) throw new ArgumentNullException("tdo.pg_paytime");
                if (string.IsNullOrWhiteSpace(tdo.session_id)) throw new ArgumentNullException("tdo.session_id");
                if (string.IsNullOrWhiteSpace(tdo.mac_type)) throw new ArgumentNullException("tdo.mac_type");
                if (string.IsNullOrWhiteSpace(tdo.mac)) throw new ArgumentNullException("tdo.mac");
            }
            catch (ArgumentNullException ex)
            {
                resultData.status = BankUtil.MBB_PaymentCode__Failed;
                resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                resultData.message = "Missing required fields";
                Inventec.Common.Logging.LogSystem.Info("Thiếu thông tin bắt buộc");
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyInputCode(QrPaymentMBbankTDO tdo, TDO.QrPaymentMBbankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (tdo.error_code != BankUtil.Success)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "response code is not success";
                    Inventec.Common.Logging.LogSystem.Info("pg_issuer_response_code != 00");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        internal bool CheckConfig(TDO.QrPaymentMBbankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(BankUtil.MBBSecretKey))
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__ChecksumInvalid;
                    resultData.message = "checksum invalid";
                    Inventec.Common.Logging.LogSystem.Info("Thiếu thông tin cấu hình kết nối ngân hàng");
                    return false;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckMac(QrPaymentMBbankTDO tdo, TDO.QrPaymentMBbankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                var dataHash = new Dictionary<string, string>();
                dataHash.Add("pg_amount", tdo.pg_amount);
                dataHash.Add("pg_currency", tdo.pg_currency);
                dataHash.Add("pg_merchant_id", tdo.pg_merchant_id);
                dataHash.Add("pg_order_info", tdo.pg_order_info);
                dataHash.Add("pg_order_reference", tdo.pg_order_reference);
                dataHash.Add("pg_payment_method", tdo.pg_payment_method);
                dataHash.Add("pg_card_number", tdo.pg_card_number);
                dataHash.Add("pg_card_holder_name", tdo.pg_card_holder_name);
                dataHash.Add("pg_payment_channel", tdo.pg_payment_channel);
                dataHash.Add("pg_transaction_number", tdo.pg_transaction_number);
                dataHash.Add("pg_issuer_txn_reference", tdo.pg_issuer_txn_reference);
                dataHash.Add("pg_issuer_code", tdo.pg_issuer_code);
                dataHash.Add("error_code", tdo.error_code);
                dataHash.Add("pg_issuer_response_code", tdo.pg_issuer_response_code);
                dataHash.Add("pg_paytime", tdo.pg_paytime);
                dataHash.Add("session_id", tdo.session_id);

                dataHash = dataHash.OrderBy(o => o.Key).ToDictionary(k => k.Key, v => v.Value);
                String signData = BankUtil.MBBSecretKey + string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
                string sign = "";

                if (tdo.mac_type.ToUpper() == BankUtil.MBB_MAC_TYPE_SHA256.ToUpper())
                {
                    sign = ComputeSHA256Hash(signData);
                }
                if (tdo.mac_type.ToUpper() == BankUtil.MBB_MAC_TYPE.ToUpper())
                {
                    sign = Inventec.Common.HashUtil.HashProcessor.HashMD5(signData);
                }
                Inventec.Common.Logging.LogSystem.Info("sign:" + sign);
                if (tdo.mac != sign)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__ChecksumInvalid;
                    resultData.message = "checksum is deference";
                    Inventec.Common.Logging.LogSystem.Info("Sai sac thuc: tdo.mac " + tdo.mac + " sign:" + sign);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        public static string ComputeSHA256Hash(string text)
        {
            using (var sha256 = new SHA256Managed())
            {
                return BitConverter.ToString(sha256.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-", "").ToUpper();
            }
        }

        internal bool VerifyTransReq(QrPaymentMBbankTDO tdo, TDO.QrPaymentMBbankResultTDO resultData, ref List<HIS_SESE_TRANS_REQ> lstSereTransReq, ref HIS_TRANS_REQ transReq, ref V_HIS_TREATMENT_FEE_1 fee, ref List<HIS_SERE_SERV> lstSereServ, ref HIS_DEPOSIT_REQ depositReq)
        {
            bool valid = true;
            try
            {
                string transReqCode = tdo.pg_order_reference.Split(new string[] { "QR" }, StringSplitOptions.RemoveEmptyEntries).Last();
                transReq = new HisTransReqGet().GetByCode(transReqCode);
                if (!IsNotNull(transReq))
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction notfound";
                    Inventec.Common.Logging.LogSystem.Info("Khong lay duoc HIS_TRANS_REQ: " + tdo.pg_order_reference);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_SUCCESS && transReq.BANK_TRANS_CODE != tdo.pg_issuer_txn_reference)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction invalid";
                    Inventec.Common.Logging.LogSystem.Info("Da thanh cong va khong trung pg_issuer_txn_reference: " + transReq.TRANS_REQ_CODE);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_FAIL)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction was failed";
                    Inventec.Common.Logging.LogSystem.Info("Da that bai/huy: " + transReq.TRANS_REQ_CODE);
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_CANCLE)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction was cancelled";
                    Inventec.Common.Logging.LogSystem.Info("Da that bai/huy: " + transReq.TRANS_REQ_CODE);
                    return false;
                }
                else if (String.IsNullOrWhiteSpace(transReq.BANK) || transReq.BANK != BankUtil.BANK_MBB_STR)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction invalid";
                    Inventec.Common.Logging.LogSystem.Info("Khong phai MBB: " + transReq.TRANS_REQ_CODE + " TRANS_REQ_CODE: " + transReq.TRANS_REQ_CODE);
                    return false;
                }
                else if (transReq.REQUEST_ID != tdo.session_id)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction invalid";
                    Inventec.Common.Logging.LogSystem.Info("Khong cung sesion: REQUEST_ID " + transReq.REQUEST_ID + " tdo.session_id: " + tdo.session_id);
                    return false;
                }
                
                //Kiểm tra số tiền của yêu cầu thanh toán
                if (transReq.AMOUNT != decimal.Parse(tdo.pg_amount))
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "amount invalid";
                    Inventec.Common.Logging.LogSystem.Info("So tien cua yeu cau thanh toan khong khop: transReq.AMOUNT " + transReq.AMOUNT.ToString() + " tdo.pg_amount: " + tdo.pg_amount.ToString());
                    return false;
                }
                //Kiểm tra số tiền của yêu cầu thanh toán
                if (transReq.TREATMENT_ID.HasValue)
                {
                    fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                    if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && IsNotNull(fee))
                    {
                        decimal amount = Math.Round((fee.TOTAL_PATIENT_PRICE.HasValue ? fee.TOTAL_PATIENT_PRICE.Value : 0) -
                            (fee.TOTAL_DEPOSIT_AMOUNT.HasValue ? fee.TOTAL_DEPOSIT_AMOUNT.Value : 0) -
                            (fee.TOTAL_DEBT_AMOUNT.HasValue ? fee.TOTAL_DEBT_AMOUNT.Value : 0) -
                            (fee.TOTAL_BILL_AMOUNT.HasValue ? fee.TOTAL_BILL_AMOUNT.Value : 0) +
                            (fee.TOTAL_BILL_TRANSFER_AMOUNT.HasValue ? fee.TOTAL_BILL_TRANSFER_AMOUNT.Value : 0) +
                            (fee.TOTAL_REPAY_AMOUNT.HasValue ? fee.TOTAL_REPAY_AMOUNT.Value : 0));
                        if (amount != transReq.AMOUNT)
                        {
                            resultData.status = BankUtil.MBB_PaymentCode__Failed;
                            resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                            resultData.message = "transaction invalid";
                            Inventec.Common.Logging.LogSystem.Info("So tien cua yeu cau thanh toan khong khop: amount" + amount.ToString() + "transReq.AMOUNT: " + transReq.AMOUNT.ToString());
                            Inventec.Common.Logging.LogSystem.Info("resultData: " + resultData);
                            return false;
                        }
                    }
                    //Kiểm tra Hồ sơ đã khóa viện phí hay chưa
                    if (fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                    {
                        resultData.status = BankUtil.MBB_PaymentCode__Failed;
                        resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                        resultData.message = "transaction invalid";
                        Inventec.Common.Logging.LogSystem.Info("Ho so da khoa vien phi");
                        return false;
                    }
                }

                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                {
                    lstSereTransReq = new HisSeseTransReqGet().GetByTransReqId(transReq.ID);
                }
                if (ValidSeseTransReq(lstSereTransReq))
                {
                    if (!ValidAmount(fee, transReq, lstSereTransReq, ref lstSereServ, ref depositReq))
                    {
                        resultData.status = BankUtil.MBB_PaymentCode__Failed;
                        resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                        resultData.message = "transaction invalid";
                        Inventec.Common.Logging.LogSystem.Info("So tien cua yeu cau thanh toan khong khop");
                        Inventec.Common.Logging.LogSystem.Info("resultData: " + resultData);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return valid;
        }

        internal bool ValidSeseTransReq(List<HIS_SESE_TRANS_REQ> hisSeseTransReq)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(hisSeseTransReq))
                {
                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE");
                    sb.Append(" (EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" OR EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0))) ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>(); //bind IN-list qua SqlBind.AddIn (thay AddInClause)
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        Inventec.Common.Logging.LogSystem.Info("Tồn tại dịch vụ đã được thanh toán/tạm ứng. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool ValidAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không có chi tiết giao dịch");
                        return false;
                    }

                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0)) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEBT E WHERE SESE.ID = E.SERE_SERV_ID AND NVL(E.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.VIR_TOTAL_PATIENT_PRICE > 0 ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    SqlBind.AddP(ps, treatmentFee.ID); //:param1 dung truoc %IN_CLAUSE%, DAO bind theo vi tri => AddP truoc roi moi AddIn
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

                    if (!IsNotNullOrEmpty(sereServ) || sereServ.Count != hisSeseTransReq.Count)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Có sai khác giữa chi tiết yêu cầu thanh toán và chi tiết dịch vụ. HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Có sai khác giữa chi tiết giao dịch và dịch vụ. HIS_SESE_TRANS_REQ.ID:{0}, PRICE:{1}, VIR_TOTAL_PATIENT_PRICE:{2}", sst.ID, sst.PRICE, ss.VIR_TOTAL_PATIENT_PRICE));
                            valid = false;
                            break;
                        }
                    }
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    List<HIS_DEPOSIT_REQ> depositReqs = new HisDepositReqGet().Get(new HisDepositReqFilterQuery() { TRANS_REQ_ID = raw.ID });
                    if (!IsNotNullOrEmpty(depositReqs) || depositReqs.Count != 1)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE);
                        return false;
                    }
                    else
                    {
                        depositReq = depositReqs.First();
                        if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                            valid = false;
                        }
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Info(string.Format("Số tiền còn lại không khớp với yêu cầu thanh toán. unpaid:{0}, HIS_TRANS_REQ.AMOUNT ", unpaid, raw.AMOUNT));
                        return false;
                    }
                    //thanh toán ra viện nên lấy tất cả dịch vụ chưa thanh toán.
                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0");
                    if (!HisTransactionCFG.IS_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION)
                    {
                        sb.Append(" AND NVL(SESE.VIR_TOTAL_PATIENT_PRICE,0) > 0 ");
                    }

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sb.ToString(), treatmentFee.ID);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool ValidConfig(TDO.QrPaymentMBbankResultTDO resultData, HIS_TRANS_REQ transReq, ref V_HIS_ROOM room)
        {
            bool valid = true;
            try
            {
                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname null");
                    var cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname);
                    if (cashierBill == null || cashierBill.Count() != 1) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE) throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
                else if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                    || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname null");
                    var cashierDeposit = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname);
                    if (cashierDeposit == null || cashierDeposit.Count() != 1) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE) throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
                //if (HisTransReqCFG.CONFIG_MBB_INFO == null) throw new ArgumentNullException("CONFIG_MBB_INFO null");
                room = HisRoomCFG.DATA.Where(o => o.ID == transReq.REQUEST_ROOM_ID).FirstOrDefault();

                if (room == null)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction invalid";
                    Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + transReq.REQUEST_ROOM_ID ?? "null");
                    return false;
                }
                else if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM && room.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && !room.DEFAULT_CASHIER_ROOM_ID.HasValue)
                {
                    resultData.status = BankUtil.MBB_PaymentCode__Failed;
                    resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                    resultData.message = "transaction invalid";

                    Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", room.ROOM_CODE, room.ROOM_NAME));
                    return false;
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
