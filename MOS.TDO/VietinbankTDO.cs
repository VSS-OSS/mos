using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class VietinbankResultTDO<T>
    {
        public T data { get; set; }
        public VietinbankV1HeaderResultTDO header { get; set; }
    }

    public class VietinbankV1HeaderResultTDO
    {
        public string msgId { get; set; }
        public string msgType { get; set; }
        public string channelId { get; set; }
        public string providerId { get; set; }
        public string merchantId { get; set; }
        public string productId { get; set; }
        public string timestamp { get; set; }
        public string encrypt { get; set; }
        public string signature { get; set; }
    }

    public class VietinbankV1InqBillTDO
    {
        public VietinbankV1InqBillHeaderTDO header { get; set; }
        public VietinbankV1InqBillDataTDO data { get; set; }
        public Object additionalProperties { get; set; }

    }

    public class VietinbankV1InqBillHeaderTDO
    {
        public string msgId { get; set; }
        public string msgType { get; set; }
        public string channelId { get; set; }
        public string gatewayId { get; set; }
        public string providerId { get; set; }
        public string merchantId { get; set; }
        public string productId { get; set; }
        public string timestamp { get; set; }
        public string username { get; set; }
        public string encrypt { get; set; }
        public string signature { get; set; }
        public string recordNum { get; set; }
        public string token { get; set; }
        public string clientIP { get; set; }
        public string preseve1 { get; set; }
        public string preseve2 { get; set; }
        public string preseve3 { get; set; }
        public Object additionalProperties { get; set; }

    }

    public class VietinbankV1InqBillDataTDO
    {
        public string transId { get; set; }
        public string channelId { get; set; }
        public string transTime { get; set; }
        public string transType { get; set; }
        public string serviceType { get; set; }
        public string paymentType { get; set; }
        public string paymentMethod { get; set; }
        public string custCode { get; set; }
        public string custName { get; set; }
        public string custAcct { get; set; }
        public string idCard { get; set; }
        public string custAddr { get; set; }
        public string custStreet { get; set; }
        public string phoneNo { get; set; }
        public string email { get; set; }
        public string areaCode { get; set; }
        public string provinceCode { get; set; }
        public string tid { get; set; }
        public Object addInfo { get; set; }
        public string preseve1 { get; set; }
        public string preseve2 { get; set; }
        public string preseve3 { get; set; }
        public object additionalProperties { get; set; }
    }

    public class VietinbankV1InqBillResultTDO
    {
        public VietinbankError errors { get; set; }
        public VietinbankV1InqBillDetailResultTDO details { get; set; }
    }

    public class VietinbankError {
        public string errorCode { get; set; }
        public string errorDesc { get; set; }
        public VietinbankError(string _errorCode, string _errorDesc)
        {
            this.errorCode = _errorCode;
            this.errorDesc = _errorDesc;
        }
    }

    public class VietinbankV1InqBillDetailResultTDO
    {
        public string transId { get; set; }
        public string channelId { get; set; }
        public string transTime { get; set; }
        public string paymentType { get; set; }
        public string paymentMethod { get; set; }
        public string custCode { get; set; }
        public string custName { get; set; }
        public string custAcct { get; set; }
        public string custAddr { get; set; }
        public string custPhone { get; set; }
        public string custEmail { get; set; }
        public string bankCode { get; set; }
        public string branchCode { get; set; }
        public string billId { get; set; }
        public string billTerm { get; set; }
        public string amount { get; set; }
        public string amountMin { get; set; }
        public string fee { get; set; }
        public string currencyCode { get; set; }
        public string outPayDate { get; set; }
        public string expireDate { get; set; }
        public string priceList { get; set; }
        public string quota { get; set; }
        public string consume { get; set; }
        public string idxStart { get; set; }
        public string idxEnd { get; set; }
        public string vat { get; set; }
        public string raCode { get; set; }
        public string raNem { get; set; }
        public string provinceCode { get; set; }
        public string proviceName { get; set; }
        public string areaCode { get; set; }
        public string areaName { get; set; }
        public string taxCode { get; set; }
        public object addInfo { get; set; }
        public List<BillInfo1> billInfo1 { get; set; }
        public object billInfo2 { get; set; }
        public object billInfo3 { get; set; }
        public string preseve1 { get; set; }
        public string preseve2 { get; set; }
        public string preseve3 { get; set; }
    }

    public class BillInfo1
    {
        public string custCode { get; set; }
        public string custName { get; set; }
        public string custAddr { get; set; }
        public string custPhone { get; set; }
        public string custEmail { get; set; }
        public string custAcct { get; set; }
        public string bankCode { get; set; }
        public string branchCode { get; set; }
        public string billId { get; set; }
        public string billTerm { get; set; }
        public string amount { get; set; }
        public string amountMin { get; set; }
        public string fee { get; set; }
        public string currencyCode { get; set; }
        public string outPayDate { get; set; }
        public string expireDate { get; set; }
        public string paymentType { get; set; }
        public string priceList { get; set; }
        public string quota { get; set; }
        public string consume { get; set; }
        public string idxStart { get; set; }
        public string idxEnd { get; set; }
        public string vat { get; set; }
        public string raCode { get; set; }
        public string raName { get; set; }
        public string provinceCode { get; set; }
        public string provinceName { get; set; }
        public string areaCode { get; set; }
        public string areaName { get; set; }
        public string taxCode { get; set; }
        public object addInfo { get; set; }
    }

    public class VietinbankV1NotifyBillTDO
    {
        public string msgId { get; set; }
        public string providerId { get; set; }
        public string transId { get; set; }
        public string transTime { get; set; }
        public string transType { get; set; }
        public string custCode { get; set; }
        public string sendBankId { get; set; }
        public string sendBranchId { get; set; }
        public string sendAcctId { get; set; }
        public string sendAcctName { get; set; }
        public string recvAcctId { get; set; }
        public string recvAcctName { get; set; }
        public string recvVirtualAcctId { get; set; }
        public string recvVirtualAcctName { get; set; }
        public string amount { get; set; }
        public string bankTransId { get; set; }
        public string remark { get; set; }
        public string currencyCode { get; set; }
        public string signature { get; set; }
    }

    public class VietinbankV1NotifyBillResultTDO
    {
        public string transId { get; set; }
        public string providerId { get; set; }
        public string errorCode { get; set; }
        public string errorDesc { get; set; }
        public string signature { get; set; }
        public VietinbankV1NotifyBillResultTDO(string _errorDesc, string _signature)
        {
            this.errorCode = _errorDesc;
            this.errorDesc = _errorDesc;
        }
    }
}
