using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisConfig;
using SDA.Filter;
using System;
using System.Linq;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace MOS.MANAGER.Config
{
    public class Loader : BusinessBase
    {
        private static Object thisLock = new Object();

        public static List<HIS_CONFIG> CONFIGs = new List<HIS_CONFIG>();

        /// <summary>
        /// Lan nap moi phai co it nhat ty le nay so voi danh sach dang dung moi duoc ghi de.
        /// DAO nuot loi Oracle va tra ve danh sach rong (khong bao loi), nen neu ghi de vo dieu kien
        /// thi 1 lan DB loi/cham luc khoi dong hoac luc sua cau hinh se lam MOS chay voi cau hinh rong
        /// cho toi khi khoi dong lai (su co QR Da lieu TW 07/11/2026).
        /// </summary>
        private const double MIN_RATIO_WITH_CURRENT = 0.5;

        /// <summary>
        /// Khoang cach toi thieu giua 2 lan tu nap lai khi phat hien danh sach cau hinh dang rong.
        /// </summary>
        private const int RECOVER_INTERVAL_SECONDS = 30;
        private static int isRecovering = 0;
        private static DateTime lastRecoverAttempt = DateTime.MinValue;

        public static bool RefreshConfig()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Bat dau get HisConfig.");
                List<HIS_CONFIG> data = new HisConfigGet().Get(new HisConfigFilterQuery());
                List<HIS_CONFIG> current = CONFIGs;
                int newCount = data != null ? data.Count : 0;
                int currentCount = current != null ? current.Count : 0;
                LogSystem.Info(string.Format("Ket thuc get HisConfig. So dong nap duoc: {0}. So dong dang dung: {1}.", newCount, currentCount));

                if (newCount == 0)
                {
                    LogSystem.Error("Nap HisConfig tra ve rong (DB loi/mat ket noi/qua thoi gian?). Giu nguyen danh sach cau hinh dang dung, KHONG ghi de.");
                    return false;
                }
                if (currentCount > 0 && newCount < currentCount * MIN_RATIO_WITH_CURRENT)
                {
                    LogSystem.Error(string.Format("Nap HisConfig chi duoc {0} dong, it hon {1}% so voi {2} dong dang dung. Nghi nap loi => giu nguyen danh sach dang dung, KHONG ghi de.", newCount, (int)(MIN_RATIO_WITH_CURRENT * 100), currentCount));
                    return false;
                }

                lock (thisLock)
                {
                    CONFIGs = data;
                    result = true;
                    LogSystem.Info("Load du lieu cau hinh HisConfig thanh cong.");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Danh sach cau hinh dang rong (lan nap luc khoi dong loi, hoac chua tung nap) thi tu nap lai o luong nen.
        /// Moi lan chi 1 luong nap, cach nhau toi thieu RECOVER_INTERVAL_SECONDS giay.
        /// Nap duoc thi goi Reload() cua cac lop CFG vi trong luc rong chung co the da cache gia tri mac dinh.
        /// </summary>
        private static void RecoverIfEmpty()
        {
            try
            {
                List<HIS_CONFIG> current = CONFIGs;
                if (current != null && current.Count > 0)
                {
                    return;
                }
                if ((DateTime.Now - lastRecoverAttempt).TotalSeconds < RECOVER_INTERVAL_SECONDS)
                {
                    return;
                }
                if (System.Threading.Interlocked.CompareExchange(ref isRecovering, 1, 0) != 0)
                {
                    return;
                }
                lastRecoverAttempt = DateTime.Now;
                System.Threading.Tasks.Task.Factory.StartNew(() =>
                {
                    try
                    {
                        LogSystem.Warn("Danh sach cau hinh HisConfig dang rong => tu nap lai cau hinh MOS.");
                        if (RefreshConfig())
                        {
                            new ConfigReset().ReloadAllCfg();
                            LogSystem.Warn("Tu nap lai cau hinh MOS thanh cong.");
                        }
                        else
                        {
                            LogSystem.Error(string.Format("Tu nap lai cau hinh MOS that bai, se thu lai sau {0} giay.", RECOVER_INTERVAL_SECONDS));
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                    finally
                    {
                        lastRecoverAttempt = DateTime.Now;
                        System.Threading.Interlocked.Exchange(ref isRecovering, 0);
                    }
                });
            }
            catch (Exception ex)
            {
                System.Threading.Interlocked.Exchange(ref isRecovering, 0);
                LogSystem.Error(ex);
            }
        }

        public static List<HIS_CONFIG> GetConfig(string code, long branchId)
        {
            List<HIS_CONFIG> result = null;
            try
            {
                RecoverIfEmpty();
                result = CONFIGs
                    .Where(o => o.KEY == code && (!o.BRANCH_ID.HasValue || o.BRANCH_ID.Value == branchId))
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        public static HIS_CONFIG GetConfig(string code)
        {
            HIS_CONFIG result = null;
            try
            {
                RecoverIfEmpty();
                result = CONFIGs.Where(o => o.KEY == code).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }
    }
}
