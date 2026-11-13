using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPatientBankAccount
{
    partial class HisPatientBankAccountTruncate : EntityBase
    {
        public HisPatientBankAccountTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_BANK_ACCOUNT>();
        }

        private BridgeDAO<HIS_PATIENT_BANK_ACCOUNT> bridgeDAO;

        public bool Truncate(HIS_PATIENT_BANK_ACCOUNT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
