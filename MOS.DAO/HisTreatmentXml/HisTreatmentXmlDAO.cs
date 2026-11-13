using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentXml
{
    public partial class HisTreatmentXmlDAO : EntityBase
    {
        private HisTreatmentXmlCreate CreateWorker
        {
            get
            {
                return (HisTreatmentXmlCreate)Worker.Get<HisTreatmentXmlCreate>();
            }
        }
        private HisTreatmentXmlUpdate UpdateWorker
        {
            get
            {
                return (HisTreatmentXmlUpdate)Worker.Get<HisTreatmentXmlUpdate>();
            }
        }
        private HisTreatmentXmlDelete DeleteWorker
        {
            get
            {
                return (HisTreatmentXmlDelete)Worker.Get<HisTreatmentXmlDelete>();
            }
        }
        private HisTreatmentXmlTruncate TruncateWorker
        {
            get
            {
                return (HisTreatmentXmlTruncate)Worker.Get<HisTreatmentXmlTruncate>();
            }
        }
        private HisTreatmentXmlGet GetWorker
        {
            get
            {
                return (HisTreatmentXmlGet)Worker.Get<HisTreatmentXmlGet>();
            }
        }
        private HisTreatmentXmlCheck CheckWorker
        {
            get
            {
                return (HisTreatmentXmlCheck)Worker.Get<HisTreatmentXmlCheck>();
            }
        }

        public bool Create(HIS_TREATMENT_XML data)
        {
            bool result = false;
            try
            {
                result = CreateWorker.Create(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool CreateList(List<HIS_TREATMENT_XML> listData)
        {
            bool result = false;
            try
            {
                result = CreateWorker.CreateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Update(HIS_TREATMENT_XML data)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.Update(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool UpdateList(List<HIS_TREATMENT_XML> listData)
        {
            bool result = false;
            try
            {
                result = UpdateWorker.UpdateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Delete(HIS_TREATMENT_XML data)
        {
            bool result = false;
            try
            {
                result = DeleteWorker.Delete(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool DeleteList(List<HIS_TREATMENT_XML> listData)
        {
            bool result = false;

            try
            {
                result = DeleteWorker.DeleteList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool Truncate(HIS_TREATMENT_XML data)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.Truncate(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public bool TruncateList(List<HIS_TREATMENT_XML> listData)
        {
            bool result = false;
            try
            {
                result = TruncateWorker.TruncateList(listData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        public List<HIS_TREATMENT_XML> Get(HisTreatmentXmlSO search, CommonParam param)
        {
            List<HIS_TREATMENT_XML> result = new List<HIS_TREATMENT_XML>();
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

        public HIS_TREATMENT_XML GetById(long id, HisTreatmentXmlSO search)
        {
            HIS_TREATMENT_XML result = null;
            try
            {
                result = GetWorker.GetById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public bool IsUnLock(long id)
        {
            try
            {
                return CheckWorker.IsUnLock(id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
