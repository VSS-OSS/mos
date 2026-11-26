using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperUpdate : EntityBase
    {
        public HisTreatmentOutPaperUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TREATMENT_OUT_PAPER>();
        }

        private BridgeDAO<HIS_TREATMENT_OUT_PAPER> bridgeDAO;

        public bool Update(HIS_TREATMENT_OUT_PAPER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_TREATMENT_OUT_PAPER> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
