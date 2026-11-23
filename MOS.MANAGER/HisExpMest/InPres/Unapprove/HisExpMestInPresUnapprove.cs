using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.InPres.Unapprove
{
    class HisExpMestInPresUnapprove : BusinessBase
    {
        private MaterialProcessor materialProcessor;
        private MedicineProcessor medicineProcessor;
        private ServiceReqProcessor serviceReqProcessor;

        internal HisExpMestInPresUnapprove()
            : base()
        {
            this.Init();
        }

        internal HisExpMestInPresUnapprove(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.materialProcessor = new MaterialProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.serviceReqProcessor = new ServiceReqProcessor(param);
        }

        internal bool Run(HisExpMestSDO data, ref HIS_EXP_MEST resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                bool flag = true;
                HIS_EXP_MEST expMest = null;
                HisExpMestInPresUnapproveCheck hisExpMestInPresUnapproveCheck = new HisExpMestInPresUnapproveCheck(base.param);
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                if (flag && hisExpMestCheck.VerifyRequireField(data) && hisExpMestInPresUnapproveCheck.IsAllowed(data, ref expMest) && hisExpMestCheck.IsUnNotTaken(expMest) && hisExpMestCheck.HasNotInExpMestAggr(expMest) && hisExpMestCheck.IsNotBeingApproved(expMest) && hisExpMestInPresUnapproveCheck.IsExists(data.ExpMestId, ref medicines, ref materials))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string item = $"UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = {2L} WHERE ID = :" + SqlBind.AddP(sqlParams, expMest.ID);
                    sqls.Add(item);
                    if (!medicineProcessor.Run(expMest.ID, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineProcessor. Rollback du lieu");
                    }
                    if (!materialProcessor.Run(expMest.ID, ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialProcessor. Rollback du lieu");
                    }
                    if (!serviceReqProcessor.Run(expMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("serviceReqProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    expMest.EXP_MEST_STT_ID = 2L;
                    resultData = expMest;
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyDuyetPhieuXuat).ExpMestCode(expMest.EXP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                base.param.HasException = true;
            }
            return result;
        }
    }
}
