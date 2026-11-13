using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEcdsMalariaMedicine;
using MOS.MANAGER.HisEcdsTravelHistory;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Update
{
    /// <summary>
    /// Orchestrator CAP NHAT ca benh ECDS: cap nhat cha + diff Insert/Update/Delete 2 danh sach con
    /// (mau HisAllergyCardUpdateSDO).
    /// </summary>
    class HisEcdsDiseaseCaseUpdateSDO : BusinessBase
    {
        private DiseaseCaseProcessor diseaseCaseProcessor;
        private MalariaMedicineProcessor malariaMedicineProcessor;
        private TravelHistoryProcessor travelHistoryProcessor;

        internal HisEcdsDiseaseCaseUpdateSDO()
            : base()
        {
            this.Init();
        }

        internal HisEcdsDiseaseCaseUpdateSDO(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.diseaseCaseProcessor = new DiseaseCaseProcessor(param);
            this.malariaMedicineProcessor = new MalariaMedicineProcessor(param);
            this.travelHistoryProcessor = new TravelHistoryProcessor(param);
        }

        internal bool Run(HisEcdsDiseaseCaseSDO data, ref HisEcdsDiseaseCaseResultSDO resultData)
        {
            bool result = false;
            try
            {
                // Xac thuc ban ghi cha ton tai + khong bi khoa (truoc khi dong den con)
                HIS_ECDS_DISEASE_CASE raw = null;
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                if (!checker.VerifyId(data.DiseaseCase.ID, ref raw))
                {
                    throw new Exception("VerifyId cha that bai. Ket thuc nghiep vu");
                }
                if (!checker.IsUnLock(raw))
                {
                    throw new Exception("Ban ghi cha bi khoa. Ket thuc nghiep vu");
                }

                // 1) CHA: cap nhat
                if (!this.diseaseCaseProcessor.Run(data.DiseaseCase))
                {
                    throw new Exception("diseaseCaseProcessor. Rollback du lieu");
                }

                long caseId = data.DiseaseCase.ID;

                // 2) CON: diff Insert/Update/Delete theo ID
                if (!this.malariaMedicineProcessor.Run(caseId, data.MalariaMedicines))
                {
                    throw new Exception("malariaMedicineProcessor. Rollback du lieu");
                }
                if (!this.travelHistoryProcessor.Run(caseId, data.TravelHistories))
                {
                    throw new Exception("travelHistoryProcessor. Rollback du lieu");
                }

                this.PassResult(caseId, ref resultData);
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void PassResult(long caseId, ref HisEcdsDiseaseCaseResultSDO resultData)
        {
            try
            {
                resultData = new HisEcdsDiseaseCaseResultSDO();
                resultData.DiseaseCase = new HisEcdsDiseaseCaseGet(param).GetById(caseId);
                resultData.MalariaMedicines = new HisEcdsMalariaMedicineGet(param).Get(
                    new HisEcdsMalariaMedicineFilterQuery() { ECDS_DISEASE_CASE_ID = caseId });
                resultData.TravelHistories = new HisEcdsTravelHistoryGet(param).Get(
                    new HisEcdsTravelHistoryFilterQuery() { ECDS_DISEASE_CASE_ID = caseId });
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                // Nguoc thu tu da ghi
                this.travelHistoryProcessor.RollbackData();
                this.malariaMedicineProcessor.RollbackData();
                this.diseaseCaseProcessor.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
