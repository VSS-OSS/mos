using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Mot cap URL can doi cho van ban EMR dang duoc HIS luu ban sao
    /// (HIS_TRACKING.EMR_DOCUMENT_URL, HIS_INFUSION.EMR_DOCUMENT_URL).
    /// Dung khi file cua EMR duoc chuyen kho luu tru (vd tu o dia FSS sang MongoDB)
    /// va chi can doi URL, KHONG doi trang thai ky.
    /// </summary>
    public class EmrDocumentUrlChangeSDO
    {
        /// <summary>Ma van ban EMR (EMR_DOCUMENT_CODE).</summary>
        public string DocumentCode { get; set; }

        /// <summary>URL dang luu trong HIS. Chi cap nhat dong co URL dung bang gia tri nay.</summary>
        public string OldUrl { get; set; }

        /// <summary>URL moi.</summary>
        public string NewUrl { get; set; }
    }

    /// <summary>Ket qua doi URL cho tung cap.</summary>
    public class EmrDocumentUrlChangeResultSDO
    {
        public string DocumentCode { get; set; }
        public string OldUrl { get; set; }
        public string NewUrl { get; set; }

        /// <summary>So dong HIS_TRACKING da doi.</summary>
        public int TrackingCount { get; set; }

        /// <summary>So dong HIS_INFUSION da doi.</summary>
        public int InfusionCount { get; set; }

        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
