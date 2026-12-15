using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSeseTransReq;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq.BIDV.Dpp
{
    /// <summary>
    /// BIDV Thu ho dinh danh - 2.2 API bao co (bidv/dpp/notify-payment): gach no yeu cau thanh toan
    /// va tao giao dich (dung chung HisTransReqBankCreateProccesor nhu luong QR BIDV).
    /// paymentIdentifier = HIS_TRANS_REQ.TRANS_REQ_CODE da tra ve o API van tin.
    /// </summary>
    class BidvDppNotifyPayment : BusinessBase
    {
        /// <summary>
        /// Yeu cau thanh toan dang duoc gach no. BIDV xu ly song song (dac ta muc 1.3) nen chan request thu 2
        /// cung ma trong luc request dau chua xong (tra 100 - dang cho xu ly), tranh tao 2 giao dich.
        /// </summary>
        private static readonly ConcurrentDictionary<string, byte> PROCESSING = new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase);

        private HisTransReqUpdate hisTransReqUpdate;

        internal BidvDppNotifyPayment(CommonParam param)
            : base(param)
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(BidvDppNotifyPaymentTDO data, string requestTime, ref BidvDppResultTDO resultData)
        {
            bool result = false;
            string statusCode = null;
            string lockKey = null;
            try
            {
                statusCode = this.ValidInput(data);
                if (statusCode != null)
                {
                    return false;
                }

                //paymentIdentifier la ma HIS tra o API van tin; bo ma dau phong khi BIDV gui ca so TK dinh danh
                string paymentIdentifier = BidvDppUtil.StripPrefix(data.paymentIdentifier);
                if (!PROCESSING.TryAdd(paymentIdentifier, 0))
                {
                    Inventec.Common.Logging.LogSystem.Warn("BIDV DPP notify-payment: yeu cau thanh toan dang duoc xu ly boi request khac " + paymentIdentifier);
                    statusCode = BidvDppUtil.Status__Processing;
                    return false;
                }
                lockKey = paymentIdentifier;

                HIS_TRANS_REQ raw = new HisTransReqGet().GetByCode(paymentIdentifier);
                if (raw == null)
                {
                    Inventec.Common.Logging.LogSystem.Warn("BIDV DPP notify-payment: khong ton tai yeu cau thanh toan " + paymentIdentifier);
                    statusCode = BidvDppUtil.Status__NotFound;
                    return false;
                }
                if (!String.Equals(BidvDppUtil.StripPrefix(data.paymentCode), raw.TRANS_REQ_CODE, StringComparison.OrdinalIgnoreCase))
                {
                    //chi ghi log, gach no theo paymentIdentifier
                    Inventec.Common.Logging.LogSystem.Warn(String.Format("BIDV DPP notify-payment: paymentCode {0} khac TRANS_REQ_CODE {1}", data.paymentCode, raw.TRANS_REQ_CODE));
                }

                statusCode = this.Process(raw, data, requestTime);
                result = statusCode == BidvDppUtil.Status__Success;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.Rollback();
                statusCode = BidvDppUtil.Status__SystemError;
                result = false;
            }
            finally
            {
                if (lockKey != null)
                {
                    byte b;
                    PROCESSING.TryRemove(lockKey, out b);
                }
                resultData = new BidvDppResultTDO();
                resultData.statusCode = statusCode ?? BidvDppUtil.Status__SystemError;
                resultData.desciption = BidvDppUtil.GetDescription(resultData.statusCode);
                resultData.description = resultData.desciption;

                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("BIDV DPP notify-payment __INPUT_DATA__", data)
                    + Inventec.Common.Logging.LogUtil.TraceData("__OUTPUT_DATA__", resultData));
            }
            return result;
        }

        private string ValidInput(BidvDppNotifyPaymentTDO data)
        {
            if (data == null || String.IsNullOrWhiteSpace(data.paymentCode) || String.IsNullOrWhiteSpace(data.paymentIdentifier))
            {
                Inventec.Common.Logging.LogSystem.Warn("BIDV DPP notify-payment: thieu paymentCode/paymentIdentifier");
                return BidvDppUtil.Status__NotFound;
            }
            if (String.IsNullOrWhiteSpace(data.amount) || String.IsNullOrWhiteSpace(data.coreRefNo))
            {
                Inventec.Common.Logging.LogSystem.Warn("BIDV DPP notify-payment: thieu amount/coreRefNo");
                return BidvDppUtil.Status__SystemError;
            }
            if (String.IsNullOrEmpty(BidvDppCFG.SECRET_KEY))
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP notify-payment: chua cau hinh Web.config MOS.MANAGER.BIDV.SECRET_KEY");
                return BidvDppUtil.Status__SystemError;
            }
            if (!BidvDppUtil.VerifyChecksum(data.amount, data.coreRefNo, data.paymentIdentifier, data.checksum))
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP notify-payment: sai checksum " + data.checksum);
                return BidvDppUtil.Status__InvalidChecksum;
            }
            return null;
        }

        /// <summary>Gach no - theo dung trinh tu luong QR BIDV (HisTransReq.BIDV.QrPayment)</summary>
        private string Process(HIS_TRANS_REQ raw, BidvDppNotifyPaymentTDO data, string requestTime)
        {
            BidvDppCheck checker = new BidvDppCheck(param);
            QrPaymentCheck qrChecker = new QrPaymentCheck(param);
            V_HIS_TREATMENT_FEE_1 treatmentFee = null;
            V_HIS_ROOM requestRoom = null;

            string statusCode = checker.CheckPayable(raw, ref treatmentFee, ref requestRoom);
            if (statusCode != null)
            {
                return statusCode;
            }
            if (!checker.ValidConfig(raw))
            {
                return BidvDppUtil.Status__SystemError;
            }

            decimal amount;
            if (!BidvDppUtil.TryParseAmount(data.amount, out amount))
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP notify-payment: amount khong dung dinh dang " + data.amount);
                return BidvDppUtil.Status__SystemError;
            }

            List<HIS_TRANSACTION> transactions = null;
            if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION
                && !new LPBank.BillCheck(param).VerifyTransaction(raw.ID, ref transactions, amount))
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP notify-payment: giao dich cua yeu cau thanh toan khong hop le " + raw.TRANS_REQ_CODE);
                return BidvDppUtil.Status__SystemError;
            }

            if (Math.Abs(amount - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
            {
                Inventec.Common.Logging.LogSystem.Error(String.Format("BIDV DPP notify-payment: so tien khong khop TRANS_REQ_CODE = {0}, BIDV amount = {1}, HIS_TRANS_REQ.AMOUNT = {2}", raw.TRANS_REQ_CODE, data.amount, raw.AMOUNT));
                return this.SaveFailed(raw, data, BidvDppUtil.Status__SystemError);
            }

            List<HIS_SESE_TRANS_REQ> seseTransReqs = null;
            if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
            {
                seseTransReqs = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
            }
            if (!qrChecker.ValidSeseTransReq(seseTransReqs))
            {
                //Dich vu da duoc thanh toan/tam ung o noi khac
                return this.SaveFailed(raw, data, BidvDppUtil.Status__AlreadyPaid);
            }

            List<HIS_SERE_SERV> sereServs = null;
            HIS_DEPOSIT_REQ depositReq = null;
            if (!qrChecker.ValidAmount(treatmentFee, raw, seseTransReqs, ref sereServs, ref depositReq))
            {
                return this.SaveFailed(raw, data, BidvDppUtil.Status__SystemError);
            }

            if (!new HisTransReqBankCreateProccesor(param).Run(raw, seseTransReqs, requestRoom, sereServs, depositReq, transactions, treatmentFee, data.coreRefNo, BidvDppUtil.ToBankTransactionTime(requestTime)))
            {
                throw new Exception("BIDV DPP notify-payment: tao giao dich that bai " + raw.TRANS_REQ_CODE);
            }

            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
            this.FillBankInfo(raw, data);
            if (!this.hisTransReqUpdate.Update(raw))
            {
                throw new Exception("BIDV DPP notify-payment: cap nhat HIS_TRANS_REQ that bai " + raw.TRANS_REQ_CODE);
            }
            return BidvDppUtil.Status__Success;
        }

        /// <summary>Danh dau yeu cau thanh toan that bai (giong luong QR BIDV) de thu ngan doi soat/hoan tien</summary>
        private string SaveFailed(HIS_TRANS_REQ raw, BidvDppNotifyPaymentTDO data, string statusCode)
        {
            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
            this.FillBankInfo(raw, data);
            if (!this.hisTransReqUpdate.Update(raw))
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP notify-payment: cap nhat trang thai that bai cho HIS_TRANS_REQ loi " + raw.TRANS_REQ_CODE);
            }
            return statusCode;
        }

        private void FillBankInfo(HIS_TRANS_REQ raw, BidvDppNotifyPaymentTDO data)
        {
            raw.BANK = BidvDppUtil.BANK_CODE;
            raw.BANK_MESSAGE = data.remark;
            try
            {
                raw.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTransReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
