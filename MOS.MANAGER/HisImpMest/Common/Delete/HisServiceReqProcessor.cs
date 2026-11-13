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

namespace MOS.MANAGER.HisImpMest.Common.Delete
{
    class HisServiceReqProcessor : BusinessBase
    {
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HIS_SERVICE_REQ recentHisServiceReqUpdate;

        internal HisServiceReqProcessor(CommonParam param)
            : base(param)
        {
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
        }

        internal bool Run(HIS_IMP_MEST impMest, HIS_SERVICE_REQ serviceReq)
        {
            bool result = false;
            try
            {
                if (IsNotNull(serviceReq) && impMest.REMEDY_COUNT.HasValue && impMest.REMEDY_COUNT.Value > 0)
                {
                    AutoMapper.Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                    recentHisServiceReqUpdate = new HIS_SERVICE_REQ();
                    recentHisServiceReqUpdate = AutoMapper.Mapper.Map<HIS_SERVICE_REQ>(serviceReq);
                    serviceReq.REMEDY_COUNT = serviceReq.REMEDY_COUNT + impMest.REMEDY_COUNT.Value;

                    if (!DAOWorker.HisServiceReqDAO.Update(serviceReq))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceReq that bai." + LogUtil.TraceData("data", serviceReq));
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

        internal void Rollback()
        {
            try
            {
                this.hisServiceReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
