using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisCaroAccountBook;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisUserAccountBook;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Token.ResourceSystem;

namespace MOS.MANAGER.HisServiceReq.AssignService.Deposit
{
    class PrepareProcessor : BusinessBase
    {
        internal PrepareProcessor(CommonParam param)
            : base(param)
        {
        }

        internal void Run(long requestRoomId, HIS_TREATMENT treatment, HIS_SERVICE_REQ parent, List<V_HIS_SERE_SERV> sereServs, List<V_HIS_SERVICE_REQ> serviceReqs, List<HIS_SERE_SERV> existedSereServs, ref long? cashierRoomId, ref long? accountBookId, ref List<V_HIS_SERE_SERV> forPaymentsSereServs, ref string theBranchCode, ref HIS_CARD hisCard)
        {
            try
            {
                if (!EpaymentCFG.IS_USING_EXECUTE_ROOM_PAYMENT)
                {
                    return;
                }
                List<V_HIS_SERE_SERV> list = (IsNotNullOrEmpty(sereServs) ? sereServs.Where(delegate(V_HIS_SERE_SERV o)
                {
                    int result;
                    if (o.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                    {
                        decimal? vIR_TOTAL_PATIENT_PRICE = o.VIR_TOTAL_PATIENT_PRICE;
                        result = (((vIR_TOTAL_PATIENT_PRICE.GetValueOrDefault() > 0m) & vIR_TOTAL_PATIENT_PRICE.HasValue) ? 1 : 0);
                    }
                    else
                    {
                        result = 0;
                    }
                    return (byte)result != 0;
                }).ToList() : null);
                List<HIS_SERE_SERV> list2 = (IsNotNullOrEmpty(existedSereServs) ? existedSereServs.Where(delegate(HIS_SERE_SERV o)
                {
                    int result;
                    if (o.TDL_SERVICE_TYPE_ID == 1 && o.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                    {
                        decimal? vIR_TOTAL_PATIENT_PRICE = o.VIR_TOTAL_PATIENT_PRICE;
                        if ((vIR_TOTAL_PATIENT_PRICE.GetValueOrDefault() > 0m) & vIR_TOTAL_PATIENT_PRICE.HasValue)
                        {
                            result = ((!IsNotNull(parent) || o.SERVICE_REQ_ID != parent.ID) ? 1 : 0);
                            goto IL_0081;
                        }
                    }
                    result = 0;
                    goto IL_0081;
                    IL_0081:
                    return (byte)result != 0;
                }).ToList() : null);
                if (IsNotNullOrEmpty(list2))
                {
                    List<V_HIS_SERE_SERV> unpaidBySereServ = GetUnpaidBySereServ(list2);
                    if (IsNotNullOrEmpty(unpaidBySereServ))
                    {
                        if (!IsNotNullOrEmpty(list))
                        {
                            list = new List<V_HIS_SERE_SERV>();
                        }
                        list.AddRange(unpaidBySereServ);
                    }
                }
                List<V_HIS_SERE_SERV> list3 = ((parent != null && parent.IS_NOT_REQUIRE_FEE == 1) ? GetUnpaid(parent) : null);
                list3 = (IsNotNullOrEmpty(list3) ? list3.Where(delegate(V_HIS_SERE_SERV o)
                {
                    int result;
                    if (o.PATIENT_TYPE_ID != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                    {
                        decimal? vIR_TOTAL_PATIENT_PRICE = o.VIR_TOTAL_PATIENT_PRICE;
                        result = (((vIR_TOTAL_PATIENT_PRICE.GetValueOrDefault() > 0m) & vIR_TOTAL_PATIENT_PRICE.HasValue) ? 1 : 0);
                    }
                    else
                    {
                        result = 0;
                    }
                    return (byte)result != 0;
                }).ToList() : null);
                if (!IsNotNullOrEmpty(list3) && !IsNotNullOrEmpty(list))
                {
                    return;
                }
                V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.Where((V_HIS_ROOM o) => o.ID == requestRoomId).FirstOrDefault();
                if (!v_HIS_ROOM.DEFAULT_CASHIER_ROOM_ID.HasValue)
                {
                    LogSystem.Warn("Phong " + v_HIS_ROOM.ROOM_CODE + " chua cau hinh phong thu ngan, khong the thuc hien tam thu dich vu tu dong");
                    return;
                }
                decimal? cardBalance = new HisPatientBalance().GetCardBalance(treatment.PATIENT_ID, ref theBranchCode, ref hisCard);
                if (!cardBalance.HasValue)
                {
                    return;
                }
                decimal? num = cardBalance;
                if (((num.GetValueOrDefault() <= 0m) & num.HasValue) || hisCard == null || string.IsNullOrWhiteSpace(hisCard.SERVICE_CODE))
                {
                    return;
                }
                if (EpaymentCFG.MUST_PAY_ALL)
                {
                    decimal num2 = 0m;
                    num2 += list3?.Where((V_HIS_SERE_SERV o) => o.VIR_TOTAL_PATIENT_PRICE.HasValue).Sum((V_HIS_SERE_SERV o) => o.VIR_TOTAL_PATIENT_PRICE.Value) ?? 0m;
                    num2 += list?.Where((V_HIS_SERE_SERV o) => o.VIR_TOTAL_PATIENT_PRICE.HasValue).Sum((V_HIS_SERE_SERV o) => o.VIR_TOTAL_PATIENT_PRICE.Value) ?? 0m;
                    if (!(num2 <= cardBalance.Value))
                    {
                        return;
                    }
                    forPaymentsSereServs = new List<V_HIS_SERE_SERV>();
                    if (IsNotNullOrEmpty(list3))
                    {
                        forPaymentsSereServs.AddRange(list3);
                    }
                    if (IsNotNullOrEmpty(list))
                    {
                        forPaymentsSereServs.AddRange(list);
                    }
                }
                else
                {
                    MaximizePaymentAmount(cardBalance.Value, list3, ref forPaymentsSereServs);
                    if ((!IsNotNullOrEmpty(list3) && !IsNotNullOrEmpty(forPaymentsSereServs)) || (IsNotNullOrEmpty(list3) && IsNotNullOrEmpty(forPaymentsSereServs) && list3.Count == forPaymentsSereServs.Count))
                    {
                        decimal num3 = ((forPaymentsSereServs != null) ? forPaymentsSereServs.Sum((V_HIS_SERE_SERV o) => o.VIR_TOTAL_PATIENT_PRICE.Value) : 0m);
                        MaximizePaymentAmount(cardBalance.Value - num3, list, ref forPaymentsSereServs);
                    }
                }
                if (!IsNotNullOrEmpty(forPaymentsSereServs))
                {
                    return;
                }
                cashierRoomId = v_HIS_ROOM.DEFAULT_CASHIER_ROOM_ID;
                string loginName = ResourceTokenManager.GetLoginName();
                if (!v_HIS_ROOM.DEPOSIT_ACCOUNT_BOOK_ID.HasValue)
                {
                    HisUserAccountBookViewFilterQuery hisUserAccountBookViewFilterQuery = new HisUserAccountBookViewFilterQuery();
                    hisUserAccountBookViewFilterQuery.LOGINNAME__EXACT = loginName;
                    hisUserAccountBookViewFilterQuery.IS_ACTIVE = 1;
                    hisUserAccountBookViewFilterQuery.ACCOUNT_BOOK_IS_ACTIVE = 1;
                    hisUserAccountBookViewFilterQuery.FOR_DEPOSIT = true;
                    hisUserAccountBookViewFilterQuery.IS_OUT_OF_BILL = false;
                    List<V_HIS_USER_ACCOUNT_BOOK> view = new HisUserAccountBookGet().GetView(hisUserAccountBookViewFilterQuery);
                    if (IsNotNullOrEmpty(view))
                    {
                        accountBookId = (from o in view
                            orderby o.ID descending
                            select o.ACCOUNT_BOOK_ID).FirstOrDefault();
                    }
                    else
                    {
                        HisCaroAccountBookViewFilterQuery hisCaroAccountBookViewFilterQuery = new HisCaroAccountBookViewFilterQuery();
                        hisCaroAccountBookViewFilterQuery.CASHIER_ROOM_ID = v_HIS_ROOM.DEFAULT_CASHIER_ROOM_ID.Value;
                        hisCaroAccountBookViewFilterQuery.FOR_DEPOSIT = true;
                        hisCaroAccountBookViewFilterQuery.IS_OUT_OF_BILL = false;
                        hisCaroAccountBookViewFilterQuery.ACCOUNT_BOOK_IS_ACTIVE = true;
                        List<V_HIS_CARO_ACCOUNT_BOOK> view2 = new HisCaroAccountBookGet().GetView(hisCaroAccountBookViewFilterQuery);
                        if (IsNotNullOrEmpty(view2))
                        {
                            accountBookId = (from o in view2
                                orderby o.ID descending
                                select o.ACCOUNT_BOOK_ID).FirstOrDefault();
                        }
                    }
                    if (!accountBookId.HasValue)
                    {
                        LogSystem.Warn("Tai khoan " + loginName + " va phong thu ngan tuong ung chua duoc gan so tam ung.");
                    }
                    return;
                }
                V_HIS_ACCOUNT_BOOK viewById = new HisAccountBookGet().GetViewById(v_HIS_ROOM.DEPOSIT_ACCOUNT_BOOK_ID.Value);
                if (viewById == null || viewById.IS_ACTIVE != 1)
                {
                    LogSystem.Warn("So duoc gan tuong ung voi phong kham " + v_HIS_ROOM.ROOM_CODE + " khong ton tai hoac bi khoa");
                    return;
                }
                if (viewById.IS_FOR_DEPOSIT != 1)
                {
                    LogSystem.Warn("So duoc gan tuong ung voi phong kham " + v_HIS_ROOM.ROOM_CODE + " ko phai so tam ung");
                    return;
                }
                num = viewById.CURRENT_NUM_ORDER;
                decimal num4 = viewById.FROM_NUM_ORDER + viewById.TOTAL - 1;
                if ((num.GetValueOrDefault() >= num4) & num.HasValue)
                {
                    LogSystem.Warn("So duoc gan tuong ung voi phong kham " + v_HIS_ROOM.ROOM_CODE + " da het so'");
                }
                else
                {
                    accountBookId = v_HIS_ROOM.DEPOSIT_ACCOUNT_BOOK_ID.Value;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
            }
        }

        private List<V_HIS_SERE_SERV> GetUnpaidBySereServ(List<HIS_SERE_SERV> nonBhytExamOtherSereServs)
        {
            List<V_HIS_SERE_SERV> result = null;
            try
            {
                if (IsNotNullOrEmpty(nonBhytExamOtherSereServs))
                {
                    List<long> ids = nonBhytExamOtherSereServs.Select(o => o.ID).ToList();

                    List<HIS_SERE_SERV_BILL> hasBills = new HisSereServBillGet().GetNoCancelBySereServIds(ids);
                    List<HIS_SERE_SERV_DEPOSIT> hasDeposits = new HisSereServDepositGet().GetNoCancelBySereServIds(ids);
                    if (IsNotNullOrEmpty(hasDeposits))
                    {
                        List<HIS_SESE_DEPO_REPAY> hasRepays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(hasDeposits.Select(s => s.ID).ToList());
                        if (IsNotNullOrEmpty(hasRepays))
                        {
                            hasDeposits = hasDeposits.Where(o => !hasRepays.Exists(e => e.SERE_SERV_DEPOSIT_ID == o.ID)).ToList();
                        }
                    }

                    //Lay d/s sere_serv chua duoc thanh toan hoac tam ung de xu ly thanh toan
                    List<HIS_SERE_SERV> unpaidParent = nonBhytExamOtherSereServs.Where(t => (hasBills == null || !hasBills.Exists(o => o.SERE_SERV_ID == t.ID))
                            && (hasDeposits == null || !hasDeposits.Exists(o => o.SERE_SERV_ID == t.ID))).ToList();

                    if (IsNotNullOrEmpty(unpaidParent))
                    {
                        Mapper.CreateMap<HIS_SERE_SERV, V_HIS_SERE_SERV>();
                        result = Mapper.Map<List<V_HIS_SERE_SERV>>(unpaidParent);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Lay cac dich vu chua duoc thanh toan tuong ung voi y lenh
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        private List<V_HIS_SERE_SERV> GetUnpaid(HIS_SERVICE_REQ serviceReq)
        {
            HisSereServViewFilterQuery ssfilter = new HisSereServViewFilterQuery();
            ssfilter.SERVICE_REQ_ID = serviceReq.ID;
            ssfilter.HAS_EXECUTE = true;
            ssfilter.IS_EXPEND = false;
            List<V_HIS_SERE_SERV> parentSereServs = new HisSereServGet().GetView(ssfilter);

            List<V_HIS_SERE_SERV> ss = parentSereServs != null ? parentSereServs.Where(o => o.VIR_TOTAL_PATIENT_PRICE > 0).ToList() : null;

            List<HIS_SERE_SERV_BILL> hasBills = null;
            List<HIS_SERE_SERV_DEPOSIT> hasDeposits = null;

            List<long> ids = ss != null ? ss.Select(o => o.ID).ToList() : null;

            if (IsNotNullOrEmpty(ids))
            {
                hasBills = new HisSereServBillGet().GetNoCancelBySereServIds(ids);
                hasDeposits = new HisSereServDepositGet().GetNoCancelBySereServIds(ids);
                if (IsNotNullOrEmpty(hasDeposits))
                {
                    List<HIS_SESE_DEPO_REPAY> hasRepays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(hasDeposits.Select(s => s.ID).ToList());
                    if (IsNotNullOrEmpty(hasRepays))
                    {
                        hasDeposits = hasDeposits.Where(o => !hasRepays.Exists(e => e.SERE_SERV_DEPOSIT_ID == o.ID)).ToList();
                    }
                }
            }

            //Lay d/s sere_serv chua duoc thanh toan hoac tam ung de xu ly thanh toan
            List<V_HIS_SERE_SERV> unpaidParent = ss != null ?
                ss.Where(t => (hasBills == null || !hasBills.Exists(o => o.SERE_SERV_ID == t.ID))
                    && (hasDeposits == null || !hasDeposits.Exists(o => o.SERE_SERV_ID == t.ID))).ToList() : null;
            return unpaidParent;
        }

        private void MaximizePaymentAmount(decimal balance, List<V_HIS_SERE_SERV> sereServs, ref List<V_HIS_SERE_SERV> forPaymentsSereServs)
        {
            try
            {
                if (sereServs != null && sereServs.Count > 0 && balance > 0)
                {
                    List<RequestPrice> tmp = sereServs
                        .GroupBy(o => o.SERVICE_REQ_ID.Value)
                        .Select(t => new RequestPrice
                        {
                            Id = t.Key,
                            TotalPatientPrice = t.Sum(x => x.VIR_TOTAL_PATIENT_PRICE.Value)
                        }).ToList();

                    //Chi lay ra cac y lenh co chi phi nho hon so du tai khoan cua BN de xu ly
                    List<RequestPrice> serviceReqPrices = tmp
                        .Where(o => o.TotalPatientPrice > 0 && o.TotalPatientPrice <= balance)
                        .ToList();

                    if (serviceReqPrices != null && serviceReqPrices.Count > 0)
                    {
                        List<RequestPrice> forPaymentServiceReqs = HisServiceReqUtil.SelectMaxList(serviceReqPrices, balance);

                        List<V_HIS_SERE_SERV> forPayments = sereServs
                            .Where(o => forPaymentServiceReqs != null
                                && forPaymentServiceReqs.Exists(t => t.Id == o.SERVICE_REQ_ID)).ToList();

                        if (IsNotNullOrEmpty(forPayments))
                        {
                            if (forPaymentsSereServs == null)
                            {
                                forPaymentsSereServs = new List<V_HIS_SERE_SERV>();
                            }
                            forPaymentsSereServs.AddRange(forPayments);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
