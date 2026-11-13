using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HpsNotification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Exam.Register
{
    class NotifiPatientAppProcessor: BusinessBase
    {
        class ThreadData
        {
            public HIS_SERVICE_REQ ServiceReq { get; set; }
            public string PersonCode { get; set; }
            public string BranchName { get; set; }
        }
        internal NotifiPatientAppProcessor()
            : base()
        {

        }

        internal NotifiPatientAppProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// thực hiện push thông báo cho bệnh nhân
        /// </summary>
        /// <param name="serviceReqId"></param>
        /// <returns></returns>
        internal bool Run(HIS_SERVICE_REQ serviceReq, HIS_TREATMENT treatment, string personCode)
        {
            bool result = true;
            try
            {
                if (serviceReq != null && treatment != null)
                {
                    //khởi tạo một thread để thực hiện push thông báo cho bệnh nhân.
                    if (HisServiceReqCFG.AUTO_MOS_BENHNHAN_NOTIFY_OPTION && serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && !string.IsNullOrWhiteSpace(personCode))
                    {
                        HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
                        if (branch != null)
                        {
                            //Tao thread moi de gui thong bao HPS
                            this.InitThreadSendNotificationPatientHPS(serviceReq, personCode, branch.BRANCH_NAME);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
        private void InitThreadSendNotificationPatientHPS(HIS_SERVICE_REQ serviceReq, string personCode, string branchName)
        {
            try
            {
                ThreadData threadData = new ThreadData();
                threadData.ServiceReq = serviceReq;
                threadData.PersonCode = personCode;
                threadData.BranchName = branchName;
                Thread thread = new Thread(new ParameterizedThreadStart(this.SendNotificationPatientHPS));
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotificationPatientHPS(object data)
        {
            try
            {
                ThreadData td = (ThreadData)data;
                if (td != null)
                {
                    string content = string.Format("Bạn vừa đăng ký khám lúc {0} tại {1}. Mã chỉ định {2}", Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(td.ServiceReq.INTRUCTION_TIME), td.BranchName, td.ServiceReq.SERVICE_REQ_CODE);

                    V_HIS_TREATMENT treatment = new HisTreatmentGet().GetViewById(td.ServiceReq.TREATMENT_ID);
                    
                    if (treatment == null || string.IsNullOrEmpty(td.PersonCode)) return;

                    List<string> personCode = new List<string>();
                    personCode.Add(td.PersonCode);
                    HpsNotificationSend.Category category = HpsNotificationSend.Category.DANG_KY_KHAM;

                    bool result = new HpsNotificationSend(new CommonParam()).Send(content, treatment != null ? treatment.TREATMENT_CODE : null, personCode, category);

                    if (result)
                    {
                        Inventec.Common.Logging.LogSystem.Info(String.Format("Thanh cong gui thong bao den person:{0}", String.Join(",", personCode)));
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Info(String.Format("Gui thong bao den person:{0} that bai", String.Join(",", personCode)));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
