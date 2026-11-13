using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSync
{
    public partial class HisKskSyncManager : BusinessBase
    {
        // ===== Quy uoc trang thai day (thong nhat FE/BE - 3 trang thai, FE dung 1/2/3) =====
        public const short SYNC_RESULT__NOT_SYNCED = 1; // Chua dong bo
        public const short SYNC_RESULT__SUCCESS = 2;    // Da dong bo
        public const short SYNC_RESULT__FAILED = 3;     // That bai
        private static readonly short[] VALID_SYNC_RESULT_TYPES = new short[] { SYNC_RESULT__NOT_SYNCED, SYNC_RESULT__SUCCESS, SYNC_RESULT__FAILED };

        /// <summary>
        /// Luu ket qua dong bo tung ho so vao HIS_KSK_SYNC (upsert theo (KSK_TYPE_ID, KSK_RECORD_ID)).
        /// Backend KHONG goi cong - chi luu trang thai do client (thu vien QD1551) bao ve.
        /// Tra ve so ban ghi da luu; chi tiet item loi tra qua Param.Messages.
        /// </summary>
        [Logger]
        public ApiResultObject<int> SaveSyncResult(List<HIS_KSK_SYNC> listData)
        {
            ApiResultObject<int> result = new ApiResultObject<int>(0);
            int saved = 0;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(listData);
                if (valid)
                {
                    foreach (var item in listData)
                    {
                        if (item == null)
                        {
                            continue;
                        }

                        // Validate 2: trang thai dong bo hop le (1 Chua dong bo / 2 Da dong bo / 3 That bai)
                        if (!item.SYNC_RESULT_TYPE.HasValue
                            || !VALID_SYNC_RESULT_TYPES.Contains(item.SYNC_RESULT_TYPE.Value))
                        {
                            AddItemError(item, "Trang thai dong bo khong hop le (SYNC_RESULT_TYPE=" + (item.SYNC_RESULT_TYPE.HasValue ? item.SYNC_RESULT_TYPE.Value.ToString() : "null") + ")");
                            continue;
                        }

                        // Validate 3: SYNC_TIME bat buoc khi da day (Da dong bo / That bai); Chua dong bo thi khong bat buoc
                        if (item.SYNC_RESULT_TYPE.Value != SYNC_RESULT__NOT_SYNCED
                            && (!item.SYNC_TIME.HasValue || item.SYNC_TIME.Value <= 0))
                        {
                            AddItemError(item, "Thieu thoi gian dong bo (SYNC_TIME)");
                            continue;
                        }

                        // Validate 1: ho so KSK ton tai (dang hoat dong, da ket luan, dung loai).
                        // Tra THANG bang goc (HIS_KSK_DRIVER / HIS_KSK_PERIOD_DRIVER / HIS_KSK_GENERAL) + HIS_SERVICE_REQ,
                        // KHONG tra qua V_HIS_KSK_SYNC: view co ROW_NUMBER + UNION ALL nen Oracle phai dung toan bo view
                        // (full scan moi bang KSK + HIS_KSK_SYNC) roi moi loc KSK_TYPE_ID/KSK_RECORD_ID -> moi ho so mat
                        // hang chuc giay o vien du lieu lon, ca lo vuot timeout 5 phut cua client (log 07/11/2026:
                        // 7 ho so day cong HSSK thanh cong nhung "Luu trang thai lo ho so KSK that bai: Khong ket noi duoc may chu").
                        long? tdlServiceReqId = GetServiceReqIdOfRecord(item.KSK_TYPE_ID, item.KSK_RECORD_ID);
                        if (!tdlServiceReqId.HasValue)
                        {
                            AddItemError(item, "Ho so KSK khong ton tai");
                            continue;
                        }

                        // TDL_TREATMENT_ID la du lieu dan xuat -> lay tu y lenh (nguon chuan), khong phu thuoc client gui len
                        long? tdlTreatmentId = GetTreatmentIdOfServiceReq(tdlServiceReqId.Value);
                        if (!tdlTreatmentId.HasValue)
                        {
                            AddItemError(item, "Ho so KSK khong ton tai (y lenh " + tdlServiceReqId.Value + " khong ton tai)");
                            continue;
                        }

                        // Cat ly do loi tranh vuot do dai cot SYNC_FAILD_REASON varchar2(4000) -> tranh ORA-12899 lam luu that bai
                        if (!string.IsNullOrEmpty(item.SYNC_FAILD_REASON) && item.SYNC_FAILD_REASON.Length > 4000)
                        {
                            item.SYNC_FAILD_REASON = item.SYNC_FAILD_REASON.Substring(0, 4000);
                        }

                        // Upsert theo khoa duy nhat (KSK_TYPE_ID, KSK_RECORD_ID) - ho tro day lai (BR4/BR5)
                        HIS_KSK_SYNC existing = GetByTypeRecord(item.KSK_TYPE_ID, item.KSK_RECORD_ID);
                        bool ok;
                        if (existing != null)
                        {
                            existing.SYNC_RESULT_TYPE = item.SYNC_RESULT_TYPE;
                            existing.SYNC_TIME = item.SYNC_TIME;
                            existing.TRANSACTION_CODE = item.TRANSACTION_CODE;
                            existing.SYNC_FAILD_REASON = item.SYNC_FAILD_REASON;
                            existing.REGISTRATION_NO = item.REGISTRATION_NO;
                            existing.TDL_TREATMENT_ID = tdlTreatmentId;
                            existing.TDL_SERVICE_REQ_ID = tdlServiceReqId;
                            ok = DAOWorker.HisKskSyncDAO.Update(existing);
                        }
                        else
                        {
                            item.TDL_TREATMENT_ID = tdlTreatmentId;
                            item.TDL_SERVICE_REQ_ID = tdlServiceReqId;
                            item.IS_ACTIVE = 1;
                            item.IS_DELETE = 0;
                            ok = DAOWorker.HisKskSyncDAO.Create(item);
                        }

                        if (ok)
                        {
                            saved++;
                        }
                        else
                        {
                            AddItemError(item, "Luu that bai");
                        }
                    }
                }
                result = this.PackResult(saved, !param.HasException);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        private void AddItemError(HIS_KSK_SYNC item, string message)
        {
            string full = string.Format("{0} (KSK_TYPE_ID={1}, KSK_RECORD_ID={2})",
                message, item.KSK_TYPE_ID, item.KSK_RECORD_ID);
            param.Messages.Add(full);
            Inventec.Common.Logging.LogSystem.Warn("SaveSyncResult: " + full);
        }

        /// <summary>
        /// Tim SERVICE_REQ_ID cua ho so KSK theo (KSK_TYPE_ID, KSK_RECORD_ID) bang cach tra THANG bang goc,
        /// cung dieu kien voi V_HIS_KSK_SYNC (IS_ACTIVE = 1 va da co thoi gian ket luan):
        ///   - KSK_TYPE_ID = 3 (lai xe): HIS_KSK_DRIVER truoc, khong co thi HIS_KSK_PERIOD_DRIVER (thu tu uu tien nhu view).
        ///   - Loai khac: HIS_KSK_GENERAL (KSK_TYPE_ID cua ban ghi phai khop).
        /// Tra null khi khong tim thay.
        /// </summary>
        private long? GetServiceReqIdOfRecord(short kskTypeId, long kskRecordId)
        {
            if (kskTypeId == 3)
            {
                HisKskDriverSO driverSo = new HisKskDriverSO();
                driverSo.listHisKskDriverExpression.Add(o => o.ID == kskRecordId && o.IS_ACTIVE == 1);
                List<HIS_KSK_DRIVER> drivers = DAOWorker.HisKskDriverDAO.Get(driverSo, param);
                if (drivers != null && drivers.Count > 0)
                {
                    return drivers[0].SERVICE_REQ_ID;
                }

                HisKskPeriodDriverSO periodSo = new HisKskPeriodDriverSO();
                periodSo.listHisKskPeriodDriverExpression.Add(o => o.ID == kskRecordId && o.IS_ACTIVE == 1 && o.CONCLUSION_TIME.HasValue);
                List<HIS_KSK_PERIOD_DRIVER> periods = DAOWorker.HisKskPeriodDriverDAO.Get(periodSo, param);
                if (periods != null && periods.Count > 0)
                {
                    return periods[0].SERVICE_REQ_ID;
                }
                return null;
            }

            short typeId = kskTypeId;
            HisKskGeneralSO generalSo = new HisKskGeneralSO();
            generalSo.listHisKskGeneralExpression.Add(o => o.ID == kskRecordId && o.IS_ACTIVE == 1 && o.CONCLUSION_TIME.HasValue && o.KSK_TYPE_ID == typeId);
            List<HIS_KSK_GENERAL> generals = DAOWorker.HisKskGeneralDAO.Get(generalSo, param);
            if (generals != null && generals.Count > 0)
            {
                return generals[0].SERVICE_REQ_ID;
            }
            return null;
        }

        /// <summary>Lay TREATMENT_ID cua y lenh (HIS_SERVICE_REQ) theo ID. Tra null khi y lenh khong ton tai.</summary>
        private long? GetTreatmentIdOfServiceReq(long serviceReqId)
        {
            HisServiceReqSO so = new HisServiceReqSO();
            so.listHisServiceReqExpression.Add(o => o.ID == serviceReqId);
            List<HIS_SERVICE_REQ> list = DAOWorker.HisServiceReqDAO.Get(so, param);
            return (list != null && list.Count > 0) ? (long?)list[0].TREATMENT_ID : null;
        }

        /// <summary>Lay ban ghi HIS_KSK_SYNC hien co theo (KSK_TYPE_ID, KSK_RECORD_ID) - phuc vu upsert.</summary>
        private HIS_KSK_SYNC GetByTypeRecord(short kskTypeId, long kskRecordId)
        {
            HisKskSyncSO so = new HisKskSyncSO();
            so.listHisKskSyncExpression.Add(o => o.KSK_TYPE_ID == kskTypeId && o.KSK_RECORD_ID == kskRecordId && o.IS_ACTIVE == 1);
            List<HIS_KSK_SYNC> list = DAOWorker.HisKskSyncDAO.Get(so, param);
            return (list != null && list.Count > 0) ? list[0] : null;
        }
    }
}
