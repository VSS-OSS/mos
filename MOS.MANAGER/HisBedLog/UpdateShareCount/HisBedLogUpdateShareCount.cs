using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisBedLog.UpdateShareCount
{
    class HisBedLogUpdateShareCount: BusinessBase
    {
        private List<HIS_BED_LOG> beforeUpdateHisBedLogs = new List<HIS_BED_LOG>();

        internal HisBedLogUpdateShareCount()
            : base()
        {
        }

        internal HisBedLogUpdateShareCount(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        internal bool Run(UpdateShareCountSDO data, ref List<HIS_BED_LOG> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBedLogUpdateShareCountCheck updateChecker = new HisBedLogUpdateShareCountCheck(param);
                HisTreatmentBedRoomCheck treatmentBedRoomChecker = new HisTreatmentBedRoomCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

                List<HIS_BED_LOG> bedLogs = null;
                List<HIS_TREATMENT_BED_ROOM> treatmentBedRooms = new List<HIS_TREATMENT_BED_ROOM>();
                List<HIS_TREATMENT> treatments = new List<HIS_TREATMENT>();

                valid = valid && updateChecker.IsValidCheck(data, ref bedLogs);
                List<long> TreatmentBedRoomIds = IsNotNullOrEmpty(bedLogs) ? bedLogs.Select(o => o.TREATMENT_BED_ROOM_ID).ToList() : null;
                List<long> bedLogIds = IsNotNullOrEmpty(bedLogs) ? bedLogs.Select(o => o.ID).ToList() : null;

                valid = valid && treatmentBedRoomChecker.VerifyIds(TreatmentBedRoomIds, treatmentBedRooms);

                List<long> treatIds = IsNotNullOrEmpty(treatmentBedRooms) ? treatmentBedRooms.Select(o => o.TREATMENT_ID).ToList() : null;
                valid = valid && treatmentChecker.VerifyIds(treatIds, treatments);
                
                if (valid)
                {
                    HisBedLogViewFilterQuery bedLogFilter = new HisBedLogViewFilterQuery();
                    bedLogFilter.IDs = bedLogIds;
                    List<V_HIS_BED_LOG> vBedLogs = new HisBedLogGet().GetView(bedLogFilter);

                    List<long> bedLogIdUpdates = new List<long>();
                    List<long> treatIsPauseIds = new List<long>();
                    if (IsNotNullOrEmpty(treatments))
                    {
                        foreach (var treat in treatments)
                        {
                            List<long> bedLogIdChecks = null;
                            if (treat.IS_ACTIVE == Constant.IS_TRUE || treat.IS_PAUSE == Constant.IS_FALSE || treat.IS_PAUSE == null)
                            {
                                bedLogIdChecks = vBedLogs.Where(o => o.TREATMENT_ID == treat.ID).Select(s => s.ID).ToList();
                            }
                            if (treat.IS_PAUSE == Constant.IS_TRUE)
                            {
                                treatIsPauseIds.Add(treat.ID);
                            }
                            if (IsNotNullOrEmpty(bedLogIdChecks))
                            {
                                bedLogIdUpdates.AddRange(bedLogIdChecks);
                            }
                        }
                    }

                    List<HIS_SERE_SERV_BILL> SSBills = null;
                    if (IsNotNullOrEmpty(treatIsPauseIds))
                    {
                        HisSereServBillFilterQuery ssBillFilter = new HisSereServBillFilterQuery();
                        ssBillFilter.TDL_TREATMENT_IDs = treatIsPauseIds;
                        SSBills = new HisSereServBillGet().Get(ssBillFilter);
                    }

                    //Lọc lại thông tin lịch sử giường thuộc các hồ sơ thỏa mãn 1 trong 3 các điều kiện: Chưa bị khóa viện phí, Kết thúc điều trị nhưng chưa thanh toán,Chưa kết thúc điều trị
                    List<V_HIS_BED_LOG> updates = IsNotNullOrEmpty(vBedLogs) ? vBedLogs.Where(o => bedLogIdUpdates.Contains(o.ID) 
                        || (IsNotNullOrEmpty(treatIsPauseIds) && treatIsPauseIds.Contains(o.TREATMENT_ID) && !IsNotNullOrEmpty(SSBills))).ToList() : null;

                    if (IsNotNullOrEmpty(updates))
                    {
                        List<long> lstBedLogId = updates.Select(o => o.ID).ToList();
                        List<HIS_BED_LOG> bedLogUpdates = bedLogs.Where(o => IsNotNullOrEmpty(lstBedLogId) && lstBedLogId.Contains(o.ID)).ToList();
                        if (IsNotNullOrEmpty(bedLogUpdates))
                        {
                            this.beforeUpdateHisBedLogs.AddRange(bedLogUpdates);
                            bedLogUpdates.ForEach(o => o.SHARE_COUNT = data.ShareCount);

                            if (!DAOWorker.HisBedLogDAO.UpdateList(bedLogUpdates))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBedLog_CapNhatThatBai);
                                throw new Exception("Cap nhat thong tin HisBedLog that bai." + LogUtil.TraceData("bedLogUpdates:", string.Join(",", bedLogUpdates)));
                            }
                            resultData = bedLogUpdates;
                            result = true;

                            List<V_HIS_BED_LOG_4> vBedLog4s = null;
                            List<long> bLogIdMessages = bedLogUpdates.Select(o => o.ID).ToList();
                            if (IsNotNullOrEmpty(bLogIdMessages))
                            {
                                HisBedLogView4FilterQuery bedFilter = new HisBedLogView4FilterQuery();
                                bedFilter.IDs = bLogIdMessages;
                                vBedLog4s = new HisBedLogGet().GetView4(bedFilter);
                            }
                            if (IsNotNullOrEmpty(vBedLog4s))
                            {
                                List<string> messageLogs = new List<string>();
                                foreach (var item in vBedLog4s)
                                {
                                    string message = string.Format("Gán giường nằm ghép theo lịch sửa giường. TREATMENT_CODE: {0}, Giường: {1}, số lượng nằm ghép: {2}", item.TREATMENT_CODE, item.BED_NAME, item.SHARE_COUNT);
                                    messageLogs.Add(message);
                                }

                                if (IsNotNullOrEmpty(messageLogs))
                                {
                                    new EventLogGenerator(EventLog.Enum.HisBedLog_SuaThongTinLichSuGiuong, string.Join(". ", messageLogs)).Run();
                                }
                            }
                        }
                        else
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                            LogSystem.Warn("Không tồn tại lịch sử giường thuộc các hồ sơ thỏa mãn 1 trong các điều kiện: Chưa bị khóa viện phí, Kết thúc điều trị nhưng chưa thanh toán, Chưa kết thúc điều trị bedLogs:" + string.Join(",", bedLogs));
                        }
                    }
                    else
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("Không tồn tại lịch sử giường thuộc các hồ sơ thỏa mãn 1 trong các điều kiện: Chưa bị khóa viện phí, Kết thúc điều trị nhưng chưa thanh toán, Chưa kết thúc điều trị vBedLogs:" + string.Join(",", vBedLogs));
                    }
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisBedLogs))
            {
                if (!DAOWorker.HisBedLogDAO.UpdateList(this.beforeUpdateHisBedLogs))
                {
                    LogSystem.Warn("Rollback du lieu HisBedLog that bai, can kiem tra lai." + LogUtil.TraceData("HisBedLogs", this.beforeUpdateHisBedLogs));
                }
                this.beforeUpdateHisBedLogs = null; //tranh goi rollback 2 lan
            }
        }
    }
}
