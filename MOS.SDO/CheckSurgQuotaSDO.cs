using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class CheckSurgQuotaSDO
    {
        public long ServiceId { get; set; }
        public long? PTTTGroupId { get; set; }
        public List<EkipInfoSDO> EkipInfo { get; set; }
    }

    public class EkipInfoSDO 
    {
        public long ExecuteRoleId { get; set; }
        public long ExecuteRoleCount { get; set; }
    } 
}
