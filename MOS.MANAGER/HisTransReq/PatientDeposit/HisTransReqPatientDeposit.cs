using Inventec.Common.BankQrCode;
using Inventec.Common.BankQrCode.ADO;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSeseTransReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.PatientDeposit
{
    class HisTransReqPatientDeposit : BusinessBase
    {
        private HisTransReqCreate hisTransReqCreate;
        private HisSeseTransReqCreate hisSeseTransReqCreate;

        internal HisTransReqPatientDeposit(CommonParam param)
            : base(param)
        {
            this.hisTransReqCreate = new HisTransReqCreate(param);
            this.hisSeseTransReqCreate = new HisSeseTransReqCreate(param);
        }

        internal bool Run(PatientDepositSDO data, ref TransReqPatientDepositSDO resultData)
        {
            bool result = true;
            try
            {
                HIS_TREATMENT treatment = null;
                List<HIS_SERE_SERV> sereServs = null;
                HIS_TRANS_REQ tranReq = null;
                V_HIS_CASHIER_ROOM cashierRoom = null;
                LPBankConfigInfo lpConfig = null;
                MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo bidvConfig = null;
                MOS.MANAGER.Config.HisTransReqCFG.ConfigPVcombank pvcomConfig = null;
                MOS.MANAGER.Config.HisTransReqCFG.ConfigVietinbank vietinConfig = null;
                string qrCode = null;
                bool valid = true;

                HisTransReqPatientDepositCheck checker = new HisTransReqPatientDepositCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyBank(data, ref lpConfig, ref bidvConfig, ref pvcomConfig, ref vietinConfig);
                valid = valid && checker.ValidConfig();
                valid = valid && checker.IsValidCheck(data.TreatmentId, ref treatment, ref sereServs);
                valid = valid && checker.VerifyCashierRoom(data.CashierRoomCode, ref cashierRoom);
                if (valid)
                {
                    this.ProcessTranReq(data.TreatmentId, sereServs, treatment, cashierRoom, lpConfig, bidvConfig, pvcomConfig, vietinConfig, ref tranReq);
                    this.ProcessSeseTransReq(tranReq, sereServs);
                    this.ProcessGenQrCode(data, tranReq, lpConfig, bidvConfig, pvcomConfig, vietinConfig, ref qrCode);

                    if (tranReq != null && !string.IsNullOrWhiteSpace(qrCode))
                    {
                        resultData = new TransReqPatientDepositSDO();
                        resultData.TransReqCode = tranReq.TRANS_REQ_CODE;
                        resultData.Amount = tranReq.AMOUNT;
                        resultData.QrCode = qrCode;
                    }
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void ProcessTranReq(long treatmentId,
            List<HIS_SERE_SERV> sereServs,
            HIS_TREATMENT treatment,
            V_HIS_CASHIER_ROOM cashierRoom,
            LPBankConfigInfo lpConfig,
            MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo bidvConfig,
             MOS.MANAGER.Config.HisTransReqCFG.ConfigPVcombank pvcomConfig,
            MOS.MANAGER.Config.HisTransReqCFG.ConfigVietinbank vietinConfig,
            ref HIS_TRANS_REQ tranReq)
        {
            if (treatment != null)
            {
                tranReq = new HIS_TRANS_REQ();
                tranReq.AMOUNT = HisTransReqUtil.RoundAmount(sereServs.Sum(s => s.VIR_TOTAL_PATIENT_PRICE.Value));
                tranReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
                tranReq.TREATMENT_ID = treatmentId;
                tranReq.TRANS_REQ_TYPE = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE;
                tranReq.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                tranReq.TDL_PATIENT_CODE = treatment.TDL_PATIENT_CODE;
                tranReq.TDL_PATIENT_NAME = treatment.TDL_PATIENT_NAME;
                tranReq.REQUEST_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                tranReq.REQUEST_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                if (cashierRoom != null)
                {
                    tranReq.REQUEST_ROOM_ID = cashierRoom.ROOM_ID;
                }
                if (lpConfig != null)
                {
                    tranReq.MERCHANT_CODE = lpConfig.merchantOrConsumer;
                }
                else if (bidvConfig != null)
                {
                    tranReq.MERCHANT_CODE = bidvConfig.MerchantCode;
                    tranReq.TERMINAL_ID = bidvConfig.TerminalLabel;
                }
                else if (pvcomConfig != null)
                {
                    tranReq.MERCHANT_CODE = pvcomConfig.merchantCode;
                    tranReq.TERMINAL_ID = pvcomConfig.terminalId;
                }
                else if (vietinConfig != null)
                {
                    tranReq.MERCHANT_CODE = vietinConfig.merchantCode;
                    tranReq.TERMINAL_ID = vietinConfig.terminalId;
                }

                if (tranReq != null && !this.hisTransReqCreate.Create(tranReq))
                {
                    throw new Exception("Tao du lieu HIS_TRANS_REQ that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessSeseTransReq(HIS_TRANS_REQ tranReq, List<HIS_SERE_SERV> sereServs)
        {
            if (IsNotNullOrEmpty(sereServs) && tranReq != null)
            {
                List<HIS_SESE_TRANS_REQ> seseTransReqs = new List<HIS_SESE_TRANS_REQ>();
                foreach (var ss in sereServs)
                {
                    HIS_SESE_TRANS_REQ sstr = new HIS_SESE_TRANS_REQ();
                    sstr.TRANS_REQ_ID = tranReq.ID;
                    sstr.SERE_SERV_ID = ss.ID;
                    sstr.PRICE = ss.VIR_TOTAL_PATIENT_PRICE.Value;
                    seseTransReqs.Add(sstr);
                }

                if (IsNotNullOrEmpty(seseTransReqs) && !this.hisSeseTransReqCreate.CreateList(seseTransReqs))
                {
                    throw new Exception("Tao du lieu seseTransReqs that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessGenQrCode(PatientDepositSDO data,
            HIS_TRANS_REQ tranReq,
            LPBankConfigInfo lpConfig,
            MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo bidvConfig,
             MOS.MANAGER.Config.HisTransReqCFG.ConfigPVcombank pvcomConfig,
            MOS.MANAGER.Config.HisTransReqCFG.ConfigVietinbank vietinConfig,
            ref string qrCode)
        {
            if (tranReq != null)
            {
                BankQrCodeInputADO inputData = new BankQrCodeInputADO();
                if (lpConfig != null || bidvConfig != null || pvcomConfig != null || vietinConfig != null)
                {
                    inputData.SystemConfig = data.BankConfig;
                }
                else if (HisTransReqCFG.CONFIG_VIETINBANK_DATA != null)
                {
                    inputData.SystemConfig = ConfigUtil.GetStrConfig("HIS.Desktop.Plugins.PaymentQrCode.VietinbankInfo");
                }
                else
                {
                    inputData.SystemConfig = ConfigUtil.GetStrConfig("HIS.Desktop.Plugins.PaymentQrCode.BIDVInfo");
                }

                inputData.TransactionCode = tranReq.TRANS_REQ_CODE;
                inputData.Amount = tranReq.AMOUNT;
                inputData.Purpose = tranReq.TDL_TREATMENT_CODE;

                Inventec.Common.Logging.LogSystem.Info("Đầu vào thư viện Inventec.Common.BankQrCode BankQrCodeInputADO:" + LogUtil.TraceData("BankQrCodeInputADO", inputData));
                BankQrCodeProcessor qrCodeProcessor = new BankQrCodeProcessor(inputData);
                if (qrCodeProcessor == null)
                {
                    throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode Thất bại. Rollback du lieu. Ket thuc nghiep vu" + LogUtil.TraceData("BankQrCodeInputADO", inputData));
                }
                else
                {
                    if (lpConfig != null)
                    {
                        ResultQrCode resultQrCode = qrCodeProcessor.GetQrCode(ProvinceType.LPBANK);
                        if (resultQrCode != null)
                        {
                            if (!string.IsNullOrWhiteSpace(resultQrCode.Message))
                            {
                                param.Messages.Add(resultQrCode.Message);
                                throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode theo LPBank Thất bại." + LogUtil.TraceData("resultQrCode.Message", resultQrCode.Message));
                            }
                            qrCode = resultQrCode.Data;
                        }
                        else
                        {
                            throw new Exception("Gọi thư viện Inventec.Common.BankQrCode.GetQrCode để thực hiện gen qrcode theo LPBank Thất bại. Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else if (bidvConfig != null)
                    {
                        ResultQrCode resultQrCode = qrCodeProcessor.GetQrCode(ProvinceType.BIDV);
                        if (resultQrCode != null)
                        {
                            if (!string.IsNullOrWhiteSpace(resultQrCode.Message))
                            {
                                param.Messages.Add(resultQrCode.Message);
                                throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode theo Bidv Thất bại." + LogUtil.TraceData("resultQrCode.Message", resultQrCode.Message));
                            }
                            qrCode = resultQrCode.Data;
                        }
                        else
                        {
                            throw new Exception("Gọi thư viện Inventec.Common.BankQrCode.GetQrCode để thực hiện gen qrcode theo Bidv Thất bại. Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else if (pvcomConfig != null)
                    {
                        ResultQrCode resultQrCode = qrCodeProcessor.GetQrCode(ProvinceType.PVCB);
                        if (resultQrCode != null)
                        {
                            if (!string.IsNullOrWhiteSpace(resultQrCode.Message))
                            {
                                param.Messages.Add(resultQrCode.Message);
                                throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode theo PVcomBank Thất bại." + LogUtil.TraceData("resultQrCode.Message", resultQrCode.Message));
                            }
                            qrCode = resultQrCode.Data;
                        }
                        else
                        {
                            throw new Exception("Gọi thư viện Inventec.Common.BankQrCode.GetQrCode để thực hiện gen qrcode theo PVcomBank Thất bại. Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else if (vietinConfig != null)
                    {
                        ResultQrCode resultQrCode = qrCodeProcessor.GetQrCode(ProvinceType.VIETINBANK);
                        if (resultQrCode != null)
                        {
                            if (!string.IsNullOrWhiteSpace(resultQrCode.Message))
                            {
                                param.Messages.Add(resultQrCode.Message);
                                throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode theo VietTinBank Thất bại." + LogUtil.TraceData("resultQrCode.Message", resultQrCode.Message));
                            }
                            qrCode = resultQrCode.Data;
                        }
                        else
                        {
                            throw new Exception("Gọi thư viện Inventec.Common.BankQrCode.GetQrCode để thực hiện gen qrcode theo VietTinBank Thất bại. Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else if (HisTransReqCFG.CONFIG_VIETINBANK_DATA != null)
                    {
                        ResultQrCode resultQrCode = qrCodeProcessor.GetQrCode(ProvinceType.VIETINBANK);
                        if (resultQrCode != null)
                        {
                            if (!string.IsNullOrWhiteSpace(resultQrCode.Message))
                            {
                                param.Messages.Add(resultQrCode.Message);
                                throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode theo VietTinBank Thất bại." + LogUtil.TraceData("resultQrCode.Message", resultQrCode.Message));
                            }
                            qrCode = resultQrCode.Data;
                        }
                        else
                        {
                            throw new Exception("Gọi thư viện Inventec.Common.BankQrCode.GetQrCode để thực hiện gen qrcode theo VietTinBank Thất bại. Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else if (HisTransReqCFG.CONFIG_BIDV_INFO != null)
                    {
                        ResultQrCode resultQrCode = qrCodeProcessor.GetQrCode(ProvinceType.BIDV);
                        if (resultQrCode != null)
                        {
                            if (!string.IsNullOrWhiteSpace(resultQrCode.Message))
                            {
                                param.Messages.Add(resultQrCode.Message);
                                throw new Exception("Gọi thư viện Inventec.Common.BankQrCode để thực hiện gen qrcode theo BIDV Thất bại." + LogUtil.TraceData("resultQrCode.Message", resultQrCode.Message));
                            }
                            qrCode = resultQrCode.Data;
                        }
                        else
                        {
                            throw new Exception("Gọi thư viện Inventec.Common.BankQrCode.GetQrCode để thực hiện gen qrcode theo BIDV Thất bại. Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                }
                Inventec.Common.Logging.LogSystem.Info("qrCode lấy được từ Inventec.Common.BankQrCode" + LogUtil.TraceData("qrCode", qrCode));
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTransReqCreate.RollbackData();
                this.hisSeseTransReqCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
