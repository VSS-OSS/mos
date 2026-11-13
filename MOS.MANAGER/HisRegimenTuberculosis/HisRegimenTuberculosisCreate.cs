using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisCreate : BusinessBase
    {
		private List<HIS_REGIMEN_TUBERCULOSIS> recentHisRegimenTuberculosiss = new List<HIS_REGIMEN_TUBERCULOSIS>();
		
        internal HisRegimenTuberculosisCreate()
            : base()
        {

        }

        internal HisRegimenTuberculosisCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_REGIMEN_TUBERCULOSIS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisRegimenTuberculosisCheck checker = new HisRegimenTuberculosisCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.REGIMEN_TUBERCULOSIS_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisRegimenTuberculosisDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTuberculosis_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisRegimenTuberculosis that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisRegimenTuberculosiss.Add(data);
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
		
		internal bool CreateList(List<HIS_REGIMEN_TUBERCULOSIS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisRegimenTuberculosisCheck checker = new HisRegimenTuberculosisCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.REGIMEN_TUBERCULOSIS_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisRegimenTuberculosisDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisRegimenTuberculosis_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisRegimenTuberculosis that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisRegimenTuberculosiss.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisRegimenTuberculosiss))
            {
                if (!DAOWorker.HisRegimenTuberculosisDAO.TruncateList(this.recentHisRegimenTuberculosiss))
                {
                    LogSystem.Warn("Rollback du lieu HisRegimenTuberculosis that bai, can kiem tra lai." + LogUtil.TraceData("recentHisRegimenTuberculosiss", this.recentHisRegimenTuberculosiss));
                }
				this.recentHisRegimenTuberculosiss = null;
            }
        }
    }
}
