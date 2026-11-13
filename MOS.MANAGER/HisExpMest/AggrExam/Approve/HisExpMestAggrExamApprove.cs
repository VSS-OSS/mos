using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMatyReq;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisExpMestMetyReq;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisExpMestBltyReq;
using MOS.MANAGER.HisExpMest.Common.Create;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common;
using Inventec.Token.ResourceSystem;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using MOS.UTILITY;

namespace MOS.MANAGER.HisExpMest.AggrExam.Approve
{
    /// <summary>
    /// Duyệt phiếu tong hop
    /// - Phải làm việc tại kho
	/// - Phiếu con phải đang ở trạng thái yêu cầu
	/// - Phiếu lĩnh phải ở trạng thái yêu cầu
	/// - Cập nhật để bổ sung thông tin duyệt và tdl_aggr_exp_mest_id cho exp_mest_medicine của đơn nội trú
	/// - Cập nhật trạng thái cho các phiếu con
	/// - Cập nhật trạng thái cho các service_req tương ứng với các phiếu con
    /// </summary>
    partial class HisExpMestAggrExamApprove : BusinessBase
    {        
        private HisExpMestUpdate hisExpMestUpdate;
        private MaterialProcessor materialProcessor;
        private MedicineProcessor medicineProcessor;
        private ChildrenProcessor childrenProcessor;
        private List<HIS_PROCESSING_LOCK> recentCreateProcessLockings = new List<HIS_PROCESSING_LOCK>();

        internal HisExpMestAggrExamApprove()
            : base()
        {
            this.Init();
        }

        internal HisExpMestAggrExamApprove(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.childrenProcessor = new ChildrenProcessor(param);
        }

