using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMaterialBean.Handle
{
    class HisMaterialBeanExport : BusinessBase
    {
        internal HisMaterialBeanExport()
            : base()
        {
        }

        internal HisMaterialBeanExport(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        internal string GenSql(List<long> expMestMaterialIds, long mediStockId, Dictionary<string, object> sqlParams)
        {
            try
            {
                if (IsNotNullOrEmpty(expMestMaterialIds))
                {
                    //Bind ca MEDI_STOCK_ID va IN-list ID; thu tu AddP = thu tu xuat hien trong text
                    string query = "UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL, EXP_MEST_MATERIAL_ID = NULL WHERE MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, mediStockId);
                    query += " AND " + SqlBind.AddIn(sqlParams, "EXP_MEST_MATERIAL_ID", expMestMaterialIds);
                    return query;
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
