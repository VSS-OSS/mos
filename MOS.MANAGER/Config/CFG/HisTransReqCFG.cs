using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAccountBook;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisTransReqCFG
    {
        /// <summary>
        /// - 1: Lấy thông tin phòng thu ngân theo cấu hình hệ thống (MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO, MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO)
        /// - 2: Lấy thông tin phòng thu ngân dựa theo phòng thu ngân được thiết lập ở phòng tạo yêu cầu thanh toán
        /// </summary>
        public enum QrCashierRoomOption
        {
            BY_CONFIG_KEY = 1,
            BY_CASHIER_ROOM = 2,
        }
        /// <summary>
        /// Trạng thái giao dịch thanh toán Qr: 
        /// - 0: Khóa giao dịch (IS_ACTIVE = 0). Bệnh nhân sẽ không thực hiện được CLS
        /// - 1: Không khóa giao dịch (IS_ACTIVE = 1).
        /// </summary>
        public enum QrStatusOption
        {
            IS_ACTIVE_FALSE = 0,
            IS_ACTIVE_TRUE = 1,
        }
        /// <summary>
        /// TKT-63. Tinh trang gach no cua yeu cau thanh toan QR. KHONG co cot nao trong bang
        /// luu gia tri nay: no duoc suy ra tu cac cot san co (xem HisTransReqUtil.IsCreditedUnsettled).
        /// Dung lam gia tri loc tren man Danh sach QR va lam ma trang thai tra ve cho Frontend.
        /// - 1: Tien da ve nhung chua gach no  = TRANS_REQ_STT_ID REQUEST + co BANK_TRANS_CODE
        ///      + chua co giao dich nao tro toi yeu cau.
        /// - 2: Da gach no                     = da co giao dich (bien lai) tro toi yeu cau.
        /// - 3: Da hoan tien nguoi benh        = TRANS_REQ_STT_ID CANCEL.
        /// </summary>
        public enum QrSettleOption
        {
            CREDITED_UNSETTLED = 1,
            SETTLED = 2,
            REFUNDED = 3,
        }

        /// <summary>
        /// Kieu xu ly tay cua ke toan tren man Danh sach QR (truong RESOLVE_TYPE trong SDO).
        /// KHONG dung chung bang so voi QrSettleOption: hai thu mang nghia khac nhau, dung chung
        /// bang so thi mot ben doi gia tri la ben kia hieu sai ma khong he bao loi.
        /// - 1: Ke toan gach no tay       -> lap bien lai, yeu cau chuyen sang FINISHED
        /// - 2: Ke toan danh dau da hoan tien -> yeu cau chuyen sang CANCEL
        /// Hai gia tri nay phai khop voi QrAutoCreditCFG ben Frontend.
        /// </summary>
        public enum ResolveType
        {
            MANUAL_SETTLE = 1,
            MARK_REFUNDED = 2,
        }


        public class ConfigVietinbank
        {
            public string payLoad { get; set; }
            public string pointOTMethod { get; set; }
            public string masterMerchant { get; set; }
            public string merchantCode { get; set; }
            public string merchantCC { get; set; }
            public string merchantName { get; set; }
            public string merchantCity { get; set; }
            public string ccy { get; set; }
            public string CounttryCode { get; set; }
            public string terminalId { get; set; }
            public string storeID { get; set; }
            public string expDate { get; set; }
        }

        public class QrPayInfo
        {
            public V_HIS_CASHIER_ROOM CashierRoom { get; set; }
            public HIS_ACCOUNT_BOOK AccountBook { get; set; }
            public string Loginname { get; set; }
            public string Username { get; set; }
        }

        public class MBBConfigInfo
        {
            public string MerchantCode { get; set; }
            public string TerminalId { get; set; }
            public string PartnerCode { get; set; }
            public string Channel { get; set; }
            public string ChannelUser { get; set; }
            public string ChannelUserBranch { get; set; }
            public string ExpDate { get; set; }
            //Mẫu nội dung giao dịch động -> order_info (tối đa 25 ký tự). Rỗng thì giữ như cũ (mã điều trị / "TT Benh vien").
            //Tham số: xem MOS.MANAGER.HisTransReq.QrPayment.TransContentUtil. VD: "MBB {0} {1} thanh toan bv {2}"
            public string TransContent { get; set; }
        }

        public class VCBConfigInfo
        {
            public string AppId { get; set; }
            public string ServiceCode { get; set; }
            public string MID { get; set; }
            public string QrType { get; set; }
            public string Country { get; set; }
            public string Currency { get; set; }
            public string MasterCode { get; set; }

            //Cac truong cua chuan VCB Acquirer Hub (ACQHUB). Co PartnerCode thi he thong di theo luong ACQHUB
            public string TID { get; set; }
            public string PartnerCode { get; set; }
            public string Channel { get; set; }
            public string ChannelIp { get; set; }
            public string ChannelUser { get; set; }
            public string ChannelUserBranch { get; set; }
            public string BillInfo { get; set; }
            //Thoi gian hieu luc ma QR (phut). Bo trong thi VCB mac dinh 30 ngay
            public string ExpMinutes { get; set; }
            //Mau noi dung giao dich dong. Luong cu -> purpose (toi da 25 ky tu); luong ACQHUB -> billInfo (toi da 19 ky tu).
            //Rong thi giu nhu cu (purpose = ma dieu tri; billInfo = BillInfo / "TT Benh vien"). Tham so: xem TransContentUtil
            public string TransContent { get; set; }
        }

        public class SHBConfigInfo
        {
            public string taxNo { get; set; }
            public string accountNo { get; set; }
            public string prefixAlias { get; set; }
            public string prefixName { get; set; }
            public string saleTypeCd { get; set; }
            public string provinceCd { get; set; }
            public string expirationDate { get; set; }
        }

        public class VPBankConfigInfo
        {
            //Loại QR 11: static, 12: dynamic
            public string type { get; set; }
            //Mã thiết bị đầu cuối: VD Q1760002 - Bắt buộc - MAX LENGTH 8
            public string terminalId { get; set; }
            //Quy định chuẩn QR sẽ tạo VISA, UNIONPAY,VIETQR, JCB, MASTERCARD) - ["VIETQR"]
            public string standard { get; set; }
            //Mục đích giao dịch
            public string purpose { get; set; }
            //Mã số thuế
            public string taxCode { get; set; }
            //Ngôn ngữ ưu tiên: VN
            public string languagePreference { get; set; }
            //Tên đơn vị chấp nhận thanh toán - tương ứng với MID trong cấu hình kết nối
            public string merchantName { get; set; }
            //Mẫu nội dung giao dịch động -> additionalData.purpose (tối đa 25 ký tự). Rỗng thì dùng purpose như cũ.
            //Tham số: xem MOS.MANAGER.HisTransReq.QrPayment.TransContentUtil. VD: "VPB {0} {1} thanh toan bv {2}"
            public string TransContent { get; set; }
        }

        public class ConfigBIDVInfo
        {
            public string TerminalLabel { get; set; }
            public string MerchantCode { get; set; }
            public string PayLoad { get; set; }
            public string PointOTMethod { get; set; }
            public string Guid { get; set; }
            public string MCC { get; set; }
            public string MerchantName { get; set; }
            public string MerchantCity { get; set; }
            public string Ccy { get; set; }
            public string CountryCode { get; set; }
            public string StoreLabel { get; set; }
            public string PostalCode { get; set; }
            public string Channel { get; set; }
            public string GenQrMethod { get; set; }//LOCAL or OPEN_API
            //Mẫu nội dung giao dịch động -> purpose (gọi API) / tag 62.08 (sinh cục bộ), tối đa 25 ký tự. Rỗng thì giữ như cũ (mã điều trị).
            //Tham số: xem MOS.MANAGER.HisTransReq.QrPayment.TransContentUtil. VD: "BIDV {0} {3}"
            public string TransContent { get; set; }
            //Thu ho qua tai khoan dinh danh (BIDV DPP) - mac dinh tat, khong anh huong luong QR cu:
            //DppQrOption = 1: sinh VietQR chuyen khoan vao TK dinh danh = DppPrefix + TRANS_REQ_CODE (<= 19 ky tu) thay cho QR merchant.
            //Khong khai bao/khac 1: giu nguyen luong cu (goi API BIDV hoac sinh QR merchant cuc bo).
            public int? DppQrOption { get; set; }
            //Ma dau TK dinh danh BIDV cap (VD V4DKNA). Dung khi DppQrOption = 1 va de bo ma dau khi BIDV van tin bang ca so TK dinh danh.
            public string DppPrefix { get; set; }
            //Ma diem thu thu ho dinh danh BIDV cap (VD 06D3001001) - terminalCode tra o API van tin. Trong thi dung TerminalLabel.
            public string DppTerminalCode { get; set; }
        }

        public class ConfigPVcombank
        {
            public string merchantCode { get; set; }
            public string merchantName { get; set; }
            public string merchantCity { get; set; }
            public string merchantCC { get; set; }
            public string terminalId { get; set; }
            public string accountNo { get; set; }
            public string storeID { get; set; }
            public string ccy { get; set; }
            public string CounttryCode { get; set; }
            public string GenQrMethod { get; set; }
            public string payLoad { get; set; }
            public string pointOTMethod { get; set; }
            public string masterMerchant { get; set; }
        }

        public class CTGConfigInfo
        {
            public string MerchantCode { get; set; }
            public string ProviderId { get; set; }
            public string Channel { get; set; }
            public string Version { get; set; }
            public string VACCode { get; set; }
            public string TeriminalId { get; set; }
            public string StoreId { get; set; }
            public string MerchantCodeCheck { get; set; }
            public string ProviderIdCheck { get; set; }
        }

        public class NAPASConfigInfo
        {
            public string PayLoad { get; set; }
            public string methodCode { get; set; }
            public string guid { get; set; }
            public string acquierOrBnb { get; set; }
            public string merchantOrConsumer { get; set; }
            public string qrType { get; set; }
            public string Ccy { get; set; }
            public string countryCode { get; set; }
            public string GenQrMethod { get; set; }
        }

        /// <summary>
        /// Cau hinh merchant Techcombank QR247.
        /// Nguon: key cau hinh HIS.Desktop.Plugins.PaymentQrCode.TCBInfo,
        /// hoac chuoi BankConfig do client gui len trong QrPaymentGenerateTDO.
        /// </summary>
        public class ConfigTCBInfo
        {
            public string MerchantCode { get; set; }    //Bat buoc - max 50
            public string MerchantId { get; set; }      //Bat buoc - MID - max 50
            public string TerminalId { get; set; }      //Bat buoc - TID - max 50
            public string ServiceCode { get; set; }     //Mac dinh TQR
            public string OrderDuration { get; set; }   //Thoi gian hieu luc QR (phut). Rong => TCB ap 4320
            public string Source { get; set; }          //Tuy chon: TCB | VINID
            //Mẫu nội dung giao dịch động -> order_description (tối đa 200 ký tự). Rỗng thì giữ như cũ (tên BN + mã điều trị + mã YCTT).
            //Tham số: xem MOS.MANAGER.HisTransReq.QrPayment.TransContentUtil. VD: "{2} {3} {0} thanh toan vien phi"
            public string TransContent { get; set; }
        }

        public class ConfigDLTWInfo
        {
            public string userNameOrEmailAddress { get; set; } //Bắt buộc, Max: 256  
            public string password { get; set; } //Bắt buộc, Max: 32 
            public string orderType { get; set; } //Loại đơn hàng (HISOrderType enum) 
            public string paymentGateway { get; set; } //Cổng thanh toán (HISPaymentGatewayType enum) 
            public string idBankAccount { get; set; } //ID tài khoản ngân hàng nhận (Tùy chọn) 
            public string orderInfo { get; set; } //Thông tin mô tả (Max: 256 ký tự)
            public string ipAddress { get; set; } //IP thiết bị tạo giao dịch (Max: 64\)  
            public string returnUrl { get; set; } //URL redirect sau khi thanh toán xong (Max: 2048\) 
            public string locale { get; set; } //Ngôn ngữ (Max: 10\)  
        }

        private const string HIS_TRANS_REQ__HASH_KEY = "MOS.HIS_TRANS_REQ.HASH_KEY";
        private const string AUTO_CREATE_OPTION_CFG = "MOS.HIS_TRAN_REQ.AUTO_CREATE.OPTION";
        private const string AUTO_CREATE_INCLUDE_BHYT_OPTION_CFG = "HIS.Desktop.Plugins.Library.PrintServiceReqTreatment.IsIncludeExamPatientPrice";
        private const string AUTO_ROUND_AMOUNT_OPTION_CFG = "MOS.HIS_TRANS_REQ.AUTO_ROUND_AMOUNT_OPTION";
        private const string PAYMENT_QRCODE_VIETINBANK_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.VietinbankInfo";
        private const string QRPAYMENT_CASHIER_ROOM_OPTION_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.CASHIER_ROOM_OPTION";
        private const string QRPAYMENT_BILL_INFO_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO";

        //So thu rieng cho bien lai ban thuoc/vat tu mua ngoai tai nha thuoc.
        //Khong khai thi dung chung voi QR_PAYMENT.BILL_INFO
        private const string QRPAYMENT_OUT_STOCK_PRES_BILL_INFO_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.OUT_STOCK_PRES_BILL_INFO";
        private const string QRPAYMENT_OUT_STOCK_PRES_CASHIER_OPTION_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.OUT_STOCK_PRES_CASHIER_OPTION";
        private const string QRPAYMENT_DEPOSIT_INFO_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO";
        private const string QRPAYMENT_STATUS_OPTION_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.STATUS_OPTION";

        private const string PAYMENT_QRCODE_MBB_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.MBBInfo";
        private const string PAYMENT_QRCODE_VCB_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.VCBInfo";
        private const string PAYMENT_QRCODE_CTG_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.CTG Info";
        private const string PAYMENT_QRCODE_SHB_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.SHBInfo";
        private const string PAYMENT_QRCODE_VPB_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.VPBInfo";

        private const string PAYMENT_QRCODE_NAPAS_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.NAPASInfo";
        private const string PAYMENT_QRCODE_DLTW_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.DLTWInfo";
        private const string PAYMENT_QRCODE_TCB_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.TCBInfo";

        
        private const string PAYMENT_QRCODE_BIDV_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.BIDVInfo";

        private const string QRPAYMENT_CASHIER_OPTION_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.CASHIER_OPTION";
        internal const string BIDV__SUCCESS_CODE = "00";
        internal const string PROVIDER__BIDV = "BIDV";
        private const string PAYMENT_QRCODE_PVCOMBANK_INFO_CFG = "HIS.Desktop.Plugins.PaymentQrCode.PVCBInfo";
        private const string CREATE_PAYMENT_TRANSACTION_CFG = "MOS.PAYMENT.QR.CREATE_PAYMENT_TRANSACTION";
        private const string CTG_INFO_CUST_NAME_OPTION_CFG = "MOS.HIS_TRAN_REQ.CTG_INFO.CUST_NAME_OPTION";
        private const string IS_SYNC_TRANSACTION_TIME_FROM_BANK_REFUND_CFG = "MOS.Bank.IsSyncTransactionTimeFromBankRefund";
        private const string DELETE_TRANSACTION_ON_QR_CANCEL_CFG = "HIS.HIS_TRANS_REQ.DELETE_TRANSACTION_ON_QR_CANCEL";

        private const string REFUND_BY_TRANSFER_LIMIT_CFG = "MOS.HIS_TRANS_REQ.REFUND_BY_TRANSFER.LIMIT";
        private const string QRPAYMENT_AUTO_CREDIT_MODE_CFG = "MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE";
        private const string QRPAYMENT_HOLD_MINUTES_CFG = "MOS.HIS_TRANS_REQ.QR_PAYMENT.HOLD_MINUTES";

        internal static string MB_BANK_PROD_BASE_URL = ConfigurationSettings.AppSettings["MOS.MANAGER.MB_BANK.BaseUrl"];

        private static bool? ctgInfoCustNameOption;
        public static bool CTG_INFO_CUST_NAME_OPTION
        {
            get
            {
                if (!ctgInfoCustNameOption.HasValue)
                {
                    ctgInfoCustNameOption = ConfigUtil.GetIntConfig(CTG_INFO_CUST_NAME_OPTION_CFG) == 1;
                }
                return ctgInfoCustNameOption.Value;
            }
        }


        /// <summary>
        /// Che do ghi nhan tien ve tu dong (TKT-63):
        /// - 1: tien ve ma khong lap duoc bien lai thi van bao thanh cong cho ngan hang,
        ///      de lai cho ke toan xu ly tay tren man Danh sach QR.
        /// - 0/null (mac dinh): giu nguyen hanh vi cu, lap bien lai that bai thi bao loi cho ngan hang.
        /// </summary>
        private static bool? qrPaymentAutoCreditMode;
        public static bool QRPAYMENT_AUTO_CREDIT_MODE
        {
            get
            {
                if (!qrPaymentAutoCreditMode.HasValue)
                {
                    qrPaymentAutoCreditMode = ConfigUtil.GetIntConfig(QRPAYMENT_AUTO_CREDIT_MODE_CFG) == 1;
                }
                return qrPaymentAutoCreditMode.Value;
            }
        }

        /// <summary>
        /// So phut giu cho phan tien khi nguoi benh dang quet ma QR (TKT-63).
        /// Chi co tac dung khi QRPAYMENT_AUTO_CREDIT_MODE dang bat.
        /// Khong khai bao hoac <= 0 thi dung mac dinh 15 phut: neu hieu 0 la "khong giu cho"
        /// thi vien bat che do ghi co lai mat luon chot chan thu hai lan ma khong he biet.
        /// </summary>
        internal const int QRPAYMENT_HOLD_MINUTES_DEFAULT = 15;
        private static int? qrPaymentHoldMinutes;
        public static int QRPAYMENT_HOLD_MINUTES
        {
            get
            {
                if (!qrPaymentHoldMinutes.HasValue)
                {
                    qrPaymentHoldMinutes = ConfigUtil.GetIntConfig(QRPAYMENT_HOLD_MINUTES_CFG);
                }
                return (qrPaymentHoldMinutes.Value > 0) ? qrPaymentHoldMinutes.Value : QRPAYMENT_HOLD_MINUTES_DEFAULT;
            }
        }

        private static bool? createPaymentTransaction;
        public static bool CREATE_PAYMENT_TRANSACTION
        {
            get
            {
                if (!createPaymentTransaction.HasValue)
                {
                    createPaymentTransaction = ConfigUtil.GetIntConfig(CREATE_PAYMENT_TRANSACTION_CFG) == 1;
                }
                return createPaymentTransaction.Value;
            }
        }

        /// <summary>
        /// Khi bank tra ket qua hoan tien (Kiem tra hoan tien ngan hang) co kem TransactionTime:
        /// - 1: dong bo TRANSACTION_TIME = TransactionTime cua bank
        /// - 0/null (mac dinh): giu nguyen TRANSACTION_TIME, chi cap nhat BANK_TRANSACTION_TIME
        /// </summary>
        private static bool? isSyncTransactionTimeFromBankRefund;
        public static bool IS_SYNC_TRANSACTION_TIME_FROM_BANK_REFUND
        {
            get
            {
                if (!isSyncTransactionTimeFromBankRefund.HasValue)
                {
                    isSyncTransactionTimeFromBankRefund = ConfigUtil.GetIntConfig(IS_SYNC_TRANSACTION_TIME_FROM_BANK_REFUND_CFG) == 1;
                }
                return isSyncTransactionTimeFromBankRefund.Value;
            }
        }

        private static int? deleteTransactionOnQrCancel;
        /// <summary>
        /// Tuy chon kiem tra trang thai khoa khi huy/khoi phuc giao dich (HisTransaction/Cancel, HisTransaction/Uncancel):
        /// - 1 hoac 2: KHONG kiem tra trang thai khoa (khong goi IsUnLock) neu giao dich co thong tin yeu cau giao dich (TRANS_REQ_ID khac null)
        /// - Khac 1 va 2: van thuc hien kiem tra trang thai khoa nhu binh thuong
        /// </summary>
        public static int DELETE_TRANSACTION_ON_QR_CANCEL
        {
            get
            {
                if (!deleteTransactionOnQrCancel.HasValue)
                {
                    deleteTransactionOnQrCancel = ConfigUtil.GetIntConfig(DELETE_TRANSACTION_ON_QR_CANCEL_CFG);
                }
                return deleteTransactionOnQrCancel.Value;
            }
        }

        private static string hashKey;
        public static string HASH_KEY
        {
            get
            {
                if (String.IsNullOrWhiteSpace(hashKey))
                {
                    hashKey = ConfigUtil.GetStrConfig(HIS_TRANS_REQ__HASH_KEY);
                }
                return hashKey;
            }
        }

        private static QrStatusOption? qrPaymentStatusOption;
        public static QrStatusOption? QRPAYMENT_STATUS_OPTION
        {
            get
            {
                if (qrPaymentStatusOption == null)
                {
                    qrPaymentStatusOption = GetQrStatusOption();
                }
                return qrPaymentStatusOption;
            }
        }

        private static QrStatusOption? GetQrStatusOption()
        {
            try
            {
                var result = (QrStatusOption)ConfigUtil.GetIntConfig(QRPAYMENT_STATUS_OPTION_CFG);
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        private static QrCashierRoomOption? qrPaymentCashierRoomOption;
        public static QrCashierRoomOption? QRPAYMENT_CASHIER_ROOM_OPTION
        {
            get
            {
                if (qrPaymentCashierRoomOption == null)
                {
                    qrPaymentCashierRoomOption = GetQrCashierRoomOption();
                }
                return qrPaymentCashierRoomOption;
            }
        }

        private static QrCashierRoomOption? GetQrCashierRoomOption()
        {
            try
            {
                var result = (QrCashierRoomOption)ConfigUtil.GetIntConfig(QRPAYMENT_CASHIER_ROOM_OPTION_CFG);
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        private static ConfigVietinbank configVietinbankData;
        public static ConfigVietinbank CONFIG_VIETINBANK_DATA
        {
            get
            {
                if (configVietinbankData == null)
                {
                    configVietinbankData = GetConfigVietinbank();
                }
                return configVietinbankData;
            }
        }

        private static ConfigVietinbank GetConfigVietinbank()
        {
            try
            {
                string ConfigVietinbankValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_VIETINBANK_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigVietinbankValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<ConfigVietinbank>(ConfigVietinbankValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static QrPayInfo qrPaymentOutStockPresBillInfo;
        /// <summary>
        /// So thu, phong thu ngan, nguoi thu rieng cho bien lai ban thuoc/vat tu mua ngoai
        /// tai nha thuoc. Cung khuon voi QR_PAYMENT.BILL_INFO:
        ///     {ma phong thu ngan}|{loginname}-{username}|{ma so thu}
        ///
        /// KHONG KHAI thi dung chung voi QR_PAYMENT.BILL_INFO - giu nguyen hanh vi cu,
        /// vien nao khong co nhu cau tach so thu thi khong phai khai them gi.
        /// </summary>
        public static QrPayInfo QRPAYMENT_OUT_STOCK_PRES_BILL_INFO
        {
            get
            {
                if (!IsValidQrPayInfo(qrPaymentOutStockPresBillInfo))
                {
                    string configInfo = ConfigUtil.GetStrConfig(QRPAYMENT_OUT_STOCK_PRES_BILL_INFO_CFG);
                    qrPaymentOutStockPresBillInfo = String.IsNullOrWhiteSpace(configInfo)
                        ? QRPAYMENT_BILL_INFO
                        : GetQrPayInfoInfo(configInfo);
                }
                return qrPaymentOutStockPresBillInfo;
            }
        }

        /// <summary>
        /// Chi coi la da nap xong khi xac dinh duoc ca so thu va phong thu ngan.
        /// Truoc day getter cache ca doi tuong rong (AccountBook/CashierRoom = null) khi lan doc dau roi vao
        /// luc danh sach cau hinh trong RAM bi thieu => moi giao dich QR loi NullReference cho toi khi khoi dong lai
        /// (su co QR Da lieu TW 07/11/2026). Nay neu chua day du thi lan goi sau doc lai.
        /// </summary>
        public static bool IsValidQrPayInfo(QrPayInfo info)
        {
            return info != null && info.AccountBook != null && info.CashierRoom != null;
        }

        private static QrPayInfo qrPaymentBillInfo;
        public static QrPayInfo QRPAYMENT_BILL_INFO
        {
            get
            {
                if (!IsValidQrPayInfo(qrPaymentBillInfo))
                {
                    qrPaymentBillInfo = GetQrPayInfoInfo(ConfigUtil.GetStrConfig(QRPAYMENT_BILL_INFO_CFG));
                }
                return qrPaymentBillInfo;
            }
        }

        private static QrPayInfo qrPaymentDepositInfo;
        public static QrPayInfo QRPAYMENT_DEPOSIT_INFO
        {
            get
            {
                if (!IsValidQrPayInfo(qrPaymentDepositInfo))
                {
                    qrPaymentDepositInfo = GetQrPayInfoInfo(ConfigUtil.GetStrConfig(QRPAYMENT_DEPOSIT_INFO_CFG));
                }
                return qrPaymentDepositInfo;
            }
        }

        private static QrPayInfo GetQrPayInfoInfo(string configInfo)
        {
            QrPayInfo result = new QrPayInfo();
            try
            {
                if (!String.IsNullOrWhiteSpace(configInfo))
                {
                    string[] cfArrr = configInfo.Split('|');
                    if (cfArrr.Length < 3)
                    {
                        return result;
                    }

                    result.CashierRoom = HisCashierRoomCFG.DATA.FirstOrDefault(o => o.CASHIER_ROOM_CODE == cfArrr[0].Trim());

                    string[] cashier = cfArrr[1].Split('-');
                    if (cashier.Length > 1)
                    {
                        result.Loginname = cashier[0].Trim();
                        result.Username = cashier[1].Trim();
                    }

                    if (!String.IsNullOrWhiteSpace(cfArrr[2]))
                    {
                        HisAccountBookFilterQuery filter = new HisAccountBookFilterQuery();
                        filter.ACCOUNT_BOOK_CODE__EXACT = cfArrr[2];
                        List<HIS_ACCOUNT_BOOK> accountBooks = new HisAccountBookGet().Get(filter);
                        if (accountBooks != null && accountBooks.Count > 0)
                        {
                            result.AccountBook = accountBooks.First();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static ConfigBIDVInfo configBIDVInfo;
        public static ConfigBIDVInfo CONFIG_BIDV_INFO
        {
            get
            {
                if (configBIDVInfo == null)
                {
                    configBIDVInfo = GetConfigBIDVInfo();
                }
                return configBIDVInfo;
            }
        }

        private static ConfigBIDVInfo GetConfigBIDVInfo()
        {
            try
            {
                string ConfigBIDVValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_BIDV_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigBIDVValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<ConfigBIDVInfo>(ConfigBIDVValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static MBBConfigInfo mBBConfigInfo;
        public static MBBConfigInfo CONFIG_MBB_INFO
        {
            get
            {
                if (mBBConfigInfo == null)
                {
                    mBBConfigInfo = GetMBBConfigInfo();
                }
                return mBBConfigInfo;
            }
        }

        private static MBBConfigInfo GetMBBConfigInfo()
        {
            try
            {
                string ConfigMBBValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_MBB_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigMBBValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<MBBConfigInfo>(ConfigMBBValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static SHBConfigInfo shbConfigInfo;
        public static SHBConfigInfo CONFIG_SHB_INFO
        {
            get
            {
                if (shbConfigInfo == null)
                {
                    shbConfigInfo = GetSHBConfigInfo();
                }
                return shbConfigInfo;
            }
        }

        private static SHBConfigInfo GetSHBConfigInfo()
        {
            try
            {
                string ConfigSHBValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_SHB_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigSHBValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<SHBConfigInfo>(ConfigSHBValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static VCBConfigInfo vCBConfigInfo;
        public static VCBConfigInfo CONFIG_VCB_INFO
        {
            get
            {
                if (vCBConfigInfo == null)
                {
                    vCBConfigInfo = GetVCBConfigInfo();
                }
                return vCBConfigInfo;
            }
        }

        private static VCBConfigInfo GetVCBConfigInfo()
        {
            try
            {
                string ConfigVCBValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_VCB_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigVCBValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<VCBConfigInfo>(ConfigVCBValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }


        private static NAPASConfigInfo napasConfigInfo;
        public static NAPASConfigInfo CONFIG_NAPAS_INFO
        {
            get
            {
                if (napasConfigInfo == null)
                {
                    napasConfigInfo = GetNapasConfigInfo();
                }
                return napasConfigInfo;
            }
        }

        private static NAPASConfigInfo GetNapasConfigInfo()
        {
            try
            {
                string ConfigNapasValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_NAPAS_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigNapasValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<NAPASConfigInfo>(ConfigNapasValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static ConfigDLTWInfo configDLTWInfo;
        public static ConfigDLTWInfo CONFIG_DLTW_INFO
        {
            get
            {
                if (configDLTWInfo == null)
                {
                    configDLTWInfo = GetconfigDLTWInfo();
                }
                return configDLTWInfo;
            }
        }

        private static ConfigDLTWInfo GetconfigDLTWInfo()
        {
            try
            {
                string ConfigDLTWVCBankValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_DLTW_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigDLTWVCBankValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<ConfigDLTWInfo>(ConfigDLTWVCBankValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static ConfigTCBInfo configTCBInfo;
        public static ConfigTCBInfo CONFIG_TCB_INFO
        {
            get
            {
                if (configTCBInfo == null)
                {
                    configTCBInfo = GetConfigTCBInfo();
                }
                return configTCBInfo;
            }
        }

        private static ConfigTCBInfo GetConfigTCBInfo()
        {
            try
            {
                string configTCBValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_TCB_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(configTCBValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<ConfigTCBInfo>(configTCBValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static VPBankConfigInfo vpBankConfigInfo;
        public static VPBankConfigInfo CONFIG_VPB_INFO
        {
            get
            {
                if (vpBankConfigInfo == null)
                {
                    vpBankConfigInfo = GetVPBConfigInfo();
                }
                return vpBankConfigInfo;
            }
        }

        private static VPBankConfigInfo GetVPBConfigInfo()
        {
            try
            {
                string ConfigVPBValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_VPB_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigVPBValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<VPBankConfigInfo>(ConfigVPBValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static CTGConfigInfo cTGConfigInfo;
        public static CTGConfigInfo CONFIG_CTG_INFO
        {
            get
            {
                if (cTGConfigInfo == null)
                {
                    cTGConfigInfo = GetCTGConfigInfo();
                }
                return cTGConfigInfo;
            }
        }

        private static CTGConfigInfo GetCTGConfigInfo()
        {
            try
            {
                string ConfigCTGValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_CTG_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigCTGValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<CTGConfigInfo>(ConfigCTGValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static bool? qrpaymentCashierOption;
        public static bool QRPAYMENT_CASHIER_OPTION
        {
            get
            {
                if (!qrpaymentCashierOption.HasValue)
                {
                    qrpaymentCashierOption = ConfigUtil.GetIntConfig(QRPAYMENT_CASHIER_OPTION_CFG) == 1;
            qrpaymentOutStockPresCashierOption = ReadOutStockPresCashierOption();
                }
                return qrpaymentCashierOption.Value;
            }
        }

        private static bool? qrpaymentOutStockPresCashierOption;
        /// <summary>
        /// Nguoi thu tren bien lai don thuoc mua ngoai.
        ///
        /// KHOA CHUNG MOS.HIS_TRANSACTION.QR_PAYMENT.CASHIER_OPTION chi phoi MOI luong QR
        /// (tam ung, tam thu dich vu, Vietinbank, don mua ngoai). Vien nao muon rieng nha thuoc
        /// khac cac luong kia thi khai khoa nay:
        ///     khong khai  : theo khoa chung - GIU NGUYEN hanh vi cu
        ///     = 1         : nguoi thu la nguoi tao yeu cau (nguoi ke don)
        ///     = 0         : nguoi thu la nguoi khai trong OUT_STOCK_PRES_BILL_INFO
        ///
        /// Doc thang Loader.CONFIGs chu khong qua ConfigUtil.GetStrConfig: ham do ghi mot dong
        /// ERROR moi lan khoa chua khai, nap lai cau hinh la vien thay rac trong nhat ky.
        /// </summary>
        public static bool QRPAYMENT_OUT_STOCK_PRES_CASHIER_OPTION
        {
            get
            {
                if (!qrpaymentOutStockPresCashierOption.HasValue)
                {
                    qrpaymentOutStockPresCashierOption = ReadOutStockPresCashierOption();
                }
                return qrpaymentOutStockPresCashierOption.Value;
            }
        }

        private static bool ReadOutStockPresCashierOption()
        {
            try
            {
                HIS_CONFIG config = Loader.CONFIGs
                    .FirstOrDefault(o => o.KEY == QRPAYMENT_OUT_STOCK_PRES_CASHIER_OPTION_CFG);
                string value = config == null ? null
                    : (!String.IsNullOrWhiteSpace(config.VALUE) ? config.VALUE : config.DEFAULT_VALUE);
                if (String.IsNullOrWhiteSpace(value))
                {
                    return QRPAYMENT_CASHIER_OPTION;
                }
                return value.Trim() == "1";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return QRPAYMENT_CASHIER_OPTION;
            }
        }

        private static bool? autoCreateOption;
        public static bool AUTO_CREATE_OPTION
        {
            get
            {
                if (!autoCreateOption.HasValue)
                {
                    autoCreateOption = ConfigUtil.GetIntConfig(AUTO_CREATE_OPTION_CFG) == 1;
                }
                return autoCreateOption.Value;
            }
        }

        private static bool? autoCreateIncludeBhytOption;
        /// <summary>
        /// - 1: Yêu cầu thanh toán tự sinh khi lưu y lệnh tính cả phần bệnh nhân đồng chi trả
        ///      của dịch vụ đối tượng BHYT (gồm tiền công khám).
        /// - Khác 1 (mặc định): loại dịch vụ đối tượng BHYT như hiện hành.
        /// Key dùng chung với mẫu in phiếu hướng dẫn CLS (Mps000276) để hai nơi luôn cùng số tiền.
        /// </summary>
        public static bool AUTO_CREATE_INCLUDE_BHYT_OPTION
        {
            get
            {
                if (!autoCreateIncludeBhytOption.HasValue)
                {
                    autoCreateIncludeBhytOption = ConfigUtil.GetIntConfig(AUTO_CREATE_INCLUDE_BHYT_OPTION_CFG) == 1;
                }
                return autoCreateIncludeBhytOption.Value;
            }
        }

        private static int? autoRoundAmountOption;
        /// <summary>
        /// - 1: Trong trường hợp phần thập phân lớn hơn hoặc bằng 0.5 thì làm tròn lên, nếu nhỏ hơn 0.5 thì làm tròn xuống
        /// - Khác 1: Luôn làm tròn lên số nguyên nhỏ nhất mà lớn hơn hoặc bằng giá trị được làm tròn.
        /// </summary>
        public static int AUTO_ROUND_AMOUNT_OPTION
        {
            get
            {
                if (!autoRoundAmountOption.HasValue)
                {
                    autoRoundAmountOption = ConfigUtil.GetIntConfig(AUTO_ROUND_AMOUNT_OPTION_CFG);
                }
                return autoRoundAmountOption.Value;
            }
        }
        private static ConfigPVcombank ConfigPVcombankData;
        public static ConfigPVcombank CONFIG_PVCOMBANK_DATA
        {
            get
            {
                if (ConfigPVcombankData == null)
                {
                    ConfigPVcombankData = GetConfigPVcombank();
                }
                return ConfigPVcombankData;
            }
        }

        private static ConfigPVcombank GetConfigPVcombank()
        {
            try
            {
                string ConfigPVcombankValue = ConfigUtil.GetStrConfig(PAYMENT_QRCODE_PVCOMBANK_INFO_CFG);
                if (!String.IsNullOrWhiteSpace(ConfigPVcombankValue))
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<ConfigPVcombank>(ConfigPVcombankValue);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return null;
        }

        private static decimal? refundByTransferLimit;
        public static decimal REFUND_BY_TRANSFER_LIMIT
        {
            get
            {
                if (!refundByTransferLimit.HasValue)
                {
                    refundByTransferLimit = ConfigUtil.GetDecimalConfig(REFUND_BY_TRANSFER_LIMIT_CFG);
                }
                return refundByTransferLimit.Value;
            }
        }

        public static void Reload()
        {
            hashKey = ConfigUtil.GetStrConfig(HIS_TRANS_REQ__HASH_KEY);
            qrPaymentStatusOption = GetQrStatusOption();
            autoCreateOption = ConfigUtil.GetIntConfig(AUTO_CREATE_OPTION_CFG) == 1;
            autoCreateIncludeBhytOption = ConfigUtil.GetIntConfig(AUTO_CREATE_INCLUDE_BHYT_OPTION_CFG) == 1;
            autoRoundAmountOption = ConfigUtil.GetIntConfig(AUTO_ROUND_AMOUNT_OPTION_CFG);
            configVietinbankData = GetConfigVietinbank();
            qrPaymentBillInfo = GetQrPayInfoInfo(ConfigUtil.GetStrConfig(QRPAYMENT_BILL_INFO_CFG));
            //So thu rieng cua bien lai ban thuoc mua ngoai; chua khai thi dung chung voi so thu tren
            string outStockPresBillInfo = ConfigUtil.GetStrConfig(QRPAYMENT_OUT_STOCK_PRES_BILL_INFO_CFG);
            qrPaymentOutStockPresBillInfo = String.IsNullOrWhiteSpace(outStockPresBillInfo)
                ? qrPaymentBillInfo
                : GetQrPayInfoInfo(outStockPresBillInfo);
            qrPaymentDepositInfo = GetQrPayInfoInfo(ConfigUtil.GetStrConfig(QRPAYMENT_DEPOSIT_INFO_CFG));
            qrPaymentCashierRoomOption = GetQrCashierRoomOption();
            configBIDVInfo = GetConfigBIDVInfo();
            configDLTWInfo = GetconfigDLTWInfo();
            configTCBInfo = GetConfigTCBInfo();
            qrpaymentCashierOption = ConfigUtil.GetIntConfig(QRPAYMENT_CASHIER_OPTION_CFG) == 1;
            ConfigPVcombankData = GetConfigPVcombank();
            napasConfigInfo = GetNapasConfigInfo();
            shbConfigInfo = GetSHBConfigInfo();
            createPaymentTransaction = ConfigUtil.GetIntConfig(CREATE_PAYMENT_TRANSACTION_CFG) == 1;
            ctgInfoCustNameOption = ConfigUtil.GetIntConfig(CTG_INFO_CUST_NAME_OPTION_CFG) == 1;
            isSyncTransactionTimeFromBankRefund = ConfigUtil.GetIntConfig(IS_SYNC_TRANSACTION_TIME_FROM_BANK_REFUND_CFG) == 1;
			refundByTransferLimit = ConfigUtil.GetDecimalConfig(REFUND_BY_TRANSFER_LIMIT_CFG);
            deleteTransactionOnQrCancel = ConfigUtil.GetIntConfig(DELETE_TRANSACTION_ON_QR_CANCEL_CFG);
            qrPaymentAutoCreditMode = ConfigUtil.GetIntConfig(QRPAYMENT_AUTO_CREDIT_MODE_CFG) == 1;
            qrPaymentHoldMinutes = ConfigUtil.GetIntConfig(QRPAYMENT_HOLD_MINUTES_CFG);
        }
    }

    public class LPBankConfigInfo
    {
        public string payLoad { get; set; }
        public string methodCode { get; set; }
        public string guid { get; set; }
        public string acquierOrBnb { get; set; }
        public string merchantOrConsumer { get; set; }
        public string qrType { get; set; }
        public string ccy { get; set; }
        public string CounttryCode { get; set; }
    }

}
