using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisDebateUser;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.SDO;

namespace MOS.MANAGER.HisDebate
{
    partial class HisDebateCreate : BusinessBase
    {
        private HIS_DEBATE recentHisDebate;
        private HisDebateUserCreate hisDebateUserCreate;
        private List<HIS_TRACKING> beforeCreateHisTrackings = new List<HIS_TRACKING>();

        internal HisDebateCreate()
            : base()
        {
            this.hisDebateUserCreate = new HisDebateUserCreate(param);
        }

        internal HisDebateCreate(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisDebateUserCreate = new HisDebateUserCreate(param);
        }

        internal bool Create(HIS_DEBATE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDebateCheck checker = new HisDebateCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.IsValidDebateUser(data.HIS_DEBATE_USER);
                valid = valid && checker.IsValidDebateInviteUser(data.HIS_DEBATE_INVITE_USER);
                valid = valid && checker.IsValidDebateEkipUser(data.HIS_DEBATE_EKIP_USER);
                valid = valid && checker.IsValidContentType(data);
                if (valid)
                {
                    if (!DAOWorker.HisDebateDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDebate_ThemMoiThatBai);
                        return false;
                    }
                    this.recentHisDebate = data;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool CreateAutoTracking(HisDebateCreateAutoTrackingSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRACKING tracking = null;
                HisDebateCheck checker = new HisDebateCheck(param);
                valid = valid && data != null;
                valid = valid && checker.VerifyRequireField(data.HisDebate);
                valid = valid && checker.IsValidDebateUser(data.HisDebate.HIS_DEBATE_USER);
                valid = valid && checker.IsValidDebateInviteUser(data.HisDebate.HIS_DEBATE_INVITE_USER);
                valid = valid && checker.IsValidDebateEkipUser(data.HisDebate.HIS_DEBATE_EKIP_USER);
                valid = valid && checker.IsValidContentType(data.HisDebate);
                if (valid)
                {
                    if (data.IsAutoCreateTracking.HasValue && data.IsAutoCreateTracking == MOS.UTILITY.Constant.IS_TRUE )
                    {
                        if (!this.ProcessTracking(data.HisDebate, data.MedicalInstruction, data.TrackingContent, ref tracking))
                        {
                            throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("data", data));
                        }
                        data.HisDebate.TRACKING_ID = tracking.ID;
                    }
                    if (!DAOWorker.HisDebateDAO.Create(data.HisDebate))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDebate_ThemMoiThatBai);
                        return false;
                    }
                    this.recentHisDebate = data.HisDebate;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool ProcessTracking(HIS_DEBATE data, string medicalInstruction, string trackingContent, ref HIS_TRACKING tracking)
        {
            bool result = false;
            try
            {
                tracking = new HIS_TRACKING();
                tracking.TREATMENT_ID = data.TREATMENT_ID;
                tracking.TRACKING_TIME = data.DEBATE_TIME ?? data.DEBATE_TIME.Value;
                //TK-248: client gui san noi dung to dieu tri thi dung noi dung do, khong thi giu cach ghep cu
                tracking.CONTENT = !string.IsNullOrWhiteSpace(trackingContent)
                    ? trackingContent
                    : string.Format("{0}, {1}, {2}", data.TREATMENT_METHOD, data.CONCLUSION, data.TREATMENT_TRACKING);
                tracking.MEDICAL_INSTRUCTION = medicalInstruction;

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
            if (this.recentHisDebate != null)
            {
                if (!DAOWorker.HisDebateDAO.Truncate(this.recentHisDebate))
                {
                    LogSystem.Warn("Rollback du lieu HisDebate that bai, can kiem tra lai." + LogUtil.TraceData("HisDebate", this.recentHisDebate));
                }
            }
        }
    }
}
