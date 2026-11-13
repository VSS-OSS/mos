using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPatientBankAccount
{
    partial class HisPatientBankAccountUpdate : EntityBase
    {
        public HisPatientBankAccountUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_BANK_ACCOUNT>();
        }

        private BridgeDAO<HIS_PATIENT_BANK_ACCOUNT> bridgeDAO;

        public bool Update(HIS_PATIENT_BANK_ACCOUNT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
