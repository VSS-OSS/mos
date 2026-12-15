using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransReq
{
    /// <summary>
    /// TKT-63. Tra cuu xem ho so co phan tien nao dang bi giu cho boi mot giao dich QR hay khong.
    ///
    /// Dung chung cho hai cho: tang lap bien lai (chan thu tien mat) va chuc nang chu dong hoi
    /// ngan hang (chan chot trang thai lan hai). Dat o mot cho de hai ben khong the hieu khac nhau.
    ///
    /// Giu cho duoc suy ra tu trang thai, khong can don tay:
    /// - Yeu cau dang cho quet ma (REQUEST) va chua qua han giu cho.
    /// - Hoac tien da ve nhung chua gach no duoc: tien that su dang nam o vien, phai chan
    ///   thu tien mat cho toi khi ke toan xu ly xong.
    /// Yeu cau da huy / da that bai / da gach no deu tu dong roi khoi dieu kien tren.
    /// </summary>
    class HisTransReqHoldCheck : BusinessBase
    {
        internal HisTransReqHoldCheck(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Tra ve yeu cau thanh toan dang giu cho cua ho so, null neu khong co.
        /// Vien chua bat che do ghi co tu dong thi tra null ngay, khong chay truy van nao.
        /// </summary>
        internal HIS_TRANS_REQ GetHolding(long? treatmentId)
        {
            try
            {
                if (!HisTransReqCFG.QRPAYMENT_AUTO_CREDIT_MODE || !treatmentId.HasValue)
                {
                    return null;
                }

                long now = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now) ?? 0;

                string sql = "SELECT * FROM HIS_TRANS_REQ TR WHERE TR.TREATMENT_ID = :param1"
                    + " AND NVL(TR.IS_DELETE, 0) = 0"
                    + " AND ( (TR.TRANS_REQ_STT_ID = :param2 AND TR.HOLD_EXPIRE_TIME IS NOT NULL AND TR.HOLD_EXPIRE_TIME > :param3)"
                    + "    OR (TR.SETTLE_STT = :param4) )"
                    + " ORDER BY TR.ID DESC";

                Dictionary<string, object> ps = new Dictionary<string, object>();
                SqlBind.AddP(ps, treatmentId.Value);
                SqlBind.AddP(ps, IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST);
                SqlBind.AddP(ps, now);
                SqlBind.AddP(ps, (short)HisTransReqCFG.SettleStt.CREDITED_UNSETTLED);

                List<HIS_TRANS_REQ> rs = DAOWorker.SqlDAO.GetSql<HIS_TRANS_REQ>(sql, ps);
                return IsNotNullOrEmpty(rs) ? rs.First() : null;
            }
            catch (Exception ex)
            {
                //Khong duoc de loi tra cuu lam hong nghiep vu thu tien dang chay binh thuong.
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Chan thu tien mat khi ho so dang giu cho. Tra ve true nghia la duoc phep di tiep.
        /// </summary>
        internal bool IsNotHolding(long? treatmentId)
        {
            HIS_TRANS_REQ holding = this.GetHolding(treatmentId);
            if (holding == null)
            {
                return true;
            }

            MessageUtil.SetMessage(param,
                MOS.LibraryMessage.Message.Enum.HisTransReq_HoSoDangChoThanhToanQrKhongDuocThuTienMat,
                holding.AMOUNT.ToString("#,##0"),
                FormatTime(holding.SETTLE_STT == (short)HisTransReqCFG.SettleStt.CREDITED_UNSETTLED
                    ? holding.CREDIT_TIME
                    : holding.HOLD_EXPIRE_TIME));
            Inventec.Common.Logging.LogSystem.Info(string.Format(
                "TKT-63: chan thu tien mat vi dang giu cho. TREATMENT_ID = {0}, TRANS_REQ_ID = {1}, SETTLE_STT = {2}, HOLD_EXPIRE_TIME = {3}",
                treatmentId, holding.ID, holding.SETTLE_STT, holding.HOLD_EXPIRE_TIME));
            return false;
        }

        /// <summary>Doi so yyyyMMddHHmmss sang chuoi cho nguoi doc.</summary>
        private static string FormatTime(long? value)
        {
            try
            {
                if (!value.HasValue || value.Value <= 0) { return ""; }
                string s = value.Value.ToString();
                if (s.Length < 12) { return s; }
                return string.Format("{0}:{1} {2}/{3}/{4}",
                    s.Substring(8, 2), s.Substring(10, 2), s.Substring(6, 2), s.Substring(4, 2), s.Substring(0, 4));
            }
            catch
            {
                return "";
            }
        }
    }
}
