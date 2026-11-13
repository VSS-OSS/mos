using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEcdsMalariaMedicine;
using MOS.MANAGER.HisEcdsTravelHistory;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Create
{
    /// <summary>
    /// Orchestrator TAO MOI ca benh ECDS: cha + 2 danh sach con (mau HisAllergyCardCreateSDO).
    /// </summary>
    class HisEcdsDiseaseCaseCreateSDO : BusinessBase
    {
        private DiseaseCaseProcessor diseaseCaseProcessor;
        private MalariaMedicineProcessor malariaMedicineProcessor;
        private TravelHistoryProcessor travelHistoryProcessor;

        internal HisEcdsDiseaseCaseCreateSDO()
            : base()
        {
            this.Init();
        }

        internal HisEcdsDiseaseCaseCreateSDO(CommonParam param)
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
                // 1) CHA: tao moi -> co ID sau khi tao
                if (!this.diseaseCaseProcessor.Run(data.DiseaseCase))
                {
                    throw new Exception("diseaseCaseProcessor. Rollback du lieu");
                }

                long caseId = data.DiseaseCase.ID;

                // 2) CON: gan FK = caseId roi tao moi hang loat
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

        /// <summary>Doc lai du lieu vua luu de tra ve.</summary>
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
