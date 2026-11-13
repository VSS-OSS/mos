using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.StockByWarehouse;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMaterialType
{
    public partial class HisMaterialTypeManager
    {
        /// <summary>
        /// Tra cuu ton kho vat tu theo ky - chieu doc (tung kho la 1 hang).
        /// Tra ve ton dau / nhap / xuat / ton cuoi cho 1 loai vat tu tai tat ca cac kho.
        /// </summary>
        [Logger]
        public ApiResultObject<List<StockByWarehouseResultSDO>> GetStockByWarehouseVertical(HisMaterialTypeStockByWarehouseReqSDO req)
        {
            ApiResultObject<List<StockByWarehouseResultSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(req);
                List<StockByWarehouseResultSDO> resultData = null;
                if (valid)
                {
                    resultData = new StockByWarehouseProcessor(param, StockMediType.Material)
                        .Process(req.MATERIAL_TYPE_ID, req.MEDI_STOCK_IDs, req.FROM_TIME, req.TO_TIME);
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
