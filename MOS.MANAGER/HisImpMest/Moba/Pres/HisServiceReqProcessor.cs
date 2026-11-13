using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Moba.Pres
{
    class HisServiceReqProcessor : BusinessBase
    {
        private HIS_SERVICE_REQ recentHisServiceReqUpdate;

        internal HisServiceReqProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisImpMestMobaPresSDO data, HIS_SERVICE_REQ serviceReq)
        {
            bool result = false;
            try
            {
                if (IsNotNull(serviceReq) && data.RemedyCount.HasValue && data.RemedyCount.Value > 0)
                {
                    AutoMapper.Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                    recentHisServiceReqUpdate = new HIS_SERVICE_REQ();
                    recentHisServiceReqUpdate = AutoMapper.Mapper.Map<HIS_SERVICE_REQ>(serviceReq);
                    serviceReq.REMEDY_COUNT = serviceReq.REMEDY_COUNT - data.RemedyCount.Value;
                    if (!DAOWorker.HisServiceReqDAO.Update(serviceReq))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceReq that bai." + LogUtil.TraceData("data", data));
                    }
                    
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
