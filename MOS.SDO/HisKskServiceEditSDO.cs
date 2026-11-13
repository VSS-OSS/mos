using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// 58013 - Sua dich vu cho nhieu ho so kham suc khoe hop dong (them / xoa / doi phong thuc hien).
    /// Input va output dung chung 1 doi tuong (giong HisKskContractSDO cua chuc nang Import).
    /// </summary>
    public class HisKskServiceEditSDO
    {
        public long KskContractId { get; set; }
        public long RequestRoomId { get; set; }
        /// <summary>Nguoi chi dinh cho cac y lenh tao moi (giong Import)</summary>
        public string Loginname { get; set; }
        public string Username { get; set; }
        /// <summary>Thoi gian y lenh cho y lenh tao moi. Null/0 -> thoi gian vao vien cua ho so</summary>
        public long? IntructionTime { get; set; }
        public List<long> TreatmentIds { get; set; }
        public List<KskServiceAddSDO> AddServices { get; set; }
        public List<long> DeleteServiceIds { get; set; }
        public List<KskServiceChangeRoomSDO> ChangeRooms { get; set; }

        /// <summary>Ket qua xu ly theo tung ho so, tung thao tac. Chi co gia tri o chieu tra ve</summary>
        public List<KskServiceEditResultSDO> Results { get; set; }
        /// <summary>Tong hop ket qua. Chi co gia tri o chieu tra ve</summary>
        public KskServiceEditSummarySDO Summary { get; set; }
    }

    public class KskServiceAddSDO
    {
        /// <summary>Nhom dich vu KSK (HIS_KSK) chua dich vu</summary>
        public long KskId { get; set; }
        public long ServiceId { get; set; }
        /// <summary>Phong thuc hien. Null -> lay theo HIS_KSK_SERVICE.ROOM_ID</summary>
        public long? RoomId { get; set; }
    }

    public class KskServiceChangeRoomSDO
    {
        public long ServiceId { get; set; }
        public long NewRoomId { get; set; }
    }

    public class KskServiceEditResultSDO
    {
        public long TreatmentId { get; set; }
        public string TreatmentCode { get; set; }
        public string PatientName { get; set; }
        /// <summary>KskServiceEditAction</summary>
        public string Action { get; set; }
        public long ServiceId { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        /// <summary>KskServiceEditResultType</summary>
        public short ResultType { get; set; }
        public List<string> Descriptions { get; set; }
    }

    public class KskServiceEditSummarySDO
    {
        public int TotalTreatment { get; set; }
        public int SuccessTreatment { get; set; }
        public int ErrorTreatment { get; set; }
        public int AddedCount { get; set; }
        public int SkippedDuplicateCount { get; set; }
        public int DeletedCount { get; set; }
        public int NotDeletedCount { get; set; }
        public int ChangedRoomCount { get; set; }
        public int NotChangedRoomCount { get; set; }
    }

    /// <summary>
    /// Thao tac tren dich vu (gia tri cua KskServiceEditResultSDO.Action)
    /// </summary>
    public class KskServiceEditAction
    {
        /// <summary>Them dich vu</summary>
        public const string ADD = "ADD";
        /// <summary>Xoa dich vu</summary>
        public const string DELETE = "DELETE";
        /// <summary>Doi phong thuc hien</summary>
        public const string CHANGE_ROOM = "CHANGE_ROOM";
    }

    /// <summary>
    /// Ket qua xu ly (gia tri cua KskServiceEditResultSDO.ResultType)
    /// </summary>
    public class KskServiceEditResultType
    {
        /// <summary>Thanh cong</summary>
        public const short SUCCESS = 1;
        /// <summary>Bo qua: da co dich vu / khong co dich vu / da o phong moi</summary>
        public const short SKIPPED = 2;
        /// <summary>Loi: khong xu ly, ho so da duoc rollback</summary>
        public const short ERROR = 3;
    }
}
