using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestBlood;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.Common.Delete
{
    class BloodProcessor : BusinessBase
    {
        List<long> BloodIds;

        internal BloodProcessor(CommonParam param)
            : base(param)
        {
            
        }

        internal bool Run(HIS_EXP_MEST expMest, ref List<string> listSql, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (expMest != null)
                {
                    List<HIS_EXP_MEST_BLOOD> byExpMestId = new HisExpMestBloodGet().GetByExpMestId(expMest.ID);
                    if (IsNotNullOrEmpty(byExpMestId))
                    {
                        BloodIds = new List<long>();
                        foreach (HIS_EXP_MEST_BLOOD item3 in byExpMestId)
                        {
                            if (item3.IS_ACTIVE != 1)
                            {
                                MessageUtil.SetMessage(base.param, Message.Enum.DuLieuDangBiKhoa);
                                LogSystem.Error("Ton tai HIS_EXP_MEST_BLOOD dang bi khoa" + LogUtil.TraceData("expMestBlood", item3));
                                return false;
                            }
                            if (item3.IS_EXPORT == 1)
                            {
                                BugUtil.SetBugCode(base.param, Bug.Enum.KXDDDuLieuCanXuLy);
                                LogSystem.Error("Ton tai HIS_EXP_MEST_BLOOD o trang thai da xuat IS_EXPORT = 1" + LogUtil.TraceData("expMestBlood", item3));
                                return false;
                            }
                            BloodIds.Add(item3.BLOOD_ID);
                        }
                        string item = "DELETE HIS_EXP_MEST_BLOOD WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID);
                        string item2 = new StringBuilder().Append(DAOWorker.SqlDAO.AddInClause(BloodIds, "UPDATE HIS_BLOOD SET IS_ACTIVE = 1 WHERE %IN_CLAUSE% ", "ID")).ToString();
                        listSql.Add(item);
                        listSql.Add(item2);
                    }
                }
                flag = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                flag = false;
                base.param.HasException = true;
            }
            return flag;
        }

    }
}
