using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBornResult;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBaby.CreateTreatment
{
    /// <summary>
    /// TK-751: checks before creating the treatment of a newborn
    /// </summary>
    class HisBabyCreateTreatmentCheck : BusinessBase
    {
        /// <summary>
        /// HIS_BORN_RESULT codes that mean the baby is dead (seed HIS_RS 0074: 01 Song, 02 Chet, 03 Chet thai luu).
        /// IMSys.DbConfig has no constant for HIS_BORN_RESULT, compare by code.
        /// </summary>
        private const string BORN_RESULT_CODE__DEAD = "02";
        private const string BORN_RESULT_CODE__STILLBIRTH = "03";

        internal HisBabyCreateTreatmentCheck()
            : base()
        {
        }

        internal HisBabyCreateTreatmentCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(HisBabyCreateTreatmentSDO data, ref V_HIS_ROOM requestRoom)
        {
            bool valid = true;
            try
            {
                if (data == null || data.BabyId <= 0 || data.RequestRoomId <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                    LogSystem.Warn("BabyId, RequestRoomId bat buoc." + LogUtil.TraceData("data", data));
                    return false;
                }
                long requestRoomId = data.RequestRoomId;
                requestRoom = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.FirstOrDefault(o => o.ID == requestRoomId) : null;
                if (requestRoom == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("RequestRoomId khong hop le: " + data.RequestRoomId);
                    return false;
                }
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
        /// Admin, or the account has the ACS control "Tao ho so tre so sinh"
        /// </summary>
        internal bool HasPermission()
        {
            bool valid = true;
            try
            {
                if (HisEmployeeUtil.IsAdmin())
                {
                    return true;
                }
                List<ACS.EFMODEL.DataModels.ACS_CONTROL> controls = new AcsAuthorize.AcsAuthorizeGet().GetControlInRoles();
                if (controls == null || !controls.Exists(o => o.CONTROL_CODE == HisBabyCFG.ControlCode_CreateBabyTreatment))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_KhongCoQuyenTaoHoSoTreSoSinh);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsAllowByConfig()
        {
            bool valid = true;
            try
            {
                if (!HisBabyCFG.IS_AUTO_CREATE_TREATMENT)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_ChuaBatCauHinhTaoHoSoTreSoSinh);
                    return false;
                }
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
        /// The baby has no treatment yet. The FK HIS_BABY.BABY_TREATMENT_ID is ON DELETE SET NULL,
        /// so a value here always points to an existing treatment.
        /// </summary>
        internal bool HasNoBabyTreatment(HIS_BABY baby)
        {
            bool valid = true;
            try
            {
                if (baby.BABY_TREATMENT_ID.HasValue)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_TreDaCoHoSoDieuTri, GetTreatmentCode(baby.BABY_TREATMENT_ID.Value));
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsAlive(HIS_BABY baby)
        {
            bool valid = true;
            try
            {
                if (baby.BORN_RESULT_ID.HasValue)
                {
                    HIS_BORN_RESULT bornResult = new HisBornResultGet().GetById(baby.BORN_RESULT_ID.Value);
                    if (bornResult != null
                        && (bornResult.BORN_RESULT_CODE == BORN_RESULT_CODE__DEAD || bornResult.BORN_RESULT_CODE == BORN_RESULT_CODE__STILLBIRTH))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_TreTuVongKhongTaoHoSo, bornResult.BORN_RESULT_NAME);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool HasBornTimeAndGender(HIS_BABY baby)
        {
            bool valid = true;
            try
            {
                if (!baby.BORN_TIME.HasValue || baby.BORN_TIME.Value <= 0 || !baby.GENDER_ID.HasValue || baby.GENDER_ID.Value <= 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_TreChuaCoNgayGioSinhHoacGioiTinh);
                    return false;
                }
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
        /// Mother's treatment exists and has not been fee-locked
        /// </summary>
        internal bool IsValidMotherTreatment(HIS_BABY baby, ref HIS_TREATMENT motherTreatment)
        {
            bool valid = true;
            try
            {
                motherTreatment = new HisTreatmentGet().GetById(baby.TREATMENT_ID);
                if (motherTreatment == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Khong tim thay ho so cua me. TREATMENT_ID=" + baby.TREATMENT_ID);
                    return false;
                }
                valid = new HisTreatmentCheck(param).IsUnLock(motherTreatment);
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
        /// Bed room the mother is currently in (her own stay, not co-treatment). Null when she is not in any bed room.
        /// A locked or paused bed room is rejected here, before anything is created.
        /// </summary>
        internal bool IsValidMotherBedRoom(HIS_TREATMENT motherTreatment, ref V_HIS_BED_ROOM motherBedRoom)
        {
            bool valid = true;
            try
            {
                List<HIS_TREATMENT_BED_ROOM> currentIns = new HisTreatmentBedRoomGet().GetCurrentInByTreatmentId(motherTreatment.ID);
                HIS_TREATMENT_BED_ROOM current = currentIns != null
                    ? currentIns.Where(o => !o.CO_TREATMENT_ID.HasValue).OrderByDescending(o => o.ADD_TIME).ThenByDescending(o => o.ID).FirstOrDefault()
                    : null;
                if (current == null)
                {
                    motherBedRoom = null;
                    return true;
                }
                long bedRoomId = current.BED_ROOM_ID;
                motherBedRoom = HisBedRoomCFG.DATA != null ? HisBedRoomCFG.DATA.FirstOrDefault(o => o.ID == bedRoomId) : null;
                if (motherBedRoom == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Khong tim thay buong cua me trong HisBedRoomCFG. BED_ROOM_ID=" + bedRoomId);
                    return false;
                }
                if (motherBedRoom.IS_ACTIVE != Constant.IS_TRUE || motherBedRoom.IS_PAUSE == Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_BuongCuaMeDangKhoaHoacTamDung, motherBedRoom.BED_ROOM_NAME);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal static string GetTreatmentCode(long treatmentId)
        {
            try
            {
                HIS_TREATMENT treatment = new HisTreatmentGet().GetById(treatmentId);
                return treatment != null ? treatment.TREATMENT_CODE : treatmentId.ToString();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return treatmentId.ToString();
            }
        }
    }
}
