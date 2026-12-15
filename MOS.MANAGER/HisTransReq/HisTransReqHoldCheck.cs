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
    /// Giu cho duoc suy ra tu cac cot san co, khong them cot nao:
    /// - Yeu cau dang cho quet ma (REQUEST), chua co ma giao dich ngan hang va con han EXPIRED_TIME.
    /// - Hoac tien da ve nhung chua gach no duoc: da co BANK_TRANS_CODE va BANK_JSON_DATA nhung
    ///   chua co giao dich nao tro toi yeu cau. Tien dang nam o vien, phai chan thu tien mat cho
    ///   toi khi ke toan xu ly xong.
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

                //Hai nhanh deu nam trong trang thai REQUEST: yeu cau da hoan thanh, that bai hay
                //da huy thi khong con giu cho nua.
                string sql = "SELECT * FROM HIS_TRANS_REQ TR WHERE TR.TREATMENT_ID = :param1"
                    + " AND NVL(TR.IS_DELETE, 0) = 0"
                    + " AND TR.TRANS_REQ_STT_ID = :param2"
                    //(1) dang cho nguoi benh quet ma, chua co tien ve, con han giu cho
                    + " AND ( (TR.BANK_TRANS_CODE IS NULL AND TR.EXPIRED_TIME IS NOT NULL AND TR.EXPIRED_TIME > :param3)"
                    //(2) tien da ve nhung chua lap duoc bien lai
                    + "    OR (TR.BANK_TRANS_CODE IS NOT NULL AND TR.BANK_JSON_DATA IS NOT NULL"
                    + "        AND NOT EXISTS (SELECT 1 FROM HIS_TRANSACTION T WHERE T.TRANS_REQ_ID = TR.ID)) )"
                    + " ORDER BY TR.ID DESC";

                Dictionary<string, object> ps = new Dictionary<string, object>();
                SqlBind.AddP(ps, treatmentId.Value);
                SqlBind.AddP(ps, IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST);
                SqlBind.AddP(ps, now);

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

            //Co ma giao dich ngan hang nghia la tien da ve: khi do moc thoi gian dang ke la luc
            //ngan hang bao co, khong phai han giu cho.
            bool credited = !String.IsNullOrWhiteSpace(holding.BANK_TRANS_CODE);
            MessageUtil.SetMessage(param,
                MOS.LibraryMessage.Message.Enum.HisTransReq_HoSoDangChoThanhToanQrKhongDuocThuTienMat,
                holding.AMOUNT.ToString("#,##0"),
                FormatTime(credited ? holding.BANK_QUERY_TIME : holding.EXPIRED_TIME));
            Inventec.Common.Logging.LogSystem.Info(string.Format(
                "TKT-63: chan thu tien mat vi dang giu cho. TREATMENT_ID = {0}, TRANS_REQ_ID = {1}, tien da ve = {2}, EXPIRED_TIME = {3}",
                treatmentId, holding.ID, credited, holding.EXPIRED_TIME));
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
