using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMedicineType;
using MOS.MANAGER.HisSupplier;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Luu nhap phieu du tru cung ung (api/HisAnticipate/SupplySave).
    /// Khong co Id: tao phieu trang thai Nhap. Co Id: sua dau phieu + thay toan bo dong (phieu Nhap / Tra ve, giu nguyen trang thai).
    /// Chua cong vao so da duyet (F).
    /// </summary>
    class HisAnticipateSupplySave : BusinessBase
    {
        internal HisAnticipateSupplySave()
            : base()
        {
        }

        internal HisAnticipateSupplySave(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisAnticipateSupplySaveSDO data, ref HisAnticipateSupplyResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_ANTICIPATE raw = null;
                WorkPlaceSDO workPlace = null;
                Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes = null;
                Dictionary<long, HIS_MATERIAL_TYPE> materialTypes = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, data.MediStockId);
                valid = valid && this.CheckHeader(data);
                if (valid && data.Id.HasValue)
                {
                    valid = valid && HisAnticipateSupplyUtil.VerifySupplyAnticipate(param, data.Id.Value, ref raw);
                    valid = valid && HisAnticipateSupplyUtil.CheckVersion(param, raw, data.ModifyTime);
                    valid = valid && this.CheckEditable(raw);
                }
                else
                {
                    valid = valid && this.CheckWorkPlace(data, ref workPlace);
                }
                valid = valid && this.CheckLines(data, ref medicineTypes, ref materialTypes);
                valid = valid && this.CheckSuppliers(data, medicineTypes, materialTypes);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    long anticipateId = raw != null ? raw.ID : 0;
                    if (raw == null)
                    {
                        anticipateId = (long)DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT HIS_ANTICIPATE_SEQ.NEXTVAL FROM DUAL");
                        if (anticipateId <= 0)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisAnticipate_ThemMoiThatBai);
                            throw new Exception("Khong lay duoc HIS_ANTICIPATE_SEQ.NEXTVAL");
                        }
                    }

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    string description = data.Description != null ? data.Description.Trim() : null;
                    if (raw == null)
                    {
                        sqls.Add("INSERT INTO HIS_ANTICIPATE (ID, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                            + " DESCRIPTION, REQUEST_LOGINNAME, REQUEST_USERNAME, REQUEST_ROOM_ID, REQUEST_DEPARTMENT_ID, RECEIVE_MEDI_STOCK_ID, SUPPLY_STT, SUPPLY_PERIOD)"
                            + " VALUES (:" + SqlBind.AddP(ps, anticipateId)
                            + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                            + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                            + ", :" + SqlBind.AddP(ps, Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode())
                            + ", :" + SqlBind.AddP(ps, description)
                            + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, username)
                            + ", :" + SqlBind.AddP(ps, workPlace.RoomId) + ", :" + SqlBind.AddP(ps, workPlace.DepartmentId)
                            + ", :" + SqlBind.AddP(ps, data.MediStockId)
                            + ", " + HisAnticipateSupplyUtil.SUPPLY_STT__NHAP
                            + ", :" + SqlBind.AddP(ps, data.SupplyPeriod) + ")");
                    }
                    else
                    {
                        //Dieu kien trang thai + phien ban trong cau UPDATE: 2 nguoi sua cung luc thi chi 1 nguoi thanh cong
                        sqls.Add("UPDATE HIS_ANTICIPATE SET DESCRIPTION = :" + SqlBind.AddP(ps, description)
                            + ", RECEIVE_MEDI_STOCK_ID = :" + SqlBind.AddP(ps, data.MediStockId)
                            + ", SUPPLY_PERIOD = :" + SqlBind.AddP(ps, data.SupplyPeriod)
                            + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                            + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                            + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                            + " AND SUPPLY_STT IN (" + HisAnticipateSupplyUtil.SUPPLY_STT__NHAP + ", " + HisAnticipateSupplyUtil.SUPPLY_STT__TRA_VE + ")");
                        sqls.Add(HisAnticipateSupplyUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                        sqls.Add("DELETE FROM HIS_ANTICIPATE_METY WHERE ANTICIPATE_ID = :" + SqlBind.AddP(ps, raw.ID));
                        sqls.Add("DELETE FROM HIS_ANTICIPATE_MATY WHERE ANTICIPATE_ID = :" + SqlBind.AddP(ps, raw.ID));
                    }

                    //Gia/thue tam lay theo danh muc de hien thi; chot lai khi gui duyet. SL duyet de trong
                    if (data.Medicines != null)
                    {
                        foreach (HisAnticipateSupplyMetySDO m in data.Medicines)
                        {
                            HIS_MEDICINE_TYPE type = medicineTypes[m.MedicineTypeId];
                            sqls.Add("INSERT INTO HIS_ANTICIPATE_METY (CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                                + " ANTICIPATE_ID, MEDICINE_TYPE_ID, SUPPLIER_ID, AMOUNT, IMP_PRICE, IMP_VAT_RATIO, NOTE)"
                                + " VALUES (:" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                                + ", :" + SqlBind.AddP(ps, Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode())
                                + ", :" + SqlBind.AddP(ps, anticipateId)
                                + ", :" + SqlBind.AddP(ps, m.MedicineTypeId)
                                + ", :" + SqlBind.AddP(ps, m.SupplierId)
                                + ", :" + SqlBind.AddP(ps, m.Amount.Value)
                                + ", :" + SqlBind.AddP(ps, type.IMP_PRICE)
                                + ", :" + SqlBind.AddP(ps, type.IMP_VAT_RATIO)
                                + ", :" + SqlBind.AddP(ps, m.Note) + ")");
                        }
                    }
                    if (data.Materials != null)
                    {
                        foreach (HisAnticipateSupplyMatySDO m in data.Materials)
                        {
                            HIS_MATERIAL_TYPE type = materialTypes[m.MaterialTypeId];
                            sqls.Add("INSERT INTO HIS_ANTICIPATE_MATY (CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                                + " ANTICIPATE_ID, MATERIAL_TYPE_ID, SUPPLIER_ID, AMOUNT, IMP_PRICE, IMP_VAT_RATIO, NOTE)"
                                + " VALUES (:" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                                + ", :" + SqlBind.AddP(ps, Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode())
                                + ", :" + SqlBind.AddP(ps, anticipateId)
                                + ", :" + SqlBind.AddP(ps, m.MaterialTypeId)
                                + ", :" + SqlBind.AddP(ps, m.SupplierId)
                                + ", :" + SqlBind.AddP(ps, m.Amount.Value)
                                + ", :" + SqlBind.AddP(ps, type.IMP_PRICE)
                                + ", :" + SqlBind.AddP(ps, type.IMP_VAT_RATIO)
                                + ", :" + SqlBind.AddP(ps, m.Note) + ")");
                        }
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        if (raw != null)
                        {
                            HisAnticipateSupplyUtil.SetMessageWhenFail(param, raw, "Luu nhap");
                        }
                        else
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisAnticipate_ThemMoiThatBai);
                            LogSystem.Warn("Tao phieu du tru cung ung that bai." + LogUtil.TraceData("data", data));
                        }
                        return false;
                    }
                    resultData = HisAnticipateSupplyUtil.GetResult(anticipateId);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CheckHeader(HisAnticipateSupplySaveSDO data)
        {
            if (!HisAnticipateSupplyUtil.IsValidPeriod(data.SupplyPeriod))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KyDuTruKhongHopLe);
                return false;
            }
            if (HisAnticipateSupplyUtil.IsTooLong(data.Description != null ? data.Description.Trim() : null, HisAnticipateSupplyUtil.MAX_BYTE__DESCRIPTION))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_DienGiaiQuaDai, HisAnticipateSupplyUtil.MAX_BYTE__DESCRIPTION.ToString());
                return false;
            }
            return true;
        }

        private bool CheckEditable(HIS_ANTICIPATE raw)
        {
            if (raw.SUPPLY_STT != HisAnticipateSupplyUtil.SUPPLY_STT__NHAP && raw.SUPPLY_STT != HisAnticipateSupplyUtil.SUPPLY_STT__TRA_VE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongOTrangThaiDuocSua);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Phieu moi: nguoi lap phai dang lam viec tai phong gui len (lay khoa yeu cau theo phong)
        /// </summary>
        private bool CheckWorkPlace(HisAnticipateSupplySaveSDO data, ref WorkPlaceSDO workPlace)
        {
            workPlace = TokenManager.GetWorkPlace(data.RequestRoomId);
            if (workPlace == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_PhongLamViecKhongHopLe);
                return false;
            }
            return true;
        }

        private bool CheckLines(HisAnticipateSupplySaveSDO data, ref Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, ref Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            List<HisAnticipateSupplyMetySDO> meties = data.Medicines ?? new List<HisAnticipateSupplyMetySDO>();
            List<HisAnticipateSupplyMatySDO> maties = data.Materials ?? new List<HisAnticipateSupplyMatySDO>();
            if (meties.Count == 0 && maties.Count == 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_ChuaCoMatHang);
                return false;
            }
            if (meties.Exists(o => o == null) || maties.Exists(o => o == null))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                return false;
            }

            List<long> metyIds = meties.Select(o => o.MedicineTypeId).Distinct().ToList();
            List<long> matyIds = maties.Select(o => o.MaterialTypeId).Distinct().ToList();
            List<HIS_MEDICINE_TYPE> mList = metyIds.Count > 0 ? new HisMedicineTypeGet().GetByIds(metyIds) : null;
            List<HIS_MATERIAL_TYPE> aList = matyIds.Count > 0 ? new HisMaterialTypeGet().GetByIds(matyIds) : null;
            medicineTypes = (mList ?? new List<HIS_MEDICINE_TYPE>()).ToDictionary(o => o.ID);
            materialTypes = (aList ?? new List<HIS_MATERIAL_TYPE>()).ToDictionary(o => o.ID);

            foreach (HisAnticipateSupplyMetySDO m in meties)
            {
                HIS_MEDICINE_TYPE type = null;
                medicineTypes.TryGetValue(m.MedicineTypeId, out type);
                string name = type != null ? type.MEDICINE_TYPE_CODE + " - " + type.MEDICINE_TYPE_NAME : m.MedicineTypeId.ToString();
                if (!this.CheckLine(type != null && type.IS_ACTIVE == Constant.IS_TRUE, name, m.Amount, m.Note))
                {
                    return false;
                }
            }
            foreach (HisAnticipateSupplyMatySDO m in maties)
            {
                HIS_MATERIAL_TYPE type = null;
                materialTypes.TryGetValue(m.MaterialTypeId, out type);
                string name = type != null ? type.MATERIAL_TYPE_CODE + " - " + type.MATERIAL_TYPE_NAME : m.MaterialTypeId.ToString();
                if (!this.CheckLine(type != null && type.IS_ACTIVE == Constant.IS_TRUE, name, m.Amount, m.Note))
                {
                    return false;
                }
            }

            long dupMety = meties.GroupBy(o => o.MedicineTypeId).Where(g => g.Count() > 1).Select(g => g.Key).FirstOrDefault();
            if (dupMety > 0)
            {
                HIS_MEDICINE_TYPE t = medicineTypes[dupMety];
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_TrungMatHang, t.MEDICINE_TYPE_CODE + " - " + t.MEDICINE_TYPE_NAME);
                return false;
            }
            long dupMaty = maties.GroupBy(o => o.MaterialTypeId).Where(g => g.Count() > 1).Select(g => g.Key).FirstOrDefault();
            if (dupMaty > 0)
            {
                HIS_MATERIAL_TYPE t = materialTypes[dupMaty];
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_TrungMatHang, t.MATERIAL_TYPE_CODE + " - " + t.MATERIAL_TYPE_NAME);
                return false;
            }
            return true;
        }

        private bool CheckLine(bool isValidType, string name, decimal? amount, string note)
        {
            if (!isValidType)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangKhongHopLe, name);
                return false;
            }
            if (amount.HasValue && amount.Value < 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_SoLuongXinKhongDuocAm);
                return false;
            }
            //Q07 chua chot dong SL xin = 0 / de trong: tam chan
            if (!amount.HasValue || amount.Value == 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_SoLuongXinPhaiLonHon0, name);
                return false;
            }
            if (HisAnticipateSupplyUtil.IsTooLong(note, HisAnticipateSupplyUtil.MAX_BYTE__NOTE))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_GhiChuQuaDai, name, HisAnticipateSupplyUtil.MAX_BYTE__NOTE.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// NCC du kien (khong bat buoc) phai ton tai
        /// </summary>
        private bool CheckSuppliers(HisAnticipateSupplySaveSDO data, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            List<long> supplierIds = new List<long>();
            if (data.Medicines != null)
            {
                supplierIds.AddRange(data.Medicines.Where(o => o.SupplierId.HasValue).Select(o => o.SupplierId.Value));
            }
            if (data.Materials != null)
            {
                supplierIds.AddRange(data.Materials.Where(o => o.SupplierId.HasValue).Select(o => o.SupplierId.Value));
            }
            supplierIds = supplierIds.Distinct().ToList();
            if (supplierIds.Count == 0)
            {
                return true;
            }
            HisSupplierFilterQuery filter = new HisSupplierFilterQuery();
            filter.IDs = supplierIds;
            List<HIS_SUPPLIER> suppliers = new HisSupplierGet().Get(filter) ?? new List<HIS_SUPPLIER>();
            HashSet<long> found = new HashSet<long>(suppliers.Select(o => o.ID));
            if (data.Medicines != null)
            {
                HisAnticipateSupplyMetySDO bad = data.Medicines.FirstOrDefault(o => o.SupplierId.HasValue && !found.Contains(o.SupplierId.Value));
                if (bad != null)
                {
                    HIS_MEDICINE_TYPE t = medicineTypes[bad.MedicineTypeId];
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_NhaCungCapKhongHopLe, t.MEDICINE_TYPE_CODE + " - " + t.MEDICINE_TYPE_NAME);
                    return false;
                }
            }
            if (data.Materials != null)
            {
                HisAnticipateSupplyMatySDO bad = data.Materials.FirstOrDefault(o => o.SupplierId.HasValue && !found.Contains(o.SupplierId.Value));
                if (bad != null)
                {
                    HIS_MATERIAL_TYPE t = materialTypes[bad.MaterialTypeId];
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_NhaCungCapKhongHopLe, t.MATERIAL_TYPE_CODE + " - " + t.MATERIAL_TYPE_NAME);
                    return false;
                }
            }
            return true;
        }
    }
}
