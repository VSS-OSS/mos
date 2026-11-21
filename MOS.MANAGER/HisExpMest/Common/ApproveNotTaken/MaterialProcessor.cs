using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.Common.ApproveNotTaken
{
    class MaterialProcessor : BusinessBase
    {
        internal MaterialProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MATERIAL> materials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(materials))
                {
                    string item = DAOWorker.SqlDAO.AddInClause(materials.Select((HIS_EXP_MEST_MATERIAL s) => s.ID).ToList(), "UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, EXP_MEST_MATERIAL_ID = NULL WHERE MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, expMest.MEDI_STOCK_ID) + " AND %IN_CLAUSE% ", "EXP_MEST_MATERIAL_ID");
                    sqls.Add(item);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
