using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceSpeciality
{
    partial class HisServiceSpecialityCreate : BusinessBase
    {
		private List<HIS_SERVICE_SPECIALITY> recentHisServiceSpecialitys = new List<HIS_SERVICE_SPECIALITY>();

        internal HisServiceSpecialityCreate()
            : base()
        {

        }

        internal HisServiceSpecialityCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERVICE_SPECIALITY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceSpecialityCheck checker = new HisServiceSpecialityCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyDuplicate(new List<HIS_SERVICE_SPECIALITY> { data });
                if (valid)
                {
					if (!DAOWorker.HisServiceSpecialityDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceSpeciality_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceSpeciality that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisServiceSpecialitys.Add(data);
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

		internal bool CreateList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceSpecialityCheck checker = new HisServiceSpecialityCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                valid = valid && checker.VerifyDuplicate(listData);
                if (valid)
                {
                    if (!DAOWorker.HisServiceSpecialityDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceSpeciality_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceSpeciality that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisServiceSpecialitys.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisServiceSpecialitys))
            {
                if (!DAOWorker.HisServiceSpecialityDAO.TruncateList(this.recentHisServiceSpecialitys))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceSpeciality that bai, can kiem tra lai." + LogUtil.TraceData("recentHisServiceSpecialitys", this.recentHisServiceSpecialitys));
                }
				this.recentHisServiceSpecialitys = null;
            }
        }
    }
}
