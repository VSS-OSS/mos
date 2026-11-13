using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HpsNotification
{
    class HpsNotificationSend : BusinessBase
    {
        internal enum Category
        {
            KQ_CLS,
            VAO_KHAM,
            TAI_KHAM,
            DANG_KY_KHAM
        }
        class HpsNotificationSendRequest
        {
            public List<string> PersonCode { get; set; }
            public string TreatmentCode { get; set; }
            public string Content { get; set; }
            public string CategoryCode { get; set; }
        }

        public HpsNotificationSend()
            :base()
        {

        }

        public HpsNotificationSend(CommonParam param)
            :base(param)
        {

        }

        internal bool Send(string content, string treatmentCode, List<string> personCode, Category category)
        {
            bool result = false;
            try
            {
                CommonParam apiParam = new CommonParam();
                HpsNotificationSendRequest requestData = new HpsNotificationSendRequest();
                requestData.PersonCode = personCode;
                requestData.TreatmentCode = treatmentCode;
                requestData.Content = content;
                switch (category)
                {
                    case Category.KQ_CLS:
                        requestData.CategoryCode = "029";
                        break;
                    case Category.VAO_KHAM:
                        requestData.CategoryCode = "030";
                        break;
                    case Category.TAI_KHAM:
                        requestData.CategoryCode = "031";
                        break;
                    case Category.DANG_KY_KHAM:
                        requestData.CategoryCode = "032";
                        break;
                    default:
                        break;
                }
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("api/HpsPatientService/NotificationSend() - requestData:", requestData));
                bool resultData = MOS.ApiConsumerManager.ApiConsumerStore.HpsConsumer.Post<bool>(true, "api/HpsPatientService/NotificationSend", apiParam, requestData);
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("api/HpsPatientService/NotificationSend() - resultData:", resultData));
                if (resultData)
                {
                    result = true;
                }
                else if (apiParam != null)
                {
                    Inventec.Common.Logging.LogSystem.Warn(apiParam.GetMessage());
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
