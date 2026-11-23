using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisImpMest;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using MOS.LibraryBug;

namespace MOS.MANAGER.HisImpMestPropose.Delete
{
    class HisImpMestProposeTruncateSdo : BusinessBase
    {
        private HisImpMestUpdate hisImpMestUpdate;

        internal HisImpMestProposeTruncateSdo()
            : base()
        {
            this.hisImpMestUpdate = new HisImpMestUpdate(param);
        }

        internal HisImpMestProposeTruncateSdo(CommonParam param)
            : base(param)
        {
            this.hisImpMestUpdate = new HisImpMestUpdate(param);
        }

        internal bool Run(HisImpMestProposeDeleteSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HisImpMestProposeCheck hisImpMestProposeCheck = new HisImpMestProposeCheck(base.param);
                WorkPlaceSDO workPlace = null;
                HIS_IMP_MEST_PROPOSE data2 = null;
                if (flag && IsNotNull(data) && hisImpMestProposeCheck.VerifyId(data.Id, ref data2) && hisImpMestProposeCheck.IsUnLock(data2) && HasWorkPlaceInfo(data.WorkingRoomId, ref workPlace) && hisImpMestProposeCheck.CheckWorkingRoom(data.WorkingRoomId, data2) && hisImpMestProposeCheck.IsNotExistsImpMestPay(data2))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    ProcessHisImpMest(data2);
                    ProcessHisImpMestPropose(data2, ref sqls, ref sqlParams);
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls. Xoa HIS_IMP_MEST_PROPOSE that bai. Rollback du lieu. Sql: " + sqls.ToString());
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                Rollback();
                result = false;
            }
            return result;
        }

        private void ProcessHisImpMestPropose(HIS_IMP_MEST_PROPOSE raw, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            string item = "DELETE HIS_IMP_MEST_PROPOSE WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID);
            sqls.Add(item);
        }

        private void ProcessHisImpMest(HIS_IMP_MEST_PROPOSE raw)
        {
            List<HIS_IMP_MEST> impMests = new HisImpMestGet(param).GetByImpMestProposeId(raw.ID);
            if (param.HasException)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.CoLoiXayRa);
                throw new Exception("Co loi xay ra khi get HIS_IMP_MEST the IMP_MEST_PROPOSE_ID");
            }

            if (IsNotNullOrEmpty(impMests))
            {
                Mapper.CreateMap<HIS_IMP_MEST, HIS_IMP_MEST>();
                List<HIS_IMP_MEST> befores = Mapper.Map<List<HIS_IMP_MEST>>(impMests);
                impMests.ForEach(o => o.IMP_MEST_PROPOSE_ID = null);
                if (!this.hisImpMestUpdate.UpdateList(impMests, befores))
                {
                    throw new Exception("hisImpMestUpdate. Cap nhat HIS_IMP_MEST that bai");
                }
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisImpMestUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
