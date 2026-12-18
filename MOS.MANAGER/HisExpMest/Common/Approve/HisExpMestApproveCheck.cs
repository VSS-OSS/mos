using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMestBlood;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.Token;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMestMetyReq;
using MOS.MANAGER.HisExpMestMatyReq;
using MOS.MANAGER.HisExpMestBltyReq;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using MOS.MANAGER.HisMedicine;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMaterialBean;

namespace MOS.MANAGER.HisExpMest.Common.Approve
{
    partial class HisExpMestApproveCheck : BusinessBase
    {
        //cac trang thai cho phep duyet
        private static List<long> ALLOW_STT_IDs = new List<long>(){
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE
        };

        internal HisExpMestApproveCheck()
            : base()
        {

        }

        internal HisExpMestApproveCheck(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool ValidateData(HisExpMestApproveSDO data, HIS_EXP_MEST expMest, ref List<HIS_EXP_MEST_METY_REQ> metyReqs, ref List<HIS_EXP_MEST_MATY_REQ> matyReqs, ref List<HIS_EXP_MEST_BLTY_REQ> bltyReqs)
        {
            bool valid = true;
            try
            {
                //Voi cac loai duyet co tao y/c thi phai truyen len thong tin duyet
                if (HisExpMestConstant.HAS_REQ_EXP_MEST_TYPE_IDs.Contains(expMest.EXP_MEST_TYPE_ID) && expMest.IS_REQUEST_BY_PACKAGE != Constant.IS_TRUE && !IsNotNullOrEmpty(data.Materials) && !IsNotNullOrEmpty(data.Medicines) && !IsNotNullOrEmpty(data.Bloods) && !IsNotNullOrEmpty(data.SerialNumbers))
                {
                    throw new ArgumentNullException("data.Materials, data.Medicines, data.Bloods, data.SerialNumbers null");
                }

                valid = valid && this.HasNoDuplicate(data, expMest);
                valid = valid && this.IsValidOdd(data);
                valid = valid && this.HasRequest(data, expMest, ref metyReqs, ref matyReqs, ref bltyReqs);
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsAllowed(HisExpMestApproveSDO data, bool isAuto, ref HIS_EXP_MEST expMest)
        {
            try
            {
                var tmp = new HisExpMestGet().GetById(data.ExpMestId);
                if (tmp == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("exp_mest_id ko hop le");
                    return false;
                }

                if (!(HisExpMestConstant.HAS_REQ_EXP_MEST_TYPE_IDs.Contains(tmp.EXP_MEST_TYPE_ID) || HisExpMestConstant.NOT_HAS_REQ_EXP_MEST_TYPE_IDs.Contains(tmp.EXP_MEST_TYPE_ID)))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Loai xuat nay ko cho phep duyet. EXP_MEST_TYPE_ID: " + tmp.EXP_MEST_TYPE_ID + "ALLOW EXP_MEST_TYPE_IDs: " + HisExpMestConstant.HAS_REQ_EXP_MEST_TYPE_IDs.ToString() + "," + HisExpMestConstant.NOT_HAS_REQ_EXP_MEST_TYPE_IDs.ToString());
                    return false;
                }

                if (!ALLOW_STT_IDs.Contains(tmp.EXP_MEST_STT_ID))
                {
                    string sttName = HisExpMestSttCFG.DATA.Where(o => o.ID == tmp.EXP_MEST_STT_ID).Select(o => o.EXP_MEST_STT_NAME).FirstOrDefault();
                    List<string> allowSttNames = HisExpMestSttCFG.DATA.Where(o => ALLOW_STT_IDs.Contains(o.ID)).Select(o => o.EXP_MEST_STT_NAME).ToList();
                    string allowSttNameStr = string.Join(",", allowSttNames);

                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_PhieuXuatDangOTrangThaiKhongChoPhepDuyet, sttName, allowSttNameStr);
                    return false;
                }

                if (tmp.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL || tmp.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Error("Loai phieu xuat la phieu tong hop (phieu linh). Khong duoc thuc hien chuc nang nay");
                    return false;
                }

                //Neu tu dong duyet thi khong check phong lam viec
                if (!isAuto)
                {

                    WorkPlaceSDO workPlace = TokenManager.GetWorkPlace(data.ReqRoomId);
                    if (workPlace == null || workPlace.MediStockId != tmp.MEDI_STOCK_ID)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_BanDangKhongTruyCapVaoKhoXuatKhongChoPhepThucHien);
                        return false;
                    }
                }
                expMest = tmp;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return true;
        }

