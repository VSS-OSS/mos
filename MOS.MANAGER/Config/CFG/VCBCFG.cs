using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class VCBCFG
    {
        private static TDO.VCBTokenTDO data;
        public static TDO.VCBTokenTDO DATA
        {
            get
            {
                return data;
            }
        }

        public static void setData(TDO.VCBTokenTDO token){
            data = token;
        }
    }
}
