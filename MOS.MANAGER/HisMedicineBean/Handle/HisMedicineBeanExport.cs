using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMedicineBean.Handle
{
    class HisMedicineBeanExport : BusinessBase
    {
        internal HisMedicineBeanExport()
            : base()
        {
        }

        internal HisMedicineBeanExport(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        internal string GenSql(List<long> expMestMedicineIds, long mediStockId, Dictionary<string, object> sqlParams)
        {
            try
            {
                if (IsNotNullOrEmpty(expMestMedicineIds))
                {
                    //Bind ca MEDI_STOCK_ID va IN-list ID; thu tu AddP = thu tu xuat hien trong text
                    string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, MEDI_STOCK_ID = NULL, EXP_MEST_MEDICINE_ID = NULL WHERE MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, mediStockId);
                    query += " AND " + SqlBind.AddIn(sqlParams, "EXP_MEST_MEDICINE_ID", expMestMedicineIds);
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
