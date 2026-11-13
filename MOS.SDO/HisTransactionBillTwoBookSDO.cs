using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisTransactionBillTwoBookSDO
    {
        public HIS_TRANSACTION RecieptTransaction { get; set; }
        public HIS_TRANSACTION InvoiceTransaction { get; set; }

        public List<HIS_SERE_SERV_BILL> RecieptSereServBills { get; set; }
        public List<HIS_SERE_SERV_BILL> InvoiceSereServBills { get; set; }

        public decimal RecieptPayAmount { get; set; }
        public decimal InvoicePayAmount { get; set; }
        public long RequestRoomId { get; set; }
        public long TreatmentId { get; set; }
        public bool IsAutoRepay { get; set; }
        public long? RepayAccountBookId { get; set; }
        public long? RepayNumOrder { get; set; }

        //Danh sach chiet khau gan voi tung giao dich (HIS_TRANSACTION_DISCOUNT)
        public List<HIS_TRANSACTION_DISCOUNT> RecieptHisTransactionDiscounts { get; set; }
        public List<HIS_TRANSACTION_DISCOUNT> InvoiceHisTransactionDiscounts { get; set; }

        //Danh sach hinh thuc thanh toan (tuy chon - chi xu ly khi config MOS.HIS_TRANSACTION.MULTI_PAYFORM bat)
        public List<PayformDetailSDO> PayformDetails { get; set; }
    }
}
