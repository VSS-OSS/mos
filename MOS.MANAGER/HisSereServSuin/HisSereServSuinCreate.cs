using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServSuin
{
    partial class HisSereServSuinCreate : BusinessBase
    {
        private List<HIS_SERE_SERV_SUIN> recentHisSereServSuins = new List<HIS_SERE_SERV_SUIN>();
        internal HisSereServSuinCreate()
            : base()
        {

        }

        internal HisSereServSuinCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERE_SERV_SUIN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServSuinCheck checker = new HisSereServSuinCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    result = DAOWorker.HisSereServSuinDAO.Create(data);
                    this.recentHisSereServSuins.Add(data);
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

        internal bool CreateList(List<HIS_SERE_SERV_SUIN> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServSuinCheck checker = new HisSereServSuinCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    result = DAOWorker.HisSereServSuinDAO.CreateList(listData);
                    this.recentHisSereServSuins.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSereServSuins))
            {
                if (!DAOWorker.HisSereServSuinDAO.TruncateList(this.recentHisSereServSuins))
                {
                    LogSystem.Warn("Rollback du lieu HisSereServSuin that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSereServSuins", this.recentHisSereServSuins));
                }
            }
        }
    }
}