        /// <summary>
        /// Kiem tra xem da vuot qua so luong da duyet hay chua
        /// </summary>
        /// <param name="metyReqs"></param>
        /// <param name="matyReqs"></param>
        /// <param name="bltyReqs"></param>
        /// <returns></returns>
        internal bool IsNotApprovalAmountExceed(HisExpMestApproveSDO data, List<HIS_EXP_MEST_METY_REQ> metyReqs, List<HIS_EXP_MEST_MATY_REQ> matyReqs, List<HIS_EXP_MEST_BLTY_REQ> bltyReqs)
        {
            try
            {
                return this.IsNotApprovalAmountMedicineExceed(data.Medicines, metyReqs)
                    && this.IsNotApprovalAmountMaterialExceed(data.Materials, matyReqs)
                    && this.IsNotApprovalAmountMaterialReuseExceed(data.SerialNumbers, matyReqs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        private bool IsNotApprovalAmountMedicineExceed(List<ExpMedicineTypeSDO> medicines, List<HIS_EXP_MEST_METY_REQ> metyReqs)
        {
            if (IsNotNullOrEmpty(medicines) && IsNotNullOrEmpty(metyReqs))
            {
                foreach (HIS_EXP_MEST_METY_REQ mety in metyReqs)
                {
                    // Tinh tong so luong duyet cua tat ca cac dong co cung ExpMestMetyReqId (bao gom ca co lo va khong co lo)
                    decimal totalApprovalAmount = medicines.Where(o => o.ExpMestMetyReqId == mety.ID).Sum(o => o.Amount);
                    if (totalApprovalAmount > 0 && ((mety.DD_AMOUNT ?? 0) + totalApprovalAmount) > mety.AMOUNT)
                    {
                        HIS_MEDICINE_TYPE medicineType = HisMedicineTypeCFG.DATA.Where(o => o.ID == mety.MEDICINE_TYPE_ID).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_SoLuongDuyetVuotQuaSoLuongYeuCau, medicineType.MEDICINE_TYPE_NAME);
                        return false;
                    }
                }
            }
            return true;
        }

        private bool IsNotApprovalAmountMaterialExceed(List<ExpMaterialTypeSDO> materials, List<HIS_EXP_MEST_MATY_REQ> matyReqs)
        {
            if (IsNotNullOrEmpty(materials) && IsNotNullOrEmpty(matyReqs))
            {
                foreach (HIS_EXP_MEST_MATY_REQ mety in matyReqs)
                {
                    // Tinh tong so luong duyet cua tat ca cac dong co cung ExpMestMatyReqId (bao gom ca co lo va khong co lo)
                    decimal totalApprovalAmount = materials.Where(o => o.ExpMestMatyReqId == mety.ID).Sum(o => o.Amount);
                    if (totalApprovalAmount > 0 && ((mety.DD_AMOUNT ?? 0) + totalApprovalAmount) > mety.AMOUNT)
                    {
                        HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA.Where(o => o.ID == mety.MATERIAL_TYPE_ID).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_SoLuongDuyetVuotQuaSoLuongYeuCau, materialType.MATERIAL_TYPE_NAME);
                        return false;
                    }
                }
            }
            return true;
        }

        private bool IsNotApprovalAmountMaterialReuseExceed(List<PresMaterialBySerialNumberSDO> materials, List<HIS_EXP_MEST_MATY_REQ> matyReqs)
        {
            if (IsNotNullOrEmpty(materials) && IsNotNullOrEmpty(matyReqs))
            {
                foreach (HIS_EXP_MEST_MATY_REQ mety in matyReqs)
                {
                    //cac loai phieu xuat thuong (ko phai la don thuoc) thi 1 phieu xuat ko co 2 vat tu giong nhau
                    List<PresMaterialBySerialNumberSDO> sdos = materials.Where(o => o.ExpMestMatyReqId == mety.ID).ToList();
                    decimal amount = sdos != null ? ((decimal)sdos.Count) : (decimal)0;
                    if (amount > 0 && ((mety.DD_AMOUNT ?? 0) + amount) > mety.AMOUNT)
                    {
                        HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA.Where(o => o.ID == mety.MATERIAL_TYPE_ID).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_SoLuongDuyetVuotQuaSoLuongYeuCau, materialType.MATERIAL_TYPE_NAME);
                        return false;
                    }
                }
            }
            return true;
        }

