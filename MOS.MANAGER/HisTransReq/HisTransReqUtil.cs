using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq
{
    class HisTransReqUtil
    {
        /// <summary>
        /// Dich vu co lam phat sinh yeu cau thanh toan tu sinh hay khong.
        /// Config tat (mac dinh): giu nguyen hanh vi cu - chi tinh dich vu KHONG thuoc doi tuong BHYT.
        /// Config bat: tinh ca dich vu doi tuong BHYT, vi phan dong chi tra nam o nhom nay.
        /// </summary>
        public static bool IsSereServForTransReq(HIS_SERE_SERV sereServ)
        {
            if (sereServ == null)
                return false;

            if (!(sereServ.VIR_TOTAL_PATIENT_PRICE > 0))
                return false;

            return HisTransReqCFG.AUTO_CREATE_INCLUDE_BHYT_OPTION
                || sereServ.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
        }

        /// <summary>
        /// Danh sach co it nhat mot dich vu lam phat sinh yeu cau thanh toan tu sinh hay khong.
        /// </summary>
        public static bool HasSereServForTransReq(List<HIS_SERE_SERV> sereServs)
        {
            if (sereServs == null || sereServs.Count <= 0)
                return false;

            return sereServs.Exists(o => IsSereServForTransReq(o));
        }


        /// <summary>
        /// Loai yeu cau thanh toan: theo don thuoc/vat tu mua ngoai tai nha thuoc.
        /// Bo hang so dung chung (IMSys.DbConfig.HIS_RS) chi duoc cung cap duoi dang thu vien
        /// bien dich san, khong bo sung duoc gia tri moi, nen khai o tang nghiep vu MOS.
        /// Cot TRANS_REQ_TYPE la so nguyen tu do, khong rang buoc khoa ngoai.
        /// Cac gia tri hien hanh nam trong dai 1-7; chon 99 de tach han khoi dai do.
        /// </summary>
        public const short TRANS_REQ_TYPE__BY_OUT_STOCK_PRES = 99;

        /// <summary>
        /// Yeu cau thanh toan co phai cua don thuoc/vat tu mua ngoai hay khong.
        /// Khong phu thuoc ngan hang nao.
        /// </summary>
        public static bool IsOutStockPresTransReq(HIS_TRANS_REQ transReq)
        {
            return transReq != null
                && transReq.TRANS_REQ_TYPE.HasValue
                && transReq.TRANS_REQ_TYPE.Value == TRANS_REQ_TYPE__BY_OUT_STOCK_PRES;
        }

        /// <summary>
        /// Yeu cau QR VietinBank (CTG) ma ngan hang da bao thanh toan (da luu callback co chu ky vao BANK_JSON_DATA)
        /// nhung HIS chua ghi nhan duoc giao dich vi loi he thong/cau hinh: trang thai van la "Yeu cau",
        /// cho ngan hang goi lai hoac tien trinh bu (HisTransReqBankRecover) xu ly.
        /// </summary>
        public static bool IsPendingBankPayment(HIS_TRANS_REQ transReq)
        {
            return transReq != null
                && transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST
                && transReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_CTG_STR
                && !String.IsNullOrWhiteSpace(transReq.BANK_TRANS_CODE)
                && !String.IsNullOrWhiteSpace(transReq.BANK_JSON_DATA);
        }

        /// <summary>
        /// HIS da ghi nhan giao dich cho yeu cau thanh toan chua.
        /// - Thanh toan theo giao dich (TRANS_REQ_TYPE = 5): giao dich co san tu truoc, chi tinh la da ghi nhan
        ///   khi da duoc gan ma giao dich ngan hang.
        /// - Cac loai khac: co giao dich tro toi yeu cau (ke ca giao dich da huy) la da ghi nhan.
        /// Truy van loi (DAO nuot loi, tra ve 0) thi coi nhu DA ghi nhan de khong tao trung giao dich.
        /// </summary>
        public static bool HasRecordedTransaction(HIS_TRANS_REQ transReq)
        {
            if (transReq == null)
            {
                return true;
            }
            string sql = transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION
                ? "SELECT COUNT(1) + 1 FROM HIS_TRANSACTION WHERE TRANS_REQ_ID = :param1 AND BANK_TRANSACTION_CODE IS NOT NULL"
                : "SELECT COUNT(1) + 1 FROM HIS_TRANSACTION WHERE TRANS_REQ_ID = :param1";
            decimal countPlusOne = MOS.MANAGER.Base.DAOWorker.SqlDAO.GetSqlSingle<decimal>(sql, transReq.ID);
            if (countPlusOne <= 0)
            {
                Inventec.Common.Logging.LogSystem.Error("Khong kiem tra duoc giao dich cua yeu cau thanh toan (truy van loi) => coi nhu da co giao dich. TRANS_REQ_ID: " + transReq.ID);
                return true;
            }
            return countPlusOne > 1;
        }

        public static decimal RoundAmount(decimal value)
        {
            decimal result = 0;
            var option = HisTransReqCFG.AUTO_ROUND_AMOUNT_OPTION;
            switch (option)
            {
                case 1 :
                    result = Math.Round(value, MidpointRounding.AwayFromZero);
                    break;
                default:
                    result = Math.Ceiling(value);
                    break;
            }
            return result;
        }

        /// <summary>
        /// TKT-63: giu cho phan tien dang cho nguoi benh quet ma, de thu ngan khong thu tien mat
        /// cho cung phan do. Dat o mot cho de moi luong tao yeu cau thanh toan QR deu giu cho
        /// giong nhau.
        ///
        /// Dung cot EXPIRED_TIME san co, khong them cot rieng: cot nay von la han hieu luc cua
        /// yeu cau thanh toan, dung nghia "giu cho den luc nay". Tien trinh tu huy ma QR qua han
        /// chi lay TRANS_REQ_TYPE = don thuoc mua ngoai, nen ghi EXPIRED_TIME o luong thuong
        /// khong lam ma QR bi huy.
        ///
        /// Chi lam khi vien bat che do ghi co tu dong. Vien khong bat: cot giu nguyen nhu truoc,
        /// khong co truy van nao them, hanh vi cu khong doi.
        /// </summary>
        public static void ApplyHoldIfEnabled(HIS_TRANS_REQ transReq)
        {
            if (transReq == null || !HisTransReqCFG.QRPAYMENT_AUTO_CREDIT_MODE)
            {
                return;
            }
            //Luong nao da tu dat han rieng (don thuoc mua ngoai) thi khong ghi de.
            if (transReq.EXPIRED_TIME.HasValue)
            {
                return;
            }

            transReq.EXPIRED_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(
                DateTime.Now.AddMinutes(HisTransReqCFG.QRPAYMENT_HOLD_MINUTES));
        }

        /// <summary>
        /// TKT-63. Giao dich dang o tinh trang "Tien da ve nhung chua gach no" hay khong.
        ///
        /// Khong co cot rieng cho tinh trang nay: no la to hop cac cot san co, dung dung cach ma
        /// luong VietinBank da dung tu truoc (xem IsPendingBankPayment ngay tren). Khac o cho:
        /// ham kia chi xet ngan hang CTG, ham nay dung cho moi ngan hang bao co truoc.
        ///
        /// Co goi truy van dem giao dich (HasRecordedTransaction) nen chi goi khi that su can.
        /// </summary>
        public static bool IsCreditedUnsettled(HIS_TRANS_REQ transReq)
        {
            return transReq != null
                && transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST
                && !String.IsNullOrWhiteSpace(transReq.BANK_TRANS_CODE)
                && !String.IsNullOrWhiteSpace(transReq.BANK_JSON_DATA)
                && !HasRecordedTransaction(transReq);
        }
    }
}
