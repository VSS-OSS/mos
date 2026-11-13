using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPatientPackageDt
{
    partial class HisPatientPackageDtTruncate : EntityBase
    {
        public HisPatientPackageDtTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_PACKAGE_DT>();
        }

        private BridgeDAO<HIS_PATIENT_PACKAGE_DT> bridgeDAO;

        public bool Truncate(HIS_PATIENT_PACKAGE_DT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_PATIENT_PACKAGE_DT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
