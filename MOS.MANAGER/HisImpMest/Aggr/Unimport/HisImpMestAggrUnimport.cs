using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.HisMediStock.PastMonthSlip;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Aggr.Unimport
{
    class HisImpMestAggrUnimport : BusinessBase
    {
        private MaterialProcessor materialProcessor;
        private MedicineProcessor medicineProcessor;
        private ImpMestProcessor impMestProcessor;

        internal HisImpMestAggrUnimport()
            : base()
        {
            this.Init();
        }

        internal HisImpMestAggrUnimport(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.materialProcessor = new MaterialProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.impMestProcessor = new ImpMestProcessor(param);
        }

        internal bool Run(HIS_IMP_MEST data, ref HIS_IMP_MEST resultData)
        {
            return this.Run(data, null, ref resultData);
        }

        /// <summary>
        /// cancelReason: ly do huy, bat buoc khi huy thuc nhap phieu cua thang da qua (60759)
        /// </summary>
        internal bool Run(HIS_IMP_MEST data, string cancelReason, ref HIS_IMP_MEST resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_IMP_MEST raw = null;
                List<HIS_IMP_MEST> childs = null;
                List<HIS_IMP_MEST_MEDICINE> impMestMedicnes = null;
                List<HIS_IMP_MEST_MATERIAL> impMestMaterials = null;
                HisImpMestCheck checker = new HisImpMestCheck(param);
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.HasNotInAggrImpMest(raw);
                valid = valid && checker.HasNotMediStockPeriod(raw);
                valid = valid && checker.IsUnLockMediStock(raw);
                valid = valid && checker.VerifyStatusForCancelImport(raw);
                valid = valid && checker.IsAggrImpMest(raw, ref childs, ref impMestMedicnes, ref impMestMaterials);
                valid = valid && checker.CheckMediStockPermission(raw, false);
                valid = valid && checker.CheckImpLoginnamePermission(raw);
                valid = valid && checker.IsUnLock(childs);
                valid = valid && checker.VerifyStatusForCancelImport(childs);
                valid = valid && checker.HasNotMediStockPeriod(childs);
                //60759: gioi han huy thuc nhap phieu cua thang da qua (dat sau kiem tra nguoi duoc huy thuc nhap hien co)
                List<PastMonthSlipData> pastSlips = null;
                string pastReason = null;
                valid = valid && new HisMediStockPastMonthSlipCheck(param).IsAllowCancel(PastMonthSlipAction.HUY_THUC_NHAP,
                    new List<PastMonthSlipData>() { HisMediStockPastMonthSlipCheck.ByImportTime(raw) },
                    cancelReason, ref pastSlips, ref pastReason);
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    if (!this.materialProcessor.Run(raw,impMestMaterials,ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialProcessor. Rollback du lieu");
                    }

                    if (!this.medicineProcessor.Run(raw, impMestMedicnes, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineProcessor. Rollback du lieu");
                    }

                    if (!this.impMestProcessor.Run(raw,childs))
                    {
                        throw new Exception("impMestProcessor. Rollback du lieu");
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls. Rollback du lieu");
                    }

                    new EventLogGenerator(EventLog.Enum.HisImpMest_HuyThucNhapPhieuNhap).ImpMestCode(raw.IMP_MEST_CODE).Run();
                    HisMediStockPastMonthSlipCheck.WriteEventLog(PastMonthSlipAction.HUY_THUC_NHAP, pastSlips, pastReason);

                    resultData = raw;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                this.impMestProcessor.RollbackData();
                this.medicineProcessor.RollbackData();
                this.materialProcessor.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
