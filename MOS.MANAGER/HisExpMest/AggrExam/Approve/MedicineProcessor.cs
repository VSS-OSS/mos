using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisExpMestMetyReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.AggrExam.Approve
{
    class MedicineProcessor : BusinessBase
    {
        internal MedicineProcessor()
            : base()
        {
        }

        internal MedicineProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        internal bool Run(HIS_EXP_MEST aggrExpMest, string loginname, string username, long? approvalTime, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                //thu tu AddP phai trung thu tu placeholder trong text SQL (DAO bind theo vi tri)
                string sql = "UPDATE HIS_EXP_MEST_MEDICINE SET APPROVAL_TIME = :" + SqlBind.AddP(sqlParams, approvalTime)
                    + ", APPROVAL_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginname)
                    + ", APPROVAL_USERNAME = :" + SqlBind.AddP(sqlParams, username)
                    + " WHERE TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, aggrExpMest.ID) + " ";
                sqls.Add(sql);
                return true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
