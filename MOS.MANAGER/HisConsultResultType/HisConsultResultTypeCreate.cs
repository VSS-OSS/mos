using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultResultType
{
    partial class HisConsultResultTypeCreate : BusinessBase
    {
		private List<HIS_CONSULT_RESULT_TYPE> recentHisConsultResultTypes = new List<HIS_CONSULT_RESULT_TYPE>();
		
        internal HisConsultResultTypeCreate()
            : base()
        {

        }

        internal HisConsultResultTypeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CONSULT_RESULT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultResultTypeCheck checker = new HisConsultResultTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisConsultResultTypeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultResultType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisConsultResultType that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisConsultResultTypes.Add(data);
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
		
		internal bool CreateList(List<HIS_CONSULT_RESULT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultResultTypeCheck checker = new HisConsultResultTypeCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisConsultResultTypeDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultResultType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisConsultResultType that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisConsultResultTypes.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisConsultResultTypes))
            {
                if (!DAOWorker.HisConsultResultTypeDAO.TruncateList(this.recentHisConsultResultTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisConsultResultType that bai, can kiem tra lai." + LogUtil.TraceData("recentHisConsultResultTypes", this.recentHisConsultResultTypes));
                }
				this.recentHisConsultResultTypes = null;
            }
        }
    }
}
