using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskGeneral
{
    partial class HisKskGeneralGet : BusinessBase
    {
        internal HisKskGeneralGet()
            : base()
        {

        }

        internal HisKskGeneralGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_GENERAL> Get(HisKskGeneralFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskGeneralDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_GENERAL GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskGeneralFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_GENERAL GetById(long id, HisKskGeneralFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskGeneralDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_KSK_GENERAL> GetByServiceReqId(long serviceReqId)
        {
            try
            {
                HisKskGeneralFilterQuery filter = new HisKskGeneralFilterQuery();
                filter.SERVICE_REQ_ID = serviceReqId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay lich su kham KSK (HIS_KSK_GENERAL) theo benh nhan (person-keyed).
        /// HIS_KSK_GENERAL neo theo SERVICE_REQ nen phai quy doi: benh nhan -> cac y lenh -> KSK general.
        /// Chi cac y lenh KSK moi co ban ghi HIS_KSK_GENERAL nen cac y lenh khac se khong khop.
        /// SERVICE_REQ_IDs duoc chia lo (&lt;=900) de tranh gioi han IN-list cua Oracle voi benh nhan nhieu lan kham.
        /// </summary>
        internal List<HIS_KSK_GENERAL> GetByPatient(long? patientId, string patientCode)
        {
            try
            {
                HisServiceReq.HisServiceReqFilterQuery srFilter = new HisServiceReq.HisServiceReqFilterQuery();
                if (patientId.HasValue && patientId.Value > 0)
                {
                    srFilter.TDL_PATIENT_ID = patientId.Value;
                }
                else if (!string.IsNullOrWhiteSpace(patientCode))
                {
                    srFilter.TDL_PATIENT_CODE__EXACT = patientCode;
                }
                else
                {
                    return new List<HIS_KSK_GENERAL>();
                }

                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReq.HisServiceReqGet(param).Get(srFilter);
                if (serviceReqs == null || serviceReqs.Count == 0)
                {
                    return new List<HIS_KSK_GENERAL>();
                }

                List<long> serviceReqIds = serviceReqs.Select(o => o.ID).Distinct().ToList();

                const int CHUNK_SIZE = 900;
                List<HIS_KSK_GENERAL> result = new List<HIS_KSK_GENERAL>();
                for (int i = 0; i < serviceReqIds.Count; i += CHUNK_SIZE)
                {
                    List<long> chunk = serviceReqIds.GetRange(i, Math.Min(CHUNK_SIZE, serviceReqIds.Count - i));
                    List<HIS_KSK_GENERAL> part = this.Get(new HisKskGeneralFilterQuery { SERVICE_REQ_IDs = chunk });
                    if (part != null && part.Count > 0)
                    {
                        result.AddRange(part);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
