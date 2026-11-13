using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatment.Update
{
    class HisTreatmentUpdateCompensation : BusinessBase
    {
        private List<HIS_TREATMENT> beforeUpdateHisTreatments = new List<HIS_TREATMENT>();

        internal HisTreatmentUpdateCompensation()
            : base()
        {

        }

        internal HisTreatmentUpdateCompensation(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Run(HisTreatmentUpdateCompensationSDO sdo, ref HisTreatmentUpdateCompensationSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(sdo);
                valid = valid && IsGreaterThanZero(sdo.TreatmentId);

                //IsCompensation chi nhan {0, 1}
                if (valid && sdo.IsCompensation != Constant.IS_TRUE && sdo.IsCompensation != Constant.IS_FALSE)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("IsCompensation khong hop le. Chi chap nhan 0 hoac 1. Value: " + sdo.IsCompensation);
                    valid = false;
                }

                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && checker.VerifyId(sdo.TreatmentId, ref raw);
                valid = valid && checker.IsUnLock(raw);

                if (valid)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(raw);

                    raw.IS_COMPENSATION = sdo.IsCompensation;

                    if (!DAOWorker.HisTreatmentDAO.Update(raw))
                    {
                        BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                        throw new Exception("Cap nhat HIS_TREATMENT that bai." + LogUtil.TraceData("raw", raw));
                    }
                    this.beforeUpdateHisTreatments.Add(before);

                    //Ghi event log
                    EventLog.Enum logEnum = (sdo.IsCompensation == Constant.IS_TRUE)
                        ? EventLog.Enum.HisTreatment_ChoPhepDenBu
                        : EventLog.Enum.HisTreatment_HuyChoPhepDenBu;
                    new EventLogGenerator(logEnum).TreatmentCode(raw.TREATMENT_CODE).Run();

                    resultData = new HisTreatmentUpdateCompensationSDO
                    {
                        TreatmentId = raw.ID,
                        IsCompensation = raw.IS_COMPENSATION ?? Constant.IS_FALSE
                    };
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                resultData = null;
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.beforeUpdateHisTreatments))
                {
                    if (!DAOWorker.HisTreatmentDAO.UpdateList(this.beforeUpdateHisTreatments))
                    {
                        LogSystem.Warn("Rollback HIS_TREATMENT that bai." + LogUtil.TraceData("HisTreatments", this.beforeUpdateHisTreatments));
                    }
                    this.beforeUpdateHisTreatments = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
