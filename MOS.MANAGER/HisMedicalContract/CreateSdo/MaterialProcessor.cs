using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMediContractMaty;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisMedicalContract.CreateSdo
{
    class MaterialProcessor : BusinessBase
    {
        private HisMediContractMatyCreate mediContractMatyCreate;

        internal MaterialProcessor(CommonParam param)
            : base(param)
        {
            this.mediContractMatyCreate = new HisMediContractMatyCreate(param);
        }

        internal bool Run(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMatySDO> materialSdos, List<HIS_MATERIAL_TYPE> materialTypes, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(materialSdos))
                {
                    List<HIS_MEDI_CONTRACT_MATY> listData = MakeMediContractMaty(contract, materialSdos, materialTypes, ref sqls, sqlParams);
                    if (!mediContractMatyCreate.CreateList(listData))
                    {
                        throw new Exception("mediContractMatyCreate. Ket thuc nghiep vu");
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

        private List<HIS_MEDI_CONTRACT_MATY> MakeMediContractMaty(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMatySDO> materialSdos, List<HIS_MATERIAL_TYPE> materialTypes, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            List<HIS_MEDI_CONTRACT_MATY> list = new List<HIS_MEDI_CONTRACT_MATY>();
            foreach (HisMediContractMatySDO sdo in materialSdos)
            {
                HIS_MATERIAL_TYPE hIS_MATERIAL_TYPE = materialTypes.FirstOrDefault((HIS_MATERIAL_TYPE o) => o.ID == sdo.MaterialTypeId);
                HIS_MEDI_CONTRACT_MATY hIS_MEDI_CONTRACT_MATY = new HIS_MEDI_CONTRACT_MATY();
                hIS_MEDI_CONTRACT_MATY.AMOUNT = sdo.Amount;
                hIS_MEDI_CONTRACT_MATY.BID_MATERIAL_TYPE_ID = sdo.BidMaterialTypeId;
                hIS_MEDI_CONTRACT_MATY.CONCENTRA = sdo.Concentra;
                hIS_MEDI_CONTRACT_MATY.DAY_LIFESPAN = sdo.DayLifespan;
                hIS_MEDI_CONTRACT_MATY.EXPIRED_DATE = sdo.ExpiredDate;
                hIS_MEDI_CONTRACT_MATY.IMP_PRICE = sdo.ImpPrice;
                hIS_MEDI_CONTRACT_MATY.IMP_VAT_RATIO = sdo.ImpVatRatio;
                hIS_MEDI_CONTRACT_MATY.INTERNAL_PRICE = hIS_MATERIAL_TYPE.INTERNAL_PRICE;
                hIS_MEDI_CONTRACT_MATY.MANUFACTURER_ID = sdo.ManufacturerId;
                hIS_MEDI_CONTRACT_MATY.MATERIAL_TYPE_ID = sdo.MaterialTypeId;
                hIS_MEDI_CONTRACT_MATY.MEDICAL_CONTRACT_ID = contract.ID;
                hIS_MEDI_CONTRACT_MATY.MONTH_LIFESPAN = sdo.MonthLifespan;
                hIS_MEDI_CONTRACT_MATY.NATIONAL_NAME = sdo.NationalName;
                hIS_MEDI_CONTRACT_MATY.HOUR_LIFESPAN = sdo.HourLifespan;
                hIS_MEDI_CONTRACT_MATY.CONTRACT_PRICE = sdo.ContractPrice;
                hIS_MEDI_CONTRACT_MATY.IMP_EXPIRED_DATE = sdo.ImpExpiredDate;
                hIS_MEDI_CONTRACT_MATY.NOTE = sdo.Note;
                hIS_MEDI_CONTRACT_MATY.BID_NUMBER = sdo.BidNumber;
                hIS_MEDI_CONTRACT_MATY.BID_GROUP_CODE = sdo.BidGroupCode;
                hIS_MEDI_CONTRACT_MATY.DISCOUNT_FROM_DATE = sdo.DiscountFromDate;
                hIS_MEDI_CONTRACT_MATY.DISCOUNT_TO_DATE = sdo.DiscountToDate;
                if (sdo.BidMaterialTypeId.HasValue)
                {
                    sqls.Add("UPDATE HIS_BID_MATERIAL_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)+:" + SqlBind.AddP(sqlParams, sdo.Amount) + ") WHERE ID = :" + SqlBind.AddP(sqlParams, sdo.BidMaterialTypeId.Value));
                }
                list.Add(hIS_MEDI_CONTRACT_MATY);
            }
            return list;
        }

        internal void Rollback()
        {
            try
            {
                this.mediContractMatyCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
