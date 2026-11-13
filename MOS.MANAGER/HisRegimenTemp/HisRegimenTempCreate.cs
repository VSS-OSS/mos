using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTemp
{
    partial class HisRegimenTempCreate : BusinessBase
    {
		private List<HIS_REGIMEN_TEMP> recentHisRegimenTemps = new List<HIS_REGIMEN_TEMP>();
		
        internal HisRegimenTempCreate()
            : base()
        {

        }

        internal HisRegimenTempCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_REGIMEN_TEMP data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisRegimenTempCheck checker = new HisRegimenTempCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisRegimenTempDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTemp_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisRegimenTemp that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisRegimenTemps.Add(data);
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
		
		internal bool CreateList(List<HIS_REGIMEN_TEMP> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisRegimenTempCheck checker = new HisRegimenTempCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisRegimenTempDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTemp_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisRegimenTemp that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisRegimenTemps.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisRegimenTemps))
            {
                if (!DAOWorker.HisRegimenTempDAO.TruncateList(this.recentHisRegimenTemps))
                {
                    LogSystem.Warn("Rollback du lieu HisRegimenTemp that bai, can kiem tra lai." + LogUtil.TraceData("recentHisRegimenTemps", this.recentHisRegimenTemps));
                }
				this.recentHisRegimenTemps = null;
            }
        }
    }
}
