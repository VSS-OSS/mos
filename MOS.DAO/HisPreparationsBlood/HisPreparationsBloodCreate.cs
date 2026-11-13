using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisPreparationsBlood
{
    partial class HisPreparationsBloodCreate : EntityBase
    {
        public HisPreparationsBloodCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PREPARATIONS_BLOOD>();
        }

        private BridgeDAO<HIS_PREPARATIONS_BLOOD> bridgeDAO;

        public bool Create(HIS_PREPARATIONS_BLOOD data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PREPARATIONS_BLOOD> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
