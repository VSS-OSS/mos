using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisSereServExtConflictResultSDO
    {
        public bool HasConflict { get; set; }
        public bool HasBlock { get; set; }
        public bool HasWarning { get; set; }
        public List<ConflictDetailSDO> ConflictDetails { get; set; }
    }

    public class ConflictDetailSDO
    {
        public short? ConfigTimeConflict { get; set; }
        public long? MachineId { get; set; }
        public string MachineCode { get; set; }
        public string MachineName { get; set; }
        public List<ConflictSereServExtSDO> ConflictSereServExts { get; set; }
    }
    public class ConflictSereServExtSDO
    {
        public long ID { get; set; }
        public long? MACHINE_ID { get; set; }
        public string MACHINE_CODE { get; set; }
        /// <summary>
        /// Danh sach id may (ngan cach boi dau phay), chi co du lieu khi ban ghi dat nhieu may
        /// </summary>
        public string MACHINE_IDS { get; set; }
        /// <summary>
        /// Danh sach ma may (ngan cach boi dau phay), chi co du lieu khi ban ghi dat nhieu may
        /// </summary>
        public string MACHINE_CODES { get; set; }
        public long? TDL_SERVICE_REQ_ID { get; set; }
        public string SERVICE_REQ_CODE { get; set; }
        public long? BEGIN_TIME { get; set; }
        public long? END_TIME { get; set; }
    }
}
