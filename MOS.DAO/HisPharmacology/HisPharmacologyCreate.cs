using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisPharmacology
{
    partial class HisPharmacologyCreate : EntityBase
    {
        public HisPharmacologyCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PHARMACOLOGY>();
        }

        private BridgeDAO<HIS_PHARMACOLOGY> bridgeDAO;

        public bool Create(HIS_PHARMACOLOGY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PHARMACOLOGY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
