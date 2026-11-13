using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServ
{
    public partial class HisSereServDAO : EntityBase
    {
        /// <summary>
        /// Lay danh sach dich vu Giai phau benh phuc vu man hinh
        /// "Xu ly giai phau benh" (danh sach BN cho lam Giai phau benh).
        /// </summary>
        public List<V_HIS_SERE_SERV_GPBL> GetViewGpbl(HisSereServSO search, CommonParam param)
        {
            List<V_HIS_SERE_SERV_GPBL> result = new List<V_HIS_SERE_SERV_GPBL>();

            #region Logging Input Data
            try
            {
                Input = Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            #endregion

            try
            {
                result = GetWorker.GetViewGpbl(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            #region Logging
            if (param.HasException)
            {
                LogInOut();
            }
            #endregion

            return result;
        }
    }
}
