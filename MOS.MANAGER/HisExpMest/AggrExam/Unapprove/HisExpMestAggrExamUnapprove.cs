using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.MANAGER.HisExpMestBlood;
using MOS.MANAGER.HisExpMestBltyReq;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMatyReq;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisExpMestMetyReq;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;

namespace MOS.MANAGER.HisExpMest.AggrExam.Unapprove
{
    /// <summary>
    /// Huy duyet phieu kham tong hop
    /// - Chỉ ở kho mới cho phép thực hiện
	/// - Chỉ cho phép hủy duyệt nếu phiếu lĩnh đang thực hiện
    /// - Cập nhật trạng thái của exp_mest phiếu lĩnh
	/// - Cập nhật trạng thái exp_mest, service_req với phiếu xuất con là đơn nội trú
	/// - Xóa thông tin duyệt trong exp_mest_medicine/material của các đơn nội trú
    /// - Xóa phiếu lẻ, xóa thông tin duyệt tương ứng với phiếu lẻ. Unlock bean tương ứng với phiếu bù lẻ
    /// </summary>
    partial class HisExpMestAggrExamUnapprove : BusinessBase
    {
        private HisExpMestUpdate hisExpMestUpdate;
        private ChildrenProcessor childrenProcessor;
        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;
        private List<HIS_PROCESSING_LOCK> recentCreateProcessLockings = new List<HIS_PROCESSING_LOCK>();

        internal HisExpMestAggrExamUnapprove()
            : base()
        {
            this.Init();
        }

        internal HisExpMestAggrExamUnapprove(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
            this.childrenProcessor = new ChildrenProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
        }

        internal bool Run(HisExpMestSDO data, ref HIS_EXP_MEST resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                bool valid = true;
                HIS_EXP_MEST aggrExpMest = null;
                HisExpMestAggrExamUnapproveCheck checker = new HisExpMestAggrExamUnapproveCheck(param);
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && checker.IsAllowed(data, ref aggrExpMest);
                valid = valid && checker.IsExists(data.ExpMestId, ref medicines, ref materials);
                valid = valid && commonChecker.IsNotBeingApproved(aggrExpMest);
                if (valid)
                {
                    List<string> sqls = new List<string>();

                    //Update parent
                    string sql = string.Format("UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = {0} WHERE ID = {1}", IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST, aggrExpMest.ID);
                    sqls.Add(sql);

                    if (!this.childrenProcessor.Run(aggrExpMest.ID, ref sqls))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }

                    if (!this.medicineProcessor.Run(aggrExpMest.ID, ref sqls))
                    {
                        throw new Exception("Rollback du lieu");
                    }
                    
                    if (!this.materialProcessor.Run(aggrExpMest.ID, ref sqls))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    //Thuc hien xu ly xoa du lieu o cuoi de phuc vu rollback du lieu
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    // Tra lai trang thai phieu sau khi da huy phieu
                    resultData = new HisExpMestGet().GetById(aggrExpMest.ID);
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisExpMest_HuyDuyetPhieuXuat).ExpMestCode(aggrExpMest.EXP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
            }
            return result;
        }

        internal bool Run(HisExpMestSDO data, ref List<V_HIS_EXP_MEST> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                bool valid = true;
                List<HIS_EXP_MEST> lstAggrExpMests = null;
                HisExpMestAggrExamUnapproveCheck checker = new HisExpMestAggrExamUnapproveCheck(param);
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && checker.IsAlloweds(data, ref lstAggrExpMests);
                valid = valid && this.ProcessingLock(lstAggrExpMests);
                valid = valid && checker.IsExists(data.ExpMestIds, ref medicines, ref materials);
                valid = valid && commonChecker.IsNotBeingApproved(lstAggrExpMests);
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    foreach (var aggrExpMest in lstAggrExpMests)
                    {
                        //Update parent
                        string sql = string.Format("UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = {0} WHERE ID = {1}", IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST, aggrExpMest.ID);
                        sqls.Add(sql);

                        if (!this.childrenProcessor.Run(aggrExpMest.ID, ref sqls))
                        {
                            throw new Exception("Ket thuc nghiep vu");
                        }

                        if (!this.medicineProcessor.Run(aggrExpMest.ID, ref sqls))
                        {
                            throw new Exception("Rollback du lieu");
                        }

                        if (!this.materialProcessor.Run(aggrExpMest.ID, ref sqls))
                        {
                            throw new Exception("Rollback du lieu");
                        }
                    }
                    
                    //Thuc hien xu ly xoa du lieu o cuoi de phuc vu rollback du lieu
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    // Tra lai trang thai phieu sau khi da huy phieu
                    resultData = new HisExpMestGet().GetViewByIds(lstAggrExpMests.Select(o => o.ID).ToList());
                    result = true;
                    foreach (var item in lstAggrExpMests)
                    {
                        new EventLogGenerator(EventLog.Enum.HisExpMest_HuyDuyetPhieuXuat).ExpMestCode(item.EXP_MEST_CODE).Run();
                    }
                }
                this.TruncateProcessLocking();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
                this.TruncateProcessLocking();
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
    }
}
