using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    /// <summary>
    /// Tra cuu danh sach yeu cau ho tro (api/HisSupportRequest/GetView).
    /// Pham vi du lieu do may chu quyet dinh: nguoi khong co quyen quan tri chi thay yeu cau do minh tao
    /// </summary>
    class HisSupportRequestGetViewByUser : BusinessBase
    {
        private const string ORDER_FIELD__REQUEST_TIME = "REQUEST_TIME";
        private const string ORDER_DIRECTION__DESC = "DESC";

        internal HisSupportRequestGetViewByUser()
            : base()
        {
        }

        internal HisSupportRequestGetViewByUser(CommonParam param)
            : base(param)
        {
        }

        internal HisSupportRequestViewResultSDO Run(HisSupportRequestViewFilterQuery filter)
        {
            HisSupportRequestViewResultSDO result = null;
            try
            {
                if (!HisSupportRequestUtil.CheckEnable(param))
                {
                    return null;
                }
                if (filter == null)
                {
                    filter = new HisSupportRequestViewFilterQuery();
                }
                if (filter.REQUEST_TIME_FROM.HasValue && filter.REQUEST_TIME_TO.HasValue && filter.REQUEST_TIME_FROM.Value > filter.REQUEST_TIME_TO.Value)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhoangThoiGianKhongHopLe);
                    return null;
                }

                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                bool isAdmin = HisSupportRequestUtil.IsAdmin(loginname);
                if (!isAdmin)
                {
                    if (String.IsNullOrWhiteSpace(loginname))
                    {
                        //Khong xac dinh duoc tai khoan thi khong tra du lieu, tranh bo mat dieu kien loc theo nguoi tao
                        LogSystem.Warn("Khong xac dinh duoc tai khoan dang nhap khi tra cuu HIS_SUPPORT_REQUEST");
                        result = new HisSupportRequestViewResultSDO();
                        result.Data = new List<HisSupportRequestViewSDO>();
                        result.IsAdmin = false;
                        return result;
                    }
                    //Bo qua dieu kien loc theo nguoi tao/tiep nhan/chi dinh, ep chi lay yeu cau do chinh minh tao
                    filter.REQUEST_LOGINNAME__EXACT = loginname;
                    filter.RECEIVE_LOGINNAME__EXACT = null;
                    filter.ASSIGNEE_LOGINNAME__EXACT = null;
                }

                if (!String.IsNullOrWhiteSpace(filter.KEY_WORD))
                {
                    filter.KEY_WORD = filter.KEY_WORD.Trim();
                    if (filter.KEY_WORD.Length > HisSupportRequestUtil.MAX_LENGTH__KEY_WORD)
                    {
                        filter.KEY_WORD = filter.KEY_WORD.Substring(0, HisSupportRequestUtil.MAX_LENGTH__KEY_WORD);
                    }
                }
                else
                {
                    filter.KEY_WORD = null;
                }

                //Sap xep theo thoi diem tao giam dan; phan trang (Start/Limit cua CommonParam) chi ap dung khi co ORDER_FIELD
                filter.ORDER_FIELD = ORDER_FIELD__REQUEST_TIME;
                filter.ORDER_DIRECTION = ORDER_DIRECTION__DESC;

                List<V_HIS_SUPPORT_REQUEST> views = new HisSupportRequestGet(param).GetView(filter);

                List<HisSupportRequestViewSDO> data = new List<HisSupportRequestViewSDO>();
                if (IsNotNullOrEmpty(views))
                {
                    Mapper.CreateMap<V_HIS_SUPPORT_REQUEST, HisSupportRequestViewSDO>();
                    data = Mapper.Map<List<HisSupportRequestViewSDO>>(views);
                    foreach (HisSupportRequestViewSDO d in data)
                    {
                        d.SUPPORT_REQUEST_STT_NAME = HisSupportRequestUtil.GetSttName(d.SUPPORT_REQUEST_STT);
                    }
                }

                result = new HisSupportRequestViewResultSDO();
                result.Data = data;
                result.IsAdmin = isAdmin;
                result.Count = (param.Start.HasValue && param.Limit.HasValue && param.Count.HasValue) ? param.Count.Value : data.Count;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
