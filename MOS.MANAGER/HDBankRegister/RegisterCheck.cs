using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisGender;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceRoom;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HDBankRegister
{
    class RegisterCheck : BusinessBase
    {
        public RegisterCheck()
            : base()
        {

        }

        public RegisterCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(TDO.DANGKYKCB data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNull(data.THONG_TIN_BENH_NHAN)) throw new ArgumentNullException("data.THONG_TIN_BENH_NHAN");
                if (!IsNotNull(data.THONG_TIN_DICH_VU)) throw new ArgumentNullException("data.THONG_TIN_DICH_VU");
                if (String.IsNullOrWhiteSpace(data.THONG_TIN_DICH_VU.ID_PHONG_KHAM)) throw new ArgumentNullException("data.THONG_TIN_DICH_VU.ID_PHONG_KHAM");
                if (String.IsNullOrWhiteSpace(data.THONG_TIN_DICH_VU.ID_KHOA)) throw new ArgumentNullException("data.THONG_TIN_DICH_VU.ID_KHOA");
                if (String.IsNullOrWhiteSpace(data.ID_LOAI_KHAM)) throw new ArgumentNullException("data.ID_LOAI_KHAM");
                if (String.IsNullOrWhiteSpace(data.THONG_TIN_BENH_NHAN.SO_GTTT)) throw new ArgumentNullException("data.THONG_TIN_BENH_NHAN.SO_GTTT");
                if (data.THONG_TIN_BENH_NHAN.GIOI_TINH == null || data.THONG_TIN_BENH_NHAN.GIOI_TINH <= 0) throw new ArgumentNullException("data.THONG_TIN_BENH_NHAN.GIOI_TINH");

            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyThongTinBenhNhan(TDO.DANGKYKCB data, ref HIS_PATIENT patient)
        {
            bool valid = true;
            try
            {
                if (!String.IsNullOrWhiteSpace(data.THONG_TIN_BENH_NHAN.MA_BN))
                {
                    HisPatientAdvanceFilter filter = new HisPatientAdvanceFilter();
                    patient = new HisPatientGet(param).GetByCode(data.THONG_TIN_BENH_NHAN.MA_BN);
                    if (patient == null)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_MaBNKhongChinhXac);
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Thong tin benh nhan khong dung");
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyGioiTinh(TDO.DANGKYKCB data, ref HIS_GENDER gender)
        {
            bool valid = true;
            try
            {
                gender = HisGenderCFG.DATA.Where(o => o.ID == data.THONG_TIN_BENH_NHAN.GIOI_TINH).FirstOrDefault(); 
                if (gender == null)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_GioiTinhKhongChinhXac);
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Thong tin benh nhan khong dung");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyKhoa(TDO.DANGKYKCB data, ref HIS_DEPARTMENT department)
        {
            bool valid = true;
            try
            {
                department = HisDepartmentCFG.DATA.Where(o => o.DEPARTMENT_CODE == data.THONG_TIN_DICH_VU.ID_KHOA).FirstOrDefault();
                if (department == null)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_KhoaKhongChinhXac);
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Thong tin khoa khong dung");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyDichVu(TDO.DANGKYKCB data, ref V_HIS_SERVICE_ROOM serviceRoom)
        {
            bool valid = true;
            try
            {
                List<V_HIS_SERVICE_ROOM> lstServiceRoom = new List<V_HIS_SERVICE_ROOM>();
                HisServiceRoomViewFilterQuery filter = new HisServiceRoomViewFilterQuery();
                filter.SERVICE_CODE = data.THONG_TIN_DICH_VU.ID_PHONG_KHAM;
                filter.DEPARTMENT_CODE = data.THONG_TIN_DICH_VU.ID_KHOA;
                filter.IS_ACTIVE = 1;
                lstServiceRoom = new HisServiceRoomGet(param).GetView(filter);
                if (!IsNotNullOrEmpty(lstServiceRoom))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_KhongLayDuocDichVu);
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Thong tin khoa khong dung");
                }
                serviceRoom = new V_HIS_SERVICE_ROOM();
                serviceRoom = lstServiceRoom.FirstOrDefault();
                return true;
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyDoiTuong(TDO.DANGKYKCB data, ref HIS_PATIENT_TYPE patientType)
        {
            bool valid = true;
            try
            {
                patientType = HisPatientTypeCFG.DATA.Where(o => o.PATIENT_TYPE_CODE == data.ID_LOAI_KHAM).FirstOrDefault();
                if (patientType == null)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_DoiTuongKhongChinhXac);
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Thong tin doi tuong khong dung");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
