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
using MOS.MANAGER.HisTransReq.QrPayment;
using System.Text.RegularExpressions;

namespace MOS.MANAGER.Vietcombank.Inquiry
{
    class VietcombankInquiry : BusinessBase
    {
        public VietcombankInquiry()
            : base()
        {

        }

        public VietcombankInquiry(CommonParam param)
            : base(param)
        {

        }

        internal VietcombankInquiryResultTDO Run(VietcombankInquiryTDO data)
        {
            VietcombankInquiryResultTDO result = new VietcombankInquiryResultTDO();
            VietcombankContextResultTDO context = null;
            try
            {
                bool valid = true;
                VietcombankInquiryCheck check = new VietcombankInquiryCheck(param);
                HIS_TRANS_REQ transReq = null;
                V_HIS_TREATMENT_FEE_1 treatFee = null;
                List<HIS_SESE_TRANS_REQ> lstSeseTransReq = null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("VietcombankInquiryTDO: ", data));
                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(data, ref context);
                valid = valid && check.VerifySignature(data, ref context);
                valid = valid && check.VerifyConfig(data, ref context);
                valid = valid && check.VerifyTransReq(data, ref transReq, ref context);
                valid = valid && check.VerifyTreatment(transReq, ref treatFee, ref context);
                valid = valid && check.VerifySeseTransReq(transReq, ref lstSeseTransReq, ref context);
                valid = valid && check.VerifyAmount(treatFee, transReq, lstSeseTransReq, ref context);
                if (valid)
                {
                    result = MakeDataResultSuccess(data, transReq, treatFee);
                }
                else
                {
                    result = this.MakeDataResultFail(data, context);
                }
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__VietcombankInquiryResultTDO__", result));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                result = this.MakeDataResultFail(data, context);
                return result;
            }
            return result;
        }

        private VietcombankInquiryResultTDO MakeDataResultSuccess(VietcombankInquiryTDO tdo, HIS_TRANS_REQ transReq, V_HIS_TREATMENT_FEE_1 treatFee)
        {
            VietcombankContextResultTDO context = new VietcombankContextResultTDO((int)VCBTransactionStatus.SUCCESSFUL, VCBTransactionStatus.SUCCESSFUL.ToString());
            context.channelId = tdo.context.channelId;
            context.channelRefNumber = tdo.context.channelRefNumber;
            context.requestDateTime = tdo.context.requestDateTime;
            context.responseMsgId = Guid.NewGuid().ToString();
            context.status = BankUtil.VCB_Payment__Success;
            VietcombankInquiryResultTDO result = new VietcombankInquiryResultTDO();
            result.context = context;
            result.payload = new VietcombankPayloadInquiryResultTDO();
            result.payload.customerCode = tdo.payload.customerCode;
            result.payload.paymentSequence = "";
            result.payload.bills = new List<VietcombankPayloadBillResultTDO>();
            VietcombankPayloadBillResultTDO payloadBillResultTDO = new VietcombankPayloadBillResultTDO();
            payloadBillResultTDO.billId = tdo.payload.customerCode;
            payloadBillResultTDO.amount = transReq.AMOUNT.ToString();
            payloadBillResultTDO.addnlFields = new List<VietcombankPayloadBillFieldTDO>();
            VietcombankPayloadBillFieldTDO billFieldTdo = new VietcombankPayloadBillFieldTDO();
            billFieldTdo.fieldId = "CustName";
            HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatFee.BRANCH_ID);
            billFieldTdo.fieldValue = this.RemoveVietnameseDiacritics(branch != null ? branch.BRANCH_NAME : treatFee.TDL_PATIENT_NAME);
            payloadBillResultTDO.addnlFields.Add(billFieldTdo);
            result.payload.bills.Add(payloadBillResultTDO);
            result.signature = MakeSign(tdo, context);
            return result;
        }

        private string RemoveVietnameseDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Chuẩn hóa Unicode thành base + dấu
            string normalized = text.Normalize(NormalizationForm.FormD);

            // Loại bỏ toàn bộ dấu
            Regex regex = new Regex(@"\p{IsCombiningDiacriticalMarks}+");
            string result = regex.Replace(normalized, "");

            // Xử lý chữ đ/Đ
            result = result.Replace("đ", "d").Replace("Đ", "D");

            return result;
        }


        private VietcombankInquiryResultTDO MakeDataResultFail(VietcombankInquiryTDO tdo, VietcombankContextResultTDO context)
        {
            VietcombankInquiryResultTDO result = new VietcombankInquiryResultTDO();
            if (context == null)
            {
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.TIMEOUT, VCBTransactionStatus.TIMEOUT.ToString());
            }
            context.channelId = tdo.context.channelId;
            context.channelRefNumber = tdo.context.channelRefNumber;
            context.requestDateTime = tdo.context.requestDateTime;
            context.responseMsgId = Guid.NewGuid().ToString();
            context.status = BankUtil.MBB_PaymentCode__Failed;
            result.context = context;
            result.payload = new VietcombankPayloadInquiryResultTDO();
            result.payload.customerCode = tdo.payload.customerCode;
            result.payload.paymentSequence = "";
            result.payload.bills = new List<VietcombankPayloadBillResultTDO>();
            result.signature = MakeSign(tdo, context);
            return result;
        }

        private string MakeSign(VietcombankInquiryTDO tdo, VietcombankContextResultTDO context)
        {
            List<string> lstSignData = new List<string>() { tdo.context.channelId, tdo.context.channelRefNumber, context.responseMsgId };
            string signData = string.Join("|", lstSignData);
            return BankUtil.VCBDoSigningMessageSHA256(BankUtil.VCBSecretKey, signData);
        }

    }
}
