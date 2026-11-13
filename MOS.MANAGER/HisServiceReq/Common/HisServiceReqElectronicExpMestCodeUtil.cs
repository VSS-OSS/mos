using HIS.ERXConnect;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisServiceReqMety;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Common
{
    /// <summary>
    /// Sinh va luu ma don thuoc dien tu (HIS_SERVICE_REQ.ELECTRONIC_EXP_MEST_CODE) cho cac don thuoc vua tao.
    /// Dinh dang: [HEIN_MEDI_ORG_CODE - dung 5 ky tu] + ERXCode.Encode(SERVICE_REQ_CODE) + "-" + [c|h|n]
    ///     c = co ban, h = huong than, n = gay nghien. Uu tien n > h > c khi don lan nhieu loai.
    /// Chi ap dung cho don thuoc: SERVICE_REQ_TYPE_ID = DONDT / DONTT / DONK.
    /// Phai chay SAU khi don + thuoc da tao (can SERVICE_REQ_CODE do trigger sinh va danh sach thuoc de phan loai).
    /// Best-effort: loi sinh/luu ma KHONG lam fail nghiep vu tao don (chi ghi log Warn).
    /// </summary>
    class HisServiceReqElectronicExpMestCodeUtil : BusinessBase
    {
        private const string LOAI_CO_BAN = "c";
        private const string LOAI_HUONG_THAN = "h";
        private const string LOAI_GAY_NGHIEN = "n";
        private const int MEDI_ORG_CODE_LENGTH = 5;

        internal HisServiceReqElectronicExpMestCodeUtil()
            : base()
        {
        }

        internal HisServiceReqElectronicExpMestCodeUtil(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// Sinh ma don dien tu cho danh sach don vua tao roi cap nhat cot ELECTRONIC_EXP_MEST_CODE.
        /// </summary>
        internal void SetElectronicCode(List<HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                if (!IsNotNullOrEmpty(serviceReqs)) return;

                // Chi xu ly don thuoc (DONDT/DONTT/DONK), da co ID + SERVICE_REQ_CODE (do trigger sinh, EF refresh lai)
                List<HIS_SERVICE_REQ> presReqs = serviceReqs.Where(o => o != null
                    && o.ID > 0
                    && !string.IsNullOrWhiteSpace(o.SERVICE_REQ_CODE)
                    && (o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                        || o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT
                        || o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK))
                    .ToList();
                if (!IsNotNullOrEmpty(presReqs)) return;

                // Lay danh sach thuoc theo tung don de phan loai c/h/n (best-effort - khong co thi coi nhu 'c')
                Dictionary<long, List<long>> medicineTypeIdsByReq = this.GetMedicineTypeIdsByServiceReq(presReqs.Select(o => o.ID).ToList());

                Dictionary<long, string> codeByReqId = new Dictionary<long, string>();
                foreach (var sr in presReqs)
                {
                    string orgCode = this.GetMediOrgCode(sr);
                    // Guard: phan giai ma (Decode) luon cat dung 5 ky tu dau -> khong dung 5 ky tu thi bo qua
                    if (string.IsNullOrWhiteSpace(orgCode) || orgCode.Length != MEDI_ORG_CODE_LENGTH)
                    {
                        LogSystem.Warn("Khong sinh duoc ma don dien tu: HEIN_MEDI_ORG_CODE thieu hoac khong dung 5 ky tu. SERVICE_REQ_CODE=" + sr.SERVICE_REQ_CODE);
                        continue;
                    }

                    long serviceReqCodeNum;
                    if (!long.TryParse(sr.SERVICE_REQ_CODE, out serviceReqCodeNum) || serviceReqCodeNum <= 0)
                    {
                        LogSystem.Warn("Khong sinh duoc ma don dien tu: SERVICE_REQ_CODE khong phai so. SERVICE_REQ_CODE=" + sr.SERVICE_REQ_CODE);
                        continue;
                    }

                    List<long> medicineTypeIds = medicineTypeIdsByReq.ContainsKey(sr.ID) ? medicineTypeIdsByReq[sr.ID] : null;
                    string typeChar = this.GetMedicineTypeChar(medicineTypeIds);

                    codeByReqId[sr.ID] = orgCode + ERXCode.Encode(serviceReqCodeNum) + "-" + typeChar;
                }

                if (!IsNotNullOrEmpty(codeByReqId.Keys.ToList())) return;

                // Nap raw theo ID roi chi cap nhat cot ELECTRONIC_EXP_MEST_CODE (giu nguyen cac cot khac)
                List<HIS_SERVICE_REQ> listRaw = new List<HIS_SERVICE_REQ>();
                if (!new HisServiceReqCheck(param).VerifyIds(codeByReqId.Keys.ToList(), listRaw))
                {
                    LogSystem.Warn("Khong nap duoc HIS_SERVICE_REQ de luu ma don dien tu. IDs=" + string.Join(",", codeByReqId.Keys));
                    return;
                }
                foreach (var raw in listRaw)
                {
                    if (codeByReqId.ContainsKey(raw.ID))
                    {
                        raw.ELECTRONIC_EXP_MEST_CODE = codeByReqId[raw.ID];
                    }
                }
                if (!DAOWorker.HisServiceReqDAO.UpdateList(listRaw))
                {
                    LogSystem.Warn("Luu ma don dien tu (ELECTRONIC_EXP_MEST_CODE) that bai. IDs=" + string.Join(",", codeByReqId.Keys));
                }
            }
            catch (Exception ex)
            {
                // Best-effort: khong nem loi de tranh rollback nghiep vu tao don
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gom danh sach MEDICINE_TYPE_ID theo tung SERVICE_REQ_ID de phan loai c/h/n.
        /// Phai lay tu 2 nguon vi thuoc luu o 2 noi khac nhau:
        ///   - Ke NGOAI kho (va don phu): HIS_SERVICE_REQ_METY.MEDICINE_TYPE_ID
        ///   - Ke TRONG kho (xuat kho, co bean): HIS_EXP_MEST_MEDICINE.TDL_MEDICINE_TYPE_ID
        ///     (thuoc lay tu kho KHONG tao HIS_SERVICE_REQ_METY nen neu chi doc METY se bi default 'c').
        /// </summary>
        private Dictionary<long, List<long>> GetMedicineTypeIdsByServiceReq(List<long> serviceReqIds)
        {
            Dictionary<long, List<long>> result = new Dictionary<long, List<long>>();
            try
            {
                // Nguon 1: don ke ngoai kho + don phu -> HIS_SERVICE_REQ_METY
                List<HIS_SERVICE_REQ_METY> meties = new HisServiceReqMetyGet().GetByServiceReqIds(serviceReqIds);
                if (IsNotNullOrEmpty(meties))
                {
                    foreach (var m in meties.Where(o => o.MEDICINE_TYPE_ID.HasValue))
                    {
                        this.AddMedicineTypeId(result, m.SERVICE_REQ_ID, m.MEDICINE_TYPE_ID.Value);
                    }
                }

                // Nguon 2: don ke trong kho (xuat kho) -> HIS_EXP_MEST_MEDICINE.TDL_MEDICINE_TYPE_ID
                HisExpMestMedicineFilterQuery expFilter = new HisExpMestMedicineFilterQuery();
                expFilter.TDL_SERVICE_REQ_IDs = serviceReqIds;
                List<HIS_EXP_MEST_MEDICINE> expMedicines = new HisExpMestMedicineGet().Get(expFilter);
                if (IsNotNullOrEmpty(expMedicines))
                {
                    foreach (var e in expMedicines.Where(o => o.TDL_SERVICE_REQ_ID.HasValue && o.TDL_MEDICINE_TYPE_ID.HasValue))
                    {
                        this.AddMedicineTypeId(result, e.TDL_SERVICE_REQ_ID.Value, e.TDL_MEDICINE_TYPE_ID.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Them 1 MEDICINE_TYPE_ID vao dictionary theo SERVICE_REQ_ID (tranh trung).
        /// </summary>
        private void AddMedicineTypeId(Dictionary<long, List<long>> result, long serviceReqId, long medicineTypeId)
        {
            if (!result.ContainsKey(serviceReqId))
            {
                result[serviceReqId] = new List<long>();
            }
            if (!result[serviceReqId].Contains(medicineTypeId))
            {
                result[serviceReqId].Add(medicineTypeId);
            }
        }

        /// <summary>
        /// Ma co so KCB (HEIN_MEDI_ORG_CODE) theo chi nhanh cua khoa yeu cau.
        /// </summary>
        private string GetMediOrgCode(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                var department = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.REQUEST_DEPARTMENT_ID);
                if (department == null) return null;
                var branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == department.BRANCH_ID);
                return branch != null ? branch.HEIN_MEDI_ORG_CODE : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Ky tu loai thuoc: n = gay nghien, h = huong than, c = con lai. Uu tien n > h > c.
        /// </summary>
        private string GetMedicineTypeChar(List<long> medicineTypeIds)
        {
            if (IsNotNullOrEmpty(medicineTypeIds))
            {
                if (HisMedicineTypeCFG.GAY_NGHIEN_IDs != null
                    && medicineTypeIds.Any(id => HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(id)))
                {
                    return LOAI_GAY_NGHIEN;
                }
                if (HisMedicineTypeCFG.HUONG_THAN_IDs != null
                    && medicineTypeIds.Any(id => HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(id)))
                {
                    return LOAI_HUONG_THAN;
                }
            }
            return LOAI_CO_BAN;
        }
    }
}
