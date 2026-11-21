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

namespace MOS.MANAGER.HisDispense.Handler.UnConfirm
{
    class HisDispenseHandlerUnConfirm : BusinessBase
    {
        private DispenseProcessor dispenseProcessor;
        private ExpMestProcessor expMestProcessor;
        private ExpMestMaterialProcessor expMestMaterialProcessor;
        private ExpMestMedicineProcessor expMestMedicineProcessor;
        private ImpMestProcessor impMestProcessor;
        private MedicineMaterialProcessor medicineMaterialProcessor;
        private MedicineMedicineProcessor medicineMedicineProcessor;

        internal HisDispenseHandlerUnConfirm()
            : base()
        {
            this.Init();
        }

        internal HisDispenseHandlerUnConfirm(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.dispenseProcessor = new DispenseProcessor(param);
            this.expMestProcessor = new ExpMestProcessor(param);
            this.expMestMaterialProcessor = new ExpMestMaterialProcessor(param);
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
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                HIS_IMP_MEST_MEDICINE medicine = null;
                HisDispenseHandlerUnConfirmCheck hisDispenseHandlerUnConfirmCheck = new HisDispenseHandlerUnConfirmCheck(base.param);
                HisDispenseCheck hisDispenseCheck = new HisDispenseCheck(base.param);
                if (flag && hisDispenseHandlerUnConfirmCheck.CheckValidData(data) && hisDispenseHandlerUnConfirmCheck.ValidDispense(data, ref dispense) && hisDispenseCheck.IsUnLock(dispense) && hisDispenseCheck.IsDispense(dispense) && hisDispenseHandlerUnConfirmCheck.CheckExpMest(dispense, ref expMest, ref materials, ref medicines) && hisDispenseHandlerUnConfirmCheck.CheckImpMest(dispense, ref imppMest, ref medicine) && hisDispenseHandlerUnConfirmCheck.CheckWorkPlace(data, dispense))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!dispenseProcessor.Run(dispense))
                    {
                        throw new Exception("dispenseProcessor. Rollback du lieu");
                    }
                    if (!expMestProcessor.Run(expMest))
                    {
                        throw new Exception("expMestProcessor. Rollback du lieu");
                    }
                    if (!expMestMaterialProcessor.Run(expMest, materials))
                    {
                        throw new Exception("expMestMaterialProcessor. Rollback du lieu");
                    }
                    if (!expMestMedicineProcessor.Run(expMest, medicines))
                    {
                        throw new Exception("expMestMedicineProcessor. Rollback du lieu");
                    }
                    if (!impMestProcessor.Run(imppMest, medicine, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Rollback du lieu");
                    }
                    if (!medicineMaterialProcessor.Run(medicine, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineMaterialProcessor. Rollback du lieu");
                    }
                    if (!medicineMedicineProcessor.Run(medicine, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineMedicineProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Sqls. Rollback du lieu");
                    }
                    ParseResult(ref resultData, dispense, expMest, imppMest);
                    new EventLogGenerator(EventLog.Enum.HisDispense_HuyXacNhanPhieuBaoChe).DispenseCode(dispense.DISPENSE_CODE).ExpMestCode(expMest.EXP_MEST_CODE).ImpMestCode(imppMest.IMP_MEST_CODE)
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
                this.impMestProcessor.RollbackData();
                this.expMestMedicineProcessor.RollbackData();
                this.expMestMaterialProcessor.RollbackData();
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
