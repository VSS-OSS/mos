using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepaPatientType
{
    partial class HisDepaPatientTypeCreate : BusinessBase
    {
		private List<HIS_DEPA_PATIENT_TYPE> recentHisDepaPatientTypes = new List<HIS_DEPA_PATIENT_TYPE>();
		
        internal HisDepaPatientTypeCreate()
            : base()
        {

        }

        internal HisDepaPatientTypeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_DEPA_PATIENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDepaPatientTypeCheck checker = new HisDepaPatientTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.DEPA_PATIENT_TYPE_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisDepaPatientTypeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDepaPatientType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDepaPatientType that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisDepaPatientTypes.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisDepaPatientTypes))
            {
                if (!DAOWorker.HisDepaPatientTypeDAO.TruncateList(this.recentHisDepaPatientTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisDepaPatientType that bai, can kiem tra lai." + LogUtil.TraceData("recentHisDepaPatientTypes", this.recentHisDepaPatientTypes));
                }
				this.recentHisDepaPatientTypes = null;
            }
        }
    }
}
