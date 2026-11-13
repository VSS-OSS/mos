using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.KioskRegister;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Napas.Reconciliation
{
    public class NapasReconciliationCheck : BusinessBase
    {
        public NapasReconciliationCheck(): base(){}
        public NapasReconciliationCheck(CommonParam param) : base(param){}

        internal bool VerifySignature(NapasReconciliationPayloadTDO tdo, string signature, ref string messageCode, ref string messageName)
        {
            bool valid = true;
            try
            {
                var payloadForSign = new Dictionary<string, object>
                {
                    { "creationDateTime", tdo.creationDateTime },
                    { "beginDate", tdo.beginDate },
                    { "endDate", tdo.endDate },
                    { "receivingReport", tdo.receivingReport },
                    { "reportId", tdo.reportId },
                    { "pageNumber", tdo.pageNumber },
                    { "totalPage", tdo.totalPage }
                };

                if (tdo.tranxDetail != null && tdo.tranxDetail.Count > 0)
                {
                    payloadForSign.Add("tranxDetail", tdo.tranxDetail);
                }

                string signData = JsonConvert.SerializeObject(payloadForSign, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });

                if (!Crypto.Verify(signature, signData, BankUtil.NapasPublicCertPath, BankUtil.NAPAS_HASH_ALG))
                {
                    messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                    messageName = "Signature khong hop le";

                    Inventec.Common.Logging.LogSystem.Error("Signature khong hop le");
                    Inventec.Common.Logging.LogSystem.Error("Signature bank: " + signature);
                    Inventec.Common.Logging.LogSystem.Error("Data sign: " + signData);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION);
                return false;
            }
            return valid;
        }

    }
}
