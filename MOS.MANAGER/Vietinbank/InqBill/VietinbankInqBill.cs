using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MOS.MANAGER.HisGender;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.Exam.Register.Dkk;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisServiceReq;
using SDA.EFMODEL.DataModels;
using MOS.MANAGER.Config;

namespace MOS.MANAGER.Vietinbank.InqBill
{
    class VietinbankInqBill : BusinessBase
    {
        public VietinbankInqBill()
            : base()
        {

        }

        public VietinbankInqBill(CommonParam param)
            : base(param)
        {

        }

        internal VietinbankResultTDO<VietinbankV1InqBillResultTDO> Run(VietinbankV1InqBillTDO data)
        {
            VietinbankResultTDO<VietinbankV1InqBillResultTDO> result = new VietinbankResultTDO<VietinbankV1InqBillResultTDO>();
            try
            {
                bool valid = true;
                VietinbankInqBillCheck check = new VietinbankInqBillCheck(param);
                VietinbankError error = null;
                HIS_TRANS_REQ transReq = null;
                V_HIS_TREATMENT_FEE_1 treatFee = null;
                List<HIS_SESE_TRANS_REQ> lstSeseTransReq = null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(data, ref error);
                valid = valid && check.VerifySignature(data, ref error);
                valid = valid && check.VerifyConfig(ref error);
                valid = valid && check.VerifyTransReq(data, ref transReq, ref error);
                valid = valid && check.VerifyTreatment(transReq, ref treatFee, ref error);
                valid = valid && check.VerifySeseTransReq(transReq, ref lstSeseTransReq, ref error);
                valid = valid && check.VerifyAmount(treatFee, transReq, lstSeseTransReq, ref error);
                if (valid)
                {
                    result = MakeDataResultSuccess(data, transReq, treatFee);
                }
                else
                {
                    result = this.MakeDataResultFail(data, error);
                }
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__VietinbankV1InqBillResultTDO__", result));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                VietinbankError error = new VietinbankError(BankUtil.CTG_Treatment__IsLockFee_Fail, "Co loi xay ra");
                result = this.MakeDataResultFail(null, error);
                return result;
            }
            return result;

        }

        private VietinbankResultTDO<VietinbankV1InqBillResultTDO> MakeDataResultSuccess(VietinbankV1InqBillTDO tdo, HIS_TRANS_REQ transReq, V_HIS_TREATMENT_FEE_1 treatFee)
        {
            VietinbankError error = new VietinbankError(BankUtil.CTG_Result__Success, "Success");

            VietinbankResultTDO<VietinbankV1InqBillResultTDO> result = new VietinbankResultTDO<VietinbankV1InqBillResultTDO>();
            result.data = new VietinbankV1InqBillResultTDO();
            result.data.details = MakeDataDetailResult(tdo, transReq, treatFee);
            result.data.errors = error;
            result.header = this.MakeHeaderResult(tdo, transReq, error);
            return result;
        }

        private VietinbankV1InqBillDetailResultTDO MakeDataDetailResult(VietinbankV1InqBillTDO tdo, HIS_TRANS_REQ transReq, V_HIS_TREATMENT_FEE_1 treatFee)
        {
            var branch = HisBranchCFG.DATA.Where(o => o.ID == treatFee.BRANCH_ID).FirstOrDefault();
            VietinbankV1InqBillDetailResultTDO detail = new VietinbankV1InqBillDetailResultTDO();
            detail.transId = tdo.data.transId;
            detail.channelId = tdo.data.channelId;
            detail.transTime = tdo.data.transTime;
            detail.paymentType = tdo.data.paymentType;
            detail.paymentMethod = tdo.data.paymentMethod;
            detail.custCode = tdo.data.custCode;
            detail.custAcct = tdo.data.custAcct;
            detail.custAddr = tdo.data.custAddr;
            detail.custPhone = tdo.data.phoneNo;
            detail.custEmail = tdo.data.email;
            detail.bankCode = null;
            detail.branchCode = null;
            detail.billId = IsNotNull(transReq) ? transReq.TRANS_REQ_CODE : null;
            detail.billTerm = null;
            detail.amount = IsNotNull(transReq) ? transReq.AMOUNT.ToString() : null;
            detail.custName = branch != null ? this.TakeCusName(branch.BRANCH_NAME, transReq.TDL_PATIENT_NAME, detail.amount) : transReq.TDL_PATIENT_NAME;
            detail.amountMin = null;
            detail.fee = null;
            detail.currencyCode = BankUtil.CURRENCY;
            detail.outPayDate = IsNotNull(transReq) && transReq.EXPIRED_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(transReq.EXPIRED_TIME.Value).Value.ToString("yyyy-MM-dd") : null;
            detail.priceList = null;
            detail.quota = null;
            detail.consume = null;
            detail.idxStart = null;
            detail.idxEnd = null;
            detail.vat = null;
            detail.raCode = null;
            detail.raNem = null;
            detail.provinceCode = tdo.data.provinceCode;
            detail.proviceName = null;
            detail.areaCode = tdo.data.areaCode;
            detail.areaName = null;
            detail.taxCode = null;
            detail.addInfo = null;
            detail.billInfo1 = null;
            detail.billInfo2 = null;
            detail.billInfo3 = null;
            detail.preseve1 = null;
            detail.preseve2 = null;
            detail.preseve3 = null;
            return detail;
        }

