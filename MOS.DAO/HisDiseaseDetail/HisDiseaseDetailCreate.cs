using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisDiseaseDetail
{
    partial class HisDiseaseDetailCreate : EntityBase
    {
        public HisDiseaseDetailCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL> bridgeDAO;

        public bool Create(HIS_DISEASE_DETAIL data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_DISEASE_DETAIL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
