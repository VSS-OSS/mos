using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    /// <summary>
    /// Du lieu gui len API xac thuc cua PACS Carestream: POST /api/risAuth
    /// Ten cac truong phai giu nguyen theo tai lieu tich hop (MOS.TDO khong tham chieu Newtonsoft
    /// nen khong dung duoc [JsonProperty], ten property chinh la ten truong JSON).
    /// </summary>
    public class PacsCarestreamAuthTDO
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    /// <summary>
    /// Ket qua tra ve cua API /api/risAuth
    /// </summary>
    public class PacsCarestreamAuthResultTDO
    {
        public string statusCode { get; set; }
        public string message { get; set; }
        public PacsCarestreamTokenTDO result { get; set; }

        /// <summary>
        /// Lay duoc access_token hay khong
        /// </summary>
        public bool HasToken()
        {
            return this.result != null && !String.IsNullOrWhiteSpace(this.result.access_token);
        }
    }

    public class PacsCarestreamTokenTDO
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        /// <summary>
        /// Thoi gian hieu luc cua token. Tai lieu tich hop CHUA THONG NHAT don vi (giay hay mili giay)
        /// nen khong dung truc tiep gia tri nay - xem CarestreamInfo.GetTokenTtlSeconds().
        /// </summary>
        public long? expires_in { get; set; }
    }
}
