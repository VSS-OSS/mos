using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisBedLog.UpdateShareCount
{
    class HisBedLogUpdateShareCountCheck: BusinessBase
    {
        internal HisBedLogUpdateShareCountCheck()
            : base()
        {
        }

        internal HisBedLogUpdateShareCountCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsValidCheck(UpdateShareCountSDO data, ref List<HIS_BED_LOG> bedLogs)
        {
            bool valid = true;
            try
            {
                if (data != null && IsNotNullOrEmpty(data.BedLogIds))
                {
                    bedLogs = new HisBedLogGet().GetByIds(data.BedLogIds);
                    if (!IsNotNullOrEmpty(bedLogs))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("Không tồn tại lịch sử giường ứng với danh sách truyền vào BedLogIds: " + string.Join(",", data.BedLogIds));
                        return false;
                    }
                    else
                    {
                        if (data.BedLogIds.Count() != bedLogs.Count())
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                            LogSystem.Warn("Số lượng HIS_BED_LOG lấy từ BedLogIds bedLogs: " + string.Join(",", bedLogs)  + "đang khác với số lượng BedLogIds: " + string.Join(",", data.BedLogIds));
                            return false;
                        }
                        if (data.ShareCount.HasValue && data.ShareCount.Value < bedLogs.Count())
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBedLog_SoLuongNamGhepKhongHopLe);
                            LogSystem.Warn("Số lượng nằm ghép ShareCount: " + data.ShareCount + "phải lớn hơn hoặc bằng số lượng lịch sử giường HIS_BED_LOG lấy từ BedLogIds: " + string.Join(",", data.BedLogIds));
                            return false;
                        }
                    }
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
