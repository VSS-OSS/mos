using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMedicineBean.Handle
{
    class HisMedicineBeanLock : BusinessBase
    {
        private List<long> recentMedicineBeanIds;

        internal HisMedicineBeanLock()
            : base()
        {

        }

        internal HisMedicineBeanLock(CommonParam paramLock)
            : base(paramLock)
        {

        }

        /// <summary>
        /// Cap nhat toan bo danh sach thanh khoa
        /// </summary>
        /// <param name="listData"></param>
        /// <returns></returns>
        internal bool Run(List<long> ids)
        {
            if (IsNotNullOrEmpty(ids))
            {
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 0, IS_USE = 1 WHERE " + SqlBind.AddIn(ps, "ID", ids);
                if (!DAOWorker.SqlDAO.Execute(query, ps))
                {
                    LogSystem.Error("lock medicine_bean that bai");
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
                    string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1 WHERE " + SqlBind.AddIn(ps, "ID", this.recentMedicineBeanIds);
                    if (!DAOWorker.SqlDAO.Execute(query, ps))
                    {
                        LogSystem.Warn("Rollback lock medicine_bean that bai");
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
