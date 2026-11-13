using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisNumOrderBlock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisNumOrderIssue
{
    /// <summary>
    /// Giu cho khung gio kham (viec 54282).
    /// Mot dong HIS_NUM_ORDER_ISSUE co HOLD_EXPIRE_TIME khac null = dang giu tam;
    /// null = da dat that. Rang buoc UK1(ISSUE_DATE, NUM_ORDER_BLOCK_ID) la chot chong tranh chap.
    /// Toan bo thao tac dung SQL tho va lay gio bang SYSDATE cua may chu CSDL.
    /// </summary>
    internal class HisNumOrderIssueHoldUtil : BusinessBase
    {
        internal const string HOLD_MINUTE_CFG = "MOS.HIS_NUM_ORDER_BLOCK.HOLD_MINUTE";
        internal const string CHANNEL_HIS = "HIS";

        private const string SQL_SERVER_TIME =
            "SELECT TO_NUMBER(TO_CHAR(SYSDATE,'YYYYMMDDHH24MISS')) AS SERVER_TIME FROM DUAL";

        private const string SQL_SELECT_ROW =
            "SELECT ID, ISSUE_DATE, NUM_ORDER_BLOCK_ID, HOLD_EXPIRE_TIME, HOLD_OWNER, HOLD_CHANNEL "
            + " FROM HIS_NUM_ORDER_ISSUE WHERE NUM_ORDER_BLOCK_ID = :param0 AND ISSUE_DATE = :param1";

        private const string SQL_SELECT_ROW_BY_ID =
            "SELECT ID, ISSUE_DATE, NUM_ORDER_BLOCK_ID, HOLD_EXPIRE_TIME, HOLD_OWNER, HOLD_CHANNEL "
            + " FROM HIS_NUM_ORDER_ISSUE WHERE ID = :param0";

        //Chi xoa duoc dong chua gan vao bat ky nghiep vu nao. Day la hang rao cuoi cung,
        //khong tin vao CheckConstraint (dang la ham rong).
        private const string SQL_NOT_USED =
            " AND NOT EXISTS (SELECT 1 FROM HIS_SERVICE_REQ SR WHERE SR.NUM_ORDER_ISSUE_ID = I.ID) "
            + " AND NOT EXISTS (SELECT 1 FROM HIS_TREATMENT   T  WHERE T.NUM_ORDER_ISSUE_ID  = I.ID) "
            + " AND NOT EXISTS (SELECT 1 FROM HIS_APPOINTMENT A  WHERE A.NUM_ORDER_ISSUE_ID  = I.ID) ";

        internal HisNumOrderIssueHoldUtil()
            : base()
        {
        }

        internal HisNumOrderIssueHoldUtil(CommonParam paramUtil)
            : base(paramUtil)
        {
        }

        #region Tien ich dung chung

        /// <summary>
        /// Dua ngay kham ve dau ngay dang 14 so. Chap nhan client gui 8 so hoac kem gio.
        /// </summary>
        internal static long NormalizeIssueDate(long issueDate)
        {
            try
            {
                if (issueDate <= 0)
                {
                    return issueDate;
                }
                //8 chu so: yyyyMMdd
                if (issueDate < 100000000)
                {
                    return issueDate * 1000000;
                }
                return (issueDate / 1000000) * 1000000;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return issueDate;
            }
        }

        /// <summary>
        /// So phut giu cho. Nho hon hoac bang 0 = tat tinh nang.
        /// </summary>
        internal static int GetHoldMinute()
        {
            try
            {
                int minute = ConfigUtil.GetIntConfig(HOLD_MINUTE_CFG);
                return minute > 0 ? minute : 0;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return 0;
            }
        }

        /// <summary>
        /// Gio may chu CSDL dang 14 so. Khong dung gio may chu ung dung de tranh lech dong ho.
        /// </summary>
        internal long GetServerTime()
        {
            try
            {
                ServerTimeSDO sdo = DAOWorker.SqlDAO.GetSqlSingle<ServerTimeSDO>(SQL_SERVER_TIME);
                return sdo != null ? sdo.SERVER_TIME : 0;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return 0;
            }
        }

        private HisNumOrderIssueHoldRowSDO GetRow(long numOrderBlockId, long issueDate)
        {
            return DAOWorker.SqlDAO.GetSqlSingle<HisNumOrderIssueHoldRowSDO>(SQL_SELECT_ROW, numOrderBlockId, issueDate);
        }

        private HisNumOrderIssueHoldRowSDO GetRowById(long numOrderIssueId)
        {
            return DAOWorker.SqlDAO.GetSqlSingle<HisNumOrderIssueHoldRowSDO>(SQL_SELECT_ROW_BY_ID, numOrderIssueId);
        }

        private string ResolveOwner(string holdOwner)
        {
            return !string.IsNullOrWhiteSpace(holdOwner) ? holdOwner.Trim() : this.UserName;
        }

        /// <summary>
        /// Xoa cac luot giu da qua han cua dung block + ngay do (chi dong chua gan nghiep vu).
        /// </summary>
        internal void DeleteExpiredHold(long numOrderBlockId, long issueDate)
        {
            try
            {
                string sql = "DELETE FROM HIS_NUM_ORDER_ISSUE I "
                    + " WHERE I.NUM_ORDER_BLOCK_ID = :param0 AND I.ISSUE_DATE = :param1 "
                    + "   AND I.HOLD_EXPIRE_TIME IS NOT NULL "
                    + "   AND I.HOLD_EXPIRE_TIME < TO_NUMBER(TO_CHAR(SYSDATE,'YYYYMMDDHH24MISS')) "
                    + SQL_NOT_USED;
                DAOWorker.SqlDAO.Execute(sql, numOrderBlockId, issueDate);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #endregion

        #region Giu cho

        /// <summary>
        /// Giu tam mot block trong N phut. Chua tao y lenh.
        /// </summary>
        internal bool Hold(HisNumOrderBlockHoldSDO data, ref HisNumOrderBlockHoldResultSDO result)
        {
            try
            {
                if (data == null || data.NumOrderBlockId <= 0 || data.IssueDate <= 0 || data.RoomId <= 0)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }

                int holdMinute = GetHoldMinute();
                long serverTime = GetServerTime();

                //Tinh nang dang tat: khong tao dong nao, tra ve de client biet ma chay nhu cu.
                if (holdMinute <= 0)
                {
                    result = new HisNumOrderBlockHoldResultSDO();
                    result.HoldMinute = 0;
                    result.ServerTime = serverTime;
                    return true;
                }

                long issueDate = NormalizeIssueDate(data.IssueDate);
                string owner = ResolveOwner(data.HoldOwner);
                string channel = !string.IsNullOrWhiteSpace(data.HoldChannel) ? data.HoldChannel.Trim() : CHANNEL_HIS;

                //Chi ap dung cho phong co tick cap so theo khung gio
                if (HisRoomCFG.BLOCK_NUM_ORDER_ROOM_IDs == null || !HisRoomCFG.BLOCK_NUM_ORDER_ROOM_IDs.Contains(data.RoomId))
                {
                    SetKhungGioKhamKhongHopLe(data.RoomId, issueDate);
                    return false;
                }

                //Doc thong tin block qua dung ham ma giao dien dang dung: da loc theo phong + thu trong tuan
                HisNumOrderBlockOccupiedStatusFilter filter = new HisNumOrderBlockOccupiedStatusFilter();
                filter.ROOM_ID = data.RoomId;
                filter.ISSUE_DATE = issueDate;
                filter.NUM_ORDER_BLOCK_ID = data.NumOrderBlockId;
                filter.HOLD_OWNER = owner;
                List<HisNumOrderBlockSDO> blocks = new HisNumOrderBlockGet(param).GetOccupiedStatus(filter);
                HisNumOrderBlockSDO block = blocks != null ? blocks.FirstOrDefault() : null;
                if (block == null)
                {
                    SetKhungGioKhamKhongHopLe(data.RoomId, issueDate);
                    return false;
                }

                //Khong cho giu block da qua gio
                if (IsPastBlock(block, issueDate, serverTime))
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderBlock_KhungGioDaQuaGio, ToHourString(block.FROM_TIME));
                    return false;
                }

                //Nha luot giu cu cua chinh nguoi nay (truong hop doi sang o gio khac)
                if (data.ReleaseNumOrderIssueId.HasValue && data.ReleaseNumOrderIssueId.Value > 0)
                {
                    if (!Release(data.ReleaseNumOrderIssueId.Value, owner))
                    {
                        LogSystem.Warn("Khong nha duoc luot giu cu. NumOrderIssueId: " + data.ReleaseNumOrderIssueId.Value);
                    }
                }

                //Gianh cho: dam UK1 la thua. Thu toi da 2 lan de xu ly truong hop dong cu vua bi nha.
                for (int i = 0; i < 2; i++)
                {
                    DeleteExpiredHold(data.NumOrderBlockId, issueDate);

                    if (InsertHold(data.NumOrderBlockId, issueDate, holdMinute, owner, channel))
                    {
                        HisNumOrderIssueHoldRowSDO inserted = GetRow(data.NumOrderBlockId, issueDate);
                        if (inserted != null)
                        {
                            result = MakeResult(inserted, block, holdMinute, serverTime);
                            return true;
                        }
                    }

                    HisNumOrderIssueHoldRowSDO current = GetRow(data.NumOrderBlockId, issueDate);
                    if (current == null)
                    {
                        //Dong chiem cho vua bi nha dung luc: thu lai mot lan
                        continue;
                    }

                    //Da dat that
                    if (!current.HOLD_EXPIRE_TIME.HasValue)
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamNayDaDuocDangKy);
                        return false;
                    }

                    //Chinh minh dang giu: coi nhu gia han, client goi lai khong bi bao loi oan
                    if (!string.IsNullOrWhiteSpace(current.HOLD_OWNER) && current.HOLD_OWNER == owner)
                    {
                        if (ExtendHold(current.ID, owner, holdMinute))
                        {
                            HisNumOrderIssueHoldRowSDO extended = GetRowById(current.ID);
                            result = MakeResult(extended ?? current, block, holdMinute, serverTime);
                            return true;
                        }
                    }

                    //Nguoi khac dang giu
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioDangDuocNguoiKhacChon);
                    return false;
                }

                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioDangDuocNguoiKhacChon);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        private bool InsertHold(long numOrderBlockId, long issueDate, int holdMinute, string owner, string channel)
        {
            try
            {
                //ID de trong: trigger HIS_NUM_ORDER_ISSUE_1 tu cap tu sequence.
                //Han giu tinh bang SYSDATE cua CSDL, khong dung gio may chu ung dung.
                string sql = "INSERT INTO HIS_NUM_ORDER_ISSUE "
                    + " (ISSUE_DATE, NUM_ORDER_BLOCK_ID, HOLD_EXPIRE_TIME, HOLD_OWNER, HOLD_CHANNEL, CREATOR, APP_CREATOR) "
                    + " VALUES (:param0, :param1, "
                    + "         TO_NUMBER(TO_CHAR(SYSDATE + :param2/1440,'YYYYMMDDHH24MISS')), "
                    + "         :param3, :param4, :param5, 'MOS')";
                return DAOWorker.SqlDAO.Execute(sql, issueDate, numOrderBlockId, holdMinute, owner, channel, owner);
            }
            catch (Exception ex)
            {
                //Dam UK1 la truong hop binh thuong cua nghiep vu, khong phai loi he thong
                LogSystem.Warn("Khong gianh duoc block (co the do dam UK1). NumOrderBlockId: " + numOrderBlockId + ", ISSUE_DATE: " + issueDate + ". " + ex.Message);
                return false;
            }
        }

        private bool ExtendHold(long numOrderIssueId, string owner, int holdMinute)
        {
            try
            {
                string sql = "UPDATE HIS_NUM_ORDER_ISSUE "
                    + " SET HOLD_EXPIRE_TIME = TO_NUMBER(TO_CHAR(SYSDATE + :param0/1440,'YYYYMMDDHH24MISS')) "
                    + " WHERE ID = :param1 AND HOLD_OWNER = :param2 AND HOLD_EXPIRE_TIME IS NOT NULL";
                return DAOWorker.SqlDAO.Execute(sql, holdMinute, numOrderIssueId, owner);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private HisNumOrderBlockHoldResultSDO MakeResult(HisNumOrderIssueHoldRowSDO row, HisNumOrderBlockSDO block, int holdMinute, long serverTime)
        {
            HisNumOrderBlockHoldResultSDO result = new HisNumOrderBlockHoldResultSDO();
            result.NumOrderIssueId = row != null ? (long?)row.ID : null;
            result.HoldExpireTime = row != null ? row.HOLD_EXPIRE_TIME : null;
            result.NumOrder = block != null ? (long?)block.NUM_ORDER : null;
            result.FromTime = block != null ? block.FROM_TIME : null;
            result.ToTime = block != null ? block.TO_TIME : null;
            result.HoldMinute = holdMinute;
            result.ServerTime = serverTime;
            return result;
        }

        #endregion

        #region Nha cho

        /// <summary>
        /// Nha luot giu tam. Bat bien: dong khong con thi van coi la thanh cong.
        /// Khong bao gio dung toi dong da dat that.
        /// </summary>
        internal bool Release(long numOrderIssueId, string holdOwner)
        {
            try
            {
                if (numOrderIssueId <= 0)
                {
                    return false;
                }

                HisNumOrderIssueHoldRowSDO row = GetRowById(numOrderIssueId);
                if (row == null)
                {
                    //Da nha truoc do hoac tien trinh don da xu ly
                    return true;
                }

                if (!row.HOLD_EXPIRE_TIME.HasValue)
                {
                    //Da dat that: muon bo thi phai huy y lenh
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamNayDaDuocDangKy);
                    return false;
                }

                string owner = ResolveOwner(holdOwner);
                if (string.IsNullOrWhiteSpace(row.HOLD_OWNER) || row.HOLD_OWNER != owner)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioDangDuocNguoiKhacChon);
                    return false;
                }

                string sql = "DELETE FROM HIS_NUM_ORDER_ISSUE I "
                    + " WHERE I.ID = :param0 AND I.HOLD_OWNER = :param1 AND I.HOLD_EXPIRE_TIME IS NOT NULL "
                    + SQL_NOT_USED;
                return DAOWorker.SqlDAO.Execute(sql, numOrderIssueId, owner);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Chuyen luot giu tam thanh dat that (goi khi chot dat lich).
        /// Tra ve false neu dong khong con hoac da het han.
        /// </summary>
        internal bool ConfirmHold(long numOrderIssueId)
        {
            try
            {
                HisNumOrderIssueHoldRowSDO row = GetRowById(numOrderIssueId);
                if (row == null)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_HetHanGiuCho, GetHoldMinute().ToString());
                    return false;
                }

                //Da la dat that: hop le, khong lam gi them
                if (!row.HOLD_EXPIRE_TIME.HasValue)
                {
                    return true;
                }

                long serverTime = GetServerTime();
                if (serverTime > 0 && row.HOLD_EXPIRE_TIME.Value < serverTime)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_HetHanGiuCho, GetHoldMinute().ToString());
                    return false;
                }

                //CO Y KHONG xoa co giu cho o day. Trang thai "da dat" duoc suy tu viec co y lenh/ho so
                //tro toi dong nay (xem HisNumOrderBlockGetSql). Neu buoc luu phia sau that bai thi
                //khong ai tro toi, luot giu het han va block tu trong lai - khong bi khoa vinh vien.
                //Giu lai HOLD_OWNER/HOLD_CHANNEL con giup truy vet ai dat, dat tu kenh nao.
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Lay block cua mot dong cap so, de dien lai khung gio khi chot luot giu.
        /// </summary>
        internal HIS_NUM_ORDER_BLOCK GetBlockOfIssue(long numOrderIssueId)
        {
            try
            {
                HisNumOrderIssueHoldRowSDO row = GetRowById(numOrderIssueId);
                if (row == null)
                {
                    return null;
                }
                return new MOS.MANAGER.HisNumOrderBlock.HisNumOrderBlockGet(param).GetById(row.NUM_ORDER_BLOCK_ID);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Nha dong cap so cua y lenh (dung khi huy y lenh, doi phong, doi ngay).
        /// onlyFutureBlock = true: chi nha khi block con o tuong lai, dung yeu cau
        /// khong cho dat lai vao khung gio da qua.
        /// Luon go con tro ben y lenh truoc vi HIS_SERVICE_REQ_UK2 tinh ca y lenh da xoa mem.
        /// </summary>
        internal bool ReleaseIssueOfServiceReq(long numOrderIssueId, bool onlyFutureBlock)
        {
            try
            {
                if (numOrderIssueId <= 0)
                {
                    return true;
                }

                HisNumOrderIssueHoldRowSDO row = GetRowById(numOrderIssueId);
                if (row == null)
                {
                    return true;
                }

                if (onlyFutureBlock && !IsFutureBlock(row))
                {
                    //Block da qua gio: giu nguyen dong de khong ai dat lai duoc
                    return true;
                }

                //Go con tro o y lenh (ke ca y lenh da xoa mem) roi moi xoa cung dong cap so
                DAOWorker.SqlDAO.Execute(
                    "UPDATE HIS_SERVICE_REQ SET NUM_ORDER_ISSUE_ID = NULL, NUM_ORDER = NULL WHERE NUM_ORDER_ISSUE_ID = :param0",
                    numOrderIssueId);

                string sql = "DELETE FROM HIS_NUM_ORDER_ISSUE I WHERE I.ID = :param0 " + SQL_NOT_USED;
                return DAOWorker.SqlDAO.Execute(sql, numOrderIssueId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Tra so cua lich hen chua tiep don (huy lich hen tren HIS hoac iHanoi huy - viec 62017).
        /// Go con tro o lich hen roi xoa dong cap so; dong da gan y lenh/ho so thi giu nguyen.
        /// Loi chi ghi log, khong lam vo nghiep vu huy.
        /// </summary>
        internal bool ReleaseIssueOfAppointment(long numOrderIssueId)
        {
            try
            {
                if (numOrderIssueId <= 0)
                {
                    return true;
                }
                DAOWorker.SqlDAO.Execute(
                    "UPDATE HIS_APPOINTMENT SET NUM_ORDER_ISSUE_ID = NULL WHERE NUM_ORDER_ISSUE_ID = :param0",
                    numOrderIssueId);

                string sql = "DELETE FROM HIS_NUM_ORDER_ISSUE I WHERE I.ID = :param0 " + SQL_NOT_USED;
                return DAOWorker.SqlDAO.Execute(sql, numOrderIssueId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        #endregion

        #region Kiem tra thoi gian

        /// <summary>
        /// Block da qua gio chua. Chi so gio khi ngay kham la hom nay.
        /// </summary>
        private bool IsPastBlock(HisNumOrderBlockSDO block, long issueDate, long serverTime)
        {
            try
            {
                if (serverTime <= 0)
                {
                    return false;
                }
                long today = (serverTime / 1000000) * 1000000;
                if (issueDate < today)
                {
                    return true;
                }
                if (issueDate > today)
                {
                    return false;
                }
                long nowTime = serverTime % 1000000;
                long toTime = ToTimeNumber(block.TO_TIME);
                return toTime > 0 && toTime < nowTime;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsFutureBlock(HisNumOrderIssueHoldRowSDO row)
        {
            try
            {
                long serverTime = GetServerTime();
                if (serverTime <= 0)
                {
                    return false;
                }
                long today = (serverTime / 1000000) * 1000000;
                if (row.ISSUE_DATE > today)
                {
                    return true;
                }
                if (row.ISSUE_DATE < today)
                {
                    return false;
                }

                HIS_NUM_ORDER_BLOCK block = new MOS.MANAGER.HisNumOrderBlock.HisNumOrderBlockGet(param).GetById(row.NUM_ORDER_BLOCK_ID);
                if (block == null)
                {
                    return false;
                }
                long nowTime = serverTime % 1000000;
                long toTime = ToTimeNumber(block.TO_TIME);
                return toTime > 0 && toTime >= nowTime;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private long ToTimeNumber(string time)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(time))
                {
                    return 0;
                }
                return long.Parse(time.Replace(":", "").Trim());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return 0;
            }
        }

        private string ToHourString(string time)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(time) || time.Length < 4)
                {
                    return time;
                }
                return time.Substring(0, 2) + ":" + time.Substring(2, 2);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return time;
            }
        }

        private void SetKhungGioKhamKhongHopLe(long roomId, long issueDate)
        {
            try
            {
                string date = Inventec.Common.DateTime.Convert.TimeNumberToDateString(issueDate);
                V_HIS_ROOM room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.Where(o => o.ID == roomId).FirstOrDefault() : null;
                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamKhongHopLe,
                    room != null ? room.ROOM_NAME : "", date);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #endregion
    }
}
