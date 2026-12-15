using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceReq.Exam.Register.Dkk;
using MOS.SDO;
using MOS.TDO;
using SDA.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.KioskRegister
{
    /// <summary>
    /// Thong tin 1 phong kham / dich vu can dang ky (da duoc resolve tu ma sang du lieu danh muc)
    /// </summary>
    class KioskDichVuDangKyADO
    {
        public TDO.KIOSKTHONGTINDICHVU Input { get; set; }
        public V_HIS_ROOM Room { get; set; }
        public V_HIS_SERVICE Service { get; set; }
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// Dang ky KCB nhieu phong kham / nhieu dich vu.
    /// Di vao dung luong xu ly cua api HisServiceReq/ExamRegister:
    /// HisServiceReqExamRegisterDkk.Run -> HisServiceReqExamRegister.Create(ServiceReqDetails)
    /// </summary>
    partial class DangKyKCB : BusinessBase
    {
        internal TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2> RunV2(TDO.KIOSKDANGKYKCBV2 dangky)
        {
            TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2> result = new TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2>();
            try
            {
                bool valid = true;
                HIS_GENDER gender = null;
                HIS_PATIENT_TYPE patientType = null;
                HIS_PATIENT patient = null;
                List<KioskDichVuDangKyADO> dichVus = null;
                KioskRegisterCheck check = new KioskRegisterCheck(param);
                string qrCode = null;
                string transReqCode = null;
                string treatmentCode = null;

                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyDanhSachDichVu(dangky, ref dichVus);
                if (!valid)
                {
                    return MakeDataResultFailV2();
                }

                //Dung lai toan bo nghiep vu kiem tra cua api dangky-kcb (dich vu dai dien la phan tu dau tien)
                TDO.KIOSKDANGKYKCB dangkyBase = this.ToDangKyKcb(dangky, dichVus);
                valid = valid && check.VerifyRequireField(dangkyBase);
                valid = valid && check.VerifyDoiTuong(dangkyBase, ref patientType);
                valid = valid && check.VerifyGioiTinh(dangkyBase, ref gender);
                valid = valid && check.VerifyThongTinBenhNhan(dangkyBase, patientType, gender, ref patient);
                if (patient != null && !new HisPatientGet().KioskGetPreviousDebtTreatment(patient.ID, ref treatmentCode))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_BenhNhanConNoVienPhi, treatmentCode);
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return MakeDataResultFailV2();
                }

                if (!valid)
                {
                    return MakeDataResultFailV2();
                }

                HisExamRegisterDkkSDO hisExamRegisterDkkSDO = this.MakeDataDangKyKhamV2(dangky, dangkyBase, dichVus, gender, patientType, patient);
                HisServiceReqExamRegisterResultSDO resultDKK = new HisServiceReqExamRegisterResultSDO();
                if (!new HisServiceReqExamRegisterDkk(param).Run(hisExamRegisterDkkSDO, false, ref resultDKK))
                {
                    return MakeDataResultFailV2();
                }

                //xu ly tao qr (dung chung voi api dangky-kcb)
                this.QrGenerate(resultDKK, ref qrCode, ref transReqCode);

                //tra ket qua
                this.MakeDataResultV2(dangky, resultDKK, qrCode, transReqCode, ref result);
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Chuyen request V2 ve dang request cu de tai su dung cac ham verify thong tin benh nhan/doi tuong
        /// </summary>
        private TDO.KIOSKDANGKYKCB ToDangKyKcb(TDO.KIOSKDANGKYKCBV2 dangky, List<KioskDichVuDangKyADO> dichVus)
        {
            KioskDichVuDangKyADO first = dichVus.FirstOrDefault();
            return new TDO.KIOSKDANGKYKCB()
            {
                THONG_TIN_BENH_NHAN = dangky.THONG_TIN_BENH_NHAN,
                THONG_TIN_DICH_VU = first != null ? first.Input : null,
                ID_LOAI_KHAM = dangky.ID_LOAI_KHAM,
                DU_PHONG = dangky.DU_PHONG,
                SO_GIAY_CHUYEN_TUYEN = dangky.SO_GIAY_CHUYEN_TUYEN,
                MA_BENH_CHUYEN_TUYEN = dangky.MA_BENH_CHUYEN_TUYEN,
                DON_VI_CHUYEN_TUYEN = dangky.DON_VI_CHUYEN_TUYEN,
                BN_UU_TIEN = dangky.BN_UU_TIEN,
                BN_THU_SAU = dangky.BN_THU_SAU,
                BN_MAN_TINH = dangky.BN_MAN_TINH,
                BN_LAO = dangky.BN_LAO,
                BN_HIV = dangky.BN_HIV,
                BN_CAPD = dangky.BN_CAPD
            };
        }

        private HisExamRegisterDkkSDO MakeDataDangKyKhamV2(TDO.KIOSKDANGKYKCBV2 dangky, TDO.KIOSKDANGKYKCB dangkyBase, List<KioskDichVuDangKyADO> dichVus, HIS_GENDER gender, HIS_PATIENT_TYPE patientType, HIS_PATIENT patient)
        {
            try
            {
                //Phong yeu cau (request room) la phong kham dau tien trong danh sach
                KioskDichVuDangKyADO first = dichVus.FirstOrDefault();
                V_HIS_ROOM hisRoom = first != null ? first.Room : null;

                //Tai su dung toan bo nghiep vu map thong tin benh nhan cua api dangky-kcb
                HisExamRegisterDkkSDO sdo = this.MakeDataDangKyKham(dangkyBase, gender, hisRoom, patientType, patient);

                //Bo sung d/s y lenh: moi phan tu la 1 phong kham + 1 dich vu.
                //HisServiceReqExamRegister.Create se tu tach thanh nhieu HIS_SERVICE_REQ theo phong xu ly
                sdo.ServiceReqDetails = new List<ServiceReqDetailSDO>();
                foreach (KioskDichVuDangKyADO item in dichVus)
                {
                    ServiceReqDetailSDO detail = new ServiceReqDetailSDO();
                    detail.Amount = item.Amount;
                    detail.ServiceId = item.Service != null ? item.Service.ID : 0;
                    detail.PatientTypeId = patientType.ID;
                    detail.RoomId = item.Room.ID;
                    sdo.ServiceReqDetails.Add(detail);
                }
                return sdo;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2> MakeDataResultFailV2()
        {
            TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2> res = new TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2>();
            res.code = "999";
            res.message = String.Join(",", param.Messages);
            return res;
        }

        private void MakeDataResultV2(TDO.KIOSKDANGKYKCBV2 dangky, HisServiceReqExamRegisterResultSDO resultDKK, string qrCode, string transReqCode, ref TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUAV2> result)
        {
            try
            {
                result.code = "000";
                result.message = "Đăng ký khám thành công";
                result.data = new TDO.KIOSKDANGKYKCBKETQUAV2();

                AutoMapper.Mapper.CreateMap<TDO.KIOSKTHONGTINBENHNHAN, TDO.KIOSKTHONGTINBENHNHAN>();
                result.data.THONG_TIN_BENH_NHAN = AutoMapper.Mapper.Map<TDO.KIOSKTHONGTINBENHNHAN>(dangky.THONG_TIN_BENH_NHAN);
                result.data.THONG_TIN_BENH_NHAN.ID_BN = resultDKK.HisPatientProfile.HisPatient.PATIENT_CODE;
                result.data.THONG_TIN_BENH_NHAN.MA_BN = resultDKK.HisPatientProfile.HisPatient.PATIENT_CODE;

                result.data.THONG_TIN_TIEP_NHAN = new TDO.KIOSKTHONGTINTIEPNHAN();
                result.data.THONG_TIN_TIEP_NHAN.ID_LK = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN.MA_LK = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN.NGAY_RA = resultDKK.HisPatientProfile.HisTreatment.OUT_TIME != null ? resultDKK.HisPatientProfile.HisTreatment.OUT_TIME.ToString().Substring(0, 12) : "";
                result.data.THONG_TIN_TIEP_NHAN.NGAY_VAO = resultDKK.HisPatientProfile.HisTreatment.IN_TIME.ToString().Substring(0, 12);
                result.data.THONG_TIN_TIEP_NHAN.NGAY_VAO_NOI_TRU = resultDKK.HisPatientProfile.HisTreatment.CLINICAL_IN_TIME != null ? resultDKK.HisPatientProfile.HisTreatment.CLINICAL_IN_TIME.ToString().Substring(0, 12) : "";

                if (IsNotNullOrEmpty(resultDKK.ServiceReqs))
                {
                    //Thong tin tiep nhan lay tu y/c kham chinh (neu khong co thi lay y/c dau tien)
                    V_HIS_SERVICE_REQ mainServiceReq = resultDKK.ServiceReqs.Where(o => o.IS_MAIN_EXAM.HasValue && o.IS_MAIN_EXAM == 1).FirstOrDefault()
                        ?? resultDKK.ServiceReqs.FirstOrDefault();
                    if (mainServiceReq != null)
                    {
                        result.data.THONG_TIN_TIEP_NHAN.TRANG_THAI_LK = mainServiceReq.SERVICE_REQ_STT_ID;
                        result.data.THONG_TIN_TIEP_NHAN.STT_LK = mainServiceReq.NUM_ORDER.HasValue ? mainServiceReq.NUM_ORDER.Value : 0;
                    }

                    //Moi y/c dich vu (moi phong kham) tra ve 1 phan tu trong DANH_SACH_DANG_KY
                    result.data.DANH_SACH_DANG_KY = new List<TDO.KIOSKTHONGTINDANGKY>();
                    foreach (V_HIS_SERVICE_REQ serviceReq in resultDKK.ServiceReqs)
                    {
                        TDO.KIOSKTHONGTINDANGKY dangKy = new TDO.KIOSKTHONGTINDANGKY();
                        dangKy.ID_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                        dangKy.MA_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                        dangKy.MO_TA_DANG_KY = serviceReq.DESCRIPTION;
                        DateTime? intructionDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReq.INTRUCTION_DATE);
                        dangKy.NGAY_DANG_KY = intructionDate.HasValue ? intructionDate.Value.ToString("yyyy-MM-dd") : null;
                        dangKy.TRANG_THAI_DANG_KY = serviceReq.SERVICE_REQ_STT_ID;

                        List<V_HIS_SERE_SERV> sereServs = IsNotNullOrEmpty(resultDKK.SereServs)
                            ? resultDKK.SereServs.Where(o => o.SERVICE_REQ_ID == serviceReq.ID).ToList()
                            : new List<V_HIS_SERE_SERV>();

                        dangKy.DON_GIA_DANG_KY = sereServs.Sum(o => o.PRICE);
                        dangKy.CHI_TIET_DANG_KY = new List<TDO.KIOSKCHITIETDANGKY>();
                        foreach (V_HIS_SERE_SERV item in sereServs)
                        {
                            TDO.KIOSKCHITIETDANGKY ct = new TDO.KIOSKCHITIETDANGKY();
                            ct.ID_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                            ct.ID_CHI_TIET_DK = item.TDL_SERVICE_REQ_CODE;
                            V_HIS_ROOM vRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == item.TDL_EXECUTE_ROOM_ID);
                            ct.ID_PHONG_KHAM = item.TDL_SERVICE_CODE;
                            ct.TEN_PHONG_KHAM = item.TDL_SERVICE_NAME;
                            if (vRoom != null) ct.DIACHI_PHONG_KHAM = vRoom.ADDRESS;
                            ct.LOAI_DICH_VU = item.SERVICE_TYPE_NAME;
                            ct.DON_VI = item.SERVICE_UNIT_NAME;
                            ct.SO_LUONG = item.AMOUNT;
                            ct.DVT = item.SERVICE_UNIT_NAME;
                            ct.DON_GIA = item.PRICE;
                            ct.BN_THU_SAU = serviceReq.IS_NOT_REQUIRE_FEE;
                            ct.TRANG_THAI = serviceReq.SERVICE_REQ_STT_ID;
                            dangKy.CHI_TIET_DANG_KY.Add(ct);
                        }
                        result.data.DANH_SACH_DANG_KY.Add(dangKy);
                    }
                }

                result.data.THONG_TIN_THANH_TOAN = new KIOSKTHONGTINTHANHTOAN(qrCode, transReqCode);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
