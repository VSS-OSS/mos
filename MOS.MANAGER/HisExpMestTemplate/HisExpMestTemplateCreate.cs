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
    partial class HisExpMestTemplateCreate : BusinessBase
    {
        private HIS_EXP_MEST_TEMPLATE recentHisExpMestTemplate;

        internal HisExpMestTemplateCreate()
            : base()
        {

        }

        internal HisExpMestTemplateCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HisExpMestTemplateSDO data)
        {
            bool result = false;
            try
            {
                if (data == null || data.ExpMestTemplate == null || !(IsNotNullOrEmpty(data.EmteMedicineTypes) || IsNotNullOrEmpty(data.EmteMaterialTypes)))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMestTemplate_KhongCoDuLieuThuocVatTu);
                    throw new Exception("Du lieu ko hop le. Data null hoac (EmteMedicineTypes va EmteMaterialTypes rong)");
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
            valid = valid && checker.ExistsCode(data.ExpMestTemplate.EXP_MEST_TEMPLATE_CODE, null);
            valid = valid && this.ApplySharingMode(data.ExpMestTemplate);
            if (!valid || !DAOWorker.HisExpMestTemplateDAO.Create(data.ExpMestTemplate))
            {
                throw new Exception("Tao du lieu ExpMestTemplate that bai");
            }
            this.recentHisExpMestTemplate = data.ExpMestTemplate;
        }

        /// <summary>
        /// MOS owns DEPARTMENT_ID: the client only sends the IS_PUBLIC_IN_DEPARTMENT flag.
        /// On create the department is the one of the account doing the create.
        /// </summary>
        private bool ApplySharingMode(HIS_EXP_MEST_TEMPLATE data)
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

        /// <summary>
        /// Rollback du lieu
        /// </summary>
        /// <returns></returns>
        private void RollbackData()
        {
            this.RollbackDataMedicine();
            this.RollbackDataMaterial();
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
            resultData.EmteMedicineTypes = this.recentHisEmteMedicineTypes;
            resultData.EmteMaterialTypes = this.recentHisEmteMaterialTypes;
        }
    }
}
