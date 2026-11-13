using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh ket noi he thong tien kiem loi XML giam dinh (MDInsight)
    /// Gia tri duoc doc truc tiep tu HIS_CONFIG (khong cache static) de khi doi cau hinh
    /// khong phai restart tien trinh nen
    /// </summary>
    public class HisMdInsightCFG
    {
        /// <summary>
        /// Thong tin ket noi theo chi nhanh (giong quy uoc HIS.QD_130_BYT.CONNECTION_INFO).
        /// Dong thoi la cong tac bat/tat toan bo chuc nang
        /// </summary>
        private const string CONNECTION_INFO_CFG = "HIS.MDINSIGHT.CONNECTION_INFO";

        /// <summary>
        /// Thong tin ket noi cua chi nhanh.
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

        /// <summary>
        /// Cau hinh chung (khong theo chi nhanh). Dung khi chua xac dinh duoc chi nhanh cua ho so
        /// </summary>
        public static string ConnectionInfo()
        {
            string result = "";
            try
            {
                HIS_CONFIG config = Loader.GetConfig(CONNECTION_INFO_CFG);
                if (config != null)
                {
                    result = !String.IsNullOrWhiteSpace(config.VALUE) ? config.VALUE : config.DEFAULT_VALUE;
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
