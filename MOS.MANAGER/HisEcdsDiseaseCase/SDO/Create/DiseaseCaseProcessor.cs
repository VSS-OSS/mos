using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Create
{
    /// <summary>Xu ly ban ghi cha (HIS_ECDS_DISEASE_CASE) - tao moi.</summary>
    class DiseaseCaseProcessor : BusinessBase
    {
        private HisEcdsDiseaseCaseCreate hisEcdsDiseaseCaseCreate;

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
            this.hisEcdsDiseaseCaseCreate = new HisEcdsDiseaseCaseCreate(param);
        }

        /// <summary>Tao moi ca benh. Sau khi tao, BridgeDAO da set ID/CREATE_TIME/CREATOR vao data.</summary>
        internal bool Run(HIS_ECDS_DISEASE_CASE data)
        {
            bool result = false;
            try
            {
                if (data != null)
                {
                    if (!this.hisEcdsDiseaseCaseCreate.Create(data))
                    {
                        throw new Exception("Tao HIS_ECDS_DISEASE_CASE that bai. Ket thuc nghiep vu");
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
                this.hisEcdsDiseaseCaseCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
