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
using MOS.SDO;

namespace MOS.MANAGER.HisTransReq.QrPayment.Cancel
{
    class QrPaymentCancle : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;
        private VCBankProccesor vCBankProccesor;
        private SHBBankProccesor shbBankProccesor;
        private TCBBankProccesor tcbBankProccesor;
        private MBBankProccesor mbBankProccesor;

        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        internal QrPaymentCancle(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
            this.vCBankProccesor = new VCBankProccesor(param);
            this.shbBankProccesor = new SHBBankProccesor(param);
            this.tcbBankProccesor = new TCBBankProccesor(param);
            this.mbBankProccesor = new MBBankProccesor(param);
        }

        internal bool Run(QrPaymentCancelSDO tdo)
        {
            HIS_TRANS_REQ resultData = new HIS_TRANS_REQ();
            bool result = false;
            try
            {
                bool valid = true;
                string token = "";
                bool returnResult = false;
                HisTransReqCFG.SHBConfigInfo shbBankConfig = null;
                QrPaymentCancleCheck checker = new QrPaymentCancleCheck(param);
                HisTransReqCheck transChecker = new HisTransReqCheck(param);
                BillCheck billChecker = new BillCheck(param);
                valid = valid && IsNotNull(tdo);
                valid = valid && checker.VerifyValid(tdo);
                //valid = valid && checker.VerifyBank(tdo);
                valid = valid && checker.VerifyTransReq(tdo, ref resultData, ref returnResult);
                if (returnResult)
                {
                    return true;
                }
                valid = valid && checker.CheckConfig(tdo);
                valid = valid && checker.CheckBankConfig(tdo, ref shbBankConfig);
                valid = valid && checker.VerifyToken(tdo, ref token);
                if (valid)
                {
                    //chua tich hop
                    if (tdo.Bank == BankUtil.BANK_VCB_STR && !this.vCBankProccesor.Run(tdo, resultData))
                    {
                        throw new Exception("Gọi ngân hàng huy qr thất bại.");
                    }

                    if (tdo.Bank == BankUtil.BANK_SHB_STR && !this.shbBankProccesor.Run(tdo, resultData, shbBankConfig, token))
                    {
                        throw new Exception("Gọi ngân hàng SHB hủy mã qr thất bại.");
                    }

                    if (tdo.Bank == BankUtil.BANK_TCB_STR && !this.tcbBankProccesor.Run(tdo, resultData))
                    {
                        //TCB tu choi huy (vi du giao dich da phat sinh tien) -> KHONG dat YCTT ve trang thai Huy
                        throw new Exception("Gọi ngân hàng Techcombank hủy mã qr thất bại.");
                    }

                    if (tdo.Bank == BankUtil.BANK_MBB_STR && !this.mbBankProccesor.Run(tdo, resultData))
                    {
                        //MB tu choi huy (vi du 4320 - ma QR da duoc thanh toan) -> KHONG dat YCTT ve trang thai Huy
                        throw new Exception("Gọi ngân hàng MBBank hủy mã qr thất bại.");
                    }
                    resultData.TRANS_REQ_STT_ID = BankUtil.TRANS_REQ_STT_ID_CANCLE;
                    if (!hisTransReqUpdate.Update(resultData))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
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
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
