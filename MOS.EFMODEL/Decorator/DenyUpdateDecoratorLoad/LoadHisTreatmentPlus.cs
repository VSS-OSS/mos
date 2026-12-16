using MOS.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace MOS.EFMODEL.Decorator
{
    public partial class DenyUpdateDecorator
    {
        private static void LoadHisTreatment()
        {
            List<string> pies = new List<string>();
            pies.Add("CREATOR");
            pies.Add("APP_CREATOR");
            pies.Add("CREATE_TIME");
            pies.Add("TREATMENT_CODE");
            pies.Add("IN_DATE");
            pies.Add("RECEPTION_NUM_ORDER");
            pies.Add("RECEPTION_ROOM_ID");
            pies.Add("RECEPTION_RANGE_CODE");
            pies.Add("REJECT_STORE_DRAFT");
            pies.Add("REJECT_STORE_DRAFT_TIME");
            pies.Add("REJECT_STORE_DRAFT_LOGINNAME");
            pies.Add("REJECT_STORE_DRAFT_USERNAME");
            pies.Add("XML_48H_RESULT");
            pies.Add("XML_48H_TIME");
            pies.Add("XML_48H_FILE_PATH");
            pies.Add("XML_48H_DESC");
            pies.Add("KBTT_RESULT");
            pies.Add("KBTT_TIME");
            pies.Add("KBTT_LOGINNAME");
            pies.Add("KBTT_USERNAME");
            pies.Add("KBTT_DESC");

            properties[typeof(HIS_TREATMENT)] = pies;
        }
    }
}
