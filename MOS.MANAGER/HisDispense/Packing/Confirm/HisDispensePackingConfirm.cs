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

namespace MOS.MANAGER.HisDispense.Packing.Confirm
{
    class HisDispensePackingConfirm : BusinessBase
    {
        private PackingProcessor packingProcessor;
        private ExpMestProcessor expMestProcessor;
        private ExpMestMaterialProcessor expMestMaterialProcesor;
        private ImpMestProcessor impMestProcessor;
        private MaterialMaterialProcessor materialMaterialProcessor;

        internal HisDispensePackingConfirm()
            : base()
        {
            this.Init();
        }

        internal HisDispensePackingConfirm(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.packingProcessor = new PackingProcessor(param);
            this.expMestProcessor = new ExpMestProcessor(param);
            this.expMestMaterialProcesor = new ExpMestMaterialProcessor(param);
            this.impMestProcessor = new ImpMestProcessor(param);
            this.materialMaterialProcessor = new MaterialMaterialProcessor(param);
        }

        internal bool Run(HisPackingSDO data, ref HisPackingResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_DISPENSE dispense = null;
                HIS_EXP_MEST expMest = null;
                HIS_IMP_MEST imppMest = null;
                List<HIS_EXP_MEST_MATERIAL> expMestMaterials = null;
                HIS_MATERIAL material = null;
                HisDispensePackingConfirmCheck hisDispensePackingConfirmCheck = new HisDispensePackingConfirmCheck(base.param);
                HisDispenseCheck hisDispenseCheck = new HisDispenseCheck(base.param);
                if (flag && hisDispensePackingConfirmCheck.CheckValidData(data) && hisDispensePackingConfirmCheck.ValidDispense(data, ref dispense) && hisDispenseCheck.IsPacking(dispense) && hisDispenseCheck.IsUnLock(dispense) && hisDispensePackingConfirmCheck.CheckExpMest(dispense, ref expMest) && hisDispensePackingConfirmCheck.CheckImpMest(dispense, ref imppMest) && hisDispensePackingConfirmCheck.CheckWorkPlace(data, dispense))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string loginName = ResourceTokenManager.GetLoginName();
                    string userName = ResourceTokenManager.GetUserName();
                    if (!packingProcessor.Run(dispense))
                    {
                        throw new Exception("packingProcessor. Rollback du lieu");
                    }
                    if (!expMestProcessor.Run(dispense, expMest, loginName, userName))
                    {
                        throw new Exception("expMestProcessor. Rollback du lieu");
                    }
                    if (!expMestMaterialProcesor.Run(expMest, ref expMestMaterials, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestMaterialProcesor. Rollback du lieu");
                    }
                    if (!impMestProcessor.Run(dispense, imppMest, loginName, userName, ref material, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Rollback du lieu");
                    }
                    if (!materialMaterialProcessor.Run(material, expMestMaterials))
                    {
                        throw new Exception("materialMaterialProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    ParseResult(ref resultData, dispense, expMest, imppMest);
                    new EventLogGenerator(EventLog.Enum.HisDispense_XacNhanPhieuDongGoi).DispenseCode(dispense.DISPENSE_CODE).ExpMestCode(expMest.EXP_MEST_CODE).ImpMestCode(imppMest.IMP_MEST_CODE)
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

        private void ParseResult(ref HisPackingResultSDO resultData, HIS_DISPENSE dispense, HIS_EXP_MEST expMest, HIS_IMP_MEST impMest)
        {
            try
            {
                resultData = new HisPackingResultSDO();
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
                this.materialMaterialProcessor.RollbackData();
                this.impMestProcessor.RollbackData();
                this.expMestMaterialProcesor.RollbackData();
                this.expMestProcessor.RollbackData();
                this.packingProcessor.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

    }
}
