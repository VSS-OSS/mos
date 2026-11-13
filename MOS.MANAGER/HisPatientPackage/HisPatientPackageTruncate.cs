using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatientPackageDt;
using MOS.MANAGER.HisRestRetrType;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientPackage
{
    partial class HisPatientPackageTruncate : BusinessBase
    {
        internal HisPatientPackageTruncate()
            : base()
        {

        }

        internal HisPatientPackageTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPatientPackageCheck checker = new HisPatientPackageCheck(param);
                HIS_PATIENT_PACKAGE raw = null;
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.CheckConstraint(id);
                valid = valid && checker.CheckRefundedBeforeDelete(raw);
                if (valid)
                {
                    if (!this.TruncateDetails(id))
                    {
                        throw new Exception("Xoa chi tiet goi benh nhan that bai." + LogUtil.TraceData("patientPackageId", id));
                    }
                    result = DAOWorker.HisPatientPackageDAO.Truncate(raw);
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

        private bool TruncateDetails(long patientPackageId)
        {
            HisPatientPackageDtFilterQuery filter = new HisPatientPackageDtFilterQuery();
            filter.PATIENT_PACKAGE_ID = patientPackageId;
            List<HIS_PATIENT_PACKAGE_DT> dts = new HisPatientPackageDtGet().Get(filter);
            if (dts == null || dts.Count == 0) return true;
            return DAOWorker.HisPatientPackageDtDAO.TruncateList(dts);
        }

        internal bool TruncateList(List<HIS_PATIENT_PACKAGE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPatientPackageCheck checker = new HisPatientPackageCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && IsNotNull(data) && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
					valid = valid && checker.CheckConstraint(data.ID);
                }
                if (valid)
                {
                    result = DAOWorker.HisPatientPackageDAO.TruncateList(listData);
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
    }
}
