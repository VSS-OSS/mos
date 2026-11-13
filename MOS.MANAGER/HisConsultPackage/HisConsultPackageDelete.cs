using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisConsultPackage
{
    partial class HisConsultPackageDelete : BusinessBase
    {
        internal HisConsultPackageDelete()
            : base()
        {

        }

        internal HisConsultPackageDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_CONSULT_PACKAGE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultPackageCheck checker = new HisConsultPackageCheck(param);
                valid = valid && IsNotNull(data);
                HIS_CONSULT_PACKAGE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisConsultPackageDAO.Delete(data);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool DeleteList(List<HIS_CONSULT_PACKAGE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultPackageCheck checker = new HisConsultPackageCheck(param);
                List<HIS_CONSULT_PACKAGE> listRaw = new List<HIS_CONSULT_PACKAGE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisConsultPackageDAO.DeleteList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
