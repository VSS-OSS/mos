using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskRelation
{
    partial class HisKskRelationCreate : BusinessBase
    {
        private List<HIS_KSK_RELATION> recentDatas = new List<HIS_KSK_RELATION>();

        internal HisKskRelationCreate()
            : base()
        {

        }

        internal HisKskRelationCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool CreateList(List<HIS_KSK_RELATION> listData)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(listData))
                {
                    if (!DAOWorker.HisKskRelationDAO.CreateList(listData))
                    {
                        throw new Exception("Them moi HIS_KSK_RELATION that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentDatas.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentDatas))
            {
                if (!DAOWorker.HisKskRelationDAO.TruncateList(this.recentDatas))
                {
                    LogSystem.Warn("Rollback du lieu HIS_KSK_RELATION that bai, can kiem tra lai." + LogUtil.TraceData("recentDatas", this.recentDatas));
                }
                this.recentDatas = null;
            }
        }
    }
}
