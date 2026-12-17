using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.MediRecord
{
    class HisTreatmentApprovalStore : BusinessBase
    {
        internal HisTreatmentApprovalStore()
            : base()
        {

        }

        internal HisTreatmentApprovalStore(CommonParam param)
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

                bool isAuto = HisTreatmentCFG.IS_AUTO_APPROVAL_STORE;
                if (isAuto)
                {
                    //=1 (hoac chua cau hinh): tu dong duyet - giu nguyen hanh vi cu (chan neu da CHOT)
                    valid = valid && checker.IsNotApprovalStore(listRaw);
                }
                else
                {
                    //Khac 1: khong tu dong - chi cho phep toggle tu null (Dat) hoac Dang xu ly=3 (Duyet)
                    valid = valid && this.IsValidManualToggleState(listRaw);
                }

                if (valid)
                {
                    string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    long time = (Inventec.Common.DateTime.Get.Now() ?? 0);

                    if (isAuto)
                    {
                        //Tu dong: tat ca -> CHOT (1)
                        this.UpdateApprovalStoreStt(listRaw, IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__CHOT, loginname, username, time);
                    }
                    else
                    {
                        //Dat: null hoac Tu choi(2) -> Dang xu ly (3) (cho phep Dat lai ho so da Khong dat)
                        List<HIS_TREATMENT> toProcessing = listRaw.Where(o => !o.APPROVAL_STORE_STT_ID.HasValue
                            || o.APPROVAL_STORE_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__TU_CHOI).ToList();
                        //Duyet: Dang xu ly (3) -> CHOT (1)
                        List<HIS_TREATMENT> toApproved = listRaw.Where(o => o.APPROVAL_STORE_STT_ID.HasValue
                            && o.APPROVAL_STORE_STT_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__DANG_XU_LY).ToList();

                        this.UpdateApprovalStoreStt(toProcessing, IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__DANG_XU_LY, loginname, username, time);
                        this.UpdateApprovalStoreStt(toApproved, IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__CHOT, loginname, username, time);
                    }

                    result = true;
                    resultData = listRaw;

                    this.InitThreadSyncEmr(listRaw, time);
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

        //Cap nhat APPROVAL_STORE_STT_ID cho 1 nhom ho so + ghi vet nguoi/thoi gian; xoa dau UNAPPROVAL_*.
        //GIU NGUYEN REJECT_STORE_REASON (2026-08-11): ly do Tu choi la vet tra soat, chi bi ghi de khi Tu choi lai (HisTreatmentRejectStore)
        private void UpdateApprovalStoreStt(List<HIS_TREATMENT> datas, long newStt, string loginname, string username, long time)
        {
            if (!IsNotNullOrEmpty(datas)) return;

            datas.ForEach(o => { o.APPROVAL_STORE_STT_ID = newStt; });

            //bind ca cau theo Dictionary (thu tu AddP/AddIn = thu tu placeholder)
            Dictionary<string, object> ps = new Dictionary<string, object>();
            string sql = "UPDATE HIS_TREATMENT SET APPROVAL_STORE_STT_ID = :" + SqlBind.AddP(ps, newStt) + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                + ", APPROVAL_LOGINNAME = :" + SqlBind.AddP(ps, loginname) + ", APPROVAL_USERNAME = :" + SqlBind.AddP(ps, username) + ", APPROVAL_TIME = :" + SqlBind.AddP(ps, time)
                + ", UNAPPROVAL_LOGINNAME = NULL, UNAPPROVAL_USERNAME = NULL, UNAPPROVAL_TIME = NULL  WHERE " + SqlBind.AddIn(ps, "ID", datas.Select(s => s.ID).ToList());

            if (!DAOWorker.SqlDAO.Execute(sql, ps))
            {
                throw new Exception("Update HisTreatment that bai");
            }
        }

        //Che do khong tu dong (IS_AUTO_APPROVAL_STORE khac 1): cho phep null (de Dat), Dang xu ly=3 (de Duyet), Tu choi=2 (de Dat lai ho so Khong dat). Chi chan CHOT(1).
        private bool IsValidManualToggleState(List<HIS_TREATMENT> datas)
        {
            List<string> invalids = datas != null
                ? datas.Where(o => o.APPROVAL_STORE_STT_ID.HasValue
                    && o.APPROVAL_STORE_STT_ID.Value != IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__DANG_XU_LY
                    && o.APPROVAL_STORE_STT_ID.Value != IMSys.DbConfig.HIS_RS.HIS_TREATMENT.APPROVAL_STORE_STT_ID__TU_CHOI).Select(s => s.TREATMENT_CODE).ToList()
                : null;
            if (IsNotNullOrEmpty(invalids))
            {
                param.Messages.Add(string.Format("Hồ sơ {0} không ở trạng thái phù hợp để Đạt/Duyệt", string.Join(",", invalids)));
                return false;
            }
            return true;
        }

        private void InitThreadSyncEmr(List<HIS_TREATMENT> treatments, long approvalTime)
        {
            try
            {
                Inventec.Common.Logging.LogSystem.Info("HisTreatmentApprovalStore.InitThreadSyncEmr BEGIN. Count: " + (treatments != null ? treatments.Count : 0) + ", approvalTime: " + approvalTime);
                Thread thread = new Thread(() =>
                {
                    try
                    {
                        var uploader = new HisTreatmentUploadEmr(param);
                        foreach (var t in treatments)
                        {
                            Inventec.Common.Logging.LogSystem.Info("HisTreatmentApprovalStore.InitThreadSyncEmr: syncing TreatmentCode = " + t.TREATMENT_CODE);
                            uploader.SyncApprovalStoreToEmr(t, t.APPROVAL_STORE_STT_ID, approvalTime);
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
