using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatUpdate : EntityBase
    {
        public HisTuberculosisTreatUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TUBERCULOSIS_TREAT>();
        }

        private BridgeDAO<HIS_TUBERCULOSIS_TREAT> bridgeDAO;

        public bool Update(HIS_TUBERCULOSIS_TREAT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_TUBERCULOSIS_TREAT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
