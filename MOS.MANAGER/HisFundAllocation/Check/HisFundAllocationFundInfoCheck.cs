using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Ho so da co phan bo bao hiem bao lanh thi khong cho doi don vi cung chi tra, so the, han muc o cac man sua ho so
    /// (api/HisTreatment/UpdateFundInfo, UpdateCommonInfo, UpdateCommonInfoSdo)
    /// </summary>
    class HisFundAllocationFundInfoCheck : BusinessBase
    {
        internal HisFundAllocationFundInfoCheck()
            : base()
        {
        }

        internal HisFundAllocationFundInfoCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsAllowChange(HIS_TREATMENT raw, long? fundId, string fundNumber, decimal? fundBudget)
        {
            try
            {
                if (raw == null)
                {
                    return true;
                }
                bool changed = raw.FUND_ID != fundId
                    || (raw.FUND_NUMBER ?? "") != (fundNumber ?? "")
                    || raw.FUND_BUDGET != fundBudget;
                if (!changed)
                {
                    return true;
                }
                if (HisFundAllocationUtil.GetCurrent(raw.ID) != null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_HoSoDaCoPhanBoKhongDuocSuaThongTinQuy);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }
    }
}
