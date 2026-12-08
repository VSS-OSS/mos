using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Linq;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMediOrg
{
    partial class HisMediOrgGet : BusinessBase
    {
        internal HIS_MEDI_ORG GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisMediOrgFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MEDI_ORG GetByCode(string code, HisMediOrgFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMediOrgDAO.GetByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal static bool IsValidCode(string code)
        {
            try
            {
                //Ma vua khai bao sau khi MOS nap danh sach thi GetByCode kiem tra lai DB, khong bat phai khoi dong lai MOS
                return HisMediOrgCFG.GetByCode(code) != null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }
    }
}
