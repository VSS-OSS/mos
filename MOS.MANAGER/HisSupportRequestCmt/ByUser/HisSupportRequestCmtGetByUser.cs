using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSupportRequest;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    /// <summary>
    /// Lay danh sach trao doi cua 1 yeu cau theo thu tu thoi gian tang dan (api/HisSupportRequestCmt/GetView)
    /// </summary>
    class HisSupportRequestCmtGetByUser : BusinessBase
    {
        private const string ORDER_FIELD__CMT_TIME = "CMT_TIME";
        private const string ORDER_DIRECTION__ASC = "ASC";

        internal HisSupportRequestCmtGetByUser()
            : base()
        {
        }

        internal HisSupportRequestCmtGetByUser(CommonParam param)
            : base(param)
        {
        }

        internal List<HisSupportRequestCmtViewSDO> Run(HisSupportRequestCmtFilterQuery filter)
        {
            List<HisSupportRequestCmtViewSDO> result = null;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPORT_REQUEST request = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && this.CheckFilter(filter);
                valid = valid && HisSupportRequestCmtUtil.VerifyVisibleRequest(param, filter.SUPPORT_REQUEST_ID.Value, loginname, ref request);
                if (valid)
                {
                    //Chi lay trao doi cua dung yeu cau da kiem tra quyen xem
                    filter.SUPPORT_REQUEST_IDs = null;
                    filter.ORDER_FIELD = ORDER_FIELD__CMT_TIME;
                    filter.ORDER_DIRECTION = ORDER_DIRECTION__ASC;
                    List<HIS_SUPPORT_REQUEST_CMT> cmts = new HisSupportRequestCmtGet(param).Get(filter);

                    result = new List<HisSupportRequestCmtViewSDO>();
                    if (IsNotNullOrEmpty(cmts))
                    {
                        Mapper.CreateMap<HIS_SUPPORT_REQUEST_CMT, HisSupportRequestCmtViewSDO>();
                        result = Mapper.Map<List<HisSupportRequestCmtViewSDO>>(cmts.OrderBy(o => o.CMT_TIME).ThenBy(o => o.ID).ToList());
                        foreach (HisSupportRequestCmtViewSDO r in result)
                        {
                            r.IS_MINE = r.CMT_TYPE != HisSupportRequestUtil.CMT_TYPE__HE_THONG && HisSupportRequestUtil.IsOwner(r.CMT_LOGINNAME, loginname);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private bool CheckFilter(HisSupportRequestCmtFilterQuery filter)
        {
            if (filter == null || !filter.SUPPORT_REQUEST_ID.HasValue)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn("Thieu SUPPORT_REQUEST_ID khi lay danh sach trao doi");
                return false;
            }
            return true;
        }
    }
}
