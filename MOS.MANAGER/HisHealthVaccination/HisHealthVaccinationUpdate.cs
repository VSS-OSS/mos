using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisHealthVaccination
{
    partial class HisHealthVaccinationUpdate : BusinessBase
    {
        private List<HIS_HEALTH_VACCINATION> beforeUpdateDatas = new List<HIS_HEALTH_VACCINATION>();

        internal HisHealthVaccinationUpdate()
            : base()
        {

        }

        internal HisHealthVaccinationUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool UpdateList(List<HIS_HEALTH_VACCINATION> listData)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(listData))
                {
                    // Lay before-image de rollback (compensating, khong co transaction DB that su)
                    List<long> ids = listData.Where(o => o.ID > 0).Select(o => o.ID).Distinct().ToList();
                    List<HIS_HEALTH_VACCINATION> raws = new HisHealthVaccinationGet(param).GetByIds(ids);

                    if (!DAOWorker.HisHealthVaccinationDAO.UpdateList(listData))
                    {
                        throw new Exception("Cap nhat HIS_HEALTH_VACCINATION that bai." + LogUtil.TraceData("listData", listData));
                    }
                    if (IsNotNullOrEmpty(raws))
                    {
                        this.beforeUpdateDatas.AddRange(raws);
                    }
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
            if (IsNotNullOrEmpty(this.beforeUpdateDatas))
            {
                if (!DAOWorker.HisHealthVaccinationDAO.UpdateList(this.beforeUpdateDatas))
                {
                    LogSystem.Warn("Rollback du lieu HIS_HEALTH_VACCINATION that bai, can kiem tra lai." + LogUtil.TraceData("beforeUpdateDatas", this.beforeUpdateDatas));
                }
                this.beforeUpdateDatas = null;
            }
        }
    }
}
