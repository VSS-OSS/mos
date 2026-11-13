using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.StockByWarehouse;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMediStockMety
{
    public partial class HisMediStockMetyManager
    {
        /// <summary>
        /// Ton kho nhap xuat ton - THUOC: danh sach thuoc x kho kem tong nhap/xuat trong ky va ton cuoi ky.
        /// API POST /api/HisMediStockMety/GetWithImpExp
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisMediStockMetyImpExpResultSDO>> GetWithImpExp(HisMediStockMetyImpExpReqSDO req)
        {
            ApiResultObject<List<HisMediStockMetyImpExpResultSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(req);
                List<HisMediStockMetyImpExpResultSDO> resultData = null;
                if (valid)
                {
                    List<StockImpExpRowSDO> rows = new StockImpExpByTypeProcessor(param, StockMediType.Medicine)
                        .Process(req.MEDI_STOCK_IDs, req.FROM_TIME, req.TO_TIME, req.MEDICINE_TYPE_CODE, req.MEDICINE_TYPE_NAME, req.IS_ACTIVE);

                    if (rows != null)
                    {
                        resultData = rows.Select(o => new HisMediStockMetyImpExpResultSDO
                        {
                            MEDI_STOCK_ID = o.MEDI_STOCK_ID,
                            MEDI_STOCK_CODE = o.MEDI_STOCK_CODE,
                            MEDI_STOCK_NAME = o.MEDI_STOCK_NAME,
                            MEDICINE_TYPE_ID = o.TYPE_ID,
                            MEDICINE_TYPE_CODE = o.TYPE_CODE,
                            MEDICINE_TYPE_NAME = o.TYPE_NAME,
                            ACTIVE_INGR_BHYT_NAME = o.ACTIVE_INGR_BHYT_NAME,
                            CONCENTRA = o.CONCENTRA,
                            PACKING_TYPE_NAME = o.PACKING_TYPE_NAME,
                            USE_FORM_NAME = o.USE_FORM_NAME,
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
