using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HDBankRegister
{
    class BenhNhanGet : BusinessBase
    {
        public BenhNhanGet()
            : base()
        {

        }

        public BenhNhanGet(CommonParam param)
            : base(param)
        {

        }

        internal TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN> Get(string SO_GTTT, string LOAI_GTTT, string DIEN_THOAI)
        {
            try
            {
                TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN> result = null;

                HisPatientAdvanceFilter filter = new HisPatientAdvanceFilter();
                filter.PHONE__EXACT = DIEN_THOAI;
                switch (LOAI_GTTT)
                {
                    case "CCCD":
                        filter.CCCD_NUMBER__EXACT = SO_GTTT;
                        break;
                    case "CMND":
                        filter.CMND_NUMBER__EXACT = SO_GTTT;
                        break;
                    case "BHYT":
                        filter.HEIN_CARD_NUMBER__EXACT = SO_GTTT;
                        break;
                    default:
                        filter.PATIENT_CODE__EXACT = SO_GTTT;
                        break;
                }

                List<HisPatientSDO> datas = new HisPatientGet(param).GetSdoAdvance(filter);
                if (IsNotNullOrEmpty(datas))
                {
                    HisPatientSDO data = null;
                    if (datas.Count == 1)
                    {
                        data = datas.FirstOrDefault();
                    }
                    else if (!String.IsNullOrWhiteSpace(DIEN_THOAI))
                    {
                        data = datas.Where(o => o.PHONE == DIEN_THOAI || o.MOBILE == DIEN_THOAI).FirstOrDefault();
                    }

                    if (IsNotNull(data))
                    {
                        result = new TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>();
                        result.code = "000";
                        result.message = "success";
                        result.data = MakeThongTinBenhNhan(data);
                    }
                    else
                    {
                        result = new TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>();
                        result.code = "404";
                        result.message = "Không tìm thấy";
                    }
                }
                else
                {
                    result = new TDO.HDBankResultTDO<TDO.THONGTINBENHNHAN>();
                    result.code = "404";
                    result.message = "Không tìm thấy";
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        private TDO.THONGTINBENHNHAN MakeThongTinBenhNhan(HisPatientSDO data)
        {
            try
            {
                TDO.THONGTINBENHNHAN result = new TDO.THONGTINBENHNHAN();
                result.MA_BN = data.PATIENT_CODE;
                result.HO_TEN = data.VIR_PATIENT_NAME;
                result.HO_BN = data.LAST_NAME;
                result.TEN_BN = data.FIRST_NAME;
                result.MATINH_CUTRU = data.PROVINCE_CODE;
                result.MAHUYEN_CU_TRU = data.DISTRICT_CODE;
                result.MAXA_CU_TRU = data.COMMUNE_CODE;
                result.MA_DANTOC = data.ETHNIC_CODE;
                result.MA_QUOCTICH = data.MPS_NATIONAL_CODE;
                result.MA_NGHE_NGHIEP = data.CAREER_CODE;
                result.DIA_CHI = data.ADDRESS;
                DateTime? dob = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.DOB);
                result.NGAY_SINH = dob.HasValue ? dob.Value.ToString("yyyy-MM-dd") : null;
                if (data.GENDER_ID != null && data.GENDER_ID > 0) result.GIOI_TINH = (int)data.GENDER_ID;

                result.NHOM_MAU = data.BLOOD_ABO_CODE + data.BLOOD_RH_CODE;
                result.EMAIL = data.EMAIL;
                result.DIEN_THOAI = data.PHONE ?? data.MOBILE;
                result.MA_DINH_DANH = data.PATIENT_CODE;
                result.MA_THE_BHYT = data.HeinCardNumber;
                result.MA_DKBD = data.HeinMediOrgCode;
                result.SO_GTTT = data.CCCD_NUMBER;

                DateTime? heinCardFromTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.HeinCardFromTime ?? 0);
                result.GT_THE_TU = heinCardFromTime.HasValue ? heinCardFromTime.Value.ToString("yyyy-MM-dd") : null;

                DateTime? heinCardToTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.HeinCardToTime ?? 0);
                result.GT_THE_DEN = heinCardToTime.HasValue ? heinCardToTime.Value.ToString("yyyy-MM-dd") : null;

                return result;
            }
            catch (Exception ex)
            {

                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
