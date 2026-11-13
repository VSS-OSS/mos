using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.BIDV;
using MOS.MANAGER.Token;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.GenerateImg
{
    class QrPaymentGenerateImgCheck : BusinessBase
    {
        internal QrPaymentGenerateImgCheck(CommonParam param)
            : base(param)
        {

        }
        internal bool VerifyValid(QrPaymentGenerateTDO tdo)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("data");
                if (string.IsNullOrWhiteSpace(tdo.Bank)) throw new ArgumentNullException("tdo.Bank");
                if (string.IsNullOrWhiteSpace(tdo.BankConfig)) throw new ArgumentNullException("tdo.BankConfig");
                if (!tdo.TransReqId.HasValue) throw new ArgumentNullException("tdo.TransReqId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyBank(QrPaymentGenerateTDO tdo)
        {
            bool valid = true;
            try
            {
                if (tdo.Bank != BankUtil.BANK_BIDV_STR)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại", ex);
                return false;
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại", ex);
                return false;
            }
            return valid;
        }

        internal bool VerifyTransReq(QrPaymentGenerateTDO tdo, ref HIS_TRANS_REQ transReq)
        {
            bool valid = true;
            try
            {
                transReq = new HisTransReqGet().GetById(tdo.TransReqId.Value);
                if (!IsNotNull(transReq))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongTonTai, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin giao dịch không tồn tại");
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value != BankUtil.TRANS_REQ_STT_ID_REQUEST)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin giao dịch không hợp lệ");
                    return false;
                }
                else if (!String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != tdo.Bank)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin giao dịch không hợp lệ");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại", ex);
                return false;
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại", ex);
                return false;
            }
            return valid;
        }

        internal bool CheckConfig(QrPaymentGenerateTDO data)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_BIDV_STR)
                {
                    if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientId)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientSecret)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GenQRUrl)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GetTokenUrl)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_JWEEncryptKey)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPass)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPath)
                        //|| string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PublicCertPath)
                        || string.IsNullOrWhiteSpace(BIDVUtil.BIDV_CERTIFICATE))
                    {
                        //vCong 62522: neu ro khoa cau hinh con thieu (chi ten khoa, khong dua gia tri)
                        List<string> missing = new List<string>();
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientId)) missing.Add("MOS.MANAGER.BIDV.ClientId");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientSecret)) missing.Add("MOS.MANAGER.BIDV.ClientSecret");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GenQRUrl)) missing.Add("MOS.MANAGER.BIDV.UrlGenQR");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GetTokenUrl)) missing.Add("MOS.MANAGER.BIDV.UrlGetToken");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_JWEEncryptKey)) missing.Add("MOS.MANAGER.BIDV.JWEEncryptKey");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPass)) missing.Add("MOS.MANAGER.BIDV.PrivateCertPass");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPath)) missing.Add("MOS.MANAGER.BIDV.PrivateCertPath");
                        if (string.IsNullOrWhiteSpace(BIDVUtil.BIDV_CERTIFICATE)) missing.Add("MOS.MANAGER.BIDV.CertificatePath (file chứng thư không đọc được hoặc chưa khai báo)");
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, IntegrationPartner.Bank("BIDV"),
                            "Chưa khai báo trong web.config của MOS (máy chủ HIS) các khóa: " + string.Join(", ", missing));
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                        return false;
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                //vCong 62522: vd khong doc duoc file chung thu MOS.MANAGER.BIDV.CertificatePath tren may chu - truoc day khong bao gi
                IntegrationErrorUtil.SetException(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, IntegrationPartner.Bank("BIDV"), ex);
                valid = false;
            }
            return valid;
        }

        internal bool CheckBankConfig(QrPaymentGenerateTDO data, ref MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo _config)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_BIDV_STR)
                {
                    _config = Newtonsoft.Json.JsonConvert.DeserializeObject<MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo>(data.BankConfig);
                    if (!IsNotNull(_config) ||
                        (string.IsNullOrWhiteSpace(_config.MerchantCode) ||
                        string.IsNullOrWhiteSpace(_config.TerminalLabel) ||
                        string.IsNullOrWhiteSpace(_config.Channel)))
                    {
                        //vCong 62522: neu ro truong con thieu trong cau hinh QR cua phong
                        string summary;
                        if (!IsNotNull(_config))
                        {
                            summary = "Cấu hình QR của phòng (QR_CONFIG_JSON) không có thông tin tài khoản BIDV";
                        }
                        else
                        {
                            List<string> missing = new List<string>();
                            if (string.IsNullOrWhiteSpace(_config.MerchantCode)) missing.Add("MerchantCode");
                            if (string.IsNullOrWhiteSpace(_config.TerminalLabel)) missing.Add("TerminalLabel");
                            if (string.IsNullOrWhiteSpace(_config.Channel)) missing.Add("Channel");
                            summary = "Cấu hình QR của phòng (QR_CONFIG_JSON, thông tin tài khoản BIDV) chưa khai báo: " + string.Join(", ", missing);
                        }
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, IntegrationPartner.Bank("BIDV"), summary);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                        return false;
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                if (ex is Newtonsoft.Json.JsonException)
                {
                    //vCong 62522: cau hinh QR cua phong khong dung dinh dang JSON truoc day khong bao gi
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, IntegrationPartner.Bank("BIDV"),
                        "Cấu hình QR của phòng (QR_CONFIG_JSON, thông tin tài khoản BIDV) không đúng định dạng JSON: " + ex.Message);
                }
                valid = false;
            }
            return valid;
        }

        internal bool VerifyBranch(HIS_TRANS_REQ transReq,bool setWorkPlaceInfo, ref HIS_BRANCH hisBranch)
        {
            bool valid = true;
            try
            {
                if (setWorkPlaceInfo)
                {
                    hisBranch = new TokenManager(param).GetBranch();
                }
                else
                {
                    if (transReq != null)
                    {
                        var vhisRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == transReq.REQUEST_ROOM_ID);
                        if (vhisRoom != null)
                        {
                            hisBranch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == vhisRoom.BRANCH_ID);
                        }
                    }
                }

                if (!IsNotNull(hisBranch))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_NguoiDungKhongCoThongTinChiNhanhDangLamViec, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Người dùng không có thông tin chi nhánh đang làm việc/thong tin phong yeu cau trong HIS_TRANS_REQ null -> khong lay duoc branch");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }


    }
}
