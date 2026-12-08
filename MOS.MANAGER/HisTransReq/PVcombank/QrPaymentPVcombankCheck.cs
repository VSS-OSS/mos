using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.PVcombank
{
    class QrPaymentPVcombankCheck: BusinessBase
    {
        internal QrPaymentPVcombankCheck(CommonParam param)
            : base(param)
        {

        }
        internal bool VerifyValid(TDO.PaymentPVcombankTDO tdo, TDO.PaymentPVcombankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("PaymentPVcombankTDO");
                if (tdo.data == null) throw new ArgumentNullException("tdo.data");
                if (tdo.data.description == null) throw new ArgumentNullException("tdo.data.description");
                if (string.IsNullOrWhiteSpace(tdo.signature)) throw new ArgumentNullException("tdo.signature");
            }
            catch (ArgumentNullException ex)
            {
                resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Invalid;
                resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Invalid;
                resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
        internal bool CheckConfig(TDO.PaymentPVcombankTDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                //if (HisTransReqCFG.CONFIG_PVCOMBANK_DATA == null) throw new ArgumentNullException("CONFIG_PVCOMBANK_DATA");
                if (HisTransReqCFG.QRPAYMENT_BILL_INFO == null) throw new ArgumentNullException("QRCODE_BILL_INFO null");
                if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook == null) throw new ArgumentNullException("QRCODE_BILL_INFO.AccountBook null");
                if (HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom == null) throw new ArgumentNullException("QRCODE_BILL_INFO.CashierRoom null");
                if (HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname == null) throw new ArgumentNullException("QRCODE_BILL_INFO.Loginname null");
                if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null) throw new ArgumentNullException("QRCODE_DEPOSIT_INFO null");
                if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null) throw new ArgumentNullException("QRCODE_DEPOSIT_INFO.AccountBook null");
                if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null) throw new ArgumentNullException("QRCODE_DEPOSIT_INFO.CashierRoom null");
                if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null) throw new ArgumentNullException("QRCODE_DEPOSIT_INFO.Loginname null");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckSum(TDO.PaymentPVcombankTDO tdo, TDO.PaymentPVcombankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (PVcombankUtil.CheckSignature == "1")
                {
                    return valid;
                }

                if (!String.IsNullOrWhiteSpace(PVcombankUtil.PVcombankFileCer) && File.Exists(PVcombankUtil.PVcombankFileCer) && !String.IsNullOrWhiteSpace(PVcombankUtil.PVcombankHashAlg) && !String.IsNullOrWhiteSpace(tdo.signature))
                {
                    string checkdata = tdo.data.tranId + tdo.data.account + tdo.data.currency + tdo.data.amount + tdo.data.tranDate + tdo.data.description;

                    valid = Crypto.Verify(tdo.signature, checkdata, PVcombankUtil.PVcombankFileCer, PVcombankUtil.PVcombankHashAlg);
                    
                    if (!valid)
                    {
                        resultData.verify_signature = false;
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Invalid;
                        resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Kiểm tra dữ liệu truyền vào so với dữ liệu ký không hợp lệ");
                        return false;
                    }
                    else
                    {
                        resultData.verify_signature = true;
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

        internal bool CheckSeseTransReq(List<HIS_SESE_TRANS_REQ> hisSeseTransReq)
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
                        Inventec.Common.Logging.LogSystem.Error("Tồn tại dịch vụ đã được thanh toán. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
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

        internal bool CheckAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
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
                    HisDepositReqFilterQuery filter = new HisDepositReqFilterQuery();
                    filter.TRANS_REQ_ID = raw.ID;
                    List<HIS_DEPOSIT_REQ> depositReqs = new HisDepositReqGet().Get(filter);
                    if (!IsNotNullOrEmpty(depositReqs) || depositReqs.Count != 1)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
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
                        Inventec.Common.Logging.LogSystem.Warn(string.Format("Số tiền còn lại không khớp với yêu cầu thanh toán. unpaid:{0}, HIS_TRANS_REQ.AMOUNT ", unpaid, raw.AMOUNT));
                        return false;
                    }

                    //thanh toán ra viện nên lấy tất cả dịch vụ chưa thanh toán.
                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 "); ;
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

        internal bool CheckCertificate()
        {
            bool valid = true;
            try
            {
                if (PVcombankUtil.CheckSignature == "1")
                {
                    return valid;
                }

                if (String.IsNullOrWhiteSpace(PVcombankUtil.PVcombankFileCer)) throw new ArgumentNullException("MOS.MANAGER.PVcombank.CertificatePath null");
                if (String.IsNullOrWhiteSpace(PVcombankUtil.PVcombankHashAlg)) throw new ArgumentNullException("MOS.MANAGER.PVcombank.HashAlg null");
                //if (String.IsNullOrWhiteSpace(PVcombankUtil.InventecFileCer)) throw new ArgumentNullException("MOS.MANAGER.Inventec.CertificatePath null");
                //if (String.IsNullOrWhiteSpace(PVcombankUtil.InventecPass)) throw new ArgumentNullException("MOS.MANAGER.Inventec.CertificatePass null");
                if (!File.Exists(PVcombankUtil.PVcombankFileCer)) throw new Exception("MOS.MANAGER.PVcombank.CertificatePath not exists");
                //if (!File.Exists(PVcombankUtil.InventecFileCer)) throw new Exception("MOS.MANAGER.Inventec.CertificatePath not exists");

                //X509Certificate2 certivt = new X509Certificate2(PVcombankUtil.InventecFileCer, PVcombankUtil.InventecPass);
                //if (certivt == null) throw new Exception("MOS.MANAGER.Inventec.CertificatePath invalid");

                //X509Certificate2 certvtb = new X509Certificate2(PVcombankUtil.PVcombankFileCer);
                // Đọc khóa public từ file
                RSAParameters publicKey = ReadPublicKeyFromPemFile(PVcombankUtil.PVcombankFileCer);
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
        static RSAParameters ReadPublicKeyFromPemFile(string publicKeyPath)
        {
            using (StreamReader reader = new StreamReader(publicKeyPath))
            {
                PemReader pemReader = new PemReader(reader);
                RsaKeyParameters publicKey = (RsaKeyParameters)pemReader.ReadObject();
                if (publicKey == null)
                {
                    throw new Exception("Không thể đọc khóa public từ PEM hoặc khóa không hợp lệ. " + LogUtil.TraceData("publicKeyPath", publicKeyPath));
                }

                // Kiểm tra nếu RSAParameters rỗng
                RSAParameters rsaParams = DotNetUtilities.ToRSAParameters(publicKey);
                if (rsaParams.Modulus == null || rsaParams.Exponent == null)
                {
                    throw new Exception("Khóa public không chứa dữ liệu hợp lệ." + LogUtil.TraceData("publicKeyPath", publicKeyPath));
                }

                return rsaParams;
            }
        }
        internal bool VerifyCodeTransReq(string description, ref HIS_TRANS_REQ data, TDO.PaymentPVcombankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                data = new HisTransReqGet().GetByCode(description);
                if (data == null)
                {
                    resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__NotFound;
                    resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                    throw new Exception("Không tìm được yêu cầu với mã " + LogUtil.TraceData("description", description));
                }
            }
            catch (Exception ex)
            {
                resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__NotFound;
                resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
