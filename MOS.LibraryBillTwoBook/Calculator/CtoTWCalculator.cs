using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    internal class CtoTWCalculator : IBillTwoBookCalculator
    {
        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;

            decimal r = 0, inv = 0;
            BillTwoBookPriceProcessor processor = new BillTwoBookPriceProcessor(input.PatientTypeIdBhyt, input.PatientTypeIdFee, input.PatientTypeIdService, input.LstPatientType);
            if (input.SereServ5 != null)
            {
                processor.CtoTWCalcualator(input.SereServ5, ref r, ref inv);
            }
            else
            {
                processor.CtoTWCalcualator(input.SereServ, ref r, ref inv, input.RecieptSSBill);
            }
            return new BillCalcResult { RecieptAmount = r, InvoiceAmount = inv };
        }
    }
}
