using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.OracleUDT
{
    [OracleCustomTypeMappingAttribute("HIS_RS.T_REQ_ROW")]
    public class TReqRowFactory : IOracleCustomTypeFactory
    {
        public IOracleCustomType CreateObject()
        {
            return new TReqRow();
        }
    }
}
