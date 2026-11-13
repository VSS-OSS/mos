using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.Vietinbank.InqBill;
using MOS.TDO;
using MOS.MANAGER.Vietinbank.NotifyBill;

namespace MOS.MANAGER.Vietinbank
{
    public class VietinbankManager : BusinessBase
    {
        public VietinbankManager()
            : base()
        {

        }

        public VietinbankManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<VietinbankResultTDO<VietinbankV1InqBillResultTDO>> InqBill(VietinbankV1InqBillTDO tdo)
        {
            ApiResultObject<VietinbankResultTDO<VietinbankV1InqBillResultTDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                VietinbankResultTDO<VietinbankV1InqBillResultTDO> resultData = null;
                if (valid)
                {
                    resultData = new VietinbankInqBill(param).Run(tdo);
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
        public ApiResultObject<VietinbankV1NotifyBillResultTDO> NotifyBill(VietinbankV1NotifyBillTDO tdo)
        {
            ApiResultObject<VietinbankV1NotifyBillResultTDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                VietinbankV1NotifyBillResultTDO resultData = null;
                if (valid)
                {
                    resultData = new VietinbankNotifyBill(param).Run(tdo);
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
