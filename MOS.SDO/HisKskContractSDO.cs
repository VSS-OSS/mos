using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisKskContractSDO
    {
        public long KskContractId { get; set; }
        public long RequestRoomId { get; set; }
        public List<HisKskPatientSDO> KskPatients { get; set; }
        public string Loginname { get; set; }
        public string Username { get; set; }

        /// <summary>
        /// Ket qua tong hop sau khi import, phuc vu man hinh doi chieu (57616 - muc 3.3).
        /// Chi co gia tri o chieu tra ve.
        /// </summary>
        public KskImportSummarySDO ImportSummary { get; set; }
    }

    /// <summary>
    /// Tong hop ket qua import danh sach benh nhan kham suc khoe theo hop dong.
    /// </summary>
    public class KskImportSummarySDO
    {
        /// <summary>Tong so dong du lieu trong file import</summary>
        public int TotalRow { get; set; }

        /// <summary>So benh nhan duoc sinh ma benh nhan moi</summary>
        public int NewPatientRow { get; set; }

        /// <summary>So benh nhan duoc gan vao ma benh nhan da co</summary>
        public int MergedPatientRow { get; set; }

        /// <summary>So dong loi (khong import duoc)</summary>
        public int ErrorRow { get; set; }

        /// <summary>So dong co canh bao (van import duoc)</summary>
        public int WarningRow { get; set; }

        /// <summary>So dong bi loai vi trung voi dong khac trong cung file import</summary>
        public int DuplicatedInFileRow { get; set; }

        /// <summary>
        /// Danh sach ma benh nhan da co duoc gan them dot kham moi.
        /// </summary>
        public List<string> MergedPatientCodes { get; set; }

        public KskImportSummarySDO()
        {
            this.MergedPatientCodes = new List<string>();
        }
    }
}
