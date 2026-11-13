using Inventec.Common.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.OhsManager
{
    public class OhsApiProcessorBase
    {

        private static string CalSignature(string method, string requestId, string reqDate, string body_md5, string pathAndQuery)
        {
            string data_to_sign = method + "|"
                 + requestId + "|"
                 + reqDate + "|"
                 + body_md5 + "|"
                 + pathAndQuery;

            var signature = SignData(data_to_sign);
            return signature;
        }

        private static string SignData(string dataToSign)
        {
            LogSystem.Info("dataToSign: " + dataToSign);
            X509Certificate2 signerCert = signerCert = new X509Certificate2(SystemConfigs.CFG__CERTIFCATE_PATH, SystemConfigs.CFG__CERTIFCATE_PASS, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

            var dataBytes = Encoding.UTF8.GetBytes(dataToSign);

            RSACryptoServiceProvider privateKey = (RSACryptoServiceProvider)signerCert.PrivateKey;

            // This one can:
            RSACryptoServiceProvider privateKey1 = new RSACryptoServiceProvider();
            privateKey1.ImportParameters(privateKey.ExportParameters(true));

            byte[] signbytes = privateKey1.SignData(dataBytes, "SHA256");
            return Convert.ToBase64String(signbytes);
        }

        private static string Md5Base64(byte[] data)
        {
            return Convert.ToBase64String(MD5.Create().ComputeHash(data));
        }

        public static OhsApiResultBase<T> post_sync<T>(string url, object body)
        {
            OhsApiResultBase<T> result = null;
            string request_id = Guid.NewGuid().ToString();
            using (HttpClient client = new HttpClient())
            {
                using (HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("POST"), url))
                {
                    string pathAndQuery = request.RequestUri.PathAndQuery;
                    string date = DateTime.Now.ToString("yyyyMMdd");
                    request.Headers.Add("X-Ohs-Request-Id", request_id);
                    request.Headers.Add("X-Ohs-Request-Date", date);
                    string body_md5 = "";
                    if (body != null)
                    {
                        string jsonData = JsonConvert.SerializeObject(body);
                        request.Content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                        body_md5 = Md5Base64(Encoding.UTF8.GetBytes(jsonData));
                    }

                    string signature = CalSignature("POST", request_id, date, body_md5, pathAndQuery);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Signature", signature);

                    HttpResponseMessage rs = client.SendAsync(request).Result;
                    if (!rs.IsSuccessStatusCode)
                    {
                        string responseData = rs.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("goi api ohs that bai. response: {0}", responseData));
                        result = JsonConvert.DeserializeObject<OhsApiResultBase<T>>(responseData);
                    }
                    else
                    {
                        string responseData = rs.Content.ReadAsStringAsync().Result;
                        LogSystem.Info(string.Format("goi api ohs thanh cong. response: {0}", responseData));
                        result = JsonConvert.DeserializeObject<OhsApiResultBase<T>>(responseData);
                    }
                }

            }

            return result;
        }

        public static OhsApiResultBase<T> get_async<T>(string url)
        {
            OhsApiResultBase<T> result = null;
            string request_id = Guid.NewGuid().ToString();
            using (HttpClient client = new HttpClient())
            {
                using (HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("GET"), url))
                {
                    string pathAndQuery = request.RequestUri.PathAndQuery;
                    string date = DateTime.Now.ToString("yyyyMMdd");
                    request.Headers.Add("X-Ohs-Request-Id", request_id);
                    request.Headers.Add("X-Ohs-Request-Date", date);

                    string signature = CalSignature("GET", request_id, date, "", pathAndQuery);

                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Signature", signature);

                    HttpResponseMessage response = client.SendAsync(request).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = response.Content.ReadAsStringAsync().Result;
                        result = JsonConvert.DeserializeObject<OhsApiResultBase<T>>(responseData);
                        LogSystem.Info("goi api ohs thanh cong");
                    }
                    else
                    {
                        string responseData = response.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Goi api that bai. Url: {0}, statusCode: {1}, response: {2}", url, response.StatusCode, responseData));
                    }
                }
            }
            return result;
        }

    }
}
