using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskUnderEighteen
{
    partial class HisKskUnderEighteenUpdate : BusinessBase
    {
		private List<HIS_KSK_UNDER_EIGHTEEN> beforeUpdateHisKskUnderEighteens = new List<HIS_KSK_UNDER_EIGHTEEN>();
		
        internal HisKskUnderEighteenUpdate()
            : base()
        {

        }

        internal HisKskUnderEighteenUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_UNDER_EIGHTEEN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskUnderEighteenCheck checker = new HisKskUnderEighteenCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_UNDER_EIGHTEEN raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    data = MakeData(data, raw);
					if (!DAOWorker.HisKskUnderEighteenDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderEighteen_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskUnderEighteen that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskUnderEighteens.Add(raw);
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

        private HIS_KSK_UNDER_EIGHTEEN MakeData(HIS_KSK_UNDER_EIGHTEEN data, HIS_KSK_UNDER_EIGHTEEN raw)
        {
            HIS_KSK_UNDER_EIGHTEEN ksk = data;
            if (String.IsNullOrWhiteSpace(ksk.EXAM_CIRCULATION_LOGINNAME))
            {
                ksk.EXAM_CIRCULATION_LOGINNAME = changeStrValue(data.EXAM_CIRCULATION, raw.EXAM_CIRCULATION) || changeRankValue(data.EXAM_CIRCULATION_RANK, raw.EXAM_CIRCULATION_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_CIRCULATION_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_RESPIRATORY_LOGINNAME))
            {
            ksk.EXAM_RESPIRATORY_LOGINNAME = changeStrValue(data.EXAM_RESPIRATORY, raw.EXAM_RESPIRATORY) || changeRankValue(data.EXAM_RESPIRATORY_RANK, raw.EXAM_RESPIRATORY_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_RESPIRATORY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_DIGESTION_LOGINNAME))
            {
                ksk.EXAM_DIGESTION_LOGINNAME = changeStrValue(data.EXAM_DIGESTION, raw.EXAM_DIGESTION) || changeRankValue(data.EXAM_DIGESTION_RANK, raw.EXAM_DIGESTION_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_DIGESTION_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_KIDNEY_UROLOGY_LOGINNAME))
            {
                ksk.EXAM_KIDNEY_UROLOGY_LOGINNAME = changeStrValue(data.EXAM_KIDNEY_UROLOGY, raw.EXAM_KIDNEY_UROLOGY) || changeRankValue(data.EXAM_KIDNEY_UROLOGY_RANK, raw.EXAM_KIDNEY_UROLOGY_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_KIDNEY_UROLOGY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_NEURO_MENTAL_LOGINNAME))
            {
                ksk.EXAM_NEURO_MENTAL_LOGINNAME = changeStrValue(data.EXAM_NEURO_MENTAL, raw.EXAM_NEURO_MENTAL) || changeRankValue(data.EXAM_NEURO_MENTAL_RANK, raw.EXAM_NEURO_MENTAL_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_NEURO_MENTAL_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_CLINICAL_OTHER_LOGINNAME))
            {
                ksk.EXAM_CLINICAL_OTHER_LOGINNAME = changeStrValue(data.EXAM_CLINICAL_OTHER, raw.EXAM_CLINICAL_OTHER) || changeRankValue(data.EXAM_CLINICAL_OTHER_RANK, raw.EXAM_CLINICAL_OTHER_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_CLINICAL_OTHER_LOGINNAME;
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_STOMATOLOGY_LOGINNAME))
            {
                ksk.EXAM_STOMATOLOGY_LOGINNAME = changeStrValue(data.EXAM_STOMATOLOGY, raw.EXAM_STOMATOLOGY) || changeStrValue(data.EXAM_STOMATOLOGY_LOWER, raw.EXAM_STOMATOLOGY_LOWER)
                    || changeStrValue(data.EXAM_STOMATOLOGY_UPPER, raw.EXAM_STOMATOLOGY_LOWER)
                    || changeStrValue(data.EXAM_STOMATOLOGY_DISEASE, raw.EXAM_STOMATOLOGY_DISEASE)
                    || changeRankValue(data.EXAM_STOMATOLOGY_RANK, raw.EXAM_STOMATOLOGY_RANK)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_STOMATOLOGY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_EYE_LOGINNAME))
            {
                ksk.EXAM_EYE_LOGINNAME = changeStrValue(data.EXAM_EYE, raw.EXAM_EYE) || changeRankValue(data.EXAM_EYE_RANK, raw.EXAM_EYE_RANK)
                    || changeStrValue(data.EXAM_EYE_DISEASE, raw.EXAM_EYE_DISEASE)
                    || changeStrValue(data.EXAM_EYESIGHT_GLASS_LEFT, raw.EXAM_EYESIGHT_GLASS_LEFT)
                    || changeStrValue(data.EXAM_EYESIGHT_GLASS_RIGHT, raw.EXAM_EYESIGHT_GLASS_RIGHT)
                    || changeStrValue(data.EXAM_EYESIGHT_LEFT, raw.EXAM_EYESIGHT_LEFT)
                    || changeStrValue(data.EXAM_EYESIGHT_RIGHT, raw.EXAM_EYESIGHT_RIGHT)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_EYE_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_SUBCLINICAL_LOGINNAME))
            {
                ksk.EXAM_SUBCLINICAL_LOGINNAME = changeStrValue(data.RESULT_SUBCLINICAL, raw.RESULT_SUBCLINICAL) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_SUBCLINICAL_LOGINNAME;
            }
            // === Sua bug: khi o kham da bi xoa het gia tri thi phai xoa *_LOGINNAME theo,
            // KHONG giu/stamp login user hien tai. Truoc do changeStrValue coi "value -> rong" la co thay doi nen van ghi login. ===
            if (String.IsNullOrWhiteSpace(data.EXAM_CIRCULATION) && !data.EXAM_CIRCULATION_RANK.HasValue) ksk.EXAM_CIRCULATION_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_RESPIRATORY) && !data.EXAM_RESPIRATORY_RANK.HasValue) ksk.EXAM_RESPIRATORY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_DIGESTION) && !data.EXAM_DIGESTION_RANK.HasValue) ksk.EXAM_DIGESTION_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_KIDNEY_UROLOGY) && !data.EXAM_KIDNEY_UROLOGY_RANK.HasValue) ksk.EXAM_KIDNEY_UROLOGY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_NEURO_MENTAL) && !data.EXAM_NEURO_MENTAL_RANK.HasValue) ksk.EXAM_NEURO_MENTAL_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_CLINICAL_OTHER) && !data.EXAM_CLINICAL_OTHER_RANK.HasValue) ksk.EXAM_CLINICAL_OTHER_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_ENT) && !data.EXAM_ENT_RANK.HasValue && String.IsNullOrWhiteSpace(data.EXAM_ENT_DISEASE) && String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_NORMAL) && String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_WHISPER) && String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_NORMAL) && String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_WHISPER)) ksk.EXAM_ENT_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY) && !data.EXAM_STOMATOLOGY_RANK.HasValue && String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_DISEASE) && String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_LOWER) && String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_UPPER)) ksk.EXAM_STOMATOLOGY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_EYE) && !data.EXAM_EYE_RANK.HasValue && String.IsNullOrWhiteSpace(data.EXAM_EYE_DISEASE) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_LEFT) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_RIGHT) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_LEFT) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_RIGHT)) ksk.EXAM_EYE_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.RESULT_SUBCLINICAL)) ksk.EXAM_SUBCLINICAL_LOGINNAME = null;
            return ksk;
        }

        internal bool UpdateList(List<HIS_KSK_UNDER_EIGHTEEN> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskUnderEighteenCheck checker = new HisKskUnderEighteenCheck(param);
                List<HIS_KSK_UNDER_EIGHTEEN> listRaw = new List<HIS_KSK_UNDER_EIGHTEEN>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskUnderEighteenDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderEighteen_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskUnderEighteen that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskUnderEighteens.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskUnderEighteens))
            {
                if (!DAOWorker.HisKskUnderEighteenDAO.UpdateList(this.beforeUpdateHisKskUnderEighteens))
                {
                    LogSystem.Warn("Rollback du lieu HisKskUnderEighteen that bai, can kiem tra lai." + LogUtil.TraceData("HisKskUnderEighteens", this.beforeUpdateHisKskUnderEighteens));
                }
				this.beforeUpdateHisKskUnderEighteens = null;
            }
        }
    }
}
