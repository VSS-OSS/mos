using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTuberculosisTreat
{
    public partial class HisTuberculosisTreatDAO : EntityBase
    {
        private HisTuberculosisTreatCreate CreateWorker
        {
            get
            {
                return (HisTuberculosisTreatCreate)Worker.Get<HisTuberculosisTreatCreate>();
            }
        }
        private HisTuberculosisTreatUpdate UpdateWorker
        {
            get
            {
                return (HisTuberculosisTreatUpdate)Worker.Get<HisTuberculosisTreatUpdate>();
            }
        }
        private HisTuberculosisTreatDelete DeleteWorker
        {
            get
            {
                return (HisTuberculosisTreatDelete)Worker.Get<HisTuberculosisTreatDelete>();
            }
        }
        private HisTuberculosisTreatTruncate TruncateWorker
        {
            get
            {
                return (HisTuberculosisTreatTruncate)Worker.Get<HisTuberculosisTreatTruncate>();
            }
        }
        private HisTuberculosisTreatGet GetWorker
        {
            get
            {
                return (HisTuberculosisTreatGet)Worker.Get<HisTuberculosisTreatGet>();
            }
        }
        private HisTuberculosisTreatCheck CheckWorker
        {
            get
            {
                return (HisTuberculosisTreatCheck)Worker.Get<HisTuberculosisTreatCheck>();
            }
        }

        public bool Create(HIS_TUBERCULOSIS_TREAT data)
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

        public bool CreateList(List<HIS_TUBERCULOSIS_TREAT> listData)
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

        public bool Update(HIS_TUBERCULOSIS_TREAT data)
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

        public bool UpdateList(List<HIS_TUBERCULOSIS_TREAT> listData)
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

        public bool Delete(HIS_TUBERCULOSIS_TREAT data)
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

        public bool DeleteList(List<HIS_TUBERCULOSIS_TREAT> listData)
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

        public bool Truncate(HIS_TUBERCULOSIS_TREAT data)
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

        public bool TruncateList(List<HIS_TUBERCULOSIS_TREAT> listData)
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

        public List<HIS_TUBERCULOSIS_TREAT> Get(HisTuberculosisTreatSO search, CommonParam param)
        {
            List<HIS_TUBERCULOSIS_TREAT> result = new List<HIS_TUBERCULOSIS_TREAT>();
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

        public HIS_TUBERCULOSIS_TREAT GetById(long id, HisTuberculosisTreatSO search)
        {
            HIS_TUBERCULOSIS_TREAT result = null;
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
