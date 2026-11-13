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
        /// Tong hop so lieu du tru - VAT TU: 1 dong / 1 loai vat tu, gop toan vien tren cac kho da chon,
        /// kem so lieu thau / ton dau / nhap moi / so su dung / ton cuoi / xuat nhieu nhat / gia sau VAT.
        /// API POST /api/HisMediStockMaty/GetForAnticipate (plugin AnticipateCreateV2, loai Vat tu).
        /// Cung service chung 3.1.1 (<see cref="MediAnticipateSummaryProcessor"/>), tham so hoa nguon = Vat tu.
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisMediStockMatyGetForAnticipateResultSDO>> GetForAnticipate(HisMediStockMatyGetForAnticipateReqSDO req)
        {
            ApiResultObject<List<HisMediStockMatyGetForAnticipateResultSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(req);
                List<HisMediStockMatyGetForAnticipateResultSDO> resultData = null;
                if (valid)
                {
                    List<MediAnticipateSummaryRowSDO> rows = new MediAnticipateSummaryProcessor(param)
                        .Process(AnticipateItemKind.Material, req.MEDI_STOCK_IDs, req.FROM_TIME, req.TO_TIME, req.MATERIAL_TYPE_CODE, req.MATERIAL_TYPE_NAME, req.IS_ACTIVE);
                    resultData = rows == null ? null : rows.Select(ToResultSdo).ToList();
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

        /// <summary>Anh xa dong trung gian (neutral) sang SDO Vat tu (MATERIAL_TYPE_*).</summary>
        private static HisMediStockMatyGetForAnticipateResultSDO ToResultSdo(MediAnticipateSummaryRowSDO r)
        {
            return new HisMediStockMatyGetForAnticipateResultSDO
            {
                MATERIAL_TYPE_ID = r.TYPE_ID,
                MATERIAL_TYPE_CODE = r.TYPE_CODE,
                MATERIAL_TYPE_NAME = r.TYPE_NAME,
                CONCENTRA = r.CONCENTRA,
                UNIT_NAME = r.UNIT_NAME,
                MANUFACTURER_NAME = r.MANUFACTURER_NAME,
                PRODUCER_NAME = r.PRODUCER_NAME,
                SUPPLIER_NAME = r.SUPPLIER_NAME,
                BID_AMOUNT = r.BID_AMOUNT,
                BID_IMPORTED_AMOUNT = r.BID_IMPORTED_AMOUNT,
                BID_REMAIN_AMOUNT = r.BID_REMAIN_AMOUNT,
                OPEN_QUANTITY = r.OPEN_QUANTITY,
                NEW_IMPORT_QUANTITY = r.NEW_IMPORT_QUANTITY,
                USED_QUANTITY = r.USED_QUANTITY,
                CLOSE_QUANTITY = r.CLOSE_QUANTITY,
                MAX_EXPORT_QUANTITY = r.MAX_EXPORT_QUANTITY,
                MAX_EXPORT_MONTH = r.MAX_EXPORT_MONTH,
                EXP_PRICE_VAT = r.EXP_PRICE_VAT
            };
        }
    }
}
