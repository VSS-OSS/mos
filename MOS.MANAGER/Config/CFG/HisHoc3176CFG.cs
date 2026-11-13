using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh lien thong Trung tam dieu hanh y te theo QD 3176.
    /// Gia tri doc truc tiep tu HIS_CONFIG (khong cache static) de khi doi cau hinh khong phai
    /// restart tien trinh nen.
    ///
    /// KHONG tao khoa cau hinh moi:
    ///   - Ket noi: dung chung MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO voi lien thong
    ///     Kham suc khoe va voi Frontend -> mat khau tai khoan tich hop chi nam o MOT cho.
    ///   - So ngay quet lai: dung chung MOS.CSDL_4750.RETRY_DAY_NUMBER.
    ///
    /// Khai bao khoa ket noi CHINH LA hanh dong bat lien thong (mac dinh tat): vien khong khai bao
    /// thi khong co gi thay doi so voi hien tai.
    /// </summary>
    public class HisHoc3176CFG
    {
        /// <summary>
        /// Dinh dang: MaCsyt|Username|Password|ClientId|MaTinh|GrantType|TokenUrl|PushUrl|PrivateKey
        /// 5 truong dau BAT BUOC (xem Hoc3176ConnectionADO.Parse).
        /// </summary>
        private const string CONNECTION_INFO_CFG = "MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO";

        /// <summary>
        /// Cong tac DUY NHAT de bat tu dong gui ban tin trang thai KCB (check-in) len cong.
        /// = 1 la bat. Mac dinh tat.
        ///
        /// Bat khoa nay la du: KHONG doi vien phai khai thu muc luu tep
        /// (MOS.EXPORT_XML.XML_CHECK_IN_FOLDER_PATH), KHONG doi vien phai bat luong xuat XML check-in
        /// cua cong giam dinh (MOS.EXPORT_XML.IS_AUTO_EXPORT_XML_CHECK_IN) — neu 2 khoa do da bat thi
        /// processor dung LAI ban tin cua luong do cho khoi ton, con khong thi tu dung ban tin.
        /// </summary>
        private const string IS_AUTO_SYNC_CHECKIN_CFG = "MOS.HOC_3176.IS_AUTO_SYNC_CHECKIN";

        /// <summary>Doc truc tiep tu HIS_CONFIG moi lan goi -> sua cau hinh khong phai restart tien trinh</summary>
        public static bool IS_AUTO_SYNC_CHECKIN
        {
            get
            {
                try
                {
                    return ConfigUtil.GetIntConfig(IS_AUTO_SYNC_CHECKIN_CFG) == 1;
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    return false;
                }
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
