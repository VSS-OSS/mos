using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.PVcombank
{
    class PVcombankUtil
    {
        internal const string PaymentCode__Success = "00";//thành công
        internal const string PaymentCode__HasPay = "01";//Giao dịch đã thanh toán trước đó
        internal const string PaymentCode__Invalid = "02";//Giao dịch không hợp lệ
        internal const string PaymentCode__NotFound = "03";//Giao dịch không tìm thấy
        internal const string PaymentCode__InvalidAmount = "04";//Số tiền không hợp lệ
        internal const string PaymentCode__Expired = "05";//Giao dịch đã hết hạn thanh toán
        internal const string PaymentCode__TimeOut = "08";//TimeOut chưa xác định được
        internal const string PaymentCode__Exception = "09";//bảo trì

        internal static string PVcombankFileCer = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.CertificatePath"];
        internal static string PVcombankHashAlg = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.HashAlg"];

        internal static string InventecFileCer = ConfigurationManager.AppSettings["MOS.MANAGER.Inventec.CertificatePath"];
        internal static string InventecPass = ConfigurationManager.AppSettings["MOS.MANAGER.Inventec.CertificatePass"];

        internal static string CheckSignature = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.NotCheckSignature"];
    }
}
