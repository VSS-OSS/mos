using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientBankAccount
{
    partial class HisPatientBankAccountCreate : EntityBase
    {
        public HisPatientBankAccountCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_BANK_ACCOUNT>();
        }

        private BridgeDAO<HIS_PATIENT_BANK_ACCOUNT> bridgeDAO;

        public bool Create(HIS_PATIENT_BANK_ACCOUNT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PATIENT_BANK_ACCOUNT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
