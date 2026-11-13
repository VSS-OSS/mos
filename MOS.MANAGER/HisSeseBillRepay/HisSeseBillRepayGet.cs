using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSeseBillRepay
{
    partial class HisSeseBillRepayGet : BusinessBase
    {
        internal HisSeseBillRepayGet()
            : base()
        {

        }

        internal HisSeseBillRepayGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SESE_BILL_REPAY> Get(HisSeseBillRepayFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSeseBillRepayDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SESE_BILL_REPAY GetById(long id)
        {
            try
            {
                return GetById(id, new HisSeseBillRepayFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SESE_BILL_REPAY GetById(long id, HisSeseBillRepayFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSeseBillRepayDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetBySereServBillIds(List<long> sereServBillIds)
        {
            try
            {
                if (IsNotNullOrEmpty(sereServBillIds))
                {
                    HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                    filter.SERE_SERV_BILL_IDs = sereServBillIds;
                    return this.Get(filter);
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetNoCancelBySereServBillIds(List<long> sereServBillIds)
        {
            try
            {
                if (IsNotNullOrEmpty(sereServBillIds))
                {
                    HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                    filter.SERE_SERV_BILL_IDs = sereServBillIds;
                    filter.IS_CANCEL = false;
                    return this.Get(filter);
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetNoCancelBySereServBillId(long sereServBillId)
        {
            try
            {
                HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                filter.SERE_SERV_BILL_ID = sereServBillId;
                filter.IS_CANCEL = false;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay cac dong hoan ung chua huy theo dich vu (TDL_SERE_SERV_ID)
        /// </summary>
        internal List<HIS_SESE_BILL_REPAY> GetNoCancelBySereServIds(List<long> sereServIds)
        {
            try
            {
                if (IsNotNullOrEmpty(sereServIds))
                {
                    HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                    filter.TDL_SERE_SERV_IDs = sereServIds;
                    filter.IS_CANCEL = false;
                    return this.Get(filter);
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetByRepayId(long repayId)
        {
            try
            {
                HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                filter.REPAY_ID = repayId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetByRepayIds(List<long> repayIds)
        {
            try
            {
                if (IsNotNullOrEmpty(repayIds))
                {
                    HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                    filter.REPAY_IDs = repayIds;
                    return this.Get(filter);
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay tat ca cac dong hoan ung (ca da huy) cua giao dich thanh toan
        /// </summary>
        internal List<HIS_SESE_BILL_REPAY> GetByBillId(long billId)
        {
            try
            {
                HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                filter.TDL_BILL_ID = billId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay cac dong hoan ung chua huy cua giao dich thanh toan
        /// </summary>
        internal List<HIS_SESE_BILL_REPAY> GetNoCancelByBillId(long billId)
        {
            try
            {
                HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                filter.TDL_BILL_ID = billId;
                filter.IS_CANCEL = false;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetNoCancelByBillIds(List<long> billIds)
        {
            try
            {
                if (IsNotNullOrEmpty(billIds))
                {
                    HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                    filter.TDL_BILL_IDs = billIds;
                    filter.IS_CANCEL = false;
                    return this.Get(filter);
                }
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_SESE_BILL_REPAY> GetNoCancelByTreatmentId(long treatmentId)
        {
            try
            {
                HisSeseBillRepayFilterQuery filter = new HisSeseBillRepayFilterQuery();
                filter.TDL_TREATMENT_ID = treatmentId;
                filter.IS_CANCEL = false;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
