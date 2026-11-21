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

namespace MOS.MANAGER.HisDispense.Packing.Delete
{
    class HisDispensePackingTruncate : BusinessBase
    { 
        private PackingProcessor packingProcessor;
        private ExpMestProcessor expMestProcessor;
        private ExpMestMaterialProcessor expMestMaterialProcessor;
        private ImpMestProcessor impMestProcessor;

        internal HisDispensePackingTruncate()
            : base()
        {
            this.Init();
        }

        internal HisDispensePackingTruncate(CommonParam param)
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
        }

        internal bool Run(HisPackingSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_DISPENSE dispense = null;
                HIS_EXP_MEST expMest = null;
                HIS_IMP_MEST imppMest = null;
                HisPackingTruncateCheck hisPackingTruncateCheck = new HisPackingTruncateCheck(base.param);
                HisDispenseCheck hisDispenseCheck = new HisDispenseCheck(base.param);
                if (flag && hisPackingTruncateCheck.CheckValidData(data) && hisPackingTruncateCheck.ValidDispense(data, ref dispense) && hisDispenseCheck.IsUnLock(dispense) && hisDispenseCheck.IsPacking(dispense) && hisPackingTruncateCheck.CheckExpMest(dispense, ref expMest) && hisPackingTruncateCheck.CheckImpMest(dispense, ref imppMest) && hisPackingTruncateCheck.CheckWorkPlace(data, dispense) && hisPackingTruncateCheck.CheckPermission(dispense))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!impMestProcessor.Run(imppMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Rollback du lieu");
                    }
                    if (!expMestMaterialProcessor.Run(expMest, ref sqls))
                    {
                        throw new Exception("expMestMaterialProcessor. Rollback du lieu");
                    }
                    if (!expMestProcessor.Run(expMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestProcessor. Rollback du lieu");
                    }
                    if (!packingProcessor.Run(dispense, ref sqls, ref sqlParams))
                    {
                        throw new Exception("packingProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls. Rollback du lieu");
                    }
                    new EventLogGenerator(EventLog.Enum.HisDispense_XoaPhieuDongGoi).DispenseCode(dispense.DISPENSE_CODE).ExpMestCode(expMest.EXP_MEST_CODE).ImpMestCode(imppMest.IMP_MEST_CODE)
                        .Run();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
