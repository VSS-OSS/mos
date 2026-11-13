using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHivGroupPatient
{
    partial class HisHivGroupPatientCreate : BusinessBase
    {
		private List<HIS_HIV_GROUP_PATIENT> recentHisHivGroupPatients = new List<HIS_HIV_GROUP_PATIENT>();
		
        internal HisHivGroupPatientCreate()
            : base()
        {

        }

        internal HisHivGroupPatientCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_HIV_GROUP_PATIENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisHivGroupPatientCheck checker = new HisHivGroupPatientCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.HIV_GROUP_PATIENT_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisHivGroupPatientDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHivGroupPatient_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHivGroupPatient that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisHivGroupPatients.Add(data);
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
		
		internal bool CreateList(List<HIS_HIV_GROUP_PATIENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisHivGroupPatientCheck checker = new HisHivGroupPatientCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.HIV_GROUP_PATIENT_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisHivGroupPatientDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisHivGroupPatient_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisHivGroupPatient that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisHivGroupPatients.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisHivGroupPatients))
            {
                if (!DAOWorker.HisHivGroupPatientDAO.TruncateList(this.recentHisHivGroupPatients))
                {
                    LogSystem.Warn("Rollback du lieu HisHivGroupPatient that bai, can kiem tra lai." + LogUtil.TraceData("recentHisHivGroupPatients", this.recentHisHivGroupPatients));
                }
				this.recentHisHivGroupPatients = null;
            }
        }
    }
}
