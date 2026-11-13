using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu vao cua POST api/HisNumOrderBlock/Hold (viec 54282)
    /// </summary>
    public class HisNumOrderBlockHoldSDO
    {
        public long NumOrderBlockId { get; set; }
        public long IssueDate { get; set; }
        public long RoomId { get; set; }
        /// <summary>
        /// Dinh danh nguoi/phien dang giu cho. Kenh noi bo de trong thi BE tu lay loginname tu token.
        /// </summary>
        public string HoldOwner { get; set; }
        /// <summary>
        /// HIS/WEB/APP/ZALO. Kenh ngoai do BE tu gan theo cong vao.
        /// </summary>
        public string HoldChannel { get; set; }
        /// <summary>
        /// Ma giu cho cu cua chinh nguoi nay can nha (khi doi sang o gio khac).
        /// </summary>
        public long? ReleaseNumOrderIssueId { get; set; }
    }

    /// <summary>
    /// Du lieu ra cua POST api/HisNumOrderBlock/Hold
    /// </summary>
    public class HisNumOrderBlockHoldResultSDO
    {
        public long? NumOrderIssueId { get; set; }
        public long? NumOrder { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public long? HoldExpireTime { get; set; }
        /// <summary>
        /// So phut giu cho dang cau hinh. Bang 0 = tinh nang dang tat.
        /// </summary>
        public int HoldMinute { get; set; }
        /// <summary>
        /// Gio hien tai cua may chu DB, de client tu dem nguoc.
        /// </summary>
        public long ServerTime { get; set; }
    }

    /// <summary>
    /// Du lieu vao cua POST api/HisNumOrderBlock/Release
    /// </summary>
    public class HisNumOrderBlockReleaseSDO
    {
        public long NumOrderIssueId { get; set; }
        public string HoldOwner { get; set; }
    }

    /// <summary>
    /// Du lieu ra cua GET api/HisNumOrderBlock/GetHoldSetting
    /// </summary>
    public class HisNumOrderBlockHoldSettingSDO
    {
        public int HoldMinute { get; set; }
        public long ServerTime { get; set; }
    }

    /// <summary>
    /// Dong HIS_NUM_ORDER_ISSUE doc bang SQL tho (EDMX chua co 3 cot HOLD_*)
    /// </summary>
    public class HisNumOrderIssueHoldRowSDO
    {
        public long ID { get; set; }
        public long ISSUE_DATE { get; set; }
        public long NUM_ORDER_BLOCK_ID { get; set; }
        public long? HOLD_EXPIRE_TIME { get; set; }
        public string HOLD_OWNER { get; set; }
        public string HOLD_CHANNEL { get; set; }
    }

    /// <summary>
    /// Gio hien tai cua may chu co so du lieu
    /// </summary>
    public class ServerTimeSDO
    {
        public long SERVER_TIME { get; set; }
    }
}
