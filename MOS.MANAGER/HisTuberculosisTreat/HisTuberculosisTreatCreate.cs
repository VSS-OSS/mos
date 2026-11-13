using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatCreate : BusinessBase
    {
		private List<HIS_TUBERCULOSIS_TREAT> recentHisTuberculosisTreats = new List<HIS_TUBERCULOSIS_TREAT>();
		
        internal HisTuberculosisTreatCreate()
            : base()
        {

        }

        internal HisTuberculosisTreatCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TUBERCULOSIS_TREAT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTuberculosisTreatCheck checker = new HisTuberculosisTreatCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisTuberculosisTreatDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTuberculosisTreat_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTuberculosisTreat that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTuberculosisTreats.Add(data);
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
		
		internal bool CreateList(List<HIS_TUBERCULOSIS_TREAT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTuberculosisTreatCheck checker = new HisTuberculosisTreatCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisTuberculosisTreatDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTuberculosisTreat_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTuberculosisTreat that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisTuberculosisTreats.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisTuberculosisTreats))
            {
                if (!DAOWorker.HisTuberculosisTreatDAO.TruncateList(this.recentHisTuberculosisTreats))
                {
                    LogSystem.Warn("Rollback du lieu HisTuberculosisTreat that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTuberculosisTreats", this.recentHisTuberculosisTreats));
                }
				this.recentHisTuberculosisTreats = null;
            }
        }
    }
}
