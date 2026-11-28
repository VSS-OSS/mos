using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Test
{
    class HisServiceReqTestAutoFinishByNoExecute : BusinessBase
    {
        internal HisServiceReqTestAutoFinishByNoExecute()
            : base()
        {
        }

        internal void Run(List<HIS_SERE_SERV> changes, List<HIS_SERE_SERV> oldOfChanges)
        {
            try
            {
                if (!HisServiceReqCFG.AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE
                    || !IsNotNullOrEmpty(changes)
                    || !IsNotNullOrEmpty(oldOfChanges)
                    || Lis2CFG.LIS_INTEGRATION_TYPE == Lis2CFG.LisIntegrationType.LABCONN
                    || LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LABCON)
                {
                    return;
                }

                List<long> serviceReqIds = changes
                    .Where(t => t.IS_NO_EXECUTE == Constant.IS_TRUE
                        && t.SERVICE_REQ_ID.HasValue
                        && t.TDL_SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN
                        && oldOfChanges.Exists(o => o.ID == t.ID && o.IS_NO_EXECUTE != Constant.IS_TRUE))
                    .Select(t => t.SERVICE_REQ_ID.Value)
                    .Distinct()
                    .ToList();
                if (!IsNotNullOrEmpty(serviceReqIds))
                {
                    return;
                }

                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().GetByIds(serviceReqIds);
                serviceReqs = serviceReqs != null ? serviceReqs
                    .Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN
                        && o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL
                        && o.IS_NO_EXECUTE != Constant.IS_TRUE
                        && !this.IsDoNotFinish(o))
                    .ToList() : null;
                if (!IsNotNullOrEmpty(serviceReqs))
                {
                    return;
                }

                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqIdsAndHasExecute(serviceReqs.Select(o => o.ID).ToList());
                if (!IsNotNullOrEmpty(sereServs))
                {
                    return;
                }

                List<HIS_SERE_SERV_EXT> sereServExts = new HisSereServExtGet().GetBySereServIds(sereServs.Select(o => o.ID).ToList());
                List<long> hasResultIds = sereServExts != null
                    ? sereServExts.Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE).Select(o => o.SERE_SERV_ID).ToList()
                    : new List<long>();

                foreach (HIS_SERVICE_REQ serviceReq in serviceReqs)
                {
                    List<HIS_SERE_SERV> ofServiceReq = sereServs.Where(o => o.SERVICE_REQ_ID == serviceReq.ID).ToList();
                    if (IsNotNullOrEmpty(ofServiceReq) && !ofServiceReq.Exists(o => !hasResultIds.Contains(o.ID)))
                    {
                        this.Finish(serviceReq);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private bool IsDoNotFinish(HIS_SERVICE_REQ serviceReq)
        {
            V_HIS_EXECUTE_ROOM executeRoom = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID) : null;
            if (executeRoom == null)
            {
                return false;
            }
            HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption? option = HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResult(executeRoom.BRANCH_ID);
            return option.HasValue && option.Value == HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption.OPTION1;
        }

        private void Finish(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                serviceReq.FINISH_TIME = Inventec.Common.DateTime.Get.Now();
                if (!serviceReq.START_TIME.HasValue)
                {
                    serviceReq.START_TIME = serviceReq.FINISH_TIME;
                }
                HIS_SERVICE_REQ resultData = null;
                if (new HisServiceReqUpdateFinish().Finish(serviceReq, false, ref resultData, null, null))
                {
                    LogSystem.Info("Tu dong hoan thanh y lenh xet nghiem do cac dich vu con lai da co ket qua. SERVICE_REQ_CODE: " + serviceReq.SERVICE_REQ_CODE);
                }
                else
                {
                    LogSystem.Warn("Tu dong hoan thanh y lenh xet nghiem (dich vu khong thuc hien) that bai. SERVICE_REQ_CODE: " + serviceReq.SERVICE_REQ_CODE);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
