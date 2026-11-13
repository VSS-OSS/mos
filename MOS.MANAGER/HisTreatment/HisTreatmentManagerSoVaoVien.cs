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
        public ApiResultObject<HanhChinhSoVaoVienSDO> GetHanhChinhSoVaoVien(string sovaovien)
        {
            ApiResultObject<HanhChinhSoVaoVienSDO> result = null;
            try
            {
                HanhChinhSoVaoVienSDO resultData = null;
                resultData = new HisTreatmentGet(param).GetHanhChinhSoVaoVien(sovaovien);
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
