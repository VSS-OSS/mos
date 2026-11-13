using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TestMaterialByNormationSDO
    {
        public long? MATERIAL_TYPE_ID { get; set; }
        public decimal? NORMATION_AMOUNT { get; set; }

        /// <summary>
        /// So y lenh chua hoan thanh trong nhom hoa chat nay
        /// </summary>
        public int UNFINISHED_COUNT { get; set; }

        /// <summary>
        /// So y lenh da gan phieu xuat trong nhom hoa chat nay
        /// </summary>
        public int EXPORTED_COUNT { get; set; }
    }
}
