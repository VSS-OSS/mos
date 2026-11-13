using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskUnderEighteen
{
    partial class HisKskUnderEighteenCreate : BusinessBase
    {
		private List<HIS_KSK_UNDER_EIGHTEEN> recentHisKskUnderEighteens = new List<HIS_KSK_UNDER_EIGHTEEN>();
		
        internal HisKskUnderEighteenCreate()
            : base()
        {

        }

        internal HisKskUnderEighteenCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_UNDER_EIGHTEEN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskUnderEighteenCheck checker = new HisKskUnderEighteenCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    data = this.MakeData(data);
					if (!DAOWorker.HisKskUnderEighteenDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderEighteen_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskUnderEighteen that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskUnderEighteens.Add(data);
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

        private HIS_KSK_UNDER_EIGHTEEN MakeData(HIS_KSK_UNDER_EIGHTEEN data)
        {
            HIS_KSK_UNDER_EIGHTEEN ksk = data;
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_NEURO_MENTAL_LOGINNAME))
            {
                ksk.EXAM_NEURO_MENTAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_NEURO_MENTAL) || data.EXAM_NEURO_MENTAL_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_CLINICAL_OTHER_LOGINNAME))
            {
                ksk.EXAM_CLINICAL_OTHER_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_CLINICAL_OTHER) || data.EXAM_CLINICAL_OTHER_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_STOMATOLOGY_LOGINNAME))
            {
                ksk.EXAM_STOMATOLOGY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY) || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_LOWER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_UPPER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_DISEASE)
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_SUBCLINICAL_LOGINNAME))
            {
                ksk.EXAM_SUBCLINICAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.RESULT_SUBCLINICAL) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MENTAL_LOGINNAME))
            {
                ksk.EXAM_MENTAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MENTAL) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_NEUROLOGICAL_LOGINNAME))
            {
                ksk.EXAM_NEUROLOGICAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_NEUROLOGICAL) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            return ksk;
        }
		
		internal bool CreateList(List<HIS_KSK_UNDER_EIGHTEEN> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskUnderEighteenCheck checker = new HisKskUnderEighteenCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskUnderEighteenDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskUnderEighteen_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskUnderEighteen that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskUnderEighteens.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskUnderEighteens))
            {
                if (!DAOWorker.HisKskUnderEighteenDAO.TruncateList(this.recentHisKskUnderEighteens))
                {
                    LogSystem.Warn("Rollback du lieu HisKskUnderEighteen that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskUnderEighteens", this.recentHisKskUnderEighteens));
                }
				this.recentHisKskUnderEighteens = null;
            }
        }
    }
}
