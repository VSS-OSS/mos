using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPayFormBankFee
{
    partial class HisPayFormBankFeeUpdate : BusinessBase
    {
		private List<HIS_PAY_FORM_BANK_FEE> beforeUpdateHisPayFormBankFees = new List<HIS_PAY_FORM_BANK_FEE>();
		
        internal HisPayFormBankFeeUpdate()
            : base()
        {

        }

        internal HisPayFormBankFeeUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PAY_FORM_BANK_FEE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPayFormBankFeeCheck checker = new HisPayFormBankFeeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PAY_FORM_BANK_FEE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PAY_FORM_BANK_FEE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisPayFormBankFeeDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPayFormBankFee_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPayFormBankFee that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisPayFormBankFees.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PAY_FORM_BANK_FEE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPayFormBankFeeCheck checker = new HisPayFormBankFeeCheck(param);
                List<HIS_PAY_FORM_BANK_FEE> listRaw = new List<HIS_PAY_FORM_BANK_FEE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PAY_FORM_BANK_FEE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisPayFormBankFeeDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPayFormBankFee_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPayFormBankFee that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisPayFormBankFees.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisPayFormBankFees))
            {
                if (!DAOWorker.HisPayFormBankFeeDAO.UpdateList(this.beforeUpdateHisPayFormBankFees))
                {
                    LogSystem.Warn("Rollback du lieu HisPayFormBankFee that bai, can kiem tra lai." + LogUtil.TraceData("HisPayFormBankFees", this.beforeUpdateHisPayFormBankFees));
                }
				this.beforeUpdateHisPayFormBankFees = null;
            }
        }
    }
}
