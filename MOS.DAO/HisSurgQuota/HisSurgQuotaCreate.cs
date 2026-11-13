using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSurgQuota
{
    partial class HisSurgQuotaCreate : EntityBase
    {
        public HisSurgQuotaCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA>();
        }

        private BridgeDAO<HIS_SURG_QUOTA> bridgeDAO;

        public bool Create(HIS_SURG_QUOTA data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SURG_QUOTA> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
