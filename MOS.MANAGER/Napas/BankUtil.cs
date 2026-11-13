using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Napas
{
    public class BankUtil
    {
        public const string NAPAS_HASH_ALG = "SHA256";
        public const string BANK_NAPAS_STR = "NAPAS";

        internal static string NapasClientId = ConfigurationManager.AppSettings["MOS.MANAGER.Napas.ClientId"];
        internal static string NapasClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.Napas.ClientSecret"];
        internal static string NapasPublicCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Napas.PublicCertPath"];
        internal static string NapasPrivateCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Napas.PrivateCertPath"];
        internal static string NapasPrivateCertPass = ConfigurationManager.AppSettings["MOS.MANAGER.Napas.PrivateCertPass"];
        internal static string NapasPublickeyPath = ConfigurationManager.AppSettings["MOS.MANAGER.NAPAS.PublickeyPath"];

        public const string STATUS_CODE_SUCCESS = "200";
        public const string STATUS_CODE_FAIL = "400";

        public const string STATUS_NOTI_SUCCESS = "ACSP";
        public const string STATUS_NOTI_FAIL = "RJCT";

    }

}
