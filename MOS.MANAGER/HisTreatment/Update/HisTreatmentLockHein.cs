using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisHeinApproval;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatment
{
    /// <summary>
    /// Xu ly Duyet khoa/huy duyet khoa Bao hiem
    /// </summary>
    class HisTreatmentLockHein : BusinessBase
    {
        private HIS_TREATMENT beforeUpdateHisTreatmentDTO;

        internal HisTreatmentLockHein()
            : base()
        {

        }

        internal HisTreatmentLockHein(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        public bool LockHein(HisTreatmentLockHeinSDO data, ref HIS_TREATMENT resultData)
        {
            bool valid = true;
            HIS_TREATMENT raw = null;
            HisTreatmentCheck checker = new HisTreatmentCheck(param);
            valid = valid && checker.VerifyId(data.TreatmentId, ref raw);
            valid = valid && checker.IsLock(raw);
            valid = valid && checker.IsUnLockHein(raw);
            valid = valid && checker.IsValidHeinLockTime(data);
            if (valid)
            {
                if (this.ChangeLockHein(raw, true, data, ref resultData))
                {
                    new EventLogGenerator(EventLog.Enum.HisTreatment_KhoaHoSoBhyt).TreatmentCode(resultData.TREATMENT_CODE).Run();
                    return true;
                }
            }
            return false;
        }

        public bool LockHein(HIS_TREATMENT raw, ref HIS_TREATMENT resultData)
        {
            bool valid = true;
            HisTreatmentCheck checker = new HisTreatmentCheck(param);
            valid = valid && checker.IsUnLockHein(raw);
            if (valid)
            {
                if (this.ChangeLockHein(raw, true, null, ref resultData))
                {
                    new EventLogGenerator(EventLog.Enum.HisTreatment_KhoaHoSoBhyt)
                            .TreatmentCode(resultData.TREATMENT_CODE).Run();
                    return true;
                }
            }
            return false;
        }

        public bool UnlockHein(long treatmentId, ref HIS_TREATMENT resultData)
        {
            bool valid = true;
            HIS_TREATMENT raw = null;
            HisTreatmentCheck checker = new HisTreatmentCheck(param);
            valid = valid && checker.VerifyId(treatmentId, ref raw);
            valid = valid && checker.IsLockHein(raw);
            if (valid)
            {
                if (this.ChangeLockHein(raw, false, null, ref resultData))
                {
                    new EventLogGenerator(EventLog.Enum.HisTreatment_MoKhoaHoSoBhyt)
                            .TreatmentCode(resultData.TREATMENT_CODE).Run();
                    return true;
                }
            }
            return false;
        }

        private bool ChangeLockHein(HIS_TREATMENT raw, bool isLockHein, HisTreatmentLockHeinSDO sdo, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                this.beforeUpdateHisTreatmentDTO = Mapper.Map<HIS_TREATMENT>(raw);

                // Neu la khoa bao hiem
                if (isLockHein)
                {
                    raw.IS_LOCK_HEIN = new Nullable<short>(MOS.UTILITY.Constant.IS_TRUE);
                    if (sdo != null && sdo.HeinLockTime.HasValue)
                    {
                        raw.HEIN_LOCK_TIME = sdo.HeinLockTime;
                    }
                    else
                    {
                        List<HIS_HEIN_APPROVAL> appovals = new HisHeinApprovalGet().GetByTreatmentId(raw.ID);
                        raw.HEIN_LOCK_TIME = IsNotNullOrEmpty(appovals) ? appovals.OrderByDescending(o => o.EXECUTE_TIME).FirstOrDefault().EXECUTE_TIME : null;
                    }
                    if ((HisTreatmentCFG.GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN == HisTreatmentCFG.GenerateStoreBordereauCodeWhenLockHeinOption.OPTION1 || HisTreatmentCFG.GENERATE_STORE_BORDEREAU_CODE_WHEN_LOCK_HEIN == HisTreatmentCFG.GenerateStoreBordereauCodeWhenLockHeinOption.OPTION2) && sdo != null && !String.IsNullOrWhiteSpace(sdo.StoreBordereauCode))
                    {
                        //string seedCode = BordereauSeedCodeGenerator.GetBordereauSeedCode(raw);//Tạo mã sinh mã lưu trữ bảng kê
                        //string virStoreBordereauCode = seedCode + sdo.StoreBordereauCode;
                        string seedCode = "";
                        if (HisTreatmentCFG.STORE_BORDEREAU_CODE_OPTION == HisTreatmentCFG.StoreBordereauSeedCodeOption.BY_TREATMENT_TYPE)
                        {
                              seedCode = BordereauSeedCodeGenerator.GetBordereauSeedCode(raw, raw.HEIN_LOCK_TIME);//Tạo mã sinh mã lưu trữ bảng kê
                        }
                        else
                        {
                            int lastSlashIndex = sdo.StoreBordereauCode.LastIndexOf('/') + 1;
                            seedCode = sdo.StoreBordereauCode.Substring(0, lastSlashIndex);
                        }
                        
                        string virStoreBordereauCode = seedCode + sdo.StoreBordereauCode;
                        
                        HisTreatmentView1FilterQuery filter = new HisTreatmentView1FilterQuery();
                        filter.VIR_STORE_BORDEREAU_CODE__EXACT = virStoreBordereauCode;
                        List<V_HIS_TREATMENT_1> treatments = new HisTreatmentGet().GetView1(filter);

                        if (IsNotNullOrEmpty(treatments) && treatments.Exists(o => o.STORE_BORDEREAU_CODE == sdo.StoreBordereauCode && o.ID != raw.ID))
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_MaLuuTruDaDuocSuDung, sdo.StoreBordereauCode);
                            return false;
                        }
                        raw.STORE_BORDEREAU_CODE = sdo.StoreBordereauCode;
                        raw.STORE_BORDEREAU_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        raw.STORE_BORDEREAU_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                        raw.STORE_BORDEREAU_TIME = sdo.HeinLockTime.HasValue ? sdo.HeinLockTime : raw.HEIN_LOCK_TIME;
                        raw.STORE_BORDEREAU_SEED_CODE = seedCode;
                    }
                }
                else
                {
                    raw.IS_LOCK_HEIN = null;
                    raw.HEIN_LOCK_TIME = null;
                }

                if (!DAOWorker.HisTreatmentDAO.Update(raw))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_TamKhoaThatBai);
                    throw new Exception("Tam khoa thong tin HisTreatment that bai." + LogUtil.TraceData("raw", raw));
                }
                resultData = raw;
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            if (this.beforeUpdateHisTreatmentDTO != null)
            {
                if (!DAOWorker.HisTreatmentDAO.Update(this.beforeUpdateHisTreatmentDTO))
                {
                    LogSystem.Warn("Rollback du lieu HisTreatment that bai, can kiem tra lai." + LogUtil.TraceData("HisTreatmentDTO", this.beforeUpdateHisTreatmentDTO));
                }
            }
        }
    }
}
