using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDrugUseAnalysis
{
    public partial class HisDrugUseAnalysisDAO : EntityBase
    {
        private HisDrugUseAnalysisCreate CreateWorker
        {
            get
            {
                return (HisDrugUseAnalysisCreate)Worker.Get<HisDrugUseAnalysisCreate>();
            }
        }
        private HisDrugUseAnalysisUpdate UpdateWorker
        {
            get
            {
                return (HisDrugUseAnalysisUpdate)Worker.Get<HisDrugUseAnalysisUpdate>();
            }
        }
        private HisDrugUseAnalysisDelete DeleteWorker
        {
            get
            {
                return (HisDrugUseAnalysisDelete)Worker.Get<HisDrugUseAnalysisDelete>();
            }
        }
        private HisDrugUseAnalysisTruncate TruncateWorker
        {
            get
            {
                return (HisDrugUseAnalysisTruncate)Worker.Get<HisDrugUseAnalysisTruncate>();
            }
        }
        private HisDrugUseAnalysisGet GetWorker
        {
            get
            {
                return (HisDrugUseAnalysisGet)Worker.Get<HisDrugUseAnalysisGet>();
            }
        }
        private HisDrugUseAnalysisCheck CheckWorker
        {
            get
            {
                return (HisDrugUseAnalysisCheck)Worker.Get<HisDrugUseAnalysisCheck>();
            }
        }

        public bool Create(HIS_DRUG_USE_ANALYSIS data)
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

        public bool CreateList(List<HIS_DRUG_USE_ANALYSIS> listData)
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

        public bool Update(HIS_DRUG_USE_ANALYSIS data)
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

        public bool UpdateList(List<HIS_DRUG_USE_ANALYSIS> listData)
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

        public bool Delete(HIS_DRUG_USE_ANALYSIS data)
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

        public bool DeleteList(List<HIS_DRUG_USE_ANALYSIS> listData)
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

        public bool Truncate(HIS_DRUG_USE_ANALYSIS data)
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

        public bool TruncateList(List<HIS_DRUG_USE_ANALYSIS> listData)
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

        public List<HIS_DRUG_USE_ANALYSIS> Get(HisDrugUseAnalysisSO search, CommonParam param)
        {
            List<HIS_DRUG_USE_ANALYSIS> result = new List<HIS_DRUG_USE_ANALYSIS>();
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

        public HIS_DRUG_USE_ANALYSIS GetById(long id, HisDrugUseAnalysisSO search)
        {
            HIS_DRUG_USE_ANALYSIS result = null;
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
