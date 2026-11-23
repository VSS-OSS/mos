using AutoMapper;
using Inventec.Common.ObjectChecker;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisMediContractMety;
using MOS.MANAGER.HisSaleProfitCfg;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using MOS.LibraryEventLog;

namespace MOS.MANAGER.HisMedicalContract.UpdateSdo
{
    class MedicineProcessor : BusinessBase
    {

        private HisMediContractMetyCreate mediContractMetyCreate;
        private HisMediContractMetyUpdate mediContractMetyUpdate;

        internal MedicineProcessor(CommonParam param)
            : base(param)
        {
            this.mediContractMetyCreate = new HisMediContractMetyCreate(param);
            this.mediContractMetyUpdate = new HisMediContractMetyUpdate(param);
        }

        internal bool Run(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMetySDO> medicineSdos, List<HIS_MEDICINE_TYPE> medicineTypes, List<HIS_MEDICINE> existMedicines, List<HIS_MEDI_CONTRACT_METY> lstOld, ref List<string> sqls, ref Dictionary<string, object> sqlParams, ref List<string> changePriceLogs, ref List<HIS_SALE_PROFIT_CFG> saleProfitCfgs)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(medicineSdos) || IsNotNullOrEmpty(lstOld))
                {
                    List<HIS_MEDI_CONTRACT_METY> inserts = new List<HIS_MEDI_CONTRACT_METY>();
                    List<HIS_MEDI_CONTRACT_METY> updates = new List<HIS_MEDI_CONTRACT_METY>();
                    List<HIS_MEDI_CONTRACT_METY> befores = new List<HIS_MEDI_CONTRACT_METY>();
                    List<HIS_MEDI_CONTRACT_METY> deletes = new List<HIS_MEDI_CONTRACT_METY>();
                    MakeMediContractMety(contract, medicineSdos, lstOld, medicineTypes, existMedicines, ref inserts, ref updates, ref deletes, ref befores, ref sqls, sqlParams, ref changePriceLogs, ref saleProfitCfgs);
                    if (IsNotNullOrEmpty(updates) && !mediContractMetyUpdate.UpdateList(updates, befores))
                    {
                        throw new Exception("mediContractMetyUpdate. Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(inserts) && !mediContractMetyCreate.CreateList(inserts))
                    {
                        throw new Exception("mediContractMetyCreate. Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(deletes))
                    {
                        sqls.Add(DAOWorker.SqlDAO.AddInClause(deletes.Select((HIS_MEDI_CONTRACT_METY s) => s.ID).ToList(), "DELETE HIS_MEDI_CONTRACT_METY WHERE %IN_CLAUSE% ", "ID"));
                    }
                }
                flag = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                flag = false;
                base.param.HasException = true;
            }
            return flag;
        }


        private void MakeMediContractMety(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMetySDO> medicineSdos, List<HIS_MEDI_CONTRACT_METY> lstOld, List<HIS_MEDICINE_TYPE> medicineTypes, List<HIS_MEDICINE> existMedicines, ref List<HIS_MEDI_CONTRACT_METY> inserts, ref List<HIS_MEDI_CONTRACT_METY> updates, ref List<HIS_MEDI_CONTRACT_METY> deletes, ref List<HIS_MEDI_CONTRACT_METY> befores, ref List<string> sqls, Dictionary<string, object> sqlParams, ref List<string> changePriceLogs, ref List<HIS_SALE_PROFIT_CFG> saleProfits)
        {
            List<HIS_MEDI_CONTRACT_METY> lstNotDelete = new List<HIS_MEDI_CONTRACT_METY>();
            Mapper.CreateMap<HIS_MEDI_CONTRACT_METY, HIS_MEDI_CONTRACT_METY>();
            List<HIS_MEDICINE> list = existMedicines?.Where((HIS_MEDICINE o) => o.IS_SALE_EQUAL_IMP_PRICE != 1).ToList();
            if (IsNotNullOrEmpty(medicineSdos))
            {
                string eventLogContent = LogCommonUtil.GetEventLogContent(EventLog.Enum.SoLo);
                string eventLogContent2 = LogCommonUtil.GetEventLogContent(EventLog.Enum.Gia);
                string eventLogContent3 = LogCommonUtil.GetEventLogContent(EventLog.Enum.LoiNhuan);
                foreach (HisMediContractMetySDO sdo in medicineSdos)
                {
                    HIS_MEDICINE_TYPE hIS_MEDICINE_TYPE = medicineTypes.FirstOrDefault((HIS_MEDICINE_TYPE o) => o.ID == sdo.MedicineTypeId);
                    HIS_MEDI_CONTRACT_METY exists = lstOld?.FirstOrDefault(delegate(HIS_MEDI_CONTRACT_METY o)
                    {
                        int result;
                        if (o.MEDICINE_TYPE_ID == sdo.MedicineTypeId && o.BID_GROUP_CODE == sdo.BidGroupCode && o.BID_NUMBER == sdo.BidNumber)
                        {
                            decimal? cONTRACT_PRICE = o.CONTRACT_PRICE;
                            decimal contractPrice = sdo.ContractPrice;
                            if ((cONTRACT_PRICE.GetValueOrDefault() == contractPrice) & cONTRACT_PRICE.HasValue)
                            {
                                result = ((o.BID_MEDICINE_TYPE_ID == sdo.BidMedicineTypeId) ? 1 : 0);
                                goto IL_00aa;
                            }
                        }
                        result = 0;
                        goto IL_00aa;
                        IL_00aa:
                        return (byte)result != 0;
                    });
                    if (exists != null)
                    {
                        lstNotDelete.Add(exists);
                        HIS_MEDI_CONTRACT_METY hIS_MEDI_CONTRACT_METY = Mapper.Map<HIS_MEDI_CONTRACT_METY>(exists);
                        exists.AMOUNT = sdo.Amount;
                        exists.BID_MEDICINE_TYPE_ID = sdo.BidMedicineTypeId;
                        exists.CONCENTRA = sdo.Concentra;
                        exists.DAY_LIFESPAN = sdo.DayLifespan;
                        exists.EXPIRED_DATE = sdo.ExpiredDate;
                        exists.IMP_PRICE = sdo.ImpPrice;
                        exists.IMP_VAT_RATIO = sdo.ImpVatRatio;
                        exists.INTERNAL_PRICE = hIS_MEDICINE_TYPE.INTERNAL_PRICE;
                        exists.MANUFACTURER_ID = sdo.ManufacturerId;
                        exists.MEDICINE_TYPE_ID = sdo.MedicineTypeId;
                        exists.MEDICAL_CONTRACT_ID = contract.ID;
                        exists.MONTH_LIFESPAN = sdo.MonthLifespan;
                        exists.NATIONAL_NAME = sdo.NationalName;
                        exists.HOUR_LIFESPAN = sdo.HourLifespan;
                        exists.CONTRACT_PRICE = sdo.ContractPrice;
                        exists.MEDICINE_REGISTER_NUMBER = sdo.MedicineRegisterNumber;
                        exists.IMP_EXPIRED_DATE = sdo.ImpExpiredDate;
                        exists.NOTE = sdo.Note;
                        exists.DISCOUNT_FROM_DATE = sdo.DiscountFromDate;
                        exists.DISCOUNT_TO_DATE = sdo.DiscountToDate;
                        if (!ValueChecker.IsPrimitiveDiff(hIS_MEDI_CONTRACT_METY, exists))
                        {
                            continue;
                        }
                        updates.Add(exists);
                        befores.Add(hIS_MEDI_CONTRACT_METY);
                        decimal num = exists.AMOUNT - hIS_MEDI_CONTRACT_METY.AMOUNT;
                        if (num != 0m && sdo.BidMedicineTypeId.HasValue)
                        {
                            sqls.Add("UPDATE HIS_BID_MEDICINE_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)+ " + SqlValue(sqlParams, num) + ") WHERE ID = " + SqlValue(sqlParams, sdo.BidMedicineTypeId.Value));
                        }
                        if (exists.CONTRACT_PRICE == hIS_MEDI_CONTRACT_METY.CONTRACT_PRICE || !IsNotNullOrEmpty(list) || !exists.CONTRACT_PRICE.HasValue)
                        {
                            continue;
                        }
                        List<HIS_MEDICINE> list2 = list.Where((HIS_MEDICINE o) => o.MEDICINE_TYPE_ID == exists.MEDICINE_TYPE_ID).ToList();
                        if (saleProfits == null)
                        {
                            HisSaleProfitCfgFilterQuery hisSaleProfitCfgFilterQuery = new HisSaleProfitCfgFilterQuery();
                            hisSaleProfitCfgFilterQuery.IS_ACTIVE = 1;
                            saleProfits = new HisSaleProfitCfgGet().Get(hisSaleProfitCfgFilterQuery);
                        }
                        if (!IsNotNullOrEmpty(list2))
                        {
                            continue;
                        }
                        foreach (HIS_MEDICINE item3 in list2)
                        {
                            decimal num2 = (item3.PROFIT_RATIO.HasValue ? item3.PROFIT_RATIO.Value : 0m);
                            decimal profitRatio = HisSaleProfitRatioUtil.GetProfitRatio(exists.CONTRACT_PRICE.Value, hIS_MEDICINE_TYPE.TDL_SERVICE_UNIT_ID, saleProfits, isMedicine: true);
                            string text = ((item3.PACKAGE_NUMBER != null) ? item3.PACKAGE_NUMBER : "");
                            string item = "UPDATE HIS_MEDICINE_PATY MP SET EXP_PRICE = " + SqlValue(sqlParams, exists.CONTRACT_PRICE.Value) + " * (1 + " + SqlValue(sqlParams, profitRatio) + ") / (1 + EXP_VAT_RATIO) WHERE MEDICINE_ID = " + SqlValue(sqlParams, item3.ID);
                            sqls.Add(item);
                            string text2 = "";
                            if (num2 != profitRatio)
                            {
                                string item2 = "UPDATE HIS_MEDICINE M SET PROFIT_RATIO = " + SqlValue(sqlParams, profitRatio) + " WHERE ID = " + SqlValue(sqlParams, item3.ID);
                                sqls.Add(item2);
                                text2 = $"{hIS_MEDICINE_TYPE.MEDICINE_TYPE_CODE} - {hIS_MEDICINE_TYPE.MEDICINE_TYPE_NAME} ({eventLogContent}: {text}): {eventLogContent2}: {hIS_MEDI_CONTRACT_METY.CONTRACT_PRICE.Value} --> {exists.CONTRACT_PRICE.Value}, {eventLogContent3}: {num2 * 100m} --> {profitRatio * 100m}";
                            }
                            else
                            {
                                text2 = $"{hIS_MEDICINE_TYPE.MEDICINE_TYPE_CODE} - {hIS_MEDICINE_TYPE.MEDICINE_TYPE_NAME} ({eventLogContent}: {text}): {eventLogContent2}: {hIS_MEDI_CONTRACT_METY.CONTRACT_PRICE.Value} --> {exists.CONTRACT_PRICE.Value}";
                            }
                            changePriceLogs.Add(text2);
                        }
                    }
                    else
                    {
                        HIS_MEDI_CONTRACT_METY hIS_MEDI_CONTRACT_METY2 = new HIS_MEDI_CONTRACT_METY();
                        hIS_MEDI_CONTRACT_METY2.AMOUNT = sdo.Amount;
                        hIS_MEDI_CONTRACT_METY2.BID_MEDICINE_TYPE_ID = sdo.BidMedicineTypeId;
                        hIS_MEDI_CONTRACT_METY2.CONCENTRA = sdo.Concentra;
                        hIS_MEDI_CONTRACT_METY2.DAY_LIFESPAN = sdo.DayLifespan;
                        hIS_MEDI_CONTRACT_METY2.EXPIRED_DATE = sdo.ExpiredDate;
                        hIS_MEDI_CONTRACT_METY2.IMP_EXPIRED_DATE = sdo.ImpExpiredDate;
                        hIS_MEDI_CONTRACT_METY2.IMP_PRICE = sdo.ImpPrice;
                        hIS_MEDI_CONTRACT_METY2.IMP_VAT_RATIO = sdo.ImpVatRatio;
                        hIS_MEDI_CONTRACT_METY2.INTERNAL_PRICE = hIS_MEDICINE_TYPE.INTERNAL_PRICE;
                        hIS_MEDI_CONTRACT_METY2.MANUFACTURER_ID = sdo.ManufacturerId;
                        hIS_MEDI_CONTRACT_METY2.MEDICINE_TYPE_ID = sdo.MedicineTypeId;
                        hIS_MEDI_CONTRACT_METY2.MEDICAL_CONTRACT_ID = contract.ID;
                        hIS_MEDI_CONTRACT_METY2.MONTH_LIFESPAN = sdo.MonthLifespan;
                        hIS_MEDI_CONTRACT_METY2.NATIONAL_NAME = sdo.NationalName;
                        hIS_MEDI_CONTRACT_METY2.HOUR_LIFESPAN = sdo.HourLifespan;
                        hIS_MEDI_CONTRACT_METY2.CONTRACT_PRICE = sdo.ContractPrice;
                        hIS_MEDI_CONTRACT_METY2.MEDICINE_REGISTER_NUMBER = sdo.MedicineRegisterNumber;
                        hIS_MEDI_CONTRACT_METY2.NOTE = sdo.Note;
                        hIS_MEDI_CONTRACT_METY2.BID_NUMBER = sdo.BidNumber;
                        hIS_MEDI_CONTRACT_METY2.BID_GROUP_CODE = sdo.BidGroupCode;
                        hIS_MEDI_CONTRACT_METY2.DISCOUNT_FROM_DATE = sdo.DiscountFromDate;
                        hIS_MEDI_CONTRACT_METY2.DISCOUNT_TO_DATE = sdo.DiscountToDate;
                        inserts.Add(hIS_MEDI_CONTRACT_METY2);
                        if (sdo.BidMedicineTypeId.HasValue)
                        {
                            sqls.Add("UPDATE HIS_BID_MEDICINE_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)+ " + SqlValue(sqlParams, sdo.Amount) + ") WHERE ID = " + SqlValue(sqlParams, sdo.BidMedicineTypeId.Value));
                        }
                    }
                }
            }
            if (!IsNotNullOrEmpty(lstOld))
            {
                return;
            }
            deletes = lstOld.Where((HIS_MEDI_CONTRACT_METY o) => !lstNotDelete.Any((HIS_MEDI_CONTRACT_METY a) => a.ID == o.ID)).ToList();
            foreach (HIS_MEDI_CONTRACT_METY delete in deletes)
            {
                if (delete.BID_MEDICINE_TYPE_ID.HasValue)
                {
                    sqls.Add("UPDATE HIS_BID_MEDICINE_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)- " + SqlValue(sqlParams, delete.AMOUNT) + ") WHERE ID = " + SqlValue(sqlParams, delete.BID_MEDICINE_TYPE_ID.Value));
                }
            }
        }

        internal void Rollback()
        {
            try
            {
                this.mediContractMetyCreate.RollbackData();
                this.mediContractMetyUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static string SqlValue(Dictionary<string, object> sqlParams, object value)
        {
            return ":" + SqlBind.AddP(sqlParams, value);
        }

    }
}
