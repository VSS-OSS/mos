using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.OracleUDT
{
    public class TtReqRow : INullable, IOracleCustomType
    {
        [OracleArrayMapping()]
        public TReqRow[] TReqRowArray;

        private bool objectIsNull;

        #region INullable Members

        public bool IsNull
        {
            get { return objectIsNull; }
        }

        public static TtReqRow Null
        {
            get
            {
                TtReqRow obj = new TtReqRow();
                obj.objectIsNull = true;
                return obj;
            }
        }

        #endregion

        #region IOracleCustomType Members

        public void FromCustomObject(OracleConnection con, IntPtr pUdt)
        {
            OracleUdt.SetValue(con, pUdt, 0, TReqRowArray);
        }

        public void ToCustomObject(OracleConnection con, IntPtr pUdt)
        {
            TReqRowArray = (TReqRow[])OracleUdt.GetValue(con, pUdt, 0);
        }

        #endregion
    }
}
