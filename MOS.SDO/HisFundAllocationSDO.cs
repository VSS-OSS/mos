using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Mot dong chi phi tren man phan bo bao hiem bao lanh (api/HisFundAllocation/GetDetail)
    /// </summary>
    public class HisFundAllocationLineSDO
    {
        public long SERE_SERV_ID { get; set; }
        public string TDL_SERVICE_CODE { get; set; }
        public string TDL_SERVICE_NAME { get; set; }
        public string SERVICE_TYPE_NAME { get; set; }
        public string SERVICE_UNIT_NAME { get; set; }
        public string REQUEST_ROOM_NAME { get; set; }
        public long TDL_INTRUCTION_TIME { get; set; }
        public long? PARENT_ID { get; set; }
        public short? IS_OUT_PARENT_FEE { get; set; }
        public long? PACKAGE_ID { get; set; }
        /// <summary>
        /// Dong nam trong goi: co PACKAGE_ID, hoac dong cha theo PARENT_ID co PACKAGE_ID va IS_OUT_PARENT_FEE khac 1
        /// </summary>
        public bool IsInPackage { get; set; }

        /// <summary>
        /// So luong hien tai cua dong (HIS_SERE_SERV.AMOUNT). Dong khong con (ChangeType = 3) la so da luu
        /// </summary>
        public decimal CurrentAmount { get; set; }
        /// <summary>
        /// Tien BN phai tra hien tai cua dong (HIS_SERE_SERV.VIR_TOTAL_PATIENT_PRICE). Dong khong con la so da luu
        /// </summary>
        public decimal CurrentTotalPrice { get; set; }

        public decimal FUND_AMOUNT { get; set; }
        public decimal FUND_PRICE { get; set; }
        public decimal FUND_TOTAL_PRICE { get; set; }
        public decimal PATIENT_AMOUNT { get; set; }
        public decimal PATIENT_PRICE { get; set; }
        public decimal PATIENT_TOTAL_PRICE { get; set; }

        /// <summary>
        /// So luong BH tra da luu truoc khi dong thay doi (chi co khi ChangeType = 2)
        /// </summary>
        public decimal? OldFundAmount { get; set; }
        /// <summary>
        /// Thanh tien BH tra da luu truoc khi dong thay doi (chi co khi ChangeType = 2)
        /// </summary>
        public decimal? OldFundTotalPrice { get; set; }

        /// <summary>
        /// 0: khong doi, 1: dong moi, 2: dong thay doi so luong hoac tien, 3: dong khong con la chi phi cua ho so
        /// </summary>
        public short ChangeType { get; set; }
    }

    /// <summary>
    /// Du lieu man phan bo cua mot ho so (api/HisFundAllocation/GetDetail)
    /// </summary>
    public class HisFundAllocationDetailSDO
    {
        /// <summary>
        /// Phien ban hien hanh, null khi ho so chua phan bo
        /// </summary>
        public V_HIS_FUND_ALLOCATION Allocation { get; set; }
        public List<HisFundAllocationLineSDO> Lines { get; set; }
    }

    public class HisFundAllocationSaveLineSDO
    {
        public long SereServId { get; set; }
        /// <summary>
        /// Q0 luc mo man (CurrentAmount)
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// T0 luc mo man (CurrentTotalPrice)
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// QB
        /// </summary>
        public decimal FundAmount { get; set; }
        /// <summary>
        /// TB
        /// </summary>
        public decimal FundTotalPrice { get; set; }
    }

    /// <summary>
    /// Du lieu dau vao luu phan bo (api/HisFundAllocation/Save)
    /// </summary>
    public class HisFundAllocationSaveSDO
    {
        public long TreatmentId { get; set; }
        /// <summary>
        /// Phien ban dang mo, null khi ho so chua phan bo
        /// </summary>
        public long? FundAllocationId { get; set; }
        /// <summary>
        /// MODIFY_TIME cua phien ban luc mo man
        /// </summary>
        public long? ModifyTime { get; set; }
        public decimal? FundBudget { get; set; }
        public decimal? SurchargeRatio { get; set; }
        public List<HisFundAllocationSaveLineSDO> Lines { get; set; }
    }

    /// <summary>
    /// Du lieu dau vao Chot, Sua sau chot, Huy phan bo (api/HisFundAllocation/Finish, Reopen, Cancel)
    /// </summary>
    public class HisFundAllocationActionSDO
    {
        public long FundAllocationId { get; set; }
        /// <summary>
        /// MODIFY_TIME cua phien ban luc mo man
        /// </summary>
        public long? ModifyTime { get; set; }
        /// <summary>
        /// Ly do huy, bat buoc voi api/HisFundAllocation/Cancel
        /// </summary>
        public string CancelReason { get; set; }
    }
}
