using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMedicineBean.Handle
{
    class HisMedicineBeanUnlockByExpMest : BusinessBase
    {
        internal HisMedicineBeanUnlockByExpMest()
            : base()
        {

        }

        internal HisMedicineBeanUnlockByExpMest(CommonParam paramUnlock)
            : base(paramUnlock)
        {

        }

        /// <summary>
        /// Cap nhat toan bo danh sach thanh mo khoa
        /// </summary>
        /// <param name="listData"></param>
        /// <returns></returns>
        //them sqlParams: bind IN-list (thay AddInClause); caller chay bang Execute(List, Dictionary)
        internal string GenSql(List<long> expMestMedicineIds, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(expMestMedicineIds))
            {
                return "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL WHERE " + SqlBind.AddIn(sqlParams, "EXP_MEST_MEDICINE_ID", expMestMedicineIds);
            }
            return null;
        }
    }
}
