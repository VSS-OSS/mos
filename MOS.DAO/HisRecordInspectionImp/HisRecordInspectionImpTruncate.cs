using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisRecordInspectionImp
{
    partial class HisRecordInspectionImpTruncate : EntityBase
    {
        public HisRecordInspectionImpTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECORD_INSPECTION_IMP>();
        }

        private BridgeDAO<HIS_RECORD_INSPECTION_IMP> bridgeDAO;

        public bool Truncate(HIS_RECORD_INSPECTION_IMP data)
        {
            return IsNotNull(data) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_RECORD_INSPECTION_IMP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
