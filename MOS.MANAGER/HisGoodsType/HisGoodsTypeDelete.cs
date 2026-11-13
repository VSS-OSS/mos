using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisGoodsType
{
    partial class HisGoodsTypeDelete : BusinessBase
    {
        internal HisGoodsTypeDelete()
            : base()
        {

        }

        internal HisGoodsTypeDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_GOODS_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisGoodsTypeCheck checker = new HisGoodsTypeCheck(param);
                valid = valid && IsNotNull(data);
                HIS_GOODS_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisGoodsTypeDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_GOODS_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisGoodsTypeCheck checker = new HisGoodsTypeCheck(param);
                List<HIS_GOODS_TYPE> listRaw = new List<HIS_GOODS_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisGoodsTypeDAO.DeleteList(listData);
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
