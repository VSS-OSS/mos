using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceTesa
{
    partial class HisServiceTesaCreate : BusinessBase
    {
		private List<HIS_SERVICE_TESA> recentHisServiceTesas = new List<HIS_SERVICE_TESA>();
		
        internal HisServiceTesaCreate()
            : base()
        {

        }

        internal HisServiceTesaCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERVICE_TESA data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceTesaCheck checker = new HisServiceTesaCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisServiceTesaDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceTesa_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceTesa that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisServiceTesas.Add(data);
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
		
		internal bool CreateList(List<HIS_SERVICE_TESA> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceTesaCheck checker = new HisServiceTesaCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisServiceTesaDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceTesa_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceTesa that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisServiceTesas.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisServiceTesas))
            {
                if (!DAOWorker.HisServiceTesaDAO.TruncateList(this.recentHisServiceTesas))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceTesa that bai, can kiem tra lai." + LogUtil.TraceData("recentHisServiceTesas", this.recentHisServiceTesas));
                }
				this.recentHisServiceTesas = null;
            }
        }
    }
}
