using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisRegimenTemp
{
    partial class HisRegimenTempUpdate : EntityBase
    {
        public HisRegimenTempUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TEMP>();
        }

        private BridgeDAO<HIS_REGIMEN_TEMP> bridgeDAO;

        public bool Update(HIS_REGIMEN_TEMP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_REGIMEN_TEMP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
