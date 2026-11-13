using COS.SDO;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisCard;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisPatient.UpdateCard
{
    class BhxhTakeToken : BusinessBase
    {
        internal BhxhTakeToken()
            : base()
        {
            this.Init();
        }

        internal BhxhTakeToken(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal BhxhTakeTokenResultTDO Run(BhxhTakeTokenTDO data)
        {
            BhxhTakeTokenResultTDO result = null;
            try
            {
                bool valid = true;
                valid = IsNotNull(data) && !string.IsNullOrWhiteSpace(data.username) && !string.IsNullOrWhiteSpace(data.password);
                if (valid)
                    result = TakeToken(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }

        private BhxhTakeTokenResultTDO TakeToken(BhxhTakeTokenTDO data)
        {
            BhxhTakeTokenResultTDO result = null;
            try
            {
                string path = "https://egw.baohiemxahoi.gov.vn";
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(path);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new
                   MediaTypeWithQualityHeaderValue("application/json"));
                    string username = data.username;
                    string password = data.password; // dạng MD5
                    var values = new Dictionary<string, string>
                 {
                 { "username", username },
                 { "password", password }
                 };
                    var content = new FormUrlEncodedContent(values);
                    HttpResponseMessage response = client.PostAsync("api/token/take", content).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        result = response.Content.ReadAsAsync<BhxhTakeTokenResultTDO>().Result;
                    }
                    else
                    {
                        //vCong 62522: cong tu choi dang nhap (401/403 = tai khoan) hoac loi phia cong (5xx)
                        IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(
                            IntegrationHttpError.FromStatus(PARTNER, path + "/api/token/take", response), PARTNER, null, HEADLINE));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                //vCong 62522: khong ket noi duoc / het thoi gian cho / phan hoi sai dinh dang
                IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(
                    IntegrationHttpError.WrapCall(ex, PARTNER, "https://egw.baohiemxahoi.gov.vn/api/token/take"), PARTNER, null, HEADLINE));
            }
            return result;

        }

        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bhxh;
        private const string HEADLINE = "Lấy mã xác thực (token) cổng giám định BHXH thất bại";

    }
}
