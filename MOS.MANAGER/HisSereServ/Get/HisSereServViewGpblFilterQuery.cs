using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServ
{
    /// <summary>
    /// Dich dieu kien loc cua man hinh danh sach Giai phau benh sang bieu thuc LINQ
    /// tren view V_HIS_SERE_SERV_GPBL.
    /// </summary>
    public class HisSereServViewGpblFilterQuery : HisSereServViewGpblFilter
    {
        public HisSereServViewGpblFilterQuery()
            : base()
        {
        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_SERV_GPBL, bool>>> listVHisSereServGpblExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SERE_SERV_GPBL, bool>>>();

        internal HisSereServSO Query()
        {
            HisSereServSO search = new HisSereServSO();
            try
            {
                #region Abstract Base

                if (this.ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.IDs.Contains(o.ID));
                }

                #endregion

                #region Loai dich vu / loai y lenh

                if (this.TDL_SERVICE_TYPE_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_SERVICE_TYPE_ID == this.TDL_SERVICE_TYPE_ID.Value);
                }
                if (this.TDL_SERVICE_TYPE_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.TDL_SERVICE_TYPE_IDs.Contains(o.TDL_SERVICE_TYPE_ID));
                }
                if (this.SERVICE_REQ_TYPE_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.SERVICE_REQ_TYPE_ID == this.SERVICE_REQ_TYPE_ID.Value);
                }
                if (this.SERVICE_REQ_TYPE_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.SERVICE_REQ_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID));
                }

                #endregion

                #region Trang thai

                if (this.SERVICE_REQ_STT_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.SERVICE_REQ_STT_ID == this.SERVICE_REQ_STT_ID.Value);
                }
                if (this.SERVICE_REQ_STT_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.SERVICE_REQ_STT_IDs.Contains(o.SERVICE_REQ_STT_ID));
                }
                if (this.HAS_EXECUTE.HasValue && this.HAS_EXECUTE.Value)
                {
                    listVHisSereServGpblExpression.Add(o => !o.IS_NO_EXECUTE.HasValue || o.IS_NO_EXECUTE.Value != MOS.UTILITY.Constant.IS_TRUE);
                }
                if (this.HAS_EXECUTE.HasValue && !this.HAS_EXECUTE.Value)
                {
                    listVHisSereServGpblExpression.Add(o => o.IS_NO_EXECUTE.HasValue && o.IS_NO_EXECUTE.Value == MOS.UTILITY.Constant.IS_TRUE);
                }

                #endregion

                #region Thoi gian

                if (this.INTRUCTION_TIME_FROM.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_INTRUCTION_TIME >= this.INTRUCTION_TIME_FROM.Value);
                }
                if (this.INTRUCTION_TIME_TO.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_INTRUCTION_TIME <= this.INTRUCTION_TIME_TO.Value);
                }

                // Loc theo dung mot NGAY: YYYYMMDD -> [YYYYMMDD000000, YYYYMMDD235959]
                if (this.INTRUCTION_DATE__EQUAL.HasValue)
                {
                    long dateFrom = this.INTRUCTION_DATE__EQUAL.Value * 1000000L;
                    long dateTo = dateFrom + 235959L;
                    listVHisSereServGpblExpression.Add(o => o.TDL_INTRUCTION_TIME >= dateFrom && o.TDL_INTRUCTION_TIME <= dateTo);
                }

                // Loc theo dung mot THANG: YYYYMM -> [YYYYMM01000000, YYYYMM31235959]
                if (this.INTRUCTION_MONTH__EQUAL.HasValue)
                {
                    long monthFrom = this.INTRUCTION_MONTH__EQUAL.Value * 100000000L + 1000000L;
                    long monthTo = this.INTRUCTION_MONTH__EQUAL.Value * 100000000L + 31235959L;
                    listVHisSereServGpblExpression.Add(o => o.TDL_INTRUCTION_TIME >= monthFrom && o.TDL_INTRUCTION_TIME <= monthTo);
                }

                // LUU Y KIEU DU LIEU: cot BEGIN_TIME tren view co kieu decimal?
                // chu KHONG phai long?, vi trong cau tao view no di qua ham NVL()
                // nen Oracle suy ra kieu NUMBER khong ro do dai.
                // Phai ep tham so sang decimal, neu khong se loi bien dich.
                if (this.BEGIN_TIME_FROM.HasValue)
                {
                    decimal beginFrom = (decimal)this.BEGIN_TIME_FROM.Value;
                    listVHisSereServGpblExpression.Add(o => o.BEGIN_TIME.HasValue && o.BEGIN_TIME >= beginFrom);
                }
                if (this.BEGIN_TIME_TO.HasValue)
                {
                    decimal beginTo = (decimal)this.BEGIN_TIME_TO.Value;
                    listVHisSereServGpblExpression.Add(o => o.BEGIN_TIME.HasValue && o.BEGIN_TIME <= beginTo);
                }
                if (this.END_TIME_FROM.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.END_TIME.HasValue && o.END_TIME >= this.END_TIME_FROM.Value);
                }
                if (this.END_TIME_TO.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.END_TIME.HasValue && o.END_TIME <= this.END_TIME_TO.Value);
                }

                #endregion

                #region Khoa / Phong

                if (this.TDL_REQUEST_DEPARTMENT_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_REQUEST_DEPARTMENT_ID == this.TDL_REQUEST_DEPARTMENT_ID.Value);
                }
                if (this.TDL_REQUEST_DEPARTMENT_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.TDL_REQUEST_DEPARTMENT_IDs.Contains(o.TDL_REQUEST_DEPARTMENT_ID));
                }
                if (this.TDL_REQUEST_ROOM_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_REQUEST_ROOM_ID == this.TDL_REQUEST_ROOM_ID.Value);
                }
                if (this.TDL_REQUEST_ROOM_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.TDL_REQUEST_ROOM_IDs.Contains(o.TDL_REQUEST_ROOM_ID));
                }
                if (this.TDL_EXECUTE_ROOM_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_EXECUTE_ROOM_ID == this.TDL_EXECUTE_ROOM_ID.Value);
                }
                if (this.TDL_EXECUTE_ROOM_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.TDL_EXECUTE_ROOM_IDs.Contains(o.TDL_EXECUTE_ROOM_ID));
                }
                if (this.TDL_EXECUTE_DEPARTMENT_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_EXECUTE_DEPARTMENT_ID == this.TDL_EXECUTE_DEPARTMENT_ID.Value);
                }
                if (this.TDL_EXECUTE_DEPARTMENT_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.TDL_EXECUTE_DEPARTMENT_IDs.Contains(o.TDL_EXECUTE_DEPARTMENT_ID));
                }

                #endregion

                #region Doi tuong thanh toan

                if (this.PATIENT_TYPE_ID.HasValue)
                {
                    listVHisSereServGpblExpression.Add(o => o.PATIENT_TYPE_ID == this.PATIENT_TYPE_ID.Value);
                }
                // PATIENT_TYPE_ID tren view la long (KHONG nullable) vi cot goc
                // HIS_SERE_SERV.PATIENT_TYPE_ID la NOT NULL.
                if (this.PATIENT_TYPE_IDs != null)
                {
                    listVHisSereServGpblExpression.Add(o => this.PATIENT_TYPE_IDs.Contains(o.PATIENT_TYPE_ID));
                }

                #endregion

                #region Tim kiem

                if (!String.IsNullOrEmpty(this.SERVICE_REQ_CODE__EXACT))
                {
                    listVHisSereServGpblExpression.Add(o => o.SERVICE_REQ_CODE != null && o.SERVICE_REQ_CODE.Equals(this.SERVICE_REQ_CODE__EXACT));
                }
                if (!String.IsNullOrEmpty(this.TDL_PATIENT_CODE__EXACT))
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_PATIENT_CODE != null && o.TDL_PATIENT_CODE.Equals(this.TDL_PATIENT_CODE__EXACT));
                }
                if (!String.IsNullOrEmpty(this.TDL_TREATMENT_CODE__EXACT))
                {
                    listVHisSereServGpblExpression.Add(o => o.TDL_TREATMENT_CODE != null && o.TDL_TREATMENT_CODE.Equals(this.TDL_TREATMENT_CODE__EXACT));
                }
                if (!String.IsNullOrEmpty(this.GPBL_STORE_CODE__EXACT))
                {
                    listVHisSereServGpblExpression.Add(o => o.GPBL_STORE_CODE != null && o.GPBL_STORE_CODE.Equals(this.GPBL_STORE_CODE__EXACT));
                }
                if (this.HAS_GPBL_STORE_CODE.HasValue && this.HAS_GPBL_STORE_CODE.Value)
                {
                    listVHisSereServGpblExpression.Add(o => o.GPBL_STORE_CODE != null && o.GPBL_STORE_CODE != "");
                }
                if (this.HAS_GPBL_STORE_CODE.HasValue && !this.HAS_GPBL_STORE_CODE.Value)
                {
                    listVHisSereServGpblExpression.Add(o => o.GPBL_STORE_CODE == null || o.GPBL_STORE_CODE == "");
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisSereServGpblExpression.Add(o =>
                        (o.SERVICE_REQ_CODE != null && o.SERVICE_REQ_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.TDL_TREATMENT_CODE != null && o.TDL_TREATMENT_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.TDL_PATIENT_CODE != null && o.TDL_PATIENT_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.TDL_PATIENT_NAME != null && o.TDL_PATIENT_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.TDL_SERVICE_CODE != null && o.TDL_SERVICE_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.TDL_SERVICE_NAME != null && o.TDL_SERVICE_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.GPBL_STORE_CODE != null && o.GPBL_STORE_CODE.ToLower().Contains(this.KEY_WORD))
                        );
                }

                #endregion

                #region Bo sung dieu kien loc mac dinh tranh cao tai he thong

                // CANH BAO QUAN TRONG:
                // ExpressionPropertySuffixChecker chi coi la "co dieu kien loc hop le" khi
                // trong danh sach bieu thuc co it nhat MOT thuoc tinh ket thuc bang mot trong
                // cac hau to: ID, IDs, _EXACT, _CODE, _TIME, _DATE, _MONTH.
                // Neu KHONG thoa, no tu them dieu kien o.ID == NEGATIVE_ID => API TRA VE RONG
                // ma khong bao loi gi. Xem MOS.DAO\Base\ExpressionPropertySuffixChecker.cs
                //
                // Man hinh nay LUON truyen TDL_SERVICE_TYPE_ID (hau to "ID") de chot pham vi
                // Giai phau benh, nen luon thoa dieu kien tren.
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listVHisSereServGpblExpression))
                {
                    listVHisSereServGpblExpression.Add(o => o.ID == NEGATIVE_ID);
                }

                #endregion

                search.listVHisSereServGpblExpression.AddRange(listVHisSereServGpblExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisSereServGpblExpression.Clear();
                search.listVHisSereServGpblExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
