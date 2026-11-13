using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.DLTW.Get
{
    public class DLTWGetTransReqStt : BusinessBase
    {
        internal DLTWGetTransReqStt()
            : base()
        {

        }

        internal DLTWGetTransReqStt(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal DLTWGetTransReqSttResponseTDO Get(string code)
        {
            DLTWGetTransReqSttResponseTDO result = null;
            try
            {
                string transReqCode = MakeTransReqCode(code);
                HisTransReqFilterQuery filter = new HisTransReqFilterQuery();
                HIS_TRANS_REQ data = DAOWorker.HisTransReqDAO.GetByCode(code, filter.Query());
                if (!IsNotNull(data))
                {

                }
                //result = new DLTWGetTransReqSttResponseTDO()
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        private string MakeTransReqCode(string orderId)
        {
            // Xóa tiền tố "HD" và hậu tố "TTBV"
            string transReqCode = orderId.PadLeft(12, '0');   // "111111" -> "000000111111"
            return transReqCode;
        }
    }
}
