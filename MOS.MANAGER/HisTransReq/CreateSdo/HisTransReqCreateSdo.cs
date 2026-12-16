using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CreateSdo
{
    partial class HisTransReqCreateSdo : BusinessBase
    {
        private HisTransReqCreate hisTransReqCreate;
        private HisSeseTransReqCreate hisSeseTransReqCreate;
        private HisDepositReqUpdate hisDepositReqUpdate;
        private HisTransactionUpdate hisTransactionUpdate;

        internal HisTransReqCreateSdo(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqCreate = new HisTransReqCreate(param);
            this.hisSeseTransReqCreate = new HisSeseTransReqCreate(param);
            this.hisDepositReqUpdate = new HisDepositReqUpdate(param);
            this.hisTransactionUpdate = new HisTransactionUpdate(param);
        }

        internal bool Run(TransReqCreateSDO data, ref HIS_TRANS_REQ resultData, bool isAuthorized = false)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT treatment = null;
                List<HIS_SERE_SERV> sereServs = null;
                HIS_TRANS_REQ tranReq = null;
                decimal noVienPhi = 0;
                HIS_DEPOSIT_REQ depositReq = null;
                List<HIS_TRANSACTION> transactions = new List<HIS_TRANSACTION>();

                HisTransReqCreateSdoCheck checker = new HisTransReqCreateSdoCheck(param);
                HisTreatmentCheck treatChecker = new HisTreatmentCheck(param);
                HisDepositReqCheck depositReqChecker = new HisDepositReqCheck(param);
                HisTransactionCheck transactionChecker = new HisTransactionCheck(param);
                VerifyLicenseCheck checkLiciense = new VerifyLicenseCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && checker.VerifyRequireField(data);
                if (data.RequestRoomId.HasValue)
                {
                    V_HIS_ROOM reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.RequestRoomId.Value);
                    if (reqRoom != null)
                    {
                        HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == reqRoom.BRANCH_ID);
                        valid = valid && checkLiciense.VerifyLicense(branch.HEIN_MEDI_ORG_CODE, VerifyLicenseCheck.AppCode.QR_PAYMENT);
                    }
                }
                if (data.TreatmentId.HasValue)
                {
                    valid = valid && treatChecker.VerifyId(data.TreatmentId.Value, ref treatment);
                    //valid = valid && treatChecker.IsUnLock(treatment);
                }

                if (data.TransReqType == (long)TransReqTypeOption.BY_DEPOSIT && data.DepositReqId.HasValue)
                {
                    valid = valid && depositReqChecker.VerifyId(data.DepositReqId.Value, ref depositReq);
                }
                if (data.TransReqType == (long)TransReqTypeOption.BY_TRANSACTION)
                {
                    List<long> transactionIds = new List<long>();
                    if (data.TransactionId.HasValue)
                    {
                        transactionIds.Add(data.TransactionId.Value);
                    }
                    if (IsNotNullOrEmpty(data.TransactionIds))
                    {
                        transactionIds.AddRange(data.TransactionIds);
                    }
                    if (IsNotNullOrEmpty(transactionIds))
                    {
                        valid = valid && transactionChecker.VerifyIds(transactionIds, transactions);
                    }
                }
                valid = valid && checker.IsValidCheck(data, ref sereServs, ref noVienPhi, depositReq, transactions);
                valid = valid && checker.ValidConfig(data);

                if (valid)
                {
                    this.ProcessTranReq(data, sereServs, treatment, noVienPhi, ref tranReq, depositReq, transactions);
                    if (data.DepositReqId.HasValue)
                    {
                        this.ProcessDepositReq(tranReq, depositReq);
                    }
                    if (data.TransactionId.HasValue || IsNotNullOrEmpty(data.TransactionIds))
                    {
                        this.ProcessTransaction(tranReq, transactions);
                    }
                    if (data.TransReqType == (long)TransReqTypeOption.BY_SERIVCE)
                    {
                        this.ProcessSeseTransReq(tranReq, sereServs);
                    }

                    resultData = tranReq;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }

            return result;
        }

        private void ProcessTranReq(TransReqCreateSDO sdo, List<HIS_SERE_SERV> sereServs, HIS_TREATMENT treatment, decimal noVienPhi, ref HIS_TRANS_REQ tranReq, HIS_DEPOSIT_REQ depositReq, List<HIS_TRANSACTION> transactions)
        {
            if (sdo != null)
            {
                tranReq = new HIS_TRANS_REQ();
                if (sdo.TransReqType == (long)TransReqTypeOption.BY_SERIVCE && IsNotNullOrEmpty(sereServs))
                {
                    tranReq.AMOUNT = HisTransReqUtil.RoundAmount(sereServs.Sum(s => s.VIR_TOTAL_PATIENT_PRICE.Value));
                }
                else if (sdo.TransReqType == (long)TransReqTypeOption.BY_NOT_SERIVCE)
                {
                    tranReq.AMOUNT = HisTransReqUtil.RoundAmount(noVienPhi);
                }
                else if (sdo.TransReqType == (long)TransReqTypeOption.BY_DEPOSIT)
                {
                    if (depositReq != null)
                    {
                        tranReq.AMOUNT = HisTransReqUtil.RoundAmount(depositReq.AMOUNT);
                    }
                    else
                    {
                        tranReq.AMOUNT = HisTransReqUtil.RoundAmount(sdo.Amount ?? 0);
                    }
                }
                else if (sdo.TransReqType == (long)TransReqTypeOption.BY_TRANSACTION)
                {
                    var actualAmount = IsNotNullOrEmpty(transactions) ? transactions.Sum(t => t.AMOUNT - (t.KC_AMOUNT ?? 0) - (t.TDL_BILL_FUND_AMOUNT ?? 0) - (t.EXEMPTION ?? 0)) : 0;
                    tranReq.AMOUNT = HisTransReqUtil.RoundAmount(actualAmount);
                }
                tranReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
                tranReq.REQUEST_ROOM_ID = sdo.RequestRoomId;
                tranReq.TRANS_REQ_TYPE = (short)sdo.TransReqType;
                tranReq.TREATMENT_ID = sdo.TreatmentId;

                if (treatment != null)
                {
                    tranReq.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                    tranReq.TDL_PATIENT_CODE = treatment.TDL_PATIENT_CODE;
                    tranReq.TDL_PATIENT_NAME = treatment.TDL_PATIENT_NAME;
                }
                //TKT-63: man Tao QR tao yeu cau thanh toan bang duong nay, nen han giu cho
                //phai dat ngay tu day. Vien khong bat che do ghi co tu dong thi khong doi gi.
                HisTransReqUtil.ApplyHoldIfEnabled(tranReq);

                if (tranReq != null && !this.hisTransReqCreate.Create(tranReq))
                {
                    throw new Exception("Tao du lieu HIS_TRANS_REQ that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessSeseTransReq(HIS_TRANS_REQ tranReq, List<HIS_SERE_SERV> sereServs)
        {
            if (IsNotNullOrEmpty(sereServs) && tranReq != null)
            {
                List<HIS_SESE_TRANS_REQ> seseTransReqs = new List<HIS_SESE_TRANS_REQ>();
                foreach (var ss in sereServs)
                {
                    HIS_SESE_TRANS_REQ sstr = new HIS_SESE_TRANS_REQ();
                    sstr.TRANS_REQ_ID = tranReq.ID;
                    sstr.SERE_SERV_ID = ss.ID;
                    sstr.PRICE = ss.VIR_TOTAL_PATIENT_PRICE.Value;
                    seseTransReqs.Add(sstr);
                }

                if (IsNotNullOrEmpty(seseTransReqs) && !this.hisSeseTransReqCreate.CreateList(seseTransReqs))
                {
                    throw new Exception("Tao du lieu seseTransReqs that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessDepositReq(HIS_TRANS_REQ tranReq, HIS_DEPOSIT_REQ depositReq)
        {
            if (depositReq != null && tranReq != null)
            {
                string sql = "UPDATE HIS_DEPOSIT_REQ SET TRANS_REQ_ID = :param1 WHERE ID = :param2";
                if (!DAOWorker.SqlDAO.Execute(sql, tranReq.ID, depositReq.ID))
                {
                    throw new Exception("Cap nhat thong tin TRANS_REQ_ID cho bang HIS_DEPOSIT_REQ that bai. Rollback du lieu");
                }
            }
        }

        private void ProcessTransaction(HIS_TRANS_REQ tranReq, List<HIS_TRANSACTION> transactions)
        {
            if (IsNotNullOrEmpty(transactions) && tranReq != null)
            {
                List<long> transactionIds = transactions.Select(o => o.ID).ToList();
                Dictionary<string, object> ps = new Dictionary<string, object>(); //bind IN-list qua SqlBind.AddIn (thay AddInClause)
                string query = "UPDATE HIS_TRANSACTION SET TRANS_REQ_ID = :" + SqlBind.AddP(ps, tranReq.ID) + " WHERE " + SqlBind.AddIn(ps, "ID", transactionIds);
                if (!DAOWorker.SqlDAO.Execute(query, ps))
                {
                    throw new Exception("Cap nhat thong tin TRANS_REQ_ID cho bang HIS_TRANSACTION that bai. Rollback du lieu");
                }
            }
        }
        private void Rollback()
        {
            try
            {
                this.hisSeseTransReqCreate.RollbackData();
                this.hisTransReqCreate.RollbackData();
                this.hisDepositReqUpdate.RollbackData();
                this.hisTransactionUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
