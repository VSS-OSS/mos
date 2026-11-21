using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServDiscount;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using Inventec.Token.ResourceSystem;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisSereServ.Discount
{
    class HisSereServUpdateDiscount : BusinessBase
    {
        private const decimal DISCOUNT_DIFF_TOLERANCE = 0.001m;

        private HisSereServUpdate hisSereServUpdate;
        private HisTreatmentUpdate hisTreatmentUpdate;
        private HisSereServDiscountCreate hisSereServDiscountCreate;
        private HisSereServDiscountUpdate hisSereServDiscountUpdate;

        internal HisSereServUpdateDiscount()
            : base()
        {
            this.hisSereServUpdate = new HisSereServUpdate(param);
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.hisSereServDiscountCreate = new HisSereServDiscountCreate(param);
            this.hisSereServDiscountUpdate = new HisSereServDiscountUpdate(param);
        }

        internal HisSereServUpdateDiscount(CommonParam param)
            : base(param)
        {
            this.hisSereServUpdate = new HisSereServUpdate(param);
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.hisSereServDiscountCreate = new HisSereServDiscountCreate(param);
            this.hisSereServDiscountUpdate = new HisSereServDiscountUpdate(param);
        }

        internal bool Run(HIS_SERE_SERV data, ref HIS_SERE_SERV resultData)
        {
            bool result = false;
            try
            {
                HIS_SERE_SERV existedData = new HisSereServGet().GetById(data.ID);
                HIS_TREATMENT hisTreatment = null;
                HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
                HisSereServCheck sereServCheck = new HisSereServCheck(param);
                bool valid = treatmentCheck.VerifyId(existedData.TDL_TREATMENT_ID.Value, ref hisTreatment);
                valid = valid && sereServCheck.HasNoBill(existedData);
                valid = valid && sereServCheck.HasExecute(existedData);
                valid = valid && treatmentCheck.IsUnLock(hisTreatment);
                valid = valid && treatmentCheck.IsUnTemporaryLock(hisTreatment);
                valid = valid && treatmentCheck.IsUnLockHein(hisTreatment);
                if (valid)
                {
                    Mapper.CreateMap<HIS_SERE_SERV, HIS_SERE_SERV>();
                    //luu lai de phuc vu rollback
                    HIS_SERE_SERV beforeUpdateRaw = Mapper.Map<HIS_SERE_SERV>(existedData);
                    existedData.DISCOUNT = data.DISCOUNT;

                    if (this.hisSereServUpdate.Update(existedData, beforeUpdateRaw))
                    {
                        resultData = existedData;
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool Run(List<HIS_SERE_SERV> listData, ref List<HIS_SERE_SERV> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_SERE_SERV> listRaw = new List<HIS_SERE_SERV>();
                HIS_TREATMENT hisTreatment = null;
                long treatmentId = 0;
                HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
                HisSereServCheck sereServCheck = new HisSereServCheck(param);
                bool valid = true;
                valid = valid && this.ValidData(listData, ref treatmentId);
                valid = valid && sereServCheck.VerifyIds(listData.Select(s => s.ID).ToList(), listRaw);
                valid = valid && treatmentCheck.VerifyId(treatmentId, ref hisTreatment);
                valid = valid && sereServCheck.HasNoBill(listRaw);
                valid = valid && sereServCheck.HasExecute(listRaw);
                valid = valid && treatmentCheck.IsUnLock(hisTreatment);
                valid = valid && treatmentCheck.IsUnTemporaryLock(hisTreatment);
                valid = valid && treatmentCheck.IsUnLockHein(hisTreatment);
                if (valid)
                {
                    Mapper.CreateMap<HIS_SERE_SERV, HIS_SERE_SERV>();
                    //luu lai de phuc vu rollback
                    List<HIS_SERE_SERV> listBefore = Mapper.Map<List<HIS_SERE_SERV>>(listRaw);
                    foreach (HIS_SERE_SERV ss in listData)
                    {
                        HIS_SERE_SERV old = listRaw.FirstOrDefault(o => o.ID == ss.ID);
                        old.DISCOUNT = ss.DISCOUNT;
                    }

                    if (this.hisSereServUpdate.UpdateList(listRaw, listBefore, false))
                    {
                        resultData = listRaw;
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        internal bool Run(HisSereServDiscountSDO data, ref HisSereServDiscountSDO resultData)
        {
            bool result = false;
            try
            {
                List<HIS_SERE_SERV> listRaw = new List<HIS_SERE_SERV>();
                HIS_TREATMENT hisTreatment = null;
                HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
                bool valid = true;
                valid = valid && IsNotNull(data);
                //valid = valid && IsNotNullOrEmpty(data.HisSereServs);
                valid = valid && IsGreaterThanZero(data.TreatmentId);
                valid = valid && treatmentCheck.VerifyId(data.TreatmentId, ref hisTreatment);
                valid = valid && this.ValidData(data);
                valid = valid && treatmentCheck.IsUnLock(hisTreatment);
                valid = valid && treatmentCheck.IsUnTemporaryLock(hisTreatment);
                valid = valid && treatmentCheck.IsUnLockHein(hisTreatment);
                if (valid)
                {
                    this.ProcessSereServ(data, listRaw);

                    if (!this.ProcessSereServDiscounts(data, listRaw))
                    {
                        throw new Exception("Xu ly HIS_SERE_SERV_DISCOUNT that bai.");
                    }

                    this.ProcessTreatment(data, hisTreatment);

                    result = true;
                    this.PassResult(data, listRaw, ref resultData);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        private void ProcessTreatment(HisSereServDiscountSDO data, HIS_TREATMENT hisTreatment)
        {

            bool IsUpdateTreatment = false;

            Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
            //luu lai de phuc vu rollback
            HIS_TREATMENT treatBefore = Mapper.Map<HIS_TREATMENT>(hisTreatment);

            if ((hisTreatment.IS_AUTO_DISCOUNT == Constant.IS_TRUE && (!data.IsAutoDiscount.HasValue || !data.IsAutoDiscount.Value || hisTreatment.AUTO_DISCOUNT_RATIO != data.AutoDiscountRatio || hisTreatment.DISCOUNT_REASON != data.DiscountReason))
                || (hisTreatment.IS_AUTO_DISCOUNT != Constant.IS_TRUE && (data.IsAutoDiscount.HasValue && data.IsAutoDiscount.Value)))
            {
                IsUpdateTreatment = true;
            }

            if (IsUpdateTreatment)
            {
                hisTreatment.IS_AUTO_DISCOUNT = (data.IsAutoDiscount.HasValue && data.IsAutoDiscount.Value) ? new Nullable<short>(Constant.IS_TRUE) : null;
                hisTreatment.AUTO_DISCOUNT_RATIO = (data.IsAutoDiscount.HasValue && data.IsAutoDiscount.Value) ? data.AutoDiscountRatio : null;
                hisTreatment.DISCOUNT_REASON = data.DiscountReason;
                if (!this.hisTreatmentUpdate.Update(hisTreatment, treatBefore))
                {
                    throw new Exception("hisSereServUpdate. Ket thuc nghiep vu");
                }

                if (hisTreatment.IS_AUTO_DISCOUNT == Constant.IS_TRUE)
                {
                    new EventLogGenerator(EventLog.Enum.HisTreatment_TuDongMienGiam, data.AutoDiscountRatio,"","").TreatmentCode(hisTreatment.TREATMENT_CODE).Run();
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.HisTreatment_HuyTuDongMienGiam).TreatmentCode(hisTreatment.TREATMENT_CODE).Run();
                }
            }
        }

        private void ProcessSereServ(HisSereServDiscountSDO data, List<HIS_SERE_SERV> listRaw)
        {
            if (IsNotNullOrEmpty(data.HisSereServs))
            {
                HisSereServCheck sereServCheck = new HisSereServCheck(param);
                bool valid = true;
                valid = valid && sereServCheck.VerifyIds(data.HisSereServs.Select(s => s.ID).ToList(), listRaw);
                valid = valid && sereServCheck.HasNoBill(listRaw);
                valid = valid && sereServCheck.HasExecute(listRaw);
                if (!valid)
                {
                    throw new Exception("valid false");
                }
                if (listRaw.Exists(e => e.TDL_TREATMENT_ID != data.TreatmentId))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Cac HIS_SERE_SERV khong cung mot Ho So Dieu Tri");
                }

                Mapper.CreateMap<HIS_SERE_SERV, HIS_SERE_SERV>();
                //luu lai de phuc vu rollback
                List<HIS_SERE_SERV> listBefore = Mapper.Map<List<HIS_SERE_SERV>>(listRaw);
                foreach (HIS_SERE_SERV ss in data.HisSereServs)
                {
                    HIS_SERE_SERV old = listRaw.FirstOrDefault(o => o.ID == ss.ID);
                    if (old.DISCOUNT != ss.DISCOUNT || old.DISCOUNT_TIME  !=  ss.DISCOUNT_TIME || old.DISCOUNT_REASON != ss.DISCOUNT_REASON)
                    {
                        old.DISCOUNT = ss.DISCOUNT;
                        old.DISCOUNT_REASON = ss.DISCOUNT_REASON;
                        old.DISCOUNT_TIME = ss.DISCOUNT_TIME.HasValue ? ss.DISCOUNT_TIME.Value : (long?)null;
                        old.DISCOUNT_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        old.DISCOUNT_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    }
                }

                if (!this.hisSereServUpdate.UpdateList(listRaw, listBefore, false))
                {
                    throw new Exception("hisSereServUpdate. Ket thuc nghiep vu");
                }
            }
        }

        /// <summary>
        /// Xu ly List<HIS_SERE_SERV_DISCOUNT> truyen len:
        /// - Tach 2 danh sach: co ID (>0) -> update, ID = 0 hoac null -> create
        /// - Voi moi SereServ: kiem tra tong DISCOUNT(HIS_SERE_SERV_DISCOUNT) - DISCOUNT(HIS_SERE_SERV) > 0.001 thi dung
        /// </summary>
        private bool ProcessSereServDiscounts(HisSereServDiscountSDO data, List<HIS_SERE_SERV> listRaw)
        {
            if (data.HisSereServDiscounts == null || data.HisSereServDiscounts.Count == 0)
            {
                return true;
            }

            //Map sereServId -> DISCOUNT cua HIS_SERE_SERV (lay tu listRaw da sua DISCOUNT, fallback DB neu khong co)
            List<long> sereServIds = data.HisSereServDiscounts.Select(o => o.SERE_SERV_ID).Distinct().ToList();
            Dictionary<long, decimal> sereServDiscountMap = this.BuildSereServDiscountMap(sereServIds, listRaw);

            //Validate: tong discount cua tat ca HIS_SERE_SERV_DISCOUNT cho moi SereServ phai <= DISCOUNT(HIS_SERE_SERV) + tolerance
            foreach (long sereServId in sereServIds)
            {
                decimal sumDiscount = data.HisSereServDiscounts
                    .Where(o => o.SERE_SERV_ID == sereServId)
                    .Sum(o => o.DISCOUNT ?? 0);
                decimal sereServDiscount;
                if (!sereServDiscountMap.TryGetValue(sereServId, out sereServDiscount))
                {
                    sereServDiscount = 0;
                }
                if (sumDiscount - sereServDiscount > DISCOUNT_DIFF_TOLERANCE)
                {
                    string serviceName = this.GetServiceNameById(sereServId, listRaw);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereServDiscount_TongChietKhauLonHonChietKhauDichVu, serviceName);
                    Inventec.Common.Logging.LogSystem.Warn("Tong chiet khau HIS_SERE_SERV_DISCOUNT vuot qua DISCOUNT cua HIS_SERE_SERV."
                        + Inventec.Common.Logging.LogUtil.TraceData("sereServId", sereServId)
                        + Inventec.Common.Logging.LogUtil.TraceData("sumDiscount", sumDiscount)
                        + Inventec.Common.Logging.LogUtil.TraceData("sereServDiscount", sereServDiscount));
                    return false;
                }
            }

            //Tach 2 danh sach
            List<HIS_SERE_SERV_DISCOUNT> toUpdates = data.HisSereServDiscounts.Where(o => o.ID > 0).ToList();
            List<HIS_SERE_SERV_DISCOUNT> toCreates = data.HisSereServDiscounts.Where(o => o.ID <= 0).ToList();

            if (IsNotNullOrEmpty(toUpdates))
            {
                if (!this.hisSereServDiscountUpdate.UpdateList(toUpdates))
                {
                    return false;
                }
            }
            if (IsNotNullOrEmpty(toCreates))
            {
                //Set TREATMENT_ID neu chua co (lay tu data.TreatmentId)
                foreach (var dt in toCreates)
                {
                    if (dt.TREATMENT_ID <= 0)
                    {
                        dt.TREATMENT_ID = data.TreatmentId;
                    }
                }
                if (!this.hisSereServDiscountCreate.CreateList(toCreates))
                {
                    return false;
                }
            }
            return true;
        }

        private Dictionary<long, decimal> BuildSereServDiscountMap(List<long> sereServIds, List<HIS_SERE_SERV> listRaw)
        {
            Dictionary<long, decimal> map = new Dictionary<long, decimal>();
            if (sereServIds == null || sereServIds.Count == 0) return map;

            //Uu tien lay tu listRaw (da co thay doi DISCOUNT trong ProcessSereServ)
            if (listRaw != null)
            {
                foreach (var raw in listRaw)
                {
                    if (!map.ContainsKey(raw.ID))
                    {
                        map[raw.ID] = raw.DISCOUNT ?? 0;
                    }
                }
            }

            //Cac SereServ chua co trong listRaw -> query DB
            List<long> missing = sereServIds.Where(id => !map.ContainsKey(id)).ToList();
            if (missing.Count > 0)
            {
                List<HIS_SERE_SERV> fromDb = new HisSereServGet().GetByIds(missing);
                if (fromDb != null)
                {
                    foreach (var ss in fromDb)
                    {
                        map[ss.ID] = ss.DISCOUNT ?? 0;
                    }
                }
            }
            return map;
        }

        private string GetServiceNameById(long sereServId, List<HIS_SERE_SERV> listRaw)
        {
            if (listRaw != null)
            {
                HIS_SERE_SERV ss = listRaw.FirstOrDefault(o => o.ID == sereServId);
                if (ss != null && !string.IsNullOrWhiteSpace(ss.TDL_SERVICE_NAME))
                {
                    return ss.TDL_SERVICE_NAME;
                }
            }
            HIS_SERE_SERV fromDb = new HisSereServGet().GetById(sereServId);
            return fromDb != null ? fromDb.TDL_SERVICE_NAME : sereServId.ToString();
        }

        private void PassResult(HisSereServDiscountSDO data, List<HIS_SERE_SERV> listRaw, ref HisSereServDiscountSDO resultData)
        {
            resultData = new HisSereServDiscountSDO();
            resultData.AutoDiscountRatio = data.AutoDiscountRatio;
            resultData.IsAutoDiscount = data.IsAutoDiscount;
            resultData.TreatmentId = data.TreatmentId;
            resultData.HisSereServs = listRaw;
        }

        private bool ValidData(List<HIS_SERE_SERV> listData, ref long treatmentId)
        {
            bool valid = true;
            try
            {
                valid = valid && IsNotNullOrEmpty(listData);
                if (listData.GroupBy(g => g.TDL_TREATMENT_ID).Count() > 1)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Cac HIS_SERE_SERV khong cung mot Ho So Dieu Tri");
                }
                treatmentId = listData.FirstOrDefault().TDL_TREATMENT_ID.Value;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private bool ValidData(HisSereServDiscountSDO data)
        {
            bool result = true;
            try
            {
                if (data.IsAutoDiscount.HasValue && data.IsAutoDiscount.Value)
                {
                    decimal? autoDiscountRatio = data.AutoDiscountRatio;
                    if ((autoDiscountRatio.GetValueOrDefault() <= 0m) & autoDiscountRatio.HasValue)
                    {
                        goto IL_0082;
                    }
                    autoDiscountRatio = data.AutoDiscountRatio;
                    decimal num = 1;
                    if ((autoDiscountRatio.GetValueOrDefault() > num) & autoDiscountRatio.HasValue)
                    {
                        goto IL_0082;
                    }
                }
                goto end_IL_0003;
                IL_0082:
                BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                throw new Exception("IsAutoDiscount = true and AutoDiscountRatio invalid");
                end_IL_0003:;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void RollbackData()
        {
            try
            {
                this.hisTreatmentUpdate.RollbackData();
                this.hisSereServUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
