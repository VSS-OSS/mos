using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestFile
{
    partial class HisSupportRequestFileCreate : BusinessBase
    {
		private List<HIS_SUPPORT_REQUEST_FILE> recentHisSupportRequestFiles = new List<HIS_SUPPORT_REQUEST_FILE>();
		
        internal HisSupportRequestFileCreate()
            : base()
        {

        }

        internal HisSupportRequestFileCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SUPPORT_REQUEST_FILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestFileCheck checker = new HisSupportRequestFileCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSupportRequestFileDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestFile_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupportRequestFile that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSupportRequestFiles.Add(data);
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
		
		internal bool CreateList(List<HIS_SUPPORT_REQUEST_FILE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestFileCheck checker = new HisSupportRequestFileCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSupportRequestFileDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSupportRequestFile_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSupportRequestFile that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSupportRequestFiles.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSupportRequestFiles))
            {
                if (!DAOWorker.HisSupportRequestFileDAO.TruncateList(this.recentHisSupportRequestFiles))
                {
                    LogSystem.Warn("Rollback du lieu HisSupportRequestFile that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSupportRequestFiles", this.recentHisSupportRequestFiles));
                }
				this.recentHisSupportRequestFiles = null;
            }
        }
    }
}
