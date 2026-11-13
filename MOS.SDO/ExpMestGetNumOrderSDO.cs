using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class ExpMestGetNumOrderSDO
    {
        public long date { get; set; } // ngay thang nam ddmmyy
        public long areaId { get; set; } // ID khu vuc
        public ExpMestGetNumOrderSDO() { }
        public ExpMestGetNumOrderSDO(long _date, long _areaId)
        {
            this.date = _date;
            this.areaId = _areaId;
        }
    }

}
