using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class BillResultTDO
    {
        public BillResultTDO()
        {
            data = new BillResultDetailTDO();
        }

        public string code { get; set; }
        public BillResultDetailTDO data { get; set; }
        public string checksum { get; set; }
    }
}
