using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyCreate : BusinessBase
    {
		private List<HIS_ANCILLARY_SERV_PATY> recentHisAncillaryServPatys = new List<HIS_ANCILLARY_SERV_PATY>();
		
        internal HisAncillaryServPatyCreate()
            : base()
        {

        }

        internal HisAncillaryServPatyCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_ANCILLARY_SERV_PATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAncillaryServPatyCheck checker = new HisAncillaryServPatyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisAncillaryServPatyDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAncillaryServPaty_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAncillaryServPaty that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisAncillaryServPatys.Add(data);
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
		
		internal bool CreateList(List<HIS_ANCILLARY_SERV_PATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAncillaryServPatyCheck checker = new HisAncillaryServPatyCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisAncillaryServPatyDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAncillaryServPaty_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAncillaryServPaty that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisAncillaryServPatys.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisAncillaryServPatys))
            {
                if (!DAOWorker.HisAncillaryServPatyDAO.TruncateList(this.recentHisAncillaryServPatys))
                {
                    LogSystem.Warn("Rollback du lieu HisAncillaryServPaty that bai, can kiem tra lai." + LogUtil.TraceData("recentHisAncillaryServPatys", this.recentHisAncillaryServPatys));
                }
				this.recentHisAncillaryServPatys = null;
            }
        }
    }
}