        private string TakeCusName(string branchName, string patientName, string price)
        {
            // Bỏ dấu và khoảng trắng
            string benhVienStr = RemoveDiacritics(branchName).Replace(" ", "");
            string benhNhanStr = RemoveDiacritics(patientName).Replace(" ", "");
            if (HisTransReqCFG.CTG_INFO_CUST_NAME_OPTION)
                return string.Format("{0}_{1}VND", benhNhanStr, price);
            return string.Format("{0}_{1}_{2}VND", benhVienStr, benhNhanStr, price);
        }
        string RemoveDiacritics(string text)
        {
            var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var chars = normalized.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark);
            return new string(chars.ToArray()).Normalize(System.Text.NormalizationForm.FormC);
        }

        private VietinbankResultTDO<VietinbankV1InqBillResultTDO> MakeDataResultFail(VietinbankV1InqBillTDO tdo, VietinbankError error)
        {
            VietinbankResultTDO<VietinbankV1InqBillResultTDO> result = new VietinbankResultTDO<VietinbankV1InqBillResultTDO>();
            result.data = new VietinbankV1InqBillResultTDO();
            result.data.errors = error;
            result.header = this.MakeHeaderResult(tdo, null, error);
            return result;
        }

        private VietinbankV1HeaderResultTDO MakeHeaderResult(VietinbankV1InqBillTDO tdo, HIS_TRANS_REQ transReq, VietinbankError error)
        {
            VietinbankV1HeaderResultTDO result = new VietinbankV1HeaderResultTDO();
            try
            {
                result.msgId = tdo.header.msgId;
                result.msgType = BankUtil.MESSAGE_TYPE_1110;
                result.channelId = tdo.header.channelId;
                result.providerId = tdo.header.providerId;
                result.merchantId = tdo.header.merchantId;
                result.timestamp = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).ToString();
                result.encrypt = tdo.header.encrypt;
                result.merchantId = tdo.header.merchantId;

                string transId = !String.IsNullOrEmpty(tdo.data.transId) ? tdo.data.transId : "";
                string channelId = !String.IsNullOrEmpty(tdo.data.channelId) ? tdo.data.channelId : "";
                string transTime = !String.IsNullOrEmpty(tdo.data.transTime) ? tdo.data.transTime : "";
                string transType = !String.IsNullOrEmpty(tdo.data.transType) ? tdo.data.transType : "";
                string custCode = !String.IsNullOrEmpty(tdo.data.custCode) ? tdo.data.custCode : "";
                string custName = !String.IsNullOrEmpty(tdo.data.custName) ? tdo.data.custName : "";
                string billId = IsNotNull(transReq) ? transReq.TRANS_REQ_CODE : "";
                string amount = IsNotNull(transReq) && transReq.AMOUNT != null ? transReq.AMOUNT.ToString() : "";
                string errorcode = IsNotNull(error) && !String.IsNullOrEmpty(error.errorCode) ? error.errorCode : "";
                string signData = transId + channelId + transTime + transType + custCode + custName + billId + amount + errorcode;
                result.signature = Crypto.Sign(signData, BankUtil.CTGPrivateCertPath, BankUtil.CTGPrivateCertPass, BankUtil.CTG_HASH_ALG);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
