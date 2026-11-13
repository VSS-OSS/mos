using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskPeriodDriver
{
    partial class HisKskPeriodDriverCreate : BusinessBase
    {
		private List<HIS_KSK_PERIOD_DRIVER> recentHisKskPeriodDrivers = new List<HIS_KSK_PERIOD_DRIVER>();
		
        internal HisKskPeriodDriverCreate()
            : base()
        {

        }

        internal HisKskPeriodDriverCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_PERIOD_DRIVER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskPeriodDriverCheck checker = new HisKskPeriodDriverCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    data = this.MakeData(data);
					if (!DAOWorker.HisKskPeriodDriverDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskPeriodDriver_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskPeriodDriver that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskPeriodDrivers.Add(data);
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

        private HIS_KSK_PERIOD_DRIVER MakeData(HIS_KSK_PERIOD_DRIVER data)
        {
            HIS_KSK_PERIOD_DRIVER ksk = data;
            if (String.IsNullOrWhiteSpace(ksk.EXAM_RESPIRATORY_LOGINNAME))
            {
                ksk.EXAM_RESPIRATORY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_RESPIRATORY) || data.EXAM_RESPIRATORY_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_NEUROLOGICAL_LOGINNAME))
            {
                ksk.EXAM_NEUROLOGICAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_NEUROLOGICAL) || data.EXAM_NEUROLOGICAL_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MUSCLE_BONE_LOGINNAME))
            {
                ksk.EXAM_MUSCLE_BONE_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MUSCLE_BONE) || data.EXAM_MUSCLE_BONE_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_ENT_LOGINNAME))
            {
                ksk.EXAM_ENT_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_NORMAL)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_WHISPER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_NORMAL)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_WHISPER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_DISEASE)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT)
                    || data.EXAM_ENT_RANK.HasValue
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_EYE_LOGINNAME))
            {
                ksk.EXAM_EYE_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_EYE)
                    || data.EXAM_EYE_RANK.HasValue
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_LEFT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_RIGHT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_LEFT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_RIGHT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYE_DISEASE)
                    || !String.IsNullOrWhiteSpace(data.EXAM_TWO_EYESIGHT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_TWO_EYESIGHT_GLASS)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYEFIELD_HORI_NORMAL)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYEFIELD_HORI_LIMIT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYEFIELD_VERT_NORMAL)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYEFIELD_VERT_LIMIT)
                    || data.EXAM_EYECOLOR_IS_NORMAL.HasValue
                    || data.EXAM_EYECOLOR_IS_BLIND.HasValue
                    || data.EXAM_EYECOLOR_IS_BLIND_RED.HasValue
                    || data.EXAM_EYECOLOR_IS_BLIND_GREEN.HasValue
                    || data.EXAM_EYECOLOR_IS_BLIND_YELOW.HasValue
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_CARDIOVASCULAR_LOGINNAME))
            {
                ksk.EXAM_CARDIOVASCULAR_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_CARDIOVASCULAR)
                    || data.EXAM_CARDIOVASCULAR_RANK.HasValue
                    || !String.IsNullOrWhiteSpace(data.EXAM_CARDIOVASCULAR_CONCLUDE)
                    || data.EXAM_CARDIOVASCULAR_PULSE.HasValue
                    || data.EXAM_CARDIOVASCULAR_BLOOD_MAX.HasValue
                    || data.EXAM_CARDIOVASCULAR_BLOOD_MIN.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MENTAL_LOGINNAME))
            {
                ksk.EXAM_MENTAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MENTAL) || data.EXAM_MENTAL_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OEND_LOGINNAME))
            {
                ksk.EXAM_OEND_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_OEND) || data.EXAM_OEND_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MATERNITY_LOGINNAME))
            {
                ksk.EXAM_MATERNITY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MATERNITY) || data.EXAM_MATERNITY_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_SUBCLINICAL_LOGINNAME))
            {
                ksk.EXAM_SUBCLINICAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.RESULT_SUBCLINICAL)
                    || !String.IsNullOrWhiteSpace(data.TEST_MORPHIN_HEROIN)
                    || !String.IsNullOrWhiteSpace(data.TEST_AMPHETAMIN)
                    || !String.IsNullOrWhiteSpace(data.TEST_METHAMPHETAMIN)
                    || !String.IsNullOrWhiteSpace(data.TEST_MARIJUANA)
                    || !String.IsNullOrWhiteSpace(data.TEST_CONCENTRATION)
                    || !String.IsNullOrWhiteSpace(data.NOTE_SUBCLINICAL)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            return ksk;
        }
		
		internal bool CreateList(List<HIS_KSK_PERIOD_DRIVER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskPeriodDriverCheck checker = new HisKskPeriodDriverCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskPeriodDriverDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskPeriodDriver_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskPeriodDriver that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskPeriodDrivers.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskPeriodDrivers))
            {
                if (!DAOWorker.HisKskPeriodDriverDAO.TruncateList(this.recentHisKskPeriodDrivers))
                {
                    LogSystem.Warn("Rollback du lieu HisKskPeriodDriver that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskPeriodDrivers", this.recentHisKskPeriodDrivers));
                }
				this.recentHisKskPeriodDrivers = null;
            }
        }
    }
}
