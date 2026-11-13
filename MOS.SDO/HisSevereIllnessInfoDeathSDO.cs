using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TakeTokenResultSDO
    {
        public string maKetQua { get; set; }
        public string accessToken { get; set; }
        public string tokenType { get; set; }
        public string expiresInSecond { get; set; }
    }

    public class SendSyncInfoResultSDO
    {
        public string maKetQua { get; set; }
        public string maGD { get; set; }
        public string thoiGianTiepNhan { get; set; }
        public List<string> danhSachMaLoi { get; set; }
    }

    public class SendSyncInfoDataSDO
    {
        public string maCskcb { get; set; }
        public string fileBase64Str { get; set; }
    }

    public class IntegrateSendSyncInfoThreadData
    {
        public string maCskcb { get; set; }
        public string url { get; set; }
        public string token { get; set; }
        public HIS_SEVERE_ILLNESS_INFO severeIllnessInfo { get; set; }
        public V_HIS_TREATMENT_11 trea { get; set; }
        public List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath { get; set; }
    }
}
