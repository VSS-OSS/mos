using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Aggr.Unapprove
{
    class ImpMestProcessor : BusinessBase
    {
        internal ImpMestProcessor()
            : base()
        {
        }

        internal ImpMestProcessor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Bind ID phieu tong hop vao sqlParams (ben goi Execute(sqls, sqlParams)).
        /// </summary>
        internal bool Run(HIS_IMP_MEST aggrImpMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                sqls.Add("UPDATE HIS_IMP_MEST_MEDICINE IMM SET AMOUNT = REQ_AMOUNT WHERE EXISTS (SELECT 1 FROM HIS_IMP_MEST IMP WHERE IMP.AGGR_IMP_MEST_ID = :" + SqlBind.AddP(sqlParams, aggrImpMest.ID) + " AND IMM.IMP_MEST_ID = IMP.ID) AND AMOUNT <> REQ_AMOUNT");
                sqls.Add("UPDATE HIS_IMP_MEST_MATERIAL IMM SET AMOUNT = REQ_AMOUNT WHERE EXISTS (SELECT 1 FROM HIS_IMP_MEST IMP WHERE IMP.AGGR_IMP_MEST_ID = :" + SqlBind.AddP(sqlParams, aggrImpMest.ID) + " AND IMM.IMP_MEST_ID = IMP.ID) AND AMOUNT <> REQ_AMOUNT");
                sqls.Add("UPDATE HIS_IMP_MEST SET IMP_MEST_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__REQUEST + ", APPROVAL_LOGINNAME = NULL, APPROVAL_USERNAME = NULL, APPROVAL_TIME = NULL WHERE AGGR_IMP_MEST_ID = :" + SqlBind.AddP(sqlParams, aggrImpMest.ID));
                sqls.Add("UPDATE HIS_IMP_MEST SET IMP_MEST_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__REQUEST + ", APPROVAL_LOGINNAME = NULL, APPROVAL_USERNAME = NULL, APPROVAL_TIME = NULL WHERE ID = :" + SqlBind.AddP(sqlParams, aggrImpMest.ID));

                //Update lai doi tuong de tra ve cho client
                aggrImpMest.IMP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__REQUEST;
                aggrImpMest.APPROVAL_LOGINNAME = null;
                aggrImpMest.APPROVAL_USERNAME = null;
                aggrImpMest.APPROVAL_TIME = null;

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
    }
}
