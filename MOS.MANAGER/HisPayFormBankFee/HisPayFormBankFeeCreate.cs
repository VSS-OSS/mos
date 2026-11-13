using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPayFormBankFee
{
    partial class HisPayFormBankFeeCreate : BusinessBase
    {
		private List<HIS_PAY_FORM_BANK_FEE> recentHisPayFormBankFees = new List<HIS_PAY_FORM_BANK_FEE>();
		
        internal HisPayFormBankFeeCreate()
            : base()
        {

        }

        internal HisPayFormBankFeeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PAY_FORM_BANK_FEE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPayFormBankFeeCheck checker = new HisPayFormBankFeeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisPayFormBankFeeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPayFormBankFee_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPayFormBankFee that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisPayFormBankFees.Add(data);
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
		
		internal bool CreateList(List<HIS_PAY_FORM_BANK_FEE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPayFormBankFeeCheck checker = new HisPayFormBankFeeCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisPayFormBankFeeDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPayFormBankFee_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPayFormBankFee that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisPayFormBankFees.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisPayFormBankFees))
            {
                if (!DAOWorker.HisPayFormBankFeeDAO.TruncateList(this.recentHisPayFormBankFees))
                {
                    LogSystem.Warn("Rollback du lieu HisPayFormBankFee that bai, can kiem tra lai." + LogUtil.TraceData("recentHisPayFormBankFees", this.recentHisPayFormBankFees));
                }
				this.recentHisPayFormBankFees = null;
            }
        }
    }
}
