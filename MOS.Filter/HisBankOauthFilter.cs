
namespace MOS.Filter
{
    public class HisBankOauthFilter : FilterBase
    {
        public string LOGINNAME__EXACT { get; set; }
        public string BANK_CODE__EXACT { get; set; }

        public long? ACCESS_TOKEN_EXPIRY_FROM { get; set; }
        public long? ACCESS_TOKEN_EXPIRY_TO { get; set; }

        public HisBankOauthFilter()
            : base()
        {
        }
    }
}
