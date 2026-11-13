using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisRoom;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExecuteRoom
{
    class HisExecuteRoomPauseEnclitic : BusinessBase
    {
        internal HisExecuteRoomPauseEnclitic()
            : base()
        {

        }

        internal HisExecuteRoomPauseEnclitic(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool PauseEnclitic(HisExecuteRoomPauseEncliticSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisExecuteRoomCheck checker = new HisExecuteRoomCheck();
                HIS_EXECUTE_ROOM exeRoom = null;
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyId(data.Id.Value, ref exeRoom);
                if (valid)
                {
                    exeRoom.IS_PAUSE_ENCLITIC = data.IsPauseEnclitic.Value;
                    if (!DAOWorker.HisExecuteRoomDAO.Update(exeRoom))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.CapNhatThatBai);
                        throw new Exception("Cap nhat that bai " + data.Id.Value);
                    }
                    HisExecuteRoomCFG.Reload();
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
    }
}
