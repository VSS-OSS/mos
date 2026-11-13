using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.QrPayment.Cancel;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Huy cac ma QR cua don thuoc mua ngoai da qua thoi han.
    /// KHONG tac dong toi don thuoc va phieu xuat: benh nhan van ra quay tra tien mat binh thuong.
    /// </summary>
    public class HisTransReqAutoCancelExpiredQr : BusinessBase
    {
        private static bool IsRunning;

        public HisTransReqAutoCancelExpiredQr()
            : base()
        {
        }

        public HisTransReqAutoCancelExpiredQr(CommonParam param)
            : base(param)
        {
        }

        public void Run()
        {
            try
            {
                if (IsRunning)
                {
                    LogSystem.Info("Tien trinh huy ma QR qua han dang chay. Khong khoi tao tien trinh khac.");
                    return;
                }

                IsRunning = true;

                if (!HisServiceReqCFG.QR_PAYMENT_FOR_OUT_STOCK_PRES)
                {
                    LogSystem.Info("Chua bat cau hinh ma QR cho don thuoc mua ngoai. Khong xu ly.");
                    return;
                }

                long now = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now) ?? 0;

                string sql = "SELECT * FROM HIS_TRANS_REQ"
                    + " WHERE TRANS_REQ_TYPE = :param1"
                    + " AND TRANS_REQ_STT_ID = :param2"
                    + " AND EXPIRED_TIME IS NOT NULL"
                    + " AND EXPIRED_TIME <= :param3"
                    + " AND NVL(IS_DELETE, 0) = 0"
                    //Ngan hang da bao thanh toan, HIS dang cho ghi nhan (xem HisTransReqUtil.IsPendingBankPayment) => khong huy
                    + " AND NOT (NVL(BANK, '-') = '" + MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_CTG_STR + "' AND BANK_TRANS_CODE IS NOT NULL AND BANK_JSON_DATA IS NOT NULL)";

                List<HIS_TRANS_REQ> expireds = DAOWorker.SqlDAO.GetSql<HIS_TRANS_REQ>(sql,
                    (long)HisTransReqUtil.TRANS_REQ_TYPE__BY_OUT_STOCK_PRES,
                    IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST,
                    now);

                if (!IsNotNullOrEmpty(expireds))
                {
                    LogSystem.Info("Khong co ma QR don thuoc mua ngoai nao qua han.");
                    return;
                }

                LogSystem.Info("So ma QR don thuoc mua ngoai qua han can huy: " + expireds.Count);

                foreach (HIS_TRANS_REQ transReq in expireds)
                {
                    this.CancelOne(transReq);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            finally
            {
                IsRunning = false;
            }
        }

        /// <summary>
        /// Huy tung ma mot, loi cua ma nay khong duoc lam dung ca tien trinh.
        /// </summary>
        private void CancelOne(HIS_TRANS_REQ transReq)
        {
            try
            {
                QrPaymentCancelSDO cancelSdo = new QrPaymentCancelSDO();
                cancelSdo.TransReqId = transReq.ID;
                cancelSdo.Bank = transReq.BANK;

                CommonParam paramCommon = new CommonParam();
                if (!new QrPaymentCancle(paramCommon).Run(cancelSdo))
                {
                    LogSystem.Warn("Huy ma QR qua han that bai. TRANS_REQ_CODE: " + transReq.TRANS_REQ_CODE);
                }
                else
                {
                    LogSystem.Info("Da huy ma QR qua han. TRANS_REQ_CODE: " + transReq.TRANS_REQ_CODE);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
