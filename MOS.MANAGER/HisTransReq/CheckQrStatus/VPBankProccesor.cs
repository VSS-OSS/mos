using Inventec.Common.Logging;
using Inventec.Common.QRCoder;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTransReq.QrPayment.VPBank;
using MOS.MANAGER.HisTransReq.Vietinbank;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    class VPBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("VPBank");
        private const string HEADLINE = "Kiểm tra trạng thái giao dịch VPBank thất bại";
        private bool errorReported = false;

        internal VPBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: đưa thông báo đã phân loại nguồn lỗi vào param (máy trạm hiện nguyên văn).</summary>
        private void Report(string message)
        {
            IntegrationErrorUtil.Add(param, message);
            this.errorReported = true;
        }

        internal bool Run(HIS_TRANS_REQ hisTransReq, ref HIS_TRANS_REQ updateTransReq, ref QrPaymentVPBankCheckTransactionResultTDO orderResult)
        {
            bool result = true;
            QrPaymentVPBankCheckTransactionTDO createOrderTdo = null;
            try
            {
                HisTransReqCFG.VPBankConfigInfo config = HisTransReqCFG.CONFIG_VPB_INFO;

                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == hisTransReq.REQUEST_ROOM_ID);
                if (config == null && (requestRoom == null || string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON)))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": chưa cấu hình tài khoản VPBank (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.VPBInfo hoặc thông tin QR của phòng tạo yêu cầu)"));
                    return false;
                }
                if (requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON))
                    config = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.VPBankConfigInfo>(requestRoom.QR_CONFIG_JSON);

                if (config == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không có thông tin tài khoản VPBank"));
                    return false;
                }

                if (!VPBankClient.IsConfigured(BankUtil.VPBankUrlCheckTransaction))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": thiếu cấu hình kết nối VPBank trên máy chủ HIS (khóa MOS.MANAGER.VPBank.UrlCheckTransaction, UrlGetToken, AuthorizationBasic, PartnerPrivateKeyPath, PublicKeyPath trong Web.config)"));
                    return false;
                }

                string responseData = "";
                createOrderTdo = MakeData(hisTransReq, config);
                if (!this.CreateOrder(createOrderTdo, ref orderResult, ref responseData))
                {
                    throw new Exception("Gọi ngân hàng VPBank kiểm tra trạng thái giao dịch thất bại.");
                }

                updateTransReq = this.MakeTransReq(hisTransReq, orderResult, config, responseData);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    // vCong 62522: lỗi trước khi gọi ngân hàng (đọc cấu hình QR của phòng, dựng dữ liệu...)
                    this.Report(IntegrationErrorMessage.FromException(ex is JsonException
                        ? new IntegrationException(ErrorSource.Config, PARTNER, "Thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không đúng định dạng: " + ex.Message, ex)
                        : ex, PARTNER, null, HEADLINE));
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(HIS_TRANS_REQ hisTransReq, QrPaymentVPBankCheckTransactionResultTDO data, MOS.MANAGER.Config.HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            try
            {
                req.CHECKED_COUNT = req.CHECKED_COUNT.HasValue ? req.CHECKED_COUNT : 1;
                req.BANK_QUERY_STATUS = data.status;
                req.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                req.BANK_QUERY_RESPONSE = responseData;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return req;
        }

        private QrPaymentVPBankCheckTransactionTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo)
        {
            QrPaymentVPBankCheckTransactionTDO tdo = new QrPaymentVPBankCheckTransactionTDO();
            //Uu tien TID da dung khi sinh QR
            tdo.terminalId = !string.IsNullOrWhiteSpace(hisTransReq.TERMINAL_ID) ? hisTransReq.TERMINAL_ID : vpBankConfigInfo.terminalId;
            tdo.billNumber = !string.IsNullOrWhiteSpace(hisTransReq.ORDER_CODE) ? hisTransReq.ORDER_CODE : BankUtil.Base62Encode(hisTransReq.TRANS_REQ_CODE);
            return tdo;
        }

        private bool CreateOrder(QrPaymentVPBankCheckTransactionTDO tdo, ref QrPaymentVPBankCheckTransactionResultTDO orderResult, ref string responseData)
        {
            int httpStatus = 0;
            //HTTP 200: status 1 = Thành công, 2 = Chưa ghi nhận giao dịch, 3 = Giao dịch cần đối soát
            if (!VPBankClient.Post(BankUtil.VPBankUrlCheckTransaction, tdo, "van tin", ref orderResult, ref responseData, ref httpStatus)
                || orderResult == null
                || string.IsNullOrWhiteSpace(orderResult.status))
            {
                LogSystem.Error(string.Format("VPBank goi ngan hang van tin that bai. HttpStatus: {0}. Response: {1}", httpStatus, responseData));
                this.ReportPostFailure(BankUtil.VPBankUrlCheckTransaction, httpStatus, responseData, orderResult != null);
                return false;
            }
            return true;
        }

        /// <summary>
        /// vCong 62522: ưu tiên lỗi VPBankClient ghi lại (LastError); không có thì suy ra từ mã HTTP + nội dung phản hồi.
        /// </summary>
        private void ReportPostFailure(string url, int httpStatus, string responseData, bool hasResult)
        {
            if (param.Messages != null && param.Messages.Any(o => IntegrationErrorMessage.IsBuilt(o)))
            {
                this.errorReported = true; // lớp gọi API đã báo lỗi có nguồn
                return;
            }
            if (VPBankClient.LastError != null)
            {
                // Lý do VPBankClient ghi lại (lấy token, ký/mã hóa trên máy chủ, HTTP lỗi, giải mã phản hồi...)
                this.Report(IntegrationErrorMessage.FromException(VPBankClient.LastError, PARTNER, null, HEADLINE));
            }
            else if (httpStatus == 0)
            {
                this.Report(IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER, HEADLINE + ": không nhận được phản hồi từ VPBank",
                    "lấy token, kết nối hoặc ký/mã hóa dữ liệu bằng khóa cấu hình trên máy chủ HIS thất bại (xem log máy chủ 'VPBank ...' cùng thời điểm)"));
            }
            else if (httpStatus < 200 || httpStatus >= 300)
            {
                this.Report(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, httpStatus, null, responseData), PARTNER, null, HEADLINE));
            }
            else if (!hasResult && string.IsNullOrWhiteSpace(responseData))
            {
                // HTTP 2xx nhưng chưa có nội dung giải mã: bước xác thực chữ ký/giải mã phản hồi bằng khóa cấu hình trên máy chủ thất bại
                this.Report(IntegrationErrorMessage.Build(ErrorSource.Config, PARTNER, HEADLINE + ": không xác thực/giải mã được phản hồi của VPBank bằng khóa cấu hình trên máy chủ HIS (MOS.MANAGER.VPBank.PartnerPrivateKeyPath, PublicKeyPath)",
                    "xem log máy chủ 'VPBank goi api that bai' cùng thời điểm"));
            }
            else if (!hasResult)
            {
                this.Report(IntegrationErrorMessage.FromException(IntegrationHttpError.ParseError(PARTNER, url, responseData, null), PARTNER, null, HEADLINE));
            }
            else
            {
                this.Report(IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE + ": phản hồi tra cứu không có trạng thái giao dịch", responseData));
            }
        }

        private void Rollback()
        {
            try
            {
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
