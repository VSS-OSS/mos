using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using MOS.MANAGER.HisServiceReq.Pacs;
using Inventec.Common.Logging;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisTreatment;
using Inventec.Core;

namespace MOS.MANAGER.HisServiceReq.Common.Update.Status
{
    class HisServiceReqSendAssignProcesser : BusinessBase
    {
        public void Run(HIS_SERVICE_REQ serviceReq)
        {
            bool flag = false;
            try
            {
                if (PacsCFG.SEND_WHEN_CHANGE_STATUS && (serviceReq.SERVICE_REQ_STT_ID == 2 || serviceReq.SERVICE_REQ_STT_ID == 1) && (HisServiceReqTypeCFG.PACS_TYPE_IDs.Contains(serviceReq.SERVICE_REQ_TYPE_ID) || serviceReq.ALLOW_SEND_PACS == 1))
                {
                    List<HIS_SERE_SERV> byServiceReqId = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    PacsOrderData pacsOrderData = new PacsOrderData();
                    pacsOrderData.ServiceReq = serviceReq;
                    pacsOrderData.Availables = byServiceReqId;
                    pacsOrderData.Treatment = ((serviceReq != null) ? new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID) : null);
                    if (serviceReq.SERVICE_REQ_STT_ID == 2)
                    {
                        pacsOrderData.Inserts = byServiceReqId;
                    }
                    else if (serviceReq.SERVICE_REQ_STT_ID == 1)
                    {
                        pacsOrderData.Deletes = byServiceReqId;
                    }
                    IPacsProcessor processor = PacsFactory.GetProcessor(base.param);
                    if (processor.SendOrder(pacsOrderData, ref sqls, ref sqlParams))
                    {
                        processor.UpdateStatus(new List<PacsOrderData> { pacsOrderData }, sqls, ref sqlParams);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                flag = false;
            }
        }
    }
}
