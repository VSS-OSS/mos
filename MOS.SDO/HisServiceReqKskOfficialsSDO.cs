using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceReqKskOfficialsSDO
    {
        public long ServiceReqId { get; set; }
        public long RequestRoomId { get; set; }
        public bool isFinish { get; set; }

        public HIS_KSK_GENERAL KskGeneral { get; set; }
        public HIS_DHST Dhst { get; set; }
        public List<HIS_DISEASE_DETAIL_RESULT> DiseaseDetailResults { get; set; }
    }

    public class KskOfficialsResultSDO
    {
        public V_HIS_SERVICE_REQ HisServiceReq { get; set; }
        public HIS_KSK_GENERAL HisKskGeneral { get; set; }
        public HIS_DHST HisDhst { get; set; }
        public List<HIS_DISEASE_DETAIL_RESULT> DiseaseDetailResults { get; set; }
    }
}
