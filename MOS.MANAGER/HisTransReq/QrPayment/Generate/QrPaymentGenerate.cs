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
using MOS.MANAGER.Token;
using MOS.MANAGER.License;
using Inventec.Common.Logging;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.TDO;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class QrPaymentGenerate : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;
        private MBBankProccesor mBBankProccesor;
        private VCBankProccesor vCBankProccesor;
        private CTGBankProccesor cTGBankProccesor;
        private NAPASBankProccesor napasBankProccesor;
        private SHBBankProccesor shbBankProccesor;
        private VPBankProccesor vpBankProccesor;
        private BIDVBankProccesor bidvBankProccesor;
        private LPBankProccesor lpBankProccesor;
        private PVCBBankProccesor pvcbBankProccesor;
        private VietinBankProccesor vietinBankProccesor;
        private DLTWProccesor DLTWProccesor;
        private TCBBankProccesor tcbBankProccesor;
        private VCBAcqHubProccesor vcbAcqHubProccesor;


        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        internal QrPaymentGenerate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
            this.vCBankProccesor = new VCBankProccesor(param);
            this.mBBankProccesor = new MBBankProccesor(param);
            this.cTGBankProccesor = new CTGBankProccesor(param);
            this.napasBankProccesor = new NAPASBankProccesor(param);
            this.shbBankProccesor = new SHBBankProccesor(param);
            this.vpBankProccesor = new VPBankProccesor(param);
            this.bidvBankProccesor = new BIDVBankProccesor(param);
            this.lpBankProccesor = new LPBankProccesor(param);
            this.pvcbBankProccesor = new PVCBBankProccesor(param);
            this.vietinBankProccesor = new VietinBankProccesor(param);
            this.DLTWProccesor = new DLTWProccesor(param);
            this.tcbBankProccesor = new TCBBankProccesor(param);
            this.vcbAcqHubProccesor = new VCBAcqHubProccesor(param);
        }

        internal bool Run(QrPaymentGenerateTDO tdo, bool setWorkPlaceInfo, ref HIS_TRANS_REQ resultData)
        {
            resultData = null;
            bool flag = false;
            try
            {
                bool flag2 = true;
                bool returnResult = false;
                QrPaymentGenerateCheck qrPaymentGenerateCheck = new QrPaymentGenerateCheck(base.param);
                HisTransReqCheck hisTransReqCheck = new HisTransReqCheck(base.param);
                BillCheck billCheck = new BillCheck(base.param);
                HIS_TRANS_REQ transReq = new HIS_TRANS_REQ();
                HisTransReqCFG.MBBConfigInfo mbbBankConfig = null;
                HisTransReqCFG.VCBConfigInfo vcbBankConfig = null;
                HisTransReqCFG.SHBConfigInfo shbBankConfig = null;
                HisTransReqCFG.VPBankConfigInfo vpBankConfig = null;
                HisTransReqCFG.NAPASConfigInfo napasBankConfig = null;
                HisTransReqCFG.ConfigBIDVInfo bidvBankConfig = null;
                HisTransReqCFG.ConfigPVcombank pvcBankConfig = null;
                HisTransReqCFG.ConfigDLTWInfo dlTWConfig = null;
                HisTransReqCFG.ConfigTCBInfo tcbBankConfig = null;
                HIS_TRANS_REQ updateTransReq = null;
                HIS_BRANCH hisBranch = null;
                VerifyLicenseCheck verifyLicenseCheck = new VerifyLicenseCheck(base.param);
                string token = "";
                CTGConfigInfo ctgBankConfig = null;
                flag2 = flag2 && IsNotNull(tdo) && qrPaymentGenerateCheck.VerifyValid(tdo) && qrPaymentGenerateCheck.VerifyTransReq(tdo, ref transReq, ref returnResult);
                if (returnResult)
                {
                    return true;
                }
                if (flag2 && qrPaymentGenerateCheck.CheckConfig(tdo) && qrPaymentGenerateCheck.CheckBankConfig(tdo, ref mbbBankConfig, ref vcbBankConfig, ref napasBankConfig, ref ctgBankConfig, ref shbBankConfig, ref vpBankConfig, ref bidvBankConfig, ref pvcBankConfig, ref dlTWConfig, ref tcbBankConfig) && qrPaymentGenerateCheck.VerifyToken(tdo, pvcBankConfig, dlTWConfig, ref token) && qrPaymentGenerateCheck.VerifyBranch(transReq, setWorkPlaceInfo, ref hisBranch))
                {
                    if (!mBBankProccesor.Run(tdo, transReq, mbbBankConfig, hisBranch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "VCB" && VCBUtil.IsAcqHub(vcbBankConfig))
                    {
                        if (!vcbAcqHubProccesor.Run(tdo, transReq, vcbBankConfig, ref updateTransReq))
                        {
                            throw new Exception("Gọi ngân hàng Vietcombank (ACQHUB) sinh mã qr thất bại.");
                        }
                    }
                    else if (!vCBankProccesor.Run(tdo, transReq, vcbBankConfig, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "CTG" && !cTGBankProccesor.Run(tdo, transReq, ctgBankConfig, hisBranch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "NAPAS" && !napasBankProccesor.Run(tdo, transReq, napasBankConfig, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "SHB" && !shbBankProccesor.Run(tdo, transReq, shbBankConfig, token, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "VPB" && !vpBankProccesor.Run(tdo, transReq, vpBankConfig, token, hisBranch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng VPbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "BIDV" && !bidvBankProccesor.Run(tdo, transReq, bidvBankConfig, hisBranch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng BIDVBank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "LPBank" && !lpBankProccesor.Run(tdo, transReq, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng LPBank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "PVCB" && !pvcbBankProccesor.Run(tdo, transReq, pvcBankConfig, token, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng PVCB sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "Vietinbank" && !vietinBankProccesor.Run(tdo, transReq, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "DLTW" && !DLTWProccesor.Run(tdo, transReq, dlTWConfig, token, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == "TCB" && !tcbBankProccesor.Run(tdo, transReq, tcbBankConfig, hisBranch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Techcombank sinh mã qr thất bại.");
                    }
                    if (!hisTransReqUpdate.Update(updateTransReq))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }
                    resultData = new HIS_TRANS_REQ();
                    resultData = transReq;
                    flag = true;
                }
            }
            catch (Exception ex)
            {
                flag = false;
                LogSystem.Error(ex);
            }
            finally
            {
                if (flag)
                {
                    LogSystem.Info(LogUtil.TraceData("__INPUT_DATA__", tdo));
                    LogSystem.Info(LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return flag;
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
