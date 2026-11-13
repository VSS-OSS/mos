using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSereServViex
{
    partial class HisSereServViexCheck : EntityBase
    {
        public HisSereServViexCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_VIEX>();
        }

        private BridgeDAO<HIS_SERE_SERV_VIEX> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
