using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.TDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq.BIDV.Dpp
{
    /// <summary>
    /// BIDV Thu ho dinh danh - 2.1 API van tin (bidv/dpp/get-payment).
    /// paymentCode = HIS_TRANS_REQ.TRANS_REQ_CODE, tra ve 1 khoan thanh toan khop dung so tien.
    /// Chi doc du lieu, khong cap nhat HIS_TRANS_REQ.
    /// </summary>
    class BidvDppGetPayment : BusinessBase
    {
        private const int MAX_LENGTH_255 = 255;

        internal BidvDppGetPayment(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(BidvDppGetPaymentTDO data, ref BidvDppResultTDO resultData)
        {
            bool result = false;
            string statusCode = null;
            BidvDppPayloadTDO payload = null;
            try
            {
                //BIDV gui phan sau ma dau hoac ca so TK dinh danh (V4DKNA + ma) -> bo ma dau
                string paymentCode = data != null ? BidvDppUtil.StripPrefix(data.paymentCode) : null;
                if (String.IsNullOrEmpty(paymentCode))
                {
                    Inventec.Common.Logging.LogSystem.Warn("BIDV DPP get-payment: thieu paymentCode");
                    statusCode = BidvDppUtil.Status__NotFound;
                    return false;
                }

                HIS_TRANS_REQ raw = new HisTransReqGet().GetByCode(paymentCode);
                if (raw == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("BIDV DPP get-payment: khong ton tai yeu cau thanh toan " + paymentCode);
                    statusCode = BidvDppUtil.Status__NotFound;
                    return false;
                }

                BidvDppCheck checker = new BidvDppCheck(param);
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                V_HIS_ROOM requestRoom = null;
                statusCode = checker.CheckPayable(raw, ref treatmentFee, ref requestRoom);
                if (statusCode != null)
                {
                    return false;
                }
                if (!checker.ValidConfig(raw))
                {
                    statusCode = BidvDppUtil.Status__SystemError;
                    return false;
                }

                string amount = BidvDppUtil.FormatAmount(raw.AMOUNT);
                payload = new BidvDppPayloadTDO();
                payload.payerName = Cut(raw.TDL_PATIENT_NAME) ?? "";
                payload.payerAddress = Cut(treatmentFee != null ? treatmentFee.TDL_PATIENT_ADDRESS : null) ?? "";
                payload.terminalCode = Cut(BidvDppCFG.TERMINAL_CODE) ?? "";
                payload.payments = new List<BidvDppPaymentTDO>
                {
                    new BidvDppPaymentTDO
                    {
                        paymentIdentifier = raw.TRANS_REQ_CODE,
                        amount = amount,
                        paymentDescription = Cut(this.BuildDescription(raw)),
                        matchAmount = 1,
                        minAmount = amount,
                        maxAmount = amount,
                        expiredAt = BidvDppUtil.FormatExpiredAt(raw.EXPIRED_TIME)
                    }
                };
                statusCode = BidvDppUtil.Status__Success;
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                statusCode = BidvDppUtil.Status__SystemError;
                payload = null;
                result = false;
            }
            finally
            {
                resultData = new BidvDppResultTDO();
                resultData.statusCode = statusCode ?? BidvDppUtil.Status__SystemError;
                resultData.desciption = BidvDppUtil.GetDescription(resultData.statusCode);
                resultData.description = resultData.desciption;
                //payload la truong bat buoc: loi thi tra doi tuong rong
                resultData.payload = payload ?? new BidvDppPayloadTDO();

                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("BIDV DPP get-payment __INPUT_DATA__", data)
                    + Inventec.Common.Logging.LogUtil.TraceData("__OUTPUT_DATA__", resultData));
            }
            return result;
        }

        private string BuildDescription(HIS_TRANS_REQ raw)
        {
            if (!String.IsNullOrWhiteSpace(raw.TDL_TREATMENT_CODE))
            {
                return String.Format("Thanh toan vien phi {0} - ma dieu tri {1}", raw.TRANS_REQ_CODE, raw.TDL_TREATMENT_CODE);
            }
            return String.Format("Thanh toan vien phi {0}", raw.TRANS_REQ_CODE);
        }

        private static string Cut(string value)
        {
            if (value == null) return null;
            return value.Length > MAX_LENGTH_255 ? value.Substring(0, MAX_LENGTH_255) : value;
        }
    }
}
