using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisRoom;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceptionRoom
{
    class HisReceptionRoomCreate : BusinessBase
    {
        internal HisReceptionRoomCreate()
            : base()
        {

        }

        internal HisReceptionRoomCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HisReceptionRoomSDO data)
        {
            bool result = false;
            try
            {
                if (data != null)
                {
                    if (new HisRoomCreate(param).Create(data.HisRoom))
                    {
                        data.HisReceptionRoom.ROOM_ID = data.HisRoom.ID;
                        result = this.Create(data.HisReceptionRoom);
                        if (!result)
                        {
                            if (!new HisRoomTruncate(param).Truncate(data.HisRoom))
                            {
                                LogSystem.Warn("Rollback du lieu his_room that bai. Can kiem tra lai. " + LogUtil.TraceData(LogUtil.GetMemberName(() => data.HisRoom), data.HisRoom));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool Create(HIS_RECEPTION_ROOM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisReceptionRoomCheck checker = new HisReceptionRoomCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    //Chuan hoa ma dai so: bo khoang trang dau cuoi, de trong thi luu null
                    data.NUM_ORDER_RANGE_CODE = !String.IsNullOrWhiteSpace(data.NUM_ORDER_RANGE_CODE) ? data.NUM_ORDER_RANGE_CODE.Trim() : null;
                }
                valid = valid && checker.ExistsCode(data.RECEPTION_ROOM_CODE, null);
                valid = valid && checker.IsValidNumOrderFrom(data);
                if (valid)
                {
                    result = DAOWorker.HisReceptionRoomDAO.Create(data);
                    if (result)
                    {
                        //Cac phong tiep don cung ma dai so dung chung so bat dau
                        new HisReceptionRoomUpdate().SyncNumOrderFrom(data);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
