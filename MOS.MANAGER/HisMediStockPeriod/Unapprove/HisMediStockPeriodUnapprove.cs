using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisMediStockPeriod.Unapprove
{
    class HisMediStockPeriodUnapprove : BusinessBase
    {
        private MediStockPeriodProcessor mediStockPeriodProcessor;
        private ExpMedicineProcessor expMedicineProcessor;
        private ExpMaterialProcessor expMaterialProcessor;
        private ExpMestMetyReqProcessor expMestMetyReqProcessor;
        private ExpMestMatyReqProcessor expMestMatyReqProcessor;
        private ExpMestProcessor expMestProcessor;
        private ImpMedicineProcessor impMedicineProcessor;
        private ImpMaterialProcessor impMaterialProcessor;
        private ImpMestProcessor impMestProcessor;


        internal HisMediStockPeriodUnapprove()
            : base()
        {
            this.Init();
        }

        internal HisMediStockPeriodUnapprove(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.mediStockPeriodProcessor = new MediStockPeriodProcessor(param);
            this.expMaterialProcessor = new ExpMaterialProcessor(param);
            this.expMedicineProcessor = new ExpMedicineProcessor(param);
            this.expMestMatyReqProcessor = new ExpMestMatyReqProcessor(param);
            this.expMestMetyReqProcessor = new ExpMestMetyReqProcessor(param);
            this.expMestProcessor = new ExpMestProcessor(param);
            this.impMaterialProcessor = new ImpMaterialProcessor(param);
            this.impMedicineProcessor = new ImpMedicineProcessor(param);
            this.impMestProcessor = new ImpMestProcessor(param);
        }

        internal bool Run(HisMestPeriodApproveSDO data, ref HIS_MEDI_STOCK_PERIOD resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_MEDI_STOCK_PERIOD data2 = null;
                HIS_EXP_MEST expMest = null;
                HIS_IMP_MEST impMest = null;
                WorkPlaceSDO workPlace = null;
                HisMediStockPeriodUnapproveCheck hisMediStockPeriodUnapproveCheck = new HisMediStockPeriodUnapproveCheck(base.param);
                HisMediStockPeriodCheck hisMediStockPeriodCheck = new HisMediStockPeriodCheck(base.param);
                if (flag && hisMediStockPeriodCheck.VerifyRequireField(data) && hisMediStockPeriodCheck.VerifyId(data.MediStockPeriodId, ref data2) && hisMediStockPeriodCheck.IsUnLock(data2) && hisMediStockPeriodCheck.IsApprove(data2) && HasWorkPlaceInfo(data.WorkingRoomId, ref workPlace) && hisMediStockPeriodCheck.VerifyWokingInStock(data2, workPlace) && hisMediStockPeriodUnapproveCheck.ValidData(data2, ref expMest, ref impMest) && hisMediStockPeriodUnapproveCheck.VerifyExpMest(expMest) && hisMediStockPeriodUnapproveCheck.VerifyImpMest(impMest))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!mediStockPeriodProcessor.Run(data2))
                    {
                        throw new Exception("mediStockPeriodProcessor. Ket thuc nghiep vu");
                    }
                    if (!expMedicineProcessor.Run(expMest, ref sqls))
                    {
                        throw new Exception("expMedicineProcessor. Ket thuc nghiep vu");
                    }
                    if (!expMaterialProcessor.Run(expMest, ref sqls))
                    {
                        throw new Exception("expMaterialProcessor. Ket thuc nghiep vu");
                    }
                    if (!expMestMetyReqProcessor.Run(expMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestMetyReqProcessor. Ket thuc nghiep vu");
                    }
                    if (!expMestMatyReqProcessor.Run(expMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestMetyReqProcessor. Ket thuc nghiep vu");
                    }
                    if (!expMestProcessor.Run(expMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("expMestProcessor. Ket thuc nghiep vu");
                    }
                    if (!impMedicineProcessor.Run(impMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMedicineProcessor. Ket thuc nghiep vu");
                    }
                    if (!impMaterialProcessor.Run(impMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMaterialProcessor. Ket thuc nghiep vu");
                    }
                    if (!impMestProcessor.Run(impMest, ref sqls, ref sqlParams))
                    {
                        throw new Exception("impMestProcessor. Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Sql: " + sqls.ToString());
                    }
                    result = true;
                    resultData = data2;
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
            this.mediStockPeriodProcessor.Rollback();
        }
    }
}
