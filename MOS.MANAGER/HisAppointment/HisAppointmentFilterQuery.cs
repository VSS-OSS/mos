using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAppointment
{
    public class HisAppointmentFilterQuery : HisAppointmentFilter
    {
        public HisAppointmentFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_APPOINTMENT, bool>>> listHisAppointmentExpression = new List<System.Linq.Expressions.Expression<Func<HIS_APPOINTMENT, bool>>>();



        internal HisAppointmentSO Query()
        {
            HisAppointmentSO search = new HisAppointmentSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listHisAppointmentExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisAppointmentExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisAppointmentExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisAppointmentExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.APPOINTMENT_DATE__FROM.HasValue)
                {
                    listHisAppointmentExpression.Add(a => a.APPOINTMENT_DATE >= this.APPOINTMENT_DATE__FROM);
                }

                if (this.APPOINTMENT_DATE__TO.HasValue)
                {
                    listHisAppointmentExpression.Add(a => a.APPOINTMENT_DATE <= this.APPOINTMENT_DATE__TO);
                }

                if (!string.IsNullOrWhiteSpace(this.APPOINTMENT_CODE))
                {
                    listHisAppointmentExpression.Add(a => a.APPOINTMENT_CODE == this.APPOINTMENT_CODE);
                }

                if (!string.IsNullOrWhiteSpace(this.PHONE___EXACT))
                {
                    listHisAppointmentExpression.Add(a => a.PHONE == this.PHONE___EXACT);
                }

                if (this.STATUS.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.STATUS == this.STATUS.Value);
                }

                if (this.REGISTER_SOURCE.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.REGISTER_SOURCE == this.REGISTER_SOURCE.Value);
                }

                if (!string.IsNullOrWhiteSpace(this.CCCD_NUMBER__EXACT))
                {
                    listHisAppointmentExpression.Add(o => o.CCCD_NUMBER == this.CCCD_NUMBER__EXACT);
                }

                if (this.EXAM_ROOM_ID.HasValue)
                {
                    listHisAppointmentExpression.Add(o => o.EXAM_ROOM_ID == this.EXAM_ROOM_ID.Value);
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisAppointmentExpression.Add(o => o.APPOINTMENT_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.PHONE.ToLower().Contains(this.KEY_WORD) ||
                        o.VIR_PATIENT_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.SYMPTOM.ToLower().Contains(this.KEY_WORD) ||
                        o.CCCD_NUMBER.ToLower().Contains(this.KEY_WORD));
                }
                search.listHisAppointmentExpression.AddRange(listHisAppointmentExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisAppointmentExpression.Clear();
                search.listHisAppointmentExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
