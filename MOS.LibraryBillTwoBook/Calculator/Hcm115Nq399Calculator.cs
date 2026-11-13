using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.LibraryBillTwoBook.Calculator
{
    /// <summary>
    /// BVND 115 - tach tien hai so theo cau hinh tung dich vu (HIS_SERVICE.BILL_OPTION,
    /// snapshot o HIS_SERE_SERV.TDL_BILL_OPTION), dap ung NQ 399 / NQ 11 va bang ke 697.
    /// Viec 54227.
    ///
    /// Ke thua cach tinh HCM_115 (OPTION 2), bo sung 4 hanh vi:
    /// - Dich vu danh dau "Hoa don thuong"  -> LUON so hoa don vien phi
    /// - Dich vu danh dau "Hoa don dich vu" -> LUON so hoa don dich vu
    ///   (suat an dinh duong, thuoc/vat tu kinh doanh tai nha thuoc)
    /// - Thuoc / vat tu / mau KHONG kinh doanh -> LUON so hoa don vien phi (moi doi tuong)
    /// - Thu phi co phu thu ma dich vu khong danh dau tach -> toan bo so hoa don dich vu
    ///
    /// Chi tach dong chi tra BHYT khi THUC SU co thu chenh lech (co doi tuong phu thu
    /// hoac dich vu danh dau tach). Phan BN tu tra ngoai pham vi BHYT / vuot tran cua
    /// dich vu khong phu thu van thuoc so hoa don vien phi.
    ///
    /// Thu tu uu tien phan anh 3 nguyen tac bat bien cua nghiep vu:
    /// (a) benh vien co quyen ep ve so vien phi;
    /// (b) dong chi tra BHYT LUON o so vien phi;
    /// (c) dich vu danh dau "hoa don dich vu" luon ra so dich vu.
    /// </summary>
    internal class Hcm115Nq399Calculator : IBillTwoBookCalculator
    {
        //Y nghia HIS_SERVICE.BILL_OPTION (theo danh muc dich vu):
        //null = chua chon -> mac dinh theo doi tuong thanh toan
        private const short BILL_OPTION__SERVICE_BILL = 0;   //Hoa don dich vu
        private const short BILL_OPTION__NORMAL_BILL = 1;    //Hoa don thuong
        private const short BILL_OPTION__SPLIT_DIFF = 2;     //Tach chenh lech vao hoa don dich vu

        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;

            if (input.PatientTypeIdBhyt <= 0 || input.PatientTypeIdFee <= 0 || input.PatientTypeIdService <= 0)
                throw new Exception("PatientTypeIdBhyt || PatientTypeIdFee || PatientTypeIdService <= 0");

            BillCalcFields f = BillCalcFields.From(input);
            if (f == null) return null;

            List<long> notServiceBillPatientTypes = input.LstPatientType != null
                ? input.LstPatientType.Where(o => o.IS_NOT_SERVICE_BILL == (short)1).Select(s => s.ID).ToList()
                : new List<long>();

            decimal reciept = 0;
            decimal invoice = 0;

            if (f.BillOption == BILL_OPTION__NORMAL_BILL)
            {
                //(1) Dich vu danh dau "Hoa don thuong": benh vien chu dong ep ve so vien phi
                //(van chuyen nguoi benh, ky thuat cao DSA, cac dich vu chi dinh ngoai le)
                reciept = f.PatientTotal;
            }
            else if (f.BillOption == BILL_OPTION__SERVICE_BILL)
            {
                //(2) Dich vu danh dau "Hoa don dich vu": suat an dinh duong,
                //thuoc/vat tu KINH DOANH tai nha thuoc
                invoice = f.PatientTotal;
            }
            else if (f.IsGoods)
            {
                //(3) Thuoc, vat tu y te, mau - che pham mau KHONG kinh doanh: LUON ve so vien phi,
                //ap dung cho MOI doi tuong thanh toan (yeu cau nghiep vu muc 11).
                //Ke ca benh nhan BHYT co dong chi tra va co phan vuot tran - vi du goi vat tu
                //tieu hao/stent cua ky thuat cao DSA: toan bo nam o so vien phi (muc 1.4).
                reciept = f.PatientTotal;
            }
            else if (f.PatientTypeId == input.PatientTypeIdBhyt && f.CopayTotal > 0
                && (f.PrimaryPatientTypeId.HasValue || f.BillOption == BILL_OPTION__SPLIT_DIFF))
            {
                //(4) BHYT CO THU CHENH LECH (co doi tuong phu thu, hoac dich vu danh dau tach):
                //dong chi tra o so vien phi, phan chenh lech gia dich vu sang so dich vu.
                //Khong co phu thu => phan BN tu tra (ngoai pham vi BHYT, vuot tran) KHONG phai
                //chenh lech gia dich vu nen giu nguyen o so vien phi - roi xuong nhanh (8).
                reciept = Math.Min(f.PatientTotal, f.CopayTotal);
                invoice = f.PatientTotal - reciept;
            }
            else if (!f.IsRecieptPatientType(input, notServiceBillPatientTypes))
            {
                //(5) BN doi tuong dich vu / VIP / yeu cau: tien kham theo gia VIP - yeu cau
                //va cac dich vu con lai (thuoc/vat tu da xu ly o nhanh (3))
                invoice = f.PatientTotal;
            }
            else if (f.BillOption == BILL_OPTION__SPLIT_DIFF && f.PrimaryPatientTypeId.HasValue)
            {
                //(6) Tach chenh lech: so vien phi thu theo gia doi tuong chinh,
                //phan vuot sang so dich vu (phau thuat yeu cau, ky thuat cao DSA)
                reciept = Math.Min(f.PatientTotal, f.MainPriceTotal);
                invoice = f.PatientTotal - reciept;
            }
            else if (f.PrimaryPatientTypeId.HasValue)
            {
                //(7) Co phu thu ma khong danh dau tach: toan bo sang so dich vu
                //(giuong dich vu cua doi tuong thu phi)
                invoice = f.PatientTotal;
            }
            else
            {
                //(8) Gia thu = gia theo nghi quyet
                reciept = f.PatientTotal;
            }

            if (reciept < 0) reciept = 0;
            if (invoice < 0) invoice = 0;

            this.SetRecieptBillDetail(input, f, reciept);

            return new BillCalcResult { RecieptAmount = reciept, InvoiceAmount = invoice };
        }

        /// <summary>
        /// Chi tiet phuc vu bang ke 697 tren dong chung tu so VIEN PHI: tach phan dong chi tra BHYT
        /// va phan tu tra trong so tien thu tren so nay.
        ///
        /// Luu y: gia tri nay dung cho hien thi / preview. So lieu luu DB duoc MANAGER chot lai
        /// (HisTransactionBillTwoBookCreate.SetBangKe697Detail) vi con phai tru phan dong chi tra
        /// da ghi nhan o cac chung tu truoc do khi thu nhieu lan.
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
