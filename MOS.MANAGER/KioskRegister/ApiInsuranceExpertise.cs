using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using System.Web;
using MOS.MANAGER.Base.IntegrationError;

namespace MOS.MANAGER.KioskRegister
{
    public class ApiInsuranceExpertise
    {
        static LoginResultLDO plv = null;
        ResultHistoryLDO result;
        private string maKetQua;

        #region vCong 62522: phan loai nguon loi tra cuu the BHYT

        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bhxh;
        private const string HEADLINE_LOGIN = "Đăng nhập cổng giám định BHXH để tra cứu thẻ BHYT thất bại";
        private const string HEADLINE_CHECK = "Tra cứu thẻ BHYT trên cổng giám định BHXH thất bại";

        /// <summary>Loi dang nhap (da phan loai) cua lan RegisToken gan nhat trong doi tuong nay</summary>
        private string loginError;

        /// <summary>
        /// Thong bao loi da phan loai nguon (khong ket noi duoc, dang nhap that bai, cong tra loi, phan hoi sai dinh dang)
        /// cua lan tra cuu gan nhat. Null khi cong tra ve ket qua kiem tra the (ket qua the nam o ResultHistoryLDO.message).
        /// </summary>
        public string ErrorMessage { get; private set; }

        /// <summary>Dia chi API de dua vao thong bao (khong kem query: query cua cong chua token/mat khau)</summary>
        private static string JoinUrl(string baseAddress, string api)
        {
            string b = (baseAddress ?? "").Trim().TrimEnd('/');
            string a = (api ?? "").Trim().TrimStart('/');
            int q = a.IndexOf('?');
            if (q >= 0) a = a.Substring(0, q);
            return b + "/" + a;
        }

        private string SetError(string message)
        {
            if (!String.IsNullOrWhiteSpace(message))
            {
                this.ErrorMessage = message;
                LogSystem.Warn("Tra cuu the BHYT (vCong62522): " + message);
            }
            return message;
        }

        /// <summary>
        /// Mo ta ket qua kiem tra the theo ma ket qua cua cong, giu nguyen van cau cua cong:
        /// 401 = tai khoan ket noi cau hinh tai vien; 100/101 = loi phia cong; con lai = ket qua nghiep vu ve the / thong tin nguoi benh.
        /// </summary>
        private string DescribeCardResult(string maKetQuaThe, string text, string ghiChu)
        {
            string code = (maKetQuaThe ?? "").Trim();
            string raw = !String.IsNullOrWhiteSpace(text) ? text.Trim() : (!String.IsNullOrWhiteSpace(ghiChu) ? ghiChu.Trim() : "Cổng trả về mã kết quả " + code);
            string note = !String.IsNullOrWhiteSpace(ghiChu) && !raw.Contains(ghiChu.Trim()) ? ghiChu.Trim() : null;
            string detail = "Mã " + code + ": " + raw + (note != null ? " (" + note + ")" : "");
            if (code == "401")
            {
                return this.SetError(IntegrationErrorMessage.LoginError(PARTNER, detail));
            }
            if (code == "100" || code == "101")
            {
                return this.SetError(IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE_CHECK, detail));
            }
            if (code == "205")
            {
                return IntegrationErrorMessage.Build(ErrorSource.Business, PARTNER,
                    "Cổng giám định BHXH báo thông tin tra cứu thẻ (mã thẻ, họ tên, ngày sinh) sai định dạng: " + raw + " (mã " + code + ")", note);
            }
            //Ma ket qua nghiep vu ve the (het han, bao giam, sai ho ten/ngay sinh, khong thay the...): khong phai loi he thong
            return IntegrationErrorMessage.Build(ErrorSource.Business, PARTNER,
                "Kết quả kiểm tra thẻ BHYT trên cổng giám định BHXH: " + raw + " (mã " + code + ")", note);
        }

        #endregion
        //public string ApiEgw;
        //private static List<IPAddress> GetIPInternet()
        //{
        //    List<IPAddress> localIP = new List<IPAddress>();
        //    using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0))
        //    {
        //        socket.Connect("8.8.8.8", 65530);
        //        IPEndPoint endPoint = socket.LocalEndPoint as IPEndPoint;
        //        localIP.Add(IPAddress.Parse(endPoint.Address.ToString()));
        //    }
        //    Inventec.Common.Logging.LogSystem.Error(LogUtil.TraceData("IP internet lay duoc:  ", localIP));
        //    return localIP;
        //}

