using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisServiceReq
{
    partial class HisServiceReqCheck : EntityBase
    {
        /// <summary>
        /// Ho so co it nhat mot y lenh con hieu luc duoc tich thu sau hay khong
        /// </summary>
        /// <param name="treatmentId">Ma ho so dieu tri</param>
        public bool ExistsPaylaterServiceReq(long treatmentId)
        {
            bool result = false;
            try
            {
                using (var ctx = new AppContext())
                {
                    result = ctx.HIS_SERVICE_REQ.AsQueryable()
                        .Any(p => p.TREATMENT_ID == treatmentId
                            && p.IS_NOT_REQUIRE_FEE.HasValue && p.IS_NOT_REQUIRE_FEE.Value != (short)0
                            && (!p.IS_DELETE.HasValue || p.IS_DELETE.Value != (short)1)
                            && (!p.IS_ACTIVE.HasValue || p.IS_ACTIVE.Value == (short)1));
                }
            }
            catch (Exception)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => treatmentId), treatmentId), LogType.Error);
                throw;
            }
            return result;
        }
    }
}
