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
                bool valid = true;
                HIS_HORE_HANDOVER raw = null;
                WorkPlaceSDO workplace = null;
                HisHoreHandoverCheck checker = new HisHoreHandoverCheck(param);
                valid = valid && checker.VerifyId(data.Id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && this.HasWorkPlaceInfo(data.WorkingRoomId, ref workplace);
                valid = valid && checker.CheckSendWorkingRoom(raw, data.WorkingRoomId);
                valid = valid && checker.IsNotReceive(raw);
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<HIS_HORE_HOHA> hisHoreHohas = null;
                    this.ProcessHisHoreHoha(raw, ref hisHoreHohas, ref sqls, ref sqlParams);
                    this.ProcessHisHoreHandover(raw, ref sqls, ref sqlParams);
                    this.ProcessHisHoldReturn(hisHoreHohas, ref sqls, ref sqlParams);

                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls: " + sqls.ToString());
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessHisHoreHoha(HIS_HORE_HANDOVER raw, ref List<HIS_HORE_HOHA> hisHoreHohas, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            List<HIS_HORE_HOHA> horeHohas = new HisHoreHohaGet().GetByHoreHandoverId(raw.ID);
            if (IsNotNullOrEmpty(horeHohas))
            {
                if (!new HisHoreHohaCheck(param).IsUnLock(horeHohas))
                {
                    throw new Exception("Ton tai HIS_HORE_HOHA co IS_ACTIVE = 0");
                }
                string sql = "DELETE HIS_HORE_HOHA WHERE HORE_HANDOVER_ID = :" + SqlBind.AddP(sqlParams, raw.ID);
                sqls.Add(sql);
                hisHoreHohas = horeHohas;
            }
        }

        private void ProcessHisHoreHandover(HIS_HORE_HANDOVER raw, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            string sql = "DELETE HIS_HORE_HANDOVER WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID);
            sqls.Add(sql);
        }

        private void ProcessHisHoldReturn(List<HIS_HORE_HOHA> hisHoreHohas, ref List<string> sqls, ref Dictionary<string, object> sqlParams) //them sqlParams: bind IN-list
        {
            if (IsNotNullOrEmpty(hisHoreHohas))
            {
                string sql = "UPDATE HIS_HOLD_RETURN SET IS_HANDOVERING = NULL WHERE " + SqlBind.AddIn(sqlParams, "ID", hisHoreHohas.Select(s => s.HOLD_RETURN_ID).ToList());
                sqls.Add(sql);
            }
        }
    }
}
