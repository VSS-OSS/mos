using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisSevereIllnessInfoCFG
    {
        private const string KEY__MOS_HIS_SEVERE_ILLNESS_INFO_SYNC_INFO = "MOS.HIS_SEVERE_ILLNESS_INFO.SYNC_INFO";

        /// <summary>
        /// Ma ket qua dong bo tu vong
        /// </summary>
        public enum SyncInfoResult
        {
            /// <summary>
            /// Chua dong bo
            /// </summary>
             NOT_YET= 1,
            /// <summary>
            /// Thanh cong
            /// </summary>
            SUCCESS = 2,
            /// <summary>
            /// That bai
            /// </summary>
            FAIL = 3
        }

        public const string MaKetQua = "200";

        private static SyncInfoData syncInfoData;
        public static SyncInfoData SYNC_INFO_DATA
        {
            get
            {
                if (syncInfoData == null)
                {
                    syncInfoData = new SyncInfoData(ConfigUtil.GetStrConfig(KEY__MOS_HIS_SEVERE_ILLNESS_INFO_SYNC_INFO));
                }
                return syncInfoData;
            }
        }

        public static void Reload()
        {
            syncInfoData = new SyncInfoData(ConfigUtil.GetStrConfig(KEY__MOS_HIS_SEVERE_ILLNESS_INFO_SYNC_INFO));
        }
    }

    public class SyncInfoData
    {
        public string userName { get; set; }
        public string password { get; set; }
        public string url { get; set; }
        public string maCskcb { get; set; }

        public SyncInfoData (string config) 
        {
            List<string> data = new List<string>();
            if (!string.IsNullOrWhiteSpace(config))
	        {
		        data = config.Split(';').ToList();
                if (data != null && data.Count > 3)
	            {
		            this.userName = data[0];
                    this.password = data[1];
                    this.url = data[2];
                    this.maCskcb = data[3];
	            }
	        }
        }
    }
}
