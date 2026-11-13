using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisConsultPackage
{
    partial class HisConsultPackageUpdate : EntityBase
    {
        public HisConsultPackageUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_PACKAGE>();
        }

        private BridgeDAO<HIS_CONSULT_PACKAGE> bridgeDAO;

        public bool Update(HIS_CONSULT_PACKAGE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CONSULT_PACKAGE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
