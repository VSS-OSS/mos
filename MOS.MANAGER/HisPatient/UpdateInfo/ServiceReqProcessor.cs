using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisPatient.UpdateInfo
{
    class ServiceReqProcessor : BusinessBase
    {
        private List<long> recentServiceReqIds;
        internal ServiceReqProcessor()
            : base()
        {
        }

        internal ServiceReqProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        internal bool Run(HIS_PATIENT patient)
        {
            bool result = false;
            try
            {
                
                HisTreatmentFilterQuery treatFilter = new HisTreatmentFilterQuery();
                treatFilter.PATIENT_ID = patient.ID;
                treatFilter.IS_PAUSE = false;
                List<HIS_TREATMENT> treatments = new HisTreatmentGet().Get(treatFilter);
                if (IsNotNullOrEmpty(treatments))
                {
                    List<long> treatmentIds = treatments.Select(p => p.ID).ToList();

                    HisServiceReqFilterQuery srfilter = new HisServiceReqFilterQuery();
                    srfilter.TDL_PATIENT_ID = patient.ID;
                    srfilter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                    srfilter.TREATMENT_IDs = treatmentIds;
                    List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(srfilter);

                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        List<HIS_SERVICE_REQ> lstserviceReqs = serviceReqs.Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT).ToList();
                        if (IsNotNullOrEmpty(lstserviceReqs))
                        {
                            List<long> serviceReqIds = lstserviceReqs.Select(o => o.ID).ToList();
                            Dictionary<string, object> ps = new Dictionary<string, object>();
                            string query = "UPDATE HIS_SERVICE_REQ SET NOTE = :" + SqlBind.AddP(ps, patient.NOTE) + " WHERE " + SqlBind.AddIn(ps, "ID", serviceReqIds);
                            if (!DAOWorker.SqlDAO.Execute(query, ps))
                            {
                                throw new Exception("Cap nhat ghi chu service_req that bai. Rollback du lieu. Ket thuc nghiep vu");
                            }
                            this.recentServiceReqIds = serviceReqIds; //phuc vu rollback
                            result = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
        private void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(recentServiceReqIds))
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string query = "UPDATE HIS_SERVICE_REQ SET NOTE = NULL WHERE " + SqlBind.AddIn(ps, "ID", recentServiceReqIds);
                    if (!DAOWorker.SqlDAO.Execute(query, ps))
                    {
                        LogSystem.Warn("Rollback ghi chu service_req that bai. Rollback du lieu. Ket thuc nghiep vu");
                    }
                    this.recentServiceReqIds = null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
