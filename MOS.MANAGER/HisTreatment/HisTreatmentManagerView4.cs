using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisMediRecordBorrow;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment
{
    public partial class HisTreatmentManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_TREATMENT_4>> GetView4(HisTreatmentView4FilterQuery filter)
        {
            ApiResultObject<List<V_HIS_TREATMENT_4>> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_TREATMENT_4> resultData = null;
                if (valid)
                {
                    HIS_BRANCH branch = new TokenManager().GetBranch();
                    if (HisBranchCFG.IS_ISOLATION && branch != null)
                    {
                        filter.BRANCH_ID = branch.ID;
                    }
                    filter.IS_RESTRICTED_KSK = HisKskContractCFG.RESTRICTED_ACCESSING;

                    // [vCong21891] GP1 + GP4: Chan tim kiem ho so theo luu tru va khoa
                    {
                        int cfgStored = ConfigUtil.GetIntConfig(
                            "MOS.HIS_TREATMENT.RESTRICT_SEARCH_STORED_RECORD");
                        int cfgOtherDept = ConfigUtil.GetIntConfig(
                            "MOS.HIS_TREATMENT.RESTRICT_SEARCH_OTHER_DEPARTMENT");

                        if (cfgStored == 1 || cfgOtherDept == 1)
                        {
                            bool isAdmin = HisEmployeeUtil.IsAdmin();

                            if (!isAdmin)
                            {
                                if (cfgStored == 1)
                                    filter.IS_RESTRICT_STORED_RECORD = true;
                                if (cfgOtherDept == 1)
                                    filter.IS_RESTRICT_OTHER_DEPARTMENT = true;

                                List<WorkPlaceSDO> workPlaces = TokenManager.GetWorkPlaceList();
                                if (workPlaces != null && workPlaces.Count > 0)
                                {
                                    filter.CURRENT_DEPARTMENT_ID = workPlaces[0].DepartmentId;
                                }

                                if (cfgStored == 1)
                                {
                                    long now = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
                                    long currentDeptId = filter.CURRENT_DEPARTMENT_ID ?? 0;

                                    HisMediRecordBorrowFilterQuery borrowFilter = new HisMediRecordBorrowFilterQuery();
                                    string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                                    borrowFilter.BORROW_LOGINNAME__EXACT = loginName;
                                    borrowFilter.IS_RECEIVE = false;
                                    var borrows = new HisMediRecordBorrowGet(param).Get(borrowFilter);

                                    if (borrows != null)
                                    {
                                        filter.ALLOWED_MEDI_RECORD_IDs = borrows
                                            .Where(b =>
                                                b.APPOINTMENT_TIME.HasValue
                                                && b.APPOINTMENT_TIME.Value > now
                                                && (b.DEPARTMENT_ID <= 0
                                                    || b.DEPARTMENT_ID == currentDeptId))
                                            .Select(b => b.MEDI_RECORD_ID)
                                            .Distinct().ToList();
                                    }
                                    else
                                    {
                                        filter.ALLOWED_MEDI_RECORD_IDs = new List<long>();
                                    }
                                }
                            }
                        }
                    }

                    resultData = new HisTreatmentGet(param).GetView4(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
