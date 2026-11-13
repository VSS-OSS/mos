using MOS.EFMODEL.DataModels;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.ServiceEdit
{
    /// <summary>
    /// 58013 - Du lieu dung chung cho ca lo ho so (chuan bi 1 lan, khong query trong vong lap)
    /// </summary>
    class KskServiceEditContext
    {
        public HIS_KSK_CONTRACT KskContract { get; set; }
        public WorkPlaceSDO WorkPlace { get; set; }
        public string Loginname { get; set; }
        public string Username { get; set; }
        public long? IntructionTime { get; set; }
        public string LanguageCode { get; set; }

        public HashSet<long> DeleteServiceIds { get; set; }
        public List<KskServiceChangeRoomSDO> ChangeRooms { get; set; }
        public List<KskServiceAddSDO> AddServices { get; set; }

        /// <summary>Key: KSK_ID + "_" + SERVICE_ID</summary>
        public Dictionary<string, HIS_KSK_SERVICE> KskServiceDic { get; set; }
        /// <summary>sere_serv da co hoa don chua huy / tam ung chua hoan</summary>
        public HashSet<long> PaidSereServIds { get; set; }
        /// <summary>sere_serv xet nghiem da co ket qua</summary>
        public HashSet<long> HasResultSereServIds { get; set; }

        internal static string KskServiceKey(long kskId, long serviceId)
        {
            return kskId + "_" + serviceId;
        }
    }
}
