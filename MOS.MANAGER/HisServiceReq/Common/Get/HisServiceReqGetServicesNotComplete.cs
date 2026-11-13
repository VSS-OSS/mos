using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq
{
    partial class HisServiceReqGet : GetBase
    {
        private HIS_SERVICE_REQ recentServiceReq;
        private HIS_TREATMENT recentTreatMent;
        internal List<HIS_SERVICE_REQ> GetServicesNotComplete(ServiceReqExamSDO sdo)
        {
            List<HIS_SERVICE_REQ> result = new List<HIS_SERVICE_REQ>();
            try
            {
                WorkPlaceSDO workPlace = null;
                bool valid = true;
                if (sdo.ServiceReqId == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return null;
                }
                HisServiceReqCheck ServiceReqCheck = new HisServiceReqCheck(param);
                HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
                valid = valid && ServiceReqCheck.VerifyId(sdo.ServiceReqId ?? 0, ref this.recentServiceReq);
                valid = valid && treatmentCheck.VerifyId(recentServiceReq.TREATMENT_ID, ref this.recentTreatMent);
                valid = valid && this.HasWorkPlaceInfo(recentServiceReq.EXECUTE_ROOM_ID, ref workPlace);
                if (valid)
                {
                    if ((HisServiceReqCFG.MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION == HisServiceReqCFG.MustFinishAllServicesBeforeExamAddition.BLOCK_CLINICAL_NOT_COMPLETED || HisServiceReqCFG.MUST_FINISH_ALL_SERVICES_BEFORE_EXAM_ADDITION == HisServiceReqCFG.MustFinishAllServicesBeforeExamAddition.WARNING_CLINICAL_NOT_COMPLETED) && recentTreatMent.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM)
                    {
                        List<long> autoFinishServiceIds = HisTreatmentCFG.AutoFinishServiceIds(workPlace.BranchId);
                        HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                        filter.HAS_EXECUTE = true;
                        filter.PARENT_ID = sdo.ServiceReqId;
                        List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);
                        HisSereServFilterQuery sereServFilter = new HisSereServFilterQuery();
                        sereServFilter.TREATMENT_ID = recentServiceReq.TREATMENT_ID;
                        List<HIS_SERE_SERV> existsSereServs = new HisSereServGet().Get(sereServFilter);
                        if (existsSereServs != null)
                        {
                            existsSereServs = existsSereServs.Where(s => s.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
                        }
                        List<HIS_SERE_SERV> autos = null;
                        if (IsNotNullOrEmpty(autoFinishServiceIds) && IsNotNullOrEmpty(existsSereServs))
                        {
                            autos = existsSereServs.Where(o => autoFinishServiceIds.Contains(o.SERVICE_ID)).ToList();
                        }
                        List<long> notCheckIds = IsNotNullOrEmpty(autos) ? autos.Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList() : new List<long>();
                        if (IsNotNullOrEmpty(notCheckIds) && IsNotNullOrEmpty(existsSereServs))
                        {
                            notCheckIds = notCheckIds.Where(o => !existsSereServs.Any(a => o == a.SERVICE_REQ_ID && !autos.Any(e => e.ID == a.ID))).ToList();
                        }
                        result = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.Where(o => o.PARENT_ID == sdo.ServiceReqId).Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT).Where(o => HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID)).Where(o => o.IS_NOT_REQUIRED_COMPLETE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).Where(o => notCheckIds == null || !notCheckIds.Contains(o.ID)).ToList() : null;
                    }
                }                
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }
    }
}
