using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.License;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.GenerateImg
{
    class QrPaymentGenerateImg : BusinessBase
    {
        private BIDVProcessor bidvProcessor;

        internal QrPaymentGenerateImg(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.bidvProcessor = new BIDVProcessor(param);

        }

        internal bool Run(QrPaymentGenerateTDO tdo, bool setWorkPlaceInfo, ref QrPaymentGenerateResultTDO resultData)
        {
            resultData = null;
            bool result = false;
            try
            {
                bool valid = true;
                bool returnResult = false;
                QrPaymentGenerateImgCheck checker = new QrPaymentGenerateImgCheck(param);
                HisTransReqCheck transChecker = new HisTransReqCheck(param);
                HIS_TRANS_REQ transReq = null;
                MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo bidvConfig = null;
                HIS_BRANCH branch = null;
                VerifyLicenseCheck checkLiciense = new VerifyLicenseCheck(param);
                valid = valid && IsNotNull(tdo);
                valid = valid && checker.VerifyValid(tdo);
                valid = valid && checker.VerifyBank(tdo);
                valid = valid && checker.VerifyTransReq(tdo, ref transReq);
                if (returnResult)
                {
                    return true;
                }
                valid = valid && checker.CheckConfig(tdo);
                valid = valid && checker.CheckBankConfig(tdo, ref bidvConfig);
                valid = valid && checker.VerifyBranch( transReq,setWorkPlaceInfo, ref branch);
                valid = valid && checkLiciense.VerifyLicense(branch.HEIN_MEDI_ORG_CODE, VerifyLicenseCheck.AppCode.QRPAY_STR + tdo.Bank);

                if (valid)
                {
                    string qrcodeBase64 = "";
                    if (!this.bidvProcessor.Run(tdo, transReq, bidvConfig, ref qrcodeBase64))
                    {
                        throw new Exception("bidvProcessor. Ket thuc nghiep vu");
                    }
                    resultData = new QrPaymentGenerateResultTDO();
                    resultData.ImgQrBase64 = qrcodeBase64;
                    resultData.TransReqId = transReq.ID;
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
