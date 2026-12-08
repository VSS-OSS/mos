using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.EFMODEL.DataModels;
using MOS.LibraryMessage;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMaterialBean.Handle
{
    /// <summary>
    /// Nghiep vu release bean theo session
    /// </summary>
    class HisMaterialBeanRelease : BusinessBase
    {
        internal HisMaterialBeanRelease()
            : base()
        {
        }

        internal HisMaterialBeanRelease(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// Tra bean. Lay toan bo cac bean tuong ung voi medi-stock-id, material-type-id, session-key truyen vao,
        /// va cap nhat is_active = 1, session_key = null
        /// </summary>
        /// <param name="mediStockId"></param>
        /// <param name="materialTypeId"></param>
        /// <param name="clientSessionKey"></param>
        /// <returns></returns>
        internal bool Release(ReleaseBeanSDO sdo)
        {
            try
            {
                //bind IN-list BeanIds tu request: chuyen ca cau sang Dictionary (thu tu them khoa = thu tu placeholder)
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string sql = null;
                if (sdo.MameId.HasValue)
                {
                    sql = "UPDATE HIS_MATERIAL_BEAN "
                        + " SET SESSION_KEY = NULL, IS_ACTIVE = 1 "
                        + " WHERE MATERIAL_ID = :" + SqlBind.AddP(ps, sdo.MameId.Value);
                }
                else
                {
                    sql = "UPDATE HIS_MATERIAL_BEAN "
                        + " SET SESSION_KEY = NULL, IS_ACTIVE = 1 "
                        + " WHERE TDL_MATERIAL_TYPE_ID = :" + SqlBind.AddP(ps, sdo.TypeId);
                }
                sql += " AND MEDI_STOCK_ID = :" + SqlBind.AddP(ps, sdo.MediStockId)
                    + " AND SESSION_KEY = :" + SqlBind.AddP(ps, SessionUtil.SessionKey(sdo.ClientSessionKey))
                    + " AND " + SqlBind.AddIn(ps, "ID", sdo.BeanIds);

                if (!DAOWorker.SqlDAO.Execute(sql, ps))
                {
                    LogSystem.Warn("Release bean that bai. sql: " + sql + LogUtil.TraceData("sdo", sdo));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Tra bean. Lay toan bo cac bean tuong ung voi session-key truyen vao,
        /// va cap nhat is_active = 1, session_key = null
        /// </summary>
        /// <param name="mediStockId"></param>
        /// <param name="materialTypeId"></param>
        /// <param name="clientSessionKey"></param>
        /// <returns></returns>
        internal bool Release(string clientSessionKey)
        {
            try
            {
                string sql = "UPDATE HIS_MATERIAL_BEAN "
                            + " SET SESSION_KEY = NULL, IS_ACTIVE = 1 "
                            + " WHERE SESSION_KEY = :param1 AND IS_ACTIVE = 0 ";
                if (!DAOWorker.SqlDAO.Execute(sql, SessionUtil.SessionKey(clientSessionKey)))
                {
                    LogSystem.Warn("Release bean that bai. sql: " + sql + LogUtil.TraceData("clientSessionKey", SessionUtil.SessionKey(clientSessionKey)));
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }
    }
}
