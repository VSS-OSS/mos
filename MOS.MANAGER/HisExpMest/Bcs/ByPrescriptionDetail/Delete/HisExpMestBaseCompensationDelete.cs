using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using MOS.LibraryBug;

namespace MOS.MANAGER.HisExpMest.Base.BaseCompensation.Delete
{
    class HisExpMestBaseCompensationDelete : BusinessBase
    {
        private ExpMestProcessor expMestProcessor;
        private MatyReqProcessor matyReqProcessor;
        private MetyReqProcessor metyReqProcessor;

        internal HisExpMestBaseCompensationDelete()
            : base()
        {
            this.Init();
        }

        internal HisExpMestBaseCompensationDelete(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.expMestProcessor = new ExpMestProcessor(param);
            this.matyReqProcessor = new MatyReqProcessor(param);
            this.metyReqProcessor = new MetyReqProcessor(param);
        }

        internal bool Run(HisExpMestSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_EXP_MEST data2 = null;
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                HisExpMestBaseCompensationCheck hisExpMestBaseCompensationCheck = new HisExpMestBaseCompensationCheck(base.param);
                if (flag && hisExpMestCheck.VerifyRequireField(data) && hisExpMestCheck.VerifyId(data.ExpMestId, ref data2) && hisExpMestCheck.IsUnlock(data2) && hisExpMestCheck.IsUnNotTaken(data2) && hisExpMestCheck.IsNotBeingProcessed(data2) && hisExpMestCheck.HasNotInExpMestAggr(data2) && hisExpMestCheck.VerifyStatusForDelete(data2) && hisExpMestCheck.HasNoNationalCode(data2) && hisExpMestCheck.HasNotBill(data2) && hisExpMestBaseCompensationCheck.IsCompensationPresDetail(data2) && ValidData(data2))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!matyReqProcessor.Run(data2, ref sqls, ref sqlParams))
                    {
                        throw new Exception("matyReqProcessor. Ket thuc nghiep vu");
                    }
                    if (!metyReqProcessor.Run(data2, ref sqls, ref sqlParams))
                    {
                        throw new Exception("metyReqProcessor. Ket thuc nghiep vu");
                    }
                    if (!expMestProcessor.Run(data2, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestProcessor. Ket thuc nghiep vu");
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls:" + sqls.ToString());
                    }
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyPhieuXuat).ExpMestCode(data2.EXP_MEST_CODE).Run();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                Rollback();
                base.param.HasException = true;
            }
            return result;
        }

        private bool ValidData(HIS_EXP_MEST raw)
        {
            bool valid = true;
            try
            {
                List<HIS_EXP_MEST_MEDICINE> medicines = new HisExpMestMedicineGet().GetByExpMestId(raw.ID);
                List<HIS_EXP_MEST_MATERIAL> materials = new HisExpMestMaterialGet().GetByExpMestId(raw.ID);
                if (IsNotNullOrEmpty(medicines) || IsNotNullOrEmpty(materials))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    throw new Exception("Phieu xua bcs da ton tai du lieu duyet");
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

        private void Rollback()
        {
            this.metyReqProcessor.Rollback();
            this.matyReqProcessor.Rollback();
        }
    }
}
