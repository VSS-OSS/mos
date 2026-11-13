using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh lien thong Cong tiep nhan Kho du lieu y te tinh Vinh Long (phan viec cua BE — Phase 3).
    /// Cac gia tri duoc doc truc tiep tu HIS_CONFIG (khong cache static) de khi doi cau hinh
    /// khong phai restart tien trinh nen.
    ///
    /// KHONG co khoa cau hinh rieng: dung lai cong tac + so ngay retry cua CSDL 4750
    /// (MOS.CSDL_4750.IS_AUTO_SYNC, MOS.CSDL_4750.RETRY_DAY_NUMBER) va khoa ket noi cua Frontend
    /// (MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO).
    /// </summary>
    public class HisVlgKdlytCFG
    {
        /// <summary>
        /// Thong tin ket noi dung CHUNG voi Frontend (Phase 1 da khai bao), khong tao khoa moi
        /// de mat khau tai khoan tich hop chi nam o mot cho duy nhat.
        /// Dinh dang: MaDonVi|Username|Password|TokenUrl|PushUrl
        /// </summary>
        private const string CONNECTION_INFO_CFG = "MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO";

        /// <summary>
        /// Bat/tat viec BE tu ban su kien check-in va bat dau kham len cong.
        ///
        /// DUNG CHUNG cong tac MOS.CSDL_4750.IS_AUTO_SYNC voi cong CSDL 4750 cu: theo tai lieu
        /// "API Document CongTiepNhan" V1.3, nhom API moi (/api/kham-chua-benh/check-in,
        /// /api/kham-chua-benh/bat-dau-kham) la phien ban thay the cua nhom API cu
        /// (/csdl-4750/dong-bo-check-in-kcb, /csdl-4750/dong-bo-bat-dau-kham-kcb) — cung mot cong
        /// cua tinh Vinh Long, nen cung mot cong tac bat/tat, KHONG them khoa cau hinh moi.
        ///
        /// An toan da vien: bat cong tac nay chua du de day len cong moi — con phai co khoa ket noi
        /// MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO (xem ConnectionInfo). Vien dang dung CSDL 4750
        /// ma khong khai bao khoa do thi khong co gi thay doi.
        /// </summary>
        public static bool IS_AUTO_SYNC
        {
            get
            {
                return HisCsdl4750CFG.IS_AUTO_SYNC;
            }
        }

        /// <summary>
        /// So ngay (theo thoi gian vao vien) ma tien trinh nen quet de day lai —
        /// dung chung MOS.CSDL_4750.RETRY_DAY_NUMBER (mac dinh 30 ngay)
        /// </summary>
        public static int RETRY_DAY_NUMBER
        {
            get
            {
                return HisCsdl4750CFG.RETRY_DAY_NUMBER;
            }
        }

        /// <summary>
        /// Thong tin ket noi cong cua chi nhanh.
        /// Uu tien cau hinh khai bao dung chi nhanh, neu khong co thi lay cau hinh chung (BRANCH_ID null)
        /// </summary>
        public static string ConnectionInfo(long branchId)
        {
            string result = "";
            try
            {
                List<HIS_CONFIG> configs = Loader.GetConfig(CONNECTION_INFO_CFG, branchId);
                if (configs != null && configs.Count > 0)
                {
                    HIS_CONFIG config = configs.Where(o => o.BRANCH_ID == branchId).FirstOrDefault();
                    if (config == null)
                    {
                        config = configs.Where(o => !o.BRANCH_ID.HasValue).FirstOrDefault();
                    }

                    if (config != null)
                    {
                        result = !String.IsNullOrWhiteSpace(config.VALUE) ? config.VALUE : config.DEFAULT_VALUE;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static void Reload()
        {
        }
    }
}
