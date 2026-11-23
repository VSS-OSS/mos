using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMediStock;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using AutoMapper;
using MOS.DAO.Sql;
using MOS.LibraryBug;
using MOS.LibraryMessage;
using MOS.MANAGER.HisMaterialBean.Update;
using MOS.SDO;

namespace MOS.MANAGER.HisMaterial
{
    class HisMaterialReturnAvailable : BusinessBase
    {
        private List<HIS_MATERIAL_BEAN> beforeUpdateHisMaterialBeans = new List<HIS_MATERIAL_BEAN>();

        internal HisMaterialReturnAvailable()
            : base()
        {

        }

        internal HisMaterialReturnAvailable(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool ReturnAvailable(SDO.HisMaterialReturnAvailableSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_MATERIAL> raws = new List<HIS_MATERIAL>();
                HIS_MEDI_STOCK mediStock = null;
                List<HIS_MATERIAL_BEAN> ListMaterialBeanRaw = null;
                HisMaterialCheck checker = new HisMaterialCheck(param);
                HisMediStockCheck stockChecker = new HisMediStockCheck(param);
                valid = valid && stockChecker.VerifyId(data.MediStockId, ref mediStock);
                if (data.MaterialId.HasValue)
                {
                    HIS_MATERIAL raw = null;
                    valid = valid && checker.VerifyId(data.MaterialId.Value, ref raw);
                    valid = valid && checker.IsUnLock(raw);
                    if (valid)
                    {
                        raws.Add(raw);
                    }
                }
                else if (data.MaterialTypeId.HasValue)
                {
                    valid = valid && checkerMaterialByType(param, mediStock.ID, data.MaterialTypeId.Value, ref raws);
                    valid = valid && checker.IsUnLock(raws);
                }
                else
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("MaterialId and MaterialTypeId is null.", LogType.Error);
                    valid = false;
                }

                valid = valid && CheckBean(param, mediStock.ID, raws.Select(s => s.ID).ToList(), ref ListMaterialBeanRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<HIS_MATERIAL_BEAN, HIS_MATERIAL_BEAN>();
                    List<HIS_MATERIAL_BEAN> materialBean = AutoMapper.Mapper.Map<List<HIS_MATERIAL_BEAN>>(ListMaterialBeanRaw);

                    List<HIS_MATERIAL_BEAN> updateActiveBean = new List<HIS_MATERIAL_BEAN>();
                    List<HIS_MATERIAL_BEAN> updateStockBean = new List<HIS_MATERIAL_BEAN>();
                    foreach (var item in raws)
                    {
                        decimal inStockAmount = GetInStockAmount(mediStock.ID, item.ID);
                        decimal totalImpAmount = GetImpAmount(mediStock.ID, item.ID);
                        decimal totalExpAmount = GetExpAmount(mediStock.ID, item.ID);

                        List<HIS_MATERIAL_BEAN> updateBean = materialBean.Where(s => s.MATERIAL_ID == item.ID).ToList();
                        decimal diffAmount = inStockAmount - (totalImpAmount - totalExpAmount);

                        if (diffAmount <= 0)
                        {
                            updateActiveBean.AddRange(updateBean);
                        }
                        else
                        {
                            for (int i = 0; i < materialBean.Count; i++)
                            {
                                if (diffAmount <= 0)
                                {
                                    updateActiveBean.Add(materialBean[i]);
                                }
                                else
                                {
                                    //nếu số lượng trong bean lớn hơn số lượnng chênh lệch thì giảmm đi số lượng chênh lệch
                                    //nếu số lượng trong bean nhỏ hơn hoặc bằng số lượng chênh lệch thì cho ra khỏi kho
                                    var amount = materialBean[i].AMOUNT;
                                    if (materialBean[i].AMOUNT > diffAmount)
                                    {
                                        materialBean[i].AMOUNT -= diffAmount;
                                        updateActiveBean.Add(materialBean[i]);
                                    }
                                    else
                                    {
                                        updateStockBean.Add(materialBean[i]);
                                    }

                                    diffAmount -= amount;
                                }
                            }
                        }
                    }

                    if (!UpdateMaterialBean(updateActiveBean, updateStockBean))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMaterial_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMaterial that bai." + LogUtil.TraceData("data", data));
                    }

                    beforeUpdateHisMaterialBeans.AddRange(ListMaterialBeanRaw);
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

        private bool UpdateMaterialBean(List<HIS_MATERIAL_BEAN> updateActiveBean, List<HIS_MATERIAL_BEAN> updateStockBean)
        {
            bool result = true;
            try
            {
                List<string> list = new List<string>();
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                if (IsNotNullOrEmpty(updateActiveBean))
                {
                    foreach (HIS_MATERIAL_BEAN item in updateActiveBean)
                    {
                        list.Add("UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE=1, AMOUNT=:" + SqlBind.AddP(dictionary, item.AMOUNT) + " WHERE ID=:" + SqlBind.AddP(dictionary, item.ID));
                    }
                }
                if (IsNotNullOrEmpty(updateStockBean))
                {
                    string text = "UPDATE HIS_MATERIAL_BEAN SET MEDI_STOCK_ID=null WHERE ID=:";
                    LogSystem.Info("Update bean out stock: " + text);
                    foreach (HIS_MATERIAL_BEAN item2 in updateStockBean)
                    {
                        list.Add(text + SqlBind.AddP(dictionary, item2.ID));
                    }
                }
                if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            return result;
        }

        private decimal GetInStockAmount(long medistockId, long materialId)
        {
            decimal result = 0m;
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "SELECT SUM(AMOUNT) FROM HIS_MATERIAL_BEAN WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, materialId) + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, medistockId);
                decimal? sqlSingle = new SqlDAO().GetSqlSingle<decimal?>(sql, dictionary);
                if (sqlSingle.HasValue)
                {
                    return sqlSingle.Value;
                }
            }
            catch (Exception ex)
            {
                result = 0m;
                LogSystem.Info($"medistockId {medistockId} materialId {materialId}");
                LogSystem.Error(ex);
            }
            return result;
        }

        private decimal GetExpAmount(long medistockId, long materialId)
        {
            decimal result = 0m;
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "SELECT SUM(AMOUNT) FROM HIS_EXP_MEST_MATERIAL WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, materialId) + " AND TDL_MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, medistockId) + " AND IS_EXPORT = 1";
                decimal? sqlSingle = new SqlDAO().GetSqlSingle<decimal?>(sql, dictionary);
                if (sqlSingle.HasValue)
                {
                    return sqlSingle.Value;
                }
            }
            catch (Exception ex)
            {
                result = 0m;
                LogSystem.Info($"medistockId {medistockId} materialId {materialId}");
                LogSystem.Error(ex);
            }
            return result;
        }

