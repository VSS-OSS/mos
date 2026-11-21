using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisMediStock;
using MOS.MANAGER.HisService;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisMaterial
{
    class HisMaterialLock : BusinessBase
    {
        internal HisMaterialLock()
            : base()
        {

        }

        internal HisMaterialLock(CommonParam paramLock)
            : base(paramLock)
        {

        }

        internal bool Lock(HisMaterialChangeLockSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                WorkPlaceSDO workPlace = null;
                HIS_MEDI_STOCK data2 = null;
                HIS_MATERIAL data3 = null;
                HisMediStockCheck hisMediStockCheck = new HisMediStockCheck(base.param);
                HisMaterialCheck hisMaterialCheck = new HisMaterialCheck(base.param);
                flag = flag && IsNotNull(data) && hisMaterialCheck.VerifyId(data.MaterialId, ref data3);
                if ((!data.MediStockId.HasValue) ? (flag && hisMaterialCheck.IsUnLock(data3)) : (flag && hisMediStockCheck.VerifyId(data.MediStockId.Value, ref data2) && HasWorkPlaceInfo(data.WorkingRoomId.GetValueOrDefault(), ref workPlace) && IsWorkingAtRoom(data2.ROOM_ID, workPlace.RoomId)))
                {
                    List<string> list = new List<string>();
                    decimal num = 0m;
                    string value = (string.IsNullOrEmpty(data.LockingReason) ? null : data.LockingReason);
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    if (data2 != null)
                    {
                        num = DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT NVL(SUM(AMOUNT), 0) FROM HIS_MATERIAL_BEAN WHERE MATERIAL_ID = :param1 AND MEDI_STOCK_ID = :param2 AND IS_ACTIVE = 1", new object[2] { data3.ID, data2.ID });
                        list.Add("UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 0, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, data2.ID) + " AND IS_ACTIVE = 1");
                        if (num <= 0m)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisMaterial_LoVatTuKhongConKhaDungTrongKho);
                            return false;
                        }
                    }
                    else
                    {
                        list.Add("UPDATE HIS_MATERIAL SET IS_ACTIVE = 0, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE ID = :" + SqlBind.AddP(dictionary, data3.ID));
                        list.Add("UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 0, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID IS NOT NULL AND IS_ACTIVE = 1");
                    }
                    if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        return false;
                    }
                    EventLogLock(data3, data2, num, data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        private void EventLogLock(HIS_MATERIAL dataLock, HIS_MEDI_STOCK mediStock, decimal beanAmount, HisMaterialChangeLockSDO data)
        {
            try
            {
                HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA.FirstOrDefault(o => o.ID == dataLock.MATERIAL_TYPE_ID);

                List<string> logs = new List<string>();
                string materialTypeCode = materialType != null ? materialType.MATERIAL_TYPE_CODE : "";
                string materialTypeName = materialType != null ? materialType.MATERIAL_TYPE_NAME : "";

                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Ten), materialTypeName));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLo), dataLock.PACKAGE_NUMBER));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.LyDo), data.LockingReason));

                if (mediStock != null)
                {
                    logs.Insert(0, String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Kho), mediStock.MEDI_STOCK_NAME));
                    logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLuong), beanAmount));
                    new EventLogGenerator(EventLog.Enum.HisMaterial_KhoaLoVatTuTrongKho, String.Join(", ", logs))
                        .MaterialTypeCode(materialTypeCode).Run();
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.HisMaterial_KhoaLoVatTu, String.Join(", ", logs))
                        .MaterialTypeCode(materialTypeCode).Run();
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal bool Unlock(HisMaterialChangeLockSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                WorkPlaceSDO workPlace = null;
                HIS_MEDI_STOCK data2 = null;
                HIS_MATERIAL data3 = null;
                HisMediStockCheck hisMediStockCheck = new HisMediStockCheck(base.param);
                HisMaterialCheck hisMaterialCheck = new HisMaterialCheck(base.param);
                flag = flag && IsNotNull(data) && hisMaterialCheck.VerifyId(data.MaterialId, ref data3);
                if ((!data.MediStockId.HasValue) ? (flag && hisMaterialCheck.IsLock(data3)) : (flag && hisMediStockCheck.VerifyId(data.MediStockId.Value, ref data2) && HasWorkPlaceInfo(data.WorkingRoomId.GetValueOrDefault(), ref workPlace) && IsWorkingAtRoom(data2.ROOM_ID, workPlace.RoomId)))
                {
                    List<string> list = new List<string>();
                    decimal num = 0m;
                    string value = (string.IsNullOrEmpty(data.LockingReason) ? null : data.LockingReason);
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    if (data2 != null)
                    {
                        num = DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT NVL(SUM(AMOUNT), 0) FROM HIS_MATERIAL_BEAN WHERE MATERIAL_ID = :param1 AND MEDI_STOCK_ID = :param2 AND EXP_MEST_MATERIAL_ID IS NULL AND SESSION_KEY IS NULL", new object[2] { data3.ID, data2.ID });
                        list.Add("UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, data2.ID) + " AND EXP_MEST_MATERIAL_ID IS NULL AND SESSION_KEY IS NULL");
                        if (num <= 0m)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisMaterial_LoVatTuTrongKhoDaThuocPhieuXuatHoacDangThucHienKeXuat);
                            return false;
                        }
                        if (data3.IS_ACTIVE == 0)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisMaterial_LoVatTuDangBiKhoa);
                            return false;
                        }
                    }
                    else
                    {
                        list.Add("UPDATE HIS_MATERIAL SET IS_ACTIVE = 1, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE ID = :" + SqlBind.AddP(dictionary, data3.ID));
                        list.Add("UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MATERIAL_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID IS NOT NULL AND EXP_MEST_MATERIAL_ID IS NULL AND SESSION_KEY IS NULL");
                    }
                    if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        return false;
                    }
                    EventLogUnlock(data3, data2, num, data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        private void EventLogUnlock(HIS_MATERIAL dataUnlock, HIS_MEDI_STOCK mediStock, decimal beanAmount, HisMaterialChangeLockSDO data)
        {
            try
            {
                HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA.FirstOrDefault(o => o.ID == dataUnlock.MATERIAL_TYPE_ID);

                List<string> logs = new List<string>();
                string materialTypeCode = materialType != null ? materialType.MATERIAL_TYPE_CODE : "";
                string materialTypeName = materialType != null ? materialType.MATERIAL_TYPE_NAME : "";

                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Ten), materialTypeName));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLo), dataUnlock.PACKAGE_NUMBER));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.LyDo), data.LockingReason));

                if (mediStock != null)
                {
                    logs.Insert(0, String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Kho), mediStock.MEDI_STOCK_NAME));
                    logs.Add(String.Format("{0} {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLuong), beanAmount));
                    new EventLogGenerator(EventLog.Enum.HisMaterial_MoKhoaLoVatTuTrongKho, String.Join(", ", logs))
                        .MaterialTypeCode(materialTypeCode)
                        .Run();
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.HisMaterial_MoKhoaLoVatTu, String.Join(", ", logs))
                        .MaterialTypeCode(materialTypeCode)
                        .Run();
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        internal bool ChangeLock(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    HIS_MATERIAL data = new HisMaterialGet().GetById(id);
                    if (data != null)
                    {
                        if (data.IS_ACTIVE.HasValue && data.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                        {
                            data.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE;
                        }
                        else
                        {
                            data.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        }
                        result = DAOWorker.HisMaterialDAO.Update(data);
                    }
                    else
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    }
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
    }
}
