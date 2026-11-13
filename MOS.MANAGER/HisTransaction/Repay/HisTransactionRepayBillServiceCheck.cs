using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisSeseBillRepay;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Repay
{
    /// <summary>
    /// Kiem tra nghiep vu hoan ung theo dich vu cua giao dich thanh toan (HisTransactionRepaySDO.SereServBillIds).
    /// Dung chung cho CreateRepay va CheckRepay.
    /// </summary>
    class HisTransactionRepayBillServiceCheck : BusinessBase
    {
        internal HisTransactionRepayBillServiceCheck()
            : base()
        {

        }

        internal HisTransactionRepayBillServiceCheck(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Co phai giao dich hoan ung theo dich vu cua giao dich thanh toan hay khong
        /// </summary>
        internal static bool IsRepayByBillService(HisTransactionRepaySDO data)
        {
            return data != null && data.SereServBillIds != null && data.SereServBillIds.Count > 0;
        }

        /// <summary>
        /// Kiem tra du lieu dau vao: khong duoc gui kem hoan ung theo tam ung dich vu, phieu nhap, goi benh nhan;
        /// bat buoc co TREATMENT_ID va danh sach SereServBillIds khong trung nhau
        /// </summary>
        internal bool IsValidInput(HisTransactionRepaySDO data)
        {
            bool valid = true;
            try
            {
                if (!IsRepayByBillService(data))
                {
                    return true;
                }

                if (data.Transaction == null
                    || IsNotNullOrEmpty(data.SereServDepositIds)
                    || data.IMP_MEST_ID.HasValue
                    || data.Transaction.PATIENT_PACKAGE_ID.HasValue
                    || !data.Transaction.TREATMENT_ID.HasValue
                    || data.SereServBillIds.Distinct().Count() != data.SereServBillIds.Count)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Hoan ung theo dich vu thanh toan: khong duoc gui kem SereServDepositIds/IMP_MEST_ID/PATIENT_PACKAGE_ID, bat buoc co TREATMENT_ID, SereServBillIds khong duoc trung nhau."
                        + LogUtil.TraceData("SereServBillIds", data.SereServBillIds)
                        + LogUtil.TraceData("SereServDepositIds", data.SereServDepositIds)
                        + LogUtil.TraceData("IMP_MEST_ID", data.IMP_MEST_ID));
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra toan bo nghiep vu hoan ung theo dich vu cua giao dich thanh toan.
        /// Tra ve danh sach HIS_SERE_SERV_BILL (da kiem tra) de tao HIS_SESE_BILL_REPAY.
        /// </summary>
        internal bool Run(HisTransactionRepaySDO data, HIS_TREATMENT treatment, ref List<HIS_SERE_SERV_BILL> sereServBills)
        {
            bool valid = true;
            try
            {
                if (!IsRepayByBillService(data))
                {
                    return true;
                }

                List<HIS_SERE_SERV_BILL> ssBills = null;
                List<HIS_SERE_SERV> sereServs = null;
                HIS_TRANSACTION bill = null;

                valid = valid && this.IsValidInput(data);
                valid = valid && this.IsValidSereServBill(data, treatment, ref ssBills, ref bill);
                valid = valid && this.IsValidBill(bill, treatment);
                valid = valid && this.IsValidTreatment(treatment);
                valid = valid && this.IsValidSereServ(ssBills, ref sereServs);
                if (valid)
                {
                    sereServBills = ssBills;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra lai sau khi da tao HIS_SESE_BILL_REPAY (tranh truong hop dong thoi: giao dich thanh toan bi huy/khoa/xuat HDDT
        /// hoac dich vu bat dau thuc hien trong luc dang hoan ung)
        /// </summary>
        internal bool IsValidAfterCreate(List<HIS_SERE_SERV_BILL> sereServBills)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(sereServBills))
                {
                    return true;
                }

                HIS_TRANSACTION bill = new HisTransactionGet().GetById(sereServBills[0].BILL_ID);
                if (bill == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Khong tim thay giao dich thanh toan. BILL_ID: " + sereServBills[0].BILL_ID);
                    return false;
                }

                List<long> sereServIds = sereServBills.Select(o => o.SERE_SERV_ID).Distinct().ToList();
                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByIds(sereServIds);
                if (sereServs == null || sereServs.Count != sereServIds.Count)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Khong tim thay du thong tin HIS_SERE_SERV." + LogUtil.TraceData("sereServIds", sereServIds));
                    return false;
                }

                valid = valid && this.IsAvailableBill(bill);
                valid = valid && this.IsNotExecuted(sereServs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra cac ban ghi HIS_SERE_SERV_BILL: ton tai du, cung 1 giao dich thanh toan, chua bi huy/khoa,
        /// thuoc ho so dieu tri cua giao dich hoan ung va tong tien khop voi so tien hoan ung
        /// </summary>
        private bool IsValidSereServBill(HisTransactionRepaySDO data, HIS_TREATMENT treatment, ref List<HIS_SERE_SERV_BILL> ssBills, ref HIS_TRANSACTION bill)
        {
            if (treatment == null || treatment.ID != data.Transaction.TREATMENT_ID.Value)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Khong xac dinh duoc ho so dieu tri cua giao dich hoan ung. TREATMENT_ID: " + data.Transaction.TREATMENT_ID);
                return false;
            }

            HisSereServBillFilterQuery filter = new HisSereServBillFilterQuery();
            filter.IDs = data.SereServBillIds;
            List<HIS_SERE_SERV_BILL> list = new HisSereServBillGet().Get(filter);
            if (list == null || list.Count != data.SereServBillIds.Count)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Ton tai SereServBillId khong hop le." + LogUtil.TraceData("SereServBillIds", data.SereServBillIds));
                return false;
            }

            List<long> billIds = list.Select(o => o.BILL_ID).Distinct().ToList();
            if (billIds.Count != 1)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Cac SereServBillId khong thuoc cung 1 giao dich thanh toan." + LogUtil.TraceData("billIds", billIds));
                return false;
            }

            HIS_TRANSACTION hisBill = new HisTransactionGet().GetById(billIds[0]);
            if (hisBill == null)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Khong tim thay giao dich thanh toan. BILL_ID: " + billIds[0]);
                return false;
            }

            if (list.Exists(o => o.IS_CANCEL == Constant.IS_TRUE || o.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDaHuyHoacKhoaKhongChoPhepHoanUng, hisBill.TRANSACTION_CODE);
                return false;
            }

            if (list.Exists(o => o.TDL_TREATMENT_ID != data.Transaction.TREATMENT_ID.Value))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Ton tai SereServBill khong thuoc ho so dieu tri cua giao dich hoan ung. TREATMENT_ID: " + data.Transaction.TREATMENT_ID);
                return false;
            }

            decimal totalPrice = list.Sum(o => o.PRICE);
            if (totalPrice != data.Transaction.AMOUNT)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Tong so tien can hoan ung khac voi so tien giao dich. totalPrice: " + totalPrice + ", AMOUNT: " + data.Transaction.AMOUNT);
                return false;
            }

            ssBills = list;
            bill = hisBill;
            return true;
        }

        /// <summary>
        /// Kiem tra giao dich thanh toan goc
        /// </summary>
        private bool IsValidBill(HIS_TRANSACTION bill, HIS_TREATMENT treatment)
        {
            if (bill.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT
                || bill.IS_ADJUSTMENT == Constant.IS_TRUE
                || bill.SALE_TYPE_ID.HasValue)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Giao dich goc khong phai giao dich thanh toan dich vu (hoac la giao dich dieu chinh/ban)." + LogUtil.TraceData("bill", bill));
                return false;
            }

            if (!this.IsAvailableBill(bill))
            {
                return false;
            }

            long? patientTypeId = bill.PATIENT_TYPE_ID.HasValue ? bill.PATIENT_TYPE_ID : treatment.TDL_PATIENT_TYPE_ID;
            List<long> allowPatientTypeIds = HisTransactionCFG.REPAY_BY_BILL_SERVICE_PATIENT_TYPE_IDS;
            if (!patientTypeId.HasValue || allowPatientTypeIds == null || !allowPatientTypeIds.Contains(patientTypeId.Value))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DoiTuongKhongDuocHoanTienTheoDichVu, bill.TRANSACTION_CODE);
                return false;
            }

            if ((bill.EXEMPTION.HasValue && bill.EXEMPTION.Value != 0)
                || (bill.TDL_BILL_FUND_AMOUNT.HasValue && bill.TDL_BILL_FUND_AMOUNT.Value != 0))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichCoMienGiamQuyKhongChoPhepHoanUng, bill.TRANSACTION_CODE);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Giao dich thanh toan chua bi huy, khong bi khoa va chua xuat hoa don dien tu
        /// (da tung xuat HDDT thi chan ke ca khi HDDT da bi huy)
        /// </summary>
        private bool IsAvailableBill(HIS_TRANSACTION bill)
        {
            if (bill.IS_CANCEL == Constant.IS_TRUE || bill.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDaHuyHoacKhoaKhongChoPhepHoanUng, bill.TRANSACTION_CODE);
                return false;
            }

            if (!String.IsNullOrWhiteSpace(bill.INVOICE_CODE))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDaXuatHddtKhongChoPhepHoanUng, bill.TRANSACTION_CODE);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Kiem tra ho so dieu tri (giong luong cap nhat "khong thuc hien")
        /// </summary>
        private bool IsValidTreatment(HIS_TREATMENT treatment)
        {
            bool valid = true;
            HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
            if (HisSereServCFG.IS_NOT_ALLOW_TO_UPDATE_WHEN_TREATMENT_IS_FINISHED)
            {
                valid = valid && treatmentCheck.IsUnpause(treatment);
            }
            valid = valid && treatmentCheck.IsUnLock(treatment);
            valid = valid && treatmentCheck.IsUnTemporaryLock(treatment);
            valid = valid && treatmentCheck.IsUnLockHein(treatment);
            return valid;
        }

        /// <summary>
        /// Kiem tra tung dich vu duoc hoan ung
        /// </summary>
        private bool IsValidSereServ(List<HIS_SERE_SERV_BILL> ssBills, ref List<HIS_SERE_SERV> sereServs)
        {
            List<long> sereServIds = ssBills.Select(o => o.SERE_SERV_ID).Distinct().ToList();
            List<HIS_SERE_SERV> ss = new HisSereServGet().GetByIds(sereServIds);
            if (ss == null || ss.Count != sereServIds.Count)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Khong tim thay du thong tin HIS_SERE_SERV." + LogUtil.TraceData("sereServIds", sereServIds));
                return false;
            }

            //Khong cho phep hoan ung thuoc/vat tu/mau
            List<string> medicines = ss.Where(o => o.MEDICINE_ID.HasValue || o.MATERIAL_ID.HasValue || o.BLOOD_ID.HasValue).Select(o => o.TDL_SERVICE_NAME).ToList();
            if (IsNotNullOrEmpty(medicines))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuThuocVatTuMauKhongChoPhepHoanUng, string.Join(",", medicines));
                return false;
            }

            //Dich vu da duoc hoan ung (chua huy) thi khong cho hoan ung lai
            List<HIS_SESE_BILL_REPAY> refunds = new HisSeseBillRepayGet().GetNoCancelBySereServBillIds(ssBills.Select(o => o.ID).ToList());
            if (IsNotNullOrEmpty(refunds))
            {
                List<string> refundedNames = ssBills.Where(o => refunds.Exists(t => t.SERE_SERV_BILL_ID == o.ID)).Select(o => o.TDL_SERVICE_NAME).ToList();
                List<HIS_TRANSACTION> repays = new HisTransactionGet().GetByIds(refunds.Select(o => o.REPAY_ID).Distinct().ToList());
                string repayCodes = repays != null ? string.Join(",", repays.Select(o => o.TRANSACTION_CODE).Distinct().ToList()) : "";
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuDaDuocHoanUngTaiGiaoDich, string.Join(",", refundedNames), repayCodes);
                return false;
            }

            //Moi dich vu chi duoc co dung 1 ban ghi thanh toan chua huy (chinh la ban ghi dang hoan ung)
            List<HIS_SERE_SERV_BILL> noCancelBills = new HisSereServBillGet().GetNoCancelBySereServIds(sereServIds);
            List<string> multiBills = ss.Where(o => noCancelBills == null
                    || noCancelBills.Count(t => t.SERE_SERV_ID == o.ID) != 1
                    || !ssBills.Exists(t => t.SERE_SERV_ID == o.ID && noCancelBills.Exists(b => b.ID == t.ID)))
                .Select(o => o.TDL_SERVICE_NAME).ToList();
            if (IsNotNullOrEmpty(multiBills))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuThanhToanNhieuGiaoDichKhongChoPhepHoanUng, string.Join(",", multiBills));
                return false;
            }

            //Chi cho phep hoan ung dich vu chua thuc hien
            if (!this.IsNotExecuted(ss))
            {
                return false;
            }

            //So tien thanh toan phai khop voi so tien benh nhan phai tra hien tai cua dich vu
            List<string> changePrices = new List<string>();
            foreach (HIS_SERE_SERV_BILL sb in ssBills)
            {
                HIS_SERE_SERV sereServ = ss.FirstOrDefault(o => o.ID == sb.SERE_SERV_ID);
                if (sb.PRICE <= 0 || !sereServ.VIR_TOTAL_PATIENT_PRICE.HasValue || Math.Abs(sereServ.VIR_TOTAL_PATIENT_PRICE.Value - sb.PRICE) > Constant.PRICE_DIFFERENCE)
                {
                    changePrices.Add(sereServ.TDL_SERVICE_NAME);
                }
            }
            if (IsNotNullOrEmpty(changePrices))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuDaBiThayDoiGia, string.Join(",", changePrices));
                return false;
            }

            //Dich vu nam trong goi (khong phai goi khong co dinh dich vu)
            List<string> inPackages = ss.Where(o => o.PACKAGE_ID.HasValue
                    && (HisPackageCFG.NOT_FIXED_SERVICE_PACKAGE_IDS == null || !HisPackageCFG.NOT_FIXED_SERVICE_PACKAGE_IDS.Contains(o.PACKAGE_ID.Value)))
                .Select(o => o.TDL_SERVICE_NAME).ToList();
            if (IsNotNullOrEmpty(inPackages))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_CacDichVuTrongGoi, string.Join(",", inPackages));
                return false;
            }

            //Dich vu duoc thiet lap khong cho phep cap nhat "khong thuc hien"
            List<string> disallowances = ss.Where(o => HisServiceCFG.DATA_VIEW != null
                    && HisServiceCFG.DATA_VIEW.Exists(t => t.ID == o.SERVICE_ID && t.IS_DISALLOWANCE_NO_EXECUTE == Constant.IS_TRUE))
                .Select(o => o.TDL_SERVICE_NAME).ToList();
            if (IsNotNullOrEmpty(disallowances))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuKhongChoPhepKhongThucHienKhongChoPhepHoanUng, string.Join(",", disallowances));
                return false;
            }

            //Bat buoc bac sy xac nhan dong y khong thuc hien (giong HisSereServCheck.IsAllowUpdateToNoExecute)
            if (HisSereServCFG.MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE)
            {
                List<HIS_SERE_SERV> notAccepts = ss.Where(o => o.IS_ACCEPTING_NO_EXECUTE != Constant.IS_TRUE
                    && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT
                    && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC
                    && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU
                    && HisRoomCFG.DATA.Exists(t => t.ID == o.TDL_REQUEST_ROOM_ID && t.IS_EXAM == Constant.IS_TRUE)).ToList();

                if (IsNotNullOrEmpty(notAccepts))
                {
                    string str = "";
                    foreach (HIS_SERE_SERV s in notAccepts)
                    {
                        V_HIS_ROOM room = HisRoomCFG.DATA.Where(o => o.ID == s.TDL_REQUEST_ROOM_ID).FirstOrDefault();
                        if (room != null)
                        {
                            str += string.Format("{0} ({1}-{2}); ", s.TDL_SERVICE_NAME, s.TDL_SERVICE_REQ_CODE, room.ROOM_NAME);
                        }
                    }
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_BacSyChuaXacNhanDongYKhongThucHien, str);
                    return false;
                }
            }

            HisSereServCheck checker = new HisSereServCheck(param);
            if (!checker.HasNoInvoice(ss)
                || !checker.HasNoDebt(sereServIds)
                || !checker.HasNoDeposit(sereServIds, true))
            {
                return false;
            }

            sereServs = ss;
            return true;
        }

        /// <summary>
        /// Dich vu chua thuc hien: y lenh o trang thai "chua xu ly",
        /// hoac "dang xu ly" nhung dich vu da duoc xac nhan khong thuc hien (IS_CONFIRM_NO_EXCUTE = 1)
        /// </summary>
        private bool IsNotExecuted(List<HIS_SERE_SERV> sereServs)
        {
            List<long> serviceReqIds = sereServs.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList();
            List<HIS_SERVICE_REQ> serviceReqs = IsNotNullOrEmpty(serviceReqIds) ? new HisServiceReqGet().GetByIds(serviceReqIds) : null;

            List<string> executeds = new List<string>();
            foreach (HIS_SERE_SERV s in sereServs)
            {
                HIS_SERVICE_REQ req = s.SERVICE_REQ_ID.HasValue && serviceReqs != null ? serviceReqs.FirstOrDefault(o => o.ID == s.SERVICE_REQ_ID.Value) : null;
                bool isNotExecuted = req != null
                    && (req.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL
                        || (req.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL && s.IS_CONFIRM_NO_EXCUTE == Constant.IS_TRUE));
                if (!isNotExecuted)
                {
                    executeds.Add(s.TDL_SERVICE_NAME);
                }
            }

            if (IsNotNullOrEmpty(executeds))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuDaThucHienKhongChoPhepHoanUng, string.Join(",", executeds));
                return false;
            }
            return true;
        }
    }
}
