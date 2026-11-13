using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisConsultPackage;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceConsult.UpdateWithPackage
{
    /// <summary>
    /// Cap nhat hoi chan (HIS_SERVICE_CONSULT) kem danh sach goi (HIS_CONSULT_PACKAGE) trong 1 lan goi.
    /// Tach phan goi long trong payload ra xu ly rieng: update header consult, xoa het goi cu cua consult
    /// roi tao moi theo danh sach gui len (xu ly theo kieu "kip thuc hien" trong PTTT).
    /// </summary>
    class HisServiceConsultUpdateWithPackage : BusinessBase
    {
        private HisServiceConsultUpdate hisServiceConsultUpdate;
        private HisConsultPackageCreate hisConsultPackageCreate;
        private HisConsultPackageTruncate hisConsultPackageTruncate;

        // Danh sach goi cu da bi xoa - giu lai de phuc hoi khi rollback
        private List<HIS_CONSULT_PACKAGE> deletedPackages = new List<HIS_CONSULT_PACKAGE>();
        // Danh sach goi vua tao moi - tra ve cho client
        private List<HIS_CONSULT_PACKAGE> recentPackages = new List<HIS_CONSULT_PACKAGE>();

        internal HisServiceConsultUpdateWithPackage()
            : base()
        {
            this.Init();
        }

        internal HisServiceConsultUpdateWithPackage(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceConsultUpdate = new HisServiceConsultUpdate(param);
            this.hisConsultPackageCreate = new HisConsultPackageCreate(param);
            this.hisConsultPackageTruncate = new HisConsultPackageTruncate(param);
        }

        internal bool Run(HIS_SERVICE_CONSULT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsGreaterThanZero(data.ID);

                if (valid)
                {
                    // Tach phan goi long trong payload ra de xu ly rieng
                    List<HIS_CONSULT_PACKAGE> packages = data.HIS_CONSULT_PACKAGE != null
                        ? data.HIS_CONSULT_PACKAGE.ToList()
                        : new List<HIS_CONSULT_PACKAGE>();
                    data.HIS_CONSULT_PACKAGE = null;

                    this.ProcessConsult(data);
                    this.ProcessDeleteOldPackages(data.ID);
                    this.ProcessCreatePackages(data.ID, packages);

                    data.HIS_CONSULT_PACKAGE = this.recentPackages;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Cap nhat header hoi chan
        /// </summary>
        private void ProcessConsult(HIS_SERVICE_CONSULT data)
        {
            if (!this.hisServiceConsultUpdate.Update(data))
            {
                throw new Exception("hisServiceConsultUpdate. Cap nhat thong tin hoi chan that bai." + LogUtil.TraceData("Consult", data));
            }
        }

        /// <summary>
        /// Xoa het cac goi cu dang gan voi hoi chan
        /// </summary>
        private void ProcessDeleteOldPackages(long serviceConsultId)
        {
            HisConsultPackageFilterQuery filter = new HisConsultPackageFilterQuery();
            filter.SERVICE_CONSULT_ID = serviceConsultId;
            List<HIS_CONSULT_PACKAGE> oldPackages = new HisConsultPackageGet(param).Get(filter);
            if (IsNotNullOrEmpty(oldPackages))
            {
                if (!this.hisConsultPackageTruncate.TruncateList(oldPackages))
                {
                    throw new Exception("hisConsultPackageTruncate. Xoa goi cu cua hoi chan that bai." + LogUtil.TraceData("oldPackages", oldPackages));
                }
                this.deletedPackages.AddRange(oldPackages);
            }
        }

        /// <summary>
        /// Tao moi cac goi theo danh sach gui len
        /// </summary>
        private void ProcessCreatePackages(long serviceConsultId, List<HIS_CONSULT_PACKAGE> packages)
        {
            if (IsNotNullOrEmpty(packages))
            {
                foreach (var package in packages)
                {
                    package.ID = 0;
                    package.SERVICE_CONSULT_ID = serviceConsultId;
                }
                if (!this.hisConsultPackageCreate.CreateList(packages))
                {
                    throw new Exception("hisConsultPackageCreate. Tao moi goi cho hoi chan that bai." + LogUtil.TraceData("packages", packages));
                }
                this.recentPackages.AddRange(packages);
            }
        }

        private void Rollback()
        {
            try
            {
                // Xoa cac goi vua tao moi va tra lai header consult cu
                this.hisConsultPackageCreate.RollbackData();
                this.hisServiceConsultUpdate.RollbackData();

                // Tao lai cac goi cu da bi xoa
                if (IsNotNullOrEmpty(this.deletedPackages))
                {
                    foreach (var package in this.deletedPackages)
                    {
                        package.ID = 0;
                    }
                    if (!new HisConsultPackageCreate(param).CreateList(this.deletedPackages))
                    {
                        LogSystem.Warn("Rollback du lieu HisConsultPackage that bai, can kiem tra lai." + LogUtil.TraceData("deletedPackages", this.deletedPackages));
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
