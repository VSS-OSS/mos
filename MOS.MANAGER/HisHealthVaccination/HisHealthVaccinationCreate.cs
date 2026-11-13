using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHealthVaccination
{
    partial class HisHealthVaccinationCreate : BusinessBase
    {
        private List<HIS_HEALTH_VACCINATION> recentDatas = new List<HIS_HEALTH_VACCINATION>();

        internal HisHealthVaccinationCreate()
            : base()
        {

        }

        internal HisHealthVaccinationCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool CreateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(listData))
                {
                    if (!DAOWorker.HisHealthVaccinationDAO.CreateList(listData))
                    {
                        throw new Exception("Them moi HIS_HEALTH_VACCINATION that bai." + LogUtil.TraceData("listData", listData));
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
                if (!DAOWorker.HisHealthVaccinationDAO.TruncateList(this.recentDatas))
                {
                    LogSystem.Warn("Rollback du lieu HIS_HEALTH_VACCINATION that bai, can kiem tra lai." + LogUtil.TraceData("recentDatas", this.recentDatas));
                }
                this.recentDatas = null;
            }
        }
    }
}
