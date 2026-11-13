using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    /// <summary>
    /// Dieu kien loc cho man hinh danh sach BN cho xu ly Giai phau benh.
    /// Dung cho view V_HIS_SERE_SERV_GPBL.
    /// Cac truong duoc giu tuong duong voi bo loc cua man hinh
    /// "Xu ly yeu cau kham/cls/pttt" (HisServiceReqLViewFilter) de man hinh moi
    /// giu nguyen duoc bo loc nhu yeu cau nghiep vu.
    /// </summary>
    public class HisSereServViewGpblFilter : FilterBase
    {
        public HisSereServViewGpblFilter()
            : base()
        {
        }

        #region Loai dich vu / loai y lenh (dung de chot pham vi Giai phau benh)

        /// <summary>Loai dich vu (HIS_SERVICE_TYPE). Giai phau benh = 15.</summary>
        public long? TDL_SERVICE_TYPE_ID { get; set; }
        public List<long> TDL_SERVICE_TYPE_IDs { get; set; }

        /// <summary>Loai y lenh (HIS_SERVICE_REQ_TYPE). Giai phau benh = 13.</summary>
        public long? SERVICE_REQ_TYPE_ID { get; set; }
        public List<long> SERVICE_REQ_TYPE_IDs { get; set; }

        #endregion

        #region Trang thai xu ly

        /// <summary>Trang thai y lenh. "Chua ket thuc" = [1 (CXL), 2 (DXL)].</summary>
        public List<long> SERVICE_REQ_STT_IDs { get; set; }
        public long? SERVICE_REQ_STT_ID { get; set; }

        /// <summary>Loc theo co "khong thuc hien".</summary>
        public bool? HAS_EXECUTE { get; set; }

        #endregion

        #region Thoi gian

        /// <summary>Thoi gian y lenh, dang so 14 chu so YYYYMMDDHHMMSS.</summary>
        public long? INTRUCTION_TIME_FROM { get; set; }
        public long? INTRUCTION_TIME_TO { get; set; }

        /// <summary>Loc theo dung mot NGAY y lenh, dang so 8 chu so YYYYMMDD.</summary>
        public long? INTRUCTION_DATE__EQUAL { get; set; }

        /// <summary>Loc theo dung mot THANG y lenh, dang so 6 chu so YYYYMM.</summary>
        public long? INTRUCTION_MONTH__EQUAL { get; set; }

        /// <summary>Thoi gian bat dau xu ly.</summary>
        public long? BEGIN_TIME_FROM { get; set; }
        public long? BEGIN_TIME_TO { get; set; }

        /// <summary>Thoi gian ket thuc (tra ket qua).</summary>
        public long? END_TIME_FROM { get; set; }
        public long? END_TIME_TO { get; set; }

        #endregion

        #region Khoa / Phong

        /// <summary>Khoa chi dinh.</summary>
        public long? TDL_REQUEST_DEPARTMENT_ID { get; set; }
        public List<long> TDL_REQUEST_DEPARTMENT_IDs { get; set; }

        /// <summary>Phong chi dinh.</summary>
        public long? TDL_REQUEST_ROOM_ID { get; set; }
        public List<long> TDL_REQUEST_ROOM_IDs { get; set; }

        /// <summary>Phong thuc hien.</summary>
        public long? TDL_EXECUTE_ROOM_ID { get; set; }
        public List<long> TDL_EXECUTE_ROOM_IDs { get; set; }

        /// <summary>Khoa thuc hien.</summary>
        public long? TDL_EXECUTE_DEPARTMENT_ID { get; set; }
        public List<long> TDL_EXECUTE_DEPARTMENT_IDs { get; set; }

        #endregion

        #region Doi tuong thanh toan

        public long? PATIENT_TYPE_ID { get; set; }
        public List<long> PATIENT_TYPE_IDs { get; set; }

        #endregion

        #region Tim kiem

        /// <summary>Ma chi dinh (F3) - so khop tuyet doi.</summary>
        public string SERVICE_REQ_CODE__EXACT { get; set; }

        /// <summary>Ma benh nhan (F8) - so khop tuyet doi.</summary>
        public string TDL_PATIENT_CODE__EXACT { get; set; }

        /// <summary>Ma dieu tri - so khop tuyet doi.</summary>
        public string TDL_TREATMENT_CODE__EXACT { get; set; }

        // Tu khoa tim kiem (F2) dung truong KEY_WORD ke thua tu FilterBase.
        // Tim theo ma chi dinh, ma dieu tri, ma benh nhan, ten benh nhan,
        // ma va ten dich vu. Xem cach dich sang dieu kien loc tai
        // MOS.MANAGER\HisSereServ\Get\HisSereServViewGpblFilterQuery.cs

        /// <summary>So luu tru giai phau benh ly (so GPBL).</summary>
        public string GPBL_STORE_CODE__EXACT { get; set; }

        /// <summary>Chi lay cac ban ghi DA co so GPBL (true) hoac CHUA co (false).</summary>
        public bool? HAS_GPBL_STORE_CODE { get; set; }

        #endregion
    }
}
