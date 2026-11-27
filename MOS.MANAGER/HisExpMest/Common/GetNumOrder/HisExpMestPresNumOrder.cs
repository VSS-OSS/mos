using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMest.Common.GetNumOrder
{
    /// <summary>
    /// Viec 57983: cap STT phat thuoc khi luu don ngoai tru. Mot so chung cho ca luot kham
    /// trong ngay, theo khu vuc cua kho xuat.
    ///
    /// Tranh chap: buoc tim-roi-cap khong khoa dong du lieu, hai phong kham bam Luu cung luc
    /// co the lam mot luot kham ra hai so. Muon chac thi dua buoc nay xuong PL/SQL co FOR UPDATE.
    /// </summary>
    class HisExpMestPresNumOrder : BusinessBase
    {
        //So da cap trong cung mot lan luu, de cac phieu cung khu vuc chi hoi DB mot lan
        private readonly Dictionary<long, long> numOrderByArea = new Dictionary<long, long>();

        internal HisExpMestPresNumOrder()
            : base()
        {
        }

        internal HisExpMestPresNumOrder(CommonParam paramNumOrder)
            : base(paramNumOrder)
        {
        }

        /// <summary>
        /// Lay so da co cua luot kham, hoac cap so moi. Tra null neu cau hinh tat.
        /// </summary>
        internal long? GetOrIssue(long? treatmentId, long? mediStockId)
        {
            long? result = null;
            try
            {
                if (!HisExpMestCFG.ISSUE_NUM_ORDER_ON_OUT_PATIENT_PRES)
                {
                    return null;
                }

                if (!treatmentId.HasValue || treatmentId.Value <= 0 || !mediStockId.HasValue)
                {
                    LogSystem.Warn("Thieu ho so dieu tri hoac kho xuat, khong cap STT phat thuoc."
                        + " TreatmentId: " + treatmentId + ", MediStockId: " + mediStockId);
                    return null;
                }

                long? areaId = this.GetAreaId(mediStockId.Value);
                if (!areaId.HasValue)
                {
                    LogSystem.Warn("Khong xac dinh duoc khu vuc cua kho xuat, khong cap STT phat thuoc."
                        + " MediStockId: " + mediStockId);
                    return null;
                }

                if (this.numOrderByArea.ContainsKey(areaId.Value))
                {
                    return this.numOrderByArea[areaId.Value];
                }

                long? existed = this.GetExistedNumOrder(treatmentId.Value, areaId.Value);
                if (existed.HasValue)
                {
                    this.numOrderByArea[areaId.Value] = existed.Value;
                    return existed;
                }

                string date = DateTime.Now.ToString("ddMMyy");
                long? numOrder = new HisExpMestGetNumOrder(param).GetNumOrder(
                    new ExpMestGetNumOrderSDO(long.Parse(date), areaId.Value));
                if (numOrder.HasValue)
                {
                    this.numOrderByArea[areaId.Value] = numOrder.Value;
                }
                result = numOrder;
            }
            catch (Exception ex)
            {
                //Cap STT that bai khong duoc lam hong viec luu don
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Khu vuc cua kho xuat. Phong khong khai khu vuc thi dung 0, giong man Tong hop.
        /// </summary>
        private long? GetAreaId(long mediStockId)
        {
            V_HIS_MEDI_STOCK stock = HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == mediStockId);
            if (stock == null)
            {
                return null;
            }
            V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == stock.ROOM_ID);
            if (room == null)
            {
                return null;
            }
            return room.AREA_ID.HasValue ? room.AREA_ID.Value : MOS.UTILITY.Constant.IS_FALSE;
        }

        /// <summary>
        /// Tim so da cap cho luot kham, trong ngay, cung khu vuc, tren phieu chua phat xong.
        /// </summary>
        private long? GetExistedNumOrder(long treatmentId, long areaId)
        {
            HisExpMestFilterQuery filter = new HisExpMestFilterQuery();
            filter.TDL_TREATMENT_ID = treatmentId;
            filter.HAS_EXP_MEST_TYPE_ID_IS_DPK_OR_THPK = true;
            List<HIS_EXP_MEST> expMests = new HisExpMestGet().Get(filter);
            if (!IsNotNullOrEmpty(expMests))
            {
                return null;
            }

            long today = long.Parse(DateTime.Now.ToString("yyyyMMdd"));
            var candidates = expMests.Where(o => o.NUM_ORDER.HasValue
                    //Don da phat xong hoac tu choi phat thi don ke sau nhan so moi
                    && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                    && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REJECT
                    //So dem lai tu 1 moi ngay nen chi dung lai so cap trong hom nay
                    && o.CREATE_TIME.HasValue && (o.CREATE_TIME.Value / 1000000) == today
                    && this.GetAreaId(o.MEDI_STOCK_ID) == areaId)
                .ToList();

            if (!IsNotNullOrEmpty(candidates))
            {
                return null;
            }
            return candidates.Select(o => o.NUM_ORDER.Value).Min();
        }
    }
}
