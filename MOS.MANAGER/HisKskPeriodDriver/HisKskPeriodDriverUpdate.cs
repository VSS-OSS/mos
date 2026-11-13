using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskPeriodDriver
{
    partial class HisKskPeriodDriverUpdate : BusinessBase
    {
		private List<HIS_KSK_PERIOD_DRIVER> beforeUpdateHisKskPeriodDrivers = new List<HIS_KSK_PERIOD_DRIVER>();
		
        internal HisKskPeriodDriverUpdate()
            : base()
        {

        }

        internal HisKskPeriodDriverUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_PERIOD_DRIVER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskPeriodDriverCheck checker = new HisKskPeriodDriverCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_PERIOD_DRIVER raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    data = this.MakeData(data, raw);
					if (!DAOWorker.HisKskPeriodDriverDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskPeriodDriver_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskPeriodDriver that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskPeriodDrivers.Add(raw);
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

        private bool changeRankValue(long? data, long? raw)
        {
            if ((data.HasValue && !raw.HasValue) || (!data.HasValue && raw.HasValue) || (data.HasValue && raw.HasValue && data.Value != raw.Value))
            {
                return true;
            }
            return false;
        }

        private bool changeStrValue(string data, string raw)
        {
            if ((!String.IsNullOrWhiteSpace(data) && String.IsNullOrWhiteSpace(raw)) || (String.IsNullOrWhiteSpace(data) && !String.IsNullOrWhiteSpace(raw)) || (!String.IsNullOrWhiteSpace(data) && !String.IsNullOrWhiteSpace(raw) && !data.Equals(raw)))
            {
                return true;
            }
            return false;
        }

        private HIS_KSK_PERIOD_DRIVER MakeData(HIS_KSK_PERIOD_DRIVER data, HIS_KSK_PERIOD_DRIVER raw)
        {
            HIS_KSK_PERIOD_DRIVER ksk = data;
            if (String.IsNullOrWhiteSpace(ksk.EXAM_CARDIOVASCULAR_LOGINNAME))
            {
                ksk.EXAM_CARDIOVASCULAR_LOGINNAME = changeStrValue(data.EXAM_CARDIOVASCULAR, raw.EXAM_CARDIOVASCULAR)
                    || changeRankValue(data.EXAM_CARDIOVASCULAR_RANK, raw.EXAM_CARDIOVASCULAR_RANK)
                    || changeStrValue(data.EXAM_CARDIOVASCULAR_CONCLUDE, raw.EXAM_CARDIOVASCULAR_CONCLUDE)
                    || changeRankValue(data.EXAM_CARDIOVASCULAR_PULSE, raw.EXAM_CARDIOVASCULAR_PULSE)
                    || changeRankValue(data.EXAM_CARDIOVASCULAR_BLOOD_MAX, raw.EXAM_CARDIOVASCULAR_BLOOD_MAX)
                    || changeRankValue(data.EXAM_CARDIOVASCULAR_BLOOD_MIN, raw.EXAM_CARDIOVASCULAR_BLOOD_MIN)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_CARDIOVASCULAR_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_RESPIRATORY_LOGINNAME))
            {
                ksk.EXAM_RESPIRATORY_LOGINNAME = changeStrValue(data.EXAM_RESPIRATORY, raw.EXAM_RESPIRATORY)
                    || changeRankValue(data.EXAM_RESPIRATORY_RANK, raw.EXAM_RESPIRATORY_RANK)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_RESPIRATORY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_NEUROLOGICAL_LOGINNAME))
            {
                ksk.EXAM_NEUROLOGICAL_LOGINNAME = changeStrValue(data.EXAM_NEUROLOGICAL, raw.EXAM_NEUROLOGICAL)
                    || changeRankValue(data.EXAM_NEUROLOGICAL_RANK, raw.EXAM_NEUROLOGICAL_RANK)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_NEUROLOGICAL_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MUSCLE_BONE_LOGINNAME))
            {
                ksk.EXAM_MUSCLE_BONE_LOGINNAME = changeStrValue(data.EXAM_MUSCLE_BONE, raw.EXAM_MUSCLE_BONE)
                    || changeRankValue(data.EXAM_MUSCLE_BONE_RANK, raw.EXAM_MUSCLE_BONE_RANK)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_MUSCLE_BONE_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_ENT_LOGINNAME))
            {
                ksk.EXAM_ENT_LOGINNAME = changeStrValue(data.EXAM_ENT_LEFT_NORMAL, raw.EXAM_ENT_LEFT_NORMAL)
                    || changeStrValue(data.EXAM_ENT_LEFT_WHISPER, raw.EXAM_ENT_LEFT_WHISPER)
                    || changeStrValue(data.EXAM_ENT_RIGHT_NORMAL, raw.EXAM_ENT_RIGHT_NORMAL)
                    || changeStrValue(data.EXAM_ENT_RIGHT_WHISPER, raw.EXAM_ENT_RIGHT_WHISPER)
                    || changeStrValue(data.EXAM_ENT_DISEASE, raw.EXAM_ENT_DISEASE)
                    || changeStrValue(data.EXAM_ENT, raw.EXAM_ENT)
                    || changeRankValue(data.EXAM_ENT_RANK, raw.EXAM_ENT_RANK)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_ENT_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_EYE_LOGINNAME))
            {
                ksk.EXAM_EYE_LOGINNAME = changeStrValue(data.EXAM_EYE, raw.EXAM_EYE)
                    || changeRankValue(data.EXAM_EYE_RANK, raw.EXAM_EYE_RANK)
                    || changeStrValue(data.EXAM_EYESIGHT_GLASS_LEFT, raw.EXAM_EYESIGHT_GLASS_LEFT)
                    || changeStrValue(data.EXAM_EYESIGHT_GLASS_RIGHT, raw.EXAM_EYESIGHT_GLASS_RIGHT)
                    || changeStrValue(data.EXAM_EYESIGHT_LEFT, raw.EXAM_EYESIGHT_LEFT)
                    || changeStrValue(data.EXAM_EYESIGHT_RIGHT, raw.EXAM_EYESIGHT_RIGHT)
                    || changeStrValue(data.EXAM_EYE_DISEASE, raw.EXAM_EYE_DISEASE)
                    || changeStrValue(data.EXAM_TWO_EYESIGHT, raw.EXAM_TWO_EYESIGHT)
                    || changeStrValue(data.EXAM_TWO_EYESIGHT_GLASS, raw.EXAM_TWO_EYESIGHT_GLASS)
                    || changeStrValue(data.EXAM_EYEFIELD_HORI_NORMAL, raw.EXAM_EYEFIELD_HORI_NORMAL)
                    || changeStrValue(data.EXAM_EYEFIELD_HORI_LIMIT, raw.EXAM_EYEFIELD_HORI_LIMIT)
                    || changeStrValue(data.EXAM_EYEFIELD_VERT_NORMAL, raw.EXAM_EYEFIELD_VERT_NORMAL)
                    || changeStrValue(data.EXAM_EYEFIELD_VERT_LIMIT, raw.EXAM_EYEFIELD_VERT_LIMIT)
                    || changeRankValue(data.EXAM_EYECOLOR_IS_NORMAL, raw.EXAM_EYECOLOR_IS_NORMAL)
                    || changeRankValue(data.EXAM_EYECOLOR_IS_BLIND, raw.EXAM_EYECOLOR_IS_BLIND)
                    || changeRankValue(data.EXAM_EYECOLOR_IS_BLIND_RED, raw.EXAM_EYECOLOR_IS_BLIND_RED)
                    || changeRankValue(data.EXAM_EYECOLOR_IS_BLIND_GREEN, raw.EXAM_EYECOLOR_IS_BLIND_GREEN)
                    || changeRankValue(data.EXAM_EYECOLOR_IS_BLIND_YELOW, raw.EXAM_EYECOLOR_IS_BLIND_YELOW)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_EYE_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MENTAL_LOGINNAME))
            {
                ksk.EXAM_MENTAL_LOGINNAME = changeStrValue(data.EXAM_MENTAL, raw.EXAM_MENTAL) || changeRankValue(data.EXAM_MENTAL_RANK, raw.EXAM_MENTAL_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_MENTAL_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OEND_LOGINNAME))
            {
                ksk.EXAM_OEND_LOGINNAME = changeStrValue(data.EXAM_OEND, raw.EXAM_OEND) || changeRankValue(data.EXAM_OEND_RANK, raw.EXAM_OEND_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_OEND_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MATERNITY_LOGINNAME))
            {
                ksk.EXAM_MATERNITY_LOGINNAME = changeStrValue(data.EXAM_MATERNITY, raw.EXAM_MATERNITY) || changeRankValue(data.EXAM_MATERNITY_RANK, raw.EXAM_MATERNITY_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_MATERNITY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_SUBCLINICAL_LOGINNAME))
            {
                ksk.EXAM_SUBCLINICAL_LOGINNAME = changeStrValue(data.RESULT_SUBCLINICAL, raw.RESULT_SUBCLINICAL)
                    || changeStrValue(data.TEST_MORPHIN_HEROIN, raw.TEST_MORPHIN_HEROIN)
                    || changeStrValue(data.TEST_AMPHETAMIN, raw.TEST_AMPHETAMIN)
                    || changeStrValue(data.TEST_METHAMPHETAMIN, raw.TEST_METHAMPHETAMIN)
                    || changeStrValue(data.TEST_MARIJUANA, raw.TEST_MARIJUANA)
                    || changeStrValue(data.TEST_CONCENTRATION, raw.TEST_CONCENTRATION)
                    || changeStrValue(data.NOTE_SUBCLINICAL, raw.NOTE_SUBCLINICAL)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_SUBCLINICAL_LOGINNAME;
            }
            return ksk;
        }

        internal bool UpdateList(List<HIS_KSK_PERIOD_DRIVER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskPeriodDriverCheck checker = new HisKskPeriodDriverCheck(param);
                List<HIS_KSK_PERIOD_DRIVER> listRaw = new List<HIS_KSK_PERIOD_DRIVER>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskPeriodDriverDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskPeriodDriver_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskPeriodDriver that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskPeriodDrivers.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskPeriodDrivers))
            {
                if (!DAOWorker.HisKskPeriodDriverDAO.UpdateList(this.beforeUpdateHisKskPeriodDrivers))
                {
                    LogSystem.Warn("Rollback du lieu HisKskPeriodDriver that bai, can kiem tra lai." + LogUtil.TraceData("HisKskPeriodDrivers", this.beforeUpdateHisKskPeriodDrivers));
                }
				this.beforeUpdateHisKskPeriodDrivers = null;
            }
        }
    }
}
