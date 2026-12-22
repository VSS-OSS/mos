using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEmteMedicineType;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMestTemplate
{
    partial class HisExpMestTemplateUpdate : BusinessBase
    {
        private HIS_EXP_MEST_TEMPLATE recentHisExpMestTemplate;

        internal HisExpMestTemplateUpdate()
            : base()
        {

        }

        internal HisExpMestTemplateUpdate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Update(HisExpMestTemplateSDO data)
        {
            bool result = false;
            try
            {
                if (data == null || data.ExpMestTemplate == null || (!IsNotNullOrEmpty(data.EmteMedicineTypes) && !IsNotNullOrEmpty(data.EmteMaterialTypes)))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMestTemplate_KhongCoDuLieuThuocVatTu);
                    throw new Exception("Du lieu ko hop le. Data null hoac EmteMedicineTypes rong");
                }
                this.ProcessExpMestTemplate(data);
                this.ProcessEmteMedicineType(data);
                this.ProcessEmteMaterialType(data);
                this.PassResult(data);
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                data = null;
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Xu ly du lieu template
        /// </summary>
        private void ProcessExpMestTemplate(HisExpMestTemplateSDO data)
        {
            bool valid = true;
            HisExpMestTemplateCheck checker = new HisExpMestTemplateCheck(param);
            valid = valid && checker.VerifyRequireField(data.ExpMestTemplate);
            valid = valid && IsGreaterThanZero(data.ExpMestTemplate.ID);
            valid = valid && checker.IsUnLock(data.ExpMestTemplate.ID);
            valid = valid && checker.ExistsCode(data.ExpMestTemplate.EXP_MEST_TEMPLATE_CODE, data.ExpMestTemplate.ID);
            valid = valid && this.ApplySharingMode(data.ExpMestTemplate);

            if (!valid || !DAOWorker.HisExpMestTemplateDAO.Update(data.ExpMestTemplate))
            {
                throw new Exception("Update du lieu ExpMestTemplate that bai");
            }
            this.recentHisExpMestTemplate = data.ExpMestTemplate;
        }

        /// <summary>
        /// MOS owns DEPARTMENT_ID: the client only sends the IS_PUBLIC_IN_DEPARTMENT flag.
        /// The department is the current one of the record creator, read from the stored row so a
        /// client cannot share a sample into a department by sending another CREATOR.
        /// </summary>
        private bool ApplySharingMode(HIS_EXP_MEST_TEMPLATE data)
        {
            HIS_EXP_MEST_TEMPLATE stored = new HisExpMestTemplateGet(param).GetById(data.ID);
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

        /// <summary>
        /// Rollback du lieu
        /// </summary>
        /// <returns></returns>
        private void RollbackData()
        {
            this.RollbackDataMaterial();
            this.RollbackDataMedicine();
            if (this.recentHisExpMestTemplate != null)
            {
                if (!new HisExpMestTemplateTruncate(param).Truncate(this.recentHisExpMestTemplate.ID))
                {
                    LogSystem.Warn("Rollback thong tin HisExpMestTemplate that bai. Can kiem tra lai log.");
                }
                this.recentHisExpMestTemplate = null;
            }
        }

        /// <summary>
        /// Truyen ket qua thong qua bien "data"
        /// </summary>
        /// <param name="data"></param>
        private void PassResult(HisExpMestTemplateSDO resultData)
        {
            resultData = new HisExpMestTemplateSDO();
            resultData.ExpMestTemplate = this.recentHisExpMestTemplate;

            if (this.recentHisEmteMedicineTypes != null)
            {
                resultData.EmteMedicineTypes = this.recentHisEmteMedicineTypes;
            }
        }
    }
}
