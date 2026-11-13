using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisPackageCounterSDO : HIS_PACKAGE 
    {
        public long? TOTAL_PACKAGE_USED { get; set; } // tong so lan goi da su dung
    }
}
