using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Net.Http;
using MOS.TDO;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.MBB
{
    class QrPaymentMBbank : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;
        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        internal QrPaymentMBbank(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(QrPaymentMBbankTDO tdo, ref QrPaymentMBbankResultTDO resultData)
        {
            resultData = new QrPaymentMBbankResultTDO();
            bool result = false;
            try
            {
                bool valid = true;
                QrPaymentMBbankCheck checker = new QrPaymentMBbankCheck(param);
                BillCheck billChecker = new BillCheck(param);
                HIS_TRANS_REQ transReq = null;
                V_HIS_ROOM requestRoom = null;
                List<HIS_TRANSACTION> lstHisTransaction = null;
                List<HIS_SESE_TRANS_REQ> lstSereTransReq = null;
                List<HIS_SERE_SERV> lstSereServ = null;
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                HIS_DEPOSIT_REQ depositReq = null;
                valid = valid && IsNotNull(tdo);
                valid = valid && checker.VerifyValid(tdo, resultData);
                valid = valid && checker.VerifyInputCode(tdo, resultData);
                valid = valid && checker.CheckConfig(resultData);
                valid = valid && checker.CheckMac(tdo, resultData);
                valid = valid && checker.VerifyTransReq(tdo, resultData,ref lstSereTransReq, ref transReq, ref treatmentFee, ref lstSereServ, ref depositReq);
                if (valid && transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                {
                    valid = billChecker.VerifyTransaction(transReq.ID, ref lstHisTransaction, transReq.AMOUNT);
                }
                valid = valid && checker.ValidConfig(resultData, transReq, ref requestRoom);

                
                //cap nhat yeu cau thanh toan ve that bai
                if (!valid)
                {
                    if (string.IsNullOrWhiteSpace(resultData.status))
                    {
                        resultData.status = BankUtil.MBB_PaymentCode__Failed;
                        resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                        resultData.message = "transaction invalid";
                    }

                    if (IsNotNull(transReq))
                    {
                        transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        transReq.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(tdo);
                        if (!hisTransReqUpdate.Update(transReq))
                        {
                            throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                        }
                    }
                    result = false;
                }
                else if (valid)
                {
                    if (!new HisTransReqBankCreateProccesor(param).Run(transReq, lstSereTransReq, requestRoom, lstSereServ, depositReq, lstHisTransaction, treatmentFee, tdo.pg_issuer_txn_reference, tdo.pg_paytime))
                    {
                        resultData.status = BankUtil.MBB_PaymentCode__Failed;
                        resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                        resultData.message = "transaction invalid";
                        transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                    }
                    else
                    {
                        resultData.status = BankUtil.MBB_PaymentCode__Success;
                        resultData.message = "success";
                        try
                        {
                            transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                            transReq.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(tdo);
                            transReq.BANK_TRANS_CODE = tdo.pg_issuer_txn_reference;
                            transReq.BANK = BankUtil.BANK_MBB_STR;
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                            Inventec.Common.Logging.LogSystem.Error(ex);
                        }
                    }
                    if (!hisTransReqUpdate.Update(transReq))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
                resultData.status = BankUtil.MBB_PaymentCode__Failed;
                resultData.error_code = BankUtil.MBB_ErrorCode__OrderInvalid;
                resultData.message = "transaction invalid";
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            finally
            {
                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                if (result)
                {
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", tdo));
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return result;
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
