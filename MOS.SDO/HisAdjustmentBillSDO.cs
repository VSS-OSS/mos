using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisAdjustmentBillSDO
    {
        public HIS_TRANSACTION Transaction { get; set; } //Giao dịch điều chỉnh
        public List<HIS_SERE_SERV_BILL> SereServBills { get; set; } //Chi tiết điều chỉnh
        public long RequestRoomId { get; set; } // phong lam viec
        public long OriginalTransactionId { get; set; } // hoa don goc
        public long? TreatmentId { get; set; }
    }

    public class HisAdjustmentBillResultSDO
    {
        public HIS_TRANSACTION TransactionBill { get; set; } //Giao dịch điều chỉnh
        public List<HIS_SERE_SERV_BILL> SereServBills { get; set; } //Chi tiết điều chỉnh
    }
    
}
