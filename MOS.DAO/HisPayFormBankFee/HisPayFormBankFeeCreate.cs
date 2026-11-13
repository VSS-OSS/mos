using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisPayFormBankFee
{
    partial class HisPayFormBankFeeCreate : EntityBase
    {
        public HisPayFormBankFeeCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PAY_FORM_BANK_FEE>();
        }

        private BridgeDAO<HIS_PAY_FORM_BANK_FEE> bridgeDAO;

        public bool Create(HIS_PAY_FORM_BANK_FEE data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PAY_FORM_BANK_FEE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
