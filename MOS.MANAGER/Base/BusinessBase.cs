using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using MOS.MANAGER.Token;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;

namespace MOS.MANAGER.Base
{
    public abstract class BusinessBase : EntityBase
    {
        public BusinessBase()
            : base()
        {
            param = new CommonParam();
            try
            {
                UserName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                param.Now = Inventec.Common.DateTime.Get.Now() ?? 0;
            }
            catch (Exception)
            {
            }
        }

        public BusinessBase(CommonParam paramBusiness)
            : base()
        {
            param = (paramBusiness != null ? paramBusiness : new CommonParam());
            try
            {
                UserName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                param.Now = Inventec.Common.DateTime.Get.Now() ?? 0;
            }
            catch (Exception)
            {
            }
        }

        protected CommonParam param { get; set; }

        protected void TroubleCheck()
        {
            try
            {
                if (param.HasException || (param.BugCodes != null && param.BugCodes.Count > 0))
                {
                    MethodName = new System.Diagnostics.StackTrace().GetFrame(1).GetMethod().Name;
                    TroubleCache.Add(GetInfoProcess() + (param.HasException ? "param.HasException." : "") + param.GetBugCode());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        public ApiResultObject<T> PackCollectionResult<T>(T listData)
        {
            ApiResultObject<T> result = new ApiResultObject<T>();
            try
            {
                result.SetValue(listData, listData != null, param);
            }
            catch (Exception ex)
            {
                Logging("Co exception khi dong goi ApiResultObject.", LogType.Error);
                LogSystem.Error(ex);
            }
            return result;
        }

        public ApiResultObject<T> PackResult<T>(T data, bool isSuccess)
        {
            ApiResultObject<T> result = new ApiResultObject<T>();
            try
            {
                result.SetValue(data, isSuccess, param);
            }
            catch (Exception ex)
            {
                Logging("Co exception khi dong goi ApiResultObject.", LogType.Error);
                LogSystem.Error(ex);
            }
            return result;
        }

        public ApiResultObject<T> PackSuccess<T>(T data)
        {
            ApiResultObject<T> result = new ApiResultObject<T>();
            try
            {
                result.SetValue(data, true, param);
            }
            catch (Exception ex)
            {
                Logging("Co exception khi dong goi ApiResultObject.", LogType.Error);
                LogSystem.Error(ex);
            }
            return result;
        }

        public ApiResultObject<T> PackSingleResult<T>(T data)
        {
            ApiResultObject<T> result = new ApiResultObject<T>();
            try
            {
                if (typeof(T) == typeof(bool))
                {
                    bool t = bool.Parse(data.ToString());
                    result.SetValue(data, t, param);
                }
                else
                {
                    result.SetValue(data, data != null, param);
                }
            }
            catch (Exception ex)
            {
                Logging("Co exception khi dong goi ApiResultObject.", LogType.Error);
                LogSystem.Error(ex);
            }
            return result;
        }

        internal bool HasWorkPlaceInfo(long roomId, ref WorkPlaceSDO workPlace)
        {
            try
            {
                workPlace = TokenManager.GetWorkPlace(roomId);
                if (workPlace == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.KhongCoThongTinPhongLamViec);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        internal bool CheckWorkPlaceSet(bool setWorkPlaceInfo, long RequestRoomId, ref WorkPlaceSDO workPlace)
        {
            try
            {
                workPlace = new WorkPlaceSDO();
                if (setWorkPlaceInfo)
                {
                    if (!this.HasWorkPlaceInfo(RequestRoomId, ref workPlace))
                    {
                        return false;
                    }
                }
                else
                {
                    V_HIS_ROOM room = HisRoomCFG.DATA.Where(o => o.ID == RequestRoomId).FirstOrDefault();
                    if (room == null)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("request_room_id ko hop le.");
                        return false;
                    }

                    workPlace.RoomId = room.ID;
                    workPlace.DepartmentId = room.DEPARTMENT_ID;
                    workPlace.BranchId = room.BRANCH_ID;
                    if (room.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN)
                    {
                        V_HIS_CASHIER_ROOM cashierRoom = HisCashierRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == room.ID);
                        workPlace.CashierRoomId = cashierRoom.ID;
                    }
                    else
                    {
                        workPlace.CashierRoomId = room.DEFAULT_CASHIER_ROOM_ID;
                    }
                    //workPlace.CashierRoomId = room.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN ? room.ID : room.DEFAULT_CASHIER_ROOM_ID;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }



        internal bool IsWorkingAtRoom(long roomId, long workingRoomId)
        {
            if (roomId != workingRoomId)
            {
                V_HIS_ROOM room = HisRoomCFG.DATA.Where(o => o.ID == roomId).FirstOrDefault();
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.BanDangKhongLamViecTaiPhong, room.ROOM_NAME);
                return false;
            }
            return true;
        }

        internal bool IsWorkingAtDepartment(long departmentId, long workingDepartmentId)
        {
            if (workingDepartmentId != departmentId)
            {
                HIS_DEPARTMENT department = HisDepartmentCFG.DATA.Where(o => o.ID == departmentId).FirstOrDefault();
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.BanDangKhongLamViecTaiKhoa, department.DEPARTMENT_NAME);
                return false;
            }
            return true;
        }

        internal List<string> GetBugCodes()
        {
            return this.param != null ? this.param.BugCodes : null;
        }

        internal List<string> GetMessages()
        {
            return this.param != null ? this.param.Messages : null;
        }

        internal List<string> GetMessageCodes()
        {
            return this.param != null ? this.param.MessageCodes : null;
        }
    }

    /// <summary>
    /// Helper sinh key bind variable duy nhat trong pham vi mot Dictionary param.
    /// Ham sinh SQL tu dinh nghia key + gan gia tri tai cho, ghep ":" + AddP(...) vao text SQL.
    /// Key theo Count nen duy nhat trong toan khoi BEGIN...END khi Execute(List&lt;string&gt;, Dictionary).
    /// </summary>
    internal static class SqlBind
    {
        internal static string AddP(Dictionary<string, object> ps, object value)
        {
            string k = "p" + ps.Count;
            ps[k] = value;
            return k;
        }

        /// <summary>
        /// Sinh dieu kien IN bind variable bang DAOWorker.SqlDAO.BuildInClause (khong tu cai lai logic),
        /// ghi tham so thang vao Dictionary chung ps. Boc lai chi de:
        /// - prefix duy nhat trong khoi BEGIN...END ("in" + ps.Count) -> khong de khoa giua cac cau;
        /// - filler = gia tri cuoi thay vi default(T)=0 -> ket qua khong phu thuoc co ban ghi ID 0 hay khong;
        /// - danh sach rong/null luon tra dieu kien false (DAO tra rong khi null).
        /// </summary>
        internal static string AddIn<T>(Dictionary<string, object> ps, string col, List<T> values)
        {
            if (values == null || values.Count == 0)
            {
                return "1 = 0";
            }
            MOS.DAO.Sql.SqlBuildResult r = new MOS.DAO.Sql.SqlBuildResult();
            r.Parameters = ps;
            DAOWorker.SqlDAO.BuildInClause(r, col, "in" + ps.Count, values, values[values.Count - 1]);
            return r.Conditions[0];
        }

        /// <summary>
        /// Dieu kien NOT IN bind variable, boc DAOWorker.SqlDAO.BuildNotInClause (DAO ghi tham so vao r.Parameters = ps).
        /// Danh sach rong/null: khong loai tru gi -> "1 = 1" (giong AddNotInClause cu).
        /// </summary>
        internal static string AddNotIn(Dictionary<string, object> ps, string col, List<long> values)
        {
            if (values == null || values.Count == 0)
            {
                return "1 = 1";
            }
            MOS.DAO.Sql.SqlBuildResult r = new MOS.DAO.Sql.SqlBuildResult();
            r.Parameters = ps;
            List<object> objs = values.Select(o => (object)o).ToList();
            DAOWorker.SqlDAO.BuildNotInClause<object>(r, col, "nin" + ps.Count, objs, ps, objs[objs.Count - 1]);
            return r.Conditions[0];
        }
    }
}
