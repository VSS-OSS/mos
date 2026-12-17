using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisGender;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.Vietinbank.InqBill
{
    class VietinbankInqBillCheck : BusinessBase
    {
        public VietinbankInqBillCheck()
            : base()
        {

        }

        public VietinbankInqBillCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(VietinbankV1InqBillTDO tdo, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("tdo");
                if (!IsNotNull(tdo.header)) throw new ArgumentNullException("tdo.header");
                if (String.IsNullOrWhiteSpace(tdo.header.channelId)) throw new ArgumentNullException("tdo.header.channelId");
                if (String.IsNullOrWhiteSpace(tdo.header.gatewayId)) throw new ArgumentNullException("tdo.header.gatewayId");
                if (String.IsNullOrWhiteSpace(tdo.header.providerId)) throw new ArgumentNullException("tdo.header.providerId");
                if (String.IsNullOrWhiteSpace(tdo.header.merchantId)) throw new ArgumentNullException("tdo.header.merchantId");
                if (String.IsNullOrWhiteSpace(tdo.header.timestamp)) throw new ArgumentNullException("tdo.header.timestamp");
                if (String.IsNullOrWhiteSpace(tdo.header.signature)) throw new ArgumentNullException("tdo.header.signature");
                if (!IsNotNull(tdo.data)) throw new ArgumentNullException("tdo.data");
                if (String.IsNullOrWhiteSpace(tdo.data.transId)) throw new ArgumentNullException("tdo.data.transId");
                //if (String.IsNullOrWhiteSpace(tdo.data.channelId)) throw new ArgumentNullException("tdo.data.channelId");
                if (String.IsNullOrWhiteSpace(tdo.data.transTime)) throw new ArgumentNullException("tdo.data.transTime");
                if (String.IsNullOrWhiteSpace(tdo.data.custCode)) throw new ArgumentNullException("tdo.data.custCode");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
                error = new VietinbankError(BankUtil.CTG_CheckRequired__Fail, "Thieu thong tin bat buoc");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
                error = new VietinbankError(BankUtil.CTG_CheckRequired__Fail, "Thieu thong tin bat buoc");
            }
            return valid;
        }

        internal bool VerifySignature(VietinbankV1InqBillTDO tdo, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                string transId = !String.IsNullOrEmpty(tdo.data.transId) ? tdo.data.transId : "";
                string channelId = !String.IsNullOrEmpty(tdo.data.channelId) ? tdo.data.channelId : "";
                string transTime = !String.IsNullOrEmpty(tdo.data.transTime) ? tdo.data.transTime : "";
                string transType = !String.IsNullOrEmpty(tdo.data.transType) ? tdo.data.transType : "";
                string custCode = !String.IsNullOrEmpty(tdo.data.custCode) ? tdo.data.custCode : "";
                string custName = !String.IsNullOrEmpty(tdo.data.custName) ? tdo.data.custName : "";
                string custAcct = !String.IsNullOrEmpty(tdo.data.custAcct) ? tdo.data.custAcct : "";
                string signData = transId + channelId + transTime + transType + custCode + custName + custAcct;
                if (!Crypto.Verify(tdo.header.signature, signData, BankUtil.CTGPublicCertPath, BankUtil.CTG_HASH_ALG))
                {
                    error = new VietinbankError(BankUtil.CTG_Signature__Fail, "");
                    Inventec.Common.Logging.LogSystem.Error("Signature khong dung");
                    Inventec.Common.Logging.LogSystem.Error("Signature bank: " + tdo.header.signature);
                    Inventec.Common.Logging.LogSystem.Error("Data sign: " + signData);
                    return false;
                }
            }
            catch (Exception ex)
            {
                error = new VietinbankError(BankUtil.Fail, "Co loi xay ra");
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyConfig(ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(BankUtil.CTGPrivateCertPath) || string.IsNullOrWhiteSpace(BankUtil.CTGPrivateCertPass) || string.IsNullOrWhiteSpace(BankUtil.CTGPublicCertPath))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    error = new VietinbankError(BankUtil.CTG_CheckRequired__Fail, "Thieu thong cau hinh ket noi ngan hang");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                error = new VietinbankError(BankUtil.CTG_CheckRequired__Fail, "Thieu thong tin bat buoc");
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                error = new VietinbankError(BankUtil.CTG_CheckRequired__Fail, "Thieu thong tin bat buoc");
                return false;
            }
            return valid;
        }

        internal bool VerifyTransReq(VietinbankV1InqBillTDO tdo, ref HIS_TRANS_REQ transReq, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                if (tdo.data.custCode.Length >= 12)
                {
                    string transReqCode = tdo.data.custCode.Substring(tdo.data.custCode.Length - 12, 12).ToString();
                    transReq = new HisTransReqGet().GetByCode(transReqCode);
                    if (!IsNotNull(transReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich: " + transReqCode);
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "khong lay duoc thong tin giao dich");
                        return false;
                    }
                    else if (transReq.TRANS_REQ_STT_ID.Value != BankUtil.TRANS_REQ_STT_ID_REQUEST)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong o trang thai yeu cau: " + transReqCode);
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Giao dich khong o trang thai yeu cau");
                        return false;
                    }
                    else if ((!String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_CTG_STR))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong phai ngan hang Vietinbank: " + transReq.BANK);
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Giao dich khong phai ngan hang Vietinbank");
                        return false;
                    }
                    else if (transReq.QR_TIME == null)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich khong co thong tin thoi gian tao QR");
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Giao dich khong phai ngan hang Vietinbank");
                        return false;
                    }
                    else if (transReq.EXPIRED_TIME.HasValue && transReq.EXPIRED_TIME.Value < Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Giao dich da duoc sinh qr và qr da het han");
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Giao dich da duoc sinh qr và qr da het han");
                        return false;
                    }
                    //else if (transReq.MERCHANT_CODE != tdo.header.merchantId)
                    //{
                    //    Inventec.Common.Logging.LogSystem.Error("Thong tin merchantid khong chinh xac: tdo.header.merchantId " + tdo.header.merchantId + " transReq.MERCHANT_CODE " + transReq.MERCHANT_CODE);
                    //    error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Thong tin merchantid khong chinh xac");
                    //    return false;
                    //}
                    else if (transReq.PROVIDER_ID != tdo.header.providerId)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Thong tin providerId khong chinh xac: tdo.header.providerId " + tdo.header.providerId + " transReq.PROVIDER_ID " + transReq.PROVIDER_ID);
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Thong tin providerId khong chinh xac");
                        return false;
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error("Thong tin data.custCode khong dung, do dai duoi 12 ky tu: " + tdo.data.custCode);
                    error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Thong tin data.custCode khong dung");
                    return false;
                }

            }
            catch (ArgumentNullException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Thong tin data.custCode khong dung, do dai duoi 12 ky tu: " + tdo.data.custCode);
                error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Thong tin data.custCode khong dung");
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Co loi xay ra");
                return false;
            }
            return valid;
        }

        internal bool VerifyTreatment(HIS_TRANS_REQ transReq, ref V_HIS_TREATMENT_FEE_1 fee, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                //Kiểm tra Hồ sơ đã khóa viện phí hay chưa
                if (fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    error = new VietinbankError(BankUtil.CTG_Treatment__IsLockFee_Fail, "Ho so da khoa vien phi");
                    Inventec.Common.Logging.LogSystem.Info("Ho so da khoa vien phi");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankError(BankUtil.CTG_Treatment__IsLockFee_Fail, "Co loi xay ra");
                return false;
            }
            return valid;
        }

        internal bool VerifySeseTransReq(HIS_TRANS_REQ raw, ref List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                {
                    hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                }
                if (IsNotNullOrEmpty(hisSeseTransReq))
                {
                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE");
                    sb.Append(" (EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" OR EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0))) ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Dich vu da duoc thanh toan");
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        Inventec.Common.Logging.LogSystem.Error("Tồn tại dịch vụ đã được thanh toán. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Co loi xay ra");
                return false;
            }
            return valid;
        }

        internal bool VerifyAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref VietinbankError error)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Khong co thong tin dich vu");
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

                    //DAO bind theo vi tri: :param1 (TDL_TREATMENT_ID) dung truoc IN-list
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    SqlBind.AddP(ps, treatmentFee.ID);
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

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
                            error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Dich vu thanh toan khong chinh xac");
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
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Khong tim thay yeu cau thanh toan");
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    HIS_DEPOSIT_REQ depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Yeu cau thanh toan khong chinh xac");
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "Loi du lieu");
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        error = new VietinbankError(BankUtil.CTG_TransReq__Fail, "So tien thanh toan khong chinh xac");
                        Inventec.Common.Logging.LogSystem.Warn(string.Format("Số tiền còn lại không khớp với yêu cầu thanh toán. unpaid:{0}, HIS_TRANS_REQ.AMOUNT ", unpaid, raw.AMOUNT));
                        return false;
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

    }
}
