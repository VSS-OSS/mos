using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    /// <summary>
    /// Cap nhat hang loat KET QUA LIEN THONG (day len cong ECDS) cho nhieu ca benh.
    /// Chi dung 5 cot doi soat (ECDS_CASE_ID, ECDS_CASE_CODE, PUSH_STATE, LAST_PUSH_TIME, PUSH_MESSAGE)
    /// -> build cau UPDATE trong vong for roi Execute 1 luot (mau xoa cua HisAllergyCardUpdateSDO).
    /// </summary>
    partial class HisEcdsDiseaseCasePushResultUpdate : BusinessBase
    {
        // Anh truoc-khi-cap-nhat (dung build SQL nguoc de rollback)
        private List<HIS_ECDS_DISEASE_CASE> beforeUpdateList = new List<HIS_ECDS_DISEASE_CASE>();

        internal HisEcdsDiseaseCasePushResultUpdate()
            : base()
        {

        }

        internal HisEcdsDiseaseCasePushResultUpdate(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<HisEcdsPushResultSDO> data)
        {
            bool result = false;
            try
            {
                // Kiem tra moi ID ton tai + lay ve anh hien tai (truoc khi cap nhat)
                bool valid = true;
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                List<long> listId = data.Select(o => o.ID).Distinct().ToList();
                List<HIS_ECDS_DISEASE_CASE> listRaw = new List<HIS_ECDS_DISEASE_CASE>();
                valid = valid && checker.VerifyIds(listId, listRaw);
                if (!valid)
                {
                    return false;
                }

                long now = Inventec.Common.DateTime.Get.Now() ?? 0;
                string modifier = this.UserName;

                // Build tung cau UPDATE trong vong for
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (var r in data)
                {
                    string sql = "UPDATE HIS_ECDS_DISEASE_CASE SET "
                        + "ECDS_CASE_ID = :" + SqlBind.AddP(sqlParams, r.ECDS_CASE_ID)
                        + ", ECDS_CASE_CODE = :" + SqlBind.AddP(sqlParams, r.ECDS_CASE_CODE)
                        + ", PUSH_STATE = :" + SqlBind.AddP(sqlParams, r.PUSH_STATE)
                        + ", LAST_PUSH_TIME = :" + SqlBind.AddP(sqlParams, r.LAST_PUSH_TIME)
                        + ", PUSH_MESSAGE = :" + SqlBind.AddP(sqlParams, r.PUSH_MESSAGE)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(sqlParams, now)
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, modifier)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, r.ID);
                    sqls.Add(sql);
                }

                // Chay 1 luot sau vong for
                if (IsNotNullOrEmpty(sqls))
                {
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisEcdsDiseaseCase_CapNhatThatBai);
                        throw new Exception("Cap nhat ket qua lien thong HisEcdsDiseaseCase that bai." + LogUtil.TraceData("sqls", sqls));
                    }
                    this.beforeUpdateList.AddRange(listRaw);
                }
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>Khoi phuc 5 cot doi soat ve gia tri truoc khi cap nhat (SQL nguoc).</summary>
        internal void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.beforeUpdateList))
                {
                    long now = Inventec.Common.DateTime.Get.Now() ?? 0;
                    string modifier = this.UserName;
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (var b in this.beforeUpdateList)
                    {
                        string sql = "UPDATE HIS_ECDS_DISEASE_CASE SET "
                            + "ECDS_CASE_ID = :" + SqlBind.AddP(sqlParams, b.ECDS_CASE_ID)
                            + ", ECDS_CASE_CODE = :" + SqlBind.AddP(sqlParams, b.ECDS_CASE_CODE)
                            + ", PUSH_STATE = :" + SqlBind.AddP(sqlParams, b.PUSH_STATE)
                            + ", LAST_PUSH_TIME = :" + SqlBind.AddP(sqlParams, b.LAST_PUSH_TIME)
                            + ", PUSH_MESSAGE = :" + SqlBind.AddP(sqlParams, b.PUSH_MESSAGE)
                            + ", MODIFY_TIME = :" + SqlBind.AddP(sqlParams, now)
                            + ", MODIFIER = :" + SqlBind.AddP(sqlParams, modifier)
                            + " WHERE ID = :" + SqlBind.AddP(sqlParams, b.ID);
                        sqls.Add(sql);
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Rollback ket qua lien thong HisEcdsDiseaseCase that bai, can kiem tra lai." + LogUtil.TraceData("beforeUpdateList", this.beforeUpdateList));
                    }
                    this.beforeUpdateList = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
