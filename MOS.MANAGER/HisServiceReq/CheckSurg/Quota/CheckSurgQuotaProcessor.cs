using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExecuteRole;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisService;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.UTILITY;

namespace MOS.MANAGER.HisServiceReq.CheckSurg.Quota
{
    class CheckSurgQuotaProcessor : BusinessBase
    {
        internal CheckSurgQuotaProcessor()
            : base()
        {
            this.Init();
        }

        internal CheckSurgQuotaProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Check(CheckSurgQuotaSDO data)
        {
            bool result = false;

            try
            {
                bool valid = true;

                V_HIS_SERVICE service = null;
                List<V_HIS_SURG_QUOTA> lstHisSurgQuota = null;
                List<HIS_SURG_QUOTA_DETAIL> lstHisSurgQuotaDetail = null;
                V_HIS_SURG_QUOTA hisSurgQuota = null;
                CheckSurgQuotaCheck checker = new CheckSurgQuotaCheck(param);

                HisServiceCheck svChecker = new HisServiceCheck(param);

                valid = valid && checker.VerifyRequireField(data);
                if (valid && !checker.IsServiceHasPTTTGroup(data, ref service)) return true;
                if (valid && !checker.IsHasEkipInfo(data)) return true;
                if (valid && !checker.IsServiceHasBHYT(data,ref service)) return true;
                if (valid && !checker.IsHasHisSurgQuota(data, service, ref lstHisSurgQuota)) return true;
                valid = valid && checker.IsHasHisSurgQuotaDetail(lstHisSurgQuota, ref hisSurgQuota, ref lstHisSurgQuotaDetail);
                valid = valid && checker.VerifyExcuteRoleEkipInfo(data.EkipInfo, service, lstHisSurgQuotaDetail);
                result = valid;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                return result;
            }

            return result;
        }
    }
}
