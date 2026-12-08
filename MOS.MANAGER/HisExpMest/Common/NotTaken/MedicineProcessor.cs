using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMedicineBean;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(medicines))
                {
                    //AddP truoc AddIn: dung thu tu placeholder trong cau
                    string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL WHERE MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, expMest.MEDI_STOCK_ID) + " AND " + SqlBind.AddIn(sqlParams, "EXP_MEST_MEDICINE_ID", medicines.Select(s => s.ID).ToList());
                    sqls.Add(query);
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
