using Inventec.Common.Logging;
using MOS.MANAGER.Base.IntegrationError;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit
{
    /// <summary>
    /// Lop goi API cong EMRToolkit cho luong day ket qua can lam sang:
    ///   POST api/Token/CreateToken   -> Token (header 'tokencode' cho moi API sau) + MaCSKCB
    ///   POST api/EMR/MaHoaJson       -> DuLieu + KeyGiaiMa (ban ma nam tren HSM cua cong)
    ///   POST api/LabResult/Submit    -> RecordId + ValidUntil
    ///
    /// Token cache theo chi nhanh, tu dang ky lai khi het han hoac bi cong tra ve 401.
    /// Moi luot goi cong deu ghi nhat ky: noi dung gui va phan hoi nhan ve (xem EmrToolkitLogUtil).
    /// Mat khau, token, ban ma va khoa giai ma KHONG bao gio duoc ghi; so CCCD / so dinh danh
    /// benh nhan duoc che bot truoc khi ghi.
    /// </summary>
    internal class EmrToolkitApiClient
    {
        private const string HEADER_TOKEN_CODE = "tokencode";
        private const string URI_CREATE_TOKEN = "/api/Token/CreateToken";
        private const string URI_MA_HOA_JSON = "/api/EMR/MaHoaJson";
        private const string URI_LAB_RESULT_SUBMIT = "/api/LabResult/Submit";

        /// <summary>Tru truoc thoi diem het han de tranh dung token sap het han</summary>
        private const int EXPIRE_BUFFER_SECOND = 60;

        /// <summary>Han su dung token khi cong khong tra ve DayExpired</summary>
        private const int DEFAULT_EXPIRE_SECOND = 3600;

        private const int MAX_MESSAGE_LENGTH = 900;

        /// <summary>vCong 62522: ly do that bai ghi vao EMR_TOOLKIT_DESC duoc gan nguon loi (ket noi / cau hinh / phia cong)</summary>
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Emr("EMR Toolkit");

        private class TokenADO
        {
            public string Token { get; set; }
            public string MaCskcb { get; set; }
            public DateTime ExpireTime { get; set; }
        }

        private static readonly Dictionary<long, TokenADO> tokenByBranch = new Dictionary<long, TokenADO>();
        private static readonly object tokenLocker = new object();

        static EmrToolkitApiClient()
        {
            try
            {
                //.NET Framework 4.5 mac dinh chua bat TLS 1.2 -> bo sung de tranh loi "Could not create SSL/TLS secure channel"
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Ma CSKCB gan voi token cua chi nhanh — dung khi cau hinh khong khai ma rieng</summary>
        internal string TokenMaCskcb(long branchId, EmrToolkitConnectionADO connection)
        {
            try
            {
                string messageError = null;
                this.GetToken(branchId, connection, false, ref messageError);

                lock (tokenLocker)
                {
                    if (tokenByBranch.ContainsKey(branchId) && tokenByBranch[branchId] != null)
                    {
                        return tokenByBranch[branchId].MaCskcb;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Ma hoa payload roi import len cong. Tra ve RecordId va ValidUntil khi thanh cong.
        /// Token bi tu choi thi tu dang ky lai va gui lai dung 1 lan.
        /// </summary>
        /// <param name="branchId">Chi nhanh cua ho so — token cache theo chi nhanh</param>
        /// <param name="connection">Thong tin ket noi da parse tu cau hinh</param>
        /// <param name="payload">Payload nghiep vu (1 dich vu ky thuat)</param>
        /// <param name="request">Request Submit, 2 truong DuLieu/KeyGiaiMa se duoc gan trong ham</param>
        /// <param name="serviceReqCode">Ma phieu — chi dung de ghi nhat ky, khong gui len cong</param>
        /// <param name="sereServId">Dich vu ky thuat dang day — chi dung de ghi nhat ky</param>
        internal EmrToolkitSyncResultADO Submit(long branchId, EmrToolkitConnectionADO connection,
            object payload, EmrToolkitSubmitRequestADO request, string serviceReqCode, long sereServId)
        {
            try
            {
                if (connection == null)
                {
                    return EmrToolkitSyncResultADO.Fail(Describe(ErrorSource.Config,
                        "Chưa cấu hình thông tin kết nối EMR Toolkit (khóa HIS.Desktop.Plugins.EmrToolKit.ConnectionInfo)", null));
                }

                string messageError = null;
                string token = this.GetToken(branchId, connection, false, ref messageError);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return EmrToolkitSyncResultADO.Fail(!string.IsNullOrWhiteSpace(messageError) ? messageError
                        : Describe(ErrorSource.Connection, "Lấy token EMR Toolkit thất bại", null));
                }

                EmrToolkitSyncResultADO result = this.Execute(connection, token, payload, request, serviceReqCode, sereServId);

                //Token co the bi cong huy truoc han -> lay lai token moi va gui lai dung 1 lan
                if (result != null && result.Unauthorized)
                {
                    LogSystem.Warn("EMRTOOLKIT: token bi tu choi (401), dang ky lai token va gui lai. Ma phieu: " + serviceReqCode);
                    token = this.GetToken(branchId, connection, true, ref messageError);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        return EmrToolkitSyncResultADO.Fail(!string.IsNullOrWhiteSpace(messageError) ? messageError
                            : Describe(ErrorSource.Connection, "Lấy lại token EMR Toolkit thất bại", null));
                    }
                    result = this.Execute(connection, token, payload, request, serviceReqCode, sereServId);
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error("EMRTOOLKIT: day ket qua that bai. Ma phieu: " + serviceReqCode, ex);
                return EmrToolkitSyncResultADO.Fail(Describe("Đẩy kết quả lên cổng EMR Toolkit thất bại", ex));
            }
        }

        /// <summary>Hai buoc cua mot lan day: ma hoa payload roi import</summary>
        private EmrToolkitSyncResultADO Execute(EmrToolkitConnectionADO connection, string token,
            object payload, EmrToolkitSubmitRequestADO request, string serviceReqCode, long sereServId)
        {
            try
            {
                string logTag = string.Format("Ma phieu: {0}; SereServId: {1}", serviceReqCode, sereServId);
                Stopwatch watchTotal = Stopwatch.StartNew();

                //Buoc 1: ma hoa payload — cong tra ve tham chieu ban ma (DuLieu) va khoa giai ma
                string rawEncrypt;
                bool unauthorized;
                Exception callError;
                string urlEncrypt = connection.BaseUrl + URI_MA_HOA_JSON;

                if (!this.PostJson(connection, urlEncrypt, payload, token, logTag, out rawEncrypt, out unauthorized, out callError))
                {
                    //Message chi dung khi da dang ky lai token ma cong van tu choi (lan gui thu 2)
                    if (unauthorized) return new EmrToolkitSyncResultADO() { Success = false, Unauthorized = true, Message = Describe("Cổng EMR Toolkit từ chối token khi mã hóa dữ liệu", callError) };
                    LogSystem.Error(string.Format("EMRTOOLKIT: [THAT BAI] {0}; buoc ma hoa; DuLieuGui={1}",
                        logTag, EmrToolkitLogUtil.Describe(payload)));
                    return EmrToolkitSyncResultADO.Fail(Describe("Mã hóa dữ liệu trên cổng EMR Toolkit thất bại", callError));
                }

                JObject encrypted = ParseData(rawEncrypt);
                string duLieu = GetValue(encrypted, "DuLieu");
                string keyGiaiMa = GetValue(encrypted, "KeyGiaiMa");

                if (string.IsNullOrWhiteSpace(duLieu) || string.IsNullOrWhiteSpace(keyGiaiMa))
                {
                    //Khong dua phan hoi tho vao cot mo ta: phan hoi buoc ma hoa co the chua khoa giai ma
                    return EmrToolkitSyncResultADO.Fail(Describe(ErrorSource.Partner, "Cổng EMR Toolkit báo mã hóa thành công nhưng không trả về DuLieu/KeyGiaiMa",
                        DescribeError(rawEncrypt, null)));
                }

                //Buoc 2: import ban ma
                request.DuLieu = duLieu;
                request.KeyGiaiMa = keyGiaiMa;

                string rawSubmit;
                string urlSubmit = connection.BaseUrl + URI_LAB_RESULT_SUBMIT;

                if (!this.PostJson(connection, urlSubmit, request, token, logTag, out rawSubmit, out unauthorized, out callError))
                {
                    if (unauthorized) return new EmrToolkitSyncResultADO() { Success = false, Unauthorized = true, Message = Describe("Cổng EMR Toolkit từ chối token khi import kết quả", callError) };
                    LogSystem.Error(string.Format("EMRTOOLKIT: [THAT BAI] {0}; buoc import; DuLieuGui={1}",
                        logTag, EmrToolkitLogUtil.Describe(payload)));
                    return EmrToolkitSyncResultADO.Fail(Describe("Import kết quả lên cổng EMR Toolkit thất bại", callError));
                }

                JObject submitted = ParseData(rawSubmit);
                string recordId = GetValue(submitted, "RecordId");
                long? validUntil = ToTimeNumber(GetValue(submitted, "ValidUntil"));

                watchTotal.Stop();
                LogSystem.Info(string.Format("EMRTOOLKIT: [KET QUA] {0}; RecordId={1}; ValidUntil={2}; Tong {3} ms",
                    logTag, recordId, validUntil, watchTotal.ElapsedMilliseconds));

                if (string.IsNullOrWhiteSpace(recordId))
                {
                    return EmrToolkitSyncResultADO.Fail(Describe(ErrorSource.Partner, "Cổng EMR Toolkit báo import thành công nhưng không trả về RecordId",
                        DescribeError(rawSubmit, EmrToolkitLogUtil.DescribeRaw(rawSubmit))));
                }

                return EmrToolkitSyncResultADO.Ok(recordId, validUntil);
            }
            catch (Exception ex)
            {
                LogSystem.Error("EMRTOOLKIT: goi cong that bai. Ma phieu: " + serviceReqCode, ex);
                //Truoc day moi loi deu ghi "Khong ket noi duoc cong" ke ca loi xu ly cua HIS -> phan loai lai theo exception
                return EmrToolkitSyncResultADO.Fail(Describe("Gọi cổng EMR Toolkit thất bại", ex));
            }
        }

        #region Token

        private string GetToken(long branchId, EmrToolkitConnectionADO connection, bool forceRefresh, ref string messageError)
        {
            try
            {
                lock (tokenLocker)
                {
                    if (!forceRefresh && tokenByBranch.ContainsKey(branchId))
                    {
                        TokenADO cached = tokenByBranch[branchId];
                        if (cached != null && !string.IsNullOrWhiteSpace(cached.Token) && cached.ExpireTime > DateTime.Now)
                        {
                            return cached.Token;
                        }
                    }

                    TokenADO tokenADO = this.RegisToken(connection, ref messageError);
                    if (tokenADO == null) return null;

                    tokenByBranch[branchId] = tokenADO;
                    return tokenADO.Token;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = Describe("Lấy token EMR Toolkit thất bại", ex);
                return null;
            }
        }

        private TokenADO RegisToken(EmrToolkitConnectionADO connection, ref string messageError)
        {
            try
            {
                var request = new { TenDangNhap = connection.Username, MatKhau = connection.Password };

                //KHONG log mat khau
                LogSystem.Info(string.Format("EMRTOOLKIT: dang nhap {0}; TenDangNhap={1}",
                    connection.BaseUrl + URI_CREATE_TOKEN, connection.Username));

                string raw;
                bool unauthorized;
                Exception callError;
                if (!this.PostJson(connection, connection.BaseUrl + URI_CREATE_TOKEN, request, null,
                    "Dang nhap cong", out raw, out unauthorized, out callError))
                {
                    //Cong tu choi dang nhap (HTTP 401/403 hoac Success=false) = tai khoan/mat khau khai trong cau hinh chua dung;
                    //loi ket noi / HTTP 5xx giu nguyen phan loai cua lan goi
                    IntegrationException known = callError as IntegrationException;
                    bool isRejected = unauthorized || (known != null && known.ErrorSource == ErrorSource.Partner && known.StatusCode == 0);
                    messageError = isRejected
                        ? Describe(ErrorSource.Config, "Đăng nhập cổng EMR Toolkit thất bại: kiểm tra tài khoản, mật khẩu EMR Toolkit trong khóa HIS.Desktop.Plugins.EmrToolKit.ConnectionInfo",
                            known != null ? known.Message : DescribeError(raw, null))
                        : Describe("Đăng nhập cổng EMR Toolkit thất bại", callError);
                    LogSystem.Warn("EMRTOOLKIT: dang nhap that bai. " + messageError);
                    return null;
                }

                JObject data = ParseData(raw);
                string token = GetValue(data, "Token");
                if (string.IsNullOrWhiteSpace(token))
                {
                    //Khong dua phan hoi tho vao cot mo ta: phan hoi dang nhap chua token
                    messageError = Describe(ErrorSource.Partner, "Cổng EMR Toolkit báo đăng nhập thành công nhưng không trả về Token", DescribeError(raw, null));
                    return null;
                }

                TokenADO result = new TokenADO();
                result.Token = token;
                result.MaCskcb = GetValue(data, "MaCSKCB");
                result.ExpireTime = ResolveExpireTime(GetValue(data, "DayExpired"));
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = Describe("Đăng nhập cổng EMR Toolkit thất bại", ex);
                return null;
            }
        }

        /// <summary>Han dung token: theo DayExpired cua cong, tru bot buffer; khong doc duoc thi dung mac dinh</summary>
        private static DateTime ResolveExpireTime(string dayExpired)
        {
            try
            {
                DateTime parsed;
                if (!string.IsNullOrWhiteSpace(dayExpired)
                    && DateTime.TryParse(dayExpired, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                {
                    DateTime result = parsed.AddSeconds(-EXPIRE_BUFFER_SECOND);
                    //Cong tra han qua xa hoac da qua -> van gioi han trong mot gio de con dang ky lai
                    if (result > DateTime.Now && result < DateTime.Now.AddDays(1)) return result;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return DateTime.Now.AddSeconds(DEFAULT_EXPIRE_SECOND - EXPIRE_BUFFER_SECOND);
        }

        #endregion

        #region HTTP

        /// <summary>
        /// POST mot body json. rawResponse luon duoc gan noi dung tra ve (ke ca khi loi) de phuc vu log.
        /// unauthorized = true khi cong tra 401/403 -> caller dang ky lai token.
        ///
        /// Ghi nhat ky ca chieu gui va chieu nhan de doi soat voi cong:
        ///   [GUI]  url, du lieu gui (da che truong dinh danh)
        ///   [NHAN] url, ma HTTP, thoi gian goi, phan hoi (da che)
        /// </summary>
        /// <param name="logTag">Nhan de tra cuu nhat ky, thuong la ma phieu</param>
        /// <param name="callError">vCong 62522: loi cua lan goi da gan nguon (HTTP / Success=false / ket noi), null khi thanh cong</param>
        private bool PostJson(EmrToolkitConnectionADO connection, string url, object body, string token,
            string logTag, out string rawResponse, out bool unauthorized, out Exception callError)
        {
            rawResponse = null;
            unauthorized = false;
            callError = null;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(connection.TimeoutSecond);

                    string json = JsonConvert.SerializeObject(body);

                    LogSystem.Info(string.Format("EMRTOOLKIT: [GUI] {0}; POST {1}; DuLieuGui={2}",
                        logTag, url, EmrToolkitLogUtil.Describe(body)));

                    Stopwatch watch = Stopwatch.StartNew();

                    using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json"))
                    using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url))
                    {
                        request.Content = content;
                        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (!string.IsNullOrEmpty(token))
                        {
                            request.Headers.TryAddWithoutValidation(HEADER_TOKEN_CODE, token);
                        }

                        HttpResponseMessage response = client.SendAsync(request).Result;
                        rawResponse = response.Content != null ? response.Content.ReadAsStringAsync().Result : null;
                        int status = (int)response.StatusCode;
                        watch.Stop();

                        LogSystem.Info(string.Format("EMRTOOLKIT: [NHAN] {0}; POST {1}; HTTP {2}; {3} ms; PhanHoi={4}",
                            logTag, url, status, watch.ElapsedMilliseconds, EmrToolkitLogUtil.DescribeRaw(rawResponse)));

                        if (status == 401 || status == 403)
                        {
                            unauthorized = true;
                            callError = IntegrationHttpError.FromStatus(PARTNER, url, status, response.ReasonPhrase, DescribeError(rawResponse, null));
                            LogSystem.Warn(string.Format("EMRTOOLKIT: {0}; POST {1} tra ve HTTP {2}", logTag, url, status));
                            return false;
                        }

                        if (!response.IsSuccessStatusCode)
                        {
                            //Uu tien truong Message cua cong; khong co thi lay phan hoi da che truong nhay cam
                            callError = IntegrationHttpError.FromStatus(PARTNER, url, status, response.ReasonPhrase,
                                DescribeError(rawResponse, EmrToolkitLogUtil.DescribeRaw(rawResponse)));
                            LogSystem.Error(string.Format("EMRTOOLKIT: {0}; POST {1} loi HTTP {2}. Message={3}",
                                logTag, url, status, DescribeError(rawResponse, "")));
                            return false;
                        }

                        //Cong van tra HTTP 200 kem Success=false khi nghiep vu that bai
                        JObject parsed = ParseJson(rawResponse);
                        if (parsed != null && parsed["Success"] != null && !IsTrue(parsed["Success"]))
                        {
                            string partnerCode = GetValue(parsed, "Code");
                            string partnerMessage = GetValue(parsed, "Message");
                            callError = new IntegrationException(ErrorSource.Partner, PARTNER, string.Format("EMR Toolkit trả về lỗi ({0}){1}: {2}",
                                url,
                                !string.IsNullOrWhiteSpace(partnerCode) ? " - mã " + partnerCode : "",
                                !string.IsNullOrWhiteSpace(partnerMessage) ? partnerMessage : "không kèm mô tả lỗi"));
                            LogSystem.Error(string.Format("EMRTOOLKIT: {0}; POST {1} tra ve Success=false. Message={2}",
                                logTag, url, partnerMessage));
                            return false;
                        }

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(string.Format("EMRTOOLKIT: {0}; PostJson loi. Url={1}", logTag, url), ex);
                callError = IntegrationHttpError.WrapCall(ex, PARTNER, url);
                return false;
            }
        }

        #endregion

        #region Tien ich doc phan hoi

        /// <summary>
        /// Cong boc du lieu trong lop Output { Success, Message, Code, Data }.
        ///
        /// Data cua api/LabResult/Submit la MANG — moi dich vu trong payload tra ve 1 phan tu
        /// { RecordId, ValidUntil } (tai lieu API_LabResult_LienThong_HISPRO). Moi lan day cua
        /// HIS chi gom 1 dich vu nen lay phan tu dau. api/EMR/MaHoaJson van tra object don,
        /// nen ham nay nhan ca hai dang.
        /// </summary>
        private static JObject ParseData(string raw)
        {
            try
            {
                JObject parsed = ParseJson(raw);
                if (parsed == null) return null;

                JToken data = parsed["Data"];
                if (data == null) return null;

                JArray array = data as JArray;
                if (array != null)
                {
                    return array.Count > 0 ? array[0] as JObject : null;
                }

                return data as JObject;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private static JObject ParseJson(string raw)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(raw)) return null;

                JToken token = JToken.Parse(raw);
                if (token.Type == JTokenType.Array)
                {
                    JArray array = (JArray)token;
                    if (array.Count == 0) return null;
                    token = array[0];
                }
                return token as JObject;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private static string GetValue(JObject obj, string name)
        {
            try
            {
                if (obj == null) return null;
                JToken value = obj[name];
                return value != null ? value.ToString() : null;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private static bool IsTrue(JToken token)
        {
            try
            {
                bool value;
                return token != null && bool.TryParse(token.ToString(), out value) && value;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return false;
            }
        }

        /// <summary>Lay truong Message cua cong lam ly do that bai, khong co thi dung mo ta mac dinh</summary>
        private static string DescribeError(string raw, string defaultMessage)
        {
            try
            {
                string message = GetValue(ParseJson(raw), "Message");
                return !string.IsNullOrWhiteSpace(message) ? message : defaultMessage;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return defaultMessage;
            }
        }

        /// <summary>Doi chuoi thoi gian ISO cua cong sang dang so yyyyMMddHHmmss cua HIS</summary>
        private static long? ToTimeNumber(string isoTime)
        {
            try
            {
                DateTime parsed;
                if (string.IsNullOrWhiteSpace(isoTime)) return null;

                if (!DateTime.TryParse(isoTime, CultureInfo.InvariantCulture,
                        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out parsed))
                {
                    return null;
                }

                return Convert.ToInt64(parsed.ToLocalTime().ToString("yyyyMMddHHmmss"));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        /// <summary>
        /// vCong 62522: ly do that bai gan nhan nguon loi "[NGUON LOI → lien he] buoc: chi tiet" de nguoi xem
        /// EMR_TOOLKIT_DESC biet loi do ket noi, cau hinh tai vien, phia cong EMR Toolkit hay do HIS.
        /// Nguon lay tu exception (IntegrationException do PostJson dung, hoac exception thuong -> tu phan loai).
        /// </summary>
        private static string Describe(string step, Exception error)
        {
            try
            {
                if (error == null) return Describe(ErrorSource.Software, step, null);
                IntegrationException known = error as IntegrationException;
                string detail = known != null ? known.Message : IntegrationErrorClassifier.GetDetail(error);
                return Describe(IntegrationErrorClassifier.Classify(error), step, detail);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return Truncate(step);
            }
        }

        /// <summary>vCong 62522: ly do that bai voi nguon loi da biet chac</summary>
        private static string Describe(ErrorSource source, string step, string detail)
        {
            try
            {
                string text = string.IsNullOrWhiteSpace(detail) ? step : step + ": " + detail.Trim();
                return Truncate(IntegrationErrorMessage.TagText(source, PARTNER, text));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return Truncate(step);
            }
        }

        /// <summary>Cat do dai truoc khi ghi vao cot mo ta (VARCHAR2 1000)</summary>
        internal static string Truncate(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message)) return message;
                return message.Length <= MAX_MESSAGE_LENGTH ? message : message.Substring(0, MAX_MESSAGE_LENGTH);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return message;
            }
        }

        #endregion
    }
}
