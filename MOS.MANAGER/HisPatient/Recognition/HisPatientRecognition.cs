using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.SDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisPatient.Recognition
{
    class HisPatientRecognition : BusinessBase
    {
        //vCong 62522: truoc day loi goi VVN chi tra false / loi chung, nguoi dung khong biet do mang, cau hinh hay phia VVN
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Ai("dịch vụ nhận diện khuôn mặt VVN");
        private const string HEADLINE = "Nhận diện khuôn mặt bệnh nhân thất bại";

        internal HisPatientRecognition()
            : base()
        {

        }
        internal HisPatientRecognition(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(RecognitionSDO data, ref RecognitionResultSDO resultData)
        {
            bool result = false;
            string address = null;
            bool isCalling = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && !String.IsNullOrWhiteSpace(data.ImageBase64);
                if (valid)
                {
                    if (VVNCFG.INFO_CONNECT == null
                        || String.IsNullOrWhiteSpace(VVNCFG.INFO_CONNECT.RecognitionAddress)
                        || String.IsNullOrWhiteSpace(VVNCFG.INFO_CONNECT.User)
                        || String.IsNullOrWhiteSpace(VVNCFG.INFO_CONNECT.Key))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.Vvn_ThieuThongTinCauHinh, PARTNER,
                            "thiếu tài khoản, khóa kết nối hoặc địa chỉ API nhận diện (khóa MOS.MANAGER.CONFIG.VVN.INFO_CONNECT trong web.config, dạng Tài khoản|Khóa|Địa chỉ)");
                        return false;
                    }

                    address = VVNCFG.INFO_CONNECT.RecognitionAddress;
                    Exception callError = null;
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("user", VVNCFG.INFO_CONNECT.User);
                        client.DefaultRequestHeaders.Add("key", VVNCFG.INFO_CONNECT.Key);
                        var options = new
                        {
                            image = data.ImageBase64
                        };

                        // Serialize our concrete class into a JSON String
                        var stringPayload = JsonConvert.SerializeObject(options);
                        var content = new StringContent(stringPayload, Encoding.UTF8, "application/json");

                        isCalling = true;
                        HttpResponseMessage response = client.PostAsync(VVNCFG.INFO_CONNECT.RecognitionAddress, content).Result;
                        isCalling = false;
                        string rs = null;
                        try
                        {
                            rs = response.Content.ReadAsStringAsync().Result;
                            resultData = JsonConvert.DeserializeObject<RecognitionResultSDO>(rs);
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(LogUtil.TraceData("rs", rs), ex);
                            callError = ex is JsonException
                                ? (Exception)IntegrationHttpError.ParseError(PARTNER, address, rs, ex)
                                : IntegrationHttpError.WrapCall(ex, PARTNER, address);
                        }

                        //vCong 62522: khong co ket qua -> xac dinh nguyen nhan de bao nguoi dung (khong doi nhanh xu ly)
                        if (resultData == null)
                        {
                            if (!response.IsSuccessStatusCode)
                            {
                                callError = IntegrationHttpError.FromStatus(PARTNER, address, (int)response.StatusCode, response.ReasonPhrase, rs);
                            }
                            else if (callError == null)
                            {
                                callError = IntegrationHttpError.NoResponse(PARTNER, "nhận diện khuôn mặt");
                            }
                        }
                    }
                    if (resultData != null)
                    {
                        result = true;
                    }
                    else if (callError != null)
                    {
                        IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(callError, PARTNER, null, HEADLINE));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
                //vCong 62522: loi khi goi VVN (mat ket noi, het thoi gian cho, SSL...) gan dia chi VVN; loi khac phan loai theo exception
                IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(
                    isCalling ? IntegrationHttpError.WrapCall(ex, PARTNER, address) : ex, PARTNER, null, HEADLINE));
            }
            return result;
        }
    }
}
