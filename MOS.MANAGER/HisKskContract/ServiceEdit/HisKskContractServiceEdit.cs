using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisKskService;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.ServiceEdit
{
    /// <summary>
    /// 58013 - Sua dich vu cho nhieu ho so KSK hop dong: xoa dich vu, doi phong thuc hien theo tung dich vu, them dich vu.
    /// Moi ho so xu ly trong 1 giao dich rieng (loi ho so nao rollback ho so do), giong HisKskContractImport.
    /// </summary>
    class HisKskContractServiceEdit : BusinessBase
    {
        /// <summary>So ho so toi da trong 1 lan goi (frontend chia lo 200 ho so)</summary>
        internal const int MAX_TREATMENT_PER_REQUEST = 200;

        /// <summary>So id toi da trong 1 menh de IN khi lay du lieu</summary>
        private const int QUERY_CHUNK_SIZE = 500;

        private List<HisKskContractServiceEditDetail> details = new List<HisKskContractServiceEditDetail>();

        internal HisKskContractServiceEdit()
            : base()
        {
        }

        internal HisKskContractServiceEdit(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisKskServiceEditSDO data)
        {
            bool result = false;
            try
            {
                data.Results = new List<KskServiceEditResultSDO>();
                data.Summary = new KskServiceEditSummarySDO();

                KskServiceEditContext context = null;
                List<HIS_TREATMENT> treatments = null;
                bool valid = this.IsValidInput(data);
                valid = valid && this.PrepareContext(data, ref context);
                valid = valid && this.PrepareTreatments(data, ref treatments);
                if (valid)
                {
                    Dictionary<long, KskServiceEditTreatmentData> treatmentDatas = this.PrepareTreatmentData(treatments, context);

                    Mapper.CreateMap<CommonParam, CommonParam>();
                    foreach (HIS_TREATMENT treatment in treatments)
                    {
                        CommonParam detailParam = Mapper.Map<CommonParam>(param);
                        HisKskContractServiceEditDetail detail = new HisKskContractServiceEditDetail(detailParam);
                        this.details.Add(detail);
                        List<KskServiceEditResultSDO> treatmentResults = new List<KskServiceEditResultSDO>();
                        bool success = detail.Run(context, treatmentDatas[treatment.ID], treatmentResults);
                        if (!success)
                        {
                            detail.Rollback();
                            LogSystem.Warn("58013 - Sua dich vu KSK that bai. TREATMENT_CODE=" + treatment.TREATMENT_CODE);
                        }
                        data.Results.AddRange(treatmentResults);
                    }

                    this.BuildSummary(data);
                    result = data.Summary.SuccessTreatment > 0 || data.Summary.ErrorTreatment == 0;
                    if (!result)
                    {
                        param.HasException = true;
                    }
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool IsValidInput(HisKskServiceEditSDO data)
        {
            bool valid = true;
            try
            {
                if (data.KskContractId <= 0 || data.RequestRoomId <= 0 || !IsNotNullOrEmpty(data.TreatmentIds))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoThieuTruongThongTinBatBuoc);
                    return false;
                }
                if (!IsNotNullOrEmpty(data.AddServices) && !IsNotNullOrEmpty(data.DeleteServiceIds) && !IsNotNullOrEmpty(data.ChangeRooms))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }
                if (data.TreatmentIds.Distinct().Count() > MAX_TREATMENT_PER_REQUEST)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskContract_VuotQuaSoHoSoToiDaMoiLanXuLy, MAX_TREATMENT_PER_REQUEST.ToString());
                    return false;
                }

                // 1 dich vu chi duoc 1 thao tac: xoa / doi phong / them
                List<long> deleteIds = data.DeleteServiceIds ?? new List<long>();
                List<long> changeRoomIds = data.ChangeRooms != null ? data.ChangeRooms.Select(o => o.ServiceId).ToList() : new List<long>();
                List<long> addIds = data.AddServices != null ? data.AddServices.Select(o => o.ServiceId).ToList() : new List<long>();
                List<long> all = deleteIds.Concat(changeRoomIds).Concat(addIds).ToList();
                if (all.Count != all.Distinct().Count()
                    || (data.ChangeRooms != null && data.ChangeRooms.Exists(o => o.NewRoomId <= 0))
                    || (data.AddServices != null && data.AddServices.Exists(o => o.KskId <= 0 || o.ServiceId <= 0)))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        private bool PrepareContext(HisKskServiceEditSDO data, ref KskServiceEditContext context)
        {
            bool valid = true;
            try
            {
                WorkPlaceSDO workPlace = null;
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                if (!valid) return false;

                HIS_KSK_CONTRACT contract = new HisKskContractGet().GetById(data.KskContractId);
                if (contract == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }

                bool hasAddOrMove = IsNotNullOrEmpty(data.AddServices) || IsNotNullOrEmpty(data.ChangeRooms);
                if (hasAddOrMove && !this.IsValidContractTime(contract))
                {
                    return false;
                }

                KskServiceEditContext ctx = new KskServiceEditContext();
                ctx.KskContract = contract;
                ctx.WorkPlace = workPlace;
                ctx.IntructionTime = data.IntructionTime;
                ctx.LanguageCode = param.LanguageCode;
                ctx.Loginname = !String.IsNullOrWhiteSpace(data.Loginname) ? data.Loginname : Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                ctx.Username = !String.IsNullOrWhiteSpace(data.Loginname) ? data.Username : Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                ctx.DeleteServiceIds = new HashSet<long>(data.DeleteServiceIds ?? new List<long>());
                ctx.ChangeRooms = data.ChangeRooms ?? new List<KskServiceChangeRoomSDO>();
                ctx.AddServices = data.AddServices ?? new List<KskServiceAddSDO>();
                ctx.KskServiceDic = new Dictionary<string, HIS_KSK_SERVICE>();

                if (IsNotNullOrEmpty(ctx.AddServices))
                {
                    List<long> kskIds = ctx.AddServices.Select(o => o.KskId).Distinct().ToList();
                    List<HIS_KSK_SERVICE> kskServices = new HisKskServiceGet().GetByKskIds(kskIds);
                    if (IsNotNullOrEmpty(kskServices))
                    {
                        foreach (HIS_KSK_SERVICE ks in kskServices.Where(o => o.IS_ACTIVE == Constant.IS_TRUE))
                        {
                            string key = KskServiceEditContext.KskServiceKey(ks.KSK_ID, ks.SERVICE_ID);
                            if (!ctx.KskServiceDic.ContainsKey(key)) ctx.KskServiceDic.Add(key, ks);
                        }
                    }

                    List<KskServiceAddSDO> invalids = ctx.AddServices
                        .Where(o => !ctx.KskServiceDic.ContainsKey(KskServiceEditContext.KskServiceKey(o.KskId, o.ServiceId))).ToList();
                    if (IsNotNullOrEmpty(invalids))
                    {
                        KskServiceAddSDO invalid = invalids.First();
                        V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == invalid.ServiceId);
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskContract_DichVuKhongThuocNhomDichVuKsk,
                            service != null ? service.SERVICE_NAME : invalid.ServiceId.ToString(), invalid.KskId.ToString());
                        return false;
                    }
                }
                context = ctx;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        private bool IsValidContractTime(HIS_KSK_CONTRACT kskContract)
        {
            if (kskContract.EXPIRY_DATE.HasValue)
            {
                long date = Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                if (date > kskContract.EXPIRY_DATE.Value)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskContract_HopDongKSKDaHetHieuLuc);
                    return false;
                }
            }
            return true;
        }

        private bool PrepareTreatments(HisKskServiceEditSDO data, ref List<HIS_TREATMENT> treatments)
        {
            bool valid = true;
            try
            {
                List<long> treatmentIds = data.TreatmentIds.Distinct().ToList();
                treatments = new HisTreatmentGet().GetByIds(treatmentIds);
                if (treatments == null || treatments.Count != treatmentIds.Count)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }

                List<string> notInContracts = treatments.Where(o => o.TDL_KSK_CONTRACT_ID != data.KskContractId)
                    .Select(o => o.TREATMENT_CODE).ToList();
                if (IsNotNullOrEmpty(notInContracts))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskContract_HoSoKhongThuocHopDong, String.Join(", ", notInContracts));
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Lay du lieu 1 lan cho ca lo ho so (sere_serv, y lenh, dien doi tuong, thanh toan, ket qua XN)
        /// </summary>
        private Dictionary<long, KskServiceEditTreatmentData> PrepareTreatmentData(List<HIS_TREATMENT> treatments, KskServiceEditContext context)
        {
            List<long> treatmentIds = treatments.Select(o => o.ID).ToList();

            List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByTreatmentIds(treatmentIds) ?? new List<HIS_SERE_SERV>();
            sereServs = sereServs.Where(o => o.IS_DELETE != Constant.IS_TRUE
                && o.IS_NO_EXECUTE != Constant.IS_TRUE
                && o.SERVICE_REQ_ID.HasValue).ToList();
            List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().GetByTreatmentIds(treatmentIds) ?? new List<HIS_SERVICE_REQ>();
            serviceReqs = serviceReqs.Where(o => o.IS_DELETE != Constant.IS_TRUE).ToList();
            List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet().GetByTreatmentIds(treatmentIds) ?? new List<HIS_PATIENT_TYPE_ALTER>();

            // Chi can kiem tra thanh toan / ket qua voi cac sere_serv bi xoa hoac doi phong
            HashSet<long> targetServiceIds = new HashSet<long>(context.DeleteServiceIds);
            targetServiceIds.UnionWith(context.ChangeRooms.Select(o => o.ServiceId));
            List<long> targetSereServIds = sereServs.Where(o => targetServiceIds.Contains(o.SERVICE_ID)).Select(o => o.ID).ToList();
            context.PaidSereServIds = this.GetPaidSereServIds(targetSereServIds);
            context.HasResultSereServIds = this.GetHasResultSereServIds(targetSereServIds);

            ILookup<long, HIS_SERE_SERV> ssLookup = sereServs.ToLookup(o => o.TDL_TREATMENT_ID ?? 0);
            ILookup<long, HIS_SERVICE_REQ> srLookup = serviceReqs.ToLookup(o => o.TREATMENT_ID);
            ILookup<long, HIS_PATIENT_TYPE_ALTER> ptaLookup = ptas.ToLookup(o => o.TREATMENT_ID);

            Dictionary<long, KskServiceEditTreatmentData> result = new Dictionary<long, KskServiceEditTreatmentData>();
            foreach (HIS_TREATMENT treatment in treatments)
            {
                KskServiceEditTreatmentData d = new KskServiceEditTreatmentData();
                d.Treatment = treatment;
                d.SereServs = ssLookup[treatment.ID].ToList();
                d.ServiceReqDic = srLookup[treatment.ID].ToDictionary(o => o.ID);
                d.PatientTypeAlters = ptaLookup[treatment.ID].ToList();
                result[treatment.ID] = d;
            }
            return result;
        }

        private HashSet<long> GetPaidSereServIds(List<long> sereServIds)
        {
            HashSet<long> result = new HashSet<long>();
            foreach (List<long> ids in this.Chunk(sereServIds))
            {
                List<HIS_SERE_SERV_BILL> bills = new HisSereServBillGet().GetNoCancelBySereServIds(ids);
                if (IsNotNullOrEmpty(bills)) result.UnionWith(bills.Select(o => o.SERE_SERV_ID));

                List<HIS_SERE_SERV_DEPOSIT> deposits = new HisSereServDepositGet().GetNoCancelBySereServIds(ids);
                if (IsNotNullOrEmpty(deposits))
                {
                    List<HIS_SESE_DEPO_REPAY> repays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(deposits.Select(o => o.ID).ToList());
                    HashSet<long> repaidDepositIds = new HashSet<long>(repays != null ? repays.Select(o => o.SERE_SERV_DEPOSIT_ID) : new List<long>());
                    result.UnionWith(deposits.Where(o => !repaidDepositIds.Contains(o.ID)).Select(o => o.SERE_SERV_ID));
                }
            }
            return result;
        }

        private HashSet<long> GetHasResultSereServIds(List<long> sereServIds)
        {
            HashSet<long> result = new HashSet<long>();
            foreach (List<long> ids in this.Chunk(sereServIds))
            {
                List<HIS_SERE_SERV_TEIN> teins = new HisSereServTeinGet().GetBySereServIds(ids);
                if (IsNotNullOrEmpty(teins))
                {
                    result.UnionWith(teins.Where(o => !String.IsNullOrWhiteSpace(o.VALUE)).Select(o => o.SERE_SERV_ID));
                }
            }
            return result;
        }

        private List<List<long>> Chunk(List<long> ids)
        {
            List<List<long>> result = new List<List<long>>();
            if (IsNotNullOrEmpty(ids))
            {
                for (int i = 0; i < ids.Count; i += QUERY_CHUNK_SIZE)
                {
                    result.Add(ids.Skip(i).Take(QUERY_CHUNK_SIZE).ToList());
                }
            }
            return result;
        }

        private void BuildSummary(HisKskServiceEditSDO data)
        {
            KskServiceEditSummarySDO summary = data.Summary;
            summary.TotalTreatment = data.TreatmentIds.Distinct().Count();
            HashSet<long> errorTreatmentIds = new HashSet<long>(data.Results
                .Where(o => o.ResultType == KskServiceEditResultType.ERROR).Select(o => o.TreatmentId));
            summary.ErrorTreatment = errorTreatmentIds.Count;
            summary.SuccessTreatment = summary.TotalTreatment - summary.ErrorTreatment;

            foreach (KskServiceEditResultSDO r in data.Results)
            {
                if (r.Action == KskServiceEditAction.ADD)
                {
                    if (r.ResultType == KskServiceEditResultType.SUCCESS) summary.AddedCount++;
                    else if (r.ResultType == KskServiceEditResultType.SKIPPED) summary.SkippedDuplicateCount++;
                }
                else if (r.Action == KskServiceEditAction.DELETE)
                {
                    if (r.ResultType == KskServiceEditResultType.SUCCESS) summary.DeletedCount++;
                    else summary.NotDeletedCount++;
                }
                else if (r.Action == KskServiceEditAction.CHANGE_ROOM)
                {
                    if (r.ResultType == KskServiceEditResultType.SUCCESS) summary.ChangedRoomCount++;
                    else summary.NotChangedRoomCount++;
                }
            }
        }

        private void Rollback()
        {
            try
            {
                foreach (HisKskContractServiceEditDetail d in this.details)
                {
                    d.Rollback();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
