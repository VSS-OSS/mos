using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh tich hop Cong mua sam (vCong 58605).
    /// HIS_CONFIG doc truc tiep (khong cache) de doi cau hinh khong can restart.
    /// Khoa bi mat doc tu Web.config (khong luu HIS_CONFIG vi bang nay doc duoc qua API).
    /// </summary>
    public class HisCongMuaSamCFG
    {
        private const string IS_ENABLED_CFG = "MOS.CONG_MUA_SAM.IS_ENABLED";
        private const string BASE_URL_CFG = "MOS.CONG_MUA_SAM.BASE_URL";
        private const string TIMEOUT_SECONDS_CFG = "MOS.CONG_MUA_SAM.TIMEOUT_SECONDS";
        private const string COMPLIMENTARY_IMP_SOURCE_CODES_CFG = "MOS.CONG_MUA_SAM.COMPLIMENTARY_IMP_SOURCE_CODES";
        private const string USAGE_EXP_MEST_TYPE_IDS_CFG = "MOS.CONG_MUA_SAM.USAGE_EXP_MEST_TYPE_IDS";

        private const string INBOUND_API_KEYS_APP = "MOS.CONG_MUA_SAM.InboundApiKeys";
        private const string ALLOWED_IPS_APP = "MOS.CONG_MUA_SAM.AllowedIps";
        private const string OUTBOUND_API_KEY_APP = "MOS.CONG_MUA_SAM.OutboundApiKey";

        internal const int TIMEOUT_SECONDS_DEFAULT = 30;

        /// <summary>
        /// Cong tac chung: 1 = hoi/bao Cong mua sam khi sua, xoa phieu va chan phieu nhap NCC
        /// nhieu quyet dinh/hop dong. Mac dinh tat.
        /// </summary>
        public static bool IS_ENABLED
        {
            get { return ConfigUtil.GetIntConfig(IS_ENABLED_CFG) == 1; }
        }

        public static string BASE_URL
        {
            get { return ConfigUtil.GetStrConfig(BASE_URL_CFG); }
        }

        public static int TIMEOUT_SECONDS
        {
            get
            {
                long v = ConfigUtil.GetLongConfig(TIMEOUT_SECONDS_CFG);
                return v > 0 ? (int)v : TIMEOUT_SECONDS_DEFAULT;
            }
        }

        public static List<string> COMPLIMENTARY_IMP_SOURCE_CODES
        {
            get { return SplitStr(ConfigUtil.GetStrConfig(COMPLIMENTARY_IMP_SOURCE_CODES_CFG)); }
        }

        public static List<long> USAGE_EXP_MEST_TYPE_IDS
        {
            get
            {
                List<long> result = new List<long>();
                foreach (string s in SplitStr(ConfigUtil.GetStrConfig(USAGE_EXP_MEST_TYPE_IDS_CFG)))
                {
                    long id;
                    if (long.TryParse(s, out id)) result.Add(id);
                }
                return result;
            }
        }

        /// <summary>Khoa HIS cap cho Cong mua sam (co the nhieu khoa khi dang doi khoa).</summary>
        public static List<string> INBOUND_API_KEYS
        {
            get { return SplitStr(ConfigurationManager.AppSettings[INBOUND_API_KEYS_APP]); }
        }

        /// <summary>Danh sach IP duoc goi. Rong = khong kiem IP.</summary>
        public static List<string> ALLOWED_IPS
        {
            get { return SplitStr(ConfigurationManager.AppSettings[ALLOWED_IPS_APP]); }
        }

        /// <summary>Khoa Cong mua sam cap cho HIS (gui khi goi Dac ta 6.3, 6.4).</summary>
        public static string OUTBOUND_API_KEY
        {
            get { return ConfigurationManager.AppSettings[OUTBOUND_API_KEY_APP]; }
        }

        private static List<string> SplitStr(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return new List<string>();
            return value.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(o => o.Trim()).Where(o => o.Length > 0).Distinct().ToList();
        }
    }
}
