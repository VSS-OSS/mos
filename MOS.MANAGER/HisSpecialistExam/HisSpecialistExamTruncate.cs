using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisRestRetrType;
using MOS.MANAGER.HisTracking;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSpecialistExam
{
    partial class HisSpecialistExamTruncate : BusinessBase
    {
        List<HIS_SPECIALIST_EXAM> beforeDeleteHisSpecialistExams = new List<HIS_SPECIALIST_EXAM>();
        internal HisSpecialistExamTruncate()
            : base()
        {

        }

        internal HisSpecialistExamTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                HIS_SPECIALIST_EXAM raw = null;
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.CheckConstraint(id);
                if (valid)
                {                    
                    result = DAOWorker.HisSpecialistExamDAO.Truncate(raw);
                    
                    if (result)
                    {
                        beforeDeleteHisSpecialistExams.Add(raw);
                        if (raw.TRACKING_ID.HasValue)
                        {
                            HIS_TRACKING tracking = new HisTrackingGet().GetById(raw.TRACKING_ID.Value);
                            if (tracking != null)
                            {
                                result = DAOWorker.HisTrackingDAO.Truncate(tracking);
                                if (!result)
                                {
                                    this.RollbackData();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        internal bool TruncateList(List<HIS_SPECIALIST_EXAM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && IsNotNull(data) && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
					valid = valid && checker.CheckConstraint(data.ID);
                }
                if (valid)
                {
                    result = DAOWorker.HisSpecialistExamDAO.TruncateList(listData);
                }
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
            if (IsNotNullOrEmpty(this.beforeDeleteHisSpecialistExams))
            {
                if (!DAOWorker.HisSpecialistExamDAO.CreateList(this.beforeDeleteHisSpecialistExams))
                {
                    LogSystem.Warn("Rollback du lieu HisSpecialistExam that bai, can kiem tra lai." + LogUtil.TraceData("HisSpecialistExams", this.beforeDeleteHisSpecialistExams));
                }
                this.beforeDeleteHisSpecialistExams = null;
            }
        }
    }
}
