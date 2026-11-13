using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleCreate : EntityBase
    {
        public HisHemodialysisScheduleCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE>();
        }

        private BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE> bridgeDAO;

        public bool Create(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
