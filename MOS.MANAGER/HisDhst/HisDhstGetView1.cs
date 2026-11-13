using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDhst
{
    partial class HisDhstGet : GetBase
    {
        internal List<V_HIS_DHST_1> GetView1(HisDhstView1FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDhstDAO.GetView1(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_DHST_1 GetView1ById(long id)
        {
            try
            {
                return GetView1ById(id, new HisDhstView1FilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_DHST_1 GetView1ById(long id, HisDhstView1FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDhstDAO.GetView1ById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_DHST_1> GetView1ByTreatmentId(long id)
        {
            try
            {
                HisDhstView1FilterQuery filter = new HisDhstView1FilterQuery();
                filter.TREATMENT_ID = id;
                return this.GetView1(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_DHST_1> GetView1ByTrackingId(long trackingId)
        {
            try
            {
                HisDhstView1FilterQuery filter = new HisDhstView1FilterQuery();
                filter.TRACKING_ID = trackingId;
                return this.GetView1(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<V_HIS_DHST_1> GetView1ByCareId(long careId)
        {
            HisDhstView1FilterQuery filter = new HisDhstView1FilterQuery();
            filter.CARE_ID = careId;
            return this.GetView1(filter);
        }

        internal List<V_HIS_DHST_1> GetView1ByTreatmentIds(List<long> ids)
        {
            try
            {
                if (ids != null)
                {
                    HisDhstView1FilterQuery filter = new HisDhstView1FilterQuery();
                    filter.TREATMENT_IDs = ids;
                    return this.GetView1(filter);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return null;
        }

        internal V_HIS_DHST_1 GetLastByPatient(long PatientId)
        {
            try
            {
                HisDhstView1FilterQuery filter = new HisDhstView1FilterQuery();
                filter.PATIENT_ID = PatientId;
                filter.HAS_HEIGHT_OR_WEIGHT = true;
                filter.ORDER_FIELD = "EXECUTE_TIME";
                filter.ORDER_DIRECTION = "DESC";
                List<V_HIS_DHST_1> list = this.GetView1(filter);
                return IsNotNullOrEmpty(list) ? list.OrderByDescending(o => o.EXECUTE_TIME).ThenByDescending(t => t.ID).ToList()[0] : null;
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
