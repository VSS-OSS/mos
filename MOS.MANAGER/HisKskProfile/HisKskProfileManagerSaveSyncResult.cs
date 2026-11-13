using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskProfile
{
    public partial class HisKskProfileManager : BusinessBase
    {
        // ===== Quy uoc trang thai day (thong nhat FE/BE - 3 trang thai, FE dung 1/2/3) =====
        // (giong api/HisKskSync/SaveSyncResult)
        public const short PROFILE_SYNC_RESULT__NOT_SYNCED = 1; // Chua dong bo
        public const short PROFILE_SYNC_RESULT__SUCCESS = 2;    // Da dong bo
        public const short PROFILE_SYNC_RESULT__FAILED = 3;     // That bai
        private static readonly short[] VALID_PROFILE_SYNC_RESULT_TYPES = new short[] { PROFILE_SYNC_RESULT__NOT_SYNCED, PROFILE_SYNC_RESULT__SUCCESS, PROFILE_SYNC_RESULT__FAILED };

        /// <summary>
        /// Luu ket qua dong bo tung ho so KSK vao HIS_KSK_PROFILE (update theo ID - ho so la BANG CHINH, luon ton tai).
        /// Backend KHONG goi cong - chi luu trang thai do client (thu vien QD 831) bao ve.
        /// Tra ve so ban ghi da luu; chi tiet item loi tra qua Param.Messages.
        /// Tham khao api/HisKskSync/SaveSyncResult (khac: HIS_KSK_PROFILE neo theo ID, khong upsert theo khoa phu, khong tao moi).
        /// </summary>
        [Logger]
        public ApiResultObject<int> SaveSyncResult(List<HIS_KSK_PROFILE> listData)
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

                        // Validate 1: ID ho so hop le (ho so KSK phai ton tai san)
                        if (item.ID <= 0)
                        {
                            AddSyncItemError(item, "Thieu ID ho so KSK");
                            continue;
                        }

                        // Validate 2: trang thai dong bo hop le (1 Chua dong bo / 2 Da dong bo / 3 That bai)
                        if (!item.SYNC_RESULT_TYPE.HasValue
                            || !VALID_PROFILE_SYNC_RESULT_TYPES.Contains(item.SYNC_RESULT_TYPE.Value))
                        {
                            AddSyncItemError(item, "Trang thai dong bo khong hop le (SYNC_RESULT_TYPE=" + (item.SYNC_RESULT_TYPE.HasValue ? item.SYNC_RESULT_TYPE.Value.ToString() : "null") + ")");
                            continue;
                        }

                        // Validate 3: SYNC_TIME bat buoc khi da day (Da dong bo / That bai); Chua dong bo thi khong bat buoc
                        if (item.SYNC_RESULT_TYPE.Value != PROFILE_SYNC_RESULT__NOT_SYNCED
                            && (!item.SYNC_TIME.HasValue || item.SYNC_TIME.Value <= 0))
                        {
                            AddSyncItemError(item, "Thieu thoi gian dong bo (SYNC_TIME)");
                            continue;
                        }

                        // Validate 4: ho so KSK ton tai -> nap FULL row de update
                        // (BridgeDAO.Update ghi lai MOI cot; phai update tren ban ghi hien co de giu nguyen noi dung ho so,
                        //  chi sua cac cot trang thai dong bo - tranh null het cot client khong gui).
                        HIS_KSK_PROFILE existing = GetActiveProfileForSync(item.ID);
                        if (existing == null)
                        {
                            AddSyncItemError(item, "Ho so KSK khong ton tai");
                            continue;
                        }

                        // Cat ly do loi tranh vuot do dai cot SYNC_FAILD_REASON varchar2(4000) -> tranh ORA-12899 lam luu that bai
                        string faildReason = item.SYNC_FAILD_REASON;
                        if (!string.IsNullOrEmpty(faildReason) && faildReason.Length > 4000)
                        {
                            faildReason = faildReason.Substring(0, 4000);
                        }

                        // Chi cap nhat cac cot trang thai dong bo skss tren ban ghi hien co.
                        existing.SYNC_RESULT_TYPE = item.SYNC_RESULT_TYPE;
                        existing.SYNC_TIME = item.SYNC_TIME;
                        existing.SYNC_ID = item.SYNC_ID;
                        existing.TRANSACTION_CODE = item.TRANSACTION_CODE;
                        existing.SYNC_FAILD_REASON = faildReason;

                        if (DAOWorker.HisKskProfileDAO.Update(existing))
                        {
                            saved++;
                        }
                        else
                        {
                            AddSyncItemError(item, "Luu that bai");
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

        private void AddSyncItemError(HIS_KSK_PROFILE item, string message)
        {
            string full = string.Format("{0} (ID={1}, TDL_PATIENT_CODE={2})",
                message, item.ID, item.TDL_PATIENT_CODE);
            param.Messages.Add(full);
            Inventec.Common.Logging.LogSystem.Warn("HisKskProfile.SaveSyncResult: " + full);
        }

        /// <summary>Lay ban ghi HIS_KSK_PROFILE dang HOAT DONG theo ID de update trang thai dong bo; tra null neu khong co.</summary>
        private HIS_KSK_PROFILE GetActiveProfileForSync(long id)
        {
            HisKskProfileSO so = new HisKskProfileSO();
            so.listHisKskProfileExpression.Add(o => o.ID == id && o.IS_ACTIVE == 1);
            List<HIS_KSK_PROFILE> list = DAOWorker.HisKskProfileDAO.Get(so, param);
            return (list != null && list.Count > 0) ? list[0] : null;
        }
    }
}
