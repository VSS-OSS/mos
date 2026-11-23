using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using Inventec.Token.ResourceSystem;

namespace MOS.MANAGER.HisDispense.Handler.Confirm
{
    class HisDispenseHandlerConfirm : BusinessBase
    {
        private DispenseProcessor dispenseProcessor;
        private ExpMestProcessor expMestProcessor;
        private ExpMestMaterialProcessor expMestMaterialProcesor;
        private ExpMestMedicineProcessor expMestMedicineProcessor;
        private ImpMestProcessor impMestProcessor;
        private MedicineMaterialProcessor medicineMaterialProcessor;
        private MedicineMedicineProcessor medicineMedicineProcessor;

        internal HisDispenseHandlerConfirm()
            : base()
        {
            this.Init();
        }

        internal HisDispenseHandlerConfirm(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.dispenseProcessor = new DispenseProcessor(param);
            this.expMestProcessor = new ExpMestProcessor(param);
            this.expMestMaterialProcesor = new ExpMestMaterialProcessor(param);
            this.expMestMedicineProcessor = new ExpMestMedicineProcessor(param);
            this.impMestProcessor = new ImpMestProcessor(param);
            this.medicineMaterialProcessor = new MedicineMaterialProcessor(param);
            this.medicineMedicineProcessor = new MedicineMedicineProcessor(param);
        }

        internal bool Run(HisDispenseConfirmSDO data, ref HisDispenseResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_DISPENSE dispense = null;
                HIS_EXP_MEST expMest = null;
                HIS_IMP_MEST imppMest = null;
                List<HIS_EXP_MEST_MATERIAL> expMestMaterials = null;
                List<HIS_EXP_MEST_MEDICINE> expMestMedicines = null;
                HIS_MEDICINE medicine = null;
                HisDispenseHandlerConfirmCheck hisDispenseHandlerConfirmCheck = new HisDispenseHandlerConfirmCheck(base.param);
                HisDispenseCheck hisDispenseCheck = new HisDispenseCheck(base.param);
                if (flag && hisDispenseHandlerConfirmCheck.CheckValidData(data) && hisDispenseHandlerConfirmCheck.ValidDispense(data, ref dispense) && hisDispenseCheck.IsUnLock(dispense) && hisDispenseCheck.IsDispense(dispense) && hisDispenseHandlerConfirmCheck.CheckExpMest(dispense, ref expMest) && hisDispenseHandlerConfirmCheck.CheckImpMest(dispense, ref imppMest) && hisDispenseHandlerConfirmCheck.CheckWorkPlace(data, dispense))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string loginName = ResourceTokenManager.GetLoginName();
                    string userName = ResourceTokenManager.GetUserName();
                    if (!dispenseProcessor.Run(dispense))
                    {
                        throw new Exception("dispenseProcessor. Rollback du lieu");
                    }
                    if (!expMestProcessor.Run(dispense, expMest, loginName, userName))
                    {
                        throw new Exception("expMestProcessor. Rollback du lieu");
                    }
                    if (!expMestMaterialProcesor.Run(expMest, ref expMestMaterials, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestMaterialProcesor. Rollback du lieu");
                    }
                    if (!expMestMedicineProcessor.Run(expMest, ref expMestMedicines, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestMedicineProcessor. Rollback du lieu");
                    }
                    if (!impMestProcessor.Run(dispense, imppMest, loginName, userName, ref medicine, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Rollback du lieu");
                    }
                    if (!medicineMaterialProcessor.Run(medicine, expMestMaterials))
                    {
                        throw new Exception("medicineMaterialProcessor. Rollback du lieu");
                    }
                    if (!medicineMedicineProcessor.Run(medicine, expMestMedicines))
                    {
                        throw new Exception("medicineMedicineProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    ParseResult(ref resultData, dispense, expMest, imppMest);
                    new EventLogGenerator(EventLog.Enum.HisDispense_XacNhanPhieuBaoChe).DispenseCode(dispense.DISPENSE_CODE).ExpMestCode(expMest.EXP_MEST_CODE).ImpMestCode(imppMest.IMP_MEST_CODE)
                        .Run();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                Rollback();
                resultData = null;
                result = false;
            }
            return result;
        }

        private void ParseResult(ref HisDispenseResultSDO resultData, HIS_DISPENSE dispense, HIS_EXP_MEST expMest, HIS_IMP_MEST impMest)
        {
            try
            {
                resultData = new HisDispenseResultSDO();
                resultData.HisDispense = dispense;
                resultData.HisExpMest = expMest;
                resultData.HisImpMest = impMest;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                this.medicineMedicineProcessor.RollbackData();
                this.medicineMaterialProcessor.RollbackData();
                this.impMestProcessor.RollbackData();
                this.expMestMedicineProcessor.RollbackData();
                this.expMestMaterialProcesor.RollbackData();
                this.expMestProcessor.RollbackData();
                this.dispenseProcessor.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
