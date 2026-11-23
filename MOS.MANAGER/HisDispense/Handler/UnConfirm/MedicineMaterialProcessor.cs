using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisDispense.Handler.UnConfirm
{
    class MedicineMaterialProcessor : BusinessBase
    {
        internal MedicineMaterialProcessor()
            : base()
        {

        }

        internal MedicineMaterialProcessor(CommonParam param)
            : base()
        {
            
        }

        internal bool Run(HIS_IMP_MEST_MEDICINE impMestMedicine, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                string item = "DELETE HIS_MEDICINE_MATERIAL WHERE MEDICINE_ID = :" + SqlBind.AddP(sqlParams, impMestMedicine.MEDICINE_ID);
                sqls.Add(item);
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
