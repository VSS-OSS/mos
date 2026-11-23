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

namespace MOS.MANAGER.HisDispense.Packing.Unconfirm
{
    class HisDispensePackingUnconfirm : BusinessBase
    {
        private PackingProcessor packingProcessor;
        private ExpMestProcessor expMestProcessor;
        private ExpMestMaterialProcessor expMestMaterialProcessor;
        private ImpMestProcessor impMestProcessor;
        private MaterialMaterialProcessor materialMaterialProcessor;

        internal HisDispensePackingUnconfirm()
            : base()
        {
            this.Init();
        }

        internal HisDispensePackingUnconfirm(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.packingProcessor = new PackingProcessor(param);
            this.expMestProcessor = new ExpMestProcessor(param);
            this.expMestMaterialProcessor = new ExpMestMaterialProcessor(param);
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
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                HIS_IMP_MEST_MATERIAL material = null;
                HisDispensePackingUnconfirmCheck hisDispensePackingUnconfirmCheck = new HisDispensePackingUnconfirmCheck(base.param);
                HisDispenseCheck hisDispenseCheck = new HisDispenseCheck(base.param);
                if (flag && hisDispensePackingUnconfirmCheck.CheckValidData(data) && hisDispensePackingUnconfirmCheck.ValidDispense(data, ref dispense) && hisDispenseCheck.IsUnLock(dispense) && hisDispenseCheck.IsPacking(dispense) && hisDispensePackingUnconfirmCheck.CheckExpMest(dispense, ref expMest, ref materials) && hisDispensePackingUnconfirmCheck.CheckImpMest(dispense, ref imppMest, ref material) && hisDispensePackingUnconfirmCheck.CheckWorkPlace(data, dispense))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!packingProcessor.Run(dispense))
                    {
                        throw new Exception("packingProcessor. Rollback du lieu");
                    }
                    if (!expMestProcessor.Run(expMest))
                    {
                        throw new Exception("expMestProcessor. Rollback du lieu");
                    }
                    if (!expMestMaterialProcessor.Run(expMest, materials))
                    {
                        throw new Exception("expMestMaterialProcessor. Rollback du lieu");
                    }
                    if (!impMestProcessor.Run(imppMest, material, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Rollback du lieu");
                    }
                    if (!materialMaterialProcessor.Run(material, ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialMaterialProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Sqls. Rollback du lieu");
                    }
                    ParseResult(ref resultData, dispense, expMest, imppMest);
                    new EventLogGenerator(EventLog.Enum.HisDispense_HuyXacNhanPhieuDongGoi).DispenseCode(dispense.DISPENSE_CODE).ExpMestCode(expMest.EXP_MEST_CODE).ImpMestCode(imppMest.IMP_MEST_CODE)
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
                this.impMestProcessor.RollbackData();
                this.expMestMaterialProcessor.RollbackData();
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
