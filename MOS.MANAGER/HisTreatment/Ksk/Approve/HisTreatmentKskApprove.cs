using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Ksk.Approve
{
    class HisTreatmentKskApprove : BusinessBase
    {
        internal HisTreatmentKskApprove()
            : base()
        {

        }

        internal HisTreatmentKskApprove(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<long> data, ref List<HIS_TREATMENT> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_TREATMENT> listRaw = new List<HIS_TREATMENT>();
                HisTreatmentKskCheck checker = new HisTreatmentKskCheck(param);
                HisTreatmentCheck commonChecker = new HisTreatmentCheck(param);
                valid = valid && IsNotNullOrEmpty(data);
                valid = valid && commonChecker.VerifyIds(data, listRaw);
                valid = valid && commonChecker.IsUnpause(listRaw);
                valid = valid && commonChecker.IsUnTemporaryLock(listRaw);
                valid = valid && commonChecker.IsUnLock(listRaw);
                valid = valid && commonChecker.IsUnLockHein(listRaw);
                valid = valid && checker.IsKskTreatment(listRaw);
                valid = valid && checker.IsNotApprove(listRaw);

                if (valid)
                {
                    string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    long time = Inventec.Common.DateTime.Get.Now().Value;
                    //IN-list treatment ID noi bo giu inline qua AddInClause; loginname/time bind
                    string sqlTreat = DAOWorker.SqlDAO.AddInClause(data, "UPDATE HIS_TREATMENT SET MODIFIER = :" + SqlBind.AddP(sqlParams, loginname) + ", IS_KSK_APPROVE = 1 WHERE %IN_CLAUSE%", "ID");
                    string sqlTreatInTime = DAOWorker.SqlDAO.AddInClause(data, "UPDATE HIS_TREATMENT SET IN_TIME = :" + SqlBind.AddP(sqlParams, time) + " WHERE IN_TIME > :" + SqlBind.AddP(sqlParams, time) + " AND %IN_CLAUSE%", "ID");
                    sqls.Add(sqlTreat);
                    sqls.Add(sqlTreatInTime);
                    string sqlReq = DAOWorker.SqlDAO.AddInClause(data, "UPDATE HIS_SERVICE_REQ SET TDL_IS_KSK_APPROVE = 1, INTRUCTION_TIME = :" + SqlBind.AddP(sqlParams, time) + " WHERE (IS_DELETE IS NULL OR IS_DELETE <> 1) AND %IN_CLAUSE%", "TREATMENT_ID");
                    sqls.Add(sqlReq);

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls: " + sqls.ToString());
                    }
                    result = true;
                    listRaw.ForEach(o => o.IS_KSK_APPROVE = Constant.IS_TRUE);
                    resultData = listRaw;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }
    }
}
