using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisImpMest;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.Base.BaseHandler.Unexport
{
    class HisExpMestBaseUnexport : BusinessBase
    {
        private ExpMestProcessor expMestProcessor;
        private ExpMaterialProcessor expMaterialProcessor;
        private ExpMedicineProcessor expMedicineProcessor;
        private ImpMestProcessor impMestProcessor;
        private ImpMedicineProcessor impMedicineProcessor;
        private ImpMaterialProcessor impMaterialProcessor;
        private MediStockMatyProcessor mediStockMatyProcessor;
        private MediStockMetyProcessor mediStockMetyProcessor;

        internal HisExpMestBaseUnexport()
            : base()
        {
            this.Init();
        }

        internal HisExpMestBaseUnexport(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.expMestProcessor = new ExpMestProcessor(param);
            this.expMaterialProcessor = new ExpMaterialProcessor(param);
            this.expMedicineProcessor = new ExpMedicineProcessor(param);
            this.impMestProcessor = new ImpMestProcessor(param);
            this.impMedicineProcessor = new ImpMedicineProcessor(param);
            this.impMaterialProcessor = new ImpMaterialProcessor(param);
            this.mediStockMatyProcessor = new MediStockMatyProcessor(param);
            this.mediStockMetyProcessor = new MediStockMetyProcessor(param);
        }

        internal bool Run(HisExpMestSDO data, ref HIS_EXP_MEST resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                WorkPlaceSDO workPlace = null;
                HIS_EXP_MEST data2 = null;
                HIS_IMP_MEST impMest = null;
                List<HIS_EXP_MEST_MEDICINE> expMedicines = null;
                List<HIS_EXP_MEST_MATERIAL> expMaterials = null;
                List<HIS_IMP_MEST_MEDICINE> impMedicines = null;
                List<HIS_IMP_MEST_MATERIAL> impMaterials = null;
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                HisImpMestCheck hisImpMestCheck = new HisImpMestCheck(base.param);
                HisExpMestBaseHandlerCheck hisExpMestBaseHandlerCheck = new HisExpMestBaseHandlerCheck(base.param);
                if (flag && hisExpMestCheck.VerifyRequireField(data) && hisExpMestCheck.VerifyId(data.ExpMestId, ref data2) && HasWorkPlaceInfo(data.ReqRoomId, ref workPlace) && hisExpMestCheck.IsUnlock(data2) && hisExpMestCheck.IsFinished(data2) && hisExpMestCheck.HasNoNationalCode(data2) && hisExpMestCheck.IsChmsAdditionOrReduction(data2) && hisExpMestCheck.HasNotBill(data2) && hisExpMestCheck.HasNotInExpMestAggr(data2) && hisExpMestBaseHandlerCheck.IsStockAllowHandler(data2, workPlace) && hisExpMestBaseHandlerCheck.IsExistsImpMest(data2, ref impMest, ref expMedicines, ref expMaterials, ref impMedicines, ref impMaterials) && hisExpMestCheck.HasNoMediStockPeriod(expMedicines, expMaterials) && hisImpMestCheck.IsUnLock(impMest) && hisImpMestCheck.HasNoNationalCode(impMest) && hisImpMestCheck.HasNotInAggrImpMest(impMest) && hisImpMestCheck.HasNotMediStockPeriod(impMest) && hisExpMestBaseHandlerCheck.CheckExistsExpMestBase(data2))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!mediStockMatyProcessor.Run(data2, expMaterials))
                    {
                        throw new Exception("mediStockMatyProcessor. Ket thuoc nghiep vu");
                    }
                    if (!mediStockMetyProcessor.Run(data2, expMedicines))
                    {
                        throw new Exception("mediStockMetyProcessor. Ket thuoc nghiep vu");
                    }
                    if (!impMaterialProcessor.Run(impMest, impMaterials, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMaterialProcessor. Ket thuoc nghiep vu");
                    }
                    if (!impMedicineProcessor.Run(impMest, impMedicines, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMedicineProcessor. Ket thuoc nghiep vu");
                    }
                    if (!impMestProcessor.Run(impMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Ket thuoc nghiep vu");
                    }
                    if (!expMestProcessor.Run(data2))
                    {
                        throw new Exception("expMestProcessor. Ket thuoc nghiep vu");
                    }
                    if (!expMaterialProcessor.Run(data2, expMaterials))
                    {
                        throw new Exception("expMaterialProcessor. Ket thuoc nghiep vu");
                    }
                    if (!expMedicineProcessor.Run(data2, expMedicines))
                    {
                        throw new Exception("expMedicineProcessor. Ket thuoc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Sqls: " + sqls.ToString());
                    }
                    result = true;
                    resultData = data2;
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyThucXuatPhieuThayDoiCoSo).ExpMestCode(data2.EXP_MEST_CODE).ImpMestCode(impMest.IMP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                Rollback();
                result = false;
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                this.expMedicineProcessor.Rollback();
                this.expMaterialProcessor.Rollback();
                this.expMestProcessor.Rollback();
                this.impMedicineProcessor.Rollback();
                this.impMaterialProcessor.Rollback();
                this.mediStockMetyProcessor.Rollback();
                this.mediStockMatyProcessor.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
