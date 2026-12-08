using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisTreatmentXmlResultSDO
    {
        public long TreatmentId { get; set; }
        public long XmlResult { get; set; }
        public string Description { get; set; }
        public string CheckCode { get; set; }

        #region vCong60263 - bo sung de ghi thoi diem gui va mot dong nhat ky
        //Tat ca deu nullable: ban cai cu khong gui len van chay dung nhu truoc.

        /// <summary>Thoi diem gui (yyyyMMddHHmmss). Rong: lay gio may chu.</summary>
        public Nullable<long> SendTime { get; set; }

        /// <summary>Hinh thuc gui: 1 = tu dong theo lich, 2 = can bo gui tay. Rong: hieu la 2.</summary>
        public Nullable<short> SendMode { get; set; }

        /// <summary>Ten may tram thuc hien lan gui.</summary>
        public string MachineName { get; set; }

        /// <summary>Ma luot gui - cac ho so cung mot luot chay mang cung ma.</summary>
        public string SendRoundCode { get; set; }

        /// <summary>
        /// May tram de nghi ghi nhat ky. CHI LA DE NGHI - quyet dinh cuoi cung
        /// van do cau hinh may chu MOS.HIS_TREATMENT.XML130_SAVE_SEND_LOG.
        /// </summary>
        public Nullable<bool> IsWriteLog { get; set; }

        /// <summary>
        /// Lan ghi nhan nay co thuc su GUI len cong tiep nhan hay khong.
        /// false = chi xuat file XML ra thu muc (vien dat khong ky file, hoac dat "khong gui")
        /// -> KHONG ghi XML130_SEND_TIME va KHONG ghi mot dong nhat ky.
        /// Rong = coi nhu co gui: ban cu khong truyen truong nay van chay dung nhu truoc.
        /// </summary>
        public Nullable<bool> IsSent { get; set; }
        #endregion

        public bool? IsSent { get; set; }
    }
}
