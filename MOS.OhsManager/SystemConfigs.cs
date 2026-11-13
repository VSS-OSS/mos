using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.OhsManager
{
    public class SystemConfigs
    {
        public static string CFG__CERTIFCATE_PATH = ConfigurationManager.AppSettings["MOS.MANAGER.HisOpenSourceStore.CertificatePath"];
        public static string CFG__CERTIFCATE_PASS = ConfigurationManager.AppSettings["MOS.MANAGER.HisOpenSourceStore.CertificatePass"];
        public static string CFG__CLIENT_CODE = ConfigurationManager.AppSettings["MOS.MANAGER.HisOpenSourceStore.ClientCode"];
        public static string CFG__BASE_URL = ConfigurationManager.AppSettings["MOS.MANAGER.HisOpenSourceStore.BaseUrl"];
    }
}
