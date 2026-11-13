using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMedicineTypeAcin
{
    class HisMedicineTypeAcinCreate : BusinessBase
    {
        private List<HIS_MEDICINE_TYPE_ACIN> recentMediTypeAcins = new List<HIS_MEDICINE_TYPE_ACIN>();
        internal HisMedicineTypeAcinCreate()
            : base()
        {

        }

        internal HisMedicineTypeAcinCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_MEDICINE_TYPE_ACIN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMedicineTypeAcinCheck checker = new HisMedicineTypeAcinCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    if (!DAOWorker.HisMedicineTypeAcinDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMedicineTypeAcin_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMedicineTypeAcin that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentMediTypeAcins.Add(data);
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

        internal bool CreateList(List<HIS_MEDICINE_TYPE_ACIN> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMedicineTypeAcinCheck checker = new HisMedicineTypeAcinCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisMedicineTypeAcinDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMedicineTypeAcin_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMedicineTypeAcin that bai." + LogUtil.TraceData("listData", string.Join(",",listData)));
                    }
                    this.recentMediTypeAcins.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentMediTypeAcins))
            {
                if (!DAOWorker.HisMedicineTypeAcinDAO.TruncateList(this.recentMediTypeAcins))
                {
                    LogSystem.Warn("Rollback du lieu HisMedicineTypeAcin that bai, can kiem tra lai." + LogUtil.TraceData("recentMediTypeAcins", this.recentMediTypeAcins));
                }
            }
        }
    }
}
