using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisRestRetrType;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcm
{
    partial class HisKskSytHcmTruncate : BusinessBase
    {
        internal HisKskSytHcmTruncate()
            : base()
        {

        }

        internal HisKskSytHcmTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                HIS_KSK_SYT_HCM raw = null;
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.CheckConstraint(id);
                if (valid)
                {
                    result = DAOWorker.HisKskSytHcmDAO.Truncate(raw);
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

        internal bool TruncateList(List<HIS_KSK_SYT_HCM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmCheck checker = new HisKskSytHcmCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && IsNotNull(data) && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
					valid = valid && checker.CheckConstraint(data.ID);
                }
                if (valid)
                {
                    result = DAOWorker.HisKskSytHcmDAO.TruncateList(listData);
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

        internal bool TruncateByKskUnderEighteenId(long kskUnderEighteenId)
        {
            bool result = true;
            try
            {
                List<HIS_KSK_SYT_HCM> kskUnderEighteens = new HisKskSytHcmGet().GetByKskUnderEighteenId(kskUnderEighteenId);
                if (IsNotNullOrEmpty(kskUnderEighteens))
                {
                    result = this.TruncateList(kskUnderEighteens);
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
