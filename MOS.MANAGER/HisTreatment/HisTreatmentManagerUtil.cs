using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment.Sync;
using MOS.MANAGER.HisTreatment.Util;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatment
{
    public partial class HisTreatmentManager : BusinessBase
    {

        [Logger]
        public ApiResultObject<HisTreatmentCheckDataStoreSDO> CheckDataStore(List<long> ids)
        {
            ApiResultObject<HisTreatmentCheckDataStoreSDO> result = new ApiResultObject<HisTreatmentCheckDataStoreSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HisTreatmentCheckDataStoreSDO resultData = null;
                if (valid)
                {
                    new HisTreatmentCheckDataStore(param).Run(ids, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        /// <summary>
        /// Viec 61363: lay so phieu bang ke cua ho so dieu tri, chua co thi cap.
        /// Goi khi in bang ke tong hop 697 (Mps000512).
        /// Tra null neu ho so khong thuoc dien duoc cap so hoac cau hinh tat.
        /// </summary>
        [Logger]
        public ApiResultObject<long?> IssueExamOrder(long treatmentId)
        {
            ApiResultObject<long?> result = new ApiResultObject<long?>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                long? resultData = null;
                if (valid)
                {
                    //onlyBhyt = false: in bang ke thi cap cho moi ho so thuoc dien duoc cap
                    resultData = new MOS.MANAGER.HisTreatment.ExamOrder.HisTreatmentExamOrderIssue(param).Run(treatmentId, false);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HisTreatmentOrderSDO> CheckExistsTreatmentOrder(HisTreatmentOrderSDO data)
        {
            ApiResultObject<HisTreatmentOrderSDO> result = new ApiResultObject<HisTreatmentOrderSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool success = false;
                if (valid)
                {
                    success = new HisTreatmentCheck(param).IsNotExistsTreatmentOrder(data);
                }
                result = this.PackResult(data, success);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<bool> UploadEmr(long data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool success = false;
                if (valid)
                {
                    success = new HisTreatmentUploadEmr(param).Run(data, false);
                }
                result = this.PackSingleResult(success);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<bool> SyncDeath(List<DeathSyncSDO> data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool success = false;
                if (valid)
                {
                    success = new HisTreatmentSyncDeath(param).Run(data);
                }
                result = this.PackSingleResult(success);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
        [Logger]
        public ApiResultObject<bool> CheckServiceFollow(long treatmentId)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool success = false;
                if (valid)
                {
                    success = new HisTreatmentCheckServiceFollow(param).Run(treatmentId);
                }
                result = this.PackSingleResult(success);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
