using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisKskPatientSDO
    {
        public HIS_PATIENT Patient { get; set; }
        public long IntructionTime { get; set; }
        public long KskOrder { get; set; }
        public long KskId { get; set; }
        public long? AdditionKskId { get; set; }
        public List<long> AdditionServiceIds { get; set; }
        public bool IsError { get; set; }
        public string Barcode { get; set; }
        public List<string> Descriptions = new List<string>();
        public string HrmKskCode { get; set; }
        public string HrmEmployeeCode { get; set; }
        public string IcdCode { get; set; }
        public string IcdName { get; set; }
        public string IcdSubCode { get; set; }
        public string IcdText { get; set; }

        /// <summary>
        /// Dien dieu tri cua ho so KSK. Null: mac dinh la Kham (giu nhu cu).
        /// </summary>
        public long? TreatmentTypeId { get; set; }

        #region Ket qua kiem tra trung benh nhan khi import (57616)

        /// <summary>
        /// True: dong import sinh ma benh nhan moi.
        /// False: dong import duoc gan vao benh nhan da co tren he thong.
        /// </summary>
        public bool IsNewPatient { get; set; }

        /// <summary>
        /// ID benh nhan da co duoc xac dinh la trung. Null neu la benh nhan moi.
        /// </summary>
        public long? MatchedPatientId { get; set; }

        /// <summary>
        /// Ma benh nhan da co duoc xac dinh la trung. Null neu la benh nhan moi.
        /// </summary>
        public string MatchedPatientCode { get; set; }

        /// <summary>
        /// Can cu xac dinh trung. Xem MOS.SDO.KskPatientMatchType.
        /// </summary>
        public string MatchedBy { get; set; }

        /// <summary>
        /// Cac canh bao cua dong import (trung nhieu benh nhan, trung dong trong file, thieu CCCD...).
        /// Khac Descriptions: canh bao KHONG lam dong import that bai.
        /// </summary>
        public List<string> Warnings = new List<string>();

        /// <summary>
        /// True: dong bi loai vi trung voi mot dong khac trong cung file import.
        /// </summary>
        public bool IsDuplicatedInFile { get; set; }

        #endregion
    }

    /// <summary>
    /// Can cu xac dinh trung benh nhan khi import danh sach kham suc khoe theo hop dong.
    /// </summary>
    public class KskPatientMatchType
    {
        /// <summary>Trung theo ma benh nhan nhap tay trong file import</summary>
        public const string PATIENT_CODE = "PATIENT_CODE";

        /// <summary>
        /// Trung theo so giay to tuy than (CCCD hoac CMND)
        /// - can cu dinh danh khi khong nhap ma benh nhan
        /// </summary>
        public const string IDENTIFICATION = "IDENTIFICATION";
    }
}
