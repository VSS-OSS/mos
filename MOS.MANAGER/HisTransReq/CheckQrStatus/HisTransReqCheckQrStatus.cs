using DevExpress.XtraRichEdit.Fields;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.HisTransReq;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.DLTW;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.Napas;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    partial class HisTransReqCheckQrStatus : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;

        internal HisTransReqCheckQrStatus()
            : base()
        {
        }

        internal HisTransReqCheckQrStatus(CommonParam param)
            : base(param)
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool CheckQrStatus(long id, ref V_HIS_TRANS_REQ resultData)
        {
            try
            {
                HIS_TRANS_REQ tranReq = new HisTransReqGet().GetById(id);
                if (tranReq == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReqNaPas_KhongTimThayYeuCauThanhToan, param.LanguageCode, id.ToString());
                    return false;
                }
                //if (tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED || tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
                //{
                //    var msg = tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED ? LibraryMessage.Message.Enum.HisTransReqNaPas_YeuCauDaHoanThanh : LibraryMessage.Message.Enum.HisTransReqNaPas_YeuCauDaThatbaiVaKetThuc;
                //    MessageUtil.SetMessage(param, msg);
                //    return false;
                //}
                if (string.IsNullOrWhiteSpace(tranReq.BANK))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReqNaPas_KhongXacDinhDuocThongTinDinhDanh);
                    return false;
                }
                if (tranReq.BANK == BankUtil.BANK_NAPAS_STR)
                {
                    var configBank = HisTransReqCFG.CONFIG_NAPAS_INFO;
                    if (configBank == null)
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReqNaPas_ThieuThongTin, NapasApiService.PARTNER,
                            "Chưa cấu hình tài khoản NAPAS (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.NAPASInfo)");
                        return false;
                    }
                    NapasApiService napasService = new NapasApiService();
                    var loginResult = napasService.NapasLogin();
                    if (loginResult == null || !loginResult.IsSuccess)
                    {
                        // vCong 62522: trước đây trả về thất bại mà không kèm thông báo nào
                        IntegrationErrorUtil.SetException(param, LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, NapasApiService.PARTNER,
                            napasService.LastError ?? IntegrationHttpError.NoResponse(NapasApiService.PARTNER, "đăng nhập (lấy token)"));
                        return false;
                    }
                    if (!string.IsNullOrWhiteSpace(tranReq.TRANS_REQ_CODE))
                    {
                        DateTime? createTime = null;
                        if (tranReq.CREATE_TIME.HasValue)
                        {
                            createTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(tranReq.CREATE_TIME.Value);
                        }
                        string transDateTimeStr = createTime.HasValue ? createTime.Value.ToString("yyyy-MM-ddTHH:mm:ss+07:00") : DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss+07:00");
                        var resquest = new NapasCheckStatusRequestTDO();
                        resquest.caseId = tranReq.TRANS_REQ_CODE;
                        resquest.creationDateTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss+07:00");
                        var orderCodePadded = (tranReq.ORDER_CODE ?? "0").PadLeft(7, '0');
                        resquest.id = string.Format("{0}{1}", configBank.acquierOrBnb, orderCodePadded);
                        resquest.transDateTime = transDateTimeStr;
                        resquest.amount = tranReq.AMOUNT;
                        resquest.issueBank = tranReq.BANK_TRANS_CODE;
                        resquest.shortSourceAccount = null;
                        resquest.refId = null;
                        resquest.addedInfo = null;
                        var responseObj = napasService.NapasCheckTranReqStatus(loginResult.AccessToken, resquest);
                        if (responseObj != null)
                        {
                            try
                            {
                                string statusCode = responseObj.status;
                                if (statusCode == BankUtil.STATUS_CODE_SUCCESS)
                                {
                                    V_HIS_TRANS_REQ viewTranReq = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                                    resultData = viewTranReq;
                                    return false;
                                }
                                else
                                {
                                    string msgBank = !string.IsNullOrEmpty(responseObj.refId) ? string.Format("Giao dịch thất bại - RefId: {0}", responseObj.refId) : "Giao dịch không thành công.";
                                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReqNaPas_GiaoDichKhongThanhCong, param.LanguageCode, msgBank);
                                    return false;
                                }
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error("Lỗi khi parse JSON Napas: " + ex.Message);
                                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReqNaPas_GiaoDichKhongThanhCong);
                                return false;
                            }
                        }
                        else
                        {
                            // vCong 62522: không nhận được kết quả tra cứu là lỗi khi gọi NAPAS (không phải giao dịch thất bại) -> báo rõ nguồn lỗi
                            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(
                                napasService.LastError ?? IntegrationHttpError.NoResponse(NapasApiService.PARTNER, "tra cứu trạng thái giao dịch"),
                                NapasApiService.PARTNER, null, "Kiểm tra trạng thái giao dịch NAPAS thất bại"));
                            return false;
                        }
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán Napas không có mã giao dịch ngân hàng.");
                        return false;
                    }
                }
                else if (tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_CTG_STR || tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_Vietinbank_STR)
                {
                    VietinbankCheckResponseTDO response = null;
                    HIS_TRANS_REQ dataUpdate = null;
                    if (!new VietinBankProccesor(param).Run(tranReq, ref dataUpdate, ref response))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Kiem tra trang thai giao dich that bai");
                        return false;
                    }
                    if (dataUpdate != null && !this.TransactionProcess(dataUpdate, response.data.info.transactionData.FirstOrDefault().amount, response.data.info.transactionData.FirstOrDefault().bankTransId))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    resultData = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                    return true;
                }
                else if (tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_PVCB_STR)
                {
                    PVComBankCheckTransactionResponseTDO response = null;
                    HIS_TRANS_REQ dataUpdate = null;
                    if (!new PVCBBankProccesor(param).Run(tranReq, ref dataUpdate, ref response))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Kiem tra trang thai giao dich that bai");
                        return false;
                    }
                    if (dataUpdate != null && !this.TransactionProcess(dataUpdate, response.data.amount,response.data.tranId))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    resultData = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                    return true;
                }
                else if (tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_VPBank_STR)
                {
                    QrPaymentVPBankCheckTransactionResultTDO response = null;
                    HIS_TRANS_REQ dataUpdate = null;
                    if (!new VPBankProccesor(param).Run(tranReq, ref dataUpdate, ref response))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Kiem tra trang thai giao dich that bai");
                        return false;
                    }
                    //Chi ghi nhan thu tien khi VPBank bao status = 1 (Thanh cong). Con lai chi luu ket qua van tin
                    if (dataUpdate != null)
                    {
                        if (response.status == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.VPBANK_CHECK_STATUS_SUCCESS
                            && tranReq.TRANS_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                        {
                            if (!this.TransactionProcess(dataUpdate, response.amount, response.billNumber))
                            {
                                throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                            }
                        }
                        else if (!DAOWorker.HisTransReqDAO.Update(dataUpdate))
                        {
                            throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                        }
                    }

                    resultData = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                    return true;
                }
                else if (tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_DLTW_STR)
                {
                    QrPaymentDLTWCheckStatusResponseTDO response = null;
                    HIS_TRANS_REQ dataUpdate = null;
                    if (!new DLTWProccesor(param).Run(tranReq, ref dataUpdate, ref response))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Kiem tra trang thai giao dich that bai");
                        return false;
                    }
                    if (dataUpdate != null && response.result.status == (int)HISPaymentStatus.Paid && !this.TransactionProcess(dataUpdate, tranReq.AMOUNT.ToString(), tranReq.TRANS_REQ_CODE))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    resultData = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                    return true;
                }
                else if (tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_TCB_STR)
                {
                    MOS.TDO.TCBInquiryResultTDO response = null;
                    HIS_TRANS_REQ dataUpdate = null;
                    if (!new TCBBankProccesor(param).Run(tranReq, ref dataUpdate, ref response))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Kiem tra trang thai giao dich TCB that bai");
                        return false;
                    }

                    //BR-05: chi ghi nhan thu tien khi ngan hang bao SUCCESS va so tien da hach toan du
                    if (dataUpdate != null
                        && response.transaction_status == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.TCB_STATUS_SUCCESS
                        && response.accounted_amount >= tranReq.AMOUNT
                        && tranReq.TRANS_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED
                        && !this.TransactionProcess(dataUpdate, tranReq.AMOUNT.ToString(), response.ft_id))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    resultData = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                    return true;
                }
                else if (tranReq.BANK == MOS.MANAGER.HisTransReq.QrPayment.BankUtil.BANK_VCB_STR
                    && MOS.MANAGER.HisTransReq.VCB.VCBUtil.IsAcqHub(HisTransReqCFG.CONFIG_VCB_INFO))
                {
                    MOS.TDO.VCBAcqInquiryResultTDO response = null;
                    HIS_TRANS_REQ dataUpdate = null;
                    if (!new VCBankProccesor(param).Run(tranReq, ref dataUpdate, ref response))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Kiem tra trang thai giao dich VCB that bai");
                        return false;
                    }

                    if (dataUpdate != null)
                    {
                        //Chi ghi nhan thu tien khi VCB bao payStatus 4/5/55 va so tien du. Con lai chi luu ket qua van tin
                        decimal paidAmount = response.amount ?? 0;
                        if (MOS.MANAGER.HisTransReq.VCB.VCBUtil.IsPayStatusSuccess(response.payStatus)
                            && paidAmount >= MOS.MANAGER.HisTransReq.VCB.VCBUtil.RoundAmount(tranReq.AMOUNT)
                            && tranReq.TRANS_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                        {
                            if (!this.TransactionProcess(dataUpdate, tranReq.AMOUNT.ToString(), tranReq.BANK_TRANS_CODE))
                            {
                                throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                            }
                        }
                        else if (!DAOWorker.HisTransReqDAO.Update(dataUpdate))
                        {
                            throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                        }
                    }

                    resultData = new HisTransReqDAO().GetViewById(id, new HisTransReqSO());
                    return true;
                }
                else
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReqNaPas_TinhNangDangPhatTrienVuiLongThuLaiSau);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        private bool TransactionProcess(HIS_TRANS_REQ raw, string amountRes, string bankTransId)
        {
            try
            {
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                //TKT-63: giao dich dang o trang thai "Tien da ve chua gach no" thi KHONG chot
                //lan hai o day. Neu khong chan, nguoi dung bam Kiem tra trang thai se lap them
                //bien lai cho giao dich ma ke toan dang xu ly tay tren man Danh sach QR.
                if (HisTransReqCFG.QRPAYMENT_AUTO_CREDIT_MODE
                    && raw.SETTLE_STT == (short)HisTransReqCFG.SettleStt.CREDITED_UNSETTLED)
                {
                    Inventec.Common.Logging.LogSystem.Info(string.Format(
                        "TKT-63: bo qua chot trang thai vi giao dich dang cho ke toan xu ly. TRANS_REQ_ID = {0}", raw.ID));
                    return false;
                }

                BillCheck billChecker = new BillCheck(param);
                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                {
                    if (requestRoom == null)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                        return false;
                    }
                    else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                    {
                        Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                        return false;
                    }
                }
                if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                    return false;
                }
                if (raw.TREATMENT_ID.HasValue && !billChecker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                {
                    Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich TreatmentFee");
                    return false;
                }
                decimal? amount = decimal.Parse(amountRes);
                List<HIS_TRANSACTION> transactions = null;
                bool checkTransaction = true;
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                {
                    checkTransaction = billChecker.VerifyTransaction(raw.ID, ref transactions, amount);
                }
                if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_ACTIVE != Constant.IS_TRUE && (!treatmentFee.IS_LOCK_HEIN.HasValue || treatmentFee.IS_LOCK_HEIN.Value != Constant.IS_TRUE))
                {
                    Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                {
                    Inventec.Common.Logging.LogSystem.Error(string.Join(", ", param.Messages));
                    return false;
                }
                else
                {
                    List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                    {
                        hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                    }

                    if (CheckSeseTransReq(hisSeseTransReq))
                    {
                        V_HIS_TREATMENT_FEE_1 hisTreatmentFee = null;
                        if (raw.TREATMENT_ID.HasValue)
                        {
                            hisTreatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                        }
                        List<HIS_SERE_SERV> sereServ = null;
                        HIS_DEPOSIT_REQ depositReq = null;
                        if (CheckAmount(hisTreatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                        {
                            string tranDateNow = Inventec.Common.DateTime.Get.Now().ToString();
                            //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                            if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, bankTransId, tranDateNow))
                            {
                                Inventec.Common.Logging.LogSystem.Error("Tạo Giao dịch thất bại");
                                //throw new Exception("Tạo Giao dịch thất bại");
                            }
                            else
                            {
                                try
                                {
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                                }
                                catch (Exception ex)
                                {
                                    Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                                    Inventec.Common.Logging.LogSystem.Error(ex);
                                }
                            }
                        }
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã transId = {0} đã được thanh toán ", bankTransId));
                    }
                }


                if (!DAOWorker.HisTransReqDAO.Update(raw))
                {
                    throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("data", raw));
                }

            }
            catch (Exception)
            {

                throw;
            }
            return true;
        }

        internal bool CheckSeseTransReq(List<HIS_SESE_TRANS_REQ> hisSeseTransReq)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(hisSeseTransReq))
                {
                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE");
                    sb.Append(" (EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" OR EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0))) ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>(); //bind IN-list qua SqlBind.AddIn (thay AddInClause)
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        Inventec.Common.Logging.LogSystem.Error("Tồn tại dịch vụ đã được thanh toán. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không có chi tiết giao dịch");
                        return false;
                    }

                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0)) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEBT E WHERE SESE.ID = E.SERE_SERV_ID AND NVL(E.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.VIR_TOTAL_PATIENT_PRICE > 0 ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    SqlBind.AddP(ps, treatmentFee.ID); //:param1 dung truoc %IN_CLAUSE%, DAO bind theo vi tri => AddP truoc roi moi AddIn
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

                    if (!IsNotNullOrEmpty(sereServ) || sereServ.Count != hisSeseTransReq.Count)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Có sai khác giữa chi tiết yêu cầu thanh toán và chi tiết dịch vụ. HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Có sai khác giữa chi tiết giao dịch và dịch vụ. HIS_SESE_TRANS_REQ.ID:{0}, PRICE:{1}, VIR_TOTAL_PATIENT_PRICE:{2}", sst.ID, sst.PRICE, ss.VIR_TOTAL_PATIENT_PRICE));
                            valid = false;
                            break;
                        }
                    }
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    HisDepositReqFilterQuery filter = new HisDepositReqFilterQuery();
                    filter.TRANS_REQ_ID = raw.ID;
                    List<HIS_DEPOSIT_REQ> depositReqs = new HisDepositReqGet().Get(filter);
                    if (!IsNotNullOrEmpty(depositReqs) || depositReqs.Count != 1)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Không tim được yêu cầu tạm ứng hoặc có nhiều hơn 1 yêu cầu tạm ứng theo HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu tạm ứng đã đóng tiền hoặc sai số tiền tạm ứng. HIS_TRANS_REQ.ID: {0}, DEPOSIT_AMOUNT: {1},REQ_AMOUNT: {2} ", raw.ID, depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        Inventec.Common.Logging.LogSystem.Warn("Loi du lieu");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        Inventec.Common.Logging.LogSystem.Warn(string.Format("Số tiền còn lại không khớp với yêu cầu thanh toán. unpaid:{0}, HIS_TRANS_REQ.AMOUNT ", unpaid, raw.AMOUNT));
                        return false;
                    }

                    //thanh toán ra viện nên lấy tất cả dịch vụ chưa thanh toán.
                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 "); ;
                    if (!HisTransactionCFG.IS_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION)
                    {
                        sb.Append(" AND NVL(SESE.VIR_TOTAL_PATIENT_PRICE,0) > 0 ");
                    }
                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sb.ToString(), treatmentFee.ID);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
