using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using System;

namespace MOS.MANAGER.HisDepartmentTran
{
    class HisDepartmentTranLock : BusinessBase
    {
        internal HisDepartmentTranLock()
            : base()
        {

        }

        internal HisDepartmentTranLock(CommonParam paramLock)
            : base(paramLock)
        {

        }

        internal bool ChangeLock(HIS_DEPARTMENT_TRAN data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(data.ID);
                if (valid)
                {
                    data = new HisDepartmentTranGet().GetById(data.ID);
                    if (data != null)
                    {
                        if (data.IS_ACTIVE.HasValue && data.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                        {
                            data.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE;
                        }
                        else
                        {
                            data.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        }
                        result = DAOWorker.HisDepartmentTranDAO.Update(data);

                        string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                        string log = string.Format("{0} - {1}", loginname, username);
                        if (data.IS_ACTIVE.HasValue && data.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                        {
                            new EventLogGenerator(EventLog.Enum.HisDepartmentTran_MoKhoaThongTinChuyenKhoa, log).Run();
                        }
                        else
                        {
                            new EventLogGenerator(EventLog.Enum.HisDepartmentTran_KhoaThongTinChuyenKhoa, log).Run();
                        }
                    }
                    else
                    {
                        BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    }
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