        private decimal GetImpAmount(long medistockId, long materialId)
        {
            decimal result = 0m;
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "SELECT SUM(AMOUNT) FROM HIS_IMP_MEST_MATERIAL MEMA WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, materialId) + " AND EXISTS (SELECT 1 FROM HIS_IMP_MEST WHERE MEMA.IMP_MEST_ID = ID AND MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, medistockId) + " AND IMP_TIME IS NOT NULL AND IMP_MEST_STT_ID = 5)";
                decimal? sqlSingle = new SqlDAO().GetSqlSingle<decimal?>(sql, dictionary);
                if (sqlSingle.HasValue)
                {
                    return sqlSingle.Value;
                }
            }
            catch (Exception ex)
            {
                result = 0m;
                LogSystem.Info($"medistockId {medistockId} materialId {materialId}");
                LogSystem.Error(ex);
            }
            return result;
        }

        private bool checkerMaterialByType(CommonParam param, long mediStockId, long materialTypeId, ref List<HIS_MATERIAL> raws)
        {
            bool result = true;
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "SELECT * FROM HIS_MATERIAL M WHERE EXISTS (SELECT 1 FROM HIS_MATERIAL_BEAN WHERE M.ID=MATERIAL_ID AND MEDI_STOCK_ID=:" + SqlBind.AddP(dictionary, mediStockId) + " AND TDL_MATERIAL_TYPE_ID=:" + SqlBind.AddP(dictionary, materialTypeId) + ")";
                raws = new SqlDAO().GetSql<HIS_MATERIAL>(sql, dictionary);
                if (!IsNotNullOrEmpty(raws))
                {
                    BugUtil.SetBugCode(param, Bug.Enum.KXDDDuLieuCanXuLy);
                    Logging("ERROR mediStockId: " + mediStockId + "| materialTypeId: " + materialTypeId, LogType.Error);
                    result = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        private bool CheckBean(CommonParam param, long mediStockId, List<long> materialIds, ref List<HIS_MATERIAL_BEAN> materialBean)
        {
            bool result = true;
            try
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "SELECT * FROM HIS_MATERIAL_BEAN WHERE MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, mediStockId) + " AND MATERIAL_ID IN (" + string.Join(",", materialIds) + ") AND (IS_ACTIVE IS NULL OR IS_ACTIVE <> 1) AND SESSION_KEY IS NULL AND EXP_MEST_MATERIAL_ID IS NULL";
                materialBean = new SqlDAO().GetSql<HIS_MATERIAL_BEAN>(sql, dictionary);
                if (!IsNotNullOrEmpty(materialBean))
                {
                    result = false;
                    MessageUtil.SetMessage(param, Message.Enum.HisMaterial_VatTuDangThuocPhieuXuatChuaThucXuat);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisMaterialBeans))
            {
                if (!new MOS.MANAGER.HisMaterialBean.Update.HisMaterialBeanUpdate(param).UpdateList(this.beforeUpdateHisMaterialBeans))
                {
                    LogSystem.Warn("Rollback du lieu HisMaterialBean that bai, can kiem tra lai." + LogUtil.TraceData("HisMaterialBeans", this.beforeUpdateHisMaterialBeans));
                }
            }
        }
    }
}
