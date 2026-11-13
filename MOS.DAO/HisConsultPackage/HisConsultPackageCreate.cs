using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultPackage
{
    partial class HisConsultPackageCreate : EntityBase
    {
        public HisConsultPackageCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULT_PACKAGE>();
        }

        private BridgeDAO<HIS_CONSULT_PACKAGE> bridgeDAO;

        public bool Create(HIS_CONSULT_PACKAGE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CONSULT_PACKAGE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
