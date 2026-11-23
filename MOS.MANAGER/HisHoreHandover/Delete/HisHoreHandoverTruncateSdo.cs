using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisHoldReturn;
using MOS.MANAGER.HisHoreHoha;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisHoreHandover.Delete
{
    class HisHoreHandoverTruncateSdo : BusinessBase
    {
        internal HisHoreHandoverTruncateSdo()
            : base()
        {

        }

        internal HisHoreHandoverTruncateSdo(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisHoreHandoverSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_HORE_HANDOVER data2 = null;
                WorkPlaceSDO workPlace = null;
                HisHoreHandoverCheck hisHoreHandoverCheck = new HisHoreHandoverCheck(base.param);
                if (flag && hisHoreHandoverCheck.VerifyId(data.Id, ref data2) && hisHoreHandoverCheck.IsUnLock(data2) && HasWorkPlaceInfo(data.WorkingRoomId, ref workPlace) && hisHoreHandoverCheck.CheckSendWorkingRoom(data2, data.WorkingRoomId) && hisHoreHandoverCheck.IsNotReceive(data2))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<HIS_HORE_HOHA> hisHoreHohas = null;
                    ProcessHisHoreHoha(data2, ref hisHoreHohas, ref sqls, ref sqlParams);
                    ProcessHisHoreHandover(data2, ref sqls, ref sqlParams);
                    ProcessHisHoldReturn(hisHoreHohas, ref sqls);
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls: " + sqls.ToString());
                    }
                    result = true;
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

        private void ProcessHisHoreHoha(HIS_HORE_HANDOVER raw, ref List<HIS_HORE_HOHA> hisHoreHohas, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            List<HIS_HORE_HOHA> byHoreHandoverId = new HisHoreHohaGet().GetByHoreHandoverId(raw.ID);
            if (IsNotNullOrEmpty(byHoreHandoverId))
            {
                if (!new HisHoreHohaCheck(base.param).IsUnLock(byHoreHandoverId))
                {
                    throw new Exception("Ton tai HIS_HORE_HOHA co IS_ACTIVE = 0");
                }
                string item = "DELETE HIS_HORE_HOHA WHERE HORE_HANDOVER_ID = :" + SqlBind.AddP(sqlParams, raw.ID);
                sqls.Add(item);
                hisHoreHohas = byHoreHandoverId;
            }
        }

        private void ProcessHisHoreHandover(HIS_HORE_HANDOVER raw, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            string item = "DELETE HIS_HORE_HANDOVER WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID);
            sqls.Add(item);
        }

        private void ProcessHisHoldReturn(List<HIS_HORE_HOHA> hisHoreHohas, ref List<string> sqls)
        {
            if (IsNotNullOrEmpty(hisHoreHohas))
            {
                string sql = DAOWorker.SqlDAO.AddInClause(hisHoreHohas.Select(s => s.HOLD_RETURN_ID).ToList(), "UPDATE HIS_HOLD_RETURN SET IS_HANDOVERING = NULL WHERE %IN_CLAUSE% ", "ID");
                sqls.Add(sql);
            }
        }
    }
}
