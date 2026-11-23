using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.Common.ApproveNotTaken
{
    class ExpMestProcessor : BusinessBase
    {
        private HIS_EXP_MEST beforeExpMest = null;
        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;
        private SereServProcessor sereServProcessor;

        internal ExpMestProcessor()
            : base()
        {
            this.Init();
        }

        internal ExpMestProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.medicineProcessor = new MedicineProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.sereServProcessor = new SereServProcessor(param);
        }

        internal bool Run(HIS_EXP_MEST expMest)
        {
            bool result = false;
            try
            {
                if (expMest != null)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (expMest.IS_NOT_TAKEN.HasValue && expMest.IS_NOT_TAKEN.Value == 1)
                    {
                        return true;
                    }
                    if (expMest.EXP_MEST_STT_ID == 5)
                    {
                        return true;
                    }
                    List<HIS_EXP_MEST_MEDICINE> byExpMestId = new HisExpMestMedicineGet().GetByExpMestId(expMest.ID);
                    List<HIS_EXP_MEST_MATERIAL> byExpMestId2 = new HisExpMestMaterialGet().GetByExpMestId(expMest.ID);
                    if (!IsNotNullOrEmpty(byExpMestId) && !IsNotNullOrEmpty(byExpMestId2))
                    {
                        LogSystem.Info("ExpMestCode: " + expMest.EXP_MEST_CODE + ". Khong co chi tiet");
                        return true;
                    }
                    if (IsNotNullOrEmpty(byExpMestId) && byExpMestId.Exists((HIS_EXP_MEST_MEDICINE e) => e.IS_EXPORT.HasValue || (e.TH_AMOUNT.HasValue && e.TH_AMOUNT.Value > 0m)))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisExpMest_DaCoDuLieuThucXuat);
                        return false;
                    }
                    if (IsNotNullOrEmpty(byExpMestId2) && byExpMestId2.Exists((HIS_EXP_MEST_MATERIAL e) => e.IS_EXPORT.HasValue || (e.TH_AMOUNT.HasValue && e.TH_AMOUNT.Value > 0m)))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisExpMest_DaCoDuLieuThucXuat);
                        return false;
                    }
                    ProcessExpMest(expMest);
                    if (!materialProcessor.Run(expMest, byExpMestId2, ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialProcessor. Ket thuc nghiep vu");
                    }
                    if (!medicineProcessor.Run(expMest, byExpMestId, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineProcessor. Ket thuc nghiep vu");
                    }
                    if (!sereServProcessor.Run(expMest))
                    {
                        throw new Exception("sereServProcessor. Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                Rollback();
                result = false;
                expMest.IS_NOT_TAKEN = null;
            }
            return result;
        }

        private void ProcessExpMest(HIS_EXP_MEST expMest)
        {
            Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
            HIS_EXP_MEST before = Mapper.Map<HIS_EXP_MEST>(expMest);
            expMest.IS_NOT_TAKEN = Constant.IS_TRUE;
            if (!DAOWorker.HisExpMestDAO.Update(expMest))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.CapNhatThatBai);
                throw new Exception("Cap nhat thong tin hisExpMest that bai." + LogUtil.TraceData("expMest", expMest));
            }
            this.beforeExpMest = before;
        }

        private void Rollback()
        {
            try
            {
                if (this.beforeExpMest != null)
                {
                    if (!DAOWorker.HisExpMestDAO.Update(this.beforeExpMest))
                    {
                        LogSystem.Error("Rollback du lieu that bai. Kiem tra lai du lieu");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
