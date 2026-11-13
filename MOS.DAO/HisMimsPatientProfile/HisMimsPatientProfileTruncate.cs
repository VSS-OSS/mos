using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileTruncate : EntityBase
    {
        public HisMimsPatientProfileTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_PATIENT_PROFILE>();
        }

        private BridgeDAO<HIS_MIMS_PATIENT_PROFILE> bridgeDAO;

        public bool Truncate(HIS_MIMS_PATIENT_PROFILE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
