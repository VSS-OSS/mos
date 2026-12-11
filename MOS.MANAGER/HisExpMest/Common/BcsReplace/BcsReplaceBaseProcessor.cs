using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMestMatyReq;
using MOS.MANAGER.HisExpMestMetyReq;
using MOS.MANAGER.HisMediStockMaty;
using MOS.MANAGER.HisMediStockMety;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMest.Common.BcsReplace
{
    /// <summary>
    /// TN-182: Phieu bu co so tu truc (ID__BCS) duyet thay the thuoc/vat tu A bang B
    /// thi chuyen co so (ALERT_MAX_IN_STOCK) cua tu truc nhan tu A sang B, 1:1 theo so luong duyet thay the.
    /// - Duyet: giam co so A, tang co so B (B chua co dong co so thi tao moi).
    /// - Huy duyet: lam nguoc lai theo cac dong bi huy duyet.
    /// Dong thay the: dong xuat co loai thuoc/vat tu khac loai cua yeu cau goc (EXP_MEST_METY_REQ_ID / EXP_MEST_MATY_REQ_ID).
    /// Tu truc khong co dong co so cua A thi bo qua cap do (khong co co so de chuyen).
    /// </summary>
    class BcsReplaceBaseProcessor : BusinessBase
    {
        private HisMediStockMetyIncreaseMaxAmount metyIncrease;
        private HisMediStockMetyDecreaseMaxAmount metyDecrease;
        private HisMediStockMetyCreate metyCreate;
        private HisMediStockMatyIncreaseMaxAmount matyIncrease;
        private HisMediStockMatyDecreaseMaxAmount matyDecrease;
        private HisMediStockMatyCreate matyCreate;

        private List<string> logLines = new List<string>();

        internal BcsReplaceBaseProcessor(CommonParam param)
            : base(param)
        {
            this.metyIncrease = new HisMediStockMetyIncreaseMaxAmount(param);
            this.metyDecrease = new HisMediStockMetyDecreaseMaxAmount(param);
            this.metyCreate = new HisMediStockMetyCreate(param);
            this.matyIncrease = new HisMediStockMatyIncreaseMaxAmount(param);
            this.matyDecrease = new HisMediStockMatyDecreaseMaxAmount(param);
            this.matyCreate = new HisMediStockMatyCreate(param);
        }

        internal static bool IsApplied(HIS_EXP_MEST expMest)
        {
            return expMest != null
                && expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BCS
                && expMest.IMP_MEDI_STOCK_ID.HasValue;
        }

        /// <summary>
        /// Goi khi duyet, voi cac dong xuat vua tao cua lan duyet nay
        /// </summary>
        internal bool RunApprove(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_METY_REQ> metyReqs, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATY_REQ> matyReqs, List<HIS_EXP_MEST_MATERIAL> materials)
        {
            return this.Run(expMest, metyReqs, medicines, matyReqs, materials, true);
        }

        /// <summary>
        /// Goi khi huy duyet, voi cac dong xuat bi huy duyet
        /// </summary>
        internal bool RunUnapprove(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATERIAL> materials)
        {
            bool result = false;
            try
            {
                if (!IsApplied(expMest))
                {
                    return true;
                }
                List<HIS_EXP_MEST_METY_REQ> metyReqs = IsNotNullOrEmpty(medicines) ? new HisExpMestMetyReqGet().GetByExpMestId(expMest.ID) : null;
                List<HIS_EXP_MEST_MATY_REQ> matyReqs = IsNotNullOrEmpty(materials) ? new HisExpMestMatyReqGet().GetByExpMestId(expMest.ID) : null;
                result = this.Run(expMest, metyReqs, medicines, matyReqs, materials, false);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool Run(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_METY_REQ> metyReqs, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATY_REQ> matyReqs, List<HIS_EXP_MEST_MATERIAL> materials, bool isApprove)
        {
            bool result = false;
            try
            {
                this.logLines = new List<string>();
                if (!IsApplied(expMest))
                {
                    return true;
                }

                Dictionary<Tuple<long, long>, decimal> metyPairs = this.GetMedicinePairs(metyReqs, medicines);
                Dictionary<Tuple<long, long>, decimal> matyPairs = this.GetMaterialPairs(matyReqs, materials);
                if (metyPairs.Count == 0 && matyPairs.Count == 0)
                {
                    return true;
                }

                LogSystem.Info("BcsReplaceBaseProcessor. ExpMestCode=" + expMest.EXP_MEST_CODE + ", isApprove=" + isApprove
                    + LogUtil.TraceData("metyPairs", metyPairs.Select(s => s.Key.Item1 + "->" + s.Key.Item2 + ":" + s.Value).ToList())
                    + LogUtil.TraceData("matyPairs", matyPairs.Select(s => s.Key.Item1 + "->" + s.Key.Item2 + ":" + s.Value).ToList()));

                List<string> errors = new List<string>();
                if (metyPairs.Count > 0)
                {
                    this.ProcessMety(expMest, metyPairs, isApprove, errors);
                }
                if (matyPairs.Count > 0)
                {
                    this.ProcessMaty(expMest, matyPairs, isApprove, errors);
                }
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        //Gop so luong theo cap (loai cua yeu cau goc A, loai cua dong xuat B) voi A != B
        private Dictionary<Tuple<long, long>, decimal> GetMedicinePairs(List<HIS_EXP_MEST_METY_REQ> reqs, List<HIS_EXP_MEST_MEDICINE> lines)
        {
            Dictionary<Tuple<long, long>, decimal> pairs = new Dictionary<Tuple<long, long>, decimal>();
            if (!IsNotNullOrEmpty(reqs) || !IsNotNullOrEmpty(lines))
            {
                return pairs;
            }
            Dictionary<long, long> reqTypeById = reqs.GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First().MEDICINE_TYPE_ID);
            foreach (HIS_EXP_MEST_MEDICINE line in lines)
            {
                long reqTypeId;
                if (!line.EXP_MEST_METY_REQ_ID.HasValue || !line.TDL_MEDICINE_TYPE_ID.HasValue
                    || !reqTypeById.TryGetValue(line.EXP_MEST_METY_REQ_ID.Value, out reqTypeId)
                    || reqTypeId == line.TDL_MEDICINE_TYPE_ID.Value)
                {
                    continue;
                }
                AddAmount(pairs, Tuple.Create(reqTypeId, line.TDL_MEDICINE_TYPE_ID.Value), line.AMOUNT);
            }
            return pairs;
        }

        private Dictionary<Tuple<long, long>, decimal> GetMaterialPairs(List<HIS_EXP_MEST_MATY_REQ> reqs, List<HIS_EXP_MEST_MATERIAL> lines)
        {
            Dictionary<Tuple<long, long>, decimal> pairs = new Dictionary<Tuple<long, long>, decimal>();
            if (!IsNotNullOrEmpty(reqs) || !IsNotNullOrEmpty(lines))
            {
                return pairs;
            }
            Dictionary<long, long> reqTypeById = reqs.GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First().MATERIAL_TYPE_ID);
            foreach (HIS_EXP_MEST_MATERIAL line in lines)
            {
                long reqTypeId;
                if (!line.EXP_MEST_MATY_REQ_ID.HasValue || !line.TDL_MATERIAL_TYPE_ID.HasValue
                    || !reqTypeById.TryGetValue(line.EXP_MEST_MATY_REQ_ID.Value, out reqTypeId)
                    || reqTypeId == line.TDL_MATERIAL_TYPE_ID.Value)
                {
                    continue;
                }
                AddAmount(pairs, Tuple.Create(reqTypeId, line.TDL_MATERIAL_TYPE_ID.Value), line.AMOUNT);
            }
            return pairs;
        }

        private void ProcessMety(HIS_EXP_MEST expMest, Dictionary<Tuple<long, long>, decimal> pairs, bool isApprove, List<string> errors)
        {
            long cabinetId = expMest.IMP_MEDI_STOCK_ID.Value;
            List<HIS_MEDI_STOCK_METY> stockMetys = new HisMediStockMetyGet().GetByMediStockId(cabinetId) ?? new List<HIS_MEDI_STOCK_METY>();
            Dictionary<long, HIS_MEDI_STOCK_METY> byType = stockMetys.GroupBy(o => o.MEDICINE_TYPE_ID).ToDictionary(g => g.Key, g => g.First());
            Dictionary<long, string> names = (HisMedicineTypeCFG.DATA ?? new List<HIS_MEDICINE_TYPE>()).GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First().MEDICINE_TYPE_NAME);

            Dictionary<long, decimal> increaseDic = new Dictionary<long, decimal>();
            Dictionary<long, decimal> decreaseDic = new Dictionary<long, decimal>();
            Dictionary<long, decimal> createDic = new Dictionary<long, decimal>();

            foreach (var pair in pairs)
            {
                HIS_MEDI_STOCK_METY a;
                if (!byType.TryGetValue(pair.Key.Item1, out a))
                {
                    continue;
                }
                HIS_MEDI_STOCK_METY b;
                bool hasB = byType.TryGetValue(pair.Key.Item2, out b);
                if (isApprove)
                {
                    AddAmount(decreaseDic, a.ID, pair.Value);
                    if (hasB)
                        AddAmount(increaseDic, b.ID, pair.Value);
                    else
                        AddAmount(createDic, pair.Key.Item2, pair.Value);
                }
                else
                {
                    AddAmount(increaseDic, a.ID, pair.Value);
                    if (hasB)
                        AddAmount(decreaseDic, b.ID, pair.Value);
                }
                this.logLines.Add(String.Format("{0} => {1}: {2}", GetName(names, pair.Key.Item1), GetName(names, pair.Key.Item2), pair.Value));
            }

            Dictionary<long, HIS_MEDI_STOCK_METY> byId = stockMetys.GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
            this.CheckOrCapDecrease(decreaseDic, id => byId[id].ALERT_MAX_IN_STOCK ?? 0, id => GetName(names, byId[id].MEDICINE_TYPE_ID), isApprove, errors);

            if (errors.Count > 0)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_CoSoTuTrucNhoHonSoLuongThayThe, String.Join("; ", errors));
                throw new Exception("Co so tu truc nho hon so luong duyet thay the");
            }

            if (decreaseDic.Count > 0 && !this.metyDecrease.Run(decreaseDic))
            {
                throw new Exception("metyDecrease. Ket thuc nghiep vu");
            }
            if (increaseDic.Count > 0 && !this.metyIncrease.Run(increaseDic))
            {
                throw new Exception("metyIncrease. Ket thuc nghiep vu");
            }
            if (createDic.Count > 0)
            {
                List<HIS_MEDI_STOCK_METY> createds = createDic.Select(o => new HIS_MEDI_STOCK_METY()
                {
                    MEDI_STOCK_ID = cabinetId,
                    MEDICINE_TYPE_ID = o.Key,
                    ALERT_MAX_IN_STOCK = o.Value,
                    EXP_MEDI_STOCK_ID = expMest.MEDI_STOCK_ID
                }).ToList();
                if (!this.metyCreate.CreateList(createds))
                {
                    throw new Exception("metyCreate. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessMaty(HIS_EXP_MEST expMest, Dictionary<Tuple<long, long>, decimal> pairs, bool isApprove, List<string> errors)
        {
            long cabinetId = expMest.IMP_MEDI_STOCK_ID.Value;
            List<HIS_MEDI_STOCK_MATY> stockMatys = new HisMediStockMatyGet().GetByMediStockId(cabinetId) ?? new List<HIS_MEDI_STOCK_MATY>();
            Dictionary<long, HIS_MEDI_STOCK_MATY> byType = stockMatys.GroupBy(o => o.MATERIAL_TYPE_ID).ToDictionary(g => g.Key, g => g.First());
            Dictionary<long, string> names = (HisMaterialTypeCFG.DATA ?? new List<HIS_MATERIAL_TYPE>()).GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First().MATERIAL_TYPE_NAME);

            Dictionary<long, decimal> increaseDic = new Dictionary<long, decimal>();
            Dictionary<long, decimal> decreaseDic = new Dictionary<long, decimal>();
            Dictionary<long, decimal> createDic = new Dictionary<long, decimal>();

            foreach (var pair in pairs)
            {
                HIS_MEDI_STOCK_MATY a;
                if (!byType.TryGetValue(pair.Key.Item1, out a))
                {
                    continue;
                }
                HIS_MEDI_STOCK_MATY b;
                bool hasB = byType.TryGetValue(pair.Key.Item2, out b);
                if (isApprove)
                {
                    AddAmount(decreaseDic, a.ID, pair.Value);
                    if (hasB)
                        AddAmount(increaseDic, b.ID, pair.Value);
                    else
                        AddAmount(createDic, pair.Key.Item2, pair.Value);
                }
                else
                {
                    AddAmount(increaseDic, a.ID, pair.Value);
                    if (hasB)
                        AddAmount(decreaseDic, b.ID, pair.Value);
                }
                this.logLines.Add(String.Format("{0} => {1}: {2}", GetName(names, pair.Key.Item1), GetName(names, pair.Key.Item2), pair.Value));
            }

            Dictionary<long, HIS_MEDI_STOCK_MATY> byId = stockMatys.GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
            this.CheckOrCapDecrease(decreaseDic, id => byId[id].ALERT_MAX_IN_STOCK ?? 0, id => GetName(names, byId[id].MATERIAL_TYPE_ID), isApprove, errors);

            if (errors.Count > 0)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_CoSoTuTrucNhoHonSoLuongThayThe, String.Join("; ", errors));
                throw new Exception("Co so tu truc nho hon so luong duyet thay the");
            }

            if (decreaseDic.Count > 0 && !this.matyDecrease.Run(decreaseDic))
            {
                throw new Exception("matyDecrease. Ket thuc nghiep vu");
            }
            if (increaseDic.Count > 0 && !this.matyIncrease.Run(increaseDic))
            {
                throw new Exception("matyIncrease. Ket thuc nghiep vu");
            }
            if (createDic.Count > 0)
            {
                List<HIS_MEDI_STOCK_MATY> createds = createDic.Select(o => new HIS_MEDI_STOCK_MATY()
                {
                    MEDI_STOCK_ID = cabinetId,
                    MATERIAL_TYPE_ID = o.Key,
                    ALERT_MAX_IN_STOCK = o.Value,
                    EXP_MEDI_STOCK_ID = expMest.MEDI_STOCK_ID
                }).ToList();
                if (!this.matyCreate.CreateList(createds))
                {
                    throw new Exception("matyCreate. Ket thuc nghiep vu");
                }
            }
        }

        /// <summary>
        /// Duyet: co so A nho hon so luong thay the thi bao loi (khong de am, chuyen dung 1:1 de huy duyet tra lai chinh xac).
        /// Huy duyet: co so B da bi sua nho hon so luong can tra thi chi giam B ve 0 (khong chan huy duyet).
        /// </summary>
        private void CheckOrCapDecrease(Dictionary<long, decimal> decreaseDic, Func<long, decimal> getCurrent, Func<long, string> getName, bool isApprove, List<string> errors)
        {
            foreach (long id in decreaseDic.Keys.ToList())
            {
                decimal current = getCurrent(id);
                if (decreaseDic[id] <= current)
                {
                    continue;
                }
                if (isApprove)
                {
                    errors.Add(String.Format("{0} ({1} < {2})", getName(id), current, decreaseDic[id]));
                }
                else if (current > 0)
                {
                    decreaseDic[id] = current;
                }
                else
                {
                    decreaseDic.Remove(id);
                }
            }
        }

        internal void WriteEventLog(HIS_EXP_MEST expMest, bool isApprove)
        {
            try
            {
                if (!IsNotNullOrEmpty(this.logLines) || !IsApplied(expMest))
                {
                    return;
                }
                V_HIS_MEDI_STOCK cabinet = HisMediStockCFG.DATA != null ? HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == expMest.IMP_MEDI_STOCK_ID.Value) : null;
                string cabinetName = cabinet != null ? cabinet.MEDI_STOCK_NAME : expMest.IMP_MEDI_STOCK_ID.Value.ToString();
                EventLog.Enum logEnum = isApprove ? EventLog.Enum.HisExpMest_ChuyenCoSoTuTrucDoDuyetThayThe : EventLog.Enum.HisExpMest_TraCoSoTuTrucDoHuyDuyetThayThe;
                new EventLogGenerator(logEnum, cabinetName, String.Join("; ", this.logLines)).ExpMestCode(expMest.EXP_MEST_CODE).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal void Rollback()
        {
            try
            {
                this.metyCreate.RollbackData();
                this.metyIncrease.Rollback();
                this.metyDecrease.Rollback();
                this.matyCreate.RollbackData();
                this.matyIncrease.Rollback();
                this.matyDecrease.Rollback();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static void AddAmount<TKey>(Dictionary<TKey, decimal> dic, TKey key, decimal amount)
        {
            decimal old;
            dic[key] = dic.TryGetValue(key, out old) ? old + amount : amount;
        }

        private static string GetName(Dictionary<long, string> names, long id)
        {
            string name;
            return names.TryGetValue(id, out name) ? name : id.ToString();
        }
    }
}
