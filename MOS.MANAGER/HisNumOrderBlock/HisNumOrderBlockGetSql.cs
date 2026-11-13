using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisNumOrderIssue;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisNumOrderBlock
{
    partial class HisNumOrderBlockGet : BusinessBase
    {
        /// <summary>
        /// Dong cap so da gan vao nghiep vu that hay chua (viec 54282)
        /// </summary>
        private const string SQL_HAS_REFERENCE =
            " ( EXISTS (SELECT 1 FROM HIS_SERVICE_REQ SR WHERE SR.NUM_ORDER_ISSUE_ID = NOI.ID) "
            + "   OR EXISTS (SELECT 1 FROM HIS_TREATMENT   T  WHERE T.NUM_ORDER_ISSUE_ID  = NOI.ID) "
            + "   OR EXISTS (SELECT 1 FROM HIS_APPOINTMENT A  WHERE A.NUM_ORDER_ISSUE_ID  = NOI.ID) ) ";


        internal List<HisNumOrderBlockSDO> GetOccupiedStatus(HisNumOrderBlockOccupiedStatusFilter filter)
        {
            try
            {
                //Chuan hoa ve dau ngay: client gui 8 so hoac kem gio deu chay dung (viec 54282)
                long issueDate = HisNumOrderIssueHoldUtil.NormalizeIssueDate(filter.ISSUE_DATE);
                DateTime issueDateTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(issueDate).Value;
                long day = (long)issueDateTime.DayOfWeek + 1;

                //Cac tham so bind THEO VI TRI: ten :paramN phai khop dung thu tu Add vao paramSql
                List<object> paramSql = new List<object>();

                string sql = "SELECT RT.ID AS ROOM_TIME_ID,RT.FROM_TIME AS ROOM_TIME_FROM,RT.TO_TIME AS ROOM_TIME_TO, RT.ROOM_TIME_NAME, RT.DAY, "
                            + " NOB.FROM_TIME,NOB.TO_TIME,NOB.NUM_ORDER,NOB.ID AS NUM_ORDER_BLOCK_ID, "
                            //"Da dat" duoc suy tu viec CO nghiep vu that tro toi (y lenh/ho so/lich hen),
                            //khong suy tu viec da xoa co giu cho. Nho vay luu hong giua chung thi dong cap so
                            //khong the khoa block vinh vien: het han giu la o tu trong lai (viec 54282).
                            + " (CASE WHEN NOI.ID IS NOT NULL "
                            + "        AND (NOI.HOLD_EXPIRE_TIME IS NULL "
                            + "             OR NOI.HOLD_EXPIRE_TIME >= TO_NUMBER(TO_CHAR(SYSDATE,'YYYYMMDDHH24MISS')) "
                            + "             OR " + SQL_HAS_REFERENCE + ") "
                            + "       THEN 1 END) AS IS_ISSUED, "
                            //Dang giu tam = con han VA chua gan vao nghiep vu nao
                            + " (CASE WHEN NOI.HOLD_EXPIRE_TIME >= TO_NUMBER(TO_CHAR(SYSDATE,'YYYYMMDDHH24MISS')) "
                            + "        AND NOT " + SQL_HAS_REFERENCE
                            + "       THEN 1 END) AS IS_HOLDING, "
                            + " (CASE WHEN NOI.HOLD_EXPIRE_TIME >= TO_NUMBER(TO_CHAR(SYSDATE,'YYYYMMDDHH24MISS')) "
                            + "       THEN NOI.HOLD_EXPIRE_TIME END) AS HOLD_EXPIRE_TIME, "
                            + " NOI.HOLD_OWNER "
                            + " FROM HIS_NUM_ORDER_BLOCK NOB "
                            + " JOIN HIS_ROOM_TIME RT ON RT.ID = NOB.ROOM_TIME_ID "
                            + " LEFT JOIN HIS_NUM_ORDER_ISSUE NOI ON NOI.NUM_ORDER_BLOCK_ID = NOB.ID AND NOI.ISSUE_DATE = :param" + paramSql.Count;
                paramSql.Add(issueDate);

                sql += " WHERE RT.ROOM_ID = :param" + paramSql.Count;
                paramSql.Add(filter.ROOM_ID);

                sql += " AND RT.DAY = :param" + paramSql.Count;
                paramSql.Add(day);

                if (filter.NUM_ORDER_BLOCK_ID.HasValue)
                {
                    sql += " AND NOB.ID = :param" + paramSql.Count;
                    paramSql.Add(filter.NUM_ORDER_BLOCK_ID.Value);
                }
                if (!string.IsNullOrWhiteSpace(filter.FROM_TIME__FROM))
                {
                    sql += " AND NOB.FROM_TIME >= :param" + paramSql.Count;
                    paramSql.Add(filter.FROM_TIME__FROM);
                }
                if (!string.IsNullOrWhiteSpace(filter.TO_TIME__FROM))
                {
                    sql += " AND NOB.TO_TIME >= :param" + paramSql.Count;
                    paramSql.Add(filter.TO_TIME__FROM);
                }

                List<HisNumOrderBlockSDO> result = DAOWorker.SqlDAO.GetSql<HisNumOrderBlockSDO>(sql, paramSql.ToArray());

                //Tinh co IS_MINE o tang ung dung roi xoa HOLD_OWNER: khong lo dinh danh nguoi khac ra kenh ngoai.
                //Khong dung tham so bind cho HOLD_OWNER vi no nam o menh de SELECT, se lam lech thu tu bind.
                //Client khong gui thi lay tu token: o do chinh nguoi goi dang giu phai hien la "cua toi"
                string owner = !string.IsNullOrWhiteSpace(filter.HOLD_OWNER) ? filter.HOLD_OWNER.Trim() : this.UserName;

                if (result != null)
                {
                    foreach (HisNumOrderBlockSDO item in result)
                    {
                        if (!string.IsNullOrWhiteSpace(item.HOLD_OWNER)
                            && !string.IsNullOrWhiteSpace(owner)
                            && item.HOLD_OWNER == owner)
                        {
                            item.IS_MINE = 1;
                        }
                        item.HOLD_OWNER = null;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
