using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSpecialistExam
{
    partial class HisSpecialistExamMarkOperated : BusinessBase
    {
        private List<HIS_SPECIALIST_EXAM> beforeUpdateHisSpecialistExams = new List<HIS_SPECIALIST_EXAM>();

        internal HisSpecialistExamMarkOperated()
            : base()
        {

        }

        internal HisSpecialistExamMarkOperated(CommonParam paramMarkOperated)
            : base(paramMarkOperated)
        {

        }

        internal bool MarkOperated(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);

                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                HIS_SPECIALIST_EXAM raw = null;
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsApproved(raw);
                valid = valid && checker.IsNotOperated(raw);

                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                valid = valid && checker.HasMarkOperatedPermission(raw, loginname);

                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<HIS_SPECIALIST_EXAM, HIS_SPECIALIST_EXAM>();
                    HIS_SPECIALIST_EXAM rawBefore = AutoMapper.Mapper.Map<HIS_SPECIALIST_EXAM>(raw);

                    raw.IS_OPERATED = Constant.IS_TRUE;

                    if (!DAOWorker.HisSpecialistExamDAO.Update(raw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSpecialistExam that bai." + LogUtil.TraceData("raw", raw));
                    }
                    this.beforeUpdateHisSpecialistExams.Add(rawBefore);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSpecialistExams))
            {
                if (!DAOWorker.HisSpecialistExamDAO.UpdateList(this.beforeUpdateHisSpecialistExams))
                {
                    LogSystem.Warn("Rollback du lieu HisSpecialistExam that bai, can kiem tra lai." + LogUtil.TraceData("HisSpecialistExams", this.beforeUpdateHisSpecialistExams));
                }
                this.beforeUpdateHisSpecialistExams = null;
            }
        }
    }
}
