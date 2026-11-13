using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisGoodsType
{
    partial class HisGoodsTypeCreate : BusinessBase
    {
		private List<HIS_GOODS_TYPE> recentHisGoodsTypes = new List<HIS_GOODS_TYPE>();
		
        internal HisGoodsTypeCreate()
            : base()
        {

        }

        internal HisGoodsTypeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_GOODS_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisGoodsTypeCheck checker = new HisGoodsTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.GOODS_TYPE_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisGoodsTypeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGoodsType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisGoodsType that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisGoodsTypes.Add(data);
                    result = true;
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
		
		internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisGoodsTypes))
            {
                if (!DAOWorker.HisGoodsTypeDAO.TruncateList(this.recentHisGoodsTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisGoodsType that bai, can kiem tra lai." + LogUtil.TraceData("recentHisGoodsTypes", this.recentHisGoodsTypes));
                }
				this.recentHisGoodsTypes = null;
            }
        }
    }
}
