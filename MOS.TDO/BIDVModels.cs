using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class BIDVTokenModel
    {
        public string token_type { get; set; }
        public string access_token { get; set; }
        public string scope { get; set; }
        public int expires_in { get; set; }
        public long consented_on { get; set; }
    }

    public class BIDVHeaderModel
    {

    }

    public class BIDVRecipientModel
    {
        public BIDVHeaderModel header { get; set; }
        public string encrypted_key { get; set; }
    }

    public class BIDVPayloadModel
    {
        public List<BIDVRecipientModel> recipients { get; set; }
        public string @protected { get; set; }
        public string ciphertext { get; set; }
        public string iv { get; set; }
        public string tag { get; set; }
    }

    public class BIDVGenQRModel
    {
        public string merchantCode { get; set; }
        public string merchantName { get; set; }
        public string merchantCC { get; set; }
        public string merchantCity { get; set; }
        public string amount { get; set; }
        public string billNumber { get; set; }
        public string terminalId { get; set; }
        public string storeId { get; set; }
        public string purpose { get; set; }
    }

    public class BIDVGenQRResponseModel
    {
        public string errorCode { get; set; }
        public string errorDesc { get; set; }
        public string dataImgQr { get; set; }
    }


    //IBANK
    public class BIDVIBankTokenModel
    {
        public string token_type { get; set; }
        public string access_token { get; set; }
        public string scope { get; set; }
        public int expires_in { get; set; }
        public long consented_on { get; set; }
        public string refresh_token { get; set; }
        public int refresh_token_expires_in { get; set; }
    }
}
