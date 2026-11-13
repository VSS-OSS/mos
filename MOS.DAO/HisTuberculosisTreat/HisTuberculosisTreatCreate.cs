using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatCreate : EntityBase
    {
        public HisTuberculosisTreatCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TUBERCULOSIS_TREAT>();
        }

        private BridgeDAO<HIS_TUBERCULOSIS_TREAT> bridgeDAO;

        public bool Create(HIS_TUBERCULOSIS_TREAT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TUBERCULOSIS_TREAT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
