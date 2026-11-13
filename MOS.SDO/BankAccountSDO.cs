using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class BankAccountSDO
    {
        public string BankCode { get; set; }

        public string BenBankCode { get; set; }
        public string BenAccountName { get; set; }
        public string BenAccountNumber { get; set; }
    }

    public class BankAccountResultSDO
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
    }

    public class OpenCommonRequest<T>
    {
        public T body { get; set; }
    }

    public class OpenApiResponse<T>
    {
        public OpenResponseBody<T> Body { get; set; }
    }

    public class OpenResponseBody<T>
    {
        public int Total { get; set; }
        public T Data { get; set; }
    }

    public class InquireBeneficiaryAccountBody
    {
        public string isPaymentIBFT { get; set; }
        public string bankNumber { get; set; }
        public Account account { get; set; }
    }

    public class Account
    {
        public string actNumber { get; set; }
        public Account() { }
        public Account(string actNumber)
        {
            this.actNumber = actNumber;
        }
    }

    public class InquireBeneficiaryAccountResponse
    {
        public string AcName { get; set; }
        public string Status { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
    }

    public class DomesticPaymentBody
    {
        /// <summary>
        /// Debit Account - Số tài khoản chi trả
        /// </summary>
        public string AppAcct { get; set; }

        /// <summary>
        /// Credit Account - Số tài khoản thụ hưởng
        /// </summary>
        public string BenAcct { get; set; }

        /// <summary>
        /// Credit Account Name - Tên tài khoản thụ hưởng
        /// </summary>
        public string BenAcctName { get; set; }

        /// <summary>
        /// Credit Bank Code - Mã ngân hàng thụ hưởng
        /// </summary>
        public string BenBankCode { get; set; }

        /// <summary>
        /// Credit Bank Name - Tên ngân hàng thụ hưởng
        /// </summary>
        public string BenBankName { get; set; }

        /// <summary>
        /// Transaction Type - 1: internal, 2: external, 3: 24/7 (default: 3)
        /// </summary>
        public int TranType { get; set; }

        /// <summary>
        /// Amount - Số tiền chuyển
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Currency - Đơn vị tiền tệ (default: VND)
        /// </summary>
        public string Curr { get; set; }

        /// <summary>
        /// Fee Type - I: Incurred by sender, E: Incurred by receiver (default: E)
        /// </summary>
        public string Charge { get; set; }

        /// <summary>
        /// Description - Mô tả giao dịch
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// Reference Number - Mã liên kết
        /// </summary>
        public string Ref { get; set; }

        /// <summary>
        /// Effective Date (YYYYMMDD) - Thời gian tạo
        /// </summary>
        public string EffDate { get; set; }
        public DomesticPaymentBody()
        {
            this.TranType = 3;
            this.Curr = "VND";
            this.Charge = "E";
        }
    }

    public class DomesticPaymentResponse
    {
        /// <summary>
        /// Id of payment transaction String(20)
        /// </summary>
        public string PaymentID { get; set; }
    }

    public class PaymentInquireBody
    {
        /// <summary>
        /// List of transaction IDs . Danh sách mã giao dịch ngân hàng phân cách với nhau bởi dấu phẩy(danh sách BANK_TRANSACTION_CODE)
        /// </summary>
        public string listPaymentId { get; set; }
    }

    public class PaymentInquireResponse
    {
        /// <summary>
        /// Cif number
        /// </summary>
        public string cifNo { get; set; }

        /// <summary>
        /// Transaction reference
        /// </summary>
        public string msgId { get; set; }

        /// <summary>
        /// Transaction state
        /// </summary>
        public string stateCode { get; set; }

        /// <summary>
        /// Message
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// Total fee
        /// </summary>
        public string processTotalNetCharges { get; set; }

        /// <summary>
        /// Currency type
        /// </summary>
        public string currency { get; set; }
    }

    public class BIDVH2hInqBankAccountBody
    {
        public string data { get; set; }
        public BIDVH2hInqBankAccountBody(string _data)
        {
            data = _data;
        }
    }

    public class BIDVH2hInqBankAccountResponse
    {
        public BIDVH2hInqBankAccountBodyResponse body { get; set; }
        public ErrorResponse errorResponse { get; set; }
    }
    public class BIDVH2hInqBankAccountBodyResponse
    {
        public string accountNo { get; set; }
        public string accountName { get; set; }
    }

    public class ErrorStatus
    {
        public string code { get; set; }
        public string desc { get; set; }
    }

    public class Metadata
    {
        public ErrorStatus status { get; set; }
    }

    public class DetailedError
    {
        public string errorCode { get; set; }
        public string description { get; set; }
    }

    public class AdditionalInfo
    {
        public DetailedError detailedError { get; set; }
    }

    public class ErrorResponse
    {
        public Metadata metadata { get; set; }
        public AdditionalInfo additionalInfo { get; set; }
    }
}
