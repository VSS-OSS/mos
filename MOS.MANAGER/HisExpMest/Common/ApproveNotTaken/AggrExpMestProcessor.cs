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
    class AggrExpMestProcessor : BusinessBase
    {
        private List<HIS_EXP_MEST> beforeExpMests = null;
        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;
        private SereServProcessor sereServProcessor;

        internal AggrExpMestProcessor()
            : base()
        {
            this.Init();
        }

        internal AggrExpMestProcessor(CommonParam param)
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

        internal bool Run(HIS_EXP_MEST aggrExpMest, List<HIS_EXP_MEST> expChildren)
        {
            bool result = false;
            try
            {
                if (aggrExpMest != null)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (aggrExpMest.IS_NOT_TAKEN.HasValue && aggrExpMest.IS_NOT_TAKEN.Value == 1)
                    {
                        return true;
                    }
                    if (aggrExpMest.EXP_MEST_STT_ID == 5)
                    {
                        return true;
                    }
                    if (!IsNotNullOrEmpty(expChildren))
                    {
                        LogSystem.Info("ExpMestCode: " + aggrExpMest.EXP_MEST_CODE + ". Khong phieu xuat con");
                        return true;
                    }
                    List<HIS_EXP_MEST> list = new List<HIS_EXP_MEST>();
                    list.Add(aggrExpMest);
                    list.AddRange(expChildren);
                    List<long> expMestIds = list.Select((HIS_EXP_MEST s) => s.ID).ToList();
                    List<HIS_EXP_MEST_MEDICINE> byExpMestIds = new HisExpMestMedicineGet().GetByExpMestIds(expMestIds);
                    List<HIS_EXP_MEST_MATERIAL> byExpMestIds2 = new HisExpMestMaterialGet().GetByExpMestIds(expMestIds);
                    if (!IsNotNullOrEmpty(byExpMestIds) && !IsNotNullOrEmpty(byExpMestIds2))
                    {
                        LogSystem.Info("ExpMestCode: " + aggrExpMest.EXP_MEST_CODE + ". Khong co chi tiet");
                        return true;
                    }
                    if (IsNotNullOrEmpty(byExpMestIds) && byExpMestIds.Exists((HIS_EXP_MEST_MEDICINE e) => e.IS_EXPORT.HasValue || (e.TH_AMOUNT.HasValue && e.TH_AMOUNT.Value > 0m)))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisExpMest_DaCoDuLieuThucXuat);
                        return false;
                    }
                    if (IsNotNullOrEmpty(byExpMestIds2) && byExpMestIds2.Exists((HIS_EXP_MEST_MATERIAL e) => e.IS_EXPORT.HasValue || (e.TH_AMOUNT.HasValue && e.TH_AMOUNT.Value > 0m)))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisExpMest_DaCoDuLieuThucXuat);
                        return false;
                    }
                    ProcessExpMest(list);
                    foreach (HIS_EXP_MEST expMest in list)
                    {
                        List<HIS_EXP_MEST_MATERIAL> materials = (IsNotNullOrEmpty(byExpMestIds2) ? byExpMestIds2.Where((HIS_EXP_MEST_MATERIAL o) => o.EXP_MEST_ID == expMest.ID).ToList() : null);
                        if (!materialProcessor.Run(expMest, materials, ref sqls, ref sqlParams))
                        {
                            throw new Exception("materialProcessor. Ket thuc nghiep vu");
                        }
                        List<HIS_EXP_MEST_MEDICINE> medicines = (IsNotNullOrEmpty(byExpMestIds) ? byExpMestIds.Where((HIS_EXP_MEST_MEDICINE o) => o.EXP_MEST_ID == expMest.ID).ToList() : null);
                        if (!medicineProcessor.Run(expMest, medicines, ref sqls, ref sqlParams))
                        {
                            throw new Exception("medicineProcessor. Ket thuc nghiep vu");
                        }
                    }
                    if (!sereServProcessor.Run(list))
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
                aggrExpMest.IS_NOT_TAKEN = null;
            }
            return result;
        }

        private void ProcessExpMest(List<HIS_EXP_MEST> expMests)
        {
            Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
            List<HIS_EXP_MEST> befores = Mapper.Map<List<HIS_EXP_MEST>>(expMests);
            expMests.ForEach(o => o.IS_NOT_TAKEN = Constant.IS_TRUE);
            if (!DAOWorker.HisExpMestDAO.UpdateList(expMests))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.CapNhatThatBai);
                throw new Exception("Cap nhat thong tin hisExpMest that bai." + LogUtil.TraceData("expMest", expMests));
            }

            this.beforeExpMests = befores;
        }

        private void Rollback()
        {
            try
            {
                if (this.beforeExpMests != null)
                {
                    if (!DAOWorker.HisExpMestDAO.UpdateList(this.beforeExpMests))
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
