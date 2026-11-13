using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentXmlLog
{
    public partial class HisTreatmentXmlLogDAO : EntityBase
    {
        private HisTreatmentXmlLogCreate CreateWorker
        {
            get
            {
                return (HisTreatmentXmlLogCreate)Worker.Get<HisTreatmentXmlLogCreate>();
            }
        }
        private HisTreatmentXmlLogGet GetWorker
        {
            get
            {
                return (HisTreatmentXmlLogGet)Worker.Get<HisTreatmentXmlLogGet>();
            }
        }

        public bool Create(HIS_TREATMENT_XML_LOG data)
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

        public bool CreateList(List<HIS_TREATMENT_XML_LOG> listData)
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

        public List<HIS_TREATMENT_XML_LOG> Get(HisTreatmentXmlLogSO search, CommonParam param)
        {
            List<HIS_TREATMENT_XML_LOG> result = new List<HIS_TREATMENT_XML_LOG>();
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

        public HIS_TREATMENT_XML_LOG GetById(long id, HisTreatmentXmlLogSO search)
        {
            HIS_TREATMENT_XML_LOG result = null;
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
    }
}
