using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.KioskRegister.QrPayment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.KioskRegister
{
    public class KioskRegisterManager : BusinessBase
    {
        public KioskRegisterManager()
            : base()
        {

        }

        public KioskRegisterManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>> GetBenhNhan(string SO_GTTT, string LOAI_GTTT, string DIEN_THOAI, string MA_THE_BHYT)
        {
            ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(SO_GTTT);
                valid = valid && IsNotNull(LOAI_GTTT);
                TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN> resultData = null;
                if (valid)
                {
                    resultData = new BenhNhanGet(param).Get(SO_GTTT, LOAI_GTTT, DIEN_THOAI, MA_THE_BHYT);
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
        public async Task<ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>>> bhyt(string SO_GTTT, string LOAI_GTTT, string HO_TEN, string NGAY_SINH, string GIOI_TINH)
        {
            ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(SO_GTTT);
                valid = valid && IsNotNull(LOAI_GTTT);
                valid = valid && IsNotNull(HO_TEN);
                valid = valid && IsNotNull(NGAY_SINH);
                TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN> resultData = null;
                if (valid)
                {
                    resultData = await new BhytGet(param).Get(SO_GTTT, LOAI_GTTT, HO_TEN, NGAY_SINH, GIOI_TINH);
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
        public ApiResultObject<TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>>> dichvutree()
        {
            ApiResultObject<TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>> resultData = null;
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
        public ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA>> dangkykcb(TDO.KIOSKDANGKYKCB dangky)
        {
            ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA> resultData = null;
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

        /// <summary>
        /// Dang ky KCB nhieu phong kham / nhieu dich vu.
        /// Di vao luong xu ly cua api HisServiceReq/ExamRegister (HisServiceReqExamRegister.Create)
        /// </summary>
        [Logger]
        public ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2>> dangkykcbv2(TDO.KIOSKDANGKYKCBV2 dangky)
        {
            ApiResultObject<TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2> resultData = null;
                if (valid)
                {
                    resultData = new DangKyKCB(param).RunV2(dangky);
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
        public ApiResultObject<TDO.KioskResultTDO<List<TDO.NGHENGHIEP>>> nghenghiep()
        {
            ApiResultObject<TDO.KioskResultTDO<List<TDO.NGHENGHIEP>>> result = null;
            try
            {
                bool valid = true;
                TDO.KioskResultTDO<List<TDO.NGHENGHIEP>> resultData = null;
                if (valid)
                {
                    resultData = new NgheNghiepGet(param).Get();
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
        public ApiResultObject<TDO.KioskResultTDO<List<TDO.KCB_BANDAU>>> kcbbd()
        {
            ApiResultObject<TDO.KioskResultTDO<List<TDO.KCB_BANDAU>>> result = null;
            try
            {
                bool valid = true;
                TDO.KioskResultTDO<List<TDO.KCB_BANDAU>> resultData = null;
                if (valid)
                {
                    resultData = new KcbBanDauGet(param).Get();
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
        public ApiResultObject<TDO.KioskResultTDO<List<TDO.KIOSKGIADICHVU>>> giadichvu()
        {
            ApiResultObject<TDO.KioskResultTDO<List<TDO.KIOSKGIADICHVU>>> result = null;
            try
            {
                bool valid = true;
                TDO.KioskResultTDO<List<TDO.KIOSKGIADICHVU>> resultData = null;
                if (valid)
                {
                    resultData = new GiaDichVuGet(param).Get();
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
        public ApiResultObject<TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT>> CheckStatusPayment(string SO_PHIEU, string MA_HO_SO)
        {
            ApiResultObject<TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(SO_PHIEU);
                valid = valid && IsNotNull(MA_HO_SO);
                TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> resultData = null;
                if (valid)
                {
                    resultData = new CheckStatusPayment(param).Run(SO_PHIEU, MA_HO_SO);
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

        public ApiResultObject<TDO.KioskResultTDO<TDO.KIOSK_QRPAYMENT_RESULT>> QrPayment(TDO.KIOSK_QRPAYMENT qrPayment)
        {
            ApiResultObject<TDO.KioskResultTDO<TDO.KIOSK_QRPAYMENT_RESULT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.KioskResultTDO<TDO.KIOSK_QRPAYMENT_RESULT> resultData = null;
                if (valid)
                {
                    resultData = new KioskQrPayment(param).Run(qrPayment);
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
        public ApiResultObject<TDO.KioskResultTDO<List<TDO.KIOSK_PHONGKHAM_COUNTER_RESULT>>> GetPhongKhamCounter(string MA_KHOA)
        {
            ApiResultObject<TDO.KioskResultTDO<List<TDO.KIOSK_PHONGKHAM_COUNTER_RESULT>>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                TDO.KioskResultTDO<List<TDO.KIOSK_PHONGKHAM_COUNTER_RESULT>> resultData = null;
                if (valid)
                {
                    resultData = new PhongKhamCounterGet(param).Get(MA_KHOA);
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
