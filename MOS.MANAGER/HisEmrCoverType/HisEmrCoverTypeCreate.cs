using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEmrCoverType
{
    partial class HisEmrCoverTypeCreate : BusinessBase
    {
		private List<HIS_EMR_COVER_TYPE> recentHisEmrCoverTypes = new List<HIS_EMR_COVER_TYPE>();
		
        internal HisEmrCoverTypeCreate()
            : base()
        {

        }

        internal HisEmrCoverTypeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_EMR_COVER_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisEmrCoverTypeCheck checker = new HisEmrCoverTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    this.SetIdByTag(data, null);
					if (!DAOWorker.HisEmrCoverTypeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEmrCoverType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisEmrCoverType that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisEmrCoverTypes.Add(data);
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

        /// <summary>
        /// May tram va phan mem EMR gui so dinh danh (EMR_COVER_TYPE_TAG) vao EMR_COVER_TYPE_ID cua ho so, cot co khoa ngoai toi ID
        /// cua loai vo => loai vo moi lay ID bang so dinh danh. So dinh danh da la ID cua dong khac (vo dung chung phieu, vd 79 -> 16)
        /// hoac khong co so dinh danh thi de trigger cap ID nhu cu.
        /// </summary>
        private void SetIdByTag(HIS_EMR_COVER_TYPE data, HashSet<long> usedIds)
        {
            if (data == null || !data.EMR_COVER_TYPE_TAG.HasValue || data.EMR_COVER_TYPE_TAG.Value <= 0)
            {
                return;
            }
            long id = data.EMR_COVER_TYPE_TAG.Value;
            if ((usedIds != null && usedIds.Contains(id)) || new HisEmrCoverTypeGet(param).GetById(id) != null)
            {
                return;
            }
            data.ID = id;
            if (usedIds != null)
            {
                usedIds.Add(id);
            }
        }

		internal bool CreateList(List<HIS_EMR_COVER_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisEmrCoverTypeCheck checker = new HisEmrCoverTypeCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    HashSet<long> usedIds = new HashSet<long>();
                    foreach (var data in listData)
                    {
                        this.SetIdByTag(data, usedIds);
                    }
                    if (!DAOWorker.HisEmrCoverTypeDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEmrCoverType_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisEmrCoverType that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisEmrCoverTypes.AddRange(listData);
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
		
		internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisEmrCoverTypes))
            {
                if (!DAOWorker.HisEmrCoverTypeDAO.TruncateList(this.recentHisEmrCoverTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisEmrCoverType that bai, can kiem tra lai." + LogUtil.TraceData("recentHisEmrCoverTypes", this.recentHisEmrCoverTypes));
                }
				this.recentHisEmrCoverTypes = null;
            }
        }
    }
}
