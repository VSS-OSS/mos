using AutoMapper;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    class NtpCalculator : IBillTwoBookCalculator
    {
        public BillCalcResult Calculate(BillCalcInput input)
        {
            if (input == null) return null;

            if (input.PatientTypeIdBhyt <= 0 || input.PatientTypeIdFee <= 0 || input.PatientTypeIdService <= 0)
                throw new Exception("PatientTypeIdBhyt || PatientTypeIdFee || PatientTypeIdService <= 0");

            decimal reciept = 0, invoice = 0;
            HIS_SERE_SERV ss = input.SereServ;
            if (input.SereServ5 != null)
            {
                Mapper.CreateMap<V_HIS_SERE_SERV_5, HIS_SERE_SERV>();
                ss = Mapper.Map<HIS_SERE_SERV>(input.SereServ5);
            }

            if (ss.PRIMARY_PATIENT_TYPE_ID.HasValue || ss.PATIENT_TYPE_ID == input.PatientTypeIdService)
            {
                invoice = (ss.VIR_TOTAL_PATIENT_PRICE ?? 0);
            }
            else
            {
                if (ss.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH
                    && ss.PATIENT_TYPE_ID == input.PatientTypeIdBhyt
                    && (ss.VIR_TOTAL_PATIENT_PRICE ?? 0) > (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0))
                {
                    invoice = ((ss.VIR_TOTAL_PATIENT_PRICE ?? 0) - (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0));
                    reciept = (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0);
                    if (input.RecieptSSBill != null && reciept > 0) input.RecieptSSBill.PATIENT_BHYT_PRICE = reciept;
                }
                else if (ss.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G
                    && ss.PATIENT_TYPE_ID == input.PatientTypeIdBhyt
                    && (ss.VIR_TOTAL_PATIENT_PRICE ?? 0) > (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0))
                {
                    invoice = (ss.VIR_TOTAL_PATIENT_PRICE ?? 0);
                }
                else
                {
                    reciept = (ss.VIR_TOTAL_PATIENT_PRICE ?? 0);
                    if (input.RecieptSSBill != null && reciept > 0)
                    {
                        if ((ss.VIR_TOTAL_PATIENT_PRICE ?? 0) > (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0))
                        {
                            input.RecieptSSBill.PATIENT_BHYT_PRICE = (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0);
                            input.RecieptSSBill.PATIENT_PAY_PRICE = (ss.VIR_TOTAL_PATIENT_PRICE ?? 0) - (ss.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0);
                        }
                        else
                        {
                            input.RecieptSSBill.PATIENT_BHYT_PRICE = reciept;
                        }
                    }
                }
            }

            return new BillCalcResult { RecieptAmount = reciept, InvoiceAmount = invoice };
        }
    }
}
