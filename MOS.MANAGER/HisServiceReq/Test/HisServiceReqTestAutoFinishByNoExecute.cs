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
    /// <summary>
    /// Tu dong hoan thanh y lenh xet nghiem khi co dich vu vua chuyen sang "khong thuc hien"
    /// (cau hinh MOS.HIS_SERVICE_REQ.AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE = 1).
    /// Dieu kien: y lenh xet nghiem dang xu ly, con dich vu co thuc hien va moi dich vu co thuc hien deu da co ket qua.
    /// Dung chung cach ket thuc y lenh khi nhan du ket qua (HisServiceReqUpdateFinish).
    /// Loi chi ghi log, khong lam that bai nghiep vu goi (cap nhat "khong thuc hien").
    /// </summary>
    class HisServiceReqTestAutoFinishByNoExecute : BusinessBase
    {
        internal HisServiceReqTestAutoFinishByNoExecute()
            : base()
        {
        }

        /// <param name="changes">Cac sere_serv sau khi cap nhat</param>
        /// <param name="oldOfChanges">Cac sere_serv truoc khi cap nhat (tuong ung changes)</param>
        internal void Run(List<HIS_SERE_SERV> changes, List<HIS_SERE_SERV> oldOfChanges)
        {
            try
            {
                if (!HisServiceReqCFG.AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE)
                {
                    return;
                }
                if (!IsNotNullOrEmpty(changes) || !IsNotNullOrEmpty(oldOfChanges))
                {
                    return;
                }

                //Ket noi Labconn: khi nhan ket qua cung khong tu hoan thanh y lenh => giu nguyen hanh vi
                if (Lis2CFG.LIS_INTEGRATION_TYPE == Lis2CFG.LisIntegrationType.LABCONN
                    || LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LABCON)
                {
                    return;
                }

                //Cac y lenh xet nghiem co dich vu vua chuyen tu "thuc hien" sang "khong thuc hien"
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

                //Chi lay cac dich vu co thuc hien
                List<HIS_SERE_SERV> executeSereServs = new HisSereServGet().GetByServiceReqIdsAndHasExecute(serviceReqs.Select(o => o.ID).ToList());
                if (!IsNotNullOrEmpty(executeSereServs))
                {
                    return;
                }
                List<HIS_SERE_SERV_EXT> sereServExts = new HisSereServExtGet().GetBySereServIds(executeSereServs.Select(o => o.ID).ToList());
                List<long> hasResultIds = sereServExts != null ? sereServExts
                    .Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE)
                    .Select(o => o.SERE_SERV_ID)
                    .ToList() : new List<long>();

                foreach (HIS_SERVICE_REQ serviceReq in serviceReqs)
                {
                    List<HIS_SERE_SERV> ss = executeSereServs.Where(o => o.SERVICE_REQ_ID == serviceReq.ID).ToList();
                    if (!IsNotNullOrEmpty(ss) || ss.Exists(o => !hasResultIds.Contains(o.ID)))
                    {
                        //Con dich vu chua co ket qua => cho tra ket qua not
                        continue;
                    }
                    this.Finish(serviceReq);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Vien cau hinh "khong tu hoan thanh y lenh xet nghiem khi nhan ket qua" (OPTION1) => khong tu hoan thanh
        /// </summary>
        private bool IsDoNotFinish(HIS_SERVICE_REQ serviceReq)
        {
            V_HIS_EXECUTE_ROOM room = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID) : null;
            if (room == null)
            {
                return false;
            }
            HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption? doNotFinish = HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResult(room.BRANCH_ID);
            return doNotFinish.HasValue && doNotFinish.Value == HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption.OPTION1;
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

                HIS_SERVICE_REQ serviceReqRaw = null;
                //Tuong tu luong nhan ket qua xet nghiem: ko verify treatment
                if (new HisServiceReqUpdateFinish().Finish(serviceReq, false, ref serviceReqRaw, null, null))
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
