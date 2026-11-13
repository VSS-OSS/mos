using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMaterialBean.Handle;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Prescription.PresReserve
{
    /// <summary>
    /// Viec 57209: giu cho kha dung tai nha thuoc khi ke don phong kham ngoai kho
    /// (MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST = 3), khong tao phieu xuat ban.
    /// Luong luu don giong gia tri 0: KHONG bao gio chan luu don vi kho nha thuoc.
    /// Chi giu cho phan con kha dung hop le (con han neu bat DONT_PRES_EXPIRED_ITEM), thieu/het han thi bo qua.
    /// </summary>
    class PresReserveProcessor : BusinessBase
    {
        private HisMedicineBeanSplit hisMedicineBeanSplit;
        private HisMaterialBeanSplit hisMaterialBeanSplit;

        //Phuc vu rollback: session key va danh sach bean vua duoc gan session key giu cho (chi rollback dung cac bean nay)
        private string reservedSessionKey;
        private List<long> reservedMedicineBeanIds = new List<long>();
        private List<long> reservedMaterialBeanIds = new List<long>();

        //Phuc vu rollback: cac bean giu cho cu da nha truoc khi giu cho lai (khi sua don)
        private string releasedSessionKey;
        private List<long> releasedMedicineBeanIds;
        private List<long> releasedMaterialBeanIds;

        internal PresReserveProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
            //Dung CommonParam rieng de thong bao loi khi tach bean (thieu kha dung, het han...) ko tra ve client,
            //vi giu cho ko duoc phep lam that bai nghiep vu luu don
            this.hisMedicineBeanSplit = new HisMedicineBeanSplit(new CommonParam());
            this.hisMaterialBeanSplit = new HisMaterialBeanSplit(new CommonParam());
        }

        /// <summary>
        /// Khoa kha dung tai nha thuoc theo danh sach thuoc/vat tu ke ngoai kho (toi da bang so luong con kha dung).
        /// Bean duoc khoa ngay khi tach (HisMedicineBeanSplit), sql gan SESSION_KEY giu cho duoc bo sung vao sqls
        /// de thuc hien cung cac sql cuoi nghiep vu.
        /// Luon tra ve true: truong hop ko giu cho duoc thi chi ghi log, van cho luu don.
        /// </summary>
        /// <param name="outStockServiceReq">Y lenh don ngoai kho (null neu don ko co don ngoai kho rieng)</param>
        internal bool Run(HIS_SERVICE_REQ outStockServiceReq, long? drugStoreId, List<PresOutStockMetySDO> serviceReqMeties, List<PresOutStockMatySDO> serviceReqMaties, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                if (!HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE
                    || outStockServiceReq == null
                    || outStockServiceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK //ko ap dung don tu truc
                    || !drugStoreId.HasValue)
                {
                    return true;
                }

                V_HIS_MEDI_STOCK drugStore = HisServiceReqPresReserveUtil.GetDrugStore(drugStoreId);
                if (drugStore == null)
                {
                    LogSystem.Warn("Kho duoc chon khong phai nha thuoc, khong giu cho kha dung. drugStoreId: " + drugStoreId);
                    return true;
                }

                //Khong lay cac thuoc/vat tu ngoai vien
                List<ExpMedicineTypeSDO> medicines = serviceReqMeties != null ? serviceReqMeties
                    .Where(o => o.MedicineTypeId.HasValue && o.Amount > 0 && HisMedicineTypeCFG.DATA.Exists(t => t.IS_OUT_HOSPITAL != Constant.IS_TRUE && t.ID == o.MedicineTypeId))
                    .Select(o => new ExpMedicineTypeSDO { MedicineTypeId = o.MedicineTypeId.Value, Amount = o.Amount })
                    .ToList() : null;

                List<ExpMaterialTypeSDO> materials = serviceReqMaties != null ? serviceReqMaties
                    .Where(o => o.MaterialTypeId.HasValue && o.Amount > 0 && HisMaterialTypeCFG.DATA.Exists(t => t.IS_OUT_HOSPITAL != Constant.IS_TRUE && t.ID == o.MaterialTypeId))
                    .Select(o => new ExpMaterialTypeSDO { MaterialTypeId = o.MaterialTypeId.Value, Amount = o.Amount })
                    .ToList() : null;

                if (!IsNotNullOrEmpty(medicines) && !IsNotNullOrEmpty(materials))
                {
                    return true;
                }

                string sessionKey = HisServiceReqPresReserveUtil.GetSessionKey(outStockServiceReq.ID);
                this.reservedSessionKey = sessionKey;
                long? expiredDate = HisMediStockCFG.DONT_PRES_EXPIRED_ITEM ? (long?)outStockServiceReq.INTRUCTION_TIME : null;

                //Chi bo sung vao sqls khi toan bo xu ly thanh cong, tranh sql gan session key cho bean da duoc rollback
                List<string> reserveSqls = new List<string>();
                List<long> newMedicineBeanIds = new List<long>();
                List<long> newMaterialBeanIds = new List<long>();

                if (IsNotNullOrEmpty(medicines))
                {
                    List<HIS_MEDICINE_BEAN> medicineBeans = null;
                    List<HIS_MEDICINE_PATY> medicinePaties = null;
                    //Tach theo so luong con kha dung (thieu thi lay phan con lai, ko co thi bo qua)
                    if (!this.hisMedicineBeanSplit.SplitAndDecreaseByMedicineType(medicines, drugStore.ID, expiredDate, null, ref medicineBeans, ref medicinePaties))
                    {
                        LogSystem.Warn("Khong giu cho duoc kha dung thuoc tai nha thuoc. serviceReqId: " + outStockServiceReq.ID);
                    }
                    else if (IsNotNullOrEmpty(medicineBeans))
                    {
                        newMedicineBeanIds = medicineBeans.Select(o => o.ID).ToList();
                        string query = "UPDATE HIS_MEDICINE_BEAN SET SESSION_KEY = :" + SqlBind.AddP(sqlParams, sessionKey) + ", SESSION_TIME = NULL, IS_ACTIVE = 0 WHERE " + SqlBind.AddIn(sqlParams, "ID", newMedicineBeanIds) + " ";
                        reserveSqls.Add(query);
                    }
                }

                if (IsNotNullOrEmpty(materials))
                {
                    List<HIS_MATERIAL_BEAN> materialBeans = null;
                    List<HIS_MATERIAL_PATY> materialPaties = null;
                    if (!this.hisMaterialBeanSplit.SplitAndDecreaseByMaterialType(materials, drugStore.ID, expiredDate, null, ref materialBeans, ref materialPaties))
                    {
                        LogSystem.Warn("Khong giu cho duoc kha dung vat tu tai nha thuoc. serviceReqId: " + outStockServiceReq.ID);
                    }
                    else if (IsNotNullOrEmpty(materialBeans))
                    {
                        newMaterialBeanIds = materialBeans.Select(o => o.ID).ToList();
                        string query = "UPDATE HIS_MATERIAL_BEAN SET SESSION_KEY = :" + SqlBind.AddP(sqlParams, sessionKey) + ", SESSION_TIME = NULL, IS_ACTIVE = 0 WHERE " + SqlBind.AddIn(sqlParams, "ID", newMaterialBeanIds) + " ";
                        reserveSqls.Add(query);
                    }
                }

                if (IsNotNullOrEmpty(reserveSqls))
                {
                    if (sqls == null)
                    {
                        sqls = new List<string>();
                    }
                    sqls.AddRange(reserveSqls);
                    this.reservedMedicineBeanIds.AddRange(newMedicineBeanIds);
                    this.reservedMaterialBeanIds.AddRange(newMaterialBeanIds);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackSplit();
            }
            return true;
        }

        /// <summary>
        /// Nha ngay (thuc hien sql luon) toan bo bean dang giu cho cua don, dung khi sua don truoc khi giu cho lai.
        /// Luu lai danh sach bean da nha de rollback.
        /// </summary>
        internal bool Release(long serviceReqId)
        {
            bool result = true;
            try
            {
                if (!HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE)
                {
                    return true;
                }

                string sessionKey = HisServiceReqPresReserveUtil.GetSessionKey(serviceReqId);

                List<HIS_MEDICINE_BEAN> medicineBeans = DAOWorker.SqlDAO.GetSql<HIS_MEDICINE_BEAN>("SELECT * FROM HIS_MEDICINE_BEAN WHERE SESSION_KEY = :param1 AND IS_ACTIVE = 0 AND EXP_MEST_MEDICINE_ID IS NULL", sessionKey);
                List<HIS_MATERIAL_BEAN> materialBeans = DAOWorker.SqlDAO.GetSql<HIS_MATERIAL_BEAN>("SELECT * FROM HIS_MATERIAL_BEAN WHERE SESSION_KEY = :param1 AND IS_ACTIVE = 0 AND EXP_MEST_MATERIAL_ID IS NULL", sessionKey);

                if (!IsNotNullOrEmpty(medicineBeans) && !IsNotNullOrEmpty(materialBeans))
                {
                    return true;
                }

                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                if (IsNotNullOrEmpty(medicineBeans))
                {
                    sqls.Add("UPDATE HIS_MEDICINE_BEAN SET SESSION_KEY = NULL, SESSION_TIME = NULL, IS_ACTIVE = 1 WHERE IS_ACTIVE = 0 AND EXP_MEST_MEDICINE_ID IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", medicineBeans.Select(o => o.ID).ToList()) + " ");
                }
                if (IsNotNullOrEmpty(materialBeans))
                {
                    sqls.Add("UPDATE HIS_MATERIAL_BEAN SET SESSION_KEY = NULL, SESSION_TIME = NULL, IS_ACTIVE = 1 WHERE IS_ACTIVE = 0 AND EXP_MEST_MATERIAL_ID IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", materialBeans.Select(o => o.ID).ToList()) + " ");
                }

                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Nha bean giu cho cua don that bai. serviceReqId: " + serviceReqId);
                    return false;
                }

                this.releasedSessionKey = sessionKey;
                this.releasedMedicineBeanIds = IsNotNullOrEmpty(medicineBeans) ? medicineBeans.Select(o => o.ID).ToList() : null;
                this.releasedMaterialBeanIds = IsNotNullOrEmpty(materialBeans) ? materialBeans.Select(o => o.ID).ToList() : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Giu cho bo sung phan con thieu so voi don (dung sau khi xoa phieu xuat ban theo don):
        /// so luong can giu = so luong ke tren don - so luong dang giu cho tai nha thuoc cua don.
        /// Thuc hien sql ngay, ko chan nghiep vu (that bai chi ghi log).
        /// </summary>
        internal void ReserveShortage(HIS_SERVICE_REQ prescription)
        {
            try
            {
                if (!HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE || prescription == null)
                {
                    return;
                }
                V_HIS_MEDI_STOCK drugStore = HisServiceReqPresReserveUtil.GetDrugStoreByRoomId(prescription.EXECUTE_ROOM_ID);
                if (drugStore == null)
                {
                    return;
                }

                string sessionKey = HisServiceReqPresReserveUtil.GetSessionKey(prescription.ID);
                List<HIS_SERVICE_REQ_METY> metys = new HisServiceReqMetyGet().GetByServiceReqId(prescription.ID);
                List<HIS_SERVICE_REQ_MATY> matys = new HisServiceReqMatyGet().GetByServiceReqId(prescription.ID);

                List<PresOutStockMetySDO> metyShortages = new List<PresOutStockMetySDO>();
                if (IsNotNullOrEmpty(metys))
                {
                    List<HIS_MEDICINE_BEAN> reservedBeans = DAOWorker.SqlDAO.GetSql<HIS_MEDICINE_BEAN>("SELECT * FROM HIS_MEDICINE_BEAN WHERE SESSION_KEY = :param1 AND MEDI_STOCK_ID = :param2 AND IS_ACTIVE = 0 AND EXP_MEST_MEDICINE_ID IS NULL", sessionKey, drugStore.ID);
                    foreach (var g in metys.Where(o => o.MEDICINE_TYPE_ID.HasValue).GroupBy(o => o.MEDICINE_TYPE_ID.Value))
                    {
                        decimal reserved = reservedBeans != null ? reservedBeans.Where(o => o.TDL_MEDICINE_TYPE_ID == g.Key).Sum(o => o.AMOUNT) : 0;
                        decimal shortage = g.Sum(o => o.AMOUNT) - reserved;
                        if (shortage > 0)
                        {
                            metyShortages.Add(new PresOutStockMetySDO { MedicineTypeId = g.Key, Amount = shortage });
                        }
                    }
                }

                List<PresOutStockMatySDO> matyShortages = new List<PresOutStockMatySDO>();
                if (IsNotNullOrEmpty(matys))
                {
                    List<HIS_MATERIAL_BEAN> reservedBeans = DAOWorker.SqlDAO.GetSql<HIS_MATERIAL_BEAN>("SELECT * FROM HIS_MATERIAL_BEAN WHERE SESSION_KEY = :param1 AND MEDI_STOCK_ID = :param2 AND IS_ACTIVE = 0 AND EXP_MEST_MATERIAL_ID IS NULL", sessionKey, drugStore.ID);
                    foreach (var g in matys.Where(o => o.MATERIAL_TYPE_ID.HasValue).GroupBy(o => o.MATERIAL_TYPE_ID.Value))
                    {
                        decimal reserved = reservedBeans != null ? reservedBeans.Where(o => o.TDL_MATERIAL_TYPE_ID == g.Key).Sum(o => o.AMOUNT) : 0;
                        decimal shortage = g.Sum(o => o.AMOUNT) - reserved;
                        if (shortage > 0)
                        {
                            matyShortages.Add(new PresOutStockMatySDO { MaterialTypeId = g.Key, Amount = shortage });
                        }
                    }
                }

                if (!IsNotNullOrEmpty(metyShortages) && !IsNotNullOrEmpty(matyShortages))
                {
                    return;
                }

                List<string> sqls = null;
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                this.Run(prescription, drugStore.ID, metyShortages, matyShortages, ref sqls, ref sqlParams);
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Giu cho bo sung kha dung nha thuoc that bai. serviceReqId: " + prescription.ID);
                    this.Rollback();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.Rollback();
            }
        }

        internal void Rollback()
        {
            //Xoa session key giu cho TRUOC khi mo khoa bean (rang buoc CHK3: co SESSION_KEY thi IS_ACTIVE phai = 0,
            //HisMedicineBeanUnlock chi set IS_ACTIVE = 1 nen se loi neu bean con session key)
            this.ClearReservedSessionKey();
            this.RollbackSplit();
            this.RollbackRelease();
        }

        /// <summary>
        /// Xoa session key giu cho tren cac bean vua giu cho (truong hop sql gan session key da duoc thuc hien truoc khi nghiep vu loi).
        /// Bean van giu IS_ACTIVE = 0 de buoc RollbackSplit (HisMedicineBeanUnlock) mo khoa.
        /// </summary>
        private void ClearReservedSessionKey()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(this.reservedSessionKey)
                    || (!IsNotNullOrEmpty(this.reservedMedicineBeanIds) && !IsNotNullOrEmpty(this.reservedMaterialBeanIds)))
                {
                    return;
                }
                //Chi xoa key tren cac bean do lan giu cho nay tao ra, ko dong vao bean giu cho san co cua don
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                if (IsNotNullOrEmpty(this.reservedMedicineBeanIds))
                {
                    string query = "UPDATE HIS_MEDICINE_BEAN SET SESSION_KEY = NULL, SESSION_TIME = NULL WHERE SESSION_KEY = :" + SqlBind.AddP(sqlParams, this.reservedSessionKey) + " AND IS_ACTIVE = 0 AND EXP_MEST_MEDICINE_ID IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", this.reservedMedicineBeanIds) + " ";
                    sqls.Add(query);
                }
                if (IsNotNullOrEmpty(this.reservedMaterialBeanIds))
                {
                    string query = "UPDATE HIS_MATERIAL_BEAN SET SESSION_KEY = NULL, SESSION_TIME = NULL WHERE SESSION_KEY = :" + SqlBind.AddP(sqlParams, this.reservedSessionKey) + " AND IS_ACTIVE = 0 AND EXP_MEST_MATERIAL_ID IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", this.reservedMaterialBeanIds) + " ";
                    sqls.Add(query);
                }
                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Xoa session key giu cho khi rollback that bai. SessionKey: " + this.reservedSessionKey);
                }
                this.reservedSessionKey = null;
                this.reservedMedicineBeanIds = new List<long>();
                this.reservedMaterialBeanIds = new List<long>();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void RollbackSplit()
        {
            this.hisMedicineBeanSplit.RollBack();
            this.hisMaterialBeanSplit.RollBack();
        }

        /// <summary>
        /// Khoa lai cac bean giu cho cu da nha (chi cac bean chua bi nghiep vu khac lay)
        /// </summary>
        private void RollbackRelease()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(this.releasedSessionKey))
                {
                    return;
                }
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                if (IsNotNullOrEmpty(this.releasedMedicineBeanIds))
                {
                    string query = "UPDATE HIS_MEDICINE_BEAN SET SESSION_KEY = :" + SqlBind.AddP(sqlParams, this.releasedSessionKey) + ", SESSION_TIME = NULL, IS_ACTIVE = 0 WHERE IS_ACTIVE = 1 AND SESSION_KEY IS NULL AND EXP_MEST_MEDICINE_ID IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", this.releasedMedicineBeanIds) + " ";
                    sqls.Add(query);
                }
                if (IsNotNullOrEmpty(this.releasedMaterialBeanIds))
                {
                    string query = "UPDATE HIS_MATERIAL_BEAN SET SESSION_KEY = :" + SqlBind.AddP(sqlParams, this.releasedSessionKey) + ", SESSION_TIME = NULL, IS_ACTIVE = 0 WHERE IS_ACTIVE = 1 AND SESSION_KEY IS NULL AND EXP_MEST_MATERIAL_ID IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", this.releasedMaterialBeanIds) + " ";
                    sqls.Add(query);
                }
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Rollback giu cho kha dung nha thuoc that bai. SessionKey: " + this.releasedSessionKey);
                }
                this.releasedSessionKey = null;
                this.releasedMedicineBeanIds = null;
                this.releasedMaterialBeanIds = null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
