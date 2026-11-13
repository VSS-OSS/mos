using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.StockByWarehouse;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMediStockMaty
{
    public partial class HisMediStockMatyManager
    {
        /// <summary>
        /// Ton kho nhap xuat ton - VAT TU: danh sach vat tu x kho kem tong nhap/xuat trong ky va ton cuoi ky.
        /// API POST /api/HisMediStockMaty/GetWithImpExp
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisMediStockMatyImpExpResultSDO>> GetWithImpExp(HisMediStockMatyImpExpReqSDO req)
        {
            ApiResultObject<List<HisMediStockMatyImpExpResultSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(req);
                List<HisMediStockMatyImpExpResultSDO> resultData = null;
                if (valid)
                {
                    List<StockImpExpRowSDO> rows = new StockImpExpByTypeProcessor(param, StockMediType.Material)
                        .Process(req.MEDI_STOCK_IDs, req.FROM_TIME, req.TO_TIME, req.MATERIAL_TYPE_CODE, req.MATERIAL_TYPE_NAME, req.IS_ACTIVE);

                    if (rows != null)
                    {
                        resultData = rows.Select(o => new HisMediStockMatyImpExpResultSDO
                        {
                            MEDI_STOCK_ID = o.MEDI_STOCK_ID,
                            MEDI_STOCK_CODE = o.MEDI_STOCK_CODE,
                            MEDI_STOCK_NAME = o.MEDI_STOCK_NAME,
                            MATERIAL_TYPE_ID = o.TYPE_ID,
                            MATERIAL_TYPE_CODE = o.TYPE_CODE,
                            MATERIAL_TYPE_NAME = o.TYPE_NAME,
                            UNIT_NAME = o.UNIT_NAME,
                            IMP_PRICE = o.IMP_PRICE,
                            AMOUNT = o.AMOUNT,
                            TOTAL_IMP_QUANTITY = o.TOTAL_IMP_QUANTITY,
                            TOTAL_EXP_QUANTITY = o.TOTAL_EXP_QUANTITY,
                            CLOSE_QUANTITY = o.CLOSE_QUANTITY
                        }).ToList();
                    }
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
