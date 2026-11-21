using AutoMapper;
using Inventec.Common.ObjectChecker;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisMediContractMaty;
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
    class MaterialProcessor : BusinessBase
    {

        private HisMediContractMatyCreate mediContractMatyCreate;
        private HisMediContractMatyUpdate mediContractMatyUpdate;

        internal MaterialProcessor(CommonParam param)
            : base(param)
        {
            this.mediContractMatyCreate = new HisMediContractMatyCreate(param);
            this.mediContractMatyUpdate = new HisMediContractMatyUpdate(param);
        }

        internal bool Run(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMatySDO> materialSdos, List<HIS_MATERIAL_TYPE> materialTypes, List<HIS_MATERIAL> existMaterials, List<HIS_MEDI_CONTRACT_MATY> lstOld, ref List<string> sqls, ref Dictionary<string, object> sqlParams, ref List<string> changePriceLogs, ref List<HIS_SALE_PROFIT_CFG> saleProfitCfgs)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(materialSdos) || IsNotNullOrEmpty(lstOld))
                {
                    List<HIS_MEDI_CONTRACT_MATY> inserts = new List<HIS_MEDI_CONTRACT_MATY>();
                    List<HIS_MEDI_CONTRACT_MATY> updates = new List<HIS_MEDI_CONTRACT_MATY>();
                    List<HIS_MEDI_CONTRACT_MATY> befores = new List<HIS_MEDI_CONTRACT_MATY>();
                    List<HIS_MEDI_CONTRACT_MATY> deletes = new List<HIS_MEDI_CONTRACT_MATY>();
                    MakeMediContractMaty(contract, materialSdos, lstOld, materialTypes, existMaterials, ref inserts, ref updates, ref deletes, ref befores, ref sqls, sqlParams, ref changePriceLogs, ref saleProfitCfgs);
                    if (IsNotNullOrEmpty(updates) && !mediContractMatyUpdate.UpdateList(updates, befores))
                    {
                        throw new Exception("mediContractMatyUpdate. Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(inserts) && !mediContractMatyCreate.CreateList(inserts))
                    {
                        throw new Exception("mediContractMatyCreate. Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(deletes))
                    {
                        sqls.Add(DAOWorker.SqlDAO.AddInClause(deletes.Select((HIS_MEDI_CONTRACT_MATY s) => s.ID).ToList(), "DELETE HIS_MEDI_CONTRACT_MATY WHERE %IN_CLAUSE% ", "ID"));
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


        private void MakeMediContractMaty(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMatySDO> materialSdos, List<HIS_MEDI_CONTRACT_MATY> lstOld, List<HIS_MATERIAL_TYPE> materialTypes, List<HIS_MATERIAL> existMaterials, ref List<HIS_MEDI_CONTRACT_MATY> inserts, ref List<HIS_MEDI_CONTRACT_MATY> updates, ref List<HIS_MEDI_CONTRACT_MATY> deletes, ref List<HIS_MEDI_CONTRACT_MATY> befores, ref List<string> sqls, Dictionary<string, object> sqlParams, ref List<string> changePriceLogs, ref List<HIS_SALE_PROFIT_CFG> saleProfits)
        {
            List<HIS_MEDI_CONTRACT_MATY> lstNotDelete = new List<HIS_MEDI_CONTRACT_MATY>();
            Mapper.CreateMap<HIS_MEDI_CONTRACT_MATY, HIS_MEDI_CONTRACT_MATY>();
            List<HIS_MATERIAL> list = existMaterials?.Where((HIS_MATERIAL o) => o.IS_SALE_EQUAL_IMP_PRICE != 1).ToList();
            if (IsNotNullOrEmpty(materialSdos))
            {
                string eventLogContent = LogCommonUtil.GetEventLogContent(EventLog.Enum.SoLo);
                string eventLogContent2 = LogCommonUtil.GetEventLogContent(EventLog.Enum.Gia);
                string eventLogContent3 = LogCommonUtil.GetEventLogContent(EventLog.Enum.LoiNhuan);
                foreach (HisMediContractMatySDO sdo in materialSdos)
                {
                    HIS_MATERIAL_TYPE hIS_MATERIAL_TYPE = materialTypes.FirstOrDefault((HIS_MATERIAL_TYPE o) => o.ID == sdo.MaterialTypeId);
                    HIS_MEDI_CONTRACT_MATY exists = lstOld?.FirstOrDefault(delegate(HIS_MEDI_CONTRACT_MATY o)
                    {
                        int result;
                        if (o.MATERIAL_TYPE_ID == sdo.MaterialTypeId && o.BID_GROUP_CODE == sdo.BidGroupCode && o.BID_NUMBER == sdo.BidNumber)
                        {
                            decimal? cONTRACT_PRICE = o.CONTRACT_PRICE;
                            decimal contractPrice = sdo.ContractPrice;
                            if ((cONTRACT_PRICE.GetValueOrDefault() == contractPrice) & cONTRACT_PRICE.HasValue)
                            {
                                result = ((o.BID_MATERIAL_TYPE_ID == sdo.BidMaterialTypeId) ? 1 : 0);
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
                        HIS_MEDI_CONTRACT_MATY hIS_MEDI_CONTRACT_MATY = Mapper.Map<HIS_MEDI_CONTRACT_MATY>(exists);
                        exists.AMOUNT = sdo.Amount;
                        exists.BID_MATERIAL_TYPE_ID = sdo.BidMaterialTypeId;
                        exists.CONCENTRA = sdo.Concentra;
                        exists.DAY_LIFESPAN = sdo.DayLifespan;
                        exists.EXPIRED_DATE = sdo.ExpiredDate;
                        exists.IMP_PRICE = sdo.ImpPrice;
                        exists.IMP_VAT_RATIO = sdo.ImpVatRatio;
                        exists.INTERNAL_PRICE = hIS_MATERIAL_TYPE.INTERNAL_PRICE;
                        exists.MANUFACTURER_ID = sdo.ManufacturerId;
                        exists.MATERIAL_TYPE_ID = sdo.MaterialTypeId;
                        exists.MEDICAL_CONTRACT_ID = contract.ID;
                        exists.MONTH_LIFESPAN = sdo.MonthLifespan;
                        exists.NATIONAL_NAME = sdo.NationalName;
                        exists.HOUR_LIFESPAN = sdo.HourLifespan;
                        exists.CONTRACT_PRICE = sdo.ContractPrice;
                        exists.IMP_EXPIRED_DATE = sdo.ImpExpiredDate;
                        exists.NOTE = sdo.Note;
                        exists.DISCOUNT_FROM_DATE = sdo.DiscountFromDate;
                        exists.DISCOUNT_TO_DATE = sdo.DiscountToDate;
                        if (!ValueChecker.IsPrimitiveDiff(hIS_MEDI_CONTRACT_MATY, exists))
                        {
                            continue;
                        }
                        updates.Add(exists);
                        befores.Add(hIS_MEDI_CONTRACT_MATY);
                        decimal num = exists.AMOUNT - hIS_MEDI_CONTRACT_MATY.AMOUNT;
                        if (num != 0m && sdo.BidMaterialTypeId.HasValue)
                        {
                            sqls.Add("UPDATE HIS_BID_MATERIAL_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)+ " + SqlValue(sqlParams, num) + ") WHERE ID = " + SqlValue(sqlParams, sdo.BidMaterialTypeId.Value));
                        }
                        if (exists.CONTRACT_PRICE == hIS_MEDI_CONTRACT_MATY.CONTRACT_PRICE || !IsNotNullOrEmpty(list) || !exists.CONTRACT_PRICE.HasValue)
                        {
                            continue;
                        }
                        List<HIS_MATERIAL> list2 = list.Where((HIS_MATERIAL o) => o.MATERIAL_TYPE_ID == exists.MATERIAL_TYPE_ID).ToList();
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
                        foreach (HIS_MATERIAL item3 in list2)
                        {
                            decimal num2 = (item3.PROFIT_RATIO.HasValue ? item3.PROFIT_RATIO.Value : 0m);
                            decimal profitRatio = HisSaleProfitRatioUtil.GetProfitRatio(exists.CONTRACT_PRICE.Value, hIS_MATERIAL_TYPE.TDL_SERVICE_UNIT_ID, saleProfits, isMedicine: true);
                            string text = ((item3.PACKAGE_NUMBER != null) ? item3.PACKAGE_NUMBER : "");
                            string item = "UPDATE HIS_MATERIAL_PATY MP SET EXP_PRICE = " + SqlValue(sqlParams, exists.CONTRACT_PRICE.Value) + " * (1 + " + SqlValue(sqlParams, profitRatio) + ") / (1 + EXP_VAT_RATIO) WHERE MATERIAL_ID = " + SqlValue(sqlParams, item3.ID);
                            sqls.Add(item);
                            string text2 = "";
                            if (num2 != profitRatio)
                            {
                                string item2 = "UPDATE HIS_MATERIAL M SET PROFIT_RATIO = " + SqlValue(sqlParams, profitRatio) + " WHERE ID = " + SqlValue(sqlParams, item3.ID);
                                sqls.Add(item2);
                                text2 = $"{hIS_MATERIAL_TYPE.MATERIAL_TYPE_CODE} - {hIS_MATERIAL_TYPE.MATERIAL_TYPE_NAME} ({eventLogContent}: {text}): {eventLogContent2}: {hIS_MEDI_CONTRACT_MATY.CONTRACT_PRICE.Value} --> {exists.CONTRACT_PRICE.Value}, {eventLogContent3}: {num2 * 100m} --> {profitRatio * 100m}";
                            }
                            else
                            {
                                text2 = $"{hIS_MATERIAL_TYPE.MATERIAL_TYPE_CODE} - {hIS_MATERIAL_TYPE.MATERIAL_TYPE_NAME} ({eventLogContent}: {text}): {eventLogContent2}: {hIS_MEDI_CONTRACT_MATY.CONTRACT_PRICE.Value} --> {exists.CONTRACT_PRICE.Value}";
                            }
                            changePriceLogs.Add(text2);
                        }
                    }
                    else
                    {
                        HIS_MEDI_CONTRACT_MATY hIS_MEDI_CONTRACT_MATY2 = new HIS_MEDI_CONTRACT_MATY();
                        hIS_MEDI_CONTRACT_MATY2.AMOUNT = sdo.Amount;
                        hIS_MEDI_CONTRACT_MATY2.BID_MATERIAL_TYPE_ID = sdo.BidMaterialTypeId;
                        hIS_MEDI_CONTRACT_MATY2.CONCENTRA = sdo.Concentra;
                        hIS_MEDI_CONTRACT_MATY2.DAY_LIFESPAN = sdo.DayLifespan;
                        hIS_MEDI_CONTRACT_MATY2.EXPIRED_DATE = sdo.ExpiredDate;
                        hIS_MEDI_CONTRACT_MATY2.IMP_EXPIRED_DATE = sdo.ImpExpiredDate;
                        hIS_MEDI_CONTRACT_MATY2.IMP_PRICE = sdo.ImpPrice;
                        hIS_MEDI_CONTRACT_MATY2.IMP_VAT_RATIO = sdo.ImpVatRatio;
                        hIS_MEDI_CONTRACT_MATY2.INTERNAL_PRICE = hIS_MATERIAL_TYPE.INTERNAL_PRICE;
                        hIS_MEDI_CONTRACT_MATY2.MANUFACTURER_ID = sdo.ManufacturerId;
                        hIS_MEDI_CONTRACT_MATY2.MATERIAL_TYPE_ID = sdo.MaterialTypeId;
                        hIS_MEDI_CONTRACT_MATY2.MEDICAL_CONTRACT_ID = contract.ID;
                        hIS_MEDI_CONTRACT_MATY2.MONTH_LIFESPAN = sdo.MonthLifespan;
                        hIS_MEDI_CONTRACT_MATY2.NATIONAL_NAME = sdo.NationalName;
                        hIS_MEDI_CONTRACT_MATY2.HOUR_LIFESPAN = sdo.HourLifespan;
                        hIS_MEDI_CONTRACT_MATY2.CONTRACT_PRICE = sdo.ContractPrice;
                        hIS_MEDI_CONTRACT_MATY2.NOTE = sdo.Note;
                        hIS_MEDI_CONTRACT_MATY2.BID_NUMBER = sdo.BidNumber;
                        hIS_MEDI_CONTRACT_MATY2.BID_GROUP_CODE = sdo.BidGroupCode;
                        hIS_MEDI_CONTRACT_MATY2.DISCOUNT_FROM_DATE = sdo.DiscountFromDate;
                        hIS_MEDI_CONTRACT_MATY2.DISCOUNT_TO_DATE = sdo.DiscountToDate;
                        inserts.Add(hIS_MEDI_CONTRACT_MATY2);
                        if (sdo.BidMaterialTypeId.HasValue)
                        {
                            sqls.Add("UPDATE HIS_BID_MATERIAL_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)+ " + SqlValue(sqlParams, sdo.Amount) + ") WHERE ID = " + SqlValue(sqlParams, sdo.BidMaterialTypeId.Value));
                        }
                    }
                }
            }
            if (!IsNotNullOrEmpty(lstOld))
            {
                return;
            }
            deletes = lstOld.Where((HIS_MEDI_CONTRACT_MATY o) => !lstNotDelete.Any((HIS_MEDI_CONTRACT_MATY a) => a.ID == o.ID)).ToList();
            foreach (HIS_MEDI_CONTRACT_MATY delete in deletes)
            {
                if (delete.BID_MATERIAL_TYPE_ID.HasValue)
                {
                    sqls.Add("UPDATE HIS_BID_MATERIAL_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)- " + SqlValue(sqlParams, delete.AMOUNT) + ") WHERE ID = " + SqlValue(sqlParams, delete.BID_MATERIAL_TYPE_ID.Value));
                }
            }
        }

        internal void Rollback()
        {
            try
            {
                this.mediContractMatyCreate.RollbackData();
                this.mediContractMatyUpdate.RollbackData();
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
