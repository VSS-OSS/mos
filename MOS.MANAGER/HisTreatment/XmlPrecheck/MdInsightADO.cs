using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.XmlPrecheck
{
    /// <summary>
    /// Trang thai tong the ghi vao cot XML_PRECHECK_RESULT
    /// </summary>
    public enum XmlPrecheckResultOption
    {
        /// <summary>
        /// Ho so sach — khong co dong loi nao
        /// </summary>
        CLEAN = 1,

        /// <summary>
        /// Co loi nhung khong co loi muc nghiem trong
        /// </summary>
        WARNING = 2,

        /// <summary>
        /// Co loi muc nghiem trong
        /// </summary>
        CRITICAL = 3,

        /// <summary>
        /// Da gui nhung chua co ket qua
        /// </summary>
        WAITING = 4,

        /// <summary>
        /// Khong kiem tra duoc — chua he sinh duoc tep hoac chua gui duoc
        /// </summary>
        NOT_CHECKED = 5,
    }

    /// <summary>
    /// Thong tin ket noi he thong tien kiem MDInsight, parse tu cau hinh HIS.MDINSIGHT.CONNECTION_INFO
    /// Dinh dang: address|username|password|batchLimit|minAssessSecond|waitAfterSendSecond|waitingExpireSecond|delayBetweenPollSecond
    /// Ba thanh phan dau bat buoc. Nam thanh phan sau tuy chon, don vi giay
    /// </summary>
    public class MdInsightConnectionADO
    {
        internal const int DEFAULT_BATCH_LIMIT = 15;
        internal const int DEFAULT_MIN_ASSESS_SECOND = 300;
        internal const int DEFAULT_WAIT_AFTER_SEND_SECOND = 30;
        internal const int DEFAULT_WAITING_EXPIRE_SECOND = 86400;
        internal const int DEFAULT_DELAY_BETWEEN_POLL_SECOND = 0;

        public string Address { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int BatchLimit { get; set; }
        public int MinAssessSecond { get; set; }
        public int WaitAfterSendSecond { get; set; }
        public int WaitingExpireSecond { get; set; }
        public int DelayBetweenPollSecond { get; set; }

        /// <summary>
        /// Tra ve null khi cau hinh chua khai, khai thieu thanh phan bat buoc,
        /// hoac dia chi may chu khong dung giao thuc ma hoa (https).
        /// Null = chuc nang o trang thai tat
        /// </summary>
        public static MdInsightConnectionADO Parse(string configValue)
        {
            MdInsightConnectionADO result = null;
            try
            {
                if (string.IsNullOrWhiteSpace(configValue))
                {
                    return null;
                }

                List<string> parts = configValue.Split('|').ToList();
                if (parts.Count < 3
                    || string.IsNullOrWhiteSpace(parts[0])
                    || string.IsNullOrWhiteSpace(parts[1])
                    || string.IsNullOrWhiteSpace(parts[2]))
                {
                    LogSystem.Warn("Cau hinh HIS.MDINSIGHT.CONNECTION_INFO khong hop le, can it nhat 3 phan tu address|username|password");
                    return null;
                }

                string address = parts[0].Trim();
                if (!address.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    LogSystem.Warn("Cau hinh HIS.MDINSIGHT.CONNECTION_INFO khong hop le, dia chi may chu bat buoc dung giao thuc https");
                    return null;
                }

                result = new MdInsightConnectionADO();
                result.Address = address;
                result.Username = parts[1].Trim();
                result.Password = parts[2].Trim();
                result.BatchLimit = GetPart(parts, 3, DEFAULT_BATCH_LIMIT);
                result.MinAssessSecond = GetPart(parts, 4, DEFAULT_MIN_ASSESS_SECOND);
                result.WaitAfterSendSecond = GetPart(parts, 5, DEFAULT_WAIT_AFTER_SEND_SECOND);
                result.WaitingExpireSecond = GetPart(parts, 6, DEFAULT_WAITING_EXPIRE_SECOND);
                result.DelayBetweenPollSecond = GetPart(parts, 7, DEFAULT_DELAY_BETWEEN_POLL_SECOND);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Doc thanh phan tuy chon, de trong hoac khai sai thi lay mac dinh
        /// </summary>
        private static int GetPart(List<string> parts, int index, int defaultValue)
        {
            if (parts == null || parts.Count <= index || string.IsNullOrWhiteSpace(parts[index]))
            {
                return defaultValue;
            }

            int value = 0;
            if (!int.TryParse(parts[index].Trim(), out value) || value < 0)
            {
                return defaultValue;
            }
            return value;
        }
    }
}
