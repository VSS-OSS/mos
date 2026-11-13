using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.MANAGER.HisServiceFollow;
using MOS.MANAGER.HisServiceReq.AssignService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.UTILITY;

namespace MOS.MANAGER.HisServiceReq.Prescription.Blood
{
    class HisServiceReqBloodPresUltil : BusinessBase
    {
        internal static bool AssignServiceForTestBlood(HisServiceReqAssignServiceCreate processor, List<HIS_EXP_MEST_BLTY_REQ> hisExpMestBltyReqs, HIS_SERVICE_REQ serviceReq)
        {
            bool valid = true;
            try
            {
                if (hisExpMestBltyReqs != null && hisExpMestBltyReqs.Count > 0 && processor != null && serviceReq != null)
                {
                    List<long> unValidServiceTypeIds = new List<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__AN
                };

                    List<ServiceReqDetailSDO> serviceReqDetails = new List<ServiceReqDetailSDO>();//A

                    List<long> bloodTypeIds = hisExpMestBltyReqs.Select(o => o.BLOOD_TYPE_ID).ToList();
                    List<HIS_BLOOD_TYPE> bloodTypes = HisBloodTypeCFG.DATA.Where(o => bloodTypeIds.Contains(o.ID)).ToList();//B

                    List<V_HIS_SERVICE_FOLLOW> flowAlls = new List<V_HIS_SERVICE_FOLLOW>();
                    if (bloodTypes != null && bloodTypes.Count > 0)
                    {
                        List<long> lstServiceId = bloodTypes.Select(o => o.SERVICE_ID).ToList();
                        HisServiceFollowViewFilterQuery filter = new HisServiceFollowViewFilterQuery();
                        filter.SERVICE_IDs = lstServiceId;
                        filter.IS_ACTIVE = Constant.IS_TRUE;
                        filter.IS_NOT_AUTO_ASSIGN = false;
                        flowAlls = new HisServiceFollowGet().GetView(filter);//C
                        if (flowAlls != null && flowAlls.Count > 0)
                        {
                            flowAlls = flowAlls.OrderBy(item => item.ADD_IF_NOT_ASSIGNED ?? -1)
                            .ThenBy(item => item.ID)
                            .ToList();
                        }
                    }
                    foreach (HIS_EXP_MEST_BLTY_REQ blty in hisExpMestBltyReqs)
                    {
                        if (bloodTypes != null && bloodTypes.Count > 0)
                        {
                            List<long> lstServiceId = bloodTypes.Where(p => p.ID == blty.BLOOD_TYPE_ID).Select(o => o.SERVICE_ID).ToList();
                            List<V_HIS_SERVICE_FOLLOW> lstflow = new List<V_HIS_SERVICE_FOLLOW>();

                            lstflow = flowAlls != null && flowAlls.Count > 0 ? flowAlls.Where(o => lstServiceId.Contains(o.SERVICE_ID) && (!unValidServiceTypeIds.Contains(o.FOLLOW_TYPE_ID) 
                                                                                    && (!o.CONDITIONED_AMOUNT.HasValue || o.CONDITIONED_AMOUNT.Value == blty.AMOUNT)
                                                                                    && (o.TREATMENT_TYPE_IDS == null || MOS.UTILITY.CommonUtil.IsListIdsContainsId(o.TREATMENT_TYPE_IDS, serviceReq.TDL_TREATMENT_TYPE_ID ?? 0)))).ToList() : null;
                            if (lstflow != null && lstflow.Count > 0)
                            {
                                foreach (var f in lstflow)
                                {
                                    ServiceReqDetailSDO serviceReqDetail = new ServiceReqDetailSDO();
                                    if (f.ADD_IF_NOT_ASSIGNED != Constant.IS_TRUE)
                                    {
                                        serviceReqDetail.ServiceId = f.FOLLOW_ID;
                                    }
                                    else
                                    {
                                        List<long> serviceIds = null;
                                        if (serviceReqDetails != null && serviceReqDetails.Count > 0)
                                        {
                                            serviceIds = serviceReqDetails.Select(o => o.ServiceId).ToList();
                                        }
                                        if (!lstServiceId.Contains(f.FOLLOW_ID) && (serviceIds == null || !serviceIds.Contains(f.FOLLOW_ID)))
                                        {
                                            serviceReqDetail.ServiceId = f.FOLLOW_ID;
                                        }
                                        else continue;
                                    }
                                    if (f.CONDITIONED_AMOUNT.HasValue)
                                    {
                                        serviceReqDetail.Amount = f.AMOUNT;
                                    }
                                    else
                                    {
                                        serviceReqDetail.Amount = blty.AMOUNT * f.AMOUNT;
                                    }
                                    if (blty.PATIENT_TYPE_ID.HasValue)
                                    {
                                        serviceReqDetail.PatientTypeId = blty.PATIENT_TYPE_ID.Value;
                                    }
                                    serviceReqDetail.IsExpend = f.IS_EXPEND;
                                    serviceReqDetails.Add(serviceReqDetail);
                                }
                            }
                        }
                    }

                    AssignServiceSDO assignSDO = null;
                    if (serviceReqDetails != null && serviceReqDetails.Count > 0)
                    {
                        assignSDO = new AssignServiceSDO();
                        assignSDO.IcdCode = serviceReq.ICD_CODE;
                        assignSDO.IcdName = serviceReq.ICD_NAME;
                        assignSDO.IcdSubCode = serviceReq.ICD_SUB_CODE;
                        assignSDO.IcdText = serviceReq.ICD_TEXT;
                        assignSDO.InstructionTimes = new List<long>() { serviceReq.INTRUCTION_TIME };
                        assignSDO.ParentServiceReqId = serviceReq.ID;
                        assignSDO.RequestLoginName = serviceReq.REQUEST_LOGINNAME;
                        assignSDO.RequestRoomId = serviceReq.REQUEST_ROOM_ID;
                        assignSDO.RequestUserName = serviceReq.REQUEST_USERNAME;
                        assignSDO.ServiceReqDetails = serviceReqDetails;
                        assignSDO.TreatmentId = serviceReq.TREATMENT_ID;
                    }
                    if (assignSDO != null)
                    {
                        HisServiceReqListResultSDO resultData = null;
                        if (!processor.Create(assignSDO, false, ref resultData))
                        {
                            throw new Exception("Chi dinh dich vu ki thuat cho don mau that bai. Rollback");
                        }
                        valid = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
            return valid;
        }
    }
}