        private bool HasRequest(HisExpMestApproveSDO data, HIS_EXP_MEST expMest, ref List<HIS_EXP_MEST_METY_REQ> metyReqs, ref List<HIS_EXP_MEST_MATY_REQ> matyReqs, ref List<HIS_EXP_MEST_BLTY_REQ> bltyReqs)
        {
            try
            {
                if (IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.SerialNumbers) || expMest.IS_REQUEST_BY_PACKAGE == Constant.IS_TRUE)
                {
                    var reqs = new HisExpMestMatyReqGet().GetByExpMestId(data.ExpMestId);

                    //Neu ko phai la xuat chuyen ko thi moi cho phep duyet loai thuoc ko co trong yeu cau
                    if (expMest.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__CK
                        && expMest.IS_REQUEST_BY_PACKAGE != Constant.IS_TRUE)
                    {
                        var hasNoReqs = data.Materials != null ? data.Materials.Where(o => reqs == null
                        || !reqs.Exists(t => o.ExpMestMatyReqId.HasValue && t.ID == o.ExpMestMatyReqId.Value)).ToList() : null;
                        if (IsNotNullOrEmpty(hasNoReqs))
                        {
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            throw new Exception("Ton tai du lieu duyet vat tu khong co yeu cau tuong ung: " + LogUtil.TraceData("hasNoReqs", hasNoReqs));
                        }

                        var noReqSeris = data.SerialNumbers != null ? data.SerialNumbers.Where(o => reqs == null
                        || !reqs.Exists(t => o.ExpMestMatyReqId.HasValue && t.ID == o.ExpMestMatyReqId.Value)).ToList() : null;
                        if (IsNotNullOrEmpty(noReqSeris))
                        {
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            throw new Exception("Ton tai du lieu duyet vat tu tai du dung khong co yeu cau tuong ung: " + LogUtil.TraceData("noReqSeris", noReqSeris));
                        }
                    }
                    matyReqs = reqs;
                }

                if (IsNotNullOrEmpty(data.Medicines) || expMest.IS_REQUEST_BY_PACKAGE == Constant.IS_TRUE)
                {
                    var reqs = new HisExpMestMetyReqGet().GetByExpMestId(data.ExpMestId);

                    //Neu ko phai la xuat chuyen ko thi moi cho phep duyet loai thuoc ko co trong yeu cau
                    if (expMest.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__CK
                        && expMest.IS_REQUEST_BY_PACKAGE != Constant.IS_TRUE)
                    {
                        var hasNoReqs = data.Medicines.Where(o => reqs == null
                            || !reqs.Exists(t => o.ExpMestMetyReqId.HasValue && t.ID == o.ExpMestMetyReqId.Value)).ToList();
                        if (IsNotNullOrEmpty(hasNoReqs))
                        {
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            throw new Exception("Ton tai du lieu duyet thuoc khong co yeu cau tuong ung: " + LogUtil.TraceData("hasNoReqs", hasNoReqs));
                        }
                    }
                    metyReqs = reqs;
                }

                if (IsNotNullOrEmpty(data.Bloods))
                {
                    var reqs = new HisExpMestBltyReqGet().GetByExpMestId(data.ExpMestId);
                    var hasNoReqs = data.Bloods.Where(o => reqs == null
                        || !reqs.Exists(t => o.ExpMestBltyReqId.HasValue && t.ID == o.ExpMestBltyReqId.Value)).ToList();
                    if (IsNotNullOrEmpty(hasNoReqs))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Ton tai du lieu duyet mau khong co yeu cau tuong ung: " + LogUtil.TraceData("hasNoReqs", hasNoReqs));
                    }
                    bltyReqs = reqs;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool HasNoDuplicate(HisExpMestApproveSDO data, HIS_EXP_MEST expMest)
        {
            try
            {
                if (IsNotNullOrEmpty(data.Materials) && (expMest.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BCS))
                {
                    // Cho phep trung MaterialTypeId neu co MaterialId khac nhau (chi dinh lo cu the)
                    var duplicateMaterials = data.Materials
                        .GroupBy(o => new { o.MaterialTypeId, o.MaterialId })
                        .Where(g => g.Count() > 1)
                        .ToList();
                    if (duplicateMaterials.Any())
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Du lieu truyen len chua 2 material_type_id + material_id trung nhau");
                    }

                    // Nhung dong khong co MaterialId thi MaterialTypeId phai duy nhat
                    var noLotMaterials = data.Materials.Where(o => !o.MaterialId.HasValue).ToList();
                    if (noLotMaterials.Select(o => o.MaterialTypeId).Distinct().Count() != noLotMaterials.Count)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Du lieu truyen len chua 2 material_type_id trung nhau (khong co thong tin lo)");
                    }
                }

                if (IsNotNullOrEmpty(data.Medicines) && (expMest.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BCS))
                {
                    // Cho phep trung MedicineTypeId neu co MedicineId khac nhau (chi dinh lo cu the)
                    var duplicateMedicines = data.Medicines
                        .GroupBy(o => new { o.MedicineTypeId, o.MedicineId })
                        .Where(g => g.Count() > 1)
                        .ToList();
                    if (duplicateMedicines.Any())
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Du lieu truyen len chua 2 medicine_type_id + medicine_id trung nhau");
                    }

                    // Nhung dong khong co MedicineId thi MedicineTypeId phai duy nhat
                    var noLotMedicines = data.Medicines.Where(o => !o.MedicineId.HasValue).ToList();
                    if (noLotMedicines.Select(o => o.MedicineTypeId).Distinct().Count() != noLotMedicines.Count)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Du lieu truyen len chua 2 medicine_type_id trung nhau (khong co thong tin lo)");
                    }
                }

