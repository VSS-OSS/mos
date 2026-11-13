using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsMapping
{
    partial class HisMimsMappingCreate : EntityBase
    {
        public HisMimsMappingCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_MAPPING>();
        }

        private BridgeDAO<HIS_MIMS_MAPPING> bridgeDAO;

        public bool Create(HIS_MIMS_MAPPING data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_MIMS_MAPPING> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
