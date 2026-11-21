using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisImpMestMedicine;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Aggr.Unapprove
{
    class HisImpMestAggrUnapprove : BusinessBase
    {
        private ImpMestProcessor impMestProcessor;
        private RejectImpMestProcessor rejectImpMestProcessor;

        internal HisImpMestAggrUnapprove()
            : base()
        {
            this.Init();
        }

        internal HisImpMestAggrUnapprove(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.impMestProcessor = new ImpMestProcessor(param);
            this.rejectImpMestProcessor = new RejectImpMestProcessor(param);
        }

        internal bool Run(ImpMestAggrUnapprovalSDO data, ref HIS_IMP_MEST resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_IMP_MEST data2 = null;
                List<HIS_IMP_MEST> rejectedItemImpMests = null;
                WorkPlaceSDO workPlace = null;
                HisImpMestCheck hisImpMestCheck = new HisImpMestCheck(base.param);
                HisImpMestAggrUnapproveCheck hisImpMestAggrUnapproveCheck = new HisImpMestAggrUnapproveCheck(base.param);
                if (flag && hisImpMestCheck.VerifyId(data.ImpMestId, ref data2) && hisImpMestCheck.IsUnLock(data2) && hisImpMestCheck.HasNotInAggrImpMest(data2) && hisImpMestCheck.HasNotMediStockPeriod(data2) && hisImpMestCheck.IsUnLockMediStock(data2) && hisImpMestCheck.IsApproved(data2) && HasWorkPlaceInfo(data.RequestRoomId, ref workPlace) && hisImpMestCheck.IsWorkingAtMediStock(data2, workPlace) && hisImpMestAggrUnapproveCheck.IsValidData(data.ImpMestId, ref rejectedItemImpMests))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!rejectImpMestProcessor.Run(rejectedItemImpMests, ref sqls))
                    {
                        throw new Exception("Tao sql huy phieu hoan thuoc/vat tu bi tu choi duyet that bai");
                    }
                    if (!impMestProcessor.Run(data2, ref sqls, ref sqlParams))
                    {
                        throw new Exception("Tao sql cap nhat tong hop tra that bai");
                    }
                    if (DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        if (IsNotNullOrEmpty(rejectedItemImpMests))
                        {
                            foreach (HIS_IMP_MEST item in rejectedItemImpMests)
                            {
                                new EventLogGenerator(EventLog.Enum.HisImpMest_HuyPhieuNhap).ImpMestCode(item.IMP_MEST_CODE).Run();
                            }
                        }
                        new EventLogGenerator(EventLog.Enum.HisImpMest_HuyDuyetPhieuNhap).ImpMestCode(data2.IMP_MEST_CODE).Run();
                        resultData = data2;
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
