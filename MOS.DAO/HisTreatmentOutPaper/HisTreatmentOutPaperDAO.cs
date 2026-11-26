using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentOutPaper
{
    public partial class HisTreatmentOutPaperDAO : EntityBase
    {
        private HisTreatmentOutPaperCreate CreateWorker
        {
            get
            {
                return (HisTreatmentOutPaperCreate)Worker.Get<HisTreatmentOutPaperCreate>();
            }
        }
        private HisTreatmentOutPaperUpdate UpdateWorker
        {
            get
            {
                return (HisTreatmentOutPaperUpdate)Worker.Get<HisTreatmentOutPaperUpdate>();
            }
        }
        private HisTreatmentOutPaperDelete DeleteWorker
        {
            get
            {
                return (HisTreatmentOutPaperDelete)Worker.Get<HisTreatmentOutPaperDelete>();
            }
        }
        private HisTreatmentOutPaperTruncate TruncateWorker
        {
            get
            {
                return (HisTreatmentOutPaperTruncate)Worker.Get<HisTreatmentOutPaperTruncate>();
            }
        }
        private HisTreatmentOutPaperGet GetWorker
        {
            get
            {
                return (HisTreatmentOutPaperGet)Worker.Get<HisTreatmentOutPaperGet>();
            }
        }
        private HisTreatmentOutPaperCheck CheckWorker
        {
            get
            {
                return (HisTreatmentOutPaperCheck)Worker.Get<HisTreatmentOutPaperCheck>();
            }
        }

        public bool Create(HIS_TREATMENT_OUT_PAPER data)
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

        public bool CreateList(List<HIS_TREATMENT_OUT_PAPER> listData)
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

        public bool Update(HIS_TREATMENT_OUT_PAPER data)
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

        public bool UpdateList(List<HIS_TREATMENT_OUT_PAPER> listData)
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

        public bool Delete(HIS_TREATMENT_OUT_PAPER data)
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

        public bool DeleteList(List<HIS_TREATMENT_OUT_PAPER> listData)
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

        public bool Truncate(HIS_TREATMENT_OUT_PAPER data)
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

        public bool TruncateList(List<HIS_TREATMENT_OUT_PAPER> listData)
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

        public List<HIS_TREATMENT_OUT_PAPER> Get(HisTreatmentOutPaperSO search, CommonParam param)
        {
            List<HIS_TREATMENT_OUT_PAPER> result = new List<HIS_TREATMENT_OUT_PAPER>();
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

        public HIS_TREATMENT_OUT_PAPER GetById(long id, HisTreatmentOutPaperSO search)
        {
            HIS_TREATMENT_OUT_PAPER result = null;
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
