using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.PACS.Fhir
{
    public static class PacsFhirLogger
    {
        private static readonly object _lock = new object();

        private static string GetLogFilePath(string fileName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string dateFolder = DateTime.Now.ToString("yyyyMMdd");
            string dir = Path.Combine(baseDir, "logs", "PACS_FHIR", dateFolder);

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            return Path.Combine(dir, fileName + ".txt");
        }

        public static void Write(string fileName, string message, Exception ex = null)
        {
            try
            {
                string filePath = GetLogFilePath(fileName);

                var sb = new StringBuilder();
                sb.AppendFormat("[{0}] {1}{2}",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    message,
                    Environment.NewLine);

                if (ex != null)
                {
                    sb.AppendFormat("         Exception : {0}{1}", ex.Message, Environment.NewLine);
                    sb.AppendFormat("         Type      : {0}{1}", ex.GetType().Name, Environment.NewLine);
                    sb.AppendFormat("         StackTrace: {0}{1}", ex.StackTrace, Environment.NewLine);

                    if (ex.InnerException != null)
                    {
                        sb.AppendFormat("         Inner     : {0}{1}", ex.InnerException.Message, Environment.NewLine);
                    }
                }

                lock (_lock)
                {
                    File.AppendAllText(filePath, sb.ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // Không ảnh hưởng luồng chính
            }
        }
    }
}
