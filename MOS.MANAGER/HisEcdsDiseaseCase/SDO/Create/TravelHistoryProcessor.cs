using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEcdsTravelHistory;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Create
{
    /// <summary>Xu ly danh sach lich su di chuyen (con) - tao moi hang loat.</summary>
    class TravelHistoryProcessor : BusinessBase
    {
        private HisEcdsTravelHistoryCreate hisEcdsTravelHistoryCreate;

        internal TravelHistoryProcessor()
            : base()
        {
            this.Init();
        }

        internal TravelHistoryProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisEcdsTravelHistoryCreate = new HisEcdsTravelHistoryCreate(param);
        }

        /// <summary>Gan FK = ecdsDiseaseCaseId roi tao moi. Danh sach rong van hop le.</summary>
        internal bool Run(long ecdsDiseaseCaseId, List<HIS_ECDS_TRAVEL_HISTORY> items)
        {
            bool result = false;
            try
            {
                items = items ?? new List<HIS_ECDS_TRAVEL_HISTORY>();
                items.ForEach(o => o.ECDS_DISEASE_CASE_ID = ecdsDiseaseCaseId);

                if (IsNotNullOrEmpty(items))
                {
                    if (!this.hisEcdsTravelHistoryCreate.CreateList(items))
                    {
                        throw new Exception("Tao HIS_ECDS_TRAVEL_HISTORY that bai. Ket thuc nghiep vu");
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
                this.hisEcdsTravelHistoryCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
