using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceGroup
{
    class HisServiceGroupUpdate : BusinessBase
    {
        internal HisServiceGroupUpdate()
            : base()
        {

        }

        internal HisServiceGroupUpdate(Inventec.Core.CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERVICE_GROUP data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceGroupCheck checker = new HisServiceGroupCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && IsGreaterThanZero(data.ID);
                valid = valid && checker.IsUnLock(data.ID);
                valid = valid && checker.ExistsCode(data.SERVICE_GROUP_CODE, data.ID);
                valid = valid && this.ApplySharingMode(data);
                if (valid)
                {
                    result = DAOWorker.HisServiceGroupDAO.Update(data);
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

        internal bool UpdateList(List<HIS_SERVICE_GROUP> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceGroupCheck checker = new HisServiceGroupCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
                    valid = valid && checker.ExistsCode(data.SERVICE_GROUP_CODE, data.ID);
                    valid = valid && this.ApplySharingMode(data);
                }
                if (valid)
                {
                    result = DAOWorker.HisServiceGroupDAO.UpdateList(listData);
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
        /// The department is the current one of the record creator, read from the stored row so a
        /// client cannot share a sample into a department by sending another CREATOR.
        /// </summary>
        private bool ApplySharingMode(HIS_SERVICE_GROUP data)
        {
            HIS_SERVICE_GROUP stored = new HisServiceGroupGet(param).GetById(data.ID);
            string owner = stored != null ? stored.CREATOR : null;

            Nullable<short> isPublic = data.IS_PUBLIC;
            Nullable<short> isPublicInDepartment = data.IS_PUBLIC_IN_DEPARTMENT;
            Nullable<long> departmentId = data.DEPARTMENT_ID;

            bool valid = MOS.MANAGER.HisEmployee.HisEmployeeUtil.ApplyPublicInDepartment(
                ref isPublic, ref isPublicInDepartment, ref departmentId, owner);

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
