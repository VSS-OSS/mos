using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSereServExt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServ.Delete
{
    class HisSereServDeleteSql : BusinessBase
    {
        private List<string> rollbackScripts = new List<string>();

        internal HisSereServDeleteSql()
            : base()
        {
        }

        internal HisSereServDeleteSql(CommonParam paramDelete)
            : base(paramDelete)
        {
        }

        internal bool Run(List<HIS_SERE_SERV> listRaw)
        {
            bool result = true;
            try
            {
                HisSereServCheck hisSereServCheck = new HisSereServCheck(base.param);
                List<long> list = listRaw.Select((HIS_SERE_SERV o) => o.ID).ToList();
                if (IsNotNullOrEmpty(listRaw) && hisSereServCheck.HasNoChild(list) && hisSereServCheck.HasNoBill(listRaw) && hisSereServCheck.HasNoDeposit(list, andNoRepay: false) && hisSereServCheck.HasNoInvoice(listRaw) && hisSereServCheck.HasNoHeinApproval(listRaw))
                {
                    List<string> list2 = new List<string>();
                    list2.Add(DAOWorker.SqlDAO.AddInClause(list, "UPDATE HIS_SERE_SERV SET IS_DELETE = 1, MEDICINE_ID = NULL, MATERIAL_ID = NULL, BLOOD_ID = NULL, EXP_MEST_MEDICINE_ID = NULL, EXP_MEST_MATERIAL_ID = NULL, IS_SENT_EXT = NULL WHERE %IN_CLAUSE% ", "ID"));
                    if (!DAOWorker.SqlDAO.Execute(list2))
                    {
                        throw new Exception("Xoa sere_serv that bai. Rollback du lieu. Ket thuc nghiep vu");
                    }
                    rollbackParams = new Dictionary<string, object>();
                    rollbackScripts = GenerateRollbackSql(listRaw, rollbackParams);
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                Rollback();
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(rollbackScripts))
                {
                    if (!DAOWorker.SqlDAO.Execute(rollbackScripts, rollbackParams))
                    {
                        LogSystem.Warn("Rollback xoa sere_serv that bai");
                    }
                    rollbackScripts = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private List<string> GenerateRollbackSql(List<HIS_SERE_SERV> listRaw, Dictionary<string, object> sqlParams)
        {
            try
            {
                if (IsNotNullOrEmpty(listRaw))
                {
                    List<string> list = new List<string>();
                    foreach (HIS_SERE_SERV item2 in listRaw)
                    {
                        string item = "UPDATE HIS_SERE_SERV SET IS_DELETE = 0, MEDICINE_ID = :" + SqlBind.AddP(sqlParams, item2.MEDICINE_ID) + ", MATERIAL_ID = :" + SqlBind.AddP(sqlParams, item2.MATERIAL_ID) + ", BLOOD_ID = :" + SqlBind.AddP(sqlParams, item2.BLOOD_ID) + ", EXP_MEST_MEDICINE_ID = :" + SqlBind.AddP(sqlParams, item2.EXP_MEST_MEDICINE_ID) + ", EXP_MEST_MATERIAL_ID = :" + SqlBind.AddP(sqlParams, item2.EXP_MEST_MATERIAL_ID) + " WHERE ID = :" + SqlBind.AddP(sqlParams, item2.ID);
                        list.Add(item);
                    }
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }
        private Dictionary<string, object> rollbackParams = new Dictionary<string, object>();

    }
}
