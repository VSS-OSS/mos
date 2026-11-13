using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisGfrAlertLog
{
    partial class HisGfrAlertLogThreadProcessCreate : BusinessBase
    {
        private HisGfrAlertLogCreate hisGfrAlertLogCreate;
        internal HisGfrAlertLogThreadProcessCreate()
            : base()
        {

        }
        internal HisGfrAlertLogThreadProcessCreate(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisGfrAlertLogCreate = new HisGfrAlertLogCreate(param);
        }

        public void ThreadProcess(List<HisGfrAlertLogSDO> HisGfrAlertLogs, List<HIS_SERVICE_REQ> serviceReqs, HIS_TREATMENT treatment)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessCreateGfrAlertLog));
                CreateGfrAlertLogThreadData threadData = new CreateGfrAlertLogThreadData();
                threadData.HisGfrAlertLogs = HisGfrAlertLogs;
                threadData.HisServiceReqs = serviceReqs;
                threadData.HisTreatment = treatment;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void ThreadProcessCreateGfrAlertLog(object threadData)
        {
            try
            {
                CreateGfrAlertLogThreadData td = (CreateGfrAlertLogThreadData)threadData;
                List<HisGfrAlertLogSDO> HisGfrAlertLogs = td.HisGfrAlertLogs;
                List<HIS_SERVICE_REQ> HisServiceReqs = td.HisServiceReqs;
                HIS_TREATMENT HisTreatment = td.HisTreatment;
                List<HIS_GFR_ALERT_LOG> logs = this.MakeDataLog(HisGfrAlertLogs, HisServiceReqs, HisTreatment);
                if (!this.hisGfrAlertLogCreate.CreateList(logs))
                {
                    LogSystem.Error("Tao HIS_GFR_ALERT_LOG that bai");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private List<HIS_GFR_ALERT_LOG> MakeDataLog(List<HisGfrAlertLogSDO> HisGfrAlertLogs, List<HIS_SERVICE_REQ> HisServiceReqs, HIS_TREATMENT HisTreatment)
        {
            List<HIS_GFR_ALERT_LOG> result = new List<HIS_GFR_ALERT_LOG>();
            for (int i = 0; i < HisGfrAlertLogs.Count; i++)
            {
                HIS_SERVICE_REQ sr = null;
                if (HisGfrAlertLogs[i].UseTime.HasValue || HisGfrAlertLogs[i].IntructionTime.HasValue)
                {
                    sr = HisServiceReqs.Where(o => (HisGfrAlertLogs[i].UseTime.HasValue && o.USE_TIME == HisGfrAlertLogs[i].UseTime.Value) || (HisGfrAlertLogs[i].IntructionTime.HasValue && o.INTRUCTION_TIME == HisGfrAlertLogs[i].IntructionTime.Value)).FirstOrDefault();
                }
                else
                {
                    sr = HisServiceReqs.OrderBy(o => o.INTRUCTION_TIME).ThenBy(o => o.ID).FirstOrDefault();
                }
                if (sr != null)
                {
                    HIS_GFR_ALERT_LOG log = new HIS_GFR_ALERT_LOG();
                    log.SERVICE_REQ_ID = sr.ID;
                    log.TDL_TREATMENT_ID = HisTreatment.ID;
                    log.MEDICINE_TYPE_ID = HisGfrAlertLogs[i].MedicineTypeId;
                    log.WARNING_TIME = HisGfrAlertLogs[i].WarningTime;
                    log.WARNING_CONTENT = HisGfrAlertLogs[i].WarningContent;
                    log.WARNING_TYPE = HisGfrAlertLogs[i].WarningType;
                    log.OVERDOSE = HisGfrAlertLogs[i].Overdose;
                    log.DOCTOR_DECIDES = HisGfrAlertLogs[i].DoctorDecides;
                    log.CREATININ_VALUE = HisGfrAlertLogs[i].CreatininValue;
                    log.EGFR = HisGfrAlertLogs[i].Egfr;
                    log.CLCR = HisGfrAlertLogs[i].Clcr;
                    log.UACR = HisGfrAlertLogs[i].Uacr;
                    log.UPCR = HisGfrAlertLogs[i].Upcr;
                    log.OVER_KIDNEY_REASON = HisGfrAlertLogs[i].OverKidneyReason;
                    result.Add(log);
                }

            }
            return result;
        }
    }
}
