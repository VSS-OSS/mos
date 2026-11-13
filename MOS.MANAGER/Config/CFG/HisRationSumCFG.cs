using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisRationSumCFG
    {
        /// <summary>
        /// tách phiếu tổng hợp suất ăn theo loại
        /// </summary>
        public enum SplitTypeOption
        {
            /// <summary>
            /// Tự động tách theo ngày y lệnh
            /// </summary>
            BY_INTRUCTION_DATE = 1,
            /// <summary>
            /// Tự động tách theo bữa
            /// </summary>
            BY_RATION_TIME_ID = 2,
            /// <summary>
            /// Tự động tách theo ngày y lệnh và bữa.
            /// </summary>
            BY_INTRUCTION_DATE_AND_RATION_TIME_ID = 3,
        }

        private const string KEY__AUTO_SPLIT_TYPE_OPTION = "MOS.HIS_RATION_SUM.SPLIT_TYPE_OPTION";

        private static SplitTypeOption autoSplitTypeOption;
        public static SplitTypeOption AUTO_SPLIT_TYPE_OPTION
        {
            get
            {
                if (autoSplitTypeOption == 0)
                {
                    autoSplitTypeOption = (SplitTypeOption)ConfigUtil.GetIntConfig(KEY__AUTO_SPLIT_TYPE_OPTION);
                }
                return autoSplitTypeOption;
            }
        }

        public static void Reload()
        {
            autoSplitTypeOption = (SplitTypeOption)ConfigUtil.GetIntConfig(KEY__AUTO_SPLIT_TYPE_OPTION);
        }
    }
}
