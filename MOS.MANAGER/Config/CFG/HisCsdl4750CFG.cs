using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh lien thong CSDL 4750
    /// Cac gia tri duoc doc truc tiep tu HIS_CONFIG (khong cache static) de khi doi cau hinh
    /// khong phai restart tien trinh nen
    /// </summary>
    public class HisCsdl4750CFG
    {
        private const string IS_AUTO_SYNC_CFG = "MOS.CSDL_4750.IS_AUTO_SYNC";

        /// <summary>
        /// Thong tin ket noi theo chi nhanh (giong quy uoc HIS.QD_130_BYT.CONNECTION_INFO)
        /// </summary>
        private const string CONNECTION_INFO_CFG = "HIS.CSDL_4750.CONNECTION_INFO";

        private const string XML_FOLDER_PATH_CFG = "MOS.CSDL_4750.XML_FOLDER_PATH";
        private const string PATIENT_TYPE_CODES_CFG = "MOS.CSDL_4750.PATIENT_TYPE_CODES";
        private const string RETRY_DAY_NUMBER_CFG = "MOS.CSDL_4750.RETRY_DAY_NUMBER";

        internal const int RETRY_DAY_NUMBER_DEFAULT = 30;

        /// <summary>
        /// Bat/tat toan bo lien thong CSDL 4750
        /// </summary>
        public static bool IS_AUTO_SYNC
        {
            get
            {
                return ConfigUtil.GetIntConfig(IS_AUTO_SYNC_CFG) == 1;
            }
        }

        /// <summary>
        /// Thu muc tren FSS luu file XML ket thuc dieu tri
        /// </summary>
        public static string XML_FOLDER_PATH
        {
            get
            {
                return ConfigUtil.GetStrConfig(XML_FOLDER_PATH_CFG);
            }
        }

        /// <summary>
        /// So ngay (theo thoi gian vao vien) ma tien trinh nen quet de day lai
        /// </summary>
        public static int RETRY_DAY_NUMBER
        {
            get
            {
                int result = ConfigUtil.GetIntConfig(RETRY_DAY_NUMBER_CFG);
                return result > 0 ? result : RETRY_DAY_NUMBER_DEFAULT;
            }
        }

        /// <summary>
        /// Danh sach id doi tuong benh nhan duoc ap dung lien thong.
        /// Tra ve null neu cau hinh de trong => ap dung cho TAT CA doi tuong (ke ca khong BHYT)
        /// </summary>
        public static List<long> PATIENT_TYPE_IDs
        {
            get
            {
                List<long> result = null;
                try
                {
                    List<string> codes = ConfigUtil.GetStrConfigs(PATIENT_TYPE_CODES_CFG);
                    if (codes != null)
                    {
                        List<string> codeStrs = new List<string>();
                        foreach (var item in codes)
                        {
                            if (string.IsNullOrWhiteSpace(item)) continue;
                            string[] arr = item.Split('|');
                            if (arr != null)
                            {
                                codeStrs.AddRange(arr.Where(o => !string.IsNullOrWhiteSpace(o)).Select(o => o.Trim()));
                            }
                        }

                        if (codeStrs.Count > 0)
                        {
                            result = HisPatientTypeCFG.DATA.Where(o => codeStrs.Contains(o.PATIENT_TYPE_CODE)).Select(o => o.ID).ToList();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    result = null;
                }
                return result;
            }
        }

        /// <summary>
        /// Thong tin ket noi cong CSDL 4750 cua chi nhanh.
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
