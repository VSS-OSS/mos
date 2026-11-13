using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisServiceSpeciality
{
    partial class HisServiceSpecialityCreate : EntityBase
    {
        public HisServiceSpecialityCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_SPECIALITY>();
        }

        private BridgeDAO<HIS_SERVICE_SPECIALITY> bridgeDAO;

        public bool Create(HIS_SERVICE_SPECIALITY data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
