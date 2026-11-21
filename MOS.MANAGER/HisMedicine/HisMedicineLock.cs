using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisMediStock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisMedicine
{
    class HisMedicineLock : BusinessBase
    {
        internal HisMedicineLock()
            : base()
        {

        }

        internal HisMedicineLock(CommonParam paramLock)
            : base(paramLock)
        {

        }

        internal bool Lock(HisMedicineChangeLockSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                WorkPlaceSDO workPlace = null;
                HIS_MEDI_STOCK data2 = null;
                HIS_MEDICINE data3 = null;
                HisMediStockCheck hisMediStockCheck = new HisMediStockCheck(base.param);
                HisMedicineCheck hisMedicineCheck = new HisMedicineCheck(base.param);
                flag = flag && IsNotNull(data) && hisMedicineCheck.VerifyId(data.MedicineId, ref data3);
                if ((!data.MediStockId.HasValue) ? (flag && hisMedicineCheck.IsUnLock(data3)) : (flag && hisMediStockCheck.VerifyId(data.MediStockId.Value, ref data2) && HasWorkPlaceInfo(data.WorkingRoomId.GetValueOrDefault(), ref workPlace) && IsWorkingAtRoom(data2.ROOM_ID, workPlace.RoomId)))
                {
                    List<string> list = new List<string>();
                    decimal num = 0m;
                    string value = (string.IsNullOrEmpty(data.LockingReason) ? null : data.LockingReason);
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    if (data2 != null)
                    {
                        num = DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT NVL(SUM(AMOUNT), 0) FROM HIS_MEDICINE_BEAN WHERE MEDICINE_ID = :param1 AND MEDI_STOCK_ID = :param2 AND IS_ACTIVE = 1", new object[2] { data3.ID, data2.ID });
                        if (num <= 0m)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisMedicine_LoThuocKhongConKhaDungTrongKho);
                            return false;
                        }
                        list.Add("UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 0, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MEDICINE_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, data2.ID) + " AND IS_ACTIVE = 1");
                    }
                    else
                    {
                        list.Add("UPDATE HIS_MEDICINE SET IS_ACTIVE = 0, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE ID = :" + SqlBind.AddP(dictionary, data3.ID));
                        list.Add("UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 0, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MEDICINE_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID IS NOT NULL AND IS_ACTIVE = 1");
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

        private void EventLogLock(HIS_MEDICINE dataLock, HIS_MEDI_STOCK mediStock, decimal beanAmount, HisMedicineChangeLockSDO data)
        {
            try
            {
                HIS_MEDICINE_TYPE medicineType = HisMedicineTypeCFG.DATA.FirstOrDefault(o => o.ID == dataLock.MEDICINE_TYPE_ID);

                List<string> logs = new List<string>();
                string medicineTypeCode = medicineType != null ? medicineType.MEDICINE_TYPE_CODE : "";
                string medicineTypeName = medicineType != null ? medicineType.MEDICINE_TYPE_NAME : "";

                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Ten), medicineTypeName));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLo), dataLock.PACKAGE_NUMBER));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.LyDo), data.LockingReason));

                if (mediStock != null)
                {
                    logs.Insert(0, String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Kho), mediStock.MEDI_STOCK_NAME));
                    logs.Add(String.Format("{0} {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLuong), beanAmount));
                    new EventLogGenerator(EventLog.Enum.HisMedicine_KhoaLoThuocTrongKho, String.Join(", ", logs))
                        .MedicineTypeCode(medicineTypeCode)
                        .Run();
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.HisMedicine_KhoaLoThuoc, String.Join(", ", logs))
                        .MedicineTypeCode(medicineTypeCode)
                        .Run();
                }


            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
       
        internal bool Unlock(HisMedicineChangeLockSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                WorkPlaceSDO workPlace = null;
                HIS_MEDI_STOCK data2 = null;
                HIS_MEDICINE data3 = null;
                HisMediStockCheck hisMediStockCheck = new HisMediStockCheck(base.param);
                HisMedicineCheck hisMedicineCheck = new HisMedicineCheck(base.param);
                flag = flag && IsNotNull(data) && hisMedicineCheck.VerifyId(data.MedicineId, ref data3);
                if ((!data.MediStockId.HasValue) ? (flag && hisMedicineCheck.IsLock(data3)) : (flag && hisMediStockCheck.VerifyId(data.MediStockId.Value, ref data2) && HasWorkPlaceInfo(data.WorkingRoomId.GetValueOrDefault(), ref workPlace) && IsWorkingAtRoom(data2.ROOM_ID, workPlace.RoomId)))
                {
                    List<string> list = new List<string>();
                    decimal num = 0m;
                    string value = (string.IsNullOrEmpty(data.LockingReason) ? null : data.LockingReason);
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    if (data2 != null)
                    {
                        num = DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT NVL(SUM(AMOUNT), 0) FROM HIS_MEDICINE_BEAN WHERE MEDICINE_ID = :param1 AND MEDI_STOCK_ID = :param2 AND EXP_MEST_MEDICINE_ID IS NULL AND SESSION_KEY IS NULL", new object[2] { data3.ID, data2.ID });
                        list.Add("UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MEDICINE_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(dictionary, data2.ID) + " AND EXP_MEST_MEDICINE_ID IS NULL AND SESSION_KEY IS NULL");
                        if (num <= 0m)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisMedicine_LoThuocTrongKhoDaThuocPhieuXuatHoacDangThucHienKeXuat);
                            return false;
                        }
                        if (data3.IS_ACTIVE == 0)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisMedicine_LoThuocDangBiKhoa);
                            return false;
                        }
                    }
                    else
                    {
                        list.Add("UPDATE HIS_MEDICINE SET IS_ACTIVE = 1, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE ID = :" + SqlBind.AddP(dictionary, data3.ID));
                        list.Add("UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, LOCKING_REASON = :" + SqlBind.AddP(dictionary, value) + " WHERE MEDICINE_ID = :" + SqlBind.AddP(dictionary, data3.ID) + " AND MEDI_STOCK_ID IS NOT NULL AND EXP_MEST_MEDICINE_ID IS NULL AND SESSION_KEY IS NULL");
                    }
                    if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        return false;
                    }
                    string eventLog = "";
                    EventLogUnlock(data3, data2, num, ref eventLog, data);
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

        private void EventLogUnlock(HIS_MEDICINE datUnlock, HIS_MEDI_STOCK mediStock, decimal beanAmount, ref string eventLog, HisMedicineChangeLockSDO data)
        {
            try
            {
                HIS_MEDICINE_TYPE medicineType = HisMedicineTypeCFG.DATA.FirstOrDefault(o => o.ID == datUnlock.MEDICINE_TYPE_ID);

                List<string> editFields = new List<string>();

                List<string> logs = new List<string>();
                string medicineTypeCode = medicineType != null ? medicineType.MEDICINE_TYPE_CODE : "";
                string medicineTypeName = medicineType != null ? medicineType.MEDICINE_TYPE_NAME : "";

                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Ten), medicineTypeName));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLo), datUnlock.PACKAGE_NUMBER));
                logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.LyDo), data.LockingReason));

                if (mediStock != null)
                {
                    logs.Insert(0, String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.Kho), mediStock.MEDI_STOCK_NAME));
                    logs.Add(String.Format("{0}: {1}", LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.SoLuong), beanAmount));
                    new EventLogGenerator(EventLog.Enum.HisMedicine_MoKhoaLoThuocTrongKho, String.Join(", ", logs))
                        .MedicineTypeCode(medicineTypeCode)
                        .Run();
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.HisMedicine_MoKhoaLoThuoc, String.Join(", ", logs))
                        .MedicineTypeCode(medicineTypeCode)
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
                    HIS_MEDICINE data = new HisMedicineGet().GetById(id);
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
                        result = DAOWorker.HisMedicineDAO.Update(data);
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
