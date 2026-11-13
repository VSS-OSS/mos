using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;

namespace MOS.MANAGER.HisMedicineBean
{
    public partial class HisMedicineBeanManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_MEDICINE_BEAN_1>> GetView1(HisMedicineBeanView1FilterQuery filter)
        {
            ApiResultObject<List<V_HIS_MEDICINE_BEAN_1>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_MEDICINE_BEAN_1> resultData = null;
                if (valid)
                {
                    resultData = new HisMedicineBeanGet(param).GetView1(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }
    }
}
