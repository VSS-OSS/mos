using AutoMapper;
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

namespace MOS.MANAGER.KioskRegister
{
    class KioskRegisterCheck : BusinessBase
    {
        public KioskRegisterCheck()
            : base()
        {

        }

        public KioskRegisterCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(TDO.KIOSKDANGKYKCB data)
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

        internal bool VerifyThongTinBenhNhan(TDO.KIOSKDANGKYKCB data, HIS_PATIENT_TYPE patientType, HIS_GENDER gender, ref HIS_PATIENT patient)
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
                        return false;
                    }
                }
                //check neu khong co the thong minh ma co the bhyt ==> tim benh nhan co the tuong ung va kiem tra thong tin ten tuoi gioi tinh.
                else if (!String.IsNullOrWhiteSpace(data.THONG_TIN_BENH_NHAN.MA_THE_BHYT) && patientType.ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                {
                    string sql = "SELECT * FROM HIS_PATIENT WHERE IS_ACTIVE=1 AND TDL_HEIN_CARD_NUMBER = :param1 ORDER BY ID DESC";
                    var lstPatient = DAOWorker.SqlDAO.GetSql<HIS_PATIENT>(sql, data.THONG_TIN_BENH_NHAN.MA_THE_BHYT);
                    foreach (var item in lstPatient)
                    {
                        try
                        {
                            long dob = !String.IsNullOrEmpty(data.THONG_TIN_BENH_NHAN.NGAY_SINH) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(data.THONG_TIN_BENH_NHAN.NGAY_SINH)).Value : 0;
                            bool validS = true;
                            validS = validS && item.DOB == dob;
                            validS = validS && item.GENDER_ID == gender.ID;
                            validS = validS && item.FIRST_NAME.Trim().ToLower() == data.THONG_TIN_BENH_NHAN.TEN_BN.Trim().ToLower();
                            validS = validS && CheckLastName(item.LAST_NAME, data.THONG_TIN_BENH_NHAN.HO_BN);
                            if (validS)
                            {
                                patient = item;
                                break;
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                //check neu khong co the thong minh ma co the CccdNumber ==> tim benh nhan co CccdNumber tuong ung va kiem tra thong tin ten tuoi gioi tinh.
                else if (!String.IsNullOrWhiteSpace(data.THONG_TIN_BENH_NHAN.SO_GTTT))
                {
                    HisPatientAdvanceFilter filterPatient = new HisPatientAdvanceFilter() { CCCD_NUMBER__EXACT = data.THONG_TIN_BENH_NHAN.SO_GTTT };
                    var lstPatient = new HisPatientGet().GetSdoAdvance(filterPatient);
                    foreach (var item in lstPatient)
                    {
                        try
                        {
                            long dob = !String.IsNullOrEmpty(data.THONG_TIN_BENH_NHAN.NGAY_SINH) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(data.THONG_TIN_BENH_NHAN.NGAY_SINH)).Value : 0;
                            bool validS = true;
                            validS = validS && item.DOB == dob;
                            validS = validS && item.GENDER_ID == gender.ID;
                            validS = validS && item.FIRST_NAME.Trim().ToLower() == data.THONG_TIN_BENH_NHAN.TEN_BN.Trim().ToLower();
                            validS = validS && CheckLastName(item.LAST_NAME, data.THONG_TIN_BENH_NHAN.HO_BN);
                            if (validS)
                            {
                                Mapper.CreateMap<HisPatientSDO, HIS_PATIENT>();
                                patient = Mapper.Map<HIS_PATIENT>(item); //clone phuc vu rollback
                                //hisPatient = item;
                                break;
                            }
                        }
                        catch (Exception)
                        {
                        }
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

        private bool CheckLastName(string patientLastname, string dkkLastname)
        {
            bool result = true;
            try
            {
                if ((String.IsNullOrWhiteSpace(patientLastname) && !String.IsNullOrWhiteSpace(dkkLastname)) || (!String.IsNullOrWhiteSpace(patientLastname) && String.IsNullOrWhiteSpace(dkkLastname)))
                {
                    throw new Exception("Lastname khac nhau");
                }

                if (!String.IsNullOrWhiteSpace(patientLastname) && !String.IsNullOrWhiteSpace(dkkLastname))
                {
                    patientLastname = patientLastname.Trim();
                    dkkLastname = dkkLastname.Trim();
                    string[] splitPatient = patientLastname.Split(' ');
                    string[] splitDkk = dkkLastname.Split(' ');

                    if (splitPatient.Count() == splitDkk.Count())
                    {
                        for (int i = 0; i < splitPatient.Count(); i++)
                        {
                            if (splitPatient[i].ToLower() != splitDkk[i].ToLower())
                            {
                                throw new Exception("Lastname khac nhau");
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("Lastname khac nhau");
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
            throw new NotImplementedException();
        }

        internal bool VerifyGioiTinh(TDO.KIOSKDANGKYKCB data, ref HIS_GENDER gender)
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

        internal bool VerifyKhoa(TDO.KIOSKDANGKYKCB data, ref HIS_DEPARTMENT department)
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

        internal bool VerifyRoom(TDO.KIOSKDANGKYKCB data, ref V_HIS_ROOM hisRoom)
        {
            bool valid = true;
            try
            {
                if (data != null && data.THONG_TIN_DICH_VU != null)
                {
                    hisRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.DEPARTMENT_CODE == data.THONG_TIN_DICH_VU.ID_KHOA && o.ROOM_CODE == data.THONG_TIN_DICH_VU.ID_PHONG_KHAM);
                    return true;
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

        /// <summary>
        /// Kiem tra danh sach phong kham / dich vu khi dang ky nhieu phong kham (KIOSKDANGKYKCBV2)
        /// </summary>
        internal bool VerifyDanhSachDichVu(TDO.KIOSKDANGKYKCBV2 data, ref List<KioskDichVuDangKyADO> dichVus)
        {
            bool valid = true;
            try
            {
                if (data == null || !IsNotNullOrEmpty(data.DANH_SACH_DICH_VU)) throw new ArgumentNullException("data.DANH_SACH_DICH_VU");

                dichVus = new List<KioskDichVuDangKyADO>();
                foreach (TDO.KIOSKTHONGTINDICHVU item in data.DANH_SACH_DICH_VU)
                {
                    if (item == null) continue;
                    if (String.IsNullOrWhiteSpace(item.ID_PHONG_KHAM)) throw new ArgumentNullException("DANH_SACH_DICH_VU.ID_PHONG_KHAM");
                    if (String.IsNullOrWhiteSpace(item.ID_KHOA)) throw new ArgumentNullException("DANH_SACH_DICH_VU.ID_KHOA");

                    HIS_DEPARTMENT department = HisDepartmentCFG.DATA.Where(o => o.DEPARTMENT_CODE == item.ID_KHOA).FirstOrDefault();
                    if (department == null)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_KhoaKhongChinhXac);
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        return false;
                    }

                    V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.DEPARTMENT_CODE == item.ID_KHOA
                        && o.ROOM_CODE == item.ID_PHONG_KHAM
                        && o.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL);
                    if (room == null)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_KhongLayDuocDichVu);
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("Phong kham khong ton tai. ID_KHOA=" + item.ID_KHOA + ", ID_PHONG_KHAM=" + item.ID_PHONG_KHAM);
                        return false;
                    }

                    V_HIS_SERVICE service = null;
                    if (!String.IsNullOrWhiteSpace(item.MA_DICH_VU))
                    {
                        service = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.Where(o => o.SERVICE_CODE == item.MA_DICH_VU).FirstOrDefault() : null;
                        if (service == null)
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_KhongLayDuocDichVu);
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            LogSystem.Warn("Dich vu khong ton tai. MA_DICH_VU=" + item.MA_DICH_VU);
                            return false;
                        }
                    }
                    else
                    {
                        //Neu khong truyen ma dich vu thi lay dich vu kham cua phong (dich vu mac dinh)
                        V_HIS_SERVICE_ROOM serviceRoom = HisServiceRoomCFG.DATA_VIEW != null
                            ? HisServiceRoomCFG.DATA_VIEW.Where(o => o.ROOM_ID == room.ID
                                && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                                && HisServiceCFG.DATA_VIEW.Any(s => s.ID == o.SERVICE_ID && s.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH)).FirstOrDefault()
                            : null;
                        if (serviceRoom == null)
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_KhongLayDuocDichVu);
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            LogSystem.Warn("Khong lay duoc dich vu mac dinh cua phong. ID_PHONG_KHAM=" + item.ID_PHONG_KHAM);
                            return false;
                        }
                        service = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.Where(o => o.ID == serviceRoom.SERVICE_ID).FirstOrDefault() : null;
                    }

                    //Khong cho dang ky trung cap phong kham + dich vu
                    if (service != null && dichVus.Any(o => o.Room.ID == room.ID && o.Service != null && o.Service.ID == service.ID))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("Trung phong kham + dich vu. ID_PHONG_KHAM=" + item.ID_PHONG_KHAM + ", MA_DICH_VU=" + item.MA_DICH_VU);
                        return false;
                    }

                    dichVus.Add(new KioskDichVuDangKyADO()
                    {
                        Input = item,
                        Room = room,
                        Service = service,
                        Amount = item.SO_LUONG.HasValue && item.SO_LUONG.Value > 0 ? item.SO_LUONG.Value : 1
                    });
                }

                if (!IsNotNullOrEmpty(dichVus)) throw new ArgumentNullException("data.DANH_SACH_DICH_VU");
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

        internal bool VerifyDoiTuong(TDO.KIOSKDANGKYKCB data, ref HIS_PATIENT_TYPE patientType)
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
