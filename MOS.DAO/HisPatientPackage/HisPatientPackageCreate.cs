using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientPackage
{
    partial class HisPatientPackageCreate : EntityBase
    {
        public HisPatientPackageCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_PACKAGE>();
        }

        private BridgeDAO<HIS_PATIENT_PACKAGE> bridgeDAO;

        public bool Create(HIS_PATIENT_PACKAGE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PATIENT_PACKAGE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
