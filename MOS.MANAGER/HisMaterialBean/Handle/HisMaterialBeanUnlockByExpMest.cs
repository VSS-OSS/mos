using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMaterialBean.Handle
{
    class HisMaterialBeanUnlockByExpMest : BusinessBase
    {
        internal HisMaterialBeanUnlockByExpMest()
            : base()
        {

        }

        internal HisMaterialBeanUnlockByExpMest(CommonParam paramUnlock)
            : base(paramUnlock)
        {

        }

        /// <summary>
        /// Cap nhat toan bo danh sach thanh mo khoa
        /// </summary>
        /// <param name="listData"></param>
        /// <returns></returns>
        //them sqlParams: bind IN-list (thay AddInClause); caller chay bang Execute(List, Dictionary)
        internal string GenSql(List<long> expMestMaterialIds, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(expMestMaterialIds))
            {
                return "UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, EXP_MEST_MATERIAL_ID = NULL WHERE " + SqlBind.AddIn(sqlParams, "EXP_MEST_MATERIAL_ID", expMestMaterialIds);
            }
            return null;
        }
    }
}
