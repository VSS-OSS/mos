using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.LibraryBillTwoBook.Calculator
{
    /// <summary>
    /// Cac truong duy nhat ma quy tac tach tien can doc, chuan hoa tu HIS_SERE_SERV
    /// hoac V_HIS_SERE_SERV_5.
    ///
    /// KHONG dung AutoMapper de chuyen doi: API static Mapper.Map khong duoc cau hinh
    /// trong app desktop nen tra null -> NullReferenceException. Map tuong minh tung truong
    /// de backend va frontend luon cho ra cung mot ket qua.
    /// </summary>
    internal class BillCalcFields
    {
        internal long PatientTypeId;
        internal long? PrimaryPatientTypeId;
        internal short? BillOption;
        internal bool IsGoods;

        /// <summary>Chi thuoc va vat tu y te - KHONG gom mau, khac <see cref="IsGoods"/>.</summary>
        internal bool IsMedicineOrMaterial;

        internal decimal Amount;
        internal decimal VatRatio;
        internal decimal? LimitPrice;

        /// <summary>VIR_TOTAL_PATIENT_PRICE - so tien benh nhan phai tra cua dong chi phi</summary>
        internal decimal PatientTotal;

        /// <summary>VIR_TOTAL_PATIENT_PRICE_BHYT - phan benh nhan tra trong pham vi BHYT
        /// (dong chi tra, da gom phan vuot tran)</summary>
        internal decimal CopayTotal;

        /// <summary>
        /// Thanh tien theo gia doi tuong thanh toan chinh (gia NQ / gia thu phi).
        /// Khong co LIMIT_PRICE ==> coi nhu khong co chenh lech (tra ve PatientTotal),
        /// de khong bao gio boc tach sai khi thieu du lieu gia.
        /// </summary>
        internal decimal MainPriceTotal
        {
            get
            {
                if (!this.LimitPrice.HasValue) return this.PatientTotal;
                return this.Amount * this.LimitPrice.Value * (1 + this.VatRatio);
            }
        }

        internal static BillCalcFields From(BillCalcInput input)
        {
            if (input == null) return null;

            if (input.SereServ5 != null)
            {
                V_HIS_SERE_SERV_5 s = input.SereServ5;
                return new BillCalcFields
                {
                    PatientTypeId = s.PATIENT_TYPE_ID,
                    PrimaryPatientTypeId = s.PRIMARY_PATIENT_TYPE_ID,
                    BillOption = s.TDL_BILL_OPTION,
                    IsGoods = s.MEDICINE_ID.HasValue || s.MATERIAL_ID.HasValue || s.BLOOD_ID.HasValue,
                    IsMedicineOrMaterial = s.MEDICINE_ID.HasValue || s.MATERIAL_ID.HasValue,
                    Amount = s.AMOUNT,
                    VatRatio = s.VAT_RATIO,
                    LimitPrice = s.LIMIT_PRICE,
                    PatientTotal = s.VIR_TOTAL_PATIENT_PRICE ?? 0,
                    CopayTotal = s.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0,
                };
            }

            if (input.SereServ != null)
            {
                HIS_SERE_SERV s = input.SereServ;
                return new BillCalcFields
                {
                    PatientTypeId = s.PATIENT_TYPE_ID,
                    PrimaryPatientTypeId = s.PRIMARY_PATIENT_TYPE_ID,
                    BillOption = s.TDL_BILL_OPTION,
                    IsGoods = s.MEDICINE_ID.HasValue || s.MATERIAL_ID.HasValue || s.BLOOD_ID.HasValue,
                    IsMedicineOrMaterial = s.MEDICINE_ID.HasValue || s.MATERIAL_ID.HasValue,
                    Amount = s.AMOUNT,
                    VatRatio = s.VAT_RATIO,
                    LimitPrice = s.LIMIT_PRICE,
                    PatientTotal = s.VIR_TOTAL_PATIENT_PRICE ?? 0,
                    CopayTotal = s.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0,
                };
            }

            return null;
        }

        /// <summary>
        /// Doi tuong thanh toan thuoc nhom xuat SO HOA DON VIEN PHI: BHYT, thu phi,
        /// hoac doi tuong duoc cau hinh IS_NOT_SERVICE_BILL = 1.
        /// </summary>
        internal bool IsRecieptPatientType(BillCalcInput input, List<long> notServiceBillPatientTypes)
        {
            if (input == null) return false;
            if (this.PatientTypeId == input.PatientTypeIdBhyt) return true;
            if (this.PatientTypeId == input.PatientTypeIdFee) return true;
            return notServiceBillPatientTypes != null && notServiceBillPatientTypes.Contains(this.PatientTypeId);
        }
    }
}
