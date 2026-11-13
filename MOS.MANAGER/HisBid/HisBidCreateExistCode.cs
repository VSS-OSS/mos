using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBid
{
    partial class HisBidCreate : BusinessBase
    {
		private List<HIS_BID> recentHisBids = new List<HIS_BID>();
        private readonly Dictionary<string, Dictionary<string, List<string>>> batchCodeMap = new Dictionary<string, Dictionary<string, List<string>>>();

        internal HisBidCreate()
            : base()
        {

        }

        internal HisBidCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BID data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidCheck checker = new HisBidCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                //Bo kiem tra, vi thuc te voi cac vien tu thuc hien thau van co trung so thau qua cac nam khac nhau
                //valid = valid && checker.ExistsCode(data.BID_NUMBER, null);
                if (valid)
                {
                    CheckDuplicateBatchCode(data);
                    if (!DAOWorker.HisBidDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBid_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBid that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBids.Add(data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void CheckDuplicateBatchCode(HIS_BID data)
        {

            var errorList = new List<string>();

            if (data.HIS_BID_MEDICINE_TYPE != null)
            {
                foreach (var item in data.HIS_BID_MEDICINE_TYPE)
                {
                    AddToMap(item.BATCH_DIVISION_CODE, "THUOC", item.MEDICINE_TYPE_ID.ToString());
                }
            }

            if (data.HIS_BID_MATERIAL_TYPE != null)
            {
                foreach (var item in data.HIS_BID_MATERIAL_TYPE)
                {
                    AddToMap(item.BATCH_DIVISION_CODE, "VATTU", item.MATERIAL_TYPE_ID.ToString());
                }
            }

            if (data.HIS_BID_BLOOD_TYPE != null)
            {
                foreach (var item in data.HIS_BID_BLOOD_TYPE)
                {
                    AddToMap(item.BATCH_DIVISION_CODE, "MAU", item.BLOOD_TYPE_ID.ToString());
                }
            }

            foreach (var kv in batchCodeMap)
            {
                var batchCode = kv.Key;
                var categories = kv.Value;
                int total = categories.Values.Sum(x => x.Count);

                if (total > 1)
                {
                    var parts = categories.Select(c => string.Format("{0}: {1}", c.Key, string.Join(", ", c.Value)));

                    MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.HisBid_MAPHANLODUOCSUDUNG, string.Join("; ", parts));
                }
            }

            if (errorList.Any())
            {
                throw new Exception(string.Join(Environment.NewLine, errorList));
            }
        }

        void AddToMap(string batchCode, string category, string name)
        {
            if (string.IsNullOrWhiteSpace(batchCode)) return;

            if (!batchCodeMap.ContainsKey(batchCode))
                batchCodeMap[batchCode] = new Dictionary<string, List<string>>();

            if (!batchCodeMap[batchCode].ContainsKey(category))
                batchCodeMap[batchCode][category] = new List<string>();

            if (!batchCodeMap[batchCode][category].Contains(name))
                batchCodeMap[batchCode][category].Add(name);
        }

		internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisBids))
            {
                if (!DAOWorker.HisBidDAO.TruncateList(this.recentHisBids))
                {
                    LogSystem.Warn("Rollback du lieu HisBid that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBids", this.recentHisBids));
                }
            }
        }
    }
}
