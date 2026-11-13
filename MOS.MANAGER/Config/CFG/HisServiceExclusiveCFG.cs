using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceExclusive;
using MOS.UTILITY;
using System.Collections.Generic;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cache danh muc dich vu khong duoc chi dinh dong thoi (HIS_SERVICE_EXCLUSIVE).
    /// Chi nap cac ban ghi con su dung (IS_ACTIVE = 1) - ban ghi Ngung su dung khong kiem tra.
    /// Danh muc rong = tinh nang tat, khong phat sinh xu ly nao o luong chi dinh.
    /// </summary>
    class HisServiceExclusiveCFG
    {
        /// <summary>
        /// Muc xu ly: canh bao - van cho luu sau khi nguoi dung xac nhan (mac dinh)
        /// </summary>
        public const short HANDLE_TYPE_ID__WARNING = 1;

        /// <summary>
        /// Muc xu ly: chan - khong cho luu
        /// </summary>
        public const short HANDLE_TYPE_ID__BLOCK = 2;

        private static List<HIS_SERVICE_EXCLUSIVE> data;
        public static List<HIS_SERVICE_EXCLUSIVE> DATA
        {
            get
            {
                if (data == null)
                {
                    HisServiceExclusiveFilterQuery filter = new HisServiceExclusiveFilterQuery();
                    filter.IS_ACTIVE = Constant.IS_TRUE;
                    data = new HisServiceExclusiveGet().Get(filter);
                }
                return data;
            }
        }

        public static void Reload()
        {
            HisServiceExclusiveFilterQuery filter = new HisServiceExclusiveFilterQuery();
            filter.IS_ACTIVE = Constant.IS_TRUE;
            var tmp = new HisServiceExclusiveGet().Get(filter);

            data = tmp;
        }
    }
}
