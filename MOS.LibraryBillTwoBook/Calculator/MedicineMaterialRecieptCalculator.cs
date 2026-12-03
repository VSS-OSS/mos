using System;

namespace MOS.LibraryBillTwoBook.Calculator
{
    /// <summary>
    /// BV Nguyen Tri Phuong (viec TK-162): tien thuoc va vat tu y te LUON vao so bien lai,
    /// khong duoc nhay sang so hoa don dich vu du dong do mang doi tuong thanh toan khac
    /// BHYT / thu phi (Dich vu, ma 07, ma 11...) hay co doi tuong phu thu.
    ///
    /// Lop boc quanh calculator cua option dang dung:
    /// - Khoa tat (mac dinh) => goi thang calculator cu, moi option giu nguyen hanh vi.
    /// - Khoa bat => chi dong thuoc / vat tu di duong rieng; mau (BLOOD_ID), kham,
    ///   ky thuat, giuong... van do calculator cu chia.
    /// </summary>
    internal class MedicineMaterialRecieptCalculator : IBillTwoBookCalculator
    {
        private readonly IBillTwoBookCalculator _inner;

        internal MedicineMaterialRecieptCalculator(IBillTwoBookCalculator inner)
        {
            if (inner == null) throw new ArgumentNullException("inner");
            this._inner = inner;
        }

        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;
            if (!input.IsMedicineMaterialAlwaysReciept) return this._inner.Calculate(input);

            BillCalcFields f = BillCalcFields.From(input);
            if (f == null || !f.IsMedicineOrMaterial) return this._inner.Calculate(input);

            decimal reciept = f.PatientTotal;
            if (reciept < 0) reciept = 0;

            this.SetRecieptBillDetail(input, f, reciept);

            return new BillCalcResult { RecieptAmount = reciept, InvoiceAmount = 0 };
        }

        /// <summary>
        /// Tach phan dong chi tra BHYT va phan tu tra trong so tien thu tren so bien lai
        /// (phuc vu bang ke 697), giong cach Hcm115Nq399Calculator dang lam.
        /// </summary>
        private void SetRecieptBillDetail(BillCalcInput input, BillCalcFields f, decimal reciept)
        {
            if (input.RecieptSSBill == null || reciept <= 0) return;

            decimal copay = Math.Min(reciept, f.CopayTotal);
            if (copay < 0) copay = 0;
            input.RecieptSSBill.PATIENT_BHYT_PRICE = copay;
            input.RecieptSSBill.PATIENT_PAY_PRICE = reciept - copay;
        }
    }
}
