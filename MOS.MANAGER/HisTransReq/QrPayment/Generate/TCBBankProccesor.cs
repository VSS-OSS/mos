using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.TCB;
using MOS.TDO;
using System;
using System.Globalization;
using System.Text;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    /// <summary>
    /// Sinh ma QR dong qua cong Techcombank QR247 (OneMount TPay).
    /// Goi API 4.2 Init transaction roi gan ket qua vao HIS_TRANS_REQ.
    /// </summary>
    class TCBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = TCBApiClient.PARTNER;
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal TCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq,
            MOS.MANAGER.Config.HisTransReqCFG.ConfigTCBInfo tcbConfig, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            try
            {
                if (tdo.Bank != BankUtil.BANK_TCB_STR)
                {
                    return true;
                }

                if (!IsNotNull(tcbConfig))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                    LogSystem.Error("TCB: thieu cau hinh tai khoan ngan hang");
                    return false;
                }

                //Han muc TCB: 0 < amount <= 500.000.000. Chan tu HIS de khong ton 1 luot goi API.
                if (hisTransReq.AMOUNT <= 0 || hisTransReq.AMOUNT > BankUtil.TCB_MAX_AMOUNT)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                    LogSystem.Error(string.Format(
                        "TCB: so tien khong hop le. AMOUNT={0}, han muc cho phep 0 < AMOUNT <= {1}. HIS_TRANS_REQ.ID={2}",
                        hisTransReq.AMOUNT, BankUtil.TCB_MAX_AMOUNT, hisTransReq.ID));
                    return false;
                }

                //order_id gui sang TCB toi da 25 ky tu va phai duy nhat trong merchant.
                if (string.IsNullOrWhiteSpace(hisTransReq.TRANS_REQ_CODE)
                    || hisTransReq.TRANS_REQ_CODE.Length > BankUtil.TCB_ORDER_ID_MAX_LENGTH)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                    LogSystem.Error(string.Format(
                        "TCB: TRANS_REQ_CODE rong hoac dai qua {0} ky tu nen khong dung lam order_id. Gia tri='{1}', HIS_TRANS_REQ.ID={2}",
                        BankUtil.TCB_ORDER_ID_MAX_LENGTH, hisTransReq.TRANS_REQ_CODE, hisTransReq.ID));
                    return false;
                }

                //TCB tu choi so tien co phan thap phan. Khong tu y lam tron o day vi so tien gui
                //ngan hang phai khop tuyet doi voi HIS_TRANS_REQ.AMOUNT khi doi chieu callback.
                if (hisTransReq.AMOUNT != decimal.Truncate(hisTransReq.AMOUNT))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                    LogSystem.Error(string.Format(
                        "TCB: so tien co phan thap phan nen ngan hang khong nhan. AMOUNT={0}, HIS_TRANS_REQ.ID={1}",
                        hisTransReq.AMOUNT, hisTransReq.ID));
                    return false;
                }

                TCBInitRequestTDO request = MakeData(hisTransReq, tcbConfig, branch);
                Inventec.Common.Logging.LogSystem.Info("TCB Call GENQR Request TCBInitRequestTDO" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => request), request));

                TCBInitResultTDO orderResult = null;
                TCBApiClient client = new TCBApiClient(param);
                if (!client.Init(request, ref orderResult))
                {
                    //vCong 62522: loi lay token thi client da tu bao (co nguon loi)
                    if (!client.LastErrorReported)
                    {
                        SetErrorMessage(client.LastMetaCode, client.LastMetaMessage, client.LastError);
                    }
                    this.errorReported = true;
                    LogSystem.Error("TCB: goi API Init that bai. HIS_TRANS_REQ.ID=" + hisTransReq.ID);
                    return false;
                }
                Inventec.Common.Logging.LogSystem.Info("TCB Call GENQR Response TCBInitRequestTDO" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => orderResult), orderResult));

                string verifyError = null;
                if (!VerifyInitResult(request, orderResult, ref verifyError))
                {
                    IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, verifyError);
                    this.errorReported = true;
                    return false;
                }

                updateTransReq = MakeTransReq(tdo, hisTransReq, orderResult, tcbConfig, request.order_information.order_duration);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                if (!this.errorReported)
                {
                    //vCong 62522: thay cau chung "Goi ngan hang sinh ma QR that bai" bang thong bao co nguon loi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>Doi chieu du lieu TCB tra ve co khop voi yeu cau gui di khong. verifyError: ly do (tieng Viet) de bao nguoi dung.</summary>
        private bool VerifyInitResult(TCBInitRequestTDO request, TCBInitResultTDO orderResult, ref string verifyError)
        {
            if (!IsNotNull(orderResult) || !IsNotNull(orderResult.order_information))
            {
                LogSystem.Error("TCB: Init tra ve du lieu rong");
                verifyError = "Techcombank báo thành công nhưng không trả về thông tin đơn hàng (order_information)";
                return false;
            }
            if (orderResult.order_information.order_id != request.order_information.order_id)
            {
                LogSystem.Error(string.Format("TCB: order_id tra ve khong khop. Gui='{0}', Nhan='{1}'",
                    request.order_information.order_id, orderResult.order_information.order_id));
                verifyError = string.Format("Techcombank trả về mã đơn hàng không khớp: HIS gửi '{0}', ngân hàng trả '{1}'",
                    request.order_information.order_id, orderResult.order_information.order_id);
                return false;
            }
            if (string.IsNullOrWhiteSpace(orderResult.order_information.tqr_code))
            {
                LogSystem.Error("TCB: Init khong tra ve tqr_code. order_id=" + request.order_information.order_id);
                verifyError = "Techcombank báo thành công nhưng không trả về mã QR (tqr_code). Mã đơn hàng: " + request.order_information.order_id;
                return false;
            }
            if (string.IsNullOrWhiteSpace(orderResult.transaction_log_id))
            {
                LogSystem.Error("TCB: Init khong tra ve transaction_log_id. order_id=" + request.order_information.order_id);
                verifyError = "Techcombank báo thành công nhưng không trả về mã giao dịch (transaction_log_id). Mã đơn hàng: " + request.order_information.order_id;
                return false;
            }
            return true;
        }

        private TCBInitRequestTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.ConfigTCBInfo cfg, HIS_BRANCH branch)
        {
            string description = BuildOrderDescription(hisTransReq, cfg, branch);

            TCBInitRequestTDO tdo = new TCBInitRequestTDO();
            tdo.merchant_information = new TCBMerchantInfoTDO
            {
                merchant_code = cfg.MerchantCode,
                merchant_id = cfg.MerchantId,
                terminal_id = cfg.TerminalId
            };
            tdo.order_information = new TCBInitOrderInfoTDO
            {
                order_id = hisTransReq.TRANS_REQ_CODE,
                amount = (long)decimal.Truncate(hisTransReq.AMOUNT),
                order_description = description,
                service_code = string.IsNullOrWhiteSpace(cfg.ServiceCode) ? BankUtil.TCB_SERVICE_CODE_TQR : cfg.ServiceCode,
                order_duration = TCBUtil.ResolveOrderDuration(cfg.OrderDuration),
                //order_narrative chi toi da 25 ky tu va la thu hien thi khi benh nhan quet QR,
                //nen KHONG dung duoc chuoi day du o tren. Uu tien ma dieu tri de thu ngan doi chieu nhanh.
                order_narrative = TCBUtil.NormalizeNarrative(
                    !string.IsNullOrWhiteSpace(hisTransReq.TDL_TREATMENT_CODE)
                        ? hisTransReq.TDL_TREATMENT_CODE
                        : hisTransReq.TRANS_REQ_CODE,
                    BankUtil.TCB_ORDER_NARRATIVE_MAX_LENGTH)
            };
            //Truong tuy chon: de null de khong serialize. Gui chuoi rong bi TCB bao "Source is invalid".
            tdo.source = string.IsNullOrWhiteSpace(cfg.Source) ? null : cfg.Source.Trim();
            tdo.callback_url = ResolveCallbackUrl();
            return tdo;
        }

        /// <summary>
        /// Dung noi dung giao dich gui sang ngan hang (order_description).
        /// Theo yeu cau nghiep vu: TEN BENH NHAN (bo dau) + MA DIEU TRI + MA GIAO DICH.
        ///
        /// Toan bo chuoi duoc bo dau tieng Viet va loai ky tu dac biet, vi noi dung nay
        /// se di qua he thong ngan hang va hien tren sao ke - ky tu co dau de bi loi font.
        /// Cat toi da 200 ky tu theo gioi han cua TCB.
        ///
        /// Noi dung giao dich dong: co cau hinh TransContent thi dung tu mau (toi da 200 ky tu),
        /// khong co hoac dung ra rong thi giu nguyen cong thuc cu ben duoi.
        /// </summary>
        private string BuildOrderDescription(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.ConfigTCBInfo cfg, HIS_BRANCH branch)
        {
            if (cfg != null && !string.IsNullOrWhiteSpace(cfg.TransContent))
            {
                string content = TransContentUtil.Build(cfg.TransContent, hisTransReq, branch, BankUtil.TCB_ORDER_DESCRIPTION_MAX_LENGTH);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    return content;
                }
            }

            StringBuilder sb = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(hisTransReq.TDL_PATIENT_NAME))
            {
                sb.Append(hisTransReq.TDL_PATIENT_NAME.Trim());
            }
            if (!string.IsNullOrWhiteSpace(hisTransReq.TDL_TREATMENT_CODE))
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(hisTransReq.TDL_TREATMENT_CODE.Trim());
            }
            if (!string.IsNullOrWhiteSpace(hisTransReq.TRANS_REQ_CODE))
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(hisTransReq.TRANS_REQ_CODE.Trim());
            }

            //NormalizeNarrative lo phan bo dau, loai ky tu dac biet, gom khoang trang va cat do dai.
            return TCBUtil.NormalizeNarrative(sb.ToString(), BankUtil.TCB_ORDER_DESCRIPTION_MAX_LENGTH);
        }

        /// <summary>
        /// Chuan hoa callback_url truoc khi gui sang ngan hang.
        ///
        /// OneMount goi callback bang Apache HttpClient nen URL BAT BUOC phai tuyet doi,
        /// co day du scheme + host. Neu gui chuoi rong hoac duong dan tuong doi (/api/...)
        /// thi phia ho se hong voi loi "Target host is not specified" va giao dich khong bao gio
        /// duoc bao ve HIS - tien vao tai khoan nhung HIS khong ghi nhan.
        ///
        /// Tra ve null (khong serialize truong nay) neu cau hinh trong/khong hop le,
        /// nhung ghi log ro rang de van hanh biet ma xu ly.
        /// </summary>
        private string ResolveCallbackUrl()
        {
            string url = BankUtil.TCBCallbackUrl;

            if (string.IsNullOrWhiteSpace(url))
            {
                LogSystem.Warn("TCB: CHUA CAU HINH MOS.MANAGER.TCB.CallbackUrl. "
                    + "Ngan hang se KHONG bao duoc ket qua thanh toan ve HIS. "
                    + "Thu ngan bat buoc phai bam 'Kiem tra trang thai' de ghi nhan phieu thu.");
                return null;
            }

            url = url.Trim();

            Uri parsed;
            if (!Uri.TryCreate(url, UriKind.Absolute, out parsed)
                || (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
            {
                LogSystem.Error("TCB: MOS.MANAGER.TCB.CallbackUrl khong phai URL tuyet doi hop le nen bo qua. "
                    + "Phai co dang https://<ten-mien-cong-khai>/api/HisTransReq/QrPaymentTCB. "
                    + "Gia tri hien tai: '" + url + "'");
                return null;
            }

            return url;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq,
            TCBInitResultTDO orderResult, MOS.MANAGER.Config.HisTransReqCFG.ConfigTCBInfo cfg, string orderDuration)
        {
            HIS_TRANS_REQ req = hisTransReq;

            req.QR_TEXT = orderResult.order_information.tqr_code;
            req.REQUEST_ID = orderResult.transaction_log_id;
            req.ORDER_CODE = orderResult.order_information.order_id;
            req.BANK = tdo.Bank;
            req.MERCHANT_CODE = cfg.MerchantCode;
            req.TERMINAL_ID = cfg.TerminalId;

            DateTime now = DateTime.Now;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(now);

            //TCB khong tra ve thoi diem het han -> HIS tu tinh theo order_duration (phut)
            int duration;
            if (!int.TryParse(orderDuration, NumberStyles.Integer, CultureInfo.InvariantCulture, out duration) || duration < 1)
            {
                duration = int.Parse(TCBUtil.DEFAULT_ORDER_DURATION, CultureInfo.InvariantCulture);
            }
            req.EXPIRED_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(now.AddMinutes(duration));

            //Thong tin tai khoan ao nhan tien - phuc vu doi soat
            if (IsNotNull(orderResult.receiver_information) && IsNotNull(orderResult.receiver_information.bank))
            {
                req.BEN_ACCOUNT = orderResult.receiver_information.bank.account_number;
                req.BEN_ACCOUNT_NAME = orderResult.receiver_information.bank.account_name;
                req.BEN_BANK_CODE = BankUtil.BANK_TCB_STR;
            }

            return req;
        }

        /// <summary>
        /// Chuyen ma loi nghiep vu cua TCB thanh thong bao tieng Viet cho thu ngan.
        /// vCong 62522: giu enum theo tung ma loi nhu cu, them nguon loi + nguyen van ma/mo ta TCB tra ve;
        /// metaCode = 0 (khong nhan duoc meta: mat ket noi, bi chan, sai khoa...) thi bao theo lastError cua client.
        /// </summary>
        private void SetErrorMessage(int metaCode, string metaMessage, Exception lastError)
        {
            string apiMessage = string.Format("Mã {0}: {1}", metaCode, metaMessage);
            switch (metaCode)
            {
                case BankUtil.TCB_CODE_ORDER_EXISTS:
                case BankUtil.TCB_CODE_TRANS_DUPLICATED:
                    IntegrationErrorUtil.SetPartnerError(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, PARTNER,
                        apiMessage + " (mã giao dịch đã được gửi sang Techcombank trước đó)");
                    LogSystem.Error("TCB: order_id da ton tai tai ngan hang (code=" + metaCode + ")");
                    break;

                case BankUtil.TCB_CODE_AMOUNT_OVER_LIMIT:
                    IntegrationErrorUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, ErrorSource.Business, PARTNER,
                        apiMessage + " (số tiền vượt hạn mức 1 giao dịch QR Techcombank cho phép)");
                    break;

                case BankUtil.TCB_CODE_SIGNATURE_INVALID:
                case BankUtil.TCB_CODE_VERIFY_SIGN_FAILED:
                case BankUtil.TCB_CODE_DECRYPT_FAILED:
                    IntegrationErrorUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, ErrorSource.Config, PARTNER,
                        apiMessage + ". Ngân hàng không xác thực/giải mã được dữ liệu HIS gửi: cặp khóa cấu hình trên máy chủ HIS (MOS.MANAGER.TCB.PrivateKeyPath, MOS.MANAGER.TCB.PublicKeyPath) không khớp khóa đã đăng ký với ngân hàng");
                    LogSystem.Error("TCB: loi chu ky/ma hoa - kiem tra lai cap khoa cau hinh (code=" + metaCode + ")");
                    break;

                default:
                    if (metaCode == 0)
                    {
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, lastError ?? IntegrationHttpError.NoResponse(PARTNER, "sinh mã QR"));
                    }
                    else if (lastError != null)
                    {
                        //lastError cua client da phan loai ma loi (vd sai ClientId → cau hinh) va kem nguyen van ma/mo ta
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, lastError);
                    }
                    else
                    {
                        IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, apiMessage);
                    }
                    break;
            }
        }

        private void Rollback()
        {
            try
            {
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
