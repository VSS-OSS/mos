using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Update
{
    /// <summary>Xu ly ban ghi cha (HIS_ECDS_DISEASE_CASE) - cap nhat.</summary>
    class DiseaseCaseProcessor : BusinessBase
    {
        private HisEcdsDiseaseCaseUpdate hisEcdsDiseaseCaseUpdate;

        internal DiseaseCaseProcessor()
            : base()
        {
            this.Init();
        }

        internal DiseaseCaseProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisEcdsDiseaseCaseUpdate = new HisEcdsDiseaseCaseUpdate(param);
        }

        /// <summary>
        /// Cap nhat ca benh. Sub-operation Update tu kiem tra VerifyId + IsUnLock
        /// va giu anh truoc-khi-sua de RollbackData.
        /// </summary>
        internal bool Run(HIS_ECDS_DISEASE_CASE data)
        {
            bool result = false;
            try
            {
                if (data != null)
                {
                    if (!this.hisEcdsDiseaseCaseUpdate.Update(data))
                    {
                        throw new Exception("Cap nhat HIS_ECDS_DISEASE_CASE that bai. Ket thuc nghiep vu");
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            try
            {
                this.hisEcdsDiseaseCaseUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
