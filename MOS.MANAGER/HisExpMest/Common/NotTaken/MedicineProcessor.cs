using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMedicineBean;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.Common.NotTaken
{
    class MedicineProcessor : BusinessBase
    {
        internal MedicineProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> medicines, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(medicines))
                {
                    string item = DAOWorker.SqlDAO.AddInClause(medicines.Select((HIS_EXP_MEST_MEDICINE s) => s.ID).ToList(), "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL WHERE MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, expMest.MEDI_STOCK_ID) + " AND %IN_CLAUSE% ", "EXP_MEST_MEDICINE_ID");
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
