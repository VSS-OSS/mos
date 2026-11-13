using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileUpdate : EntityBase
    {
        public HisMimsPatientProfileUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_PATIENT_PROFILE>();
        }

        private BridgeDAO<HIS_MIMS_PATIENT_PROFILE> bridgeDAO;

        public bool Update(HIS_MIMS_PATIENT_PROFILE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
