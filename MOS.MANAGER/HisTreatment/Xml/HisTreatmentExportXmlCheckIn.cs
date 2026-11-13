using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Xml
{
    public class HisTreatmentExportXmlCheckIn : BusinessBase
    {
        private static bool IS_SENDING = false;

        public static void Run()
        {
            try
            {
                if (IS_SENDING)
                {
                    LogSystem.Warn("Tien trinh tu dong ExportXmlCheckIn dang chay, khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_SENDING = true;

                HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
                filter.IN_TIME_FROM = Convert.ToInt64(DateTime.Now.AddDays(-HisServiceReqCFG.AUTO_LOAD_FILE_DAY_NUMBER_XML4210).ToString("yyyyMMdd") + "000000");
                filter.IN_TIME_TO = Inventec.Common.DateTime.Get.Now();
                filter.XML_CHECKIN_RESULT = Constant.IS_TRUE;
                filter.HAS_XML_CHECKIN_URL = true;

                var treatments = new HisTreatmentGet().Get(filter);
                LogSystem.Info(string.Format("ExportXmlCheckInJob has {0} treatments:", treatments.Count.ToString()));

                if (treatments != null && treatments.Count > 0)
                {
                    foreach (var treatment in treatments)
                    {
                        var chkXmlCheckIn = new ExportXmlCheckIn().XmlCheckIn(treatment);
                    }
                }

                IS_SENDING = false;
            }
            catch (Exception ex)
            {
                IS_SENDING = false;
                LogSystem.Error(ex);
            }
        }
    }
}
