using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config.CFG
{
    class HisPatientBankAccountCFG
    {
        internal static string MB_BANK_PROD_BASE_URL = ConfigurationSettings.AppSettings["MOS.MANAGER.MB_BANK.BaseUrl"];

        internal static string PVCB_BANK_PROD_BASE_URL = ConfigurationSettings.AppSettings["MOS.MANAGER.Refund.PVCB_BANK.BaseUrl"];
        internal static string PVCB_BANK_PROD_PUBLIC_KEY = ConfigurationSettings.AppSettings["MOS.MANAGER.Refund.PVCB_BANK.PublicKeyPem"];//pem bank cung cấp
        internal static string PVCB_BANK_PROD_PRIVATE_KEY_PEM = ConfigurationSettings.AppSettings["MOS.MANAGER.Refund.PVCB_BANK.PrivateKeyPem"];//pem tự gen

        public static void Reload()
        {
        }
    }
}
