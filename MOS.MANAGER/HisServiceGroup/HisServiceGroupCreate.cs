using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceGroup
{
    class HisServiceGroupCreate : BusinessBase
    {
        internal HisServiceGroupCreate()
            : base()
        {

        }

        internal HisServiceGroupCreate(Inventec.Core.CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERVICE_GROUP data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceGroupCheck checker = new HisServiceGroupCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.SERVICE_GROUP_CODE, null);
                valid = valid && this.ApplySharingMode(data);
                if (valid)
                {
                    result = DAOWorker.HisServiceGroupDAO.Create(data);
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

        /// <summary>
        /// MOS owns DEPARTMENT_ID: the client only sends the IS_PUBLIC_IN_DEPARTMENT flag.
        /// On create the department is the one of the account doing the create.
        /// </summary>
        private bool ApplySharingMode(HIS_SERVICE_GROUP data)
        {
            Nullable<short> isPublic = data.IS_PUBLIC;
            Nullable<short> isPublicInDepartment = data.IS_PUBLIC_IN_DEPARTMENT;
            Nullable<long> departmentId = data.DEPARTMENT_ID;

            bool valid = MOS.MANAGER.HisEmployee.HisEmployeeUtil.ApplyPublicInDepartment(
                ref isPublic, ref isPublicInDepartment, ref departmentId, null);

            if (!valid)
            {
                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisEmployee_TaiKhoanChuaKhaiBaoKhoa);
                return false;
            }

            data.IS_PUBLIC = isPublic;
            data.IS_PUBLIC_IN_DEPARTMENT = isPublicInDepartment;
            data.DEPARTMENT_ID = departmentId;
            return true;
        }
    }
}
