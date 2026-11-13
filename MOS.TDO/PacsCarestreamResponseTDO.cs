using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    /// <summary>
    /// Ket qua tra ve chung cua cac API PACS Carestream.
    /// Thanh cong: {"success":[{"MaChiDinh":"...","Status":"true"}]}
    /// That bai  : {"error":{"MaChiDinh":"...","status":"Bad Request","title":"..."}}
    /// Dung cho CA HAI chieu: HIS doc ket qua tu PACS, va HIS tra ket qua cho PACS.
    /// </summary>
    public class PacsCarestreamResponseTDO
    {
        public List<PacsCarestreamSuccessTDO> success { get; set; }
        public PacsCarestreamErrorTDO error { get; set; }

        /// <summary>
        /// PACS xu ly thanh cong hay khong.
        /// Luu y: truong Status trong ban tin la CHUOI "true" chu khong phai boolean.
        /// </summary>
        public bool IsSuccess()
        {
            if (this.error != null)
            {
                return false;
            }
            if (this.success == null || this.success.Count == 0)
            {
                return false;
            }
            foreach (PacsCarestreamSuccessTDO item in this.success)
            {
                if (item == null || !item.IsTrue())
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Mo ta loi de ghi log / EventLog
        /// </summary>
        public string GetErrorMessage()
        {
            if (this.error == null)
            {
                return "";
            }
            return String.Format("{0} - {1}", this.error.status, this.error.title);
        }

        public static PacsCarestreamResponseTDO MakeSuccess(string maChiDinh)
        {
            PacsCarestreamResponseTDO result = new PacsCarestreamResponseTDO();
            result.success = new List<PacsCarestreamSuccessTDO>();
            result.success.Add(new PacsCarestreamSuccessTDO() { MaChiDinh = maChiDinh, Status = "true" });
            return result;
        }

        public static PacsCarestreamResponseTDO MakeError(string maChiDinh, string status, string title)
        {
            PacsCarestreamResponseTDO result = new PacsCarestreamResponseTDO();
            result.error = new PacsCarestreamErrorTDO() { MaChiDinh = maChiDinh, status = status, title = title };
            return result;
        }
    }

    public class PacsCarestreamSuccessTDO
    {
        public string MaChiDinh { get; set; }
        /// <summary>Chuoi "true" / "false" theo tai lieu tich hop</summary>
        public string Status { get; set; }

        public bool IsTrue()
        {
            return !String.IsNullOrWhiteSpace(this.Status)
                && String.Equals(this.Status.Trim(), "true", StringComparison.OrdinalIgnoreCase);
        }
    }

    public class PacsCarestreamErrorTDO
    {
        public string MaChiDinh { get; set; }
        public string status { get; set; }
        public string title { get; set; }
    }
}
