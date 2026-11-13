using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.LibraryBillTwoBook.Calculator
{
    internal class QbhCubaCalculator : IBillTwoBookCalculator
    {
        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;

            decimal reciept = 0, invoice = 0;
            BillTwoBookPriceProcessor processor = new BillTwoBookPriceProcessor(input.PatientTypeIdBhyt, input.PatientTypeIdFee, input.PatientTypeIdService, input.LstPatientType);
            if (input.SereServ5 != null)
            {
                processor.QbhCubaCalcualator(input.SereServ5, ref reciept, ref invoice);
            }
            else
            {
                processor.QbhCubaCalcualator(input.SereServ, ref reciept, ref invoice);
            }
            return new BillCalcResult { RecieptAmount = reciept, InvoiceAmount = invoice };
        }
    }
}
