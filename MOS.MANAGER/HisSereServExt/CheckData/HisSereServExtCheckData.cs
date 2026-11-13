using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.CheckExecuteTimes;
using MOS.MANAGER.HisSereServExt.Update;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.CheckSurg.Quota;
using MOS.MANAGER.HisServiceReq.CheckSurgSimultaneily;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServExt.CheckData
{
    class HisSereServExtCheckData : BusinessBase
    {

        internal HisSereServExtCheckData()
            : base()
        {
            this.Init();
        }

        internal HisSereServExtCheckData(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(HisSereServExtSDO data)
        {
            bool valid = true;
            try
            {
                HIS_SERVICE_REQ serviceReq = null;
                HIS_SERE_SERV sereServ = null;
                V_HIS_SERVICE service = null;
                HIS_TREATMENT treatment = null;
                HisSereServExtCheck checkerExt = new HisSereServExtCheck(param);
                HisSereServCheck ssChecker = new HisSereServCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisServiceReqCheck reqChecker = new HisServiceReqCheck(param);
                CheckSurgSimultaneilyProcessor simultaneilyChecker = new CheckSurgSimultaneilyProcessor(param);
                CheckExecuteTimesProcessor executeTimesChecker = new CheckExecuteTimesProcessor(param);
                CheckSurgQuotaProcessor surgChecker = new CheckSurgQuotaProcessor(param);

                valid = valid && checkerExt.VerifyRequireField(data.HisSereServExt);
                valid = valid && ssChecker.VerifyId(data.HisSereServExt.SERE_SERV_ID, ref sereServ);
                valid = valid && this.CheckDuplicateEkipUser(data.HisEkipUsers);
                valid = valid && checkerExt.IsValidMinAndMaxProcessTime(data.HisSereServExt);
                valid = valid && reqChecker.VerifyId(sereServ.SERVICE_REQ_ID.Value, ref serviceReq);
                valid = valid && treatmentChecker.CheckRecordInspection(serviceReq);
                valid = valid && sereServ.TDL_TREATMENT_ID.HasValue;
                valid = valid && treatmentChecker.VerifyId(sereServ.TDL_TREATMENT_ID.Value, ref treatment);
                valid = valid && checkerExt.CheckSurgQuota(sereServ, data.HisEkipUsers);
                //valid = valid && checkerExt.IsValidLoginName(data, sereServ);
                if (HisServiceReqCFG.IS_CHECK_SIMULTANEITY && data.HisSereServExt != null && data.HisSereServExt.BEGIN_TIME.HasValue && data.HisSereServExt.END_TIME.HasValue)
                {
                    service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == sereServ.SERVICE_ID);
                    if (service != null && (!service.ALLOW_SIMULTANEITY.HasValue || service.ALLOW_SIMULTANEITY.Value != Constant.IS_TRUE))
                    {
                        SurgUpdateSDO sugr = new SurgUpdateSDO();
                        sugr.SereServId = sereServ.ID;
                        sugr.EkipUsers = data.HisEkipUsers;
                        sugr.SereServExt = data.HisSereServExt;

                        valid = valid && simultaneilyChecker.CheckConflig(sugr, treatment);
                    }
                }
                if (HisServiceReqCFG.ASSIGN_SERVICE_SIMULTANEITY_OPTION && data.HisSereServExt != null && data.HisSereServExt.BEGIN_TIME.HasValue && data.HisSereServExt.END_TIME.HasValue)
                {
                    List<string> loginnames = new List<string>();
                    if (IsNotNullOrEmpty(data.HisEkipUsers))
                    {
                        List<HIS_EXECUTE_ROLE> roles = HisExecuteRoleCFG.DATA.Where(o => o.ALLOW_SIMULTANEITY != Constant.IS_TRUE).ToList();
                        List<long> executeRoleIds = roles.Select(o => o.ID).ToList();
                        List<HIS_EKIP_USER> ekipUsers = data.HisEkipUsers.Where(o => executeRoleIds.Contains(o.EXECUTE_ROLE_ID)).ToList();

                        loginnames = ekipUsers.Select(o => o.LOGINNAME).ToList();
                    }
                    else
                    {
                        string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        if (!string.IsNullOrWhiteSpace(loginname))
                        {
                            loginnames.Add(loginname);
                        }
                    }

                    HisSereServCheckExecuteTimesSDO sdo = new HisSereServCheckExecuteTimesSDO();
                    sdo.TreatmentId = treatment.ID;
                    sdo.Loginnames = loginnames;
                    sdo.ExecuteTime = new ExecuteTime();
                    sdo.ExecuteTime.BeginTime = data.HisSereServExt.BEGIN_TIME.Value;
                    sdo.ExecuteTime.EndTime = data.HisSereServExt.END_TIME.Value;

                    valid = valid && executeTimesChecker.CheckExecuteTimeLoginNames(sdo);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        private bool CheckDuplicateEkipUser(List<HIS_EKIP_USER> ekipUsers)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(ekipUsers))
                {
                    bool check = ekipUsers.GroupBy(o => new { o.LOGINNAME, o.EXECUTE_ROLE_ID }).Where(grp => grp.Count() > 1).Any();
                    if (check)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSurgServiceReq_TonTaiHaiDongDuLieuTrungNhau);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                valid = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return valid;
        }
    }
}
