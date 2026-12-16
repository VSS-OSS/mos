using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq
{
    public class HisTransReqViewFilterQuery : HisTransReqViewFilter
    {
        public HisTransReqViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_TRANS_REQ, bool>>> listVHisTransReqExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TRANS_REQ, bool>>>();

        

        internal HisTransReqSO Query()
        {
            HisTransReqSO search = new HisTransReqSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisTransReqExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisTransReqExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisTransReqExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisTransReqExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (!string.IsNullOrEmpty(this.TDL_TREATMENT_CODE))
                {
                    listVHisTransReqExpression.Add(o => o.TDL_TREATMENT_CODE == this.TDL_TREATMENT_CODE);
                }
                if (this.TREATMENT_ID.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TRANS_REQ_STT_ID.HasValue)
                {
                    listVHisTransReqExpression.Add(o => o.TRANS_REQ_STT_ID == this.TRANS_REQ_STT_ID.Value);
                }
                //TKT-63. Khong co cot nao luu tinh trang gach no: dich gia tri loc thanh dieu kien
                //tren cac cot san co. TRANSACTION_CODE la cot cua view, co nghia la yeu cau da co
                //bien lai tro toi.
                if (this.QR_SETTLE_OPTION.HasValue)
                {
                    if (this.QR_SETTLE_OPTION.Value == (short)HisTransReqCFG.QrSettleOption.CREDITED_UNSETTLED)
                    {
                        listVHisTransReqExpression.Add(o => o.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST
                            && o.BANK_TRANS_CODE != null
                            && o.TRANSACTION_CODE == null);
                    }
                    else if (this.QR_SETTLE_OPTION.Value == (short)HisTransReqCFG.QrSettleOption.SETTLED)
                    {
                        listVHisTransReqExpression.Add(o => o.TRANSACTION_CODE != null);
                    }
                    else if (this.QR_SETTLE_OPTION.Value == (short)HisTransReqCFG.QrSettleOption.REFUNDED)
                    {
                        listVHisTransReqExpression.Add(o => o.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL);
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisTransReqExpression.Add(o =>
                        o.BANK_JSON_DATA.ToLower().Contains(this.KEY_WORD)
                        || o.BANK_MESSAGE.ToLower().Contains(this.KEY_WORD)
                        || o.BANK_QUERY_RESPONSE.ToLower().Contains(this.KEY_WORD)
                        || o.BANK_TRANS_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.TDL_PATIENT_NAME.ToLower().Contains(this.KEY_WORD));
                }

                #region bo sung dieu kien loc mac dinh tranh cao tai he thong
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listVHisTransReqExpression))
                {
                    listVHisTransReqExpression.Add(o => o.ID == NEGATIVE_ID);
                }
                #endregion
                search.listVHisTransReqExpression.AddRange(listVHisTransReqExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisTransReqExpression.Clear();
                search.listVHisTransReqExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
