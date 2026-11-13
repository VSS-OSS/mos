using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSpecialistExam
{
    partial class HisSpecialistExamCreate : BusinessBase
    {
        private List<HIS_SPECIALIST_EXAM> recentHisSpecialistExams = new List<HIS_SPECIALIST_EXAM>();
        private List<HIS_TRACKING> beforeCreateHisTrackings = new List<HIS_TRACKING>();

        internal HisSpecialistExamCreate()
            : base()
        {

        }

        internal HisSpecialistExamCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SPECIALIST_EXAM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRACKING tracking = null;
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyUrgencyLevel(data);
                if (valid)
                {
                    if (!this.ProcessTracking(data, ref tracking))
                    {
                        throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("data", data));
                    }
                    data.TRACKING_ID = tracking.ID;
                    if (!DAOWorker.HisSpecialistExamDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSpecialistExam that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSpecialistExams.Add(data);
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

        private bool ProcessTracking(HIS_SPECIALIST_EXAM data, ref HIS_TRACKING tracking)
        {
            bool result = false;
            try
            {
                tracking = new HIS_TRACKING();
                tracking.TREATMENT_ID = data.TREATMENT_ID ?? data.TREATMENT_ID.Value;
                tracking.TRACKING_TIME = data.INVITE_TIME ?? data.INVITE_TIME.Value;
                if (!String.IsNullOrWhiteSpace(data.INVITE_CONTENT))
                {
                    tracking.CONTENT = data.INVITE_CONTENT;
                }
                else if (!String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                {
                    tracking.CONTENT = data.EXAM_EXECUTE_CONTENT + Environment.NewLine + data.EXAM_EXCUTE;
                }
                else if (String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                {
                    tracking.CONTENT = data.EXAM_EXECUTE_CONTENT;
                }
                else
                {
                    tracking.CONTENT = data.EXAM_EXECUTE_CONTENT;
                }
                tracking.ICD_CODE = data.ICD_CODE;
                tracking.ICD_NAME = data.ICD_NAME;
                tracking.ICD_SUB_CODE = data.ICD_SUB_CODE;
                tracking.ICD_TEXT = data.ICD_TEXT;
                tracking.DEPARTMENT_ID = data.INVITE_DEPARMENT_ID;
                tracking.ROOM_ID = data.ROOM_ID;
                //tracking.CONTENT = data.CONTENT;
                tracking.MEDICAL_INSTRUCTION = data.MEDICAL_INSTRUCTION;
                if (!DAOWorker.HisTrackingDAO.Create(tracking))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTracking_ThemMoiThatBai);
                    throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("data", data));
                }
                result = true;
                beforeCreateHisTrackings.Add(tracking);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool CreateList(List<HIS_SPECIALIST_EXAM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.VerifyUrgencyLevel(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSpecialistExamDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSpecialistExam that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSpecialistExams.AddRange(listData);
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

        internal bool InviteConsultation(InviteConsultationSDO data, ref InviteConsultationResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRACKING tracking = null;
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                valid = valid && IsNotNull(data.SpecialistExams);
                if (valid)
                {
                    foreach (var specialistExam in data.SpecialistExams)
                    {
                        valid = valid && checker.VerifyUrgencyLevel(specialistExam);
                    }
                }
                if (valid)
                {
                    if (!this.ProcessTracking(data, ref tracking))
                    {
                        throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("data", data));
                    }
                    beforeCreateHisTrackings.Add(tracking);
                    data.SpecialistExams.ForEach(o => o.TRACKING_ID = tracking.ID);
                    if (!DAOWorker.HisSpecialistExamDAO.CreateList(data.SpecialistExams))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSpecialistExam that bai." + LogUtil.TraceData("data", data));
                    }
                    resultData = new SDO.InviteConsultationResultSDO();
                    resultData.SpecialistExams = data.SpecialistExams;
                    resultData.Tracking = tracking;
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

        private bool ProcessTracking(InviteConsultationSDO data, ref HIS_TRACKING tracking)
        {
            bool result = false;
            try
            {
                HIS_SPECIALIST_EXAM exam = data.SpecialistExams[0];
                List<HIS_DEPARTMENT> lstDepartment = HisDepartmentCFG.DATA.Where(o => data.SpecialistExams.Where(s => s.INVITE_DEPARMENT_ID.HasValue).Any(s => s.INVITE_DEPARMENT_ID.Value == o.ID)).ToList();
                if (!IsNotNullOrEmpty(lstDepartment))
                {
                    return false;
                }
                tracking = new HIS_TRACKING();
                tracking.TREATMENT_ID = exam.TREATMENT_ID ?? exam.TREATMENT_ID.Value;
                tracking.TRACKING_TIME = exam.INVITE_TIME ?? exam.INVITE_TIME.Value;
                if (!String.IsNullOrWhiteSpace(exam.INVITE_CONTENT))
                {
                    tracking.CONTENT = exam.INVITE_CONTENT;
                }
                else if (!String.IsNullOrWhiteSpace(exam.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(exam.EXAM_EXCUTE))
                {
                    tracking.CONTENT = exam.EXAM_EXECUTE_CONTENT + Environment.NewLine + exam.EXAM_EXCUTE;
                }
                else if (String.IsNullOrWhiteSpace(exam.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(exam.EXAM_EXCUTE))
                {
                    tracking.CONTENT = exam.EXAM_EXECUTE_CONTENT;
                }
                else
                {
                    tracking.CONTENT = exam.EXAM_EXECUTE_CONTENT;
                }
                tracking.ICD_CODE = exam.ICD_CODE;
                tracking.ICD_NAME = exam.ICD_NAME;
                tracking.ICD_SUB_CODE = exam.ICD_SUB_CODE;
                tracking.ICD_TEXT = exam.ICD_TEXT;
                tracking.DEPARTMENT_ID = exam.INVITE_DEPARMENT_ID;
                tracking.ROOM_ID = exam.ROOM_ID;
                //tracking.CONTENT = data.CONTENT;
                tracking.MEDICAL_INSTRUCTION = string.Format("Mời hội chẩn lúc {0}. Khoa khám: {1}", Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(tracking.TRACKING_TIME), string.Join(", ", lstDepartment.Select(o => o.DEPARTMENT_NAME).ToList()));
                if (!DAOWorker.HisTrackingDAO.Create(tracking))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTracking_ThemMoiThatBai);
                    throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("data", data));
                }
                result = true;
                beforeCreateHisTrackings.Add(tracking);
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
            if (IsNotNullOrEmpty(this.recentHisSpecialistExams))
            {
                if (!DAOWorker.HisSpecialistExamDAO.TruncateList(this.recentHisSpecialistExams))
                {
                    LogSystem.Warn("Rollback du lieu HisSpecialistExam that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSpecialistExams", this.recentHisSpecialistExams));
                }
                this.recentHisSpecialistExams = null;
            }
            if (IsNotNullOrEmpty(this.beforeCreateHisTrackings))
            {
                if (!DAOWorker.HisTrackingDAO.TruncateList(this.beforeCreateHisTrackings))
                {
                    LogSystem.Warn("Rollback du lieu HisTracking that bai, can kiem tra lai." + LogUtil.TraceData("HisTrackings", this.beforeCreateHisTrackings));
                }
                this.beforeCreateHisTrackings = null;
            }
        }
    }
}
