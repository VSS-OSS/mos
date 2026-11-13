using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisRecordInspectionImp
{
    partial class HisRecordInspectionImpCreate : EntityBase
    {
        public HisRecordInspectionImpCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECORD_INSPECTION_IMP>();
        }

        private BridgeDAO<HIS_RECORD_INSPECTION_IMP> bridgeDAO;

        public bool Create(HIS_RECORD_INSPECTION_IMP data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_RECORD_INSPECTION_IMP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
