using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.MediRecord
{
    class HisTreatmentUnapprovalStore : BusinessBase
    {
        internal HisTreatmentUnapprovalStore()
            : base()
        {

        }

        internal HisTreatmentUnapprovalStore(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<long> datas, ref List<HIS_TREATMENT> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_TREATMENT> listRaw = new List<HIS_TREATMENT>();
                bool valid = true;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);

                valid = valid && IsNotNullOrEmpty(datas);
                valid = valid && checker.VerifyIds(datas, listRaw);
                valid = valid && checker.HasNoDataStoreId(listRaw);
                valid = valid && checker.IsApprovalStore(listRaw);

                if (valid)
                {
                    listRaw.ForEach(o =>
                    {
                        o.APPROVAL_STORE_STT_ID = null;
                    });
                    string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    long time = (Inventec.Common.DateTime.Get.Now() ?? 0);

                    //bind ca cau theo Dictionary (thu tu AddP/AddIn = thu tu placeholder)
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_TREATMENT SET APPROVAL_STORE_STT_ID = NULL, MODIFIER = :" + SqlBind.AddP(ps, loginname) + ", UNAPPROVAL_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", UNAPPROVAL_USERNAME = :" + SqlBind.AddP(ps, username) + ", UNAPPROVAL_TIME = :" + SqlBind.AddP(ps, time)
                        + ", APPROVAL_LOGINNAME = NULL, APPROVAL_USERNAME = NULL, APPROVAL_TIME = NULL  WHERE " + SqlBind.AddIn(ps, "ID", listRaw.Select(s => s.ID).ToList());

                    if (!DAOWorker.SqlDAO.Execute(sql, ps))
                    {
                        throw new Exception("Update HisTreatment that bai");
                    }

                    result = true;
                    resultData = listRaw;

                    this.InitThreadSyncEmr(listRaw);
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

        private void InitThreadSyncEmr(List<HIS_TREATMENT> treatments)
        {
            try
            {
                Thread thread = new Thread(() =>
                {
                    try
                    {
                        var uploader = new HisTreatmentUploadEmr(param);
                        foreach (var t in treatments)
                        {
                            uploader.SyncApprovalStoreToEmr(t, null, null);
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                    }
                });
                thread.Priority = ThreadPriority.Lowest;
                thread.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
