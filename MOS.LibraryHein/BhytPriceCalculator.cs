using MOS.EFMODEL.DataModels;
using MOS.LibraryHein.Bhyt.HeinRatio;
using MOS.LibraryHein.Bhyt.HeinTreatmentType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryHein.Bhyt
{
    public class BhytPriceCalculator
    {
        /// <summary>
        /// Lay gia dich vu doi voi benh nhan ngoai tru theo ti le huong mac dinh cua the
        /// </summary>
        /// <param name="sereServ"></param>
        /// <param name="branch"></param>
        /// <returns></returns>
        public static decimal? DefaultPatientPriceForOutBhyt(V_HIS_SERE_SERV sereServ)
        {
            decimal? result = null;
            if (sereServ != null)
            {
                if (!string.IsNullOrWhiteSpace(sereServ.JSON_PATIENT_TYPE_ALTER))
                {
                    BhytServiceRequestData bhytServiceRequestData = new BhytServiceRequestData(sereServ.JSON_PATIENT_TYPE_ALTER, HeinRatioTypeCode.NORMAL);
                    if (bhytServiceRequestData != null && bhytServiceRequestData.PatientTypeData != null)
                    {
                        BhytHeinProcessor bhytHeinProcessor = new BhytHeinProcessor();
                        decimal? defaultHeinRatio = bhytHeinProcessor.GetDefaultHeinRatio("KH", sereServ.HEIN_CARD_NUMBER, bhytServiceRequestData.PatientTypeData.LEVEL_CODE, bhytServiceRequestData.PatientTypeData.RIGHT_ROUTE_CODE);
                        if (sereServ.VIR_PRICE.HasValue && defaultHeinRatio.HasValue)
                        {
                            decimal num = (sereServ.VIR_PRICE.Value - (sereServ.HEIN_LIMIT_PRICE ?? sereServ.VIR_PRICE.Value)) * sereServ.AMOUNT;
                            decimal num2 = (sereServ.HEIN_LIMIT_PRICE ?? sereServ.VIR_PRICE.Value) * sereServ.AMOUNT * (1m - defaultHeinRatio.Value);
                            decimal num3 = sereServ.DISCOUNT ?? 0m;
                            result = num + num2 - num3;
                        }
                    }
                }
                else
                {
                    result = sereServ.VIR_PRICE.Value;
                }
            }
            return result;
        }
    }
}
