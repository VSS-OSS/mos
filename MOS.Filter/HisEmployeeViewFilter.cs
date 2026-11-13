
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisEmployeeViewFilter : FilterBase
    {
        public long? ID__NOT_EQUAL { get; set; }
        public long? MEDICINE_TYPE_RANK { get; set; }
        
        public List<string> LOGINNAMEs { get; set; }
        public string LOGINNAME__EXACT { get; set; }

        //Loc theo co "duoc huy ket thuc / huy bat dau y lenh CLS" (nullable, backward compatible)
        //= 1: chi lay nhan vien duoc tich co; = 0 hoac khong truyen: khong loc
        public short? ALLOW_UNFINISH_UNSTART_SEREREQ { get; set; }

        public HisEmployeeViewFilter()
            : base()
        {
        }
    }
}
