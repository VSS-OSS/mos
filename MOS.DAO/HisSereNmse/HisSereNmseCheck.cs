using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSereNmse
{
    partial class HisSereNmseCheck : EntityBase
    {
        public HisSereNmseCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_NMSE>();
        }

        private BridgeDAO<HIS_SERE_NMSE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
