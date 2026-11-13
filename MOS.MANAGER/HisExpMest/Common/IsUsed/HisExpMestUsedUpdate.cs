using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.TestInfo;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Common.IsUsed
{
    class HisExpMestUsedUpdate : BusinessBase
    {
        private HisExpMestMedicineUpdate hisExpMestMedicineUpdate;
        private HisExpMestMaterialUpdate hisExpMestMaterialUpdate;

        internal HisExpMestUsedUpdate()
            : base()
        {
            this.Init();
        }

        internal HisExpMestUsedUpdate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMestMedicineUpdate = new HisExpMestMedicineUpdate(param);
            this.hisExpMestMaterialUpdate = new HisExpMestMaterialUpdate(param);
        }

        internal bool Run(HisExpMestUsedSDO data, ref HisExpMestUsedResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_EXP_MEST_MEDICINE> MedicinelistRaw = new List<HIS_EXP_MEST_MEDICINE>();
                List<HIS_EXP_MEST_MATERIAL> MateriallistRaw = new List<HIS_EXP_MEST_MATERIAL>();
                HisExpMestUsedUpdateCheck checker = new HisExpMestUsedUpdateCheck(param);
                HisExpMestMedicineCheck medichecker = new HisExpMestMedicineCheck(param);
                HisExpMestMaterialCheck matechecker = new HisExpMestMaterialCheck(param);
                valid = valid && checker.ValidData(data);
                valid = valid && medichecker.VerifyIds(data.ExpMedicineIds, MedicinelistRaw);
                valid = valid && matechecker.VerifyIds(data.ExpMaterialIds, MateriallistRaw);
                if (valid)
                {
                    this.ProcessExpMesMedicine(MedicinelistRaw, data.UsedTime);
                    this.ProcessExpMesMaterial(MateriallistRaw, data.UsedTime);
                    this.PassResult(MedicinelistRaw, MateriallistRaw, ref resultData);

                    List<long> expMestIds = new List<long>();
                    if (IsNotNullOrEmpty(MedicinelistRaw))
                    {
                        expMestIds.AddRange(MedicinelistRaw.Select(o => o.EXP_MEST_ID ?? 0).ToList());
                    }
                    if (IsNotNullOrEmpty(MateriallistRaw))
                    {
                        expMestIds.AddRange(MateriallistRaw.Select(o => o.EXP_MEST_ID ?? 0).ToList());
                    }
                    List<V_HIS_EXP_MEST> expMests = new HisExpMestGet().GetViewByIds(expMestIds);
                    if (IsNotNullOrEmpty(expMests))
                    {
                        foreach (V_HIS_EXP_MEST exp in expMests)
                        {
                            new EventLogGenerator(EventLog.Enum.HisExpMest_DanhDauTrangThaiSuDungCuaPhieuXuatThuocVatTu)
                                .TreatmentCode(exp.TDL_TREATMENT_CODE)
                                .ServiceReqCode(exp.TDL_SERVICE_REQ_CODE)
                                .ExpMestCode(exp.EXP_MEST_CODE).Run();
                        }
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollBack();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessExpMesMedicine(List<HIS_EXP_MEST_MEDICINE> MedicinelistRaw, long? UsedTime)
        {
            if (IsNotNullOrEmpty(MedicinelistRaw))
            {
                Mapper.CreateMap<List<HIS_EXP_MEST_MEDICINE>, List<HIS_EXP_MEST_MEDICINE>>();
                List<HIS_EXP_MEST_MEDICINE> listBefore = Mapper.Map<List<HIS_EXP_MEST_MEDICINE>>(MedicinelistRaw);
                foreach (var item in MedicinelistRaw)
                {
                    item.IS_USED = Constant.IS_TRUE;
                    item.MORNING_IS_USED = !String.IsNullOrWhiteSpace(item.MORNING) && CommonUtil.ParseNumericExpression(item.MORNING) > 0 ? (short?)Constant.IS_TRUE : null;
                    item.NOON_IS_USED = !String.IsNullOrWhiteSpace(item.NOON) && CommonUtil.ParseNumericExpression(item.NOON) > 0 ? (short?)Constant.IS_TRUE : null;
                    item.AFTERNOON_IS_USED = !String.IsNullOrWhiteSpace(item.AFTERNOON) && CommonUtil.ParseNumericExpression(item.AFTERNOON) > 0 ? (short?)Constant.IS_TRUE : null;
                    item.EVENING_IS_USED = !String.IsNullOrWhiteSpace(item.EVENING) && CommonUtil.ParseNumericExpression(item.EVENING) > 0 ? (short?)Constant.IS_TRUE : null;
                    if (UsedTime.HasValue)
                    {
                        item.USED_TIME = UsedTime.Value;
                    }
                }
                if (!this.hisExpMestMedicineUpdate.UpdateList(MedicinelistRaw, listBefore))
                {
                    throw new Exception("hisExpMestMedicineUpdate. ket thuc nghiep vu");
                }
            }
        }

        private void ProcessExpMesMaterial(List<HIS_EXP_MEST_MATERIAL> MateriallistRaw, long? UsedTime)
        {
            if (IsNotNullOrEmpty(MateriallistRaw))
            {
                Mapper.CreateMap<List<HIS_EXP_MEST_MATERIAL>, List<HIS_EXP_MEST_MATERIAL>>();
                List<HIS_EXP_MEST_MATERIAL> listBefore = Mapper.Map<List<HIS_EXP_MEST_MATERIAL>>(MateriallistRaw);
                MateriallistRaw.ForEach(o =>{
                    o.IS_USED = Constant.IS_TRUE;
                    if (UsedTime.HasValue)
                    {
                        o.USED_TIME = UsedTime.Value;
                    }
                });
                MateriallistRaw.ForEach(o => o.IS_USED = Constant.IS_TRUE);

                if (!this.hisExpMestMaterialUpdate.UpdateList(MateriallistRaw, listBefore))
                {
                    throw new Exception("hisExpMestMedicineUpdate. ket thuc nghiep vu");
                }
            }
        }

        private void PassResult(List<HIS_EXP_MEST_MEDICINE> MedicinelistRaw, List<HIS_EXP_MEST_MATERIAL> MateriallistRaw, ref HisExpMestUsedResultSDO resultData)
        {
            List<long> medicineIds = IsNotNullOrEmpty(MedicinelistRaw) ? MedicinelistRaw.Select(o => o.ID).ToList() : null;
            List<long> materialIds = IsNotNullOrEmpty(MateriallistRaw) ? MateriallistRaw.Select(o => o.ID).ToList() : null;
            resultData = new HisExpMestUsedResultSDO();
            resultData.ExpMedicines = IsNotNullOrEmpty(medicineIds) ? new HisExpMestMedicineGet().GetByIds(medicineIds) : null;
            resultData.ExpMaterials = IsNotNullOrEmpty(materialIds) ? new HisExpMestMaterialGet().GetByIds(materialIds) : null;
        }

        private void RollBack()
        {
            this.hisExpMestMedicineUpdate.RollbackData();
            this.hisExpMestMaterialUpdate.RollbackData();
        }
    }
}
