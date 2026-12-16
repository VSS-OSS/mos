using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.LogManager;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.MANAGER.HisServiceReq.Bed;
using MOS.MANAGER.HisServiceReq.Paan;
using MOS.MANAGER.HisServiceReq.Surg;
using MOS.MANAGER.HisServiceReq.Test;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisServiceReq.Load;

namespace MOS.MANAGER.HisServiceReq
{
    public partial class HisServiceReqManager : BusinessBase
    {
        /// <summary>
        /// Hoi truoc phong xu ly DU KIEN cho cac dich vu dang duoc chon, de client hien ngay
        /// luc bac si tick chon dich vu thay vi cho bam Luu. Chi DOC, khong tao y lenh.
        /// Dung dung khoi nghiep vu phan phong cua luong chi dinh that nen ket qua khong lech.
        /// </summary>
        [Logger]
        public ApiResultObject<List<SuggestRoomResultSDO>> GetSuggestRoom(SuggestRoomSDO data)
        {
            ApiResultObject<List<SuggestRoomResultSDO>> result = new ApiResultObject<List<SuggestRoomResultSDO>>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNullOrEmpty(data.ServiceReqDetails);
                List<SuggestRoomResultSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceReqSuggestRoom(param).Run(data);
                }
                result = this.PackResult(resultData, IsNotNullOrEmpty(resultData));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HisServiceReqListResultSDO> AssignService(AssignServiceSDO data)
        {
            ApiResultObject<HisServiceReqListResultSDO> result = new ApiResultObject<HisServiceReqListResultSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                //QT16 - ho so da co hoa don thanh toan thi phai co xac nhan moi duoc ke them
                valid = valid && new MOS.MANAGER.HisTreatment.PayBeforeFinish.PayBeforeFinishUtil(param).IsConfirmedAddAfterBill(data.TreatmentId, data.IsConfirmAddAfterBill);
                HisServiceReqListResultSDO resultData = null;
                bool rs = false;
                if (valid)
                {
                    //TK-609: bed services having bed amount group get amount by the group formula (admin keeps the sent amount)
                    MOS.MANAGER.HisBedLog.HisBedLogUtil.ApplyBedAmountGroup(data.ServiceReqDetails, null, null);
                    rs = new HisServiceReqAssignServiceCreate(param).Create(data, true, ref resultData);
                }
                if (rs)
                {
                    //Viec 61363: cap so phieu bang ke cho ho so BHYT khi bac si luu chi dinh lan dau.
                    //Cap so that bai khong anh huong ket qua luu chi dinh
                    new MOS.MANAGER.HisTreatment.ExamOrder.HisTreatmentExamOrderIssue(param).Run(data.TreatmentId, true);
                }
                result = this.PackResult(resultData, rs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HisServiceReqListResultSDO> AssignServiceByInstructionTimes(AssignServiceSDO data)
        {
            ApiResultObject<HisServiceReqListResultSDO> result = new ApiResultObject<HisServiceReqListResultSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                if (valid && IsNotNullOrEmpty(data.ServiceReqDetails))
                {
                    foreach (var detail in data.ServiceReqDetails)
                    {
                        if (detail.BedStartTime.HasValue && detail.BedFinishTime.HasValue)
                        {
                            if (detail.BedFinishTime.Value <= detail.BedStartTime.Value)
                            {
                                valid = false;
                                param.Messages.Add("Thời gian kết thúc phải lớn hơn thời gian bắt đầu của thông tin giường");
                                break;
                            }
                        }
                    }
                }
                //QT16 - ho so da co hoa don thanh toan thi phai co xac nhan moi duoc ke them
                valid = valid && new MOS.MANAGER.HisTreatment.PayBeforeFinish.PayBeforeFinishUtil(param).IsConfirmedAddAfterBill(data.TreatmentId, data.IsConfirmAddAfterBill);
                HisServiceReqListResultSDO resultData = null;
                bool rs = false;
                if (valid)
                {
                    //TK-609: bed services having bed amount group get amount by the group formula (admin keeps the sent amount)
                    MOS.MANAGER.HisBedLog.HisBedLogUtil.ApplyBedAmountGroup(data.ServiceReqDetails, null, null);
                    rs = new HisServiceReqAssignServiceCreate(param).Create(data, true, ref resultData);
                }
                if (rs)
                {
                    //Viec 61363: cap so phieu bang ke cho ho so BHYT khi bac si luu chi dinh lan dau.
                    //Cap so that bai khong anh huong ket qua luu chi dinh
                    new MOS.MANAGER.HisTreatment.ExamOrder.HisTreatmentExamOrderIssue(param).Run(data.TreatmentId, true);
                }
                result = this.PackResult(resultData, rs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HisServiceReqListResultSDO> AssignTestForBlood(AssignTestForBloodSDO data)
        {
            ApiResultObject<HisServiceReqListResultSDO> result = new ApiResultObject<HisServiceReqListResultSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                HisServiceReqListResultSDO resultData = null;
                bool rs = false;

                if (valid)
                {
                    rs = new HisServiceReqAssignTestForBlood(param).Create(data, ref resultData);
                }
                result = this.PackResult(resultData, rs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HisNoneMediServiceReqResultSDO> AssignNoneMediService(HisNoneMediServiceReqSDO data)
        {
            ApiResultObject<HisNoneMediServiceReqResultSDO> result = new ApiResultObject<HisNoneMediServiceReqResultSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                HisNoneMediServiceReqResultSDO resultData = null;
                bool rs = false;
                if (valid)
                {
                    rs = new HisServiceReqAssignNoneMediService(param).Create(data, true, ref resultData);
                }
                result = this.PackResult(resultData, rs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HIS_SERVICE_REQ> AssignServiceExternalBlood(HisServiceExternalBloodSDO data)
        {
            ApiResultObject<HIS_SERVICE_REQ> result = new ApiResultObject<HIS_SERVICE_REQ>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                HIS_SERVICE_REQ resultData = null;
                bool rs = false;
                if (valid)
                {
                    rs = new HisServiceReqAssignServiceExternalBlood(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, rs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
        
        [Logger]
        public ApiResultObject<AssignServiceLoadResultSDO> AssignServiceLoad(AssignServiceLoadSDO data)
        {
            ApiResultObject<AssignServiceLoadResultSDO> result = new ApiResultObject<AssignServiceLoadResultSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                AssignServiceLoadResultSDO resultData = null;
                bool rs = false;
                if (valid)
                {
                    rs = new AssignServiceLoad(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, rs);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
        

    }
}