                if (IsNotNullOrEmpty(data.Bloods))
                {
                    if (data.Bloods.Select(o => o.BloodId).Distinct().Count() != data.Bloods.Count)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Du lieu truyen len chua 2 BloodId trung nhau");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsValidOdd(HisExpMestApproveSDO data)
        {
            try
            {
                List<string> notAllowOdds = new List<string>();
                if (IsNotNullOrEmpty(data.Materials))
                {
                    var tmp = HisMaterialTypeCFG.DATA
                        .Where(o => data.Materials.GroupBy(g => g.MaterialTypeId).ToList().Exists(t => t.Key == o.ID && Math.Ceiling(t.Sum(s => s.Amount)) - t.Sum(s => s.Amount) > 0) && o.IS_ALLOW_EXPORT_ODD != MOS.UTILITY.Constant.IS_TRUE).Select(o => o.MATERIAL_TYPE_NAME).ToList();
                    if (IsNotNullOrEmpty(tmp))
                    {
                        notAllowOdds.AddRange(tmp);
                    }
                }
                if (IsNotNullOrEmpty(data.Medicines))
                {
                    List<string> tmp = HisMedicineTypeCFG.DATA
                        .Where(o => data.Medicines.GroupBy(g => g.MedicineTypeId).ToList().Exists(t => t.Key == o.ID && Math.Ceiling(t.Sum(s => s.Amount)) - t.Sum(s => s.Amount) > 0) && o.IS_ALLOW_EXPORT_ODD != MOS.UTILITY.Constant.IS_TRUE).Select(o => o.MEDICINE_TYPE_NAME).ToList();
                    if (IsNotNullOrEmpty(tmp))
                    {
                        notAllowOdds.AddRange(tmp);
                    }
                }

                if (IsNotNullOrEmpty(notAllowOdds))
                {
                    string nameStr = string.Join(",", notAllowOdds);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_ThuocVatTuKhongChoPhepXuatLe, nameStr);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        //HTBC-287: don tu truc chi cap nhat thong tin duyet len cac dong co san.
        //Dong chua xuat nhung con EXP_TIME cu se vi pham HIS_EXP_MEST_MEDICINE_CHK10 (EXP_TIME >= APPROVAL_TIME) => bao ro dong.
        //Dong chua xuat khong con giu du bean thi thuc xuat se loi => bao ro dong.
        internal bool IsValidCabinetLines(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATERIAL> materials)
        {
            try
            {
                if (expMest == null || expMest.EXP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DTT)
                {
                    return true;
                }

                List<string> hasExpInfo = new List<string>();
                List<string> lackBean = new List<string>();

                List<HIS_EXP_MEST_MEDICINE> mediLines = medicines != null ? medicines.Where(o => o.IS_EXPORT != Constant.IS_TRUE).ToList() : null;
                if (IsNotNullOrEmpty(mediLines))
                {
                    List<V_HIS_MEDICINE> mediInfos = new HisMedicineGet().GetViewByIds(mediLines.Where(o => o.MEDICINE_ID.HasValue).Select(o => o.MEDICINE_ID.Value).Distinct().ToList());
                    List<HIS_MEDICINE_BEAN> beans = new HisMedicineBeanGet().GetByExpMestMedicineIds(mediLines.Select(o => o.ID).ToList());
                    foreach (HIS_EXP_MEST_MEDICINE line in mediLines)
                    {
                        V_HIS_MEDICINE info = mediInfos != null ? mediInfos.FirstOrDefault(o => o.ID == line.MEDICINE_ID) : null;
                        string name = info != null ? string.Format("{0} - {1}", info.MEDICINE_TYPE_NAME, info.PACKAGE_NUMBER) : line.ID.ToString();
                        decimal beanAmount = beans != null ? beans.Where(o => o.EXP_MEST_MEDICINE_ID == line.ID).Sum(o => o.AMOUNT) : 0;
                        if (line.EXP_TIME.HasValue)
                        {
                            hasExpInfo.Add(name);
                        }
                        else if (beanAmount != line.AMOUNT)
                        {
                            lackBean.Add(string.Format("{0} - {1}/{2}", name, beanAmount, line.AMOUNT));
                        }
                    }
                }

                List<HIS_EXP_MEST_MATERIAL> mateLines = materials != null ? materials.Where(o => o.IS_EXPORT != Constant.IS_TRUE).ToList() : null;
                if (IsNotNullOrEmpty(mateLines))
                {
                    List<V_HIS_MATERIAL> mateInfos = new HisMaterialGet().GetViewByIds(mateLines.Where(o => o.MATERIAL_ID.HasValue).Select(o => o.MATERIAL_ID.Value).Distinct().ToList());
                    List<HIS_MATERIAL_BEAN> beans = new HisMaterialBeanGet().GetByExpMestMaterialIds(mateLines.Select(o => o.ID).ToList());
                    foreach (HIS_EXP_MEST_MATERIAL line in mateLines)
                    {
                        V_HIS_MATERIAL info = mateInfos != null ? mateInfos.FirstOrDefault(o => o.ID == line.MATERIAL_ID) : null;
                        string name = info != null ? string.Format("{0} - {1}", info.MATERIAL_TYPE_NAME, info.PACKAGE_NUMBER) : line.ID.ToString();
                        decimal beanAmount = beans != null ? beans.Where(o => o.EXP_MEST_MATERIAL_ID == line.ID).Sum(o => o.AMOUNT) : 0;
                        if (line.EXP_TIME.HasValue)
                        {
                            hasExpInfo.Add(name);
                        }
                        else if (beanAmount != line.AMOUNT)
                        {
                            lackBean.Add(string.Format("{0} - {1}/{2}", name, beanAmount, line.AMOUNT));
                        }
                    }
                }

                if (hasExpInfo.Count > 0)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_DongChuaXuatNhungCoThongTinThucXuat, string.Join("; ", hasExpInfo));
                    return false;
                }
                if (lackBean.Count > 0)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_DongChuaXuatKhongConGiuTon, string.Join("; ", lackBean));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
