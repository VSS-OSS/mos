using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultationReg
{
    partial class HisConsultationRegCreate : BusinessBase
    {
		private List<HIS_CONSULTATION_REG> recentHisConsultationRegs = new List<HIS_CONSULTATION_REG>();
		
        internal HisConsultationRegCreate()
            : base()
        {

        }

        internal HisConsultationRegCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CONSULTATION_REG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultationRegCheck checker = new HisConsultationRegCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.CONSULTATION_REG_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisConsultationRegDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultationReg_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisConsultationReg that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisConsultationRegs.Add(data);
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
		
		internal bool CreateList(List<HIS_CONSULTATION_REG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultationRegCheck checker = new HisConsultationRegCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CONSULTATION_REG_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisConsultationRegDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultationReg_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisConsultationReg that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisConsultationRegs.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisConsultationRegs))
            {
                if (!DAOWorker.HisConsultationRegDAO.TruncateList(this.recentHisConsultationRegs))
                {
                    LogSystem.Warn("Rollback du lieu HisConsultationReg that bai, can kiem tra lai." + LogUtil.TraceData("recentHisConsultationRegs", this.recentHisConsultationRegs));
                }
				this.recentHisConsultationRegs = null;
            }
        }
    }
}
