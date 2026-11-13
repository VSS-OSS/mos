using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.ServiceEdit
{
    /// <summary>
    /// 58013 - Du lieu cua 1 ho so (da duoc lay san theo lo)
    /// </summary>
    class KskServiceEditTreatmentData
    {
        public HIS_TREATMENT Treatment { get; set; }
        /// <summary>sere_serv con hieu luc: chua xoa, khong danh dau "khong thuc hien", co y lenh</summary>
        public List<HIS_SERE_SERV> SereServs { get; set; }
        public Dictionary<long, HIS_SERVICE_REQ> ServiceReqDic { get; set; }
        public List<HIS_PATIENT_TYPE_ALTER> PatientTypeAlters { get; set; }
    }
}
