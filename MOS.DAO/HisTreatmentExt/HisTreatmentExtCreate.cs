using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentExt
{
    partial class HisTreatmentExtCreate : EntityBase
    {
        public HisTreatmentExtCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_EXT>();
        }

        private BridgeDAO<HIS_TREATMENT_EXT> bridgeDAO;

        public bool Create(HIS_TREATMENT_EXT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TREATMENT_EXT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
