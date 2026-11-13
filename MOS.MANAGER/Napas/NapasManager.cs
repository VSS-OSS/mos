using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.TDO;
using MOS.MANAGER.Napas.NotifyBill;
using MOS.MANAGER.Napas.Reconciliation;
//using MOS.MANAGER.Napas.NotifyBill;

namespace MOS.MANAGER.Napas
{
    public class NapasManager : BusinessBase
    {
        public NapasManager()
            : base()
        {

        }

        public NapasManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<NapasNotificationResponseTDO> NotifyBill(NapasNotificationRequestTDO tdo)
        {
            ApiResultObject<NapasNotificationResponseTDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                NapasNotificationResponseTDO resultData = null;
                if (valid)
                {
                    resultData = new NapasNotifyBill(param).Run(tdo);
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
        public ApiResultObject<NapasReconciliationResponseTDO> Reconciliation(NapasReconciliationRequestTDO data)
        {
            ApiResultObject<NapasReconciliationResponseTDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                NapasReconciliationResponseTDO resultData = null;
                if (valid)
                {
                    resultData = new NapasReconciliation(param).Run(data);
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
