using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatient
{
	partial class HisPatientGet : GetBase
	{
		internal HisPatientGet()
			: base()
		{

		}

		internal HisPatientGet(Inventec.Core.CommonParam paramGet)
			: base(paramGet)
		{

		}

		internal List<HIS_PATIENT> Get(HisPatientFilterQuery filter)
		{
			try
			{
				return DAOWorker.HisPatientDAO.Get(filter.Query(), param);
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

		internal List<V_HIS_PATIENT> GetView(HisPatientViewFilterQuery filter)
		{
			try
			{
				return DAOWorker.HisPatientDAO.GetView(filter.Query(), param);
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

        internal List<HIS_PATIENT> GetByIds(List<long> ids)
        {
            try
            {
                HisPatientFilterQuery filter = new HisPatientFilterQuery();
                filter.IDs = ids;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

		internal HIS_PATIENT GetById(long id)
		{
			try
			{
				return GetById(id, new HisPatientFilterQuery());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

		internal HIS_PATIENT GetById(long id, HisPatientFilterQuery filter)
		{
			try
			{
				return DAOWorker.HisPatientDAO.GetById(id, filter.Query());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}
		
		internal V_HIS_PATIENT GetViewById(long id)
		{
			try
			{
				return GetViewById(id, new HisPatientViewFilterQuery());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

		internal V_HIS_PATIENT GetViewById(long id, HisPatientViewFilterQuery filter)
		{
			try
			{
				return DAOWorker.HisPatientDAO.GetViewById(id, filter.Query());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

		internal HIS_PATIENT GetByCode(string code)
		{
			try
			{
				return GetByCode(code, new HisPatientFilterQuery());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

		internal HIS_PATIENT GetByCode(string code, HisPatientFilterQuery filter)
		{
			try
			{
				return DAOWorker.HisPatientDAO.GetByCode(code, filter.Query());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}
		
		internal V_HIS_PATIENT GetViewByCode(string code)
		{
			try
			{
				return GetViewByCode(code, new HisPatientViewFilterQuery());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

		internal V_HIS_PATIENT GetViewByCode(string code, HisPatientViewFilterQuery filter)
		{
			try
			{
				return DAOWorker.HisPatientDAO.GetViewByCode(code, filter.Query());
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
				param.HasException = true;
				return null;
			}
		}

        internal List<HIS_PATIENT> GetByCareerId(long careerId)
        {
            try
            {
                HisPatientFilterQuery filter = new HisPatientFilterQuery();
                filter.CAREER_ID = careerId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_PATIENT> GetByMilitaryRankId(long militaryRankId)
        {
            try
            {
                HisPatientFilterQuery filter = new HisPatientFilterQuery();
                filter.MILITARY_RANK_ID = militaryRankId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_PATIENT> GetByWorkPlaceId(long id)
        {
            try
            {
                HisPatientFilterQuery filter = new HisPatientFilterQuery();
                filter.WORK_PLACE_ID = id;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_PATIENT> GetByPatientClassifyId(long id)
        {
            try
            {
                HisPatientFilterQuery filter = new HisPatientFilterQuery();
                filter.PATIENT_CLASSIFY_ID = id;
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
        /// So phan tu toi da cua mot menh de IN. Oracle gioi han 1000.
        /// </summary>
        private const int IN_CLAUSE_CHUNK_SIZE = 500;

        /// <summary>
        /// Lay benh nhan theo danh sach so giay to tuy than (CCCD hoac CMND).
        /// Tra cuu theo lo de tranh goi DB theo tung dong.
        /// </summary>
        internal List<HIS_PATIENT> GetByIdentificationNumbers(List<string> identificationNumbers)
        {
            try
            {
                List<string> keys = NormalizeKeys(identificationNumbers);
                if (keys.Count <= 0) return new List<HIS_PATIENT>();

                List<HIS_PATIENT> result = new List<HIS_PATIENT>();
                foreach (List<string> chunk in SplitIntoChunks(keys))
                {
                    HisPatientFilterQuery filter = new HisPatientFilterQuery();
                    filter.IDENTIFICATION_NUMBERs__EXACT = chunk;
                    List<HIS_PATIENT> patients = this.Get(filter);
                    if (patients != null && patients.Count > 0)
                    {
                        result.AddRange(patients);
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

        private static List<string> NormalizeKeys(List<string> keys)
        {
            List<string> result = new List<string>();
            if (keys == null) return result;
            foreach (string key in keys)
            {
                if (String.IsNullOrWhiteSpace(key)) continue;
                if (!result.Contains(key)) result.Add(key);
            }
            return result;
        }

        private static List<List<string>> SplitIntoChunks(List<string> keys)
        {
            List<List<string>> result = new List<List<string>>();
            for (int i = 0; i < keys.Count; i += IN_CLAUSE_CHUNK_SIZE)
            {
                result.Add(keys.GetRange(i, Math.Min(IN_CLAUSE_CHUNK_SIZE, keys.Count - i)));
            }
            return result;
        }
    }
}
