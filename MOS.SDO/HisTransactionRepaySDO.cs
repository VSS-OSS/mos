using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisTransactionRepaySDO
    {
        //Thong tin transaction
        public HIS_TRANSACTION Transaction { get; set; }
        //Danh sach tam ung can hoan ung
        public List<long> SereServDepositIds { get; set; }
        public long RequestRoomId { get; set; }
        //Ma phieu nhap kho - khi giao dich tao tu luong nhap lai xuat ban (TSD)
        public long? IMP_MEST_ID { get; set; }
        //Danh sach dich vu thanh toan (HIS_SERE_SERV_BILL) can hoan ung theo dich vu
        public List<long> SereServBillIds { get; set; }
    }
}
