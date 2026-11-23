using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPrepareMaty;
using MOS.MANAGER.HisPrepareMety;
using MOS.MANAGER.HisRestRetrType;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPrepare
{
    partial class HisPrepareTruncate : BusinessBase
    {
        internal HisPrepareTruncate()
            : base()
        {

        }

        internal HisPrepareTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HisPrepareCheck hisPrepareCheck = new HisPrepareCheck(base.param);
                HisPrepareMatyCheck hisPrepareMatyCheck = new HisPrepareMatyCheck(base.param);
                HisPrepareMetyCheck hisPrepareMetyCheck = new HisPrepareMetyCheck(base.param);
                HIS_PREPARE data = null;
                flag = flag && hisPrepareCheck.VerifyId(id, ref data) && hisPrepareCheck.IsUnLock(data) && hisPrepareCheck.IsNotApprove(data) && hisPrepareCheck.IsCreatorOrAdmin(data) && hisPrepareCheck.CheckConstraint(id);
                if (flag)
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    List<HIS_PREPARE_MATY> byPrepareId = new HisPrepareMatyGet().GetByPrepareId(data.ID);
                    List<HIS_PREPARE_METY> byPrepareId2 = new HisPrepareMetyGet().GetByPrepareId(data.ID);
                    if (IsNotNullOrEmpty(byPrepareId))
                    {
                        flag = flag && hisPrepareMatyCheck.IsUnLock(byPrepareId);
                        list.Add("DELETE HIS_PREPARE_MATY WHERE PREPARE_ID = :" + SqlBind.AddP(dictionary, data.ID));
                    }
                    if (IsNotNullOrEmpty(byPrepareId2))
                    {
                        flag = flag && hisPrepareMetyCheck.IsUnLock(byPrepareId2);
                        list.Add("DELETE HIS_PREPARE_METY WHERE PREPARE_ID = :" + SqlBind.AddP(dictionary, data.ID));
                    }
                    if (flag)
                    {
                        list.Add("DELETE HIS_PREPARE WHERE ID = :" + SqlBind.AddP(dictionary, data.ID));
                        result = DAOWorker.SqlDAO.Execute(list, dictionary);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool TruncateList(List<HIS_PREPARE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPrepareCheck checker = new HisPrepareCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && IsNotNull(data) && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
                    valid = valid && checker.CheckConstraint(data.ID);
                }
                if (valid)
                {
                    result = DAOWorker.HisPrepareDAO.TruncateList(listData);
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
