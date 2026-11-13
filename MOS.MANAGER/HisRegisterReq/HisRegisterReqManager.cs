using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using MOS.SDO;

namespace MOS.MANAGER.HisRegisterReq
{
    public partial class HisRegisterReqManager : BusinessBase
    {
        public HisRegisterReqManager()
            : base()
        {

        }

        public HisRegisterReqManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HIS_REGISTER_REQ>> Get(HisRegisterReqFilterQuery filter)
        {
            ApiResultObject<List<HIS_REGISTER_REQ>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_REGISTER_REQ> resultData = null;
                if (valid)
                {
                    //Duong dan nay cho phep goi khong can dang nhap (man Ki-ot). Khong cho phep
                    //nguoi goi an danh DO ban ghi theo so dinh danh: neu khong, chi can thu tung
                    //so CCCD la liet ke duoc phieu cap so cua nguoi benh khac
                    if (this.IsAllowedAnonymousFilter(filter))
                    {
                        resultData = new HisRegisterReqGet(param).Get(filter);
                    }
                    else
                    {
                        resultData = new List<HIS_REGISTER_REQ>();
                    }

                    //Khi yeu cau khong kem ma dang nhap hop le thi xoa trang IDENTITY_JSON de khong
                    //lo thong tin dinh danh nguoi benh qua duong dan an danh. Cac truong khac giu nguyen
                    this.ClearIdentityJsonIfAnonymous(resultData);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Yeu cau co kem ma dang nhap hop le hay khong.
        /// Goi an danh thi ResourceTokenManager.GetLoginName() tra ve null vi filter xac thuc
        /// khong chay tren action co [AllowAnonymous].
        /// Khong xac dinh duoc nguoi dung thi coi nhu an danh cho an toan
        /// </summary>
        private bool IsAnonymousRequest()
        {
            try
            {
                return string.IsNullOrWhiteSpace(Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return true;
            }
        }

        /// <summary>
        /// Yeu cau an danh KHONG duoc tra cuu theo so dinh danh.
        /// Tra ve false de tu choi han: neu chi bo dieu kien loc thi tap ket qua lai RONG HON
        /// (tra ve ca phieu cua nguoi khac), con neu cho tra cuu thi chi can do tung so CCCD/
        /// ma the BHYT la liet ke duoc phieu cap so cua nguoi benh khac
        /// </summary>
        private bool IsAllowedAnonymousFilter(HisRegisterReqFilterQuery filter)
        {
            if (filter == null || !this.IsAnonymousRequest())
            {
                return true;
            }

            if (!string.IsNullOrWhiteSpace(filter.IDENTITY_NUMBER__EXACT))
            {
                Inventec.Common.Logging.LogSystem.Warn("Yeu cau an danh tra cuu theo so dinh danh, da tu choi.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Xoa trang IDENTITY_JSON tren tung ban ghi khi yeu cau khong kem ma dang nhap hop le
        /// </summary>
        private void ClearIdentityJsonIfAnonymous(List<HIS_REGISTER_REQ> data)
        {
            if (data == null || data.Count <= 0 || !this.IsAnonymousRequest())
            {
                return;
            }

            foreach (HIS_REGISTER_REQ item in data)
            {
                item.IDENTITY_JSON = null;
            }
        }
        [Logger]
        public ApiResultObject<HIS_REGISTER_REQ> Create(HIS_REGISTER_REQ data)
        {
            ApiResultObject<HIS_REGISTER_REQ> result = new ApiResultObject<HIS_REGISTER_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_REGISTER_REQ resultData = null;
                if (valid && new HisRegisterReqCreate(param).Create(data))
                {
                    resultData = data;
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
        public ApiResultObject<HIS_REGISTER_REQ> Update(HIS_REGISTER_REQ data)
        {
            ApiResultObject<HIS_REGISTER_REQ> result = new ApiResultObject<HIS_REGISTER_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_REGISTER_REQ resultData = null;
                if (valid && new HisRegisterReqUpdate(param).Update(data))
                {
                    resultData = data;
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
        public ApiResultObject<HIS_REGISTER_REQ> ChangeLock(long id)
        {
            ApiResultObject<HIS_REGISTER_REQ> result = new ApiResultObject<HIS_REGISTER_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_REGISTER_REQ resultData = null;
                if (valid)
                {
                    new HisRegisterReqLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_REGISTER_REQ> Lock(long id)
        {
            ApiResultObject<HIS_REGISTER_REQ> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_REGISTER_REQ resultData = null;
                if (valid)
                {
                    new HisRegisterReqLock(param).Lock(id, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HIS_REGISTER_REQ> Unlock(long id)
        {
            ApiResultObject<HIS_REGISTER_REQ> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_REGISTER_REQ resultData = null;
                if (valid)
                {
                    new HisRegisterReqLock(param).Unlock(id, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<bool> Delete(long id)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisRegisterReqTruncate(param).Truncate(id);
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
        public ApiResultObject<V_HIS_REGISTER_REQ> CreateSdo(HisRegisterReqSDO data)
        {
            ApiResultObject<V_HIS_REGISTER_REQ> result = new ApiResultObject<V_HIS_REGISTER_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                V_HIS_REGISTER_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisRegisterReqCreateSdo(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HisRegisterReqWithIdentityResultSDO> CreateWithIdentity(HisRegisterReqWithIdentitySDO data)
        {
            ApiResultObject<HisRegisterReqWithIdentityResultSDO> result = new ApiResultObject<HisRegisterReqWithIdentityResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisRegisterReqWithIdentityResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisRegisterReqCreateWithIdentity(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> CallPatient(CallPatientSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisRegisterReqCallPatient(param).Run(data);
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
    }
}
