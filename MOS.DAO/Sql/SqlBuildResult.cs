using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.DAO.Sql
{
    public class SqlBuildResult
    {
        public List<string> Conditions { get; set; }
        public Dictionary<string, object> Parameters { get; set; }

        public SqlBuildResult()
        {
            Conditions = new List<string>();
            Parameters = new Dictionary<string, object>();
        }
    }
}
