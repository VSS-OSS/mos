using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileCreate : EntityBase
    {
        public HisMimsPatientProfileCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_PATIENT_PROFILE>();
        }

        private BridgeDAO<HIS_MIMS_PATIENT_PROFILE> bridgeDAO;

        public bool Create(HIS_MIMS_PATIENT_PROFILE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_MIMS_PATIENT_PROFILE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
