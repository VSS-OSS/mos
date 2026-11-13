using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisNoneMediServiceReqSDO : HisServiceReqSDO
    {
        public long ExecuteRoomId { get; set; } // phong xu ly
        public List<long> InstructionTimes { get; set; } //danh sach thoi gian y lenh
        public List<HIS_SERE_NMSE> SereNmseSDOs { get; set; } // danh sach dich vu ngoai kham chua benh
    }

    public class HisNoneMediServiceReqResultSDO
    {
        public List<V_HIS_SERVICE_REQ> ServiceReqs { get; set; }
        public List<HIS_SERE_NMSE> SereNmse { get; set; }
        public HisNoneMediServiceReqResultSDO(List<V_HIS_SERVICE_REQ> ServiceReqs, List<HIS_SERE_NMSE> SereNmse)
        {
            this.ServiceReqs = ServiceReqs;
            this.SereNmse = SereNmse;
        }
    }
}
