using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.KioskRegister
{
    class GiaDichVuGet : BusinessBase
    {
        public GiaDichVuGet()
            : base()
        {

        }

        public GiaDichVuGet(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<List<TDO.KIOSKGIADICHVU>> Get()
        {
            try
            {
                TDO.KioskResultTDO<List<TDO.KIOSKGIADICHVU>> result = new TDO.KioskResultTDO<List<TDO.KIOSKGIADICHVU>>();
                result.data = KioskCFG.KIOSK_LIST_SERVICE_PRICE_INFO;
                result.code = "000";
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
