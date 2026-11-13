using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisTransactionOtherBillSDO
    {
        public HIS_TRANSACTION HisTransaction { get; set; }
        public List<HIS_BILL_GOODS> HisBillGoods { get; set; }
        public long RequestRoomId { get; set; }
        //Danh sach hinh thuc thanh toan (tuy chon - chi xu ly khi config MOS.HIS_TRANSACTION.MULTI_PAYFORM bat)
        public List<PayformDetailSDO> PayformDetails { get; set; }
    }
}
