using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisRegimenTemp
{
    partial class HisRegimenTempCreate : EntityBase
    {
        public HisRegimenTempCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TEMP>();
        }

        private BridgeDAO<HIS_REGIMEN_TEMP> bridgeDAO;

        public bool Create(HIS_REGIMEN_TEMP data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_REGIMEN_TEMP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
