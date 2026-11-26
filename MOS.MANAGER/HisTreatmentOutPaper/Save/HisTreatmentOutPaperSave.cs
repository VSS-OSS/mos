using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisTreatmentOutPaper.Save
{
    /// <summary>
    /// Create or update the separate discharge paper of a treatment.
    /// Writes only HIS_TREATMENT_OUT_PAPER: never touches HIS_TREATMENT / HIS_TREATMENT_EXT,
    /// never calls Finish and never re-exports XML.
    /// </summary>
    class HisTreatmentOutPaperSave : BusinessBase
    {
        private HisTreatmentOutPaperCreate hisTreatmentOutPaperCreate;
        private HisTreatmentOutPaperUpdate hisTreatmentOutPaperUpdate;

        internal HisTreatmentOutPaperSave()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentOutPaperSave(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTreatmentOutPaperCreate = new HisTreatmentOutPaperCreate(param);
            this.hisTreatmentOutPaperUpdate = new HisTreatmentOutPaperUpdate(param);
        }

        internal bool Run(HisTreatmentOutPaperSDO data, ref HIS_TREATMENT_OUT_PAPER resultData)
        {
            bool result = false;
            try
            {
                HIS_TREATMENT treatment = null;
                HisTreatmentOutPaperSaveCheck checker = new HisTreatmentOutPaperSaveCheck(param);
                if (!checker.IsValid(data, ref treatment))
                {
                    return false;
                }

                HIS_TREATMENT_OUT_PAPER before = null;
                HIS_TREATMENT_OUT_PAPER paper = new HisTreatmentOutPaperGet().GetByTreatmentId(data.TreatmentId);
                if (paper == null)
                {
                    paper = new HIS_TREATMENT_OUT_PAPER();
                    paper.TREATMENT_ID = data.TreatmentId;
                    this.SetContent(paper, data);
                    if (!this.hisTreatmentOutPaperCreate.Create(paper))
                    {
                        throw new Exception("Tao HIS_TREATMENT_OUT_PAPER that bai. Ket thuc nghiep vu");
                    }
                }
                else
                {
                    Mapper.CreateMap<HIS_TREATMENT_OUT_PAPER, HIS_TREATMENT_OUT_PAPER>();
                    before = Mapper.Map<HIS_TREATMENT_OUT_PAPER>(paper);
                    // Only the discharge paper fields are taken from the client; the rest stays as read from DB.
                    this.SetContent(paper, data);
                    if (!this.hisTreatmentOutPaperUpdate.Update(paper))
                    {
                        throw new Exception("Cap nhat HIS_TREATMENT_OUT_PAPER that bai. Ket thuc nghiep vu");
                    }
                }

                HisTreatmentOutPaperLog.Run(treatment, before, paper);
                resultData = paper;
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.Rollback();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void SetContent(HIS_TREATMENT_OUT_PAPER paper, HisTreatmentOutPaperSDO data)
        {
            paper.TREATMENT_METHOD = data.TreatmentMethod;
            paper.ADVISE = data.Advise;
            paper.SURGERY = data.Surgery;
            paper.CLINICAL_NOTE = data.ClinicalNote;
            paper.SUBCLINICAL_RESULT = data.SubclinicalResult;
        }

        private void Rollback()
        {
            try
            {
                this.hisTreatmentOutPaperUpdate.RollbackData();
                this.hisTreatmentOutPaperCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