        internal bool Run(HisExpMestSDO data, ref List<HIS_EXP_MEST> resultData)
        {
            bool result = false;
            try
            {
                HIS_EXP_MEST aggrExpMest = null;
                bool valid = true;
                HisExpMestAggrExamApproveCheck checker = new HisExpMestAggrExamApproveCheck(param);
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && checker.IsAllowed(data, ref aggrExpMest);
                valid = valid && checker.CheckUnpaidOutPres(aggrExpMest);
                valid = valid && commonChecker.IsNotBeingApproved(aggrExpMest);
                if (valid)
                {
                    string loginName = ResourceTokenManager.GetLoginName();
                    string userName = ResourceTokenManager.GetUserName();
                    long? time = Inventec.Common.DateTime.Get.Now();
                    
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    this.ProcessAggrExpMest(aggrExpMest, loginName, userName, time);

                    if (!this.childrenProcessor.Run(data.ExpMestId, loginName, userName, ref sqls, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    if (!this.medicineProcessor.Run(aggrExpMest, loginName, userName, time, ref sqls, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    if (!this.materialProcessor.Run(aggrExpMest, loginName, userName, time, ref sqls, ref sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    sqls.Add("UPDATE HIS_EXP_MEST SET IS_BEING_APPROVED = NULL WHERE ID = :" + SqlBind.AddP(sqlParams, aggrExpMest.ID));

                    ///execute sql se thuc hien cuoi cung de de dang trong viec rollback
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    aggrExpMest.IS_BEING_APPROVED = null;
                    resultData = new HisExpMestGet().GetByAggrExpMestId(aggrExpMest.ID);
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisExpMest_DuyetPhieuXuat).ExpMestCode(aggrExpMest.EXP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                this.RollBack();
                result = false;
            }
            return result;
        }

        //Run list expmest
        internal bool Run(HisExpMestSDO data, ref List<V_HIS_EXP_MEST> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST> aggrExpMests = null;
                bool valid = true;
                HisExpMestAggrExamApproveCheck checker = new HisExpMestAggrExamApproveCheck(param);
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && checker.IsAlloweds(data, ref aggrExpMests);
                valid = valid && this.ProcessingLock(aggrExpMests);
                valid = valid && commonChecker.IsSameTreatment(aggrExpMests);
                valid = valid && checker.CheckUnpaidOutPres(aggrExpMests);
                valid = valid && commonChecker.IsNotBeingApproved(aggrExpMests);
                if (valid)
                {
                    string loginName = ResourceTokenManager.GetLoginName();
                    string userName = ResourceTokenManager.GetUserName();
                    long? time = Inventec.Common.DateTime.Get.Now();

                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    this.ProcessAggrExpMest(aggrExpMests, loginName, userName, time);
                    foreach (var aggrExpMest in aggrExpMests)
                    {
                        if (!this.childrenProcessor.Run(aggrExpMest.ID, loginName, userName, ref sqls, ref sqlParams))
                        {
                            throw new Exception("Rollback du lieu");
                        }
                        if (!this.medicineProcessor.Run(aggrExpMest, loginName, userName, time, ref sqls, ref sqlParams))
                        {
                            throw new Exception("Rollback du lieu");
                        }
                        if (!this.materialProcessor.Run(aggrExpMest, loginName, userName, time, ref sqls, ref sqlParams))
                        {
                            throw new Exception("Rollback du lieu");
                        }

                        sqls.Add("UPDATE HIS_EXP_MEST SET IS_BEING_APPROVED = NULL WHERE ID = :" + SqlBind.AddP(sqlParams, aggrExpMest.ID));
                        aggrExpMest.IS_BEING_APPROVED = null;
                    }
                    ///execute sql se thuc hien cuoi cung de de dang trong viec rollback
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    resultData = new HisExpMestGet().GetViewByAggrExpMestIds(aggrExpMests.Select(o => o.ID).ToList());
                    result = true;
                    foreach (var aggrExpMest in aggrExpMests)
                    {
                        new EventLogGenerator(EventLog.Enum.HisExpMest_DuyetPhieuXuat).ExpMestCode(aggrExpMest.EXP_MEST_CODE).Run();
                    }
                }
                this.TruncateProcessLocking();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                this.RollBack();
                result = false;
            }
            return result;
        }

        private void ProcessAggrExpMest(HIS_EXP_MEST aggrExpMest, string loginname, string username, long? time)
        {
            //Cap nhat trang thai cua exp_mest
            Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
            HIS_EXP_MEST beforeUpdate = Mapper.Map<HIS_EXP_MEST>(aggrExpMest);//phuc vu rollback

            //Neu phieu xuat chua o trang thai dang xu ly thi moi thuc hien cap nhat
            if (aggrExpMest.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
            {
                aggrExpMest.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE;
            } 

            aggrExpMest.IS_EXPORT_EQUAL_APPROVE = null;
            aggrExpMest.LAST_APPROVAL_TIME = time;
            aggrExpMest.LAST_APPROVAL_LOGINNAME = loginname;
            aggrExpMest.LAST_APPROVAL_USERNAME = username;
            aggrExpMest.LAST_APPROVAL_DATE = aggrExpMest.LAST_APPROVAL_TIME - aggrExpMest.LAST_APPROVAL_TIME % 1000000;
            aggrExpMest.IS_BEING_APPROVED = Constant.IS_TRUE;

            if (!this.hisExpMestUpdate.Update(aggrExpMest, beforeUpdate))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
        }

        private void ProcessAggrExpMest(List<HIS_EXP_MEST> aggrExpMest, string loginname, string username, long? time)
        {
            List<HIS_EXP_MEST> beforeUpdates = new List<HIS_EXP_MEST>();
            foreach (var item in aggrExpMest)
            {
                //Cap nhat trang thai cua exp_mest
                Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
                HIS_EXP_MEST beforeUpdate = Mapper.Map<HIS_EXP_MEST>(item);//phuc vu rollback
                beforeUpdates.Add(beforeUpdate);
                //Neu phieu xuat chua o trang thai dang xu ly thi moi thuc hien cap nhat
                if (item.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
                {
                    item.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE;
                }

                item.IS_EXPORT_EQUAL_APPROVE = null;
                item.LAST_APPROVAL_TIME = time;
                item.LAST_APPROVAL_LOGINNAME = loginname;
                item.LAST_APPROVAL_USERNAME = username;
                item.LAST_APPROVAL_DATE = item.LAST_APPROVAL_TIME - item.LAST_APPROVAL_TIME % 1000000;
                item.IS_BEING_APPROVED = Constant.IS_TRUE;
            }

            if (!this.hisExpMestUpdate.UpdateList(aggrExpMest, beforeUpdates))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
        }

        private bool ProcessingLock(List<HIS_EXP_MEST> data)
        {
            bool result = true;
            try
            {
                List<HIS_PROCESSING_LOCK> lstProcessingLock = new List<HIS_PROCESSING_LOCK>();
                foreach (var item in data)
                {
                    HIS_PROCESSING_LOCK processingLock = new HIS_PROCESSING_LOCK();
                    processingLock.TABLE_NAME = "HIS_EXP_MEST";
                    processingLock.TABLE_ID = item.ID;
                    processingLock.PROCESS_TYPE = null;
                    lstProcessingLock.Add(processingLock);
                }

                if (!DAOWorker.HisProcessingLockDAO.CreateList(lstProcessingLock))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisProcessingLock_DuLieuDangDuocXuLy);
                    throw new Exception("Them moi HIS_PROCESSING_LOCK that bai" + LogUtil.TraceData("HIS_PROCESSING_LOCK", lstProcessingLock));
                }
                recentCreateProcessLockings.AddRange(lstProcessingLock);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return result;
        }

        internal void TruncateProcessLocking()
        {
            if (IsNotNullOrEmpty(this.recentCreateProcessLockings))
            {
                Inventec.Common.Logging.LogSystem.Info("processingLock Truncate FirstOrDefault: " + recentCreateProcessLockings.FirstOrDefault().ID);
                if (!DAOWorker.HisProcessingLockDAO.TruncateList(this.recentCreateProcessLockings))
                {
                    LogSystem.Warn("Rollback du lieu HisProcessLocking that bai." + LogUtil.TraceData("recentCreateProcessLockings", this.recentCreateProcessLockings));
                }
                this.recentCreateProcessLockings = null;
            }
        }

        private void RollBack()
        {
            this.TruncateProcessLocking();
            this.hisExpMestUpdate.RollbackData();
        }
    }
}
