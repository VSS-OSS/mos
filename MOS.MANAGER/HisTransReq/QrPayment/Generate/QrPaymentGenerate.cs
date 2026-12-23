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

        internal bool Run(TDO.QrPaymentGenerateTDO tdo, bool setWorkPlaceInfo, ref HIS_TRANS_REQ resultData)
        {
            resultData = null;
            bool result = false;
            try
            {
                bool valid = true;
                bool returnResult = false;
                QrPaymentGenerateCheck checker = new QrPaymentGenerateCheck(param);
                HisTransReqCheck transChecker = new HisTransReqCheck(param);
                BillCheck billChecker = new BillCheck(param);
                HIS_TRANS_REQ transReq = new HIS_TRANS_REQ();
                HisTransReqCFG.MBBConfigInfo mbbBankConfig = null;
                HisTransReqCFG.VCBConfigInfo vcbBankConfig = null;
                HisTransReqCFG.SHBConfigInfo shbBankConfig = null;
                HisTransReqCFG.VPBankConfigInfo vpBankConfig = null;
                HisTransReqCFG.NAPASConfigInfo napasBankConfig = null;
                HisTransReqCFG.ConfigBIDVInfo bidvBankConfig = null;
                HisTransReqCFG.ConfigPVcombank pvcBankConfig = null;
                HisTransReqCFG.ConfigDLTWInfo dltwConfig = null;
                HisTransReqCFG.ConfigTCBInfo tcbBankConfig = null;
                HIS_TRANS_REQ updateTransReq = null;
                HIS_BRANCH branch = null;
                VerifyLicenseCheck checkLiciense = new VerifyLicenseCheck(param);
                string token = "";
                CTGConfigInfo cTGConfigInfo = null;
                valid = valid && IsNotNull(tdo);
                valid = valid && checker.VerifyValid(tdo);
                valid = valid && checker.VerifyTransReq(tdo, ref transReq, ref returnResult);
                if (returnResult)
                {
                    return true;
                }
                valid = valid && checker.CheckConfig(tdo);
                valid = valid && checker.CheckBankConfig(tdo, ref mbbBankConfig, ref vcbBankConfig, ref napasBankConfig, ref cTGConfigInfo, ref shbBankConfig, ref vpBankConfig, ref bidvBankConfig, ref pvcBankConfig, ref dltwConfig, ref tcbBankConfig);
                valid = valid && checker.VerifyToken(tdo, pvcBankConfig,dltwConfig, ref token);
                valid = valid && checker.VerifyBranch(transReq, setWorkPlaceInfo, ref branch);
                //valid = valid && checkLiciense.VerifyLicense(branch.HEIN_MEDI_ORG_CODE, VerifyLicenseCheck.AppCode.QRPAY_STR + tdo.Bank);
                if (valid)
                {
                    if (!this.mBBankProccesor.Run(tdo, transReq, mbbBankConfig, branch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_VCB_STR && MOS.MANAGER.HisTransReq.VCB.VCBUtil.IsAcqHub(vcbBankConfig))
                    {
                        if (!this.vcbAcqHubProccesor.Run(tdo, transReq, vcbBankConfig, branch, ref updateTransReq))
                        {
                            throw new Exception("Gọi ngân hàng Vietcombank (ACQHUB) sinh mã qr thất bại.");
                        }
                    }
                    else if (!this.vCBankProccesor.Run(tdo, transReq, vcbBankConfig, branch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_CTG_STR && !this.cTGBankProccesor.Run(tdo, transReq, cTGConfigInfo, branch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_NAPAS_STR && !this.napasBankProccesor.Run(tdo, transReq, napasBankConfig, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_SHB_STR && !this.shbBankProccesor.Run(tdo, transReq, shbBankConfig, token, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_VPBank_STR && !this.vpBankProccesor.Run(tdo, transReq, vpBankConfig, token, branch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng VPbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_BIDV_STR && !this.bidvBankProccesor.Run(tdo, transReq, bidvBankConfig, branch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng BIDVBank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_LPBank_STR && !this.lpBankProccesor.Run(tdo, transReq, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng LPBank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_PVCB_STR && !this.pvcbBankProccesor.Run(tdo, transReq, pvcBankConfig, token, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng PVCB sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_Vietinbank_STR && !this.vietinBankProccesor.Run(tdo, transReq, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Vietinbank sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_DLTW_STR && !this.DLTWProccesor.Run(tdo, transReq, dltwConfig, token, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (tdo.Bank == BankUtil.BANK_TCB_STR && !this.tcbBankProccesor.Run(tdo, transReq, tcbBankConfig, branch, ref updateTransReq))
                    {
                        throw new Exception("Gọi ngân hàng Techcombank sinh mã qr thất bại.");
                    }
                    if (!hisTransReqUpdate.Update(updateTransReq))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }
                    resultData = new HIS_TRANS_REQ();
                    resultData = transReq;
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
