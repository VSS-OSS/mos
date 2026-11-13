using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.OhsManager
{
    public class OhsApiInputBase
    {
        public object ApiData { get; set; }
        public OhsCommonParam CommonParam { get; set; }
    }

    public class OhsApiResultBase<T>
    {
        public T Data { get; set; }
        public OhsResultParam Param { get; set; }
        public bool Success { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public long TotalRecords { get; set; }
    }

    public class OhsCommonParam
    {
        public int? Start { get; set; }
        public int? Limit { get; set; }
        public string LanguageCode { get; set; }

        public OhsCommonParam()
        {
        }

        public OhsCommonParam(int? start, int? limit)
        {
            this.Start = start;
            this.Limit = limit;
        }
    }

    public class OhsResultParam
    {

        public List<string> Messages = new List<string>();
        public List<string> BugCodes = new List<string>();

        private bool hasException;
        public bool HasException
        {
            get
            {
                return hasException;
            }
            set
            {
                //if (value) hasException = value; //Chi cho phep set true, ko cho phep set false
                hasException = value;
            }
        }


        public OhsResultParam()
        {
            Messages = new List<string>();
            BugCodes = new List<string>();
        }
    }
}
