using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereServViex
{
    partial class HisSereServViexUpdate : EntityBase
    {
        public HisSereServViexUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_VIEX>();
        }

        private BridgeDAO<HIS_SERE_SERV_VIEX> bridgeDAO;

        public bool Update(HIS_SERE_SERV_VIEX data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERE_SERV_VIEX> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
