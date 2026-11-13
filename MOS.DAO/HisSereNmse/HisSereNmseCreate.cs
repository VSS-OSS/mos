using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSereNmse
{
    partial class HisSereNmseCreate : EntityBase
    {
        public HisSereNmseCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_NMSE>();
        }

        private BridgeDAO<HIS_SERE_NMSE> bridgeDAO;

        public bool Create(HIS_SERE_NMSE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SERE_NMSE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
