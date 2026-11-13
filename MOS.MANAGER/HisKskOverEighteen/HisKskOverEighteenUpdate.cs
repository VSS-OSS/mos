using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskOverEighteen
{
    partial class HisKskOverEighteenUpdate : BusinessBase
    {
		private List<HIS_KSK_OVER_EIGHTEEN> beforeUpdateHisKskOverEighteens = new List<HIS_KSK_OVER_EIGHTEEN>();
		
        internal HisKskOverEighteenUpdate()
            : base()
        {

        }

        internal HisKskOverEighteenUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_KSK_OVER_EIGHTEEN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskOverEighteenCheck checker = new HisKskOverEighteenCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_KSK_OVER_EIGHTEEN raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    data = MakeData(data, raw);
					if (!DAOWorker.HisKskOverEighteenDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskOverEighteen_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskOverEighteen that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisKskOverEighteens.Add(raw);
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

        private HIS_KSK_OVER_EIGHTEEN MakeData(HIS_KSK_OVER_EIGHTEEN data, HIS_KSK_OVER_EIGHTEEN raw)
        {
            HIS_KSK_OVER_EIGHTEEN ksk = data;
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_NEUROLOGICAL_LOGINNAME))
            {
                ksk.EXAM_NEUROLOGICAL_LOGINNAME = changeStrValue(data.EXAM_NEUROLOGICAL, raw.EXAM_NEUROLOGICAL) || changeRankValue(data.EXAM_NEUROLOGICAL_RANK, raw.EXAM_NEUROLOGICAL_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_NEUROLOGICAL_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MUSCLE_BONE_LOGINNAME))
            {
                ksk.EXAM_MUSCLE_BONE_LOGINNAME = changeStrValue(data.EXAM_MUSCLE_BONE, raw.EXAM_MUSCLE_BONE) || changeRankValue(data.EXAM_MUSCLE_BONE_RANK, raw.EXAM_MUSCLE_BONE_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_MUSCLE_BONE_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_ENT_LOGINNAME))
            {
                ksk.EXAM_ENT_LOGINNAME = changeStrValue(data.EXAM_ENT, raw.EXAM_ENT)
                    || changeRankValue(data.EXAM_ENT_RANK, raw.EXAM_ENT_RANK)
                    || changeStrValue(data.EXAM_ENT_DISEASE, raw.EXAM_ENT_DISEASE)
                    || changeStrValue(data.EXAM_ENT_LEFT_NORMAL, raw.EXAM_ENT_LEFT_NORMAL)
                    || changeStrValue(data.EXAM_ENT_LEFT_WHISPER, raw.EXAM_ENT_LEFT_WHISPER)
                    || changeStrValue(data.EXAM_ENT_RIGHT_NORMAL, raw.EXAM_ENT_RIGHT_NORMAL)
                    || changeStrValue(data.EXAM_ENT_RIGHT_WHISPER, raw.EXAM_ENT_RIGHT_WHISPER)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_ENT_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_STOMATOLOGY_LOGINNAME))
            {
                ksk.EXAM_STOMATOLOGY_LOGINNAME = changeStrValue(data.EXAM_STOMATOLOGY, raw.EXAM_STOMATOLOGY)
                   || changeStrValue(data.EXAM_STOMATOLOGY_DISEASE, raw.EXAM_STOMATOLOGY_DISEASE)
                   || changeStrValue(data.EXAM_STOMATOLOGY_LOWER, raw.EXAM_STOMATOLOGY_LOWER)
                   || changeStrValue(data.EXAM_STOMATOLOGY_UPPER, raw.EXAM_STOMATOLOGY_UPPER)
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OEND_LOGINNAME))
            {
                ksk.EXAM_OEND_LOGINNAME = changeStrValue(data.EXAM_OEND, raw.EXAM_OEND) || changeRankValue(data.EXAM_OEND_RANK, raw.EXAM_OEND_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_OEND_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MENTAL_LOGINNAME))
            {
                ksk.EXAM_MENTAL_LOGINNAME = changeStrValue(data.EXAM_MENTAL, raw.EXAM_MENTAL) || changeRankValue(data.EXAM_MENTAL_RANK, raw.EXAM_MENTAL_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_MENTAL_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_DERMATOLOGY_LOGINNAME))
            {
                ksk.EXAM_DERMATOLOGY_LOGINNAME = changeStrValue(data.EXAM_DERMATOLOGY, raw.EXAM_DERMATOLOGY) || changeRankValue(data.EXAM_DERMATOLOGY_RANK, raw.EXAM_DERMATOLOGY_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_DERMATOLOGY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_SURGERY_LOGINNAME))
            {
                ksk.EXAM_SURGERY_LOGINNAME = changeStrValue(data.EXAM_SURGERY, raw.EXAM_SURGERY) || changeRankValue(data.EXAM_SURGERY_RANK, raw.EXAM_SURGERY_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_SURGERY_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OBSTETRIC_LOGINNAME))
            {
                ksk.EXAM_OBSTETRIC_LOGINNAME = changeStrValue(data.EXAM_OBSTETRIC, raw.EXAM_OBSTETRIC) || changeRankValue(data.EXAM_OBSTETRIC_RANK, raw.EXAM_OBSTETRIC_RANK) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.EXAM_OBSTETRIC_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.TEST_URINE_LOGINNAME))
            {
                ksk.TEST_URINE_LOGINNAME = changeStrValue(data.TEST_URINE_GLUCO, raw.TEST_URINE_GLUCO) || changeStrValue(data.TEST_URINE_PROTEIN, raw.TEST_URINE_PROTEIN) || changeStrValue(data.TEST_URINE_OTHER, raw.TEST_URINE_OTHER) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.TEST_URINE_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.DIIM_LOGINNAME))
            {
                ksk.DIIM_LOGINNAME = changeStrValue(data.RESULT_DIIM, raw.RESULT_DIIM) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.DIIM_LOGINNAME;
            }
            if (String.IsNullOrWhiteSpace(ksk.TEST_BLOOD))
            {
                ksk.TEST_BLOOD = changeStrValue(data.TEST_BLOOD_HC, raw.TEST_BLOOD_HC)
                    || changeStrValue(data.TEST_BLOOD_BC, raw.TEST_BLOOD_BC)
                    || changeStrValue(data.TEST_BLOOD_TC, raw.TEST_BLOOD_TC)
                    || changeStrValue(data.TEST_BLOOD_GLUCO, raw.TEST_BLOOD_GLUCO)
                    || changeStrValue(data.TEST_BLOOD_URE, raw.TEST_BLOOD_URE)
                    || changeStrValue(data.TEST_BLOOD_CREATININ, raw.TEST_BLOOD_CREATININ)
                    || changeStrValue(data.TEST_BLOOD_ASAT, raw.TEST_BLOOD_ASAT)
                    || changeStrValue(data.TEST_BLOOD_ALAT, raw.TEST_BLOOD_ALAT)
                    || changeStrValue(data.TEST_BLOOD_OTHER, raw.TEST_BLOOD_OTHER)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : raw.TEST_BLOOD;
            }
            // === Sua bug: khi o kham da bi xoa het gia tri (value + rank + sub-field deu rong) thi phai xoa *_LOGINNAME theo,
            // KHONG giu/stamp login user hien tai. Truoc do changeStrValue coi "value -> rong" la co thay doi nen van ghi login. ===
            if (String.IsNullOrWhiteSpace(data.EXAM_CIRCULATION) && !data.EXAM_CIRCULATION_RANK.HasValue) ksk.EXAM_CIRCULATION_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_RESPIRATORY) && !data.EXAM_RESPIRATORY_RANK.HasValue) ksk.EXAM_RESPIRATORY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_DIGESTION) && !data.EXAM_DIGESTION_RANK.HasValue) ksk.EXAM_DIGESTION_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_KIDNEY_UROLOGY) && !data.EXAM_KIDNEY_UROLOGY_RANK.HasValue) ksk.EXAM_KIDNEY_UROLOGY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_NEUROLOGICAL) && !data.EXAM_NEUROLOGICAL_RANK.HasValue) ksk.EXAM_NEUROLOGICAL_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_MUSCLE_BONE) && !data.EXAM_MUSCLE_BONE_RANK.HasValue) ksk.EXAM_MUSCLE_BONE_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_ENT) && !data.EXAM_ENT_RANK.HasValue && String.IsNullOrWhiteSpace(data.EXAM_ENT_DISEASE) && String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_NORMAL) && String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_WHISPER) && String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_NORMAL) && String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_WHISPER)) ksk.EXAM_ENT_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY) && !data.EXAM_STOMATOLOGY_RANK.HasValue && String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_DISEASE) && String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_LOWER) && String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_UPPER)) ksk.EXAM_STOMATOLOGY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_EYE) && !data.EXAM_EYE_RANK.HasValue && String.IsNullOrWhiteSpace(data.EXAM_EYE_DISEASE) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_LEFT) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_RIGHT) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_LEFT) && String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_RIGHT)) ksk.EXAM_EYE_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_OEND) && !data.EXAM_OEND_RANK.HasValue) ksk.EXAM_OEND_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_MENTAL) && !data.EXAM_MENTAL_RANK.HasValue) ksk.EXAM_MENTAL_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_DERMATOLOGY) && !data.EXAM_DERMATOLOGY_RANK.HasValue) ksk.EXAM_DERMATOLOGY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_SURGERY) && !data.EXAM_SURGERY_RANK.HasValue) ksk.EXAM_SURGERY_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.EXAM_OBSTETRIC) && !data.EXAM_OBSTETRIC_RANK.HasValue) ksk.EXAM_OBSTETRIC_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.TEST_URINE_GLUCO) && String.IsNullOrWhiteSpace(data.TEST_URINE_PROTEIN) && String.IsNullOrWhiteSpace(data.TEST_URINE_OTHER)) ksk.TEST_URINE_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.RESULT_DIIM)) ksk.DIIM_LOGINNAME = null;
            if (String.IsNullOrWhiteSpace(data.TEST_BLOOD_HC) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_BC) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_TC) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_GLUCO) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_URE) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_CREATININ) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_ASAT) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_ALAT) && String.IsNullOrWhiteSpace(data.TEST_BLOOD_OTHER)) ksk.TEST_BLOOD = null;
            return ksk;
        }

        internal bool UpdateList(List<HIS_KSK_OVER_EIGHTEEN> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskOverEighteenCheck checker = new HisKskOverEighteenCheck(param);
                List<HIS_KSK_OVER_EIGHTEEN> listRaw = new List<HIS_KSK_OVER_EIGHTEEN>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
					if (!DAOWorker.HisKskOverEighteenDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskOverEighteen_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisKskOverEighteen that bai." + LogUtil.TraceData("listData", listData));
                    }
					
					this.beforeUpdateHisKskOverEighteens.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisKskOverEighteens))
            {
                if (!DAOWorker.HisKskOverEighteenDAO.UpdateList(this.beforeUpdateHisKskOverEighteens))
                {
                    LogSystem.Warn("Rollback du lieu HisKskOverEighteen that bai, can kiem tra lai." + LogUtil.TraceData("HisKskOverEighteens", this.beforeUpdateHisKskOverEighteens));
                }
				this.beforeUpdateHisKskOverEighteens = null;
            }
        }
    }
}
