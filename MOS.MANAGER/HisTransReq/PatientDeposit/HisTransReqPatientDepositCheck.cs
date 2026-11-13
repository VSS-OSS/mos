using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.PatientDeposit
{
    class HisTransReqPatientDepositCheck : BusinessBase
    {
        internal HisTransReqPatientDepositCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(PatientDepositSDO data)
        {
            bool valid = true;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("TreatmentId");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("TreatmentId");
                if (string.IsNullOrWhiteSpace(data.CashierRoomCode)) throw new ArgumentNullException("CashierRoomCode");
                if (!string.IsNullOrWhiteSpace(data.Bank) && string.IsNullOrWhiteSpace(data.BankConfig)) throw new ArgumentNullException("Bank && BankConfig");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyBank(PatientDepositSDO data, ref LPBankConfigInfo lpConfig,
            ref MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo bidvConfig,
            ref MOS.MANAGER.Config.HisTransReqCFG.ConfigPVcombank pvcomConfig,
            ref MOS.MANAGER.Config.HisTransReqCFG.ConfigVietinbank vietinConfig)
        {
            bool valid = true;
            try
            {
                if (!string.IsNullOrWhiteSpace(data.Bank))
                {
                    if (!((data.Bank == BankUtil.BANK_LPBank_STR)
                    || (data.Bank == BankUtil.BANK_BIDV_STR)
                    || (data.Bank == BankUtil.BANK_PVCB_STR)
                    || (data.Bank == BankUtil.BANK_Vietinbank_STR)))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                        return false;
                    }
                    if (data.Bank == BankUtil.BANK_LPBank_STR)
                    {
                        lpConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<LPBankConfigInfo>(data.BankConfig);
                        if (!IsNotNull(lpConfig) || string.IsNullOrWhiteSpace(lpConfig.merchantOrConsumer))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                            Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                            return false;
                        }
                    }
                    else if (data.Bank == BankUtil.BANK_BIDV_STR)
                    {
                        bidvConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo>(data.BankConfig);
                        if (!IsNotNull(bidvConfig))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                            Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                            return false;
                        }
                    }
                    else if (data.Bank == BankUtil.BANK_PVCB_STR)
                    {
                        pvcomConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<MOS.MANAGER.Config.HisTransReqCFG.ConfigPVcombank>(data.BankConfig);
                        if (!IsNotNull(pvcomConfig))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                            Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                            return false;
                        }
                    }
                    else if (data.Bank == BankUtil.BANK_Vietinbank_STR)
                    {
                        vietinConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<MOS.MANAGER.Config.HisTransReqCFG.ConfigVietinbank>(data.BankConfig);
                        if (!IsNotNull(vietinConfig))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                            Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                            return false;
                        }
                    }
                }

            }
            catch (ArgumentNullException ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại", ex);
                return false;
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại", ex);
                return false;
            }
            return valid;
        }

        internal bool VerifyCashierRoom(string cashierRoomCode, ref V_HIS_CASHIER_ROOM room)
        {
            bool valid = true;
            try
            {
                room = HisCashierRoomCFG.DATA.FirstOrDefault(x => x.CASHIER_ROOM_CODE == cashierRoomCode);
                if (room == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_ThongTinHoSoKhamChuaBenhKhongChinhXac);
                    throw new Exception("Khong lay duoc V_HIS_CASHIER_ROOM theo cashierRoomCode: " + cashierRoomCode);
                }
                else
                {
                    if (room.IS_ACTIVE != Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                        throw new Exception("V_HIS_CASHIER_ROOM dang bi khoa. cashierRoomCode: " + cashierRoomCode);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsValidCheck(long treatmentId, ref HIS_TREATMENT treatment, ref List<HIS_SERE_SERV> sereServs)
        {
            bool valid = true;
            try
            {
                treatment = new HisTreatmentGet().GetById(treatmentId);
                if (treatment == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_ThongTinHoSoKhamChuaBenhKhongChinhXac);
                    throw new Exception("Khong lay duoc HIS_TREATMENT theo " + LogUtil.TraceData("treatmentId", treatmentId));
                }
                else
                {
                    if (treatment.IS_ACTIVE != Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh);
                    }
                }

                HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                ssFilter.TREATMENT_ID = treatmentId;
                ssFilter.IS_EXPEND = false;
                sereServs = new HisSereServGet().Get(ssFilter);

                sereServs = IsNotNullOrEmpty(sereServs) ? sereServs.Where(o => (o.IS_DELETE == null || o.IS_DELETE == 0) && (o.IS_NO_EXECUTE == null || o.IS_NO_EXECUTE == 0) && o.VIR_TOTAL_PATIENT_PRICE > 0).ToList() : null;
                if (IsNotNullOrEmpty(sereServs))
                {
                    List<long> sereServIds = sereServs.Select(o => o.ID).ToList();
                    //Dịch vụ đã được thanh toán
                    HisSereServBillFilterQuery ssBillFilter = new HisSereServBillFilterQuery();
                    ssBillFilter.SERE_SERV_IDs = sereServIds;
                    ssBillFilter.IS_NOT_CANCEL = true;
                    List<HIS_SERE_SERV_BILL> ssBills = new HisSereServBillGet().Get(ssBillFilter);

                    //Dịch vụ đã được tạm ứng
                    HisSereServDepositFilterQuery ssDepositFilter = new HisSereServDepositFilterQuery();
                    ssDepositFilter.SERE_SERV_IDs = sereServIds;
                    ssDepositFilter.IS_CANCEL = false;
                    List<HIS_SERE_SERV_DEPOSIT> ssDeposits = new HisSereServDepositGet().Get(ssDepositFilter);

                    if (IsNotNullOrEmpty(ssBills) || IsNotNullOrEmpty(ssDeposits))
                    {
                        List<string> serviceNames = sereServs.Where(a => a.TDL_SERVICE_NAME != null).Select(o => o.TDL_SERVICE_NAME).ToList();
                        if (IsNotNullOrEmpty(serviceNames))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_DichVuDaDuocThanhToanHoacTamUng, string.Join(",", serviceNames));
                            return false;
                        }
                    }

                    decimal totalAmount = HisTransReqUtil.RoundAmount(sereServs.Where(a => a.VIR_TOTAL_PATIENT_PRICE.HasValue).Sum(s => s.VIR_TOTAL_PATIENT_PRICE.Value));
                    if (totalAmount <= 0)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SoTienBenhNhanCanThanhToanHoacTamUngNhoHonBang0);
                        throw new Exception("Tổng số tiền bệnh nhân phải thanh toán ứng với toàn bộ dịch vụ(tổng VIR_TOTAL_PATIENT_PRICE trong HIS_SERE_SERV) <= 0" + LogUtil.TraceData("totalAmount", totalAmount));
                    }
                }
                else
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_KhongCoDichVuNaoCanThanhToan);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool ValidConfig()
        {
            bool valid = true;
            try
            {
                List<HIS_EMPLOYEE> cashierBill = null;
                if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO != null)
                {
                    cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname).ToList();
                }
                if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null || HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null || HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null || HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null || (cashierBill == null || cashierBill.Count() != 1) || HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_TinhNangChuaDuocHoTro);
                    throw new Exception("MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO null hoac cau hinh MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO sai hoac thieu");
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
