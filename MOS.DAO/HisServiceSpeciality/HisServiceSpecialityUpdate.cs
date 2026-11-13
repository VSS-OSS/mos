using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceSpeciality
{
    partial class HisServiceSpecialityUpdate : EntityBase
    {
        public HisServiceSpecialityUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_SPECIALITY>();
        }

        private BridgeDAO<HIS_SERVICE_SPECIALITY> bridgeDAO;

        public bool Update(HIS_SERVICE_SPECIALITY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
