using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HDBankRegister
{
    public class HDBankRegisterManager : BusinessBase
    {
        public HDBankRegisterManager()
            : base()
        {

        }

        public HDBankRegisterManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>> GetBenhNhan(string SO_GTTT, string LOAI_GTTT, string DIEN_THOAI)
        {
            ApiResultObject<TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(SO_GTTT);
                valid = valid && IsNotNull(LOAI_GTTT);
                TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN> resultData = null;
                if (valid)
                {
                    resultData = new BenhNhanGet(param).Get(SO_GTTT, LOAI_GTTT, DIEN_THOAI);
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

        [Logger]
        public async Task<ApiResultObject<TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>>> bhyt(string SO_GTTT, string LOAI_GTTT, string HO_TEN, string NGAY_SINH, string GIOI_TINH)
        {
            ApiResultObject<TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(SO_GTTT);
                valid = valid && IsNotNull(LOAI_GTTT);
                valid = valid && IsNotNull(HO_TEN);
                valid = valid && IsNotNull(NGAY_SINH);
                TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN> resultData = null;
                if (valid)
                {
                    //resultData =  new BhytGet(param).Get(SO_GTTT, LOAI_GTTT, HO_TEN, NGAY_SINH, GIOI_TINH);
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

        [Logger]
        public ApiResultObject<TDO.HDBankResultTDO<List<TDO.LOAIKHAM>>> dichvutree()
        {
            ApiResultObject<TDO.HDBankResultTDO<List<TDO.LOAIKHAM>>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.HDBankResultTDO<List<TDO.LOAIKHAM>> resultData = null;
                if (valid)
                {
                    resultData = new DichVuTreeGet(param).Get();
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

        [Logger]
        public ApiResultObject<TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA>> dangkykcb(TDO.DANGKYKCB dangky)
        {
            ApiResultObject<TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA> resultData = null;
                if (valid)
                {
                    resultData = new DangKyKCB(param).Run(dangky);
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
