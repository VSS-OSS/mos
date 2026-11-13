using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskOverEighteen
{
    partial class HisKskOverEighteenCreate : BusinessBase
    {
        private List<HIS_KSK_OVER_EIGHTEEN> recentHisKskOverEighteens = new List<HIS_KSK_OVER_EIGHTEEN>();

        internal HisKskOverEighteenCreate()
            : base()
        {

        }

        internal HisKskOverEighteenCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_OVER_EIGHTEEN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskOverEighteenCheck checker = new HisKskOverEighteenCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    data = MakeData(data);
                    if (!DAOWorker.HisKskOverEighteenDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskOverEighteen_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskOverEighteen that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskOverEighteens.Add(data);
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

        private HIS_KSK_OVER_EIGHTEEN MakeData(HIS_KSK_OVER_EIGHTEEN data)
        {
            HIS_KSK_OVER_EIGHTEEN ksk = data;
            if (String.IsNullOrWhiteSpace(ksk.EXAM_CIRCULATION_LOGINNAME))
            {
                ksk.EXAM_CIRCULATION_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_CIRCULATION) || data.EXAM_CIRCULATION_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_RESPIRATORY_LOGINNAME))
            {
                ksk.EXAM_RESPIRATORY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_RESPIRATORY) || data.EXAM_RESPIRATORY_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_DIGESTION_LOGINNAME))
            {
                ksk.EXAM_DIGESTION_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_DIGESTION) || data.EXAM_DIGESTION_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_KIDNEY_UROLOGY_LOGINNAME))
            {
                ksk.EXAM_KIDNEY_UROLOGY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_KIDNEY_UROLOGY) || data.EXAM_KIDNEY_UROLOGY_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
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
                ksk.EXAM_ENT_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_ENT)
                    || data.EXAM_ENT_RANK.HasValue
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_DISEASE)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_NORMAL)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_LEFT_WHISPER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_NORMAL)
                    || !String.IsNullOrWhiteSpace(data.EXAM_ENT_RIGHT_WHISPER)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_STOMATOLOGY_LOGINNAME))
            {
                ksk.EXAM_STOMATOLOGY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY)
                   || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_DISEASE)
                   || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_LOWER)
                   || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_UPPER)
                   || data.EXAM_STOMATOLOGY_RANK.HasValue
                   ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_EYE_LOGINNAME))
            {
                ksk.EXAM_EYE_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_EYE) || data.EXAM_EYE_RANK.HasValue
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYE_DISEASE)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_LEFT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_GLASS_RIGHT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_LEFT)
                    || !String.IsNullOrWhiteSpace(data.EXAM_EYESIGHT_RIGHT)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OEND_LOGINNAME))
            {
                ksk.EXAM_OEND_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_OEND) || data.EXAM_OEND_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MENTAL_LOGINNAME))
            {
                ksk.EXAM_MENTAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MENTAL) || data.EXAM_MENTAL_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_DERMATOLOGY_LOGINNAME))
            {
                ksk.EXAM_DERMATOLOGY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_DERMATOLOGY) || data.EXAM_DERMATOLOGY_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_SURGERY_LOGINNAME))
            {
                ksk.EXAM_SURGERY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_SURGERY) || data.EXAM_SURGERY_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OBSTETRIC_LOGINNAME))
            {
                ksk.EXAM_OBSTETRIC_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_OBSTETRIC) || data.EXAM_OBSTETRIC_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.TEST_URINE_LOGINNAME))
            {
                ksk.TEST_URINE_LOGINNAME = !String.IsNullOrWhiteSpace(data.TEST_URINE_GLUCO) || !String.IsNullOrWhiteSpace(data.TEST_URINE_PROTEIN) || !String.IsNullOrWhiteSpace(data.TEST_URINE_OTHER) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.DIIM_LOGINNAME))
            {
                ksk.DIIM_LOGINNAME = !String.IsNullOrWhiteSpace(data.RESULT_DIIM) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.TEST_BLOOD))
            {
                ksk.TEST_BLOOD = !String.IsNullOrWhiteSpace(data.TEST_BLOOD_HC)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_BC)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_TC)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_GLUCO)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_URE)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_CREATININ)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_ASAT)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_ALAT)
                    || !String.IsNullOrWhiteSpace(data.TEST_BLOOD_OTHER)
                    ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            return ksk;
        }

        internal bool CreateList(List<HIS_KSK_OVER_EIGHTEEN> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskOverEighteenCheck checker = new HisKskOverEighteenCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskOverEighteenDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskOverEighteen_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskOverEighteen that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskOverEighteens.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskOverEighteens))
            {
                if (!DAOWorker.HisKskOverEighteenDAO.TruncateList(this.recentHisKskOverEighteens))
                {
                    LogSystem.Warn("Rollback du lieu HisKskOverEighteen that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskOverEighteens", this.recentHisKskOverEighteens));
                }
                this.recentHisKskOverEighteens = null;
            }
        }
    }
}
