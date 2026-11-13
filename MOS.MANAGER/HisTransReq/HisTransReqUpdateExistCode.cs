using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTransReq.QrPayment.Cancel;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.MANAGER.HisTransReq.QrPayment;
using System.Threading;
using MOS.MANAGER.HisTransReq.UpdateCancel;

namespace MOS.MANAGER.HisTransReq
{
    partial class HisTransReqUpdate : BusinessBase
    {
        private List<HIS_TRANS_REQ> beforeUpdateHisTransReqs = new List<HIS_TRANS_REQ>();

        internal HisTransReqUpdate()
            : base()
        {

        }

        internal HisTransReqUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TRANS_REQ data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransReqCheck checker = new HisTransReqCheck(param);
                QrPaymentCancleCheck cancelCheck = new QrPaymentCancleCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TRANS_REQ raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && this.KeepPendingBankPayment(raw, data);
                if (valid)
                {
                    if (!DAOWorker.HisTransReqDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransReq_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("data", data));
                    }

                    //neu la giao dich QR thi tao tien trinh de goi ngan hang huy giao dich QR
                    if (data.TRANS_REQ_STT_ID.HasValue && data.TRANS_REQ_STT_ID.Value != raw.TRANS_REQ_STT_ID.Value && data.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL && !string.IsNullOrWhiteSpace(data.BANK) && !string.IsNullOrWhiteSpace(data.QR_TEXT) && string.IsNullOrWhiteSpace(data.BANK_MESSAGE))
                    {
                        Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessCallBank));
                        ThreadProcessCallBankData threadData = new ThreadProcessCallBankData();
                        threadData.TransReq = data;
                        thread.Start(threadData);
                    }
                    this.beforeUpdateHisTransReqs.Add(raw);

                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ThreadProcessCallBank(object threadData)
        {
            try
            {
                ThreadProcessCallBankData td = (ThreadProcessCallBankData)threadData;
                HIS_TRANS_REQ data = td.TransReq;

                if (data.BANK == BankUtil.BANK_PVCB_STR)
                {
                    PVCBBankProccesor pvcbBankProccesor = new PVCBBankProccesor(param);
                    if (!pvcbBankProccesor.Run(data))
                    {
                        throw new Exception("Goi ngan hang PVCB huy qr that bai.");
                    }
                }
                if (data.BANK == BankUtil.BANK_VPBank_STR)
                {
                    VPBankProccesor vpBankProccesor = new VPBankProccesor(param);
                    if (!vpBankProccesor.Run(data))
                    {
                        throw new Exception("Goi ngan hang VPBank huy qr that bai.");
                    }
                }
                if (data.BANK == BankUtil.BANK_VCB_STR)
                {
                    //Chi goi ngan hang voi chuan VCB Acquirer Hub; luong VCB cu bo qua nhu truoc.
                    //Den day YCTT da o trang thai Huy trong DB, ngan hang tu choi thi chi ghi log de doi soat thu cong.
                    MOS.MANAGER.HisTransReq.QrPayment.Cancel.VCBankProccesor vcbBankProccesor =
                        new MOS.MANAGER.HisTransReq.QrPayment.Cancel.VCBankProccesor(param);
                    if (!vcbBankProccesor.Run(data))
                    {
                        LogSystem.Error(string.Format(
                            "VCB: HIS da huy yeu cau thanh toan nhung NGAN HANG CHUA HUY duoc hoa don. "
                            + "Can kiem tra thu cong. TRANS_REQ_CODE={0}, paymentRef={1}, EXPIRED_TIME={2}",
                            data.TRANS_REQ_CODE, data.BANK_TRANS_CODE, data.EXPIRED_TIME));
                    }
                }
                if (data.BANK == BankUtil.BANK_TCB_STR)
                {
                    //Luu y: den day yeu cau thanh toan DA duoc cap nhat sang trang thai Huy trong DB.
                    //Neu ngan hang tu choi huy (vi du 4000010 - giao dich da phat sinh tien) thi khong the
                    //quay lai trang thai cu tu tien trinh nen duoc nua, chi ghi log de doi soat thu cong.
                    MOS.MANAGER.HisTransReq.QrPayment.Cancel.TCBBankProccesor tcbBankProccesor =
                        new MOS.MANAGER.HisTransReq.QrPayment.Cancel.TCBBankProccesor(param);
                    if (!tcbBankProccesor.Run(data))
                    {
                        LogSystem.Error(string.Format(
                            "TCB: HIS da huy yeu cau thanh toan nhung NGAN HANG CHUA HUY duoc ma QR. "
                            + "Ma QR con hieu luc ben TCB den khi het han, benh nhan quet ma cu van co the chuyen tien. "
                            + "Can kiem tra thu cong. TRANS_REQ_CODE={0}, transaction_log_id={1}, EXPIRED_TIME={2}",
                            data.TRANS_REQ_CODE, data.REQUEST_ID, data.EXPIRED_TIME));
                    }
                }
                if (data.BANK == BankUtil.BANK_MBB_STR)
                {
                    //Luu y: den day yeu cau thanh toan DA duoc cap nhat sang trang thai Huy trong DB.
                    //Neu MB khong huy duoc (vi du 4320 - ma QR da duoc thanh toan) thi khong the
                    //quay lai trang thai cu tu tien trinh nen duoc nua, chi ghi log de doi soat thu cong.
                    MOS.MANAGER.HisTransReq.QrPayment.Cancel.MBBankProccesor mbBankProccesor =
                        new MOS.MANAGER.HisTransReq.QrPayment.Cancel.MBBankProccesor(param);
                    if (!mbBankProccesor.Run(data))
                    {
                        LogSystem.Error(string.Format(
                            "MBB: HIS da huy yeu cau thanh toan nhung NGAN HANG CHUA HUY duoc ma QR. "
                            + "Ma QR con hieu luc ben MB den khi het han, benh nhan quet ma cu van co the chuyen tien. "
                            + "Can kiem tra thu cong. TRANS_REQ_CODE={0}, ORDER_CODE={1}, EXPIRED_TIME={2}",
                            data.TRANS_REQ_CODE, data.ORDER_CODE, data.EXPIRED_TIME));
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Yeu cau ngan hang da bao thanh toan (callback co chu ky da luu) nhung HIS chua ghi nhan duoc giao dich
        /// (dang cho ngan hang goi lai/tien trinh bu): khong cho huy/doi trang thai tu may tram,
        /// va khong de du lieu cu tu may tram xoa mat thong tin ngan hang da luu.
        /// </summary>
        private bool KeepPendingBankPayment(HIS_TRANS_REQ raw, HIS_TRANS_REQ data)
        {
            if (!HisTransReqUtil.IsPendingBankPayment(raw))
            {
                return true;
            }
            if (data.TRANS_REQ_STT_ID != raw.TRANS_REQ_STT_ID)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_DonHangDaDuocThanhToan);
                LogSystem.Warn(string.Format("Chan cap nhat trang thai yeu cau {0} ({1} -> {2}): ngan hang da bao thanh toan (transId {3}), HIS dang cho ghi nhan giao dich.", raw.TRANS_REQ_CODE, raw.TRANS_REQ_STT_ID, data.TRANS_REQ_STT_ID, raw.BANK_TRANS_CODE));
                return false;
            }
            data.BANK = raw.BANK;
            data.BANK_TRANS_CODE = raw.BANK_TRANS_CODE;
            data.BANK_JSON_DATA = raw.BANK_JSON_DATA;
            data.BANK_MESSAGE = raw.BANK_MESSAGE;
            return true;
        }

        internal bool UpdateList(List<HIS_TRANS_REQ> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransReqCheck checker = new HisTransReqCheck(param);
                List<HIS_TRANS_REQ> listRaw = new List<HIS_TRANS_REQ>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    //valid = valid && checker.ExistsCode(data.TRANS_REQ_CODE, data.ID);
                }
                if (valid)
                {
                    if (!DAOWorker.HisTransReqDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransReq_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.beforeUpdateHisTransReqs.AddRange(listRaw);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisTransReqs))
            {
                if (!DAOWorker.HisTransReqDAO.UpdateList(this.beforeUpdateHisTransReqs))
                {
                    LogSystem.Warn("Rollback du lieu HisTransReq that bai, can kiem tra lai." + LogUtil.TraceData("HisTransReqs", this.beforeUpdateHisTransReqs));
                }
                this.beforeUpdateHisTransReqs = null;
            }
        }
    }
}
