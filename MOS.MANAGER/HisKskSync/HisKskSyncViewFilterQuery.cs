using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSync
{
    public class HisKskSyncViewFilterQuery : HisKskSyncViewFilter
    {
        public HisKskSyncViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_SYNC, bool>>> listVHisKskSyncExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_KSK_SYNC, bool>>>();

        internal HisKskSyncSO Query()
        {
            HisKskSyncSO search = new HisKskSyncSO();
            try
            {
                // Loc chinh xac theo ma dieu tri
                if (!string.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT))
                {
                    string treatmentCode = this.TREATMENT_CODE__EXACT.Trim();
                    listVHisKskSyncExpression.Add(o => o.TDL_TREATMENT_CODE == treatmentCode);
                }

                // Loc theo DANH SACH ma dieu tri (nut "NK dieu kien loc" cua man Dong bo KSK).
                //
                // Dat TRUOC dieu kien mot ma: hai truong nay khong dung chung mot luc, nhung neu
                // ben goi lo truyen ca hai thi giao cua chung van dung nghia "vua thuoc danh sach
                // vua dung ma do", khong tra ve du lieu sai.
                //
                // Chuan hoa truoc khi dung: bo ma rong va ma trung, vi menh de IN cua Oracle chi
                // nhan toi da 1000 phan tu — de lot ma rac vao la phi cho.
                if (this.TREATMENT_CODES != null && this.TREATMENT_CODES.Count > 0)
                {
                    List<string> codes = new List<string>();
                    foreach (string code in this.TREATMENT_CODES)
                    {
                        if (string.IsNullOrWhiteSpace(code)) continue;
                        string c = code.Trim();
                        if (!codes.Contains(c)) codes.Add(c);
                    }

                    if (codes.Count > 0)
                        listVHisKskSyncExpression.Add(o => codes.Contains(o.TDL_TREATMENT_CODE));
                }

                // Loc chinh xac theo ma benh nhan
                if (!string.IsNullOrWhiteSpace(this.PATIENT_CODE__EXACT))
                {
                    string patientCode = this.PATIENT_CODE__EXACT.Trim();
                    listVHisKskSyncExpression.Add(o => o.TDL_PATIENT_CODE == patientCode);
                }

                // Loc theo loai KSK (cot view la long)
                if (this.KSK_TYPE_ID.HasValue)
                {
                    long kskTypeId = this.KSK_TYPE_ID.Value;
                    listVHisKskSyncExpression.Add(o => o.KSK_TYPE_ID == kskTypeId);
                }

                // Loc theo khoang ngay ket luan (cot view CONCLUSION_TIME la Nullable<decimal>)
                if (this.CONCLUSION_TIME_FROM.HasValue)
                {
                    long from = this.CONCLUSION_TIME_FROM.Value;
                    listVHisKskSyncExpression.Add(o => o.CONCLUSION_TIME >= from);
                }
                if (this.CONCLUSION_TIME_TO.HasValue)
                {
                    long to = this.CONCLUSION_TIME_TO.Value;
                    listVHisKskSyncExpression.Add(o => o.CONCLUSION_TIME <= to);
                }

                // Loc theo trang thai day (1=Chua dong bo, 2=Da dong bo, 3=That bai - thong nhat FE/BE)
                if (this.SYNC_RESULT_TYPE.HasValue)
                {
                    decimal syncType = this.SYNC_RESULT_TYPE.Value;
                    listVHisKskSyncExpression.Add(o => o.SYNC_RESULT_TYPE == syncType);
                }

                // Loc theo khoang ngay vao vien
                if (this.IN_TIME_FROM.HasValue)
                {
                    long from = this.IN_TIME_FROM.Value;
                    listVHisKskSyncExpression.Add(o => o.IN_TIME >= from);
                }
                if (this.IN_TIME_TO.HasValue)
                {
                    long to = this.IN_TIME_TO.Value;
                    listVHisKskSyncExpression.Add(o => o.IN_TIME <= to);
                }

                // Loc theo khoang ngay ra vien
                if (this.OUT_TIME_FROM.HasValue)
                {
                    long from = this.OUT_TIME_FROM.Value;
                    listVHisKskSyncExpression.Add(o => o.OUT_TIME >= from);
                }
                if (this.OUT_TIME_TO.HasValue)
                {
                    long to = this.OUT_TIME_TO.Value;
                    listVHisKskSyncExpression.Add(o => o.OUT_TIME <= to);
                }

                // Loc theo khoang ngay khoa vien phi
                if (this.FEE_LOCK_TIME_FROM.HasValue)
                {
                    long from = this.FEE_LOCK_TIME_FROM.Value;
                    listVHisKskSyncExpression.Add(o => o.FEE_LOCK_TIME >= from);
                }
                if (this.FEE_LOCK_TIME_TO.HasValue)
                {
                    long to = this.FEE_LOCK_TIME_TO.Value;
                    listVHisKskSyncExpression.Add(o => o.FEE_LOCK_TIME <= to);
                }

                // Tu khoa: ma BN / ten BN / ma dieu tri / ma y lenh
                if (!string.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    string kw = this.KEY_WORD.Trim().ToLower();
                    listVHisKskSyncExpression.Add(o =>
                        (o.TDL_PATIENT_CODE != null && o.TDL_PATIENT_CODE.ToLower().Contains(kw))
                        || (o.TDL_PATIENT_NAME != null && o.TDL_PATIENT_NAME.ToLower().Contains(kw))
                        || (o.TDL_TREATMENT_CODE != null && o.TDL_TREATMENT_CODE.ToLower().Contains(kw))
                        || (o.SERVICE_REQ_CODE != null && o.SERVICE_REQ_CODE.ToLower().Contains(kw)));
                }

                search.listVHisKskSyncExpression.AddRange(listVHisKskSyncExpression);
                // Mac dinh sap xep theo ngay ket luan moi nhat khi FE khong truyen
                // (cung dam bao DAO GetView ap dung phan trang Start/Limit)
                search.OrderField = string.IsNullOrWhiteSpace(ORDER_FIELD) ? "CONCLUSION_TIME" : ORDER_FIELD;
                search.OrderDirection = string.IsNullOrWhiteSpace(ORDER_DIRECTION) ? "DESC" : ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisKskSyncExpression.Clear();
                search.listVHisKskSyncExpression.Add(o => o.KSK_RECORD_ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
