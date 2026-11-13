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
using MOS.MANAGER.HisGender;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.Exam.Register.Dkk;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisServiceReq;
using SDA.EFMODEL.DataModels;
using MOS.MANAGER.Config;

namespace MOS.MANAGER.HDBankRegister
{
    class DangKyKCB : BusinessBase
    {
        public DangKyKCB()
            : base()
        {

        }

        public DangKyKCB(CommonParam param)
            : base(param)
        {

        }

        internal TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA> Run(TDO.DANGKYKCB dangky)
        {
            TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA> result = new TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA>();
            HisExamRegisterDkkSDO hisExamRegisterDkkSDO = new HisExamRegisterDkkSDO();
            try
            {
                bool valid = true;
                HIS_GENDER gender = null;
                V_HIS_SERVICE_ROOM serviceRoom = null;
                HIS_PATIENT_TYPE patientType = null;
                HIS_PATIENT patient = null;

                RegisterCheck check = new RegisterCheck(param);
                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(dangky);
                valid = valid && check.VerifyThongTinBenhNhan(dangky, ref patient);
                valid = valid && check.VerifyGioiTinh(dangky, ref gender);
                valid = valid && check.VerifyDichVu(dangky, ref serviceRoom);
                valid = valid && check.VerifyDoiTuong(dangky, ref patientType);
                if (valid)
                {
                    hisExamRegisterDkkSDO = MakeDataDangKyKham(dangky, gender, serviceRoom, patientType, patient);
                    HisServiceReqExamRegisterResultSDO resultDKK = new HisServiceReqExamRegisterResultSDO();
                    if (!new HisServiceReqExamRegisterDkk(param).Run(hisExamRegisterDkkSDO, false, ref resultDKK))
                    {
                        return MakeDataResultFail();
                    }
                    MakeDataResult(dangky, resultDKK, ref result);
                    return result;
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return MakeDataResultFail();
            }
        }

        private TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA> MakeDataResultFail()
        {
            TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA> res = new TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA>();
            res.code = "999";
            res.message = String.Join(",", param.Messages);
            return res;
        }

        private void MakeDataResult(TDO.DANGKYKCB dangky, HisServiceReqExamRegisterResultSDO resultDKK, ref TDO.HDBankResultTDO<TDO.DANGKYKCBKETQUA> result)
        {
            try
            {
                result.code = "000";
                result.message = "Đăng ký khám thành công";
                result.data = new TDO.DANGKYKCBKETQUA();
                AutoMapper.Mapper.CreateMap<TDO.THONGTINBENHNHAN, TDO.THONGTINBENHNHAN>();
                result.data.THONG_TIN_BENH_NHAN = new TDO.THONGTINBENHNHAN();
                result.data.THONG_TIN_BENH_NHAN = AutoMapper.Mapper.Map<TDO.THONGTINBENHNHAN>(dangky.THONG_TIN_BENH_NHAN);
                result.data.THONG_TIN_BENH_NHAN.ID_BN = resultDKK.HisPatientProfile.HisPatient.PATIENT_CODE;
                result.data.THONG_TIN_BENH_NHAN.MA_BN = resultDKK.HisPatientProfile.HisPatient.PATIENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN = new TDO.THONGTINTIEPNHAN();
                result.data.THONG_TIN_TIEP_NHAN.ID_LK = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN.MA_LK = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                //result.data.THONG_TIN_TIEP_NHAN.MA_VV = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN.NGAY_RA = resultDKK.HisPatientProfile.HisTreatment.OUT_TIME != null ? resultDKK.HisPatientProfile.HisTreatment.OUT_TIME.ToString().Substring(0, 12) : "";
                result.data.THONG_TIN_TIEP_NHAN.NGAY_VAO = resultDKK.HisPatientProfile.HisTreatment.IN_TIME.ToString().Substring(0, 12);
                result.data.THONG_TIN_TIEP_NHAN.NGAY_VAO_NOI_TRU = resultDKK.HisPatientProfile.HisTreatment.CLINICAL_IN_TIME != null ? resultDKK.HisPatientProfile.HisTreatment.CLINICAL_IN_TIME.ToString().Substring(0, 12) : "";

                //Tu thong tin kham chinh lay ra THONG_TIN_DANG_KY
                V_HIS_SERVICE_REQ serviceReq = resultDKK.ServiceReqs != null && resultDKK.ServiceReqs.Count > 0 ? resultDKK.ServiceReqs.Where(o => o.IS_MAIN_EXAM == 1).FirstOrDefault() : null;
                if (serviceReq != null)
                {
                    result.data.THONG_TIN_TIEP_NHAN.TRANG_THAI_LK = serviceReq.SERVICE_REQ_STT_ID;
                    result.data.THONG_TIN_TIEP_NHAN.STT_LK = serviceReq.NUM_ORDER.Value;
                }
                result.data.THONG_TIN_DANG_KY = new TDO.THONGTINDANGKY();
                result.data.THONG_TIN_DANG_KY.ID_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                result.data.THONG_TIN_DANG_KY.MA_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                //result.data.THONG_TIN_DANG_KY.TEN_DANG_KY
                result.data.THONG_TIN_DANG_KY.MO_TA_DANG_KY = serviceReq.DESCRIPTION;
                //result.data.THONG_TIN_DANG_KY.NGAY_DANG_KY = Inventec.Common.DateTime.Convert.TimeNumberToDateString(serviceReq.INTRUCTION_DATE);
                DateTime? INTRUCTION_DATE = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReq.INTRUCTION_DATE);
                result.data.THONG_TIN_DANG_KY.NGAY_DANG_KY = INTRUCTION_DATE.HasValue ? INTRUCTION_DATE.Value.ToString("yyyy-MM-dd") : null;
                

                result.data.THONG_TIN_DANG_KY.TRANG_THAI_DANG_KY = serviceReq.SERVICE_REQ_STT_ID;
                if (resultDKK.SereServs != null && resultDKK.SereServs.Count > 0)
                {
                    result.data.THONG_TIN_DANG_KY.DON_GIA_DANG_KY = resultDKK.SereServs.Sum(o => o.PRICE);
                    result.data.THONG_TIN_DANG_KY.CHI_TIET_DANG_KY = new List<TDO.CHITIETDANGKY>();
                    foreach (var item in resultDKK.SereServs)
                    {
                        TDO.CHITIETDANGKY ct = new TDO.CHITIETDANGKY();
                        ct.ID_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                        ct.ID_CHI_TIET_DK = item.TDL_SERVICE_REQ_CODE;
                        ct.ID_PHONG_KHAM = item.TDL_SERVICE_CODE;
                        ct.TEN_PHONG_KHAM = item.TDL_SERVICE_NAME;
                        ct.LOAI_DICH_VU = item.SERVICE_TYPE_NAME;
                        ct.DON_VI = item.SERVICE_UNIT_NAME;
                        ct.SO_LUONG = item.AMOUNT;
                        ct.DVT = item.SERVICE_UNIT_NAME;
                        ct.DON_GIA = item.PRICE;
                        if (resultDKK.ServiceReqs != null && resultDKK.ServiceReqs.Count > 0)
                        {
                            ct.TRANG_THAI = resultDKK.ServiceReqs.Where(o => o.ID == item.SERVICE_REQ_ID).FirstOrDefault().SERVICE_REQ_STT_ID;
                        }
                        result.data.THONG_TIN_DANG_KY.CHI_TIET_DANG_KY.Add(ct);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private HisExamRegisterDkkSDO MakeDataDangKyKham(TDO.DANGKYKCB dangky, HIS_GENDER gender, V_HIS_SERVICE_ROOM serviceRoom, HIS_PATIENT_TYPE patientType, HIS_PATIENT patient)
        {
            try
            {
                V_HIS_SERVICE_ROOM sRoom = new V_HIS_SERVICE_ROOM();
                HisExamRegisterDkkSDO hisExamRegisterDkkSDO = new HisExamRegisterDkkSDO();
                hisExamRegisterDkkSDO.Address = dangky.THONG_TIN_BENH_NHAN.DIA_CHI;
                hisExamRegisterDkkSDO.BhytAddress = dangky.THONG_TIN_BENH_NHAN.DIA_CHI;
                hisExamRegisterDkkSDO.BhytNumber = dangky.THONG_TIN_BENH_NHAN.MA_THE_BHYT;
                hisExamRegisterDkkSDO.BhytFromTime = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.GT_THE_TU) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.GT_THE_TU)) : null;
                hisExamRegisterDkkSDO.BhytToTime = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.GT_THE_DEN) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.GT_THE_DEN)) : null;
                hisExamRegisterDkkSDO.CccdNumber = dangky.THONG_TIN_BENH_NHAN.SO_GTTT;
                hisExamRegisterDkkSDO.Dob = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.NGAY_SINH) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.NGAY_SINH)).Value : 0;
                hisExamRegisterDkkSDO.Email = dangky.THONG_TIN_BENH_NHAN.EMAIL;
                hisExamRegisterDkkSDO.EthnicCode = dangky.THONG_TIN_BENH_NHAN.MA_DANTOC;
                hisExamRegisterDkkSDO.FirstName = dangky.THONG_TIN_BENH_NHAN.TEN_BN;
                hisExamRegisterDkkSDO.GenderCode = IsNotNull(gender) ? gender.GENDER_CODE : null;

                if (!String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MAXA_CU_TRU))
                {
                    SDA_COMMUNE commune = SdaCFG.COMMUNE_DATA.Where(o => o.COMMUNE_CODE == dangky.THONG_TIN_BENH_NHAN.MAXA_CU_TRU).FirstOrDefault();
                    hisExamRegisterDkkSDO.CommuneCode = IsNotNull(commune) ? commune.COMMUNE_CODE : null;
                    hisExamRegisterDkkSDO.CommuneName = IsNotNull(commune) ? commune.COMMUNE_NAME : null;
                }
                if (!String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MAHUYEN_CU_TRU))
                {
                    SDA_DISTRICT district = SdaCFG.DISTRICT_DATA.Where(o => o.DISTRICT_CODE == dangky.THONG_TIN_BENH_NHAN.MAHUYEN_CU_TRU).FirstOrDefault();
                    hisExamRegisterDkkSDO.DistrictCode = IsNotNull(district) ? district.DISTRICT_CODE : null;
                    hisExamRegisterDkkSDO.DistrictName = IsNotNull(district) ? district.DISTRICT_NAME : null;
                }
                if (!String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MATINH_CUTRU))
                {
                    SDA_PROVINCE province = SdaCFG.PROVINCE_DATA.Where(o => o.PROVINCE_CODE == dangky.THONG_TIN_BENH_NHAN.MATINH_CUTRU).FirstOrDefault();
                    hisExamRegisterDkkSDO.ProvinceCode = IsNotNull(province) ? province.PROVINCE_CODE : null;
                    hisExamRegisterDkkSDO.ProvinceName = IsNotNull(province) ? province.PROVINCE_NAME : null;
                }

                //hisExamRegisterDkkSDO.HospitalCode = 
                if (hisExamRegisterDkkSDO.Dob.ToString().Length == 4)
                {
                    hisExamRegisterDkkSDO.IsHasNotDayDob = 1;
                }
                hisExamRegisterDkkSDO.LastName = dangky.THONG_TIN_BENH_NHAN.HO_BN;
                hisExamRegisterDkkSDO.MediOrgCode = dangky.THONG_TIN_BENH_NHAN.MA_DKBD;
                //hisExamRegisterDkkSDO.PatientAvatar 
                hisExamRegisterDkkSDO.PatientId = IsNotNull(patient) ? patient.ID : 0;
                hisExamRegisterDkkSDO.PatientTypeCode = IsNotNull(patientType) ? patientType.PATIENT_TYPE_CODE : null;
                hisExamRegisterDkkSDO.Phone = dangky.THONG_TIN_BENH_NHAN.DIEN_THOAI;
                //hisExamRegisterDkkSDO.RegisterDate 
                //if (dangky.THONG_TIN_DICH_VU.ID_KHUNG_THOI_GIAN != null && dangky.THONG_TIN_DICH_VU.ID_KHUNG_THOI_GIAN > 0)
                hisExamRegisterDkkSDO.RegisterReason = dangky.THONG_TIN_BENH_NHAN.LY_DO_VNT;
                //sRoom = this.getRoomExcuteByServiceDepartment(dangky.THONG_TIN_DICH_VU.ID_PHONG_KHAM, dangky.THONG_TIN_DICH_VU.ID_KHOA);
                //hisExamRegisterDkkSDO.RoomCode = IsNotNull(gender) ? gender.GENDER_CODE : null; ;
                hisExamRegisterDkkSDO.RequestRoomId = IsNotNull(serviceRoom) ? serviceRoom.ROOM_ID : 0;
                hisExamRegisterDkkSDO.ServiceCode = dangky.THONG_TIN_DICH_VU.ID_PHONG_KHAM;
                //Tu thong tin khoa va dich vu lay thong tin phong

                hisExamRegisterDkkSDO.MpsNationalCode = dangky.THONG_TIN_BENH_NHAN.MA_QUOCTICH;
                hisExamRegisterDkkSDO.CareerCode = dangky.THONG_TIN_BENH_NHAN.MA_NGHE_NGHIEP;

                return hisExamRegisterDkkSDO;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
