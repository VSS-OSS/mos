using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperCreate : EntityBase
    {
        public HisTreatmentOutPaperCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_OUT_PAPER>();
        }

        private BridgeDAO<HIS_TREATMENT_OUT_PAPER> bridgeDAO;

        public bool Create(HIS_TREATMENT_OUT_PAPER data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_TREATMENT_OUT_PAPER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
