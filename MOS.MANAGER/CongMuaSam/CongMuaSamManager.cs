using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisImpMest;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Tich hop Cong mua sam (vCong 58605). API cho Cong mua sam goi (Tai lieu API v0.3 muc 4)
    /// va API kiem tra cho man hinh HIS (muc 5).
    /// Loi nghiep vu: Success = false kem Message. Loi he thong: nem ngoai le de API tra 500.
    /// </summary>
    public class CongMuaSamManager : BusinessBase
    {
        public CongMuaSamManager()
            : base()
        {
        }

        public CongMuaSamManager(CommonParam param)
            : base(param)
        {
        }

        public CmsResult<CmsWarehouseTDO> GetWarehouses(CmsWarehouseFilter filter)
        {
            return Ok(new CmsCatalogGet(param).GetWarehouses(filter ?? new CmsWarehouseFilter()));
        }

        public CmsResult<CmsUserTDO> GetUsers(CmsUserFilter filter)
        {
            return Ok(new CmsCatalogGet(param).GetUsers(filter ?? new CmsUserFilter()));
        }

        public CmsResult<CmsMaterialTDO> GetMaterials(CmsMaterialFilter filter)
        {
            filter = filter ?? new CmsMaterialFilter();
            CmsMaterialGet getter = new CmsMaterialGet(param);
            string message = null;
            if (!getter.Validate(filter, ref message)) return Fail<CmsMaterialTDO>(message);
            return Ok(getter.Get(filter));
        }

        public CmsResult<CmsReceiptTDO> GetReceipts(CmsReceiptFilter filter)
        {
            filter = filter ?? new CmsReceiptFilter();
            CmsReceiptGet getter = new CmsReceiptGet(param);
            string message = null;
            if (!getter.Validate(filter, ref message)) return Fail<CmsReceiptTDO>(message);
            List<CmsReceiptTDO> data = getter.Get(filter, ref message);
            return data == null ? Fail<CmsReceiptTDO>(message) : Ok(data);
        }

        public CmsResult<CmsBidItemTDO> GetBidItems(CmsBidItemFilter filter)
        {
            filter = filter ?? new CmsBidItemFilter();
            CmsBidItemGet getter = new CmsBidItemGet(param);
            string message = null;
            if (!getter.Validate(filter, ref message)) return Fail<CmsBidItemTDO>(message);
            return Ok(getter.Get(filter));
        }

        public CmsResult<CmsStockTDO> GetStock(CmsStockFilter filter)
        {
            filter = filter ?? new CmsStockFilter();
            CmsStockGet getter = new CmsStockGet(param);
            string message = null;
            if (!getter.ValidateStock(filter, ref message)) return Fail<CmsStockTDO>(message);
            return Ok(getter.GetStock(filter));
        }

        public CmsResult<CmsStockMovementTDO> GetStockMovements(CmsStockMovementFilter filter)
        {
            filter = filter ?? new CmsStockMovementFilter();
            CmsStockGet getter = new CmsStockGet(param);
            string message = null;
            if (!getter.ValidateMovement(filter, ref message)) return Fail<CmsStockMovementTDO>(message);
            return Ok(getter.GetMovement(filter));
        }

        private static CmsResult<T> Ok<T>(List<T> data)
        {
            return new CmsResult<T> { Success = true, Message = "OK", Data = data ?? new List<T>() };
        }

        private static CmsResult<T> Fail<T>(string message)
        {
            return new CmsResult<T> { Success = false, Message = message };
        }

        // ===================== API kiem tra cho man hinh HIS =====================

        [Logger]
        public ApiResultObject<CongMuaSamCheckResultSDO> CheckImpMest(long impMestId)
        {
            ApiResultObject<CongMuaSamCheckResultSDO> result = new ApiResultObject<CongMuaSamCheckResultSDO>(null);
            try
            {
                HIS_IMP_MEST impMest = new HisImpMestGet().GetById(impMestId);
                CongMuaSamCheckResultSDO resultData = null;
                if (impMest != null)
                {
                    resultData = new CongMuaSamCheck(param).GetCheckResult(impMest);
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
        public ApiResultObject<CongMuaSamCheckResultSDO> CheckExpMest(long expMestId)
        {
            ApiResultObject<CongMuaSamCheckResultSDO> result = new ApiResultObject<CongMuaSamCheckResultSDO>(null);
            try
            {
                HIS_EXP_MEST expMest = new HisExpMestGet().GetById(expMestId);
                CongMuaSamCheckResultSDO resultData = null;
                if (expMest != null)
                {
                    resultData = new CongMuaSamCheck(param).GetCheckResult(expMest);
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
    }
}
