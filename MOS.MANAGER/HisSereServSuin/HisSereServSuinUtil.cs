using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServSuin
{
    class HisSereServSuinUtil
    {
        //Luu du thua du lieu
        public static void SetTdl(HIS_SERE_SERV_SUIN sereServSuin, HIS_SERVICE_REQ serviceReq)
        {
            if (sereServSuin != null && serviceReq != null)
            {
                sereServSuin.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
            }
        }
    }
}
