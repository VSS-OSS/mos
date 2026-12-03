using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    public static class BillCalculatorFactory
    {
        /// <summary>
        /// Cach tach cua tung mo hinh benh vien, luon boc them
        /// <see cref="MedicineMaterialRecieptCalculator"/>: lop boc chi lam gi do khi
        /// BillCalcInput.IsMedicineMaterialAlwaysReciept = true, nguoc lai goi thang
        /// calculator cu nen cac option khong doi hanh vi.
        /// </summary>
        public static IBillTwoBookCalculator Create(
            int billOption)
        {
            return new MedicineMaterialRecieptCalculator(CreateInner(billOption));
        }

        private static IBillTwoBookCalculator CreateInner(
            int billOption)
        {
            switch (billOption)
            {
                case 1: //CTO_TW
                    return new CtoTWCalculator();
                case 2: //HCM_115
                    return new Hcm115Calculator();
                case 3: //QBH_CUBA
                    return new QbhCubaCalculator();
                case 4: //NTP
                    return new NtpCalculator();
                case 5: //HCM_115_NQ399 - BVND 115: tach tien theo BILL_OPTION cua dich vu (viec 54227)
                    return new Hcm115Nq399Calculator();
                default:
                    throw new Exception("Khong lay duoc cau hinh thanh toan hai so");
            }
        }
    }
}
