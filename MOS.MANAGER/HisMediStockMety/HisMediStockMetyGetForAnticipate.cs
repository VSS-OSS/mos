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
        /// Tong hop so lieu du tru - THUOC: 1 dong / 1 loai thuoc, gop toan vien tren cac kho da chon,
        /// kem so lieu thau / ton dau / nhap moi / so su dung / ton cuoi / xuat nhieu nhat / gia sau VAT.
        /// API POST /api/HisMediStockMety/GetForAnticipate (plugin AnticipateCreateV2).
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisMediStockMetyGetForAnticipateResultSDO>> GetForAnticipate(HisMediStockMetyGetForAnticipateReqSDO req)
        {
            ApiResultObject<List<HisMediStockMetyGetForAnticipateResultSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(req);
                List<HisMediStockMetyGetForAnticipateResultSDO> resultData = null;
                if (valid)
                {
                    List<MediAnticipateSummaryRowSDO> rows = new MediAnticipateSummaryProcessor(param)
                        .Process(AnticipateItemKind.Medicine, req.MEDI_STOCK_IDs, req.FROM_TIME, req.TO_TIME, req.MEDICINE_TYPE_CODE, req.MEDICINE_TYPE_NAME, req.IS_ACTIVE);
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

        /// <summary>Anh xa dong trung gian (neutral) sang SDO Thuoc (MEDICINE_TYPE_*).</summary>
        private static HisMediStockMetyGetForAnticipateResultSDO ToResultSdo(MediAnticipateSummaryRowSDO r)
        {
            return new HisMediStockMetyGetForAnticipateResultSDO
            {
                MEDICINE_TYPE_ID = r.TYPE_ID,
                MEDICINE_TYPE_CODE = r.TYPE_CODE,
                MEDICINE_TYPE_NAME = r.TYPE_NAME,
                ACTIVE_INGR_BHYT_NAME = r.ACTIVE_INGR_BHYT_NAME,
                CONCENTRA = r.CONCENTRA,
                UNIT_NAME = r.UNIT_NAME,
                USE_FORM_NAME = r.USE_FORM_NAME,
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
