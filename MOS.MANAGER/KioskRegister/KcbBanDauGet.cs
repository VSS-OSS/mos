using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.KioskRegister
{
    class KcbBanDauGet : BusinessBase
    {
        public KcbBanDauGet()
            : base()
        {

        }

        public KcbBanDauGet(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<List<TDO.KCB_BANDAU>> Get()
        {
            try
            {
                TDO.KioskResultTDO<List<TDO.KCB_BANDAU>> result = null;
                List<TDO.KCB_BANDAU> resultData = new List<TDO.KCB_BANDAU>();
                List<HIS_MEDI_ORG> datas = HisMediOrgCFG.DATA;
                if (IsNotNullOrEmpty(datas))
                {
                    foreach (var item in datas)
                    {
                        TDO.KCB_BANDAU tdo = new TDO.KCB_BANDAU();
                        tdo.MA_DK_KCB = item.MEDI_ORG_CODE;
                        tdo.TEN_DK_KCB = item.MEDI_ORG_NAME;
                        resultData.Add(tdo);
                    }
                    result = new TDO.KioskResultTDO<List<TDO.KCB_BANDAU>>();
                    result.code = "000";
                    result.message = "Success";
                    result.data = resultData;
                }
                else
                {
                    result = new TDO.KioskResultTDO<List<TDO.KCB_BANDAU>>();
                    result.code = "404";
                    result.message = "Không tìm thấy";
                }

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
