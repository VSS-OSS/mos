using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMediContractMety;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisMedicalContract.CreateSdo
{
    class MedicineProcessor : BusinessBase
    {
        private HisMediContractMetyCreate mediContractMetyCreate;

        internal MedicineProcessor(CommonParam param)
            : base(param)
        {
            this.mediContractMetyCreate = new HisMediContractMetyCreate(param);
        }

        internal bool Run(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMetySDO> medicineSdos, List<HIS_MEDICINE_TYPE> medicineTypes, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(medicineSdos))
                {
                    List<HIS_MEDI_CONTRACT_METY> listData = MakeMediContractMety(contract, medicineSdos, medicineTypes, ref sqls, sqlParams);
                    if (!mediContractMetyCreate.CreateList(listData))
                    {
                        throw new Exception("mediContractMetyCreate. Ket thuc nghiep vu");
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

        private List<HIS_MEDI_CONTRACT_METY> MakeMediContractMety(HIS_MEDICAL_CONTRACT contract, List<HisMediContractMetySDO> medicineSdos, List<HIS_MEDICINE_TYPE> medicineTypes, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            List<HIS_MEDI_CONTRACT_METY> list = new List<HIS_MEDI_CONTRACT_METY>();
            foreach (HisMediContractMetySDO sdo in medicineSdos)
            {
                HIS_MEDICINE_TYPE hIS_MEDICINE_TYPE = medicineTypes.FirstOrDefault((HIS_MEDICINE_TYPE o) => o.ID == sdo.MedicineTypeId);
                HIS_MEDI_CONTRACT_METY hIS_MEDI_CONTRACT_METY = new HIS_MEDI_CONTRACT_METY();
                hIS_MEDI_CONTRACT_METY.AMOUNT = sdo.Amount;
                hIS_MEDI_CONTRACT_METY.BID_MEDICINE_TYPE_ID = sdo.BidMedicineTypeId;
                hIS_MEDI_CONTRACT_METY.CONCENTRA = sdo.Concentra;
                hIS_MEDI_CONTRACT_METY.DAY_LIFESPAN = sdo.DayLifespan;
                hIS_MEDI_CONTRACT_METY.EXPIRED_DATE = sdo.ExpiredDate;
                hIS_MEDI_CONTRACT_METY.IMP_PRICE = sdo.ImpPrice;
                hIS_MEDI_CONTRACT_METY.IMP_VAT_RATIO = sdo.ImpVatRatio;
                hIS_MEDI_CONTRACT_METY.INTERNAL_PRICE = hIS_MEDICINE_TYPE.INTERNAL_PRICE;
                hIS_MEDI_CONTRACT_METY.MANUFACTURER_ID = sdo.ManufacturerId;
                hIS_MEDI_CONTRACT_METY.MEDICINE_TYPE_ID = sdo.MedicineTypeId;
                hIS_MEDI_CONTRACT_METY.MEDICAL_CONTRACT_ID = contract.ID;
                hIS_MEDI_CONTRACT_METY.MONTH_LIFESPAN = sdo.MonthLifespan;
                hIS_MEDI_CONTRACT_METY.NATIONAL_NAME = sdo.NationalName;
                hIS_MEDI_CONTRACT_METY.HOUR_LIFESPAN = sdo.HourLifespan;
                hIS_MEDI_CONTRACT_METY.CONTRACT_PRICE = sdo.ContractPrice;
                hIS_MEDI_CONTRACT_METY.MEDICINE_REGISTER_NUMBER = sdo.MedicineRegisterNumber;
                hIS_MEDI_CONTRACT_METY.IMP_EXPIRED_DATE = sdo.ImpExpiredDate;
                hIS_MEDI_CONTRACT_METY.NOTE = sdo.Note;
                hIS_MEDI_CONTRACT_METY.BID_NUMBER = sdo.BidNumber;
                hIS_MEDI_CONTRACT_METY.BID_GROUP_CODE = sdo.BidGroupCode;
                hIS_MEDI_CONTRACT_METY.DISCOUNT_FROM_DATE = sdo.DiscountFromDate;
                hIS_MEDI_CONTRACT_METY.DISCOUNT_TO_DATE = sdo.DiscountToDate;
                if (sdo.BidMedicineTypeId.HasValue)
                {
                    sqls.Add("UPDATE HIS_BID_MEDICINE_TYPE SET TDL_CONTRACT_AMOUNT = (NVL(TDL_CONTRACT_AMOUNT,0)+:" + SqlBind.AddP(sqlParams, sdo.Amount) + ") WHERE ID = :" + SqlBind.AddP(sqlParams, sdo.BidMedicineTypeId.Value));
                }
                list.Add(hIS_MEDI_CONTRACT_METY);
            }
            return list;
        }


        internal void Rollback()
        {
            try
            {
                this.mediContractMetyCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
