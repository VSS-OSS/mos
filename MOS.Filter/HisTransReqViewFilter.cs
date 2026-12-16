
namespace MOS.Filter
{
    public class HisTransReqViewFilter : FilterBase
    {
        public string TDL_TREATMENT_CODE { get; set; }
        public long? TREATMENT_ID { get; set; }
        public long? TRANS_REQ_STT_ID { get; set; }
        /// <summary>
        /// TKT-63. Loc theo tinh trang gach no cua giao dich QR. Khong phai cot trong bang:
        /// HisTransReqViewFilterQuery dich gia tri nay thanh dieu kien tren cac cot san co.
        /// 1 = tien da ve chua gach no, 2 = da gach no, 3 = da hoan tien nguoi benh.
        /// </summary>
        public short? QR_SETTLE_OPTION { get; set; }
        public HisTransReqViewFilter()
            : base()
        {
        }
    }
}
