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
    class NgheNghiepGet : BusinessBase
    {
        public NgheNghiepGet()
            : base()
        {

        }

        public NgheNghiepGet(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<List<TDO.NGHENGHIEP>> Get()
        {
            try
            {
                TDO.KioskResultTDO<List<TDO.NGHENGHIEP>> result = null;
                List<TDO.NGHENGHIEP> resultData = new List<TDO.NGHENGHIEP>();
                List<HIS_CAREER> datas = HisCareerCFG.DATA.Where(o => o.IS_ACTIVE == 1 && o.IS_DELETE == 0).ToList();
                if (IsNotNullOrEmpty(datas))
                {
                    foreach (var item in datas)
                    {
                        TDO.NGHENGHIEP tdo = new TDO.NGHENGHIEP();
                        tdo.MA_NGHENGHIEP = item.CAREER_CODE;
                        tdo.TEN_NGHENGHIEP = item.CAREER_NAME;
                        resultData.Add(tdo);
                    }
                    result = new TDO.KioskResultTDO<List<TDO.NGHENGHIEP>>();
                    result.code = "000";
                    result.message = "Success";
                    result.data = resultData;
                }
                else
                {
                    result = new TDO.KioskResultTDO<List<TDO.NGHENGHIEP>>();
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
