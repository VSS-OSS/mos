using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereNmse
{
    partial class HisSereNmseUpdate : EntityBase
    {
        public HisSereNmseUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_NMSE>();
        }

        private BridgeDAO<HIS_SERE_NMSE> bridgeDAO;

        public bool Update(HIS_SERE_NMSE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERE_NMSE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
