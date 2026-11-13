using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientPackageDt
{
    partial class HisPatientPackageDtCreate : EntityBase
    {
        public HisPatientPackageDtCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_PACKAGE_DT>();
        }

        private BridgeDAO<HIS_PATIENT_PACKAGE_DT> bridgeDAO;

        public bool Create(HIS_PATIENT_PACKAGE_DT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PATIENT_PACKAGE_DT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
