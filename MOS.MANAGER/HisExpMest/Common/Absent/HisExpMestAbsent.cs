using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisExpMest.Common.Get;

namespace MOS.MANAGER.HisExpMest.Common.Absent
{
    class HisExpMestAbsent : BusinessBase
    {
        private HisExpMestUpdate expMestUpdateProcessor;
        private List<HIS_PROCESSING_LOCK> recentCreateProcessLockings = new List<HIS_PROCESSING_LOCK>();

        internal HisExpMestAbsent()
            : base()
        {
            this.Init();
        }

        internal HisExpMestAbsent(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.expMestUpdateProcessor = new HisExpMestUpdate(param);
        }

        internal bool Run(HisExpMestSDO data)
        {
            bool result = false;
            try
            {
                HIS_EXP_MEST expMest = null;
                WorkPlaceSDO workPlace = null;
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);

                bool valid = true;
                valid = valid && commonChecker.VerifyId(data.ExpMestId, ref expMest);
                valid = valid && this.HasWorkPlaceInfo(data.ReqRoomId, ref workPlace);

                if (valid)
                {
                    Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
                    HIS_EXP_MEST beforeExpMest = Mapper.Map<HIS_EXP_MEST>(expMest);

                    expMest.IS_ABSENT = Constant.IS_TRUE;

                    if (!this.expMestUpdateProcessor.Update(expMest, beforeExpMest))
                    {
                        throw new Exception("Cap nhat vang mat phieu tong hop that bai. Rollback du lieu");
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool Run(HisExpMestSDO data, ref List<V_HIS_EXP_MEST> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST> lstExpMests = new List<HIS_EXP_MEST>();
                WorkPlaceSDO workPlace = null;
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);

                bool valid = true;
                valid = valid && commonChecker.VerifyIds(IsNotNullOrEmpty(data.ExpMestIds) ? data.ExpMestIds : new List<long>() { data.ExpMestId }, lstExpMests);
                valid = valid && this.ProcessingLock(lstExpMests);
                valid = valid && this.HasWorkPlaceInfo(data.ReqRoomId, ref workPlace);

                if (valid)
                {
                    Mapper.CreateMap<List<HIS_EXP_MEST>, List<HIS_EXP_MEST>>();
                    List<HIS_EXP_MEST> beforeExpMest = Mapper.Map<List<HIS_EXP_MEST>>(lstExpMests);
                    lstExpMests.ForEach(o => o.IS_ABSENT = Constant.IS_TRUE);

                    if (!this.expMestUpdateProcessor.UpdateList(lstExpMests, beforeExpMest))
                    {
                        throw new Exception("Cap nhat vang mat phieu tong hop that bai. Rollback du lieu");
                    }
                    resultData = new HisExpMestGet().GetViewByIds(lstExpMests.Select(o => o.ID).ToList());
                    result = true;
                }
                this.TruncateProcessLocking();
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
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

        private void RollbackData()
        {
            this.TruncateProcessLocking();
            this.expMestUpdateProcessor.RollbackData();
        }
    }
}
