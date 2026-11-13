using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.LibraryHein.Bhyt.HeinHasBirthCertificate;
using MOS.SDO;
using MOS.UTILITY;

namespace MOS.MANAGER.HisTreatment.Update.RequestUnfinish
{
    class HisTreatmentRequestUnfinish : BusinessBase
    {
        private HisTreatmentUpdate hisTreatmentUpdate;
        private HisSereServUpdateHein hisSereServUpdateHein;

        internal HisTreatmentRequestUnfinish()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentRequestUnfinish(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
        }

        internal bool RequestUnfinish(HisTreatmentRequestUnfinishSDO data)
        {
            bool result = false;
            try
            {
                HIS_TREATMENT hisTreatment = null;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisTreatmentRequestUnfinishCheck unfinishChecker = new HisTreatmentRequestUnfinishCheck(param);
                bool valid = treatmentChecker.IsUnLock(data.TreatmentID, ref hisTreatment);
                valid = valid && unfinishChecker.VerifyRequireField(data);
                if (valid)
                {
                    hisTreatment.REASON_UNFINISH = data.ReasonUnfinish;

                    if (!DAOWorker.HisTreatmentDAO.Update(hisTreatment))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatment that bai." + LogUtil.TraceData("data", data));
                    }
                    result = true;

                }
            }
            catch (Exception ex)
            {
                this.RollBack();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void RollBack()
        {
           // this.hisTreatmentUpdate.RollbackData();
        }
    }
}
