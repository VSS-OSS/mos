using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.OracleUDT
{
    public class TReqRow : INullable, IOracleCustomType
    {
        private bool objectIsNull;

        [OracleObjectMappingAttribute("TREATMENT_ID")]
        public long? TREATMENT_ID { get; set; }
        [OracleObjectMappingAttribute("SERE_SERV_ID")]
        public long? SERE_SERV_ID { get; set; }
        [OracleObjectMappingAttribute("LOGINNAME")]
        public string LOGINNAME { get; set; }


        public static TReqRow Null
        {
            get
            {
                TReqRow company = new TReqRow();
                company.objectIsNull = true;
                return company;
            }
        }

        public bool IsNull
        {
            get { return objectIsNull; }
        }

        public void FromCustomObject(Oracle.DataAccess.Client.OracleConnection con, IntPtr pUdt)
        {
            OracleUdt.SetValue(con, pUdt, "TREATMENT_ID", TREATMENT_ID);
            OracleUdt.SetValue(con, pUdt, "SERE_SERV_ID", SERE_SERV_ID);
            OracleUdt.SetValue(con, pUdt, "LOGINNAME", LOGINNAME);
        }

        public void ToCustomObject(Oracle.DataAccess.Client.OracleConnection con, IntPtr pUdt)
        {
            TREATMENT_ID = (long?)OracleUdt.GetValue(con, pUdt, "TREATMENT_ID");
            SERE_SERV_ID = (long?)OracleUdt.GetValue(con, pUdt, "SERE_SERV_ID");
            LOGINNAME = (string)OracleUdt.GetValue(con, pUdt, "LOGINNAME");
        }
    }
}
