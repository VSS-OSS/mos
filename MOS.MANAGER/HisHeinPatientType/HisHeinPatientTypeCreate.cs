using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHeinPatientType
{
    partial class HisHeinPatientTypeCreate : BusinessBase
    {
		private List<HIS_HEIN_PATIENT_TYPE> recentHisHeinPatientTypes = new List<HIS_HEIN_PATIENT_TYPE>();
		
        internal HisHeinPatientTypeCreate()
            : base()
        {

        }

        internal HisHeinPatientTypeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_HEIN_PATIENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHeinPatientTypeCheck checker = new HisHeinPatientTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.HEIN_PATIENT_TYPE_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisHeinPatientTypeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHeinPatientType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHeinPatientType that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisHeinPatientTypes.Add(data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
		
		internal bool CreateList(List<HIS_HEIN_PATIENT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHeinPatientTypeCheck checker = new HisHeinPatientTypeCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.HEIN_PATIENT_TYPE_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisHeinPatientTypeDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHeinPatientType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHeinPatientType that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisHeinPatientTypes.AddRange(listData);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }
		
		internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisHeinPatientTypes))
            {
                if (!DAOWorker.HisHeinPatientTypeDAO.TruncateList(this.recentHisHeinPatientTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisHeinPatientType that bai, can kiem tra lai." + LogUtil.TraceData("recentHisHeinPatientTypes", this.recentHisHeinPatientTypes));
                }
				this.recentHisHeinPatientTypes = null;
            }
        }
    }
}
