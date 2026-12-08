using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMedicineBean.Handle
{
    class HisMedicineBeanUnlock : BusinessBase
    {
        private List<long> recentMedicineBeanIds;

        internal HisMedicineBeanUnlock()
            : base()
        {

        }

        internal HisMedicineBeanUnlock(CommonParam paramUnlock)
            : base(paramUnlock)
        {

        }

        /// <summary>
        /// Cap nhat toan bo danh sach thanh mo khoa
        /// </summary>
        /// <param name="listData"></param>
        /// <returns></returns>
        internal bool Run(List<long> ids)
        {
            if (IsNotNullOrEmpty(ids))
            {
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL WHERE " + SqlBind.AddIn(ps, "ID", ids);
                if (!DAOWorker.SqlDAO.Execute(query, ps))
                {
                    LogSystem.Error("unlock medicine_bean that bai");
                    return false;
                }
                this.recentMedicineBeanIds = ids; //phuc vu rollback
            }
            return true;
        }

        internal void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentMedicineBeanIds))
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 0 WHERE " + SqlBind.AddIn(ps, "ID", this.recentMedicineBeanIds);
                    if (!DAOWorker.SqlDAO.Execute(query, ps))
                    {
                        LogSystem.Warn("Rollback unlock medicine_bean that bai");
                    }
                    this.recentMedicineBeanIds = null; //tranh truong hop goi rollback 2 lan
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
