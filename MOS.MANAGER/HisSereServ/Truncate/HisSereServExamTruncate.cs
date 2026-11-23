using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ.Update;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisSereServ.Truncate
{
    class HisSereServExamTruncate : BusinessBase
    {
        private HisSereServUpdateHein hisSereServUpdateHein;
        private HisSereServUpdateSql hisSereServUpdateSql;

        internal HisSereServExamTruncate()
            : base()
        {
            this.hisSereServUpdateSql = new HisSereServUpdateSql(param);
        }

        internal HisSereServExamTruncate(CommonParam param)
            : base(param)
        {
            this.hisSereServUpdateSql = new HisSereServUpdateSql(param);
        }

        internal bool Run(long sereServId)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_SERE_SERV raw = null;
                HIS_SERVICE_REQ data = null;
                HIS_TREATMENT data2 = null;
                HisSereServExamTruncateCheck hisSereServExamTruncateCheck = new HisSereServExamTruncateCheck(base.param);
                HisSereServCheck hisSereServCheck = new HisSereServCheck(base.param);
                HisServiceReqCheck hisServiceReqCheck = new HisServiceReqCheck(base.param);
                HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
                if (flag && hisSereServCheck.VerifyId(sereServId, ref raw) && hisSereServCheck.IsUnLock(raw) && hisServiceReqCheck.VerifyId(raw.SERVICE_REQ_ID.GetValueOrDefault(), ref data) && hisServiceReqCheck.IsUnLock(data) && hisServiceReqCheck.IsNotFinished(data) && hisSereServExamTruncateCheck.IsExam(raw) && hisSereServExamTruncateCheck.IsCreatorOrAdmin(raw) && hisServiceReqCheck.IsAllowNotChoiceService(data) && hisTreatmentCheck.IsUnLock(data.TREATMENT_ID, ref data2) && hisTreatmentCheck.IsUnTemporaryLock(data2) && hisTreatmentCheck.IsUnpause(data2) && hisTreatmentCheck.IsUnLockHein(data2) && hisSereServCheck.HasNoInvoice(raw) && hisSereServCheck.HasNoBill(raw) && hisSereServCheck.HasNoHeinApproval(raw) && hisSereServCheck.HasNoDeposit(raw.ID, checkRepay: false) && hisSereServCheck.HasNoDebt(new List<long> { raw.ID }))
                {
                    List<HIS_SERE_SERV> byTreatmentId = new HisSereServGet().GetByTreatmentId(data2.ID);
                    Mapper.CreateMap<HIS_SERE_SERV, HIS_SERE_SERV>();
                    List<HIS_SERE_SERV> beforeChanges = Mapper.Map<List<HIS_SERE_SERV>>(byTreatmentId);
                    HIS_SERE_SERV delete = byTreatmentId.FirstOrDefault((HIS_SERE_SERV o) => o.ID == raw.ID);
                    delete.MEDICINE_ID = null;
                    delete.MATERIAL_ID = null;
                    delete.BLOOD_ID = null;
                    delete.EXP_MEST_MATERIAL_ID = null;
                    delete.EXP_MEST_MEDICINE_ID = null;
                    delete.IS_DELETE = 1;
                    delete.SERVICE_REQ_ID = null;
                    List<HIS_SERE_SERV> list = byTreatmentId.Where((HIS_SERE_SERV o) => o.PARENT_ID.HasValue && o.PARENT_ID.Value == delete.ID).ToList();
                    if (IsNotNullOrEmpty(list))
                    {
                        list.ForEach(delegate(HIS_SERE_SERV o)
                        {
                            o.PARENT_ID = null;
                        });
                    }
                    List<long> materialIds = byTreatmentId?.Where((HIS_SERE_SERV o) => o.MATERIAL_ID.HasValue && HisMaterialTypeCFG.IsStentByServiceId(o.SERVICE_ID)).Select((HIS_SERE_SERV o) => o.MATERIAL_ID.Value).ToList();
                    HisSereServSetPrice hisSereServSetPrice = new HisSereServSetPrice(base.param, data2, null, materialIds);
                    foreach (HIS_SERE_SERV item5 in byTreatmentId)
                    {
                        if (item5.ID != delete.ID && (HisMaterialTypeCFG.IsStentByServiceId(item5.SERVICE_ID) || item5.TDL_SERVICE_TYPE_ID == 1))
                        {
                            hisSereServSetPrice.AddPrice(item5, byTreatmentId, item5.TDL_INTRUCTION_TIME, item5.TDL_EXECUTE_BRANCH_ID, item5.TDL_REQUEST_ROOM_ID, item5.TDL_REQUEST_DEPARTMENT_ID, item5.TDL_EXECUTE_ROOM_ID);
                        }
                    }
                    hisSereServUpdateHein = new HisSereServUpdateHein(base.param, data2, verifyTreatment: false);
                    if (!hisSereServUpdateHein.Update(byTreatmentId))
                    {
                        throw new Exception("hisSereServUpdateHein. Ket thuc nghiep vu.");
                    }
                    List<HIS_SERE_SERV> changeList = null;
                    List<HIS_SERE_SERV> oldOfchangeList = null;
                    HisSereServUtil.GetChangeRecord(beforeChanges, byTreatmentId, ref changeList, ref oldOfchangeList);
                    if (IsNotNullOrEmpty(changeList) && !hisSereServUpdateSql.Run(changeList, oldOfchangeList))
                    {
                        throw new Exception("Update HIS_SERE_SERV that bai");
                    }
                    List<string> list2 = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string item = "UPDATE HIS_SERE_SERV_PTTT SET IS_DELETE = 1, TDL_TREATMENT_ID = NULL WHERE SERE_SERV_ID = :" + SqlBind.AddP(dictionary, delete.ID);
                    string item2 = "UPDATE HIS_SERE_SERV_FILE SET IS_DELETE = 1 WHERE SERE_SERV_ID = :" + SqlBind.AddP(dictionary, delete.ID) + " ";
                    string item3 = "UPDATE HIS_SERE_SERV_EXT SET IS_DELETE = 1, BED_LOG_ID = NULL, TDL_SERVICE_REQ_ID = NULL, TDL_TREATMENT_ID = NULL WHERE SERE_SERV_ID = :" + SqlBind.AddP(dictionary, delete.ID) + " ";
                    string item4 = "UPDATE HIS_SERVICE_REQ SET TDL_SERVICE_IDS = NULL WHERE ID = :" + SqlBind.AddP(dictionary, data.ID);
                    list2.Add(item);
                    list2.Add(item2);
                    list2.Add(item3);
                    list2.Add(item4);
                    if (!DAOWorker.SqlDAO.Execute(list2, dictionary))
                    {
                        throw new Exception("Update is_delete = 1 voi HIS_SERE_SERV_PTTT, HIS_SERE_SERV_FILE, HIS_SERE_SERV_EXT that bai.");
                    }
                    new EventLogGenerator(EventLog.Enum.HisSereServ_XoaDichVuKham, $"{raw.TDL_SERVICE_CODE} - {raw.TDL_SERVICE_NAME}").TreatmentCode(data.TDL_TREATMENT_CODE).ServiceReqCode(data.SERVICE_REQ_CODE).Run();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                Rollback();
                base.param.HasException = true;
            }
            return result;
        }

        internal void Rollback()
        {
            this.hisSereServUpdateSql.Rollback();
            if (this.hisSereServUpdateHein != null)
            {
                this.hisSereServUpdateHein.RollbackData();
            }
        }
    }
}
