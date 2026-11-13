using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRoom
{
    public class HisRoomCounterLView3FilterQuery : HisRoomCounterLView3Filter
    {
        public HisRoomCounterLView3FilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<L_HIS_ROOM_COUNTER_3, bool>>> listLHisRoomCounter3Expression = new List<System.Linq.Expressions.Expression<Func<L_HIS_ROOM_COUNTER_3, bool>>>();

        internal HisRoomSO Query()
        {
            HisRoomSO search = new HisRoomSO();
            try
            {
                if (this.ID.HasValue)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    search.listLHisRoomCounter3Expression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.BRANCH_ID.HasValue)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.BRANCH_ID == this.BRANCH_ID.Value);
                }
                if (this.IS_EXAM.HasValue && this.IS_EXAM.Value)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.IS_EXAM.HasValue && o.IS_EXAM == Constant.IS_TRUE);
                }
                if (this.IS_EXAM.HasValue && !this.IS_EXAM.Value)
                {
                    search.listLHisRoomCounter3Expression.Add(o => !o.IS_EXAM.HasValue && o.IS_EXAM != Constant.IS_TRUE);
                }
                if (this.DEPARTMENT_ID.HasValue)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value);
                }
                if (this.DEPARTMENT_IDs != null)
                {
                    search.listLHisRoomCounter3Expression.Add(o => this.DEPARTMENT_IDs.Contains(o.DEPARTMENT_ID));
                }
                if (this.AREA_ID.HasValue)
                {
                    //Ko khai bao khu vuc thi duoc hieu la dung chung cho tat ca cac khu vuc
                    search.listLHisRoomCounter3Expression.Add(o => !o.AREA_ID.HasValue || o.AREA_ID == this.AREA_ID.Value);
                }
                if (this.IS_PAUSE_ENCLITIC.HasValue && this.IS_PAUSE_ENCLITIC.Value)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.IS_PAUSE_ENCLITIC == Constant.IS_TRUE);
                }
                if (this.IS_PAUSE_ENCLITIC.HasValue && !this.IS_PAUSE_ENCLITIC.Value)
                {
                    search.listLHisRoomCounter3Expression.Add(o => !o.IS_PAUSE_ENCLITIC.HasValue || o.IS_PAUSE_ENCLITIC != Constant.IS_TRUE);
                }
                if (this.ID__NOT_EQUAL.HasValue)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.ID != this.ID__NOT_EQUAL.Value);
                }
                if (this.ROOM_IDs != null)
                {
                    search.listLHisRoomCounter3Expression.Add(o => this.ROOM_IDs.Contains(o.ROOM_ID));
                }
                if (this.IS_USE_KIOSK.HasValue)
                {
                    search.listLHisRoomCounter3Expression.Add(o => o.IS_USE_KIOSK.HasValue && o.IS_USE_KIOSK == Constant.IS_TRUE);
                }

                search.listLHisRoomCounter3Expression.AddRange(listLHisRoomCounter3Expression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listLHisRoomCounter3Expression.Clear();
                search.listLHisRoomCounter3Expression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
