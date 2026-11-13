using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;

namespace MOS.MANAGER.HisTreatmentXmlLog
{
    /// <summary>
    /// vCong60263: Don nhat ky gui XML qua han theo so ngay luu khai o cau hinh.
    /// Xoa MEM (IS_DELETE = 1) theo quy tac soft delete cua he thong - KHONG DELETE vat ly.
    /// Thoi han lay tu cau hinh may chu nen may tram khong tu quyet dinh duoc.
    /// </summary>
    partial class HisTreatmentXmlLogDeleteExpired : BusinessBase
    {
        internal HisTreatmentXmlLogDeleteExpired()
            : base()
        {

        }

        internal HisTreatmentXmlLogDeleteExpired(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal long DeleteExpired()
        {
            long result = 0;
            try
            {
                //Vien khong bat ghi nhat ky: thoat ngay, khong truy van gi
                if (!HisTreatmentCFG.XML130_SAVE_SEND_LOG)
                {
                    return 0;
                }

                int keepDays = HisTreatmentCFG.XML130_SEND_LOG_KEEP_DAYS;
                Nullable<long> cutoff = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(
                    DateTime.Now.AddDays(-keepDays));
                if (!cutoff.HasValue)
                {
                    LogSystem.Warn("XML130_SEND_LOG: khong tinh duoc moc don nhat ky, bo qua. KeepDays: " + keepDays);
                    return 0;
                }

                int affected = DAOWorker.SqlDAO.ExecuteWithCount(
                    "UPDATE HIS_TREATMENT_XML_LOG SET IS_DELETE = 1 WHERE SEND_TIME < :param1 AND (IS_DELETE IS NULL OR IS_DELETE = 0)",
                    cutoff.Value);

                result = affected > 0 ? affected : 0;
                LogSystem.Info(string.Format(
                    "XML130_SEND_LOG: don nhat ky qua han xong. Giu lai {0} ngay, moc {1}, so dong danh dau xoa: {2}",
                    keepDays, cutoff.Value, result));
            }
            catch (Exception ex)
            {
                //Don nhat ky that bai KHONG duoc anh huong luong gui: chi ghi log, khong bao loi ra ngoai
                LogSystem.Error(ex);
                result = 0;
            }
            return result;
        }
    }
}
