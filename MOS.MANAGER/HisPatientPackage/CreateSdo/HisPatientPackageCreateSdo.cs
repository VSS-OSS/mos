using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatientPackageDt;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackage.CreateSdo
{
    class HisPatientPackageCreateSdo : BusinessBase
    {
        private HisPatientPackageCreate hisPatientPackageCreate;
        private HisPatientPackageDtCreate hisPatientPackageDtCreate;

        private HIS_PATIENT_PACKAGE recentPatientPackage;
        private List<HIS_PATIENT_PACKAGE_DT> recentPatientPackageDts;

        internal HisPatientPackageCreateSdo()
            : base()
        {
            this.Init();
        }

        internal HisPatientPackageCreateSdo(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisPatientPackageCreate = new HisPatientPackageCreate(param);
            this.hisPatientPackageDtCreate = new HisPatientPackageDtCreate(param);
        }

        internal bool Run(PatientPackageCreateSDO data, ref PatientPackageResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.PatientPackage);
                if (valid)
                {
                    this.ProcessPatientPackage(data);
                    this.ProcessPatientPackageDts(data);

                    this.PassResult(ref resultData);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void ProcessPatientPackage(PatientPackageCreateSDO data)
        {
            if (!this.hisPatientPackageCreate.Create(data.PatientPackage))
            {
                throw new Exception("hisPatientPackageCreate. Tao goi benh nhan that bai." + LogUtil.TraceData("PatientPackage", data.PatientPackage));
            }
            this.recentPatientPackage = data.PatientPackage;
        }

        private void ProcessPatientPackageDts(PatientPackageCreateSDO data)
        {
            if (IsNotNullOrEmpty(data.PatientPackageDts))
            {
                foreach (var dt in data.PatientPackageDts)
                {
                    dt.PATIENT_PACKAGE_ID = this.recentPatientPackage.ID;
                }
                if (!this.hisPatientPackageDtCreate.CreateList(data.PatientPackageDts))
                {
                    throw new Exception("hisPatientPackageDtCreate. Tao chi tiet goi benh nhan that bai." + LogUtil.TraceData("PatientPackageDts", data.PatientPackageDts));
                }
                this.recentPatientPackageDts = data.PatientPackageDts;
            }
        }

        private void PassResult(ref PatientPackageResultSDO resultData)
        {
            resultData = new PatientPackageResultSDO();
            resultData.PatientPackage = this.recentPatientPackage;
            resultData.PatientPackageDts = this.recentPatientPackageDts;
        }

        private void Rollback()
        {
            try
            {
                this.hisPatientPackageDtCreate.RollbackData();
                this.hisPatientPackageCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
