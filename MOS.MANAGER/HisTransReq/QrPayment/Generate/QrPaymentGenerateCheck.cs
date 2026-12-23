using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.Token;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class QrPaymentGenerateCheck : BusinessBase
    {
        //vCong 62522: da dua thong bao loi lay token (co phan loai nguon loi) vao param thi khong bao them
        private bool tokenErrorReported = false;

        internal QrPaymentGenerateCheck(CommonParam param)
            : base(param)
        {

        }
        internal bool VerifyValid(TDO.QrPaymentGenerateTDO tdo)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("QrPaymentGenerateTDO");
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

        internal bool VerifyTransReq(TDO.QrPaymentGenerateTDO tdo, ref HIS_TRANS_REQ transReq, ref bool returnResult)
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
                else if (!string.IsNullOrWhiteSpace(transReq.QR_TEXT))
                {
                    if (transReq.EXPIRED_TIME.HasValue && transReq.EXPIRED_TIME <= Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaDuocSinhQRVaQRDaHetHan, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Giao dịch đã được sinh qr và qr đã hết hạn");
                        return false;
                    }
                    else if (!transReq.EXPIRED_TIME.HasValue || transReq.EXPIRED_TIME.HasValue && transReq.EXPIRED_TIME > Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now))
                    {
                        returnResult = true;
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                return false;
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                return false;
            }
            return valid;
        }

        internal bool CheckConfig(TDO.QrPaymentGenerateTDO data)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_MBB_STR && (string.IsNullOrWhiteSpace(BankUtil.MBBAccessCode) || string.IsNullOrWhiteSpace(BankUtil.MBBSecretKey) || string.IsNullOrWhiteSpace(BankUtil.MBBUrlCreateOrder)))
                {
                    List<string> missing = new List<string>();
                    AddIfEmpty(missing, BankUtil.MBBAccessCode, "MOS.MANAGER.MBbank.AccessCode");
                    AddIfEmpty(missing, BankUtil.MBBSecretKey, "MOS.MANAGER.MBbank.SecretKey");
                    AddIfEmpty(missing, BankUtil.MBBUrlCreateOrder, "MOS.MANAGER.MBbank.UrlCreateOrder");
                    this.SetConnectionConfigError(data.Bank, missing);
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    return false;
                }
                //else if (data.Bank == BankUtil.BANK_VCB_STR && (string.IsNullOrWhiteSpace(BankUtil.VCBClientId) || string.IsNullOrWhiteSpace(BankUtil.VCBClientSecret) || string.IsNullOrWhiteSpace(BankUtil.VCBSecretKey) || string.IsNullOrWhiteSpace(BankUtil.VCBUrlCreateOrder) || string.IsNullOrWhiteSpace(BankUtil.VCBUrlToken) || string.IsNullOrWhiteSpace(BankUtil.VCBUrlCancelOrder)))
                //{
                //    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, param.LanguageCode);
                //    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                //    return false;
                //}
                else if (data.Bank == BankUtil.BANK_CTG_STR && (string.IsNullOrWhiteSpace(BankUtil.CTGClientId) || string.IsNullOrWhiteSpace(BankUtil.CTGClientSecret) || string.IsNullOrWhiteSpace(BankUtil.CTGPublicCertPath) || string.IsNullOrWhiteSpace(BankUtil.CTGPrivateCertPath) || string.IsNullOrWhiteSpace(BankUtil.CTGPrivateCertPass) || string.IsNullOrWhiteSpace(BankUtil.CTGUrlGenerateQR)))
                {
                    List<string> missing = new List<string>();
                    AddIfEmpty(missing, BankUtil.CTGClientId, "MOS.MANAGER.Vietinbank.VietQR.ClientId");
                    AddIfEmpty(missing, BankUtil.CTGClientSecret, "MOS.MANAGER.Vietinbank.VietQR.ClientSecret");
                    AddIfEmpty(missing, BankUtil.CTGPublicCertPath, "MOS.MANAGER.Vietinbank.VietQR.PublicCertPath");
                    AddIfEmpty(missing, BankUtil.CTGPrivateCertPath, "MOS.MANAGER.Vietinbank.VietQR.PrivateCertPath");
                    AddIfEmpty(missing, BankUtil.CTGPrivateCertPass, "MOS.MANAGER.Vietinbank.VietQR.PrivateCertPass");
                    AddIfEmpty(missing, BankUtil.CTGUrlGenerateQR, "MOS.MANAGER.Vietinbank.VietQR.UrlGenerateQR");
                    this.SetConnectionConfigError(data.Bank, missing);
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    return false;
                }
                else if (data.Bank == BankUtil.BANK_VPBank_STR && !MOS.MANAGER.HisTransReq.QrPayment.VPBank.VPBankClient.IsConfigured(BankUtil.VPBankUrlGenQR))
                {
                    List<string> missing = new List<string>();
                    AddIfEmpty(missing, BankUtil.VPBankUrlGenQR, "MOS.MANAGER.VPBank.UrlGenQR");
                    AddIfEmpty(missing, BankUtil.VPBankUrlGetToken, "MOS.MANAGER.VPBank.UrlGetToken");
                    AddIfEmpty(missing, BankUtil.VPBankAuthorizationBasic, "MOS.MANAGER.VPBank.AuthorizationBasic");
                    AddIfEmpty(missing, BankUtil.VPBankPartnerPrivateKeyPath, "MOS.MANAGER.VPBank.PartnerPrivateKeyPath");
                    AddIfEmpty(missing, BankUtil.VPBankPublicKeyPath, "MOS.MANAGER.VPBank.PublicKeyPath");
                    this.SetConnectionConfigError(data.Bank, missing);
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    return false;
                }
                else if (data.Bank == BankUtil.BANK_TCB_STR && !MOS.MANAGER.HisTransReq.TCB.TCBUtil.IsConnectionConfigured())
                {
                    List<string> missing = new List<string>();
                    AddIfEmpty(missing, BankUtil.TCBBaseURI, "MOS.MANAGER.TCB.BaseURI");
                    AddIfEmpty(missing, BankUtil.TCBClientId, "MOS.MANAGER.TCB.ClientId");
                    AddIfEmpty(missing, BankUtil.TCBClientSecret, "MOS.MANAGER.TCB.ClientSecret");
                    AddIfEmpty(missing, BankUtil.TCBPrivateKeyPath, "MOS.MANAGER.TCB.PrivateKeyPath");
                    AddIfEmpty(missing, BankUtil.TCBPublicKeyPath, "MOS.MANAGER.TCB.PublicKeyPath");
                    if (missing.Count > 0)
                    {
                        this.SetConnectionConfigError(data.Bank, missing);
                    }
                    else
                    {
                        //Du khoa nhung file khoa PEM khong ton tai tren may chu
                        List<string> missingFiles = new List<string>();
                        if (!File.Exists(BankUtil.TCBPrivateKeyPath)) missingFiles.Add("MOS.MANAGER.TCB.PrivateKeyPath = " + BankUtil.TCBPrivateKeyPath);
                        if (!File.Exists(BankUtil.TCBPublicKeyPath)) missingFiles.Add("MOS.MANAGER.TCB.PublicKeyPath = " + BankUtil.TCBPublicKeyPath);
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, GetPartner(data.Bank),
                            "Không tìm thấy file khóa PEM trên máy chủ HIS (MOS) theo đường dẫn cấu hình trong web.config: " + string.Join("; ", missingFiles));
                    }
                    Inventec.Common.Logging.LogSystem.Error(string.Format(
                        "Thiếu thông tin cấu hình kết nối ngân hàng Techcombank. BaseURI='{0}', ClientId rỗng={1}, ClientSecret rỗng={2}, PrivateKeyPath='{3}', PublicKeyPath='{4}'",
                        BankUtil.TCBBaseURI,
                        string.IsNullOrWhiteSpace(BankUtil.TCBClientId),
                        string.IsNullOrWhiteSpace(BankUtil.TCBClientSecret),
                        BankUtil.TCBPrivateKeyPath,
                        BankUtil.TCBPublicKeyPath));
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

        internal bool CheckBankConfig(TDO.QrPaymentGenerateTDO data, 
            ref HisTransReqCFG.MBBConfigInfo mbbBankConfig, 
            ref HisTransReqCFG.VCBConfigInfo vcbBankConfig, 
            ref HisTransReqCFG.NAPASConfigInfo napasBankConfig, 
            ref CTGConfigInfo ctgBankConfig, 
            ref HisTransReqCFG.SHBConfigInfo shbBankConfig, 
            ref HisTransReqCFG.VPBankConfigInfo vpBankConfig,
            ref HisTransReqCFG.ConfigBIDVInfo bidvBankConfig, 
            ref HisTransReqCFG.ConfigPVcombank pvcBankConfig,
            ref HisTransReqCFG.ConfigDLTWInfo dlTWConfig,
            ref HisTransReqCFG.ConfigTCBInfo tcbBankConfig)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_MBB_STR)
                {
                    mbbBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.MBBConfigInfo>(data.BankConfig);
                    if (!IsNotNull(mbbBankConfig) ||
                        (string.IsNullOrWhiteSpace(mbbBankConfig.MerchantCode) ||
                        string.IsNullOrWhiteSpace(mbbBankConfig.TerminalId) ||
                        string.IsNullOrWhiteSpace(mbbBankConfig.Channel)))
                    {
                        List<string> missing = null;
                        if (IsNotNull(mbbBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, mbbBankConfig.MerchantCode, "MerchantCode");
                            AddIfEmpty(missing, mbbBankConfig.TerminalId, "TerminalId");
                            AddIfEmpty(missing, mbbBankConfig.Channel, "Channel");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                        return false;
                    }
                    //Chi kiem tra khi co cau hinh TransContent, khong anh huong cau hinh cu
                    string transContentError = null;
                    if (!TransContentUtil.IsValidTemplate(mbbBankConfig.TransContent, out transContentError))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            "Cấu hình QR của phòng (QR_CONFIG_JSON): " + transContentError);
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình MBB TransContent không hợp lệ: " + mbbBankConfig.TransContent);
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_VCB_STR)
                {
                    vcbBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.VCBConfigInfo>(data.BankConfig);

                    if (MOS.MANAGER.HisTransReq.VCB.VCBUtil.IsAcqHub(vcbBankConfig))
                    {
                        //Chuan VCB Acquirer Hub: bat buoc MID, TID, PartnerCode
                        if (!MOS.MANAGER.HisTransReq.VCB.VCBUtil.IsMerchantConfigured(vcbBankConfig))
                        {
                            List<string> missing = new List<string>();
                            AddIfEmpty(missing, vcbBankConfig.MID, "MID");
                            AddIfEmpty(missing, vcbBankConfig.TID, "TID");
                            this.SetAccountConfigError(data.Bank, missing);
                            Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng Vietcombank ACQHUB (MID/TID/PartnerCode)");
                            return false;
                        }
                    }
                    else if (!IsNotNull(vcbBankConfig) ||
                        (string.IsNullOrWhiteSpace(vcbBankConfig.AppId) ||
                        string.IsNullOrWhiteSpace(vcbBankConfig.ServiceCode) ||
                        string.IsNullOrWhiteSpace(vcbBankConfig.MID) ||
                        string.IsNullOrWhiteSpace(vcbBankConfig.QrType) ||
                        string.IsNullOrWhiteSpace(vcbBankConfig.Country) ||
                        string.IsNullOrWhiteSpace(vcbBankConfig.Currency) ||
                        string.IsNullOrWhiteSpace(vcbBankConfig.MasterCode)
                        ))
                    {
                        List<string> missing = null;
                        if (IsNotNull(vcbBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, vcbBankConfig.AppId, "AppId");
                            AddIfEmpty(missing, vcbBankConfig.ServiceCode, "ServiceCode");
                            AddIfEmpty(missing, vcbBankConfig.MID, "MID");
                            AddIfEmpty(missing, vcbBankConfig.QrType, "QrType");
                            AddIfEmpty(missing, vcbBankConfig.Country, "Country");
                            AddIfEmpty(missing, vcbBankConfig.Currency, "Currency");
                            AddIfEmpty(missing, vcbBankConfig.MasterCode, "MasterCode");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                        return false;
                    }

                    //Chi kiem tra khi co cau hinh TransContent, khong anh huong cau hinh cu
                    string transContentError = null;
                    if (vcbBankConfig != null && !TransContentUtil.IsValidTemplate(vcbBankConfig.TransContent, out transContentError))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            "Cấu hình QR của phòng (QR_CONFIG_JSON): " + transContentError);
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình VCB TransContent không hợp lệ: " + vcbBankConfig.TransContent);
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_NAPAS_STR)
                {
                    napasBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.NAPASConfigInfo>(data.BankConfig);
                    if (!IsNotNull(napasBankConfig) ||
                        (string.IsNullOrWhiteSpace(napasBankConfig.PayLoad) ||
                        string.IsNullOrWhiteSpace(napasBankConfig.methodCode) ||
                        string.IsNullOrWhiteSpace(napasBankConfig.guid) ||
                        string.IsNullOrWhiteSpace(napasBankConfig.acquierOrBnb) || string.IsNullOrWhiteSpace(napasBankConfig.merchantOrConsumer) ||
                        string.IsNullOrWhiteSpace(napasBankConfig.countryCode) || string.IsNullOrWhiteSpace(napasBankConfig.GenQrMethod) ||
                        string.IsNullOrWhiteSpace(napasBankConfig.qrType) || string.IsNullOrWhiteSpace(napasBankConfig.Ccy)))
                    {
                        List<string> missing = null;
                        if (IsNotNull(napasBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, napasBankConfig.PayLoad, "PayLoad");
                            AddIfEmpty(missing, napasBankConfig.methodCode, "methodCode");
                            AddIfEmpty(missing, napasBankConfig.guid, "guid");
                            AddIfEmpty(missing, napasBankConfig.acquierOrBnb, "acquierOrBnb");
                            AddIfEmpty(missing, napasBankConfig.merchantOrConsumer, "merchantOrConsumer");
                            AddIfEmpty(missing, napasBankConfig.countryCode, "countryCode");
                            AddIfEmpty(missing, napasBankConfig.GenQrMethod, "GenQrMethod");
                            AddIfEmpty(missing, napasBankConfig.qrType, "qrType");
                            AddIfEmpty(missing, napasBankConfig.Ccy, "Ccy");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                        return false;
                    }
                    if (napasBankConfig.merchantOrConsumer.Length != BankUtil.NAPAS_MerchantCode_Length)
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_NapasThongTinMaDiemThuKhongHopLe, GetPartner(data.Bank),
                            string.Format("Cấu hình QR của phòng (QR_CONFIG_JSON): mã điểm thu merchantOrConsumer phải đúng {0} ký tự, hiện tại có {1} ký tự", BankUtil.NAPAS_MerchantCode_Length, napasBankConfig.merchantOrConsumer.Length));
                        Inventec.Common.Logging.LogSystem.Error("Thông tin mã điểm thu không hợp lệ vui lòng kiển tra lại");
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_CTG_STR)
                {
                    ctgBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<CTGConfigInfo>(data.BankConfig);
                    if (!IsNotNull(ctgBankConfig) ||
                            (string.IsNullOrWhiteSpace(ctgBankConfig.MerchantCode) ||
                            string.IsNullOrWhiteSpace(ctgBankConfig.ProviderId) ||
                            string.IsNullOrWhiteSpace(ctgBankConfig.Channel) ||
                            string.IsNullOrWhiteSpace(ctgBankConfig.Version) ||
                            string.IsNullOrWhiteSpace(ctgBankConfig.VACCode)))
                    {
                        List<string> missing = null;
                        if (IsNotNull(ctgBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, ctgBankConfig.MerchantCode, "MerchantCode");
                            AddIfEmpty(missing, ctgBankConfig.ProviderId, "ProviderId");
                            AddIfEmpty(missing, ctgBankConfig.Channel, "Channel");
                            AddIfEmpty(missing, ctgBankConfig.Version, "Version");
                            AddIfEmpty(missing, ctgBankConfig.VACCode, "VACCode");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                        return false;
                    }
                    //Chi kiem tra khi co cau hinh TransContent, khong anh huong cau hinh cu
                    string transContentError = null;
                    if (!TransContentUtil.IsValidTemplate(ctgBankConfig.TransContent, out transContentError))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            "Cấu hình QR của phòng (QR_CONFIG_JSON): " + transContentError);
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình CTG TransContent không hợp lệ: " + ctgBankConfig.TransContent);
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_SHB_STR)
                {
                    shbBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.SHBConfigInfo>(data.BankConfig);
                    if (!IsNotNull(shbBankConfig) ||
                            (string.IsNullOrWhiteSpace(shbBankConfig.taxNo) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.accountNo) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.prefixAlias) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.saleTypeCd) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.provinceCd)))
                    {
                        List<string> missing = null;
                        if (IsNotNull(shbBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, shbBankConfig.taxNo, "taxNo");
                            AddIfEmpty(missing, shbBankConfig.accountNo, "accountNo");
                            AddIfEmpty(missing, shbBankConfig.prefixAlias, "prefixAlias");
                            AddIfEmpty(missing, shbBankConfig.saleTypeCd, "saleTypeCd");
                            AddIfEmpty(missing, shbBankConfig.provinceCd, "provinceCd");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng SHB");
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_VPBank_STR)
                {
                    vpBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.VPBankConfigInfo>(data.BankConfig);
                    //languagePreference, merchantName la CM: thieu thi VPBank tra loi 32
                    if (!IsNotNull(vpBankConfig) ||
                            (string.IsNullOrWhiteSpace(vpBankConfig.type) ||
                            string.IsNullOrWhiteSpace(vpBankConfig.terminalId) ||
                            string.IsNullOrWhiteSpace(vpBankConfig.standard) ||
                            string.IsNullOrWhiteSpace(vpBankConfig.languagePreference) ||
                            string.IsNullOrWhiteSpace(vpBankConfig.merchantName)))
                    {
                        List<string> missing = null;
                        if (IsNotNull(vpBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, vpBankConfig.type, "type");
                            AddIfEmpty(missing, vpBankConfig.terminalId, "terminalId");
                            AddIfEmpty(missing, vpBankConfig.standard, "standard");
                            AddIfEmpty(missing, vpBankConfig.languagePreference, "languagePreference");
                            AddIfEmpty(missing, vpBankConfig.merchantName, "merchantName");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng VPBank (type, terminalId, standard, languagePreference, merchantName)");
                        return false;
                    }
                    //amount, billNumber chi duoc gui voi QR dong; api nhan ket qua thanh toan tim yeu cau theo billNumber
                    if (vpBankConfig.type.Trim() != BankUtil.VPBANK_QR_TYPE_DYNAMIC)
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            string.Format("Cấu hình QR của phòng (QR_CONFIG_JSON): loại QR VPBank (type) phải là {0} (QR động), giá trị hiện tại: {1}", BankUtil.VPBANK_QR_TYPE_DYNAMIC, vpBankConfig.type));
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình VPBank type phải là QR động (12). Giá trị hiện tại: " + vpBankConfig.type);
                        return false;
                    }
                    //Chi kiem tra khi co cau hinh TransContent, khong anh huong cau hinh cu
                    string transContentError = null;
                    if (!TransContentUtil.IsValidTemplate(vpBankConfig.TransContent, out transContentError))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            "Cấu hình QR của phòng (QR_CONFIG_JSON): " + transContentError);
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình VPBank TransContent không hợp lệ: " + vpBankConfig.TransContent);
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_BIDV_STR)
                {
                     bidvBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigBIDVInfo>(data.BankConfig);
                     if (!IsNotNull(bidvBankConfig) ||
                            string.IsNullOrWhiteSpace(bidvBankConfig.MerchantCode) ||
                        string.IsNullOrWhiteSpace(bidvBankConfig.TerminalLabel))
                    {
                        List<string> missing = null;
                        if (IsNotNull(bidvBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, bidvBankConfig.MerchantCode, "MerchantCode");
                            AddIfEmpty(missing, bidvBankConfig.TerminalLabel, "TerminalLabel");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng BIDV");
                        return false;
                    }
                    //Chi kiem tra khi co cau hinh TransContent, khong anh huong cau hinh cu
                    string transContentError = null;
                    if (!TransContentUtil.IsValidTemplate(bidvBankConfig.TransContent, out transContentError))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            "Cấu hình QR của phòng (QR_CONFIG_JSON): " + transContentError);
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình BIDV TransContent không hợp lệ: " + bidvBankConfig.TransContent);
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_PVCB_STR)
                {
                    pvcBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigPVcombank>(data.BankConfig);
                    if (!IsNotNull(pvcBankConfig))
                    {
                        this.SetAccountConfigError(data.Bank, null);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng PVCB");
                        return false;
                    }
                    if (!string.IsNullOrWhiteSpace(pvcBankConfig.GenQrMethod) && pvcBankConfig.GenQrMethod == BankUtil.BANK_OPENT_API_STR && (string.IsNullOrWhiteSpace(pvcBankConfig.accountNo)||string.IsNullOrWhiteSpace(pvcBankConfig.merchantName)))
                    {
                        List<string> missing = new List<string>();
                        AddIfEmpty(missing, pvcBankConfig.accountNo, "accountNo");
                        AddIfEmpty(missing, pvcBankConfig.merchantName, "merchantName");
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng PVCB");
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_DLTW_STR)
                {
                    dlTWConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigDLTWInfo>(data.BankConfig);
                    if (!IsNotNull(dlTWConfig))
                    {
                        this.SetAccountConfigError(data.Bank, null);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng DLTW VCB");
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(dlTWConfig.orderType) && string.IsNullOrWhiteSpace(dlTWConfig.paymentGateway)
                        && string.IsNullOrWhiteSpace(dlTWConfig.orderInfo) && string.IsNullOrWhiteSpace(dlTWConfig.ipAddress)
                        && string.IsNullOrWhiteSpace(dlTWConfig.returnUrl) && string.IsNullOrWhiteSpace(dlTWConfig.locale)
                        && string.IsNullOrWhiteSpace(dlTWConfig.userNameOrEmailAddress) && string.IsNullOrWhiteSpace(dlTWConfig.password))
                    {
                        //Chi liet ke ten truong, khong dua gia tri (co mat khau)
                        this.SetAccountConfigError(data.Bank, new List<string> { "userNameOrEmailAddress", "password", "orderType", "paymentGateway", "orderInfo", "ipAddress", "returnUrl", "locale" });
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng DLTW VCB");
                        return false;
                    }
                }
                else if (data.Bank == BankUtil.BANK_TCB_STR)
                {
                    tcbBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigTCBInfo>(data.BankConfig);
                    if (!IsNotNull(tcbBankConfig)
                        || string.IsNullOrWhiteSpace(tcbBankConfig.MerchantCode)
                        || string.IsNullOrWhiteSpace(tcbBankConfig.MerchantId)
                        || string.IsNullOrWhiteSpace(tcbBankConfig.TerminalId))
                    {
                        List<string> missing = null;
                        if (IsNotNull(tcbBankConfig))
                        {
                            missing = new List<string>();
                            AddIfEmpty(missing, tcbBankConfig.MerchantCode, "MerchantCode");
                            AddIfEmpty(missing, tcbBankConfig.MerchantId, "MerchantId");
                            AddIfEmpty(missing, tcbBankConfig.TerminalId, "TerminalId");
                        }
                        this.SetAccountConfigError(data.Bank, missing);
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng Techcombank (MerchantCode/MerchantId/TerminalId)");
                        return false;
                    }
                    //Chi kiem tra khi co cau hinh TransContent, khong anh huong cau hinh cu
                    string transContentError = null;
                    if (!TransContentUtil.IsValidTemplate(tcbBankConfig.TransContent, out transContentError))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                            "Cấu hình QR của phòng (QR_CONFIG_JSON): " + transContentError);
                        Inventec.Common.Logging.LogSystem.Error("Cấu hình TCB TransContent không hợp lệ: " + tcbBankConfig.TransContent);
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
                if (ex is JsonException)
                {
                    //vCong 62522: cau hinh QR cua phong khong dung dinh dang JSON truoc day khong bao gi
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank),
                        string.Format("Cấu hình QR của phòng (QR_CONFIG_JSON, thông tin tài khoản {0}) không đúng định dạng JSON: {1}", IntegrationErrorMessage.GetName(GetPartner(data.Bank)), ex.Message));
                }
                else
                {
                    IntegrationErrorUtil.SetException(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, GetPartner(data.Bank), ex);
                }
                valid = false;
            }
            return valid;
        }

        internal bool VerifyToken(TDO.QrPaymentGenerateTDO data, HisTransReqCFG.ConfigPVcombank pvcBankConfig, HisTransReqCFG.ConfigDLTWInfo dlTWConfig, ref string token)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_VCB_STR && (!IsNotNull(VCBCFG.DATA) || String.IsNullOrWhiteSpace(VCBCFG.DATA.access_token) || (VCBCFG.DATA.expires_at.HasValue && VCBCFG.DATA.expires_at.Value < DateTime.Now)))
                {
                    Dictionary<string, string> tdo = new Dictionary<string, string>();
                    tdo.Add("grant_type", "client_credentials");
                    tdo.Add("client_id", BankUtil.VCBClientId);
                    tdo.Add("client_secret", BankUtil.VCBClientSecret);
                    string requestUrl = BankUtil.VCBUrlToken;
                    using (HttpClient client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(BankUtil.VCBBaseURI);
                        client.DefaultRequestHeaders.Clear();
                        client.DefaultRequestHeaders.Accept.Add(
                            new MediaTypeWithQualityHeaderValue("application/json")
                        );
                        var content = new FormUrlEncodedContent(tdo);
                        HttpResponseMessage resp = client.PostAsync(requestUrl, content).Result;
                        if (!resp.IsSuccessStatusCode)
                        {
                            LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", requestUrl, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                            this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenVCBThatBai, GetPartner(data.Bank), TokenHttpError(GetPartner(data.Bank), JoinUrl(BankUtil.VCBBaseURI, requestUrl), resp));
                            return false;
                        }
                        string responseData = "";
                        try
                        {
                            responseData = resp.Content.ReadAsStringAsync().Result;
                            LogSystem.Debug("responseData: " + responseData);
                            VCBTokenTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<VCBTokenTDO>(responseData);
                            result.expires_at = DateTime.Now.AddSeconds(double.Parse(result.expires_in));
                            VCBCFG.setData(result);
                        }
                        catch (Exception ex)
                        {
                            LogSystem.Error("responseData: " + responseData);
                            LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                            //Khong dua noi dung phan hoi vao thong bao vi co the chua token
                            this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenVCBThatBai, GetPartner(data.Bank), TokenParseError(GetPartner(data.Bank), ex));
                            throw;
                        }
                    }
                }
                else if (data.Bank == BankUtil.BANK_SHB_STR && !VerifyTokenSHB(ref token))
                {
                    return false;
                }
                else if (data.Bank == BankUtil.BANK_VPBank_STR && !VerifyTokenVPBank(ref token))
                {
                    return false;
                }
                else if (data.Bank == BankUtil.BANK_PVCB_STR && !string.IsNullOrWhiteSpace(pvcBankConfig.GenQrMethod) && pvcBankConfig.GenQrMethod == BankUtil.BANK_OPENT_API_STR && !VerifyTokenPVCBank(ref token))
                {
                    return false;
                }
                else if (data.Bank == BankUtil.BANK_DLTW_STR && !VerifyTokenDLTW(dlTWConfig,ref token))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                if (!this.tokenErrorReported)
                {
                    //vCong 62522: loi khi lay token (thieu cau hinh, mat ket noi...) truoc day khong bao gi
                    if (data != null && data.Bank == BankUtil.BANK_VCB_STR)
                    {
                        List<string> missing = new List<string>();
                        AddIfEmpty(missing, BankUtil.VCBBaseURI, "MOS.MANAGER.Vietcombank.BaseURI");
                        AddIfEmpty(missing, BankUtil.VCBUrlToken, "MOS.MANAGER.Vietcombank.UrlToken");
                        AddIfEmpty(missing, BankUtil.VCBClientId, "MOS.MANAGER.Vietcombank.ClientId");
                        AddIfEmpty(missing, BankUtil.VCBClientSecret, "MOS.MANAGER.Vietcombank.ClientSecret");
                        if (missing.Count > 0)
                        {
                            IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenVCBThatBai, GetPartner(data.Bank),
                                "Chưa khai báo trong web.config của MOS (máy chủ HIS) các khóa: " + string.Join(", ", missing));
                        }
                        else
                        {
                            this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenVCBThatBai, GetPartner(data.Bank),
                                IntegrationHttpError.WrapCall(ex, GetPartner(data.Bank), JoinUrl(BankUtil.VCBBaseURI, BankUtil.VCBUrlToken)));
                        }
                    }
                    else
                    {
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(data != null ? data.Bank : null), ex);
                    }
                }
                return false;
            }
            return valid;
        }

        internal bool VerifyTokenPVCBank(ref string token)
        {
            try
            {
                //tao qr dong
                if (string.IsNullOrWhiteSpace(BankUtil.PVCBankClientId) || string.IsNullOrWhiteSpace(BankUtil.PVCBankClientSecret) || string.IsNullOrWhiteSpace(BankUtil.PVCBankUrlLogin))
                {
                    return true;
                }

                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls
                    | SecurityProtocolType.Tls11
                    | SecurityProtocolType.Tls12;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    var body = new { client_id = BankUtil.PVCBankClientId, client_secret = BankUtil.PVCBankClientSecret };
                    HttpResponseMessage resp = client.PostAsJsonAsync(BankUtil.PVCBankUrlLogin, body).Result;

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.PVCBankUrlLogin, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)));
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_PVCB_STR), TokenHttpError(GetPartner(BankUtil.BANK_PVCB_STR), BankUtil.PVCBankUrlLogin, resp));
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        PVComBankLoginResponseTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<PVComBankLoginResponseTDO>(responseData);
                        token = result.token;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented));
                        //vCong 62522: truoc day dung nham enum "Lay token VCB that bai" cho PVcomBank
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_PVCB_STR), TokenParseError(GetPartner(BankUtil.BANK_PVCB_STR), ex));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                if (!this.tokenErrorReported)
                {
                    //vCong 62522: loi ket noi khi lay token truoc day khong bao gi
                    this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_PVCB_STR),
                        IntegrationHttpError.WrapCall(ex, GetPartner(BankUtil.BANK_PVCB_STR), BankUtil.PVCBankUrlLogin));
                }
                return false;
            }
            return true;
        }

        internal bool VerifyTokenVPBank(ref string token)
        {
            if (!MOS.MANAGER.HisTransReq.QrPayment.VPBank.VPBankClient.GetToken(ref token))
            {
                //vCong 62522: VPBankClient giu ly do lay token that bai (HTTP, ket noi, phan hoi thieu access_token)
                this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_VPBank_STR),
                    MOS.MANAGER.HisTransReq.QrPayment.VPBank.VPBankClient.LastError);
                return false;
            }
            return true;
        }

        internal bool VerifyTokenSHB(ref string token)
        {
            bool valid = true;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                string requestUrl = BankUtil.SHBUrlGetToken;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.SHBDomain);
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("Authorization", string.Format("Basic {0}", Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}:{1}", BankUtil.SHBConsumerKey, BankUtil.SHBConsumerSecret)))));

                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    var body = new { grant_type = BankUtil.SHB__Grant_Type, username = BankUtil.SHBUser, password = BankUtil.SHBPass };
                    HttpResponseMessage resp = client.PostAsJsonAsync(BankUtil.SHBUrlGetToken, body).Result;

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", requestUrl, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)));
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_SHB_STR), TokenHttpError(GetPartner(BankUtil.BANK_SHB_STR), JoinUrl(BankUtil.SHBDomain, requestUrl), resp));
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        SHBTokenTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<SHBTokenTDO>(responseData);
                        token = result.access_token;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented));
                        //vCong 62522: truoc day dung nham enum "Lay token VCB that bai" cho SHB
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_SHB_STR), TokenParseError(GetPartner(BankUtil.BANK_SHB_STR), ex));
                        throw;
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                if (!this.tokenErrorReported)
                {
                    //vCong 62522: thieu cau hinh / loi ket noi khi lay token SHB truoc day khong bao gi
                    List<string> missing = new List<string>();
                    AddIfEmpty(missing, BankUtil.SHBDomain, "MOS.MANAGER.SHB.Domain");
                    AddIfEmpty(missing, BankUtil.SHBUrlGetToken, "MOS.MANAGER.SHB.UrlGetToken");
                    AddIfEmpty(missing, BankUtil.SHBConsumerKey, "MOS.MANAGER.SHB.ConsumerKey");
                    AddIfEmpty(missing, BankUtil.SHBConsumerSecret, "MOS.MANAGER.SHB.ConsumerSecret");
                    AddIfEmpty(missing, BankUtil.SHBUser, "MOS.MANAGER.SHB.User");
                    AddIfEmpty(missing, BankUtil.SHBPass, "MOS.MANAGER.SHB.Pass");
                    if (missing.Count > 0)
                    {
                        IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_SHB_STR),
                            "Chưa khai báo trong web.config của MOS (máy chủ HIS) các khóa: " + string.Join(", ", missing));
                        this.tokenErrorReported = true;
                    }
                    else
                    {
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_SHB_STR),
                            IntegrationHttpError.WrapCall(ex, GetPartner(BankUtil.BANK_SHB_STR), JoinUrl(BankUtil.SHBDomain, BankUtil.SHBUrlGetToken)));
                    }
                }
                return false;
            }
            return valid;
        }

        internal bool VerifyTokenDLTW(HisTransReqCFG.ConfigDLTWInfo dlTWConfig, ref string token)
        {
            bool valid = true;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                string requestUrl = BankUtil.DLTWUrlGetToken;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.DLTWUrlDomain);
                    client.DefaultRequestHeaders.Clear();

                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    client.DefaultRequestHeaders.Add("Abp.TenantId", "4");
                    var body = new { userNameOrEmailAddress = dlTWConfig.userNameOrEmailAddress, password = dlTWConfig.password };
                    HttpResponseMessage resp = client.PostAsJsonAsync(requestUrl, body).Result;

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", requestUrl, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)));
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_DLTW_STR), TokenHttpError(GetPartner(BankUtil.BANK_DLTW_STR), JoinUrl(BankUtil.DLTWUrlDomain, requestUrl), resp));
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        DLTWLoginResponseTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<DLTWLoginResponseTDO>(responseData);
                        token = result.accessToken;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented));
                        //vCong 62522: truoc day dung nham enum "Lay token VCB that bai" cho cong DLTW
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_DLTW_STR), TokenParseError(GetPartner(BankUtil.BANK_DLTW_STR), ex));
                        throw;
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                if (!this.tokenErrorReported)
                {
                    //vCong 62522: thieu cau hinh / loi ket noi khi lay token DLTW truoc day khong bao gi
                    List<string> missing = new List<string>();
                    AddIfEmpty(missing, BankUtil.DLTWUrlDomain, "MOS.MANAGER.DLTW.Domain");
                    AddIfEmpty(missing, BankUtil.DLTWUrlGetToken, "MOS.MANAGER.DLTW.UrlGetToken");
                    if (missing.Count > 0)
                    {
                        IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_DLTW_STR),
                            "Chưa khai báo trong web.config của MOS (máy chủ HIS) các khóa: " + string.Join(", ", missing));
                        this.tokenErrorReported = true;
                    }
                    else
                    {
                        this.SetTokenError(MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, GetPartner(BankUtil.BANK_DLTW_STR),
                            IntegrationHttpError.WrapCall(ex, GetPartner(BankUtil.BANK_DLTW_STR), JoinUrl(BankUtil.DLTWUrlDomain, BankUtil.DLTWUrlGetToken)));
                    }
                }
                return false;
            }
            return valid;
        }

        internal bool VerifyBranch(HIS_TRANS_REQ transReq, bool setWorkPlaceInfo, ref HIS_BRANCH hisBranch)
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

        #region vCong 62522: thong bao loi tich hop ngan hang (co nguon loi)

        /// <summary>Doi tac hien thi cho nguoi dung theo ma ngan hang (tdo.Bank).</summary>
        internal static IntegrationPartner GetPartner(string bank)
        {
            switch (bank)
            {
                case BankUtil.BANK_MBB_STR: return IntegrationPartner.Bank("MB Bank");
                case BankUtil.BANK_VCB_STR: return IntegrationPartner.Bank("Vietcombank");
                case BankUtil.BANK_CTG_STR: return IntegrationPartner.Bank("VietinBank");
                case BankUtil.BANK_Vietinbank_STR: return IntegrationPartner.Bank("VietinBank");
                case BankUtil.BANK_NAPAS_STR: return IntegrationPartner.Bank("NAPAS");
                case BankUtil.BANK_SHB_STR: return IntegrationPartner.Bank("SHB");
                case BankUtil.BANK_VPBank_STR: return IntegrationPartner.Bank("VPBank");
                case BankUtil.BANK_BIDV_STR: return IntegrationPartner.Bank("BIDV");
                case BankUtil.BANK_LPBank_STR: return IntegrationPartner.Bank("LPBank");
                case BankUtil.BANK_PVCB_STR: return IntegrationPartner.Bank("PVcomBank");
                case BankUtil.BANK_TCB_STR: return IntegrationPartner.Bank("Techcombank");
                case BankUtil.BANK_DLTW_STR: return IntegrationPartner.Other("cổng thanh toán DLTW");
                default: return IntegrationPartner.Bank(bank);
            }
        }

        private static void AddIfEmpty(List<string> missing, string value, string key)
        {
            if (string.IsNullOrWhiteSpace(value)) missing.Add(key);
        }

        /// <summary>Ghep BaseURI + duong dan API de hien thi (khong chua thong tin bi mat).</summary>
        internal static string JoinUrl(string baseUri, string path)
        {
            if (string.IsNullOrWhiteSpace(baseUri)) return path;
            if (string.IsNullOrWhiteSpace(path)) return baseUri;
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return baseUri.TrimEnd('/') + "/" + path.TrimStart('/');
        }

        /// <summary>Thieu khoa cau hinh ket noi ngan hang trong web.config cua MOS.</summary>
        private void SetConnectionConfigError(string bank, List<string> missingKeys)
        {
            IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, GetPartner(bank),
                "Chưa khai báo trong web.config của MOS (máy chủ HIS) các khóa: " + string.Join(", ", missingKeys));
        }

        /// <summary>Thieu thong tin tai khoan ngan hang trong cau hinh QR cua phong (tdo.BankConfig). missingFields null = khong co cau hinh.</summary>
        private void SetAccountConfigError(string bank, List<string> missingFields)
        {
            IntegrationPartner partner = GetPartner(bank);
            string name = IntegrationErrorMessage.GetName(partner);
            string summary = missingFields == null || missingFields.Count == 0
                ? string.Format("Cấu hình QR của phòng (QR_CONFIG_JSON) không có thông tin tài khoản {0}", name)
                : string.Format("Cấu hình QR của phòng (QR_CONFIG_JSON, thông tin tài khoản {0}) chưa khai báo: {1}", name, string.Join(", ", missingFields));
            IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, partner, summary);
        }

        /// <summary>
        /// Lay token that bai: HTTP 400/401/403 hoac khong ro ly do → loi dang nhap (tai khoan, khoa bi mat cau hinh tai vien);
        /// con lai (mat ket noi, ngan hang loi 5xx...) giu nguon loi da phan loai.
        /// </summary>
        private void SetTokenError(MOS.LibraryMessage.Message.Enum en, IntegrationPartner partner, Exception tokenError)
        {
            IntegrationException known = tokenError as IntegrationException;
            if (tokenError == null || (known != null && (known.StatusCode == 400 || known.StatusCode == 401 || known.StatusCode == 403)))
            {
                IntegrationErrorUtil.SetLoginError(param, en, partner, tokenError != null ? tokenError.Message : null);
            }
            else
            {
                IntegrationErrorUtil.SetException(param, en, partner, tokenError);
            }
            this.tokenErrorReported = true;
        }

        /// <summary>API lay token tra HTTP khong thanh cong (doc body loi cua doi tac).</summary>
        private static IntegrationException TokenHttpError(IntegrationPartner partner, string url, HttpResponseMessage resp)
        {
            return IntegrationHttpError.FromStatus(partner, url, resp);
        }

        /// <summary>Phan hoi lay token khong doc duoc. Khong dua noi dung phan hoi vao thong bao vi co the chua token.</summary>
        private static IntegrationException TokenParseError(IntegrationPartner partner, Exception ex)
        {
            return new IntegrationException(ErrorSource.Partner, partner,
                string.Format("Phản hồi lấy token của {0} không đúng định dạng hoặc thiếu dữ liệu ({1})", IntegrationErrorMessage.GetName(partner), ex != null ? ex.Message : ""), ex);
        }

        #endregion
    }
}
