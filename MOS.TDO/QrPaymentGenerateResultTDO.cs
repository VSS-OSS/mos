using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class QrPaymentGenerateResultTDO
    {
        public string ImgQrBase64 { get; set; }
        public long? TransReqId { get; set; }
    }
}
