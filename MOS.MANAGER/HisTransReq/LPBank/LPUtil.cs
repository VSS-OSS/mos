using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.LPBank
{
    class LPUtil
    {
        internal const string PaymentCode__Success = "000";
        internal const string PaymentCode__ProductsNotEnough = "012";
        internal const string PaymentCode__ProductsOutOfStock = "026";
        internal const string PaymentCode__AlreadyPaid = "027";
        internal const string PaymentCode__PaymentExeption = "031";
        internal const string PaymentCode__PaymentProcessing = "028";
        internal const string PaymentCode__AuthenticationFailed = "004";
        internal const string PaymentCode__IncorrectAmount = "025";
        internal const string PaymentCode__QRTimeOut = "026";
        internal const string PaymentCode__InvalidInput = "001";
        internal const string PaymentCode__InvoiceCodeNotExist = "021";//Mã hóa đơn không tồn tại
        internal const string PaymentCode__QRDiffAmount = "022";

        internal static string LPBSecretKey = ConfigurationManager.AppSettings["MOS.MANAGER.LPBANK.SECRET_KEY"];
    }
}
