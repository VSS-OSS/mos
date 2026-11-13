using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSereServViex
{
    partial class HisSereServViexCreate : EntityBase
    {
        public HisSereServViexCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_VIEX>();
        }

        private BridgeDAO<HIS_SERE_SERV_VIEX> bridgeDAO;

        public bool Create(HIS_SERE_SERV_VIEX data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERE_SERV_VIEX> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
