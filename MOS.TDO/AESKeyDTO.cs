using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class AESKeyDto
    {
        public string key { get; set; }
        public string iv { get; set; }
        public AESKeyDto(string key, string Iv)
        {
            this.key = key;
            this.iv = Iv;
        }
    }
}
