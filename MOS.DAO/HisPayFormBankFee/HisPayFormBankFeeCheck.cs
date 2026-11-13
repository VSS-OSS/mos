using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisPayFormBankFee
{
    partial class HisPayFormBankFeeCheck : EntityBase
    {
        public HisPayFormBankFeeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PAY_FORM_BANK_FEE>();
        }

        private BridgeDAO<HIS_PAY_FORM_BANK_FEE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
