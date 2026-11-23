using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Unapprove;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.Base.BaseHandler.Unapprove
{
    class HisExpMestBaseUnapprove : BusinessBase
    {
        private ExpMestProcessor expMestProcessor;
        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;

        internal HisExpMestBaseUnapprove()
            : base()
        {
            this.Init();
        }

        internal HisExpMestBaseUnapprove(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.expMestProcessor = new ExpMestProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
        }

        internal bool Run(HisExpMestSDO data, ref HIS_EXP_MEST resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST_MEDICINE> expMedicines = null;
                List<HIS_EXP_MEST_MATERIAL> expMaterials = null;
                bool flag = true;
                HIS_EXP_MEST data2 = null;
                WorkPlaceSDO workPlace = null;
                HisExpMestBaseHandlerCheck hisExpMestBaseHandlerCheck = new HisExpMestBaseHandlerCheck(base.param);
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                if (flag && hisExpMestCheck.VerifyRequireField(data) && hisExpMestCheck.VerifyId(data.ExpMestId, ref data2) && hisExpMestCheck.IsUnlock(data2) && hisExpMestCheck.IsChmsAdditionOrReduction(data2) && HasWorkPlaceInfo(data.ReqRoomId, ref workPlace) && hisExpMestBaseHandlerCheck.IsStockAllowHandler(data2, workPlace) && hisExpMestCheck.HasNotInExpMestAggr(data2) && hisExpMestCheck.IsUnNotTaken(data2) && hisExpMestCheck.IsNotBeingApproved(data2) && hisExpMestBaseHandlerCheck.IsAllowUnapprove(data2, ref expMedicines, ref expMaterials))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!expMestProcessor.Run(data2))
                    {
                        throw new Exception("expMestProcessor. Ket thuoc nghiep vu");
                    }
                    if (!medicineProcessor.Run(data2, expMedicines, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineProcessor. Ket thuoc nghiep vu");
                    }
                    if (!materialProcessor.Run(data2, expMaterials, ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialProcessor. Ket thuoc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    resultData = data2;
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyDuyetPhieuThayDoiCoSo).ExpMestCode(data2.EXP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                resultData = null;
                RollBack();
                result = false;
            }
            return result;
        }

        private void RollBack()
        {
            this.materialProcessor.Rollback();
            this.medicineProcessor.Rollback();
            this.expMestProcessor.Rollback();
        }
    }
}
