using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisConsultPackage
{
    partial class HisConsultPackageUpdate : BusinessBase
    {
		private List<HIS_CONSULT_PACKAGE> beforeUpdateHisConsultPackages = new List<HIS_CONSULT_PACKAGE>();
		
        internal HisConsultPackageUpdate()
            : base()
        {

        }

        internal HisConsultPackageUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_CONSULT_PACKAGE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultPackageCheck checker = new HisConsultPackageCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_CONSULT_PACKAGE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.CONSULT_PACKAGE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisConsultPackageDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultPackage_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisConsultPackage that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisConsultPackages.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_CONSULT_PACKAGE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultPackageCheck checker = new HisConsultPackageCheck(param);
                List<HIS_CONSULT_PACKAGE> listRaw = new List<HIS_CONSULT_PACKAGE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CONSULT_PACKAGE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisConsultPackageDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultPackage_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisConsultPackage that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisConsultPackages.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisConsultPackages))
            {
                if (!DAOWorker.HisConsultPackageDAO.UpdateList(this.beforeUpdateHisConsultPackages))
                {
                    LogSystem.Warn("Rollback du lieu HisConsultPackage that bai, can kiem tra lai." + LogUtil.TraceData("HisConsultPackages", this.beforeUpdateHisConsultPackages));
                }
				this.beforeUpdateHisConsultPackages = null;
            }
        }
    }
}
