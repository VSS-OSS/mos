using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisCard;
using MOS.MANAGER.HisCaroAccountBook;
using MOS.MANAGER.HisCashierRoom;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Epayment.Deposit
{
    class EpaymentPatientDepositCheck: BusinessBase
    {
        internal EpaymentPatientDepositCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(TransactionEpaymentPatientDepositSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.CashierRoomId)) throw new ArgumentNullException("data.CashierRoomId");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("data.TreatmentId");
                if (string.IsNullOrWhiteSpace(data.CosServiceCode)) throw new ArgumentNullException("data.CosServiceCode");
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

        internal bool VerifyConfigEpayment()
        {
            bool valid = true;
            try
            {
                //Neu khong bat cau hinh thi khong xu ly
                if (!EpaymentCFG.IS_USING_EXECUTE_ROOM_PAYMENT || EpaymentCFG.PATIENT_APP_PAYMENT_OPTION != EpaymentCFG.PatientAppPaymentOption.ALLOW)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChucNangThanhToanNayChuaDuocThietLap);
                    return false;
                }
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

        internal bool VerifyHisCashierRoom(long CashierRoomId, ref V_HIS_CASHIER_ROOM hisCashierRoom)
        {
            bool valid = true;
            try
            {
                hisCashierRoom = new HisCashierRoomGet().GetViewById(CashierRoomId);
                if (hisCashierRoom == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChucNangThanhToanNayChuaDuocThietLap);
                    LogSystem.Warn("VerifyHisCashierRoom chuc nang thanh toan chua duoc thiet lap");
                    return false;
                }
                if (hisCashierRoom.IS_ACTIVE != Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChucNangThanhToanNayChuaDuocThietLap);
                    LogSystem.Warn("VerifyHisCashierRoom chuc nang thanh toan chua duoc thiet lap");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                return false;
            }
            return valid;
        }

        internal bool VerifyHisCard(string CosServiceCode, ref HIS_CARD hisCard)
        {
            bool valid = true;
            try
            {
                HisCardFilterQuery hisCardFilter = new HisCardFilterQuery();
                hisCard = new HisCardGet().GetByCode(CosServiceCode);
                if (hisCard == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisCard_KhongLayDuocThongTinTheYTe);
                    LogSystem.Warn("VerifyHisCard tai khoan the khong dung");
                    return false;
                }
                if (hisCard.IS_ACTIVE != Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisCard_KhongLayDuocThongTinTheYTe);
                    LogSystem.Warn("VerifyHisCard tai khoan the da bi khoa");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            return valid;
        }

        internal bool IsValid(TransactionEpaymentPatientDepositSDO data, HIS_TREATMENT treatment, ref long? accountBookId, ref List<V_HIS_SERE_SERV> forPaymentsSereServs, ref string theBranchCode, ref HIS_CARD hisCard)
        {
            try
            {
                //Neu khong bat cau hinh thi khong xu ly
                if (!VerifyConfigEpayment())
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChuaBatCauHinhThanhToanDienTuTaiPhongKham);
                    LogSystem.Warn("Chuc nang thanh toan nay chua duoc thiet lap");
                    return false;
                }

                //Neu dv cha tick "thu sau" thi kiem tra, neu chua dong tien thi thuc hien xu ly de thu tien luon
                List<V_HIS_SERE_SERV> unpaidSereServs = this.GetUnpaid(data.TreatmentId);

                if (unpaidSereServs == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_HoSoKhongTonTaiDichVuCanThanhToan);
                    LogSystem.Warn("data.ServiceReqIds khong co dich vu nao can thanh toan");
                    return false;
                }

                forPaymentsSereServs = IsNotNullOrEmpty(unpaidSereServs) ? unpaidSereServs.Where(o => o.VIR_TOTAL_PATIENT_PRICE > 0).ToList() : null;
                //Neu ko co dich vu can thanh toan thi ket thuc
                if (!IsNotNullOrEmpty(forPaymentsSereServs))
                {
                    //List<string> serviceReqCodes = serviceReqs.Select(o => o.SERVICE_REQ_CODE).ToList();
                    //string codeStr = string.Join(", ", serviceReqCodes);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_CacDichVuDaDuocThanhToanHoacTamUng,"");
                    return false;
                }

                V_HIS_CASHIER_ROOM hisCashierRoom = null;
                //Kiem tra xem phong thu ngan da duoc thiet lap chua
                if (!this.VerifyHisCashierRoom(data.CashierRoomId, ref hisCashierRoom))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChucNangThanhToanNayChuaDuocThietLap);
                    LogSystem.Warn("IsValid chuc nang thanh toan chua duoc thiet lap");
                    return false;
                }

                if (!this.VerifyHisCard(data.CosServiceCode, ref hisCard))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChucNangThanhToanNayChuaDuocThietLap);
                    LogSystem.Warn("IsValid Khong lay duoc thong tin the");
                    return false;
                }

                HisPatientBalance.CardFilterOption cardFilterOption = !string.IsNullOrWhiteSpace(data.CosServiceCode) ? HisPatientBalance.CardFilterOption.SERVICE_CODE : HisPatientBalance.CardFilterOption.NONE;

                //Lay so du cua tai khoan the cua BN
                decimal? balance = new HisPatientBalance().GetCardBalancePatient(unpaidSereServs[0].TDL_PATIENT_ID.Value, data.CosServiceCode, cardFilterOption, hisCashierRoom.BRANCH_ID, ref theBranchCode, ref hisCard);

                decimal toPaidPrice = unpaidSereServs.Where(o => o.VIR_TOTAL_PATIENT_PRICE.HasValue).Sum(o => o.VIR_TOTAL_PATIENT_PRICE.Value);

                //Neu the ko ton tai hoac so du nho hon 0 thi ket thuc xu ly
                if (!balance.HasValue || balance <= 0 || toPaidPrice > balance.Value || hisCard == null || string.IsNullOrWhiteSpace(hisCard.SERVICE_CODE))
                {
                    string balanceStr = balance.HasValue ? balance.ToString() : "";
                    string toPaidStr = toPaidPrice.ToString();
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TaiKhoanTheKhongDuSoDu, balanceStr, toPaidStr);
                    return false;
                }

                if (treatment.PATIENT_ID != hisCard.PATIENT_ID)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("IsValid thong tin patient trong card khac trong treatment");
                    return false;
                }

                //thông tin sổ thu ngân
                HisCaroAccountBookViewFilterQuery f = new HisCaroAccountBookViewFilterQuery();
                f.CASHIER_ROOM_ID = data.CashierRoomId;
                f.FOR_DEPOSIT = true;
                f.IS_OUT_OF_BILL = false;
                f.ACCOUNT_BOOK_IS_ACTIVE = true;
                List<V_HIS_CARO_ACCOUNT_BOOK> caroAccountBook = new HisCaroAccountBookGet().GetView(f);

                if (!IsNotNullOrEmpty(caroAccountBook))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("IsValid Chuc nang thanh toan nay chua duoc thiet lap");
                    return false;
                }

                accountBookId = caroAccountBook.OrderByDescending(o => o.ID).Select(o => o.ACCOUNT_BOOK_ID).FirstOrDefault();
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Lay cac dich vu chua duoc thanh toan tuong ung voi y lenh
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        private List<V_HIS_SERE_SERV> GetUnpaid(long TreatmentId)
        {
            HisSereServViewFilterQuery ssfilter = new HisSereServViewFilterQuery();
            ssfilter.TREATMENT_ID = TreatmentId;
            ssfilter.HAS_EXECUTE = true;
            ssfilter.IS_EXPEND = false;
            List<V_HIS_SERE_SERV> parentSereServs = new HisSereServGet().GetView(ssfilter);

            List<V_HIS_SERE_SERV> ss = parentSereServs != null ? parentSereServs.Where(o => o.VIR_TOTAL_PATIENT_PRICE > 0).ToList() : null;

            List<HIS_SERE_SERV_BILL> hasBills = null;
            List<HIS_SERE_SERV_DEPOSIT> hasDeposits = null;

            List<long> ids = ss != null ? ss.Select(o => o.ID).ToList() : null;

            if (IsNotNullOrEmpty(ids))
            {
                hasBills = new HisSereServBillGet().GetNoCancelBySereServIds(ids);
                hasDeposits = new HisSereServDepositGet().GetNoCancelBySereServIds(ids);
                if (IsNotNullOrEmpty(hasDeposits))
                {
                    List<HIS_SESE_DEPO_REPAY> hasRepays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(hasDeposits.Select(s => s.ID).ToList());
                    if (IsNotNullOrEmpty(hasRepays))
                    {
                        hasDeposits = hasDeposits.Where(o => !hasRepays.Exists(e => e.SERE_SERV_DEPOSIT_ID == o.ID)).ToList();
                    }
                }
            }

            //Lay d/s sere_serv chua duoc thanh toan hoac tam ung de xu ly thanh toan
            List<V_HIS_SERE_SERV> unpaidParent = ss != null ?
                ss.Where(t => (hasBills == null || !hasBills.Exists(o => o.SERE_SERV_ID == t.ID))
                    && (hasDeposits == null || !hasDeposits.Exists(o => o.SERE_SERV_ID == t.ID))).ToList() : null;
            return unpaidParent;
        }
    }
}
