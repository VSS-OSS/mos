using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProfile
{
    public class HisKskProfileViewFilterQuery : HisKskProfileViewFilter
    {
        public HisKskProfileViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_PROFILE, bool>>> listVHisKskProfileExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_PROFILE, bool>>>();

        

        internal HisKskProfileSO Query()
        {
            HisKskProfileSO search = new HisKskProfileSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisKskProfileExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisKskProfileExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisKskProfileExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisKskProfileExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisKskProfileExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisKskProfileExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisKskProfileExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisKskProfileExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisKskProfileExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisKskProfileExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                // Loc chinh xac theo ma dieu tri
                if (!string.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT))
                {
                    string treatmentCode = this.TREATMENT_CODE__EXACT.Trim();
                    listVHisKskProfileExpression.Add(o => o.TDL_TREATMENT_CODE == treatmentCode);
                }

                // Loc chinh xac theo ma benh nhan
                if (!string.IsNullOrWhiteSpace(this.PATIENT_CODE__EXACT))
                {
                    string patientCode = this.PATIENT_CODE__EXACT.Trim();
                    listVHisKskProfileExpression.Add(o => o.TDL_PATIENT_CODE == patientCode);
                }

                // Loc theo loai KSK (cot view la long)
                if (this.KSK_TYPE_ID.HasValue)
                {
                    long kskTypeId = this.KSK_TYPE_ID.Value;
                    listVHisKskProfileExpression.Add(o => o.KSK_TYPE_ID == kskTypeId);
                }

                // Loc theo khoang ngay ket luan
                if (this.CONCLUSION_TIME_FROM.HasValue)
                {
                    long from = this.CONCLUSION_TIME_FROM.Value;
                    listVHisKskProfileExpression.Add(o => o.CONCLUSION_TIME >= from);
                }
                if (this.CONCLUSION_TIME_TO.HasValue)
                {
                    long to = this.CONCLUSION_TIME_TO.Value;
                    listVHisKskProfileExpression.Add(o => o.CONCLUSION_TIME <= to);
                }

                // Loc theo trang thai day (cot view SYNC_RESULT_TYPE la Nullable<decimal>)
                if (this.SYNC_RESULT_TYPE.HasValue)
                {
                    decimal syncType = this.SYNC_RESULT_TYPE.Value;
                    listVHisKskProfileExpression.Add(o => o.SYNC_RESULT_TYPE == syncType);
                }

                // Loc theo khoang ngay vao vien
                if (this.IN_TIME_FROM.HasValue)
                {
                    long from = this.IN_TIME_FROM.Value;
                    listVHisKskProfileExpression.Add(o => o.IN_TIME >= from);
                }
                if (this.IN_TIME_TO.HasValue)
                {
                    long to = this.IN_TIME_TO.Value;
                    listVHisKskProfileExpression.Add(o => o.IN_TIME <= to);
                }

                // Loc theo khoang ngay ra vien
                if (this.OUT_TIME_FROM.HasValue)
                {
                    long from = this.OUT_TIME_FROM.Value;
                    listVHisKskProfileExpression.Add(o => o.OUT_TIME >= from);
                }
                if (this.OUT_TIME_TO.HasValue)
                {
                    long to = this.OUT_TIME_TO.Value;
                    listVHisKskProfileExpression.Add(o => o.OUT_TIME <= to);
                }

                // Loc theo khoang ngay khoa vien phi
                if (this.FEE_LOCK_TIME_FROM.HasValue)
                {
                    long from = this.FEE_LOCK_TIME_FROM.Value;
                    listVHisKskProfileExpression.Add(o => o.FEE_LOCK_TIME >= from);
                }
                if (this.FEE_LOCK_TIME_TO.HasValue)
                {
                    long to = this.FEE_LOCK_TIME_TO.Value;
                    listVHisKskProfileExpression.Add(o => o.FEE_LOCK_TIME <= to);
                }

                // Tu khoa: ma BN / ten BN / ma dieu tri / ma y lenh
                if (!string.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    string kw = this.KEY_WORD.Trim().ToLower();
                    listVHisKskProfileExpression.Add(o =>
                        (o.TDL_PATIENT_CODE != null && o.TDL_PATIENT_CODE.ToLower().Contains(kw))
                        || (o.TDL_PATIENT_NAME != null && o.TDL_PATIENT_NAME.ToLower().Contains(kw))
                        || (o.TDL_TREATMENT_CODE != null && o.TDL_TREATMENT_CODE.ToLower().Contains(kw))
                        || (o.SERVICE_REQ_CODE != null && o.SERVICE_REQ_CODE.ToLower().Contains(kw)));
                }

                search.listVHisKskProfileExpression.AddRange(listVHisKskProfileExpression);
                // Mac dinh sap xep theo ngay ket luan moi nhat khi FE khong truyen
                search.OrderField = string.IsNullOrWhiteSpace(ORDER_FIELD) ? "CONCLUSION_TIME" : ORDER_FIELD;
                search.OrderDirection = string.IsNullOrWhiteSpace(ORDER_DIRECTION) ? "DESC" : ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisKskProfileExpression.Clear();
                search.listVHisKskProfileExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
