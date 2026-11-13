using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisPatientBankAccount
{
    partial class HisPatientBankAccountCheck : EntityBase
    {
        public HisPatientBankAccountCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_BANK_ACCOUNT>();
        }

        private BridgeDAO<HIS_PATIENT_BANK_ACCOUNT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
