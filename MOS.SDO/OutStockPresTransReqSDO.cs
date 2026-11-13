using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao de tao yeu cau thanh toan cho phan thuoc/vat tu mua ngoai cua mot don thuoc.
    /// </summary>
    public class OutStockPresTransReqSDO
    {
        /// <summary>
        /// Y lenh don thuoc vua luu.
        /// </summary>
        public long ServiceReqId { get; set; }

        /// <summary>
        /// Kho nha thuoc bac si da chon khi ke don.
        /// </summary>
        public long DrugStoreId { get; set; }

        /// <summary>
        /// Phong bac si dang lam viec.
        /// </summary>
        public long ReqRoomId { get; set; }
    }
}
