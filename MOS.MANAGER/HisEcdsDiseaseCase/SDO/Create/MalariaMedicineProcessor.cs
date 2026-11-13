using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEcdsMalariaMedicine;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Create
{
    /// <summary>Xu ly danh sach thuoc sot ret (con) - tao moi hang loat.</summary>
    class MalariaMedicineProcessor : BusinessBase
    {
        private HisEcdsMalariaMedicineCreate hisEcdsMalariaMedicineCreate;

        internal MalariaMedicineProcessor()
            : base()
        {
            this.Init();
        }

        internal MalariaMedicineProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisEcdsMalariaMedicineCreate = new HisEcdsMalariaMedicineCreate(param);
        }

        /// <summary>Gan FK = ecdsDiseaseCaseId roi tao moi. Danh sach rong van hop le.</summary>
        internal bool Run(long ecdsDiseaseCaseId, List<HIS_ECDS_MALARIA_MEDICINE> items)
        {
            bool result = false;
            try
            {
                items = items ?? new List<HIS_ECDS_MALARIA_MEDICINE>();
                items.ForEach(o => o.ECDS_DISEASE_CASE_ID = ecdsDiseaseCaseId);

                if (IsNotNullOrEmpty(items))
                {
                    if (!this.hisEcdsMalariaMedicineCreate.CreateList(items))
                    {
                        throw new Exception("Tao HIS_ECDS_MALARIA_MEDICINE that bai. Ket thuc nghiep vu");
                    }
                }
                result = true;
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
                this.hisEcdsMalariaMedicineCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
