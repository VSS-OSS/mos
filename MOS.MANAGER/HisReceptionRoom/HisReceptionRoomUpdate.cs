using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisRoom;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisReceptionRoom
{
    class HisReceptionRoomUpdate : BusinessBase
    {
        internal HisReceptionRoomUpdate()
            : base()
        {

        }

        internal HisReceptionRoomUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HisReceptionRoomSDO data)
        {
            bool result = false;
            try
            {
                if (data != null)
                {
                    Mapper.CreateMap<HIS_ROOM, HIS_ROOM>();
                    //backup du lieu de phuc vu rollback
                    HIS_ROOM originalHisRoomDTO = Mapper.Map<HIS_ROOM>(data.HisRoom);

                    if (new HisRoomUpdate(param).Update(data.HisRoom))
                    {
                        data.HisReceptionRoom.ROOM_ID = data.HisRoom.ID;
                        result = this.Update(data.HisReceptionRoom);
                        if (!result)
                        {
                            if (!new HisRoomUpdate(param).Update(originalHisRoomDTO))
                            {
                                LogSystem.Warn("Rollback du lieu his_room that bai. Can kiem tra lai. " + LogUtil.TraceData(LogUtil.GetMemberName(() => originalHisRoomDTO), originalHisRoomDTO));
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

        private bool Update(HIS_RECEPTION_ROOM data)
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
                valid = valid && IsGreaterThanZero(data.ID);
                valid = valid && checker.IsUnLock(data.ID);
                valid = valid && checker.ExistsCode(data.RECEPTION_ROOM_CODE, data.ID);
                valid = valid && checker.IsValidNumOrderFrom(data);
                if (valid)
                {
                    result = DAOWorker.HisReceptionRoomDAO.Update(data);
                    if (result)
                    {
                        //Cac phong tiep don cung ma dai so dung chung so bat dau
                        this.SyncNumOrderFrom(data);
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

        /// <summary>
        /// Cac phong tiep don cung ma dai so dung chung mot dai so thu tu tiep don nen dung chung so bat dau:
        /// cap nhat NUM_ORDER_FROM cua cac phong tiep don khac cung ma dai so theo gia tri vua luu.
        /// Loi chi ghi log, khong lam that bai nghiep vu luu phong tiep don
        /// </summary>
        internal void SyncNumOrderFrom(HIS_RECEPTION_ROOM data)
        {
            try
            {
                //Ma dai so de trong thi phong dung dai so rieng, khong can dong bo
                if (data == null || String.IsNullOrWhiteSpace(data.NUM_ORDER_RANGE_CODE))
                {
                    return;
                }

                string rangeCode = data.NUM_ORDER_RANGE_CODE.Trim();
                List<HIS_RECEPTION_ROOM> receptionRooms = new HisReceptionRoomGet().Get(new HisReceptionRoomFilterQuery());
                List<HIS_RECEPTION_ROOM> toUpdates = receptionRooms != null ? receptionRooms.Where(o => o.ID != data.ID
                    && !String.IsNullOrWhiteSpace(o.NUM_ORDER_RANGE_CODE)
                    && o.NUM_ORDER_RANGE_CODE.Trim() == rangeCode
                    && o.NUM_ORDER_FROM != data.NUM_ORDER_FROM).ToList() : null;

                if (IsNotNullOrEmpty(toUpdates))
                {
                    toUpdates.ForEach(o => o.NUM_ORDER_FROM = data.NUM_ORDER_FROM);
                    if (!DAOWorker.HisReceptionRoomDAO.UpdateList(toUpdates))
                    {
                        LogSystem.Warn("Dong bo so bat dau cho cac phong tiep don cung ma dai so " + rangeCode + " that bai. Can kiem tra lai." + LogUtil.TraceData("HisReceptionRooms", toUpdates));
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn("Dong bo so bat dau cho cac phong tiep don cung ma dai so that bai.", ex);
            }
        }
    }
}
