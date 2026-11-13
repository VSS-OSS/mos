using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using MOS.OhsManager;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisStoreService
{
    class HisStoreServiceCheck: BusinessBase
    {
        internal HisStoreServiceCheck()
            : base()
        {

        }

        internal HisStoreServiceCheck(Inventec.Core.CommonParam paramCheck)
            : base(paramCheck) 
        {

        }

        internal bool VerifyRequireField(string serviceCode)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(serviceCode)) throw new ArgumentNullException("serviceCode");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyRequireFieldReportReview(ReportReviewInputSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNullOrEmpty(data.ServiceCode)) throw new ArgumentNullException("data.ServiceCode");
                if (!IsGreaterThanZero(data.Rating)) throw new ArgumentNullException("data.Rating");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifyRequireFieldReportComment(ReportCommentInputSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNullOrEmpty(data.ServiceCode)) throw new ArgumentNullException("data.ServiceCode");
                if (!IsNotNullOrEmpty(data.Content)) throw new ArgumentNullException("data.Content");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        internal bool VerifyRequireFieldReportCommentLike(ReportCommentLikeInputSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNullOrEmpty(data.CommentId)) throw new ArgumentNullException("data.CommentId");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        // Kiểm tra bắt buộc cấu hình các key sau ở web.config. Nếu 1 trong 4 không có giá trị thì chặn và báo lỗi “Thiếu thông tin cấu hinh kết nối chợ nguồn mở"
        internal bool IsValidConfigOhs()
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrEmpty(SystemConfigs.CFG__BASE_URL) || string.IsNullOrEmpty(SystemConfigs.CFG__CERTIFCATE_PASS) ||
                    string.IsNullOrEmpty(SystemConfigs.CFG__CERTIFCATE_PATH) || string.IsNullOrEmpty(SystemConfigs.CFG__CLIENT_CODE))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.ThieuThongTinCauHinhKetNoiChoNguonMo);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
