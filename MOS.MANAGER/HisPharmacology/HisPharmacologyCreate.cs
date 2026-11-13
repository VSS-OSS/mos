using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPharmacology
{
    partial class HisPharmacologyCreate : BusinessBase
    {
		private List<HIS_PHARMACOLOGY> recentHisPharmacologys = new List<HIS_PHARMACOLOGY>();
		
        internal HisPharmacologyCreate()
            : base()
        {

        }

        internal HisPharmacologyCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PHARMACOLOGY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPharmacologyCheck checker = new HisPharmacologyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisPharmacologyDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPharmacology_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPharmacology that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisPharmacologys.Add(data);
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
		
		internal bool CreateList(List<HIS_PHARMACOLOGY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPharmacologyCheck checker = new HisPharmacologyCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisPharmacologyDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPharmacology_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPharmacology that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisPharmacologys.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisPharmacologys))
            {
                if (!DAOWorker.HisPharmacologyDAO.TruncateList(this.recentHisPharmacologys))
                {
                    LogSystem.Warn("Rollback du lieu HisPharmacology that bai, can kiem tra lai." + LogUtil.TraceData("recentHisPharmacologys", this.recentHisPharmacologys));
                }
				this.recentHisPharmacologys = null;
            }
        }
    }
}
