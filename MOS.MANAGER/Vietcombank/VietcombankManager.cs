using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.Vietcombank.Inquiry;
using MOS.TDO;
using MOS.MANAGER.Vietcombank.Payment;

namespace MOS.MANAGER.Vietcombank
{
    public class VietcombankManager : BusinessBase
    {
        public VietcombankManager()
            : base()
        {

        }

        public VietcombankManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<VietcombankInquiryResultTDO> Inquiry(VietcombankInquiryTDO tdo)
        {
            ApiResultObject<VietcombankInquiryResultTDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                VietcombankInquiryResultTDO resultData = null;
                if (valid)
                {
                    resultData = new VietcombankInquiry(param).Run(tdo);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<VietcombankPaymentResultTDO> Payment(VietcombankPaymentTDO tdo)
        {
            ApiResultObject<VietcombankPaymentResultTDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                VietcombankPaymentResultTDO resultData = null;
                if (valid)
                {
                    resultData = new VietcombankPayment(param).Run(tdo);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
