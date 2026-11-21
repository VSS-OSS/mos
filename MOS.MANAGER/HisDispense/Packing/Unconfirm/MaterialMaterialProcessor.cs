using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisDispense.Packing.Unconfirm
{
    class MaterialMaterialProcessor : BusinessBase
    {
        internal MaterialMaterialProcessor()
            : base()
        {

        }

        internal MaterialMaterialProcessor(CommonParam param)
            : base()
        {

        }

        internal bool Run(HIS_IMP_MEST_MATERIAL impMestMaterial, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                string item = "DELETE HIS_MATERIAL_MATERIAL WHERE MATERIAL_ID = :" + SqlBind.AddP(sqlParams, impMestMaterial.MATERIAL_ID);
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
