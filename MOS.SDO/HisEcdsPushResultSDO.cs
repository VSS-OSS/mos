namespace MOS.SDO
{
    /// <summary>
    /// Ket qua lien thong (day len cong ECDS) cua 1 ca benh - dung de cap nhat hang loat
    /// cac cot doi soat tren HIS_ECDS_DISEASE_CASE. Bat buoc ID &gt; 0 (ca da ton tai).
    /// </summary>
    public class HisEcdsPushResultSDO
    {
        /// <summary>Khoa HIS_ECDS_DISEASE_CASE.ID (bat buoc).</summary>
        public long ID { get; set; }

        /// <summary>ID ca benh tren cong ECDS.</summary>
        public string ECDS_CASE_ID { get; set; }

        /// <summary>Ma ca benh cong ECDS tra ve.</summary>
        public string ECDS_CASE_CODE { get; set; }

        /// <summary>Trang thai day: 0=chua day, 1=da day, 2=loi.</summary>
        public short? PUSH_STATE { get; set; }

        /// <summary>Thoi diem day gan nhat (yyyyMMddHHmmss).</summary>
        public long? LAST_PUSH_TIME { get; set; }

        /// <summary>Thong diep/loi cong tra ve.</summary>
        public string PUSH_MESSAGE { get; set; }
    }
}
