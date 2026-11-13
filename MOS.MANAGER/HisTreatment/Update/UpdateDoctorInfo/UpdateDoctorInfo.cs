using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.UpdateDoctorInfo
{
    class UpdateDoctorInfo: BusinessBase
    {
        private List<HIS_TREATMENT> recentTreatments = null;

        internal UpdateDoctorInfo()
            : base()
        {
            this.Init();
        }

        internal UpdateDoctorInfo(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.recentTreatments = new List<HIS_TREATMENT>();
        }

        internal bool Run(UpdateDoctorInfoSDO data, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT treatment = null;
                UpdateDoctorInfoCheck checker = new UpdateDoctorInfoCheck(param);
                valid = valid && checker.IsValidCheck(data, ref treatment);
                if (valid)
                {
                    this.recentTreatments.Add(treatment);
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(treatment);

                    treatment.DOCTOR_LOGINNAME = data.DoctorLoginname;
                    treatment.DOCTOR_USERNAME = data.DoctorUsername;

                    if (!DAOWorker.HisTreatmentDAO.Update(treatment)) 
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatment that bai." + LogUtil.TraceData("data", data));
                    }

                    HisTreatmentLog.Run(treatment, EventLog.Enum.HisTreatment_SuaThongTinBacSiDieuTri, before.DOCTOR_LOGINNAME, treatment.DOCTOR_LOGINNAME);
                    result = true;
                    resultData = treatment;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                param.HasException = true;
                this.Rollback();
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentTreatments))
                {
                    if (!DAOWorker.HisTreatmentDAO.UpdateList(this.recentTreatments))
                    {
                        LogSystem.Warn("Rollback du lieu HisTreatment that bai, can kiem tra lai." + LogUtil.TraceData("HisTreatment", this.recentTreatments));
                    }
                    this.recentTreatments = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
