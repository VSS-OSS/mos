
namespace MOS.SDO
{
    /// <summary>
    /// TKT-63. Ke toan xu ly mot giao dich "Tien da ve chua gach no" tai man Danh sach QR.
    /// </summary>
    public class HisTransReqResolveUnsettledSDO
    {
        /// <summary>Ma yeu cau thanh toan can xu ly (HIS_TRANS_REQ.ID)</summary>
        public long TRANS_REQ_ID { get; set; }

        /// <summary>
        /// Cach xu ly. Theo MOS.MANAGER.Config.HisTransReqCFG.SettleStt:
        /// 2 = da gach no tay; 3 = da hoan tien cho nguoi benh.
        /// </summary>
        public short RESOLVE_TYPE { get; set; }

        /// <summary>Ghi chu cua ke toan. Noi vao HIS_TRANS_REQ.UNSETTLED_REASON.</summary>
        public string NOTE { get; set; }
    }
}
