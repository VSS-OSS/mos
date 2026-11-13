using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.EmrToolkit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh lien thong ket qua can lam sang qua cong EMRToolkit.
    /// Gia tri doc truc tiep tu HIS_CONFIG (khong cache static) de khi doi cau hinh khong phai
    /// restart tien trinh nen.
    ///
    /// KHONG tao khoa cau hinh moi: dung chung khoa
    /// HIS.Desktop.Plugins.EmrToolKit.ConnectionInfo voi luong import EMR va voi Frontend
    /// -> mat khau tai khoan tich hop chi nam o MOT cho.
    ///
    /// Khai bao loai can lam sang o vi tri thu 5 CHINH LA hanh dong bat lien thong (mac dinh tat):
    /// vien khong khai thi tien trinh khong day gi ca.
    /// </summary>
    public class HisEmrToolkitCFG
    {
        /// <summary>
        /// Dinh dang: BaseUrl|TaiKhoan|MatKhau|IDMauPhieu|SyncTypes|ViewTypes|ScanDayNumber|MaCskcb|TimeoutSecond
        /// 3 truong dau BAT BUOC (xem EmrToolkitConnectionADO.Parse).
        /// </summary>
        private const string CONNECTION_INFO_CFG = "HIS.Desktop.Plugins.EmrToolKit.ConnectionInfo";

        /// <summary>
        /// Thong tin ket noi cong cua chi nhanh.
        /// Uu tien cau hinh khai dung chi nhanh, khong co thi lay cau hinh chung (BRANCH_ID null).
        /// Tra null khi chua khai bao hoac khai thieu truong bat buoc.
        /// </summary>
        public static EmrToolkitConnectionADO Connection(long branchId)
        {
            try
            {
                return EmrToolkitConnectionADO.Parse(ConnectionInfo(branchId));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Gia tri tho cua khoa cau hinh theo chi nhanh</summary>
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
