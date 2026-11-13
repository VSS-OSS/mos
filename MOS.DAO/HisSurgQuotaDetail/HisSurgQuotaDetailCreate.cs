using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailCreate : EntityBase
    {
        public HisSurgQuotaDetailCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA_DETAIL>();
        }

        private BridgeDAO<HIS_SURG_QUOTA_DETAIL> bridgeDAO;

        public bool Create(HIS_SURG_QUOTA_DETAIL data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SURG_QUOTA_DETAIL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
