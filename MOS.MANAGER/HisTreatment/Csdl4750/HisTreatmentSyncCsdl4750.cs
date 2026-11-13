using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Csdl4750
{
    /// <summary>
    /// Day lai dong bo CSDL 4750 thu cong theo danh sach ho so (man hinh quan ly xuat XML)
    /// </summary>
    public class HisTreatmentSyncCsdl4750 : BusinessBase
    {
        internal HisTreatmentSyncCsdl4750()
            : base()
        {

        }

        internal HisTreatmentSyncCsdl4750(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisTreatmentSyncCsdl4750SDO data, ref List<HisTreatmentCsdl4750StatusSDO> resultData)
        {
            bool result = false;
            try
            {
                if (!HisCsdl4750CFG.IS_AUTO_SYNC)
                {
                    param.HasException = true;
                    param.Messages.Add("Chưa cấu hình liên thông CSDL 4750");
                    return false;
                }

                List<HIS_TREATMENT> treatments = new HisTreatmentGet().GetByIds(data.TreatmentIds);
                if (!IsNotNullOrEmpty(treatments))
                {
                    param.HasException = true;
                    param.Messages.Add("Không tìm thấy hồ sơ điều trị");
                    return false;
                }

                //Chi nhanh phai co thong tin ket noi, kiem tra tren toan bo chi nhanh cua danh sach ho so
                List<long> branchIds = treatments.Select(o => o.BRANCH_ID).Distinct().ToList();
                List<long> noConnectionBranchIds = branchIds
                    .Where(o => Csdl4750ConnectionADO.Parse(HisCsdl4750CFG.ConnectionInfo(o)) == null)
                    .ToList();
                if (noConnectionBranchIds.Count == branchIds.Count)
                {
                    param.HasException = true;
                    param.Messages.Add("Chưa cấu hình liên thông CSDL 4750");
                    return false;
                }

                Csdl4750EventType? eventType = GetEventType(data.EventType);
                Csdl4750SyncProcessor processor = new Csdl4750SyncProcessor();

                foreach (HIS_TREATMENT treatment in treatments)
                {
                    try
                    {
                        if (!eventType.HasValue || eventType.Value == Csdl4750EventType.CHECK_IN)
                        {
                            //Day lai thu cong: gui lai ke ca ho so truoc do da gui thanh cong
                            processor.SyncCheckIn(treatment, !eventType.HasValue);
                        }

                        if (!eventType.HasValue || eventType.Value == Csdl4750EventType.EXAM)
                        {
                            processor.SyncExam(treatment, !eventType.HasValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("Day lai dong bo CSDL 4750 that bai. TreatmentId: " + treatment.ID, ex);
                    }
                }

                //Doc lai trang thai sau khi day de man hinh cap nhat hien thi
                List<HIS_TREATMENT> afters = new HisTreatmentGet().GetByIds(data.TreatmentIds);
                resultData = new List<HisTreatmentCsdl4750StatusSDO>();
                if (IsNotNullOrEmpty(afters))
                {
                    foreach (HIS_TREATMENT after in afters)
                    {
                        resultData.Add(new HisTreatmentCsdl4750StatusSDO()
                        {
                            TreatmentId = after.ID,
                            TreatmentCode = after.TREATMENT_CODE,
                            CheckInResult = after.CSDL4750_CHECKIN_RESULT,
                            CheckInDesc = after.CSDL4750_CHECKIN_DESC,
                            CheckInTime = after.CSDL4750_CHECKIN_TIME,
                            ExamResult = after.CSDL4750_EXAM_RESULT,
                            ExamDesc = after.CSDL4750_EXAM_DESC,
                            ExamTime = after.CSDL4750_EXAM_TIME,
                            FinishResult = after.CSDL4750_FINISH_RESULT,
                            FinishDesc = after.CSDL4750_FINISH_DESC,
                            FinishTime = after.CSDL4750_FINISH_TIME,
                            FinishUrl = after.CSDL4750_FINISH_URL
                        });
                    }
                }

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

        /// <summary>
        /// Loai su kien truyen len. Null/khong hop le = day lai tat ca su kien dang loi
        /// </summary>
        private static Csdl4750EventType? GetEventType(long? eventType)
        {
            if (!eventType.HasValue) return null;
            if (eventType.Value == (long)Csdl4750EventType.CHECK_IN) return Csdl4750EventType.CHECK_IN;
            if (eventType.Value == (long)Csdl4750EventType.EXAM) return Csdl4750EventType.EXAM;
            if (eventType.Value == (long)Csdl4750EventType.FINISH) return Csdl4750EventType.FINISH;
            return null;
        }
    }
}
