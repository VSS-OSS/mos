using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSereServFile;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream
{
    /// <summary>
    /// Lay file ket qua de dinh kem vao /api/newreport (truong KQ_Base64).
    ///
    /// Nguon du lieu: HIS_SERE_SERV_FILE - cac file bac si dinh kem khi tra ket qua CLS
    /// (mau man hinh Thuc hien dich vu luu qua HisSereServExtCreateFile/UpdateFile).
    /// File luu tren FSS, tai ve bang HisSereServFileGet.GetFile.
    ///
    /// KQ_Base64 KHONG bat buoc theo tai lieu tich hop: khong co file thi van gui ban tin ket qua.
    /// </summary>
    internal class CarestreamResultPdfProvider
    {
        /// <summary>Gioi han kich thuoc file gui sang PACS (byte). File lon hon se bi bo qua.</summary>
        private const int MAX_FILE_SIZE = 20 * 1024 * 1024;

        private const string PDF_EXTENSION = ".pdf";

        /// <summary>
        /// Tra ve chuoi base64 cua file ket qua, hoac null neu khong co / khong lay duoc.
        /// Khong bao gio nem exception ra ngoai: thieu file thi van gui ban tin ket qua.
        /// </summary>
        internal static string GetBase64(HIS_SERE_SERV_EXT ext)
        {
            if (ext == null)
            {
                return null;
            }

            try
            {
                HIS_SERE_SERV_FILE file = SelectFile(ext.SERE_SERV_ID);
                if (file == null)
                {
                    return null;
                }

                byte[] data = Download(file);
                if (data == null || data.Length == 0)
                {
                    return null;
                }

                if (data.Length > MAX_FILE_SIZE)
                {
                    LogSystem.Warn(String.Format("File ket qua vuot gioi han gui sang PACS Carestream, bo qua. SERE_SERV_FILE_ID: {0}, kich thuoc: {1} byte",
                        file.ID, data.Length));
                    return null;
                }

                return Convert.ToBase64String(data);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Loi lay file ket qua gui PACS Carestream. SERE_SERV_EXT_ID: " + ext.ID, ex);
                return null;
            }
        }

        /// <summary>
        /// Chon file ket qua cua dich vu: uu tien file PDF, moi nhat truoc.
        /// </summary>
        private static HIS_SERE_SERV_FILE SelectFile(long sereServId)
        {
            List<HIS_SERE_SERV_FILE> files = new HisSereServFileGet(new CommonParam())
                .GetBySereServIds(new List<long>() { sereServId });

            if (files == null || files.Count == 0)
            {
                return null;
            }

            files = files
                .Where(o => o != null && !String.IsNullOrWhiteSpace(o.URL) && o.IS_DELETE != MOS.UTILITY.Constant.IS_TRUE)
                .OrderByDescending(o => o.CREATE_TIME ?? 0)
                .ToList();

            if (files.Count == 0)
            {
                return null;
            }

            HIS_SERE_SERV_FILE pdf = files.FirstOrDefault(o => IsPdf(o));
            return pdf != null ? pdf : files[0];
        }

        private static bool IsPdf(HIS_SERE_SERV_FILE file)
        {
            string name = !String.IsNullOrWhiteSpace(file.SERE_SERV_FILE_NAME) ? file.SERE_SERV_FILE_NAME : file.URL;
            return !String.IsNullOrWhiteSpace(name)
                && name.Trim().EndsWith(PDF_EXTENSION, StringComparison.OrdinalIgnoreCase);
        }

        private static byte[] Download(HIS_SERE_SERV_FILE file)
        {
            FileHolder holder = new HisSereServFileGet(new CommonParam()).GetFile(file.ID);
            if (holder == null || holder.Content == null)
            {
                LogSystem.Warn("Khong tai duoc file ket qua tu FSS. SERE_SERV_FILE_ID: " + file.ID);
                return null;
            }

            using (Stream stream = holder.Content)
            {
                if (stream.CanSeek)
                {
                    stream.Position = 0;
                }

                using (MemoryStream buffer = new MemoryStream())
                {
                    stream.CopyTo(buffer);
                    return buffer.ToArray();
                }
            }
        }
    }
}
