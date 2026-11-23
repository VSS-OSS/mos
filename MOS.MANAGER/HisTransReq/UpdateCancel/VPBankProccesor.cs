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

namespace MOS.MANAGER.HisTransReq.UpdateCancel
{
    class VPBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("VPBank");
        private const string HEADLINE = "Hủy mã QR VPBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại";
        private bool errorLogged = false;

        internal VPBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// vCong 62522: tiến trình nền, không có người xem param -> chỉ ghi log đã phân loại nguồn lỗi.
        /// Không ghi BANK_MESSAGE khi lỗi: BANK_MESSAGE có giá trị sẽ chặn lần hủy sau gọi lại ngân hàng (HisTransReqUpdateExistCode).
        /// </summary>
        private void LogError(HIS_TRANS_REQ data, string message)
        {
            Inventec.Common.Logging.LogSystem.Error(string.Format("{0} TRANS_REQ_CODE={1}", message, data != null ? data.TRANS_REQ_CODE : ""));
            this.errorLogged = true;
        }

        internal bool Run(HIS_TRANS_REQ data)
        {
            bool result = true;
            QrPaymentVPBankUpdateTransactionTDO qrPaymentVPBankUpdateTransactionTDO = null;
            bool flag = false;
            try
            {
                HisTransReqCFG.VPBankConfigInfo vPBankConfigInfo = HisTransReqCFG.CONFIG_VPB_INFO;
                V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == data.REQUEST_ROOM_ID);
                if (vPBankConfigInfo == null && (v_HIS_ROOM == null || string.IsNullOrWhiteSpace(v_HIS_ROOM.QR_CONFIG_JSON)))
                {
                    LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    LogError(data, IntegrationErrorMessage.ConfigError(PARTNER, "Hủy mã QR VPBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại: chưa cấu hình tài khoản VPBank (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.VPBInfo hoặc thông tin QR của phòng tạo yêu cầu)"));
                    return false;
                }
                if (v_HIS_ROOM != null && !string.IsNullOrWhiteSpace(v_HIS_ROOM.QR_CONFIG_JSON))
                {
                    QR_CONFIG_SDO qR_CONFIG_SDO = JsonConvert.DeserializeObject<QR_CONFIG_SDO>(v_HIS_ROOM.QR_CONFIG_JSON);
                    if (qR_CONFIG_SDO != null && !string.IsNullOrWhiteSpace(qR_CONFIG_SDO.VALUE))
                    {
                        vPBankConfigInfo = JsonConvert.DeserializeObject<HisTransReqCFG.VPBankConfigInfo>(qR_CONFIG_SDO.VALUE);
                    }
                }
                if (vPBankConfigInfo == null || string.IsNullOrWhiteSpace(vPBankConfigInfo.type) || (string.IsNullOrWhiteSpace(data.TERMINAL_ID) && string.IsNullOrWhiteSpace(vPBankConfigInfo.terminalId)))
                {
                    LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng VPBank (type/terminalId) khi hủy QR");
                    LogError(data, IntegrationErrorMessage.ConfigError(PARTNER, "Hủy mã QR VPBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại: cấu hình tài khoản VPBank thiếu type/terminalId"));
                    return false;
                }
                if (!VPBankClient.IsConfigured(BankUtil.VPBankUrlUpdateTransaction))
                {
                    LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    LogError(data, IntegrationErrorMessage.ConfigError(PARTNER, "Hủy mã QR VPBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại: thiếu cấu hình kết nối VPBank trên máy chủ HIS (khóa MOS.MANAGER.VPBank.UrlUpdateTransaction, UrlGetToken, AuthorizationBasic, PartnerPrivateKeyPath, PublicKeyPath trong Web.config)"));
                    return false;
                }
                string responseData = "";
                qrPaymentVPBankUpdateTransactionTDO = MakeData(data, vPBankConfigInfo);
                QrPaymentVPBankUpdateTransactionResultTDO orderResult = null;
                flag = true;
                if (!CreateOrder(qrPaymentVPBankUpdateTransactionTDO, ref orderResult, ref responseData))
                {
                    throw new Exception("Gọi ngân hàng VPBank hủy mã qr thất bại.");
                }
                flag = false;
                HIS_TRANS_REQ data2 = MakeTransReq(data, responseData);
                HisTransReqUpdate hisTransReqUpdate = new HisTransReqUpdate(base.param);
                if (!hisTransReqUpdate.Update(data2))
                {
                    throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                }
            }
            catch (Exception ex)
            {
                base.param.HasException = true;
                Rollback();
                LogSystem.Error(ex);
                if (!errorLogged && ex is JsonException)
                {
                    LogError(data, IntegrationErrorMessage.ConfigError(PARTNER, "Hủy mã QR VPBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại: thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không đúng định dạng (" + ex.Message + ")"));
                }
                else if (!errorLogged & flag)
                {
                    LogError(data, IntegrationErrorMessage.FromException(ex, PARTNER, null, "Hủy mã QR VPBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại"));
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(HIS_TRANS_REQ hisTransReq, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.BANK_MESSAGE = responseData;
            return req;
        }

        private QrPaymentVPBankUpdateTransactionTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo)
        {
            QrPaymentVPBankUpdateTransactionTDO tdo = new QrPaymentVPBankUpdateTransactionTDO();
            tdo.type = vpBankConfigInfo.type;
            //Uu tien TID/billNumber da dung khi sinh QR
            tdo.tid = !string.IsNullOrWhiteSpace(hisTransReq.TERMINAL_ID) ? hisTransReq.TERMINAL_ID : vpBankConfigInfo.terminalId;
            tdo.action = BankUtil.VPBankActionInActive;
            tdo.billNumber = !string.IsNullOrWhiteSpace(hisTransReq.ORDER_CODE) ? hisTransReq.ORDER_CODE : BankUtil.Base62Encode(hisTransReq.TRANS_REQ_CODE);
            return tdo;
        }

        private bool CreateOrder(QrPaymentVPBankUpdateTransactionTDO tdo, ref QrPaymentVPBankUpdateTransactionResultTDO orderResult, ref string responseData)
        {
            int httpStatus = 0;
            //HTTP 200 sau giai ma: {status: 200, message: "Update QR successfully"}
            if (!VPBankClient.Post(BankUtil.VPBankUrlUpdateTransaction, tdo, "update cancel", ref orderResult, ref responseData, ref httpStatus)
                || orderResult == null
                || orderResult.status.ToString() != BankUtil.VPBANK_STATUS_CODE)
            {
                LogSystem.Error(string.Format("VPBank goi ngan hang update cancel that bai. HttpStatus: {0}. Response: {1}", httpStatus, responseData));
                // vCong 62522: log rõ nguồn lỗi (lý do VPBankClient ghi lại, hoặc mã trạng thái VPBank trả về)
                string classified;
                if (VPBankClient.LastError != null)
                {
                    classified = IntegrationErrorMessage.FromException(VPBankClient.LastError, PARTNER, null, HEADLINE);
                }
                else if (orderResult != null)
                {
                    classified = IntegrationErrorMessage.PartnerError(PARTNER, string.Format("Mã {0}: {1}{2}", orderResult.status,
                        !string.IsNullOrWhiteSpace(orderResult.errorMessage) ? orderResult.errorMessage : orderResult.message,
                        !string.IsNullOrWhiteSpace(orderResult.errorCode) ? " (" + orderResult.errorCode + ")" : ""), HEADLINE);
                }
                else
                {
                    classified = IntegrationErrorMessage.Build(httpStatus == 0 ? ErrorSource.Connection : ErrorSource.Partner, PARTNER,
                        HEADLINE + ": không nhận được phản hồi hợp lệ từ VPBank", "HTTP " + httpStatus + ": " + responseData);
                }
                LogSystem.Error(classified);
                this.errorLogged = true;
                return false;
            }
            return true;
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
