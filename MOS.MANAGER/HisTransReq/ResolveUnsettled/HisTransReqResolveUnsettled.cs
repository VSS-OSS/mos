using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisTransReq.ResolveUnsettled
{
    /// <summary>
    /// TKT-63. Ke toan dong giao dich "Tien da ve chua gach no" o man Danh sach QR:
    /// hoac da gach no tay, hoac da hoan tien cho nguoi benh.
    ///
    /// Day CHI ghi nhan ket qua xu ly tay len HIS_TRANS_REQ. Viec lap bien lai hay hoan tien
    /// deu do ke toan lam o man hinh nghiep vu tuong ung, khong lam o day -- de khong co
    /// duong nao tu dong sinh bien lai ngoai luong thu ngan binh thuong.
    /// </summary>
    class HisTransReqResolveUnsettled : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;

        internal HisTransReqResolveUnsettled(CommonParam paramResolve)
            : base(paramResolve)
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(HisTransReqResolveUnsettledSDO data, ref HIS_TRANS_REQ resultData)
        {
            bool result = false;
            try
            {
                if (data == null)
                {
                    LogSystem.Warn("HisTransReqResolveUnsettled: du lieu dau vao rong");
                    return false;
                }

                //Khoa cau hinh tat thi khong co nghiep vu nay. Vien khac goi nham cung khong doi gi.
                if (!HisTransReqCFG.QRPAYMENT_AUTO_CREDIT_MODE)
                {
                    LogSystem.Warn("HisTransReqResolveUnsettled: khoa MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE chua bat");
                    return false;
                }

                //RESOLVE_TYPE dung bang so rieng (1/2) chu khong phai bang SETTLE_STT (1/2/3).
                if (data.RESOLVE_TYPE != (short)HisTransReqCFG.ResolveType.MANUAL_SETTLE
                    && data.RESOLVE_TYPE != (short)HisTransReqCFG.ResolveType.MARK_REFUNDED)
                {
                    LogSystem.Warn("HisTransReqResolveUnsettled: RESOLVE_TYPE khong hop le: " + data.RESOLVE_TYPE);
                    return false;
                }

                HIS_TRANS_REQ raw = null;
                HisTransReqCheck checker = new HisTransReqCheck(param);
                if (!checker.VerifyId(data.TRANS_REQ_ID, ref raw) || raw == null)
                {
                    return false;
                }

                //Chi dong duoc giao dich dang treo. Giao dich da xu ly roi thi bo qua,
                //tranh hai nguoi cung bam hai nut khac nhau tren cung mot dong.
                if (raw.SETTLE_STT != (short)HisTransReqCFG.SettleStt.CREDITED_UNSETTLED)
                {
                    LogSystem.Warn(String.Format(
                        "HisTransReqResolveUnsettled: giao dich {0} khong con o trang thai cho xu ly (SETTLE_STT = {1})",
                        raw.TRANS_REQ_CODE, raw.SETTLE_STT));
                    return false;
                }

                //Anh xa tuong minh tu kieu xu ly sang trang thai gach no, khong gan thang.
                raw.SETTLE_STT = (data.RESOLVE_TYPE == (short)HisTransReqCFG.ResolveType.MANUAL_SETTLE)
                    ? (short)HisTransReqCFG.SettleStt.SETTLED
                    : (short)HisTransReqCFG.SettleStt.REFUNDED;
                raw.RESOLVE_TIME = Inventec.Common.DateTime.Get.Now();
                raw.RESOLVER = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                raw.UNSETTLED_REASON = AppendNote(raw.UNSETTLED_REASON, data.NOTE);

                if (!this.hisTransReqUpdate.Update(raw))
                {
                    throw new Exception("Cap nhat ket qua xu ly giao dich treo that bai. TRANS_REQ_ID = " + data.TRANS_REQ_ID);
                }

                LogSystem.Info(String.Format(
                    "TKT-63: giao dich {0} duoc dong tay. SETTLE_STT = {1}, nguoi xu ly = {2}",
                    raw.TRANS_REQ_CODE, raw.SETTLE_STT, raw.RESOLVER));

                resultData = raw;
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        /// <summary>Noi ghi chu cua ke toan vao sau ly do may ghi, cat cho vua cot 2000 ky tu.</summary>
        private string AppendNote(string reason, string note)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(note))
                {
                    return reason;
                }
                string merged = String.IsNullOrWhiteSpace(reason) ? note : (reason + " | Ghi chu: " + note);
                return merged.Length > 2000 ? merged.Substring(0, 2000) : merged;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return reason;
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTransReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
