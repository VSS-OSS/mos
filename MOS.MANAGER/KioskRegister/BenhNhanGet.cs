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

namespace MOS.MANAGER.KioskRegister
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

        internal TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN> Get(string SO_GTTT, string LOAI_GTTT, string DIEN_THOAI, string MA_THE_BHYT)
        {
            try
            {
                TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN> result = null;

                HisPatientAdvanceFilter filter = new HisPatientAdvanceFilter();
                if (!String.IsNullOrWhiteSpace(MA_THE_BHYT))
                {
                    filter.HEIN_CARD_NUMBER__EXACT = MA_THE_BHYT;
                }
                else
                {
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
                }

                List<HisPatientSDO> datas = new HisPatientGet(param).GetSdoAdvance(filter);
                if (!IsNotNullOrEmpty(datas) && !String.IsNullOrWhiteSpace(MA_THE_BHYT))
                {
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
                    datas = new HisPatientGet(param).GetSdoAdvance(filter);
                }
                if (IsNotNullOrEmpty(datas))
                {
                    HisPatientSDO data = null;
                    if (datas.Count == 1)
                    {
                        data = datas.FirstOrDefault();
                        if (!String.IsNullOrWhiteSpace(MA_THE_BHYT) && !String.IsNullOrWhiteSpace(data.CCCD_NUMBER) && LOAI_GTTT == "CCCD" && !String.IsNullOrWhiteSpace(SO_GTTT) && data.CCCD_NUMBER != SO_GTTT)
                        {
                            data = null;
                            result = new TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>();
                            result.code = "404";
                            result.message = "Số căn cước công dân không đúng với số BHYT của bệnh nhân, vui lòng cập nhật lại số CCCD đúng với số BHYT";
                        }
                    }
                    else if (!String.IsNullOrWhiteSpace(DIEN_THOAI))
                    {
                        data = datas.Where(o => o.PHONE == DIEN_THOAI || o.MOBILE == DIEN_THOAI).FirstOrDefault();
                    }
                    else data = datas.OrderByDescending(o => o.ID).FirstOrDefault();

                    if (IsNotNull(data))
                    {
                        result = new TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>();
                        result.code = "000";
                        result.message = "success";
                        result.data = MakeThongTinBenhNhan(data);
                    }
                    else
                    {
                        result = new TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>();
                        result.code = "404";
                        result.message = "Không tìm thấy";
                    }
                }
                else
                {
                    result = new TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>();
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

        private TDO.KIOSKTHONGTINBENHNHAN MakeThongTinBenhNhan(HisPatientSDO data)
        {
            try
            {
                TDO.KIOSKTHONGTINBENHNHAN result = new TDO.KIOSKTHONGTINBENHNHAN();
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
