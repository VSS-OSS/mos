using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAllergenic;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisAllergyCard.SDO.Update
{
    class HisAllergyCardUpdateSDO : BusinessBase
    {
        private AllergyCardProcessor allergyCardProcessor;
        private AllergenicProcessor allergenicProcessor;

        internal HisAllergyCardUpdateSDO()
            : base()
        {
            this.Init();
        }

        internal HisAllergyCardUpdateSDO(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.allergyCardProcessor = new AllergyCardProcessor(param);
            this.allergenicProcessor = new AllergenicProcessor(param);
        }

        internal bool Run(HisAllergyCardSDO data, ref HisAllergyCardResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_ALLERGY_CARD raw = null;
                HIS_TREATMENT treatment = null;
                List<HIS_ALLERGENIC> olds = null;
                HisAllergyCardCheck checker = new HisAllergyCardCheck(param);
                HisAllergyCardSDOCheck sdoChecker = new HisAllergyCardSDOCheck(param);
                HisTreatmentCheck treatChecker = new HisTreatmentCheck(param);
                valid = valid && sdoChecker.ValidData(data);
                valid = valid && checker.VerifyId(data.AllergyCard.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && treatChecker.VerifyId(raw.TREATMENT_ID, ref treatment);
                valid = valid && checker.AllowUpdateOrDeleteLoginname(raw, ref olds);
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    data.Allergenics.ForEach(o => o.TDL_PATIENT_ID = treatment.PATIENT_ID);

                    if (!this.allergyCardProcessor.Run(data.AllergyCard, raw))
                    {
                        throw new Exception("allergyCardProcessor. Rollback du lieu");
                    }
                    List<HIS_ALLERGENIC> updatesData = new List<HIS_ALLERGENIC>();
                    List<HIS_ALLERGENIC> insertsData = new List<HIS_ALLERGENIC>();
                    List<HIS_ALLERGENIC> deletesData = new List<HIS_ALLERGENIC>();
                    List<HIS_ALLERGENIC> beforesData = new List<HIS_ALLERGENIC>();
                    if (!this.allergenicProcessor.Run(data.AllergyCard, data.Allergenics, olds, ref updatesData, ref insertsData, ref deletesData, ref beforesData, ref sqls, ref sqlParams))
                    {
                        throw new Exception("allergenicProcessor. Rollback du lieu");
                    }

                    if (IsNotNullOrEmpty(sqls))
                    {
                        if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                        {
                            throw new Exception("sqls. Rollback du lieu");
                        }
                    }
                    
                    this.PassResult(data, ref resultData);
                    this.WriteEventLog(data, updatesData, insertsData, deletesData, beforesData, treatment);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void WriteEventLog(HisAllergyCardSDO data, List<HIS_ALLERGENIC> updatesData, List<HIS_ALLERGENIC> insertsData, List<HIS_ALLERGENIC> deletesData, List<HIS_ALLERGENIC> beforesData, HIS_TREATMENT treatment)
        {
            List<string> lstDetailLog = new List<string>();
            foreach (var item in insertsData)
            {
                string itemlog = "";
                if (item.IS_DOUBT.HasValue && item.IS_DOUBT == Constant.IS_TRUE)
                {
                    itemlog = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngNghiNgo);
                }
                else if (item.IS_SURE.HasValue && item.IS_SURE == Constant.IS_TRUE)
                {
                    itemlog = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngChacChan);
                }
                string logInsert = string.Format(LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUng), item.ALLERGENIC_NAME, itemlog, item.CLINICAL_EXPRESSION);
                lstDetailLog.Add(logInsert);
            }
            foreach (var item in deletesData)
            {
                string itemlog = "";
                if (item.IS_DOUBT.HasValue && item.IS_DOUBT == Constant.IS_TRUE)
                {
                    itemlog = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngNghiNgo);
                }
                else if (item.IS_SURE.HasValue && item.IS_SURE == Constant.IS_TRUE)
                {
                    itemlog = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngChacChan);
                }
                string log = string.Format(LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUng), item.ALLERGENIC_NAME, itemlog, item.CLINICAL_EXPRESSION);
                string logDelete = string.Format(LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietSuaTheDiUng), log, "");
                lstDetailLog.Add(logDelete);
            }

            foreach (var item in updatesData)
            {
                HIS_ALLERGENIC before = IsNotNullOrEmpty(beforesData) ? beforesData.FirstOrDefault(o => o.ID == item.ID) : null;
                string logBefore = "";
                if (before != null)
                {
                    string itemlogBefore = "";
                    if (before.IS_DOUBT.HasValue && before.IS_DOUBT == Constant.IS_TRUE)
                    {
                        itemlogBefore = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngNghiNgo);
                    }
                    else if (before.IS_SURE.HasValue && before.IS_SURE == Constant.IS_TRUE)
                    {
                        itemlogBefore = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngChacChan);
                    }
                    logBefore = string.Format(LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUng), before.ALLERGENIC_NAME, itemlogBefore, before.CLINICAL_EXPRESSION);
                }

                string itemlogUpdate = "";
                if (item.IS_DOUBT.HasValue && item.IS_DOUBT == Constant.IS_TRUE)
                {
                    itemlogUpdate = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngNghiNgo);
                }
                else if (item.IS_SURE.HasValue && item.IS_SURE == Constant.IS_TRUE)
                {
                    itemlogUpdate = LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUngChacChan);
                }
                string log = string.Format(LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietTheDiUng), item.ALLERGENIC_NAME, itemlogUpdate, item.CLINICAL_EXPRESSION);
                string logUpdate = string.Format(LogCommonUtil.GetEventLogContent(EventLog.Enum.HisAllergenic_ChiTietSuaTheDiUng), logBefore, log);
                lstDetailLog.Add(logUpdate);
            }



            string detail = IsNotNullOrEmpty(lstDetailLog) ? string.Join("", lstDetailLog) : "";
            new EventLogGenerator(EventLog.Enum.HisAllergyCard_SuaTheDiUng, data.AllergyCard.ID, detail).TreatmentCode(treatment.TREATMENT_CODE).PatientCode(treatment.TDL_PATIENT_CODE).Run();
        }

        private void PassResult(HisAllergyCardSDO data, ref HisAllergyCardResultSDO resultData)
        {
            try
            {
                resultData = new HisAllergyCardResultSDO();
                resultData.HisAllergyCard = new HisAllergyCardGet().GetViewById(data.AllergyCard.ID);
                resultData.HisAllergenics = new HisAllergenicGet().GetByAllergyCardId(data.AllergyCard.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                this.allergenicProcessor.RollbackData();
                this.allergyCardProcessor.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
