using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentGet : GetBase
    {
        /// <summary>
        /// Lay tron goi tinh trang vien phi cua ho so, kem can cu xac dinh dien thu sau.
        /// </summary>
        /// <param name="treatmentId">Ma ho so dieu tri</param>
        internal HisTreatmentPaylaterFeeSDO GetPaylaterFeeStatus(long treatmentId)
        {
            try
            {
                HisTreatmentPaylaterFeeSDO result = new HisTreatmentPaylaterFeeSDO();
                result.TREATMENT_ID = treatmentId;

                //Bat buoc truyen ma ho so. Bo loc view tien khi khong co dieu kien loc hop le
                //se tu chen dieu kien khong bao gio dung va tra ve rong.
                if (treatmentId <= 0)
                {
                    result.IS_UNDETERMINED = true;
                    result.REASON = HisTreatmentPaylaterFeeSDO.PaylaterReason.UNDETERMINED;
                    return result;
                }

                V_HIS_TREATMENT_FEE treatmentFee = this.GetFeeViewById(treatmentId);

                //Tang truy xuat du lieu khi may chu CSDL loi thi tra ve rong chu khong bao loi.
                //Khi do coi la KHONG XAC DINH DUOC, tuyet doi khong duoc coi la het no.
                if (treatmentFee == null)
                {
                    result.IS_UNDETERMINED = true;
                    result.IS_PAYLATER = true;
                    result.REASON = HisTreatmentPaylaterFeeSDO.PaylaterReason.UNDETERMINED;
                    return result;
                }

                result.TREATMENT_CODE = treatmentFee.TREATMENT_CODE;
                result.TOTAL_PRICE = treatmentFee.TOTAL_PRICE;
                result.TOTAL_HEIN_PRICE = treatmentFee.TOTAL_HEIN_PRICE;
                result.TOTAL_PATIENT_PRICE = treatmentFee.TOTAL_PATIENT_PRICE;

                decimal? unpaid = this.GetUnpaid(treatmentFee);
                result.UNPAID = unpaid;
                //So da thu tinh bang tong tien phai tra tru so con no, de cac con so tren man hinh
                //luon cong tru khop nhau.
                result.OBTAINED = unpaid.HasValue
                    ? CommonUtil.NVL(treatmentFee.TOTAL_PATIENT_PRICE) - unpaid.Value
                    : (decimal?)null;

                HisTreatmentPaylaterFeeSDO.PaylaterReason reason = this.DeterminePaylaterReason(treatmentId, treatmentFee);
                result.REASON = reason;
                result.IS_PAYLATER = reason != HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE;

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Xac dinh can cu khien ho so duoc coi la dien thu sau, theo khoa cau hinh can cu.
        /// </summary>
        internal HisTreatmentPaylaterFeeSDO.PaylaterReason DeterminePaylaterReason(long treatmentId, V_HIS_TREATMENT_FEE treatmentFee)
        {
            try
            {
                HisTreatmentCFG.PaylaterDetermineOption option = HisTreatmentCFG.PAYLATER_DETERMINE_OPTION;

                if (option == HisTreatmentCFG.PaylaterDetermineOption.DISABLED)
                {
                    return HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE;
                }

                if (option == HisTreatmentCFG.PaylaterDetermineOption.BY_OWE_TYPE)
                {
                    return (treatmentFee != null && treatmentFee.OWE_TYPE_ID.HasValue)
                        ? HisTreatmentPaylaterFeeSDO.PaylaterReason.OWE_TYPE
                        : HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE;
                }

                //Dau cap cuu lay o muc HO SO. Cot cung ten IS_EMERGENCY cung co tren HIS_SERVICE_REQ
                //nhung la dau cua y lenh, khong dung o day.
                bool isEmergency = treatmentFee != null
                    && treatmentFee.IS_EMERGENCY.HasValue
                    && treatmentFee.IS_EMERGENCY.Value != 0;

                if (option == HisTreatmentCFG.PaylaterDetermineOption.BY_EMERGENCY)
                {
                    return isEmergency
                        ? HisTreatmentPaylaterFeeSDO.PaylaterReason.EMERGENCY
                        : HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE;
                }

                //Nhanh gop kiem dau cap cuu TRUOC, vi dau nay nam ngay tren view tien nen khong ton
                //them truy van. Chi khi ho so khong phai cap cuu moi di dem y lenh.
                if (option == HisTreatmentCFG.PaylaterDetermineOption.BY_EMERGENCY_OR_SERVICE_REQ && isEmergency)
                {
                    return HisTreatmentPaylaterFeeSDO.PaylaterReason.EMERGENCY;
                }

                if (option == HisTreatmentCFG.PaylaterDetermineOption.BY_SERVICE_REQ
                    || option == HisTreatmentCFG.PaylaterDetermineOption.BY_EMERGENCY_OR_SERVICE_REQ)
                {
                    return DAOWorker.HisServiceReqDAO.ExistsPaylaterServiceReq(treatmentId)
                        ? HisTreatmentPaylaterFeeSDO.PaylaterReason.SERVICE_REQ
                        : HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE;
                }

                return HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                //Khong xac dinh duoc thi coi la thuoc dien canh bao, khong duoc coi la het no
                return HisTreatmentPaylaterFeeSDO.PaylaterReason.UNDETERMINED;
            }
        }

        /// <summary>
        /// Lay danh sach ma ho so thuoc dien thu sau, phuc vu bo loc cua man hinh danh sach.
        /// Dung CommonParam RIENG de khong dinh phan trang cua truy van goc.
        /// </summary>
        /// <param name="inDateFrom">Gioi han ngay vao vien tu, bat buoc de khong quet toan bang</param>
        /// <param name="inDateTo">Gioi han ngay vao vien den</param>
        internal List<long> GetPaylaterTreatmentIds(long? inDateFrom, long? inDateTo)
        {
            List<long> result = new List<long>();
            try
            {
                HisTreatmentCFG.PaylaterDetermineOption option = HisTreatmentCFG.PAYLATER_DETERMINE_OPTION;
                if (option == HisTreatmentCFG.PaylaterDetermineOption.DISABLED)
                {
                    return result;
                }

                //Nhanh theo y lenh buoc phai dem qua bang y lenh vốn rat lon, nen bat buoc
                //phai co gioi han khoang thoi gian vao vien.
                bool needServiceReq = option == HisTreatmentCFG.PaylaterDetermineOption.BY_SERVICE_REQ
                    || option == HisTreatmentCFG.PaylaterDetermineOption.BY_EMERGENCY_OR_SERVICE_REQ;
                if (needServiceReq && !inDateFrom.HasValue && !inDateTo.HasValue)
                {
                    LogSystem.Warn("GetPaylaterTreatmentIds: thieu gioi han ngay vao vien, bo qua de tranh quet toan bang");
                    return result;
                }

                HisTreatmentFeeViewFilterQuery feeFilter = new HisTreatmentFeeViewFilterQuery();
                if (inDateFrom.HasValue)
                {
                    feeFilter.IN_DATE_FROM = inDateFrom.Value;
                }
                if (inDateTo.HasValue)
                {
                    feeFilter.IN_DATE_TO = inDateTo.Value;
                }

                //CommonParam rieng, tranh nhan phan trang cua truy van goc
                List<V_HIS_TREATMENT_FEE> fees = new HisTreatmentGet(new CommonParam()).GetFeeView(feeFilter);
                if (fees == null || fees.Count == 0)
                {
                    return result;
                }

                foreach (V_HIS_TREATMENT_FEE fee in fees)
                {
                    if (this.DeterminePaylaterReason(fee.ID, fee) != HisTreatmentPaylaterFeeSDO.PaylaterReason.NONE)
                    {
                        result.Add(fee.ID);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Ho so co bi canh bao cong no hay khong, dung chung cho luong luu y lenh va luong ket thuc.
        /// Tra ve so tien con no qua tham so unpaid.
        /// </summary>
        /// <param name="treatmentId">Ma ho so dieu tri</param>
        /// <param name="unpaid">So tien con no lay duoc</param>
        internal bool IsPaylaterDebtOverThreshold(long treatmentId, ref decimal unpaid)
        {
            unpaid = 0;
            try
            {
                HisTreatmentPaylaterFeeSDO feeStatus = this.GetPaylaterFeeStatus(treatmentId);
                if (feeStatus == null)
                {
                    return false;
                }

                if (!feeStatus.IS_PAYLATER)
                {
                    return false;
                }

                //Khong lay duoc ban ghi tien thi coi la khong xac dinh duoc va van canh bao
                if (feeStatus.IS_UNDETERMINED)
                {
                    return true;
                }

                unpaid = CommonUtil.NVL(feeStatus.UNPAID);
                return unpaid > HisTreatmentCFG.PAYLATER_MIN_DEBT_AMOUNT;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }
    }
}
