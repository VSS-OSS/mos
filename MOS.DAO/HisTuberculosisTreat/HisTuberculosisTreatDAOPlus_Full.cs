using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisTuberculosisTreat
{
    public partial class HisTuberculosisTreatDAO : EntityBase
    {
        public List<V_HIS_TUBERCULOSIS_TREAT> GetView(HisTuberculosisTreatSO search, CommonParam param)
        {
            List<V_HIS_TUBERCULOSIS_TREAT> result = new List<V_HIS_TUBERCULOSIS_TREAT>();

            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public HIS_TUBERCULOSIS_TREAT GetByCode(string code, HisTuberculosisTreatSO search)
        {
            HIS_TUBERCULOSIS_TREAT result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
        
        public V_HIS_TUBERCULOSIS_TREAT GetViewById(long id, HisTuberculosisTreatSO search)
        {
            V_HIS_TUBERCULOSIS_TREAT result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public V_HIS_TUBERCULOSIS_TREAT GetViewByCode(string code, HisTuberculosisTreatSO search)
        {
            V_HIS_TUBERCULOSIS_TREAT result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public Dictionary<string, HIS_TUBERCULOSIS_TREAT> GetDicByCode(HisTuberculosisTreatSO search, CommonParam param)
        {
            Dictionary<string, HIS_TUBERCULOSIS_TREAT> result = new Dictionary<string, HIS_TUBERCULOSIS_TREAT>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {
            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
