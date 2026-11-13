using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPayFormBankFee
{
    partial class HisPayFormBankFeeUpdate : EntityBase
    {
        public HisPayFormBankFeeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PAY_FORM_BANK_FEE>();
        }

        private BridgeDAO<HIS_PAY_FORM_BANK_FEE> bridgeDAO;

        public bool Update(HIS_PAY_FORM_BANK_FEE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_PAY_FORM_BANK_FEE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
