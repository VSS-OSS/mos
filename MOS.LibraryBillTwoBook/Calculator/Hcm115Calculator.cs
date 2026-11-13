using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    internal class Hcm115Calculator : IBillTwoBookCalculator
    {
        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;

            decimal reciept = 0, invoice = 0;
            BillTwoBookPriceProcessor process = new BillTwoBookPriceProcessor(input.PatientTypeIdBhyt, input.PatientTypeIdFee, input.PatientTypeIdService, input.LstPatientType);
            if (input.SereServ5 != null)
            {
                process.Hcm115Calculator(input.SereServ5, ref reciept, ref invoice);
            }
            else
            {
                process.Hcm115Calculator(input.SereServ, ref reciept, ref invoice);
            }
            return new BillCalcResult { RecieptAmount = reciept, InvoiceAmount = invoice };
        }
    }
}
