using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment
{
    public partial class HisTreatmentManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<GiuongHienDienSDO>> GetGiuongHienDien()
        {
            ApiResultObject<List<GiuongHienDienSDO>> result = null;
            try
            {
                List<GiuongHienDienSDO> resultData = null;
                resultData = new HisTreatmentGet(param).GetGiuongHienDien();
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }
    }
}
