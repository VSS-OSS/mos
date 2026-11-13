using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultCreate : EntityBase
    {
        public HisDiseaseDetailResultCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DISEASE_DETAIL_RESULT>();
        }

        private BridgeDAO<HIS_DISEASE_DETAIL_RESULT> bridgeDAO;

        public bool Create(HIS_DISEASE_DETAIL_RESULT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
