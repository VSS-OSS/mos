using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHealthVaccination
{
    public partial class HisHealthVaccinationDAO : EntityBase
    {
        private HisHealthVaccinationCreate CreateWorker
        {
            get { return (HisHealthVaccinationCreate)Worker.Get<HisHealthVaccinationCreate>(); }
        }
        private HisHealthVaccinationUpdate UpdateWorker
        {
            get { return (HisHealthVaccinationUpdate)Worker.Get<HisHealthVaccinationUpdate>(); }
        }
        private HisHealthVaccinationTruncate TruncateWorker
        {
            get { return (HisHealthVaccinationTruncate)Worker.Get<HisHealthVaccinationTruncate>(); }
        }
        private HisHealthVaccinationGet GetWorker
        {
            get { return (HisHealthVaccinationGet)Worker.Get<HisHealthVaccinationGet>(); }
        }

        public bool Create(HIS_HEALTH_VACCINATION data)
        {
            try { return CreateWorker.Create(data); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool CreateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            try { return CreateWorker.CreateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool Update(HIS_HEALTH_VACCINATION data)
        {
            try { return UpdateWorker.Update(data); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool UpdateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            try { return UpdateWorker.UpdateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool TruncateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            try { return TruncateWorker.TruncateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public List<HIS_HEALTH_VACCINATION> Get(HisHealthVaccinationSO search, CommonParam param)
        {
            List<HIS_HEALTH_VACCINATION> result = new List<HIS_HEALTH_VACCINATION>();
            try
            {
                result = GetWorker.Get(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }
    }
}
