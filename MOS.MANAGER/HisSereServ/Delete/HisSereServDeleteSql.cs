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
        private Dictionary<string, object> rollbackParams = new Dictionary<string, object>();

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
                HisSereServCheck checker = new HisSereServCheck(param);
                List<long> sereServIds = listRaw.Select(o => o.ID).ToList();

                bool valid = IsNotNullOrEmpty(listRaw);
                valid = valid && checker.HasNoChild(sereServIds);
                valid = valid && checker.HasNoBill(listRaw);//Chi cho phep xoa doi voi cac sere_serv chua co bill
                valid = valid && checker.HasNoDeposit(sereServIds, false);
                valid = valid && checker.HasNoInvoice(listRaw);//Chi cho phep xoa doi voi cac sere_serv chua co invoice
                valid = valid && checker.HasNoHeinApproval(listRaw); //da duyet ho so Bao hiem thi ko cho phep sua

                if (valid)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> ps = new Dictionary<string, object>();

                    //Luu y:
                    //+ can cap nhat medicine_id, material_id, blood_id ve null de tranh truong hop fk khi nguoi dung xoa thuoc/vat tu/mau sau khi xoa sere_serv
                    //+ Can cap nhat truong IS_SENT_EXT ve null de phuc vu viec lay du lieu gui sang he thong LIS/PACS
                    sqls.Add("UPDATE HIS_SERE_SERV SET IS_DELETE = 1, MEDICINE_ID = NULL, MATERIAL_ID = NULL, BLOOD_ID = NULL, EXP_MEST_MEDICINE_ID = NULL, EXP_MEST_MATERIAL_ID = NULL, IS_SENT_EXT = NULL WHERE " + SqlBind.AddIn(ps, "ID", sereServIds));

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        throw new Exception("Xoa sere_serv that bai. Rollback du lieu. Ket thuc nghiep vu");
                    }

                    this.rollbackParams = new Dictionary<string, object>();
                    this.rollbackScripts = this.GenerateRollbackSql(listRaw, this.rollbackParams);
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(this.rollbackScripts))
                {
                    if (!DAOWorker.SqlDAO.Execute(this.rollbackScripts, this.rollbackParams))
                    {
                        LogSystem.Warn("Rollback xoa sere_serv that bai");
                    }
                    this.rollbackScripts = null; //tranh truong hop goi rollback 2 lan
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
                    List<string> result = new List<string>();

                    foreach (HIS_SERE_SERV ss in listRaw)
                    {
                        //Gia tri null -> DBNull (SET X = NULL) giong cu
                        string sql = "UPDATE HIS_SERE_SERV SET IS_DELETE = 0, MEDICINE_ID = :" + SqlBind.AddP(sqlParams, ss.MEDICINE_ID)
                            + ", MATERIAL_ID = :" + SqlBind.AddP(sqlParams, ss.MATERIAL_ID)
                            + ", BLOOD_ID = :" + SqlBind.AddP(sqlParams, ss.BLOOD_ID)
                            + ", EXP_MEST_MEDICINE_ID = :" + SqlBind.AddP(sqlParams, ss.EXP_MEST_MEDICINE_ID)
                            + ", EXP_MEST_MATERIAL_ID = :" + SqlBind.AddP(sqlParams, ss.EXP_MEST_MATERIAL_ID)
                            + " WHERE ID = :" + SqlBind.AddP(sqlParams, ss.ID);
                        result.Add(sql);
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }
    }
}
