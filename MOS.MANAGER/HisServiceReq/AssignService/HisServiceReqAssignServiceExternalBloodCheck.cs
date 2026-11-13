using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMediStock;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.AssignService
{
    class HisServiceReqAssignServiceExternalBloodCheck : BusinessBase
    {
        internal HisServiceReqAssignServiceExternalBloodCheck()
            : base()
        {
        }

        internal HisServiceReqAssignServiceExternalBloodCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyData(HisServiceExternalBloodSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Du lieu dau vao null");
                    return false;
                }

                if (data.TreatmentId <= 0)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("TreatmentId khong hop le");
                    return false;
                }

                if (data.InstructionTime <= 0)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("InstructionTime khong hop le");
                    return false;
                }

                if (data.MediStockId <= 0)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("MediStockId khong hop le");
                    return false;
                }

                if (!IsNotNullOrEmpty(data.BloodReqs))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Danh sach BloodReqs rong");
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

        internal bool ValidMediStockId(long mediStockId, ref V_HIS_MEDI_STOCK mediStock)
        {
            bool valid = true;
            try
            {
                mediStock = HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == mediStockId);
                if (mediStock == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Kho khong ton tai");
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

        internal bool ValidPatientTypeAlter(long instructionTime, long treatmentId, ref List<HIS_PATIENT_TYPE_ALTER> ptas)
        {
            bool valid = true;
            try
            {
                ptas = new HisPatientTypeAlterGet().GetByTreatmentId(treatmentId);
                if (!IsNotNullOrEmpty(ptas))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Khong tim thay doi tuong thanh toan");
                    return false;
                }

                HIS_PATIENT_TYPE_ALTER usingPta = ptas
                    .Where(o => o.LOG_TIME <= instructionTime)
                    .OrderByDescending(o => o.LOG_TIME)
                    .FirstOrDefault();

                if (usingPta == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Doi tuong thanh toan khong hop le voi thoi gian y lenh");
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

        internal bool ValidBloodReqs(List<BloodReqSDO> bloodReqs)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(bloodReqs))
                {
                    return true;
                }

                foreach (var bloodReq in bloodReqs)
                {
                    if (bloodReq.BLOOD_TYPE_ID <= 0)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("BLOOD_TYPE_ID khong hop le");
                        return false;
                    }

                    if (bloodReq.BLOOD_ABO_ID <= 0)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("BLOOD_ABO_ID khong hop le");
                        return false;
                    }

                    if (bloodReq.BLOOD_RH_ID <= 0)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("BLOOD_RH_ID khong hop le");
                        return false;
                    }

                    if (bloodReq.PATIENT_TYPE_ID <= 0)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("PATIENT_TYPE_ID khong hop le");
                        return false;
                    }

                    if (bloodReq.AMOUNT <= 0)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("AMOUNT khong hop le");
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
    }
}
