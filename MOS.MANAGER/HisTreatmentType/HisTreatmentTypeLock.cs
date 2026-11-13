using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;

namespace MOS.MANAGER.HisTreatmentType
{
    partial class HisTreatmentTypeLock : BusinessBase
    {
        internal HisTreatmentTypeLock()
            : base()
        {

        }

        internal HisTreatmentTypeLock(CommonParam paramLock)
            : base(paramLock)
        {

        }

        internal bool ChangeLock(HIS_TREATMENT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT_TYPE raw = null;
                //phai truyen param vao checker, neu khong cac bug code/message do checker sinh ra se bi mat
                HisTreatmentTypeCheck checker = new HisTreatmentTypeCheck(param);
                valid = valid && checker.VerifyId(data.ID, ref raw);
                if (valid && raw != null)
                {
                    //chi khi dang o trang thai "dang dung" moi la chieu KHOA; "da khoa" HOAC rong deu la chieu MO KHOA
                    bool isLocking = raw.IS_ACTIVE.HasValue && raw.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;

                    //khong cho khoa dien dieu tri goc, nhung van cho mo khoa
                    if (isLocking)
                    {
                        valid = valid && checker.IsNotSystemTreatmentType(raw.ID);
                    }

                    if (valid)
                    {
                        raw.IS_ACTIVE = isLocking
                            ? IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE
                            : IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        result = DAOWorker.HisTreatmentTypeDAO.Update(raw);
                        if (result) data.IS_ACTIVE = raw.IS_ACTIVE;
                    }
                }
                else if (!param.HasException && param.BugCodes.Count <= 0 && param.Messages.Count <= 0)
                {
                    //chi dat ma loi chung khi chua co ly do cu the nao duoc ghi nhan, tranh de len message cua checker
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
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
    }
}
