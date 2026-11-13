using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskGeneral
{
    partial class HisKskGeneralCreate : BusinessBase
    {
		private List<HIS_KSK_GENERAL> recentHisKskGenerals = new List<HIS_KSK_GENERAL>();
		
        internal HisKskGeneralCreate()
            : base()
        {

        }

        internal HisKskGeneralCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_GENERAL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskGeneralCheck checker = new HisKskGeneralCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    data = MakeData(data);
					if (!DAOWorker.HisKskGeneralDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskGeneral_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskGeneral that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskGenerals.Add(data);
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

        private HIS_KSK_GENERAL MakeData(HIS_KSK_GENERAL data)
        {
            HIS_KSK_GENERAL ksk = data;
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
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MENTAL_LOGINNAME))
            {
                ksk.EXAM_MENTAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MENTAL) || data.EXAM_MENTAL_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_MUSCLE_BONE_LOGINNAME))
            {
                ksk.EXAM_MUSCLE_BONE_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_MUSCLE_BONE) || data.EXAM_MUSCLE_BONE_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            if (String.IsNullOrWhiteSpace(ksk.EXAM_OEND_LOGINNAME))
            {
                ksk.EXAM_OEND_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_OEND) || data.EXAM_OEND_RANK.HasValue ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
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
                ksk.EXAM_STOMATOLOGY_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_DISEASE) || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_LOWER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY_UPPER)
                    || !String.IsNullOrWhiteSpace(data.EXAM_STOMATOLOGY)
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
                ksk.EXAM_SUBCLINICAL_LOGINNAME = !String.IsNullOrWhiteSpace(data.RESULT_SUBCLINICAL) || !String.IsNullOrWhiteSpace(data.NOTE_SUBCLINICAL) ? Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName() : null;
            }
            return ksk;
        }
		
		internal bool CreateList(List<HIS_KSK_GENERAL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskGeneralCheck checker = new HisKskGeneralCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskGeneralDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskGeneral_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskGeneral that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskGenerals.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskGenerals))
            {
                if (!DAOWorker.HisKskGeneralDAO.TruncateList(this.recentHisKskGenerals))
                {
                    LogSystem.Warn("Rollback du lieu HisKskGeneral that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskGenerals", this.recentHisKskGenerals));
                }
				this.recentHisKskGenerals = null;
            }
        }
    }
}