        private string ConvertStringToMD5(string password)
        {
            string s_PasswordMD5 = string.Empty;
            try
            {
                byte[] encodedPassword = new UTF8Encoding().GetBytes(password);
                byte[] hash = ((HashAlgorithm)CryptoConfig.CreateFromName("MD5")).ComputeHash(encodedPassword);
                s_PasswordMD5 = BitConverter.ToString(hash).Replace("-", string.Empty);
            }
            catch (Exception)
            {
                LogSystem.Error("Lỗi khi convert chuỗi sang dạng mã hóa md5.");
            }
            return s_PasswordMD5;
        }

        public async Task RegisToken(string loginname, string password, string addressBase)
        {
            try
            {
                try
                {
                    Inventec.Common.Logging.LogSystem.Debug("RegisToken.1");
                    ServicePointManager
                 .ServerCertificateValidationCallback +=
                 (sender, cert, chain, sslPolicyErrors) => true;
                    Inventec.Common.Logging.LogSystem.Debug("RegisToken.2");
                }
                catch (Exception exx)
                {
                    LogSystem.Warn("ServicePointManager.ServerCertificateValidationCallback error:", exx);
                }

                //var adrr = new RebindingHandler(GetIPInternet());
                //using (var client = new HttpClient(adrr))
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                using (var client = new HttpClient())
                {
                    Inventec.Common.Logging.LogSystem.Error("Bat dau HttpClient ");
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.BaseAddress = new Uri(addressBase);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var values = new Dictionary<string, string>
                        {
                           { "username", loginname },
                           { "password", ConvertStringToMD5(password) }
                        };
                    var content = new FormUrlEncodedContent(values);

                    Inventec.Common.Logging.LogSystem.Error("Bat dau PostAsync HttpResponseMessage ");
                    HttpResponseMessage response = await client.PostAsync("api/token/take", content);

                    Inventec.Common.Logging.LogSystem.Error("Ket thuc PostAsync HttpResponseMessage");
                    if (response.IsSuccessStatusCode)
                    {
                        plv = response.Content.ReadAsAsync<LoginResultLDO>().Result;
                    }
                    else
                    {
                        LogSystem.Error("Dang nhap That Bai >>>> :" + content);
                        //vCong 62522: cong tra HTTP loi khi dang nhap (401/403 = tai khoan, 5xx = phia cong)
                        this.loginError = IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, JoinUrl(addressBase, "api/token/take"), response), PARTNER, null, HEADLINE_LOGIN);
                    }
                }
            }
            catch (TaskCanceledException tex)
            {
                // Timeout cụ thể
                LogSystem.Error("❌ Request bị timeout: " + tex.ToString());
                this.loginError = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(tex, PARTNER, JoinUrl(addressBase, "api/token/take")), PARTNER, null, HEADLINE_LOGIN);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Dang nhap That Bai >>>> :" + ex);
                this.loginError = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, JoinUrl(addressBase, "api/token/take")), PARTNER, null, HEADLINE_LOGIN);
            }
            if (plv.maKetQua == "401")
            {
                LogSystem.Warn("Dang ky token that bai");
                this.loginError = IntegrationErrorMessage.LoginError(PARTNER, "Mã 401: cổng từ chối tài khoản đăng nhập");
            }
        }

        public async Task<ResultHistoryLDO> CheckHistoryBHXH(string ApiEgw, string loginname, string password, string addressBase, CheckHistoryLDO dataCheck)
        {
            try
            {
                result = new ResultHistoryLDO();
                var expires_in = plv != null ? Convert.ToDateTime(plv.APIKey.expires_in) : DateTime.MinValue;

                if (plv == null || DateTime.Now >= expires_in || maKetQua == "401")
                {
                    await RegisToken(loginname, password, addressBase);
                }
                if (plv.maKetQua == "401")
                {
                    result.ketQuaDangKyTocken = "401";
                    //vCong 62522: tai khoan ket noi cong bi tu choi -> bao ro cho ki-ot thay vi de trong
                    result.message = this.SetError(this.loginError ?? IntegrationErrorMessage.LoginError(PARTNER, "Mã 401: cổng từ chối tài khoản đăng nhập"));
                }
                else
                {

                    var key = plv.APIKey;
                    //var adrr = new RebindingHandler(GetIPInternet());
                    //using (var client = new HttpClient(adrr))
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                    using (var client = new HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(60);

                        client.BaseAddress = new Uri(addressBase);//"https://egw.baohiemxahoi.gov.vn");
                        client.DefaultRequestHeaders.Accept.Clear();
                        client
                            .DefaultRequestHeaders
                            .Accept
                            .Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        string data2 = string.Format("token={0}&id_token={1}&username={2}&password={3}", key.access_token, key.id_token, loginname, ConvertStringToMD5(password));

                        var data = new Dictionary<string, string>
{
    { "maThe", dataCheck.maThe },
    { "hoTen", dataCheck.hoTen },
    { "ngaySinh", dataCheck.ngaySinh },
    { "cccdCb", dataCheck.cccdCb },
    { "hoTenCb", dataCheck.hoTenCb },
};

                        var content = new FormUrlEncodedContent(data);
                        Inventec.Common.Logging.LogSystem.Debug(data2);
                        HttpResponseMessage response2 = await client.PostAsJsonAsync((ApiEgw ?? "api/egw/KQNhanLichSuKCB2019") + "?" + data2, dataCheck);
                        if (response2.IsSuccessStatusCode)
                        {
                            string rsLichSu = response2.Content.ReadAsStringAsync().Result;
                            try
                            {
                                result = (ResultHistoryLDO)JsonConvert.DeserializeObject<ResultHistoryLDO>(rsLichSu);

                                result.JsonBHYT = rsLichSu;
                                #region ----------------- Gan mess -------------

                                if (result.maKetQua == "000")
                                {
                                    result.success = true;
                                }
                                else if (result.maKetQua == "001")
                                {
                                    result.message = "Thẻ do BHXH Bộ Quốc Phòng quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân";
                                }
                                else if (result.maKetQua == "002")
                                {
                                    result.message = "Thẻ do BHXH Bộ Công An quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân";
                                }
                                else if (result.maKetQua == "003")
                                {
                                    result.message = "Thẻ cũ hết giá trị sử dụng nhưng đã được cấp thẻ mới";
                                }
                                else if (result.maKetQua == "004")
                                {
                                    result.message = "Thẻ cũ còn giá trị sử dụng nhưng đã được cấp thẻ mới";
                                }
                                else if (result.maKetQua == "010")
                                {
                                    result.message = "Thẻ hết giá trị sử dụng";
                                }
                                else if (result.maKetQua == "051")
                                {
                                    result.message = "Mã thẻ không đúng";
                                }
                                else if (result.maKetQua == "052")
                                {
                                    result.message = "Mã tỉnh cấp thẻ(kí tự thứ 4, 5 của mã thẻ) không đúng";
                                }
                                else if (result.maKetQua == "053")
                                {
                                    result.message = "Mã quyền lợi thẻ(kí tự thứ 3 của mã thẻ) không đúng";
                                }
                                else if (result.maKetQua == "050")
                                {
                                    result.message = "Không thấy thông tin thẻ bhyt";
                                }
                                else if (result.maKetQua == "060")
                                {
                                    result.message = "Thẻ sai họ tên";
                                }
                                else if (result.maKetQua == "061")
                                {
                                    result.message = "Thẻ sai họ tên(đúng kí tự đầu)";
                                }
                                else if (result.maKetQua == "070")
                                {
                                    result.message = "Thẻ sai ngày sinh";
                                }
                                else if (result.maKetQua == "100")
                                {
                                    result.message = "Lỗi khi lấy dữ liệu số thẻ";
                                }
                                else if (result.maKetQua == "101")
                                {
                                    result.message = "Lỗi server";
                                }
                                else if (result.maKetQua == "110")
                                {
                                    result.message = "Thẻ đã thu hồi";
                                }
                                else if (result.maKetQua == "120")
                                {
                                    result.message = "Thẻ đã báo giảm";
                                }
                                else if (result.maKetQua == "121")
                                {
                                    result.message = "Thẻ đã báo giảm. Giảm chuyển ngoại tỉnh";
                                }
                                else if (result.maKetQua == "122")
                                {
                                    result.message = "Thẻ đã báo giảm. Giảm chuyển nội tỉnh";
                                }
                                else if (result.maKetQua == "123")
                                {
                                    result.message = "Thẻ đã báo giảm. Thu hồi do tăng lại cùng đơn vị";
                                }
                                else if (result.maKetQua == "124")
                                {
                                    result.message = "Thẻ đã báo giảm. Ngừng tham gia";
                                }
                                else if (result.maKetQua == "130")
                                {
                                    result.message = "Trẻ em không xuất trình thẻ";
                                }
                                else if (result.maKetQua == "205")
                                {
                                    result.message = "Lỗi sai định dạng tham số truyền vào";
                                }
                                else if (result.maKetQua == "401")
                                {
                                    result.message = "Lỗi xác thực tài khoản";
                                }

                                //vCong 62522: tach ket qua the (du lieu) / loi cong / tai khoan, thay cho tien to chung "Lỗi hệ thống BHYT"
                                if (result.maKetQua != "000" && (!String.IsNullOrWhiteSpace(result.message) || !String.IsNullOrWhiteSpace(result.maKetQua)))
                                {
                                    result.message = this.DescribeCardResult(result.maKetQua, result.message, result.ghiChu);
                                }

                                maKetQua = result.maKetQua;
                                #endregion
                            }
                            catch (Exception ex)
                            {
                                LogSystem.Warn(ex);
                                result = null;
                                this.SetError(IntegrationErrorMessage.FromException(IntegrationHttpError.ParseError(PARTNER, JoinUrl(addressBase, ApiEgw ?? "api/egw/KQNhanLichSuKCB2019"), rsLichSu, ex), PARTNER, null, HEADLINE_CHECK));
                            }
                        }
                        else
                        {
                            //vCong 62522: truoc day HTTP loi thi tra ket qua rong, khong bao gi
                            result.message = this.SetError(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, JoinUrl(addressBase, ApiEgw ?? "api/egw/KQNhanLichSuKCB2019"), response2), PARTNER, null, HEADLINE_CHECK));
                        }
                    }
                }
            }
            catch (TaskCanceledException tex)
            {
                // Timeout cụ thể
                LogSystem.Error("❌ Request bị timeout: " + tex.ToString());
                this.SetCallError(tex, ApiEgw, addressBase);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Dang nhap That Bai >>>> :" + ex);
                this.SetCallError(ex, ApiEgw, addressBase);
            }
            return result;
        }

        /// <summary>
        /// vCong 62522: loi phat sinh khi tra cuu (ket noi, het thoi gian cho, dang nhap that bai lam plv null...).
        /// Gan vao ErrorMessage va ResultHistoryLDO.message (ki-ot hien TEN_KQ) neu chua co.
        /// </summary>
        private void SetCallError(Exception ex, string apiEgw, string addressBase)
        {
            try
            {
                string msg;
                if (plv == null || plv.APIKey == null)
                {
                    msg = this.loginError ?? IntegrationErrorMessage.LoginError(PARTNER, "Cổng không trả về mã xác thực (token)");
                }
                else
                {
                    msg = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, JoinUrl(addressBase, apiEgw ?? "api/egw/KQNhanLichSuKCB2019")), PARTNER, null, HEADLINE_CHECK);
                }
                this.SetError(msg);
                if (result != null && String.IsNullOrWhiteSpace(result.message))
                {
                    result.message = msg;
                }
            }
            catch (Exception e)
            {
                LogSystem.Error(e);
            }
        }


        //public async Task<ResultHistoryLDO> CheckHistoryBHXH(string ApiEgw, string loginname, string password, string addressBase, CheckHistoryLDO dataCheck)
        //{
        //    result = new ResultHistoryLDO();
        //    var expires_in = plv != null ? Convert.ToDateTime(plv.APIKey.expires_in) : DateTime.MinValue;
        //    if (plv == null || DateTime.Now >= expires_in || maKetQua == "401")
        //    {
        //        await RegisToken(loginname, password, addressBase);
        //    }
        //    if (plv.maKetQua == "401")
        //    {
        //        result.ketQuaDangKyTocken = "401";
        //    }
        //    else
        //    {
        //        var key = plv.APIKey;
        //        using (var client = new HttpClient())
        //        {
        //            client.BaseAddress = new Uri(addressBase);//"https://egw.baohiemxahoi.gov.vn");
        //            client.DefaultRequestHeaders.Accept.Clear();
        //            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
        //            string data2 = string.Format("token={0}&id_token={1}&username={2}&password={3}", key.access_token, key.id_token, loginname, ConvertStringToMD5(password));
        //            Inventec.Common.Logging.LogSystem.Debug(data2);
        //            HttpResponseMessage response2 = null;
        //            try
        //            {
        //                var url = (ApiEgw) + "?" + data2;
        //                var form = new FormUrlEncodedContent(new[]
        //                {
        //                        new KeyValuePair<string, string>("maThe", dataCheck.maThe),
        //                        new KeyValuePair<string, string>("hoTen", dataCheck.hoTen),
        //                        new KeyValuePair<string, string>("ngaySinh", dataCheck.ngaySinh),
        //                        new KeyValuePair<string, string>("cccdCb", dataCheck.cccdCb),
        //                        new KeyValuePair<string, string>("hoTenCb", dataCheck.hoTenCb)
        //                });
        //                response2 = await client.PostAsync(url, form);
        //                LogSystem.Debug("URL BHXH: " + url);
        //            }
        //            catch (Exception ex)
        //            {
        //                LogSystem.Warn("Loi khi goi API: ", ex);
        //            }
        //            if (response2.IsSuccessStatusCode)
        //            {
        //                string rsLichSu = response2.Content.ReadAsStringAsync().Result;
        //                try
        //                {
        //                    result = (ResultHistoryLDO)JsonConvert.DeserializeObject<ResultHistoryLDO>(rsLichSu);
        //                    result.JsonBHYT = rsLichSu;
        //                    #region ----------------- Gan mess -------------
        //                    if (result.maKetQua == "000")
        //                    {
        //                        result.success = true;
        //                    }
        //                    else if (result.maKetQua == "001")
        //                    {
        //                        result.message = "Thẻ do BHXH Bộ Quốc Phòng quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân";
        //                    }
        //                    else if (result.maKetQua == "002")
        //                    {
        //                        result.message = "Thẻ do BHXH Bộ Công An quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân";
        //                    }
        //                    else if (result.maKetQua == "003")
        //                    {
        //                        result.message = "Thẻ cũ hết giá trị sử dụng nhưng đã được cấp thẻ mới";
        //                    }
        //                    else if (result.maKetQua == "004")
        //                    {
        //                        result.message = "Thẻ cũ còn giá trị sử dụng nhưng đã được cấp thẻ mới";
        //                    }
        //                    else if (result.maKetQua == "010")
        //                    {
        //                        result.message = "Thẻ hết giá trị sử dụng";
        //                    }
        //                    else if (result.maKetQua == "051")
        //                    {
        //                        result.message = "Mã thẻ không đúng";
        //                    }
        //                    else if (result.maKetQua == "052")
        //                    {
        //                        result.message = "Mã tỉnh cấp thẻ(kí tự thứ 4, 5 của mã thẻ) không đúng";
        //                    }
        //                    else if (result.maKetQua == "053")
        //                    {
        //                        result.message = "Mã quyền lợi thẻ(kí tự thứ 3 của mã thẻ) không đúng";
        //                    }
        //                    else if (result.maKetQua == "050")
        //                    {
        //                        result.message = "Không thấy thông tin thẻ bhyt";
        //                    }
        //                    else if (result.maKetQua == "060")
        //                    {
        //                        result.message = "Thẻ sai họ tên";
        //                    }
        //                    else if (result.maKetQua == "061")
        //                    {
        //                        result.message = "Thẻ sai họ tên(đúng kí tự đầu)";
        //                    }
        //                    else if (result.maKetQua == "070")
        //                    {
        //                        result.message = "Thẻ sai ngày sinh";
        //                    }
        //                    else if (result.maKetQua == "100")
        //                    {
        //                        result.message = "Lỗi khi lấy dữ liệu số thẻ";
        //                    }
        //                    else if (result.maKetQua == "101")
        //                    {
        //                        result.message = "Lỗi server";
        //                    }
        //                    else if (result.maKetQua == "110")
        //                    {
        //                        result.message = "Thẻ đã thu hồi";
        //                    }
        //                    else if (result.maKetQua == "120")
        //                    {
        //                        result.message = "Thẻ đã báo giảm";
        //                    }
        //                    else if (result.maKetQua == "121")
        //                    {
        //                        result.message = "Thẻ đã báo giảm. Giảm chuyển ngoại tỉnh";
        //                    }
        //                    else if (result.maKetQua == "122")
        //                    {
        //                        result.message = "Thẻ đã báo giảm. Giảm chuyển nội tỉnh";
        //                    }
        //                    else if (result.maKetQua == "123")
        //                    {
        //                        result.message = "Thẻ đã báo giảm. Thu hồi do tăng lại cùng đơn vị";
        //                    }
        //                    else if (result.maKetQua == "124")
        //                    {
        //                        result.message = "Thẻ đã báo giảm. Ngừng tham gia";
        //                    }
        //                    else if (result.maKetQua == "130")
        //                    {
        //                        result.message = "Trẻ em không xuất trình thẻ";
        //                    }
        //                    else if (result.maKetQua == "205")
        //                    {
        //                        result.message = "Lỗi sai định dạng tham số truyền vào";
        //                    }
        //                    else if (result.maKetQua == "401")
        //                    {
        //                        result.message = "Lỗi xác thực tài khoản";
        //                    }
        //                    if (!String.IsNullOrWhiteSpace(result.message))
        //                    {
        //                        result.message = "Lỗi hệ thống BHYT: " + result.message;
        //                    }
        //                    maKetQua = result.maKetQua;
        //                    LogSystem.Debug("MaKQ: " + maKetQua);
        //                    #endregion
        //                }
        //                catch (Exception ex)
        //                {
        //                    LogSystem.Warn(ex);
        //                    result = null;
        //                }
        //            }
        //            else
        //            {
        //                int statusCode = response2.StatusCode.GetHashCode();
        //                Inventec.Common.Logging.LogSystem.Info(string.Format("Loi khi goi API: {0}{1}. StatusCode: {2}", addressBase, ApiEgw, statusCode));
        //            }
        //        }
        //    }
        //    return result;
        //}


        //Ham check Vien Can Tho

        public async Task<ResultHistoryLDO> CheckHistory(string ApiEgw, string loginname, string password, string addressBase, CheckHistoryLDO dataCheck)
        {
            return await CheckHistory(ApiEgw, loginname, password, addressBase, dataCheck, null);
        }

        //Ham check Vien Can Tho
        public async Task<ResultHistoryLDO> CheckHistory(string ApiEgw, string loginname, string password, string addressBase, CheckHistoryLDO dataCheck, long? checkCto)
        {
            if (checkCto == 1)
            {
                return await CheckHistoryCTO(loginname, password, addressBase, dataCheck);
            }
            else
            {
                return await CheckHistoryBHXH(ApiEgw, loginname, password, addressBase, dataCheck);
            }
        }

        private async Task<ResultHistoryLDO> CheckHistoryCTO(string loginname, string password, string addressBase, CheckHistoryLDO dataCheck)
        {
            result = new ResultHistoryLDO();
            DataSendCheck ado = new DataSendCheck();
            Inventec.Common.Logging.LogSystem.Info(">>>>>>>>>>>>>>>>>>: " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataCheck), dataCheck));
            ado.hoten = dataCheck.hoTen;
            ado.mathe = dataCheck.maThe;
            ado.hoTenCb = dataCheck.hoTenCb;
            ado.cccdCb = dataCheck.cccdCb;
            string[] dob = dataCheck.ngaySinh.Split('/');
            for (int i = dob.Length - 1; i >= 0; i--)
            {
                ado.ngaysinh += dob[i];
            }

            if (ado.ngaysinh.Length == 4)
            {
                ado.ngaysinh += "0101";
            }

            using (var client = new HttpClient())
            {
                var address = addressBase.Replace("http://", "");

                var uri = address.Split('/').First();
                var api = address.Replace(uri, "");

                client.BaseAddress = new Uri("http://" + uri);
                client.DefaultRequestHeaders.Accept.Clear();

                string datalOGIN = string.Format("USERNAME={0}&PASSWORD={1}", loginname, ConvertStringToMD5(password));
                //string data = Newtonsoft.Json.JsonConvert.SerializeObject(ado);
                //var content = new StringContent(data, Encoding.UTF8, "application/json");
                string data = "mathe=" + ado.mathe + "&hoten=" + HttpUtility.UrlEncode(ado.hoten) + "&ngaysinh=" + ado.ngaysinh;
                string requestedUrl = string.Format("{0}?{1}&{2}", api, datalOGIN, data);
                //string requestedUrl = string.Format("?{0}&{1}", datalOGIN, content);
                Inventec.Common.Logging.LogSystem.Info("requestedUrl: " + requestedUrl);
                HttpResponseMessage responseResult = client.GetAsync(requestedUrl).Result;
                if (responseResult.IsSuccessStatusCode)
                {
                    string rsLichSu = await responseResult.Content.ReadAsStringAsync(); ;
                    Inventec.Common.Logging.LogSystem.Error("KET QUA >>>>>>>>>>>>> :" + rsLichSu);
                    try
                    {
                        result = (ResultHistoryLDO)JsonConvert.DeserializeObject<ResultHistoryLDO>(rsLichSu);

                        result.JsonBHYT = rsLichSu;
                        #region ----------------- Gan mess -------------

                        if (result.maKetQua == "000")
                        {
                            result.success = true;
                        }
                        else if (result.maKetQua == "001")
                        {
                            result.message = "Thẻ do BHXH Bộ Quốc Phòng quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân";
                        }
                        else if (result.maKetQua == "002")
                        {
                            result.message = "Thẻ do BHXH Bộ Công An quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân";
                        }
                        else if (result.maKetQua == "003")
                        {
                            result.message = "Thẻ cũ hết giá trị sử dụng nhưng đã được cấp thẻ mới";
                        }
                        else if (result.message == "004")
                        {
                            result.message = "Thẻ cũ còn giá trị sử dụng nhưng đã được thẻ mới";
                        }
                        else if (result.maKetQua == "010")
                        {
                            result.message = "Thẻ hết giá trị sử dụng";
                        }
                        else if (result.maKetQua == "051")
                        {
                            result.message = "Mã thẻ không đúng";
                        }
                        else if (result.maKetQua == "052")
                        {
                            result.message = "Mã tỉnh cấp thẻ(kí tự thứ 4, 5 của mã thẻ) không đúng";
                        }
                        else if (result.maKetQua == "053")
                        {
                            result.message = "Mã quyền lợi thẻ(kí tự thứ 3 của mã thẻ) không đúng";
                        }
                        else if (result.maKetQua == "050")
                        {
                            result.message = "Không thấy thông tin thẻ bhyt";
                        }
                        else if (result.maKetQua == "060")
                        {
                            result.message = "Thẻ sai họ tên";
                        }
                        else if (result.maKetQua == "061")
                        {
                            result.message = "Thẻ sai họ tên(đúng kí tự đầu)";
                        }
                        else if (result.maKetQua == "070")
                        {
                            result.message = "Thẻ sai ngày sinh";
                        }
                        else if (result.maKetQua == "100")
                        {
                            result.message = "Lỗi khi lấy dữ liệu số thẻ";
                        }
                        else if (result.maKetQua == "101")
                        {
                            result.message = "Lỗi server ";
                        }
                        else if (result.maKetQua == "110")
                        {
                            result.message = "Thẻ đã thu hồi";
                        }
                        else if (result.maKetQua == "120")
                        {
                            result.message = "Thẻ đã báo giảm";
                        }
                        else if (result.maKetQua == "121")
                        {
                            result.message = "Thẻ đã báo giảm. Giảm chuyển ngoại tỉnh";
                        }
                        else if (result.maKetQua == "122")
                        {
                            result.message = "Thẻ đã báo giảm. Giảm chuyển nội tỉnh";
                        }
                        else if (result.maKetQua == "123")
                        {
                            result.message = "Thẻ đã báo giảm. Thu hồi do tăng lại cùng đơn vị";
                        }
                        else if (result.maKetQua == "124")
                        {
                            result.message = "Thẻ đã báo giảm. Ngừng tham gia";
                        }
                        else if (result.maKetQua == "130")
                        {
                            result.message = "Trẻ em không xuất trình thẻ";
                        }
                        else if (result.maKetQua == "205")
                        {
                            result.message = "Lỗi sai định dạng tham số truyền vào";
                        }
                        else if (result.message == "401")
                        {
                            result.message = "Lỗi xác thực tài khoản";
                        }

                        //vCong 62522: tach ket qua the (du lieu) / loi cong / tai khoan, thay cho tien to chung "Lỗi hệ thống BHYT"
                        if (result.maKetQua != "000" && (!String.IsNullOrWhiteSpace(result.message) || !String.IsNullOrWhiteSpace(result.maKetQua)))
                        {
                            result.message = this.DescribeCardResult(result.maKetQua, result.message, result.ghiChu);
                        }

                        #endregion
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Warn(ex);
                        result = null;
                        this.SetError(IntegrationErrorMessage.FromException(IntegrationHttpError.ParseError(PARTNER, JoinUrl("http://" + uri, api), rsLichSu, ex), PARTNER, null, HEADLINE_CHECK));
                    }
                }
                else
                {
                    //vCong 62522: truoc day HTTP loi thi tra ket qua rong, khong bao gi (dia chi khong kem query vi query chua tai khoan)
                    result.message = this.SetError(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, JoinUrl("http://" + uri, api), responseResult), PARTNER, null, HEADLINE_CHECK));
                }
            }
            return result;
        }

        //public async Task<ChiTietKCBLDO> ChiTietKCB(string loginname, string password, string addressBase, MaHoSoLDO maHoSo)
        //{
        //    _ChiTietKCB = new ChiTietKCBLDO();
        //    var expires_in = plv != null ? Convert.ToDateTime(plv.APIKey.expires_in) : DateTime.MinValue;

        //    if (plv == null || DateTime.Now >= expires_in || maKetQua == "401")
        //    {
        //        await RegisToken(loginname, password, addressBase);
        //    }
        //    if (plv.maKetQua == "401")
        //    {
        //        _ChiTietKCB.ketQuaDangKyTocken = "401";
        //    }
        //    else
        //    {
        //        var key = plv.APIKey;
        //        //var adrr = new RebindingHandler(GetIPInternet());
        //        //using (var client = new HttpClient(adrr))
        //        using (var client = new HttpClient())
        //        {
        //            client.BaseAddress = new Uri(addressBase);//"https://egw.baohiemxahoi.gov.vn");
        //            client.DefaultRequestHeaders.Accept.Clear();
        //            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //            string dataUri = string.Format("token={0}&id_token={1}&username={2}&password={3}&maHoSo={4}", key.access_token, key.id_token, loginname, ConvertStringToMD5(password), maHoSo.maHoSo);

        //            Inventec.Common.Logging.LogSystem.Debug(dataUri);


        //            HttpResponseMessage responseRs = await client.PostAsJsonAsync("api/egw/nhanHoSoKCBChiTiet?" + dataUri, maHoSo).ConfigureAwait(false);
        //            if (responseRs.IsSuccessStatusCode)
        //            {
        //                string rsChiTiet = responseRs.Content.ReadAsStringAsync().Result;
        //                try
        //                {
        //                    _ChiTietKCB = (ChiTietKCBLDO)JsonConvert.DeserializeObject<ChiTietKCBLDO>(rsChiTiet);
        //                    _ChiTietKCB.JsonBHYT = rsChiTiet;
        //                    maKetQua = _ChiTietKCB.maKetQua;
        //                }
        //                catch (Exception ex)
        //                {
        //                    LogSystem.Warn(ex);
        //                    result = null;
        //                }
        //            }
        //        }
        //    }
        //    return _ChiTietKCB;
        //}
    }

    public class ResultHistoryLDO
    {
        public string maKetQua { get; set; }
        public string ghiChu { get; set; }
        public string maThe { get; set; }
        public string hoTen { get; set; }
        public string ngaySinh { get; set; }
        public string gioiTinh { get; set; }
        public string diaChi { get; set; }
        public string maDKBD { get; set; }
        public string cqBHXH { get; set; }
        public string gtTheTu { get; set; }
        public string gtTheDen { get; set; }
        public string maKV { get; set; }
        public string ngayDu5Nam { get; set; }
        public string maSoBHXH { get; set; }
        public string maTheCu { get; set; }
        public string maTheMoi { get; set; }
        public string gtTheTuMoi { get; set; }
        public string gtTheDenMoi { get; set; }
        public string maDKBDMoi { get; set; }
        public bool success { get; set; }
        public string message { get; set; }
        public string ketQuaDangKyTocken { get; set; }
        public List<ExamHistoryLDO> dsLichSuKCB2018 { get; set; }
        public List<dsLichSuKT2018> dsLichSuKT2018 { get; set; }
        public string JsonBHYT { get; set; }
    }

    public class dsLichSuKT2018
    {
        public string userKT { get; set; }
        public string thoiGianKT { get; set; }
        public string thongBao { get; set; }
        public string maLoi { get; set; }
    }

    public class ExamHistoryLDO
    {
        public string maHoSo { get; set; }
        public string maCSKCB { get; set; }
        public string ngayVao { get; set; }
        public string ngayRa { get; set; }
        public string tenBenh { get; set; }
        public string tinhTrang { get; set; }
        public string kqDieuTri { get; set; }
        public string lyDoVV { get; set; }
        public string TEMP1 { get; set; }
        public string TEMP2 { get; set; }
        public string TEMP3 { get; set; }
        public string TEMP4 { get; set; }
        public string TEMP5 { get; set; }
    }

    public class CheckHistoryLDO
    {
        public string maThe { get; set; }
        public string hoTen { get; set; }
        public string ngaySinh { get; set; }
        public string hoTenCb { get; set; }
        public string cccdCb { get; set; }
    }

    public class LoginResultLDO
    {
        public string maKetQua { get; set; }

        public TokenLDO APIKey { get; set; }
    }

    public class TokenLDO
    {
        public string access_token { get; set; }
        public string id_token { get; set; }
        public string token_type { get; set; }
        public string username { get; set; }
        public string expires_in { get; set; }
    }

    public class DataSendCheck
    {
        public string mathe { get; set; }
        public string hoten { get; set; }
        public string ngaysinh { get; set; }
        public string hoTenCb { get; set; }
        public string cccdCb { get; set; }
    }

}
