using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTracking;
using MOS.MANAGER.HisTreatment;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.MANAGER.Config;
using MOS.UTILITY;
namespace MOS.MANAGER.HisSpecialistExam
{
    partial class HisSpecialistExamUpdate : BusinessBase
    {
        private const short INVITE_TYPE__HOI_CHAN = 2;

        private List<HIS_SPECIALIST_EXAM> beforeUpdateHisSpecialistExams = new List<HIS_SPECIALIST_EXAM>();
        private List<HIS_TRACKING> beforeCreateHisTrackings = new List<HIS_TRACKING>();
        private List<HIS_TRACKING> beforeUpdateHisTrackings = new List<HIS_TRACKING>();

        internal HisSpecialistExamUpdate()
            : base()
        {

        }

        internal HisSpecialistExamUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SPECIALIST_EXAM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                HisTrackingCheck trackingChecker = new HisTrackingCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

                HIS_TRACKING trackingRaw = null;
                HIS_TRACKING tracking = null;
                HIS_TREATMENT treatment = null;

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyUrgencyLevel(data);
                HIS_SPECIALIST_EXAM raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.IsNotExpiredForApproval(raw, data);
                valid = valid && (!this.IsApprovalContentChanged(raw, data) || checker.IsNotLockedByDebate(raw));
                if (data.TRACKING_ID.HasValue)
                {
                    valid = valid && trackingChecker.VerifyId(data.TRACKING_ID.Value, ref trackingRaw);
                }
                valid = valid && treatmentChecker.VerifyId(data.TREATMENT_ID.Value, ref treatment);

                if (valid)
                {
                    if (!this.ProcessTracking(raw, data, trackingRaw, ref tracking))
                    {
                        throw new Exception("Xu ly to dieu tri that bai");
                    }
                    if (tracking != null)
                    {
                        data.TRACKING_ID = tracking.ID;
                    }
                    if (!DAOWorker.HisSpecialistExamDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSpecialistExam that bai." + LogUtil.TraceData("data", data));
                    }
                    this.beforeUpdateHisSpecialistExams.Add(raw);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                //Tra lai to dieu tri da tao/sua trong ProcessTracking khi cap nhat phieu that bai
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// TK-248: Co thay doi trang thai duyet hoac noi dung duyet (y kien, dien bien, PP xu ly, y lenh, nguoi duyet, chan doan) hay khong
        /// </summary>
        private bool IsApprovalContentChanged(HIS_SPECIALIST_EXAM raw, HIS_SPECIALIST_EXAM data)
        {
            if (raw == null || data == null)
            {
                return false;
            }
            return raw.IS_APPROVAL != data.IS_APPROVAL
                || !IsSameText(raw.EXAM_EXECUTE_CONTENT, data.EXAM_EXECUTE_CONTENT)
                || !IsSameText(raw.CONTENT, data.CONTENT)
                || !IsSameText(raw.MEDICAL_INSTRUCTION, data.MEDICAL_INSTRUCTION)
                || !IsSameText(raw.EXAM_EXCUTE, data.EXAM_EXCUTE)
                || !IsSameText(raw.EXAM_EXECUTE_LOGINNAME, data.EXAM_EXECUTE_LOGINNAME)
                || !IsSameText(raw.EXAM_EXECUTE_USERNAME, data.EXAM_EXECUTE_USERNAME)
                || !IsSameText(raw.ICD_CODE, data.ICD_CODE)
                || !IsSameText(raw.ICD_NAME, data.ICD_NAME)
                || !IsSameText(raw.ICD_SUB_CODE, data.ICD_SUB_CODE)
                || !IsSameText(raw.ICD_TEXT, data.ICD_TEXT);
        }

        private static bool IsSameText(string a, string b)
        {
            return string.Equals((a ?? "").Trim(), (b ?? "").Trim());
        }

        private bool ProcessTracking(HIS_SPECIALIST_EXAM raw, HIS_SPECIALIST_EXAM data, HIS_TRACKING trackingBeforeUpdate, ref HIS_TRACKING tracking)
        {
            bool result = false;
            try
            {
                //key MOS.HIS_TRACKING.CREATE_FOR_EXAM_DEPARTMENT = 1 va IS_APPROVAL = 1(da duyet) v� INVITE_TYPE = 1 (kham chuyen khoa) thi xu ly
                //Chi tao to dieu tri khoa kham khi phieu VUA chuyen tu chua duyet -> da duyet (tranh tao lap khi phieu da duyet san)
                if (HisTrackingCFG.IS_CREATE_FOR_EXAM_DEPARTMENT && data.IS_APPROVAL == Constant.IS_TRUE && data.INVITE_TYPE == Constant.IS_TRUE
                    && raw.IS_APPROVAL != Constant.IS_TRUE
                    && !raw.EXAM_EXECUTE_TRACKING_ID.HasValue)
                {
                    HIS_TRACKING examDepartmentTracking = new HIS_TRACKING();
                    examDepartmentTracking.TREATMENT_ID = data.TREATMENT_ID ?? data.TREATMENT_ID.Value;

                    //Phan biet 2 nhanh: tien me (IS_EXAM_ANESTHESIA = 1) vs CK thong thuong
                    bool isAnesthesia = data.IS_EXAM_ANESTHESIA == Constant.IS_TRUE;
                    if (isAnesthesia)
                    {
                        //Nhanh tien me: thoi gian = thoi gian kham cua BS gay me, khoa = khoa thuc hien kham tien me
                        examDepartmentTracking.TRACKING_TIME = data.EXAM_TIME ?? data.INVITE_TIME ?? data.INVITE_TIME.Value;
                        examDepartmentTracking.DEPARTMENT_ID = data.EXAM_EXECUTE_DEPARMENT_ID ?? data.INVITE_DEPARMENT_ID;
                    }
                    else
                    {
                        //Nhanh CK thong thuong: to dien bien kham CK -> thoi gian = thoi gian kham (EXAM_TIME), khoa = khoa moi kham
                        examDepartmentTracking.TRACKING_TIME = data.EXAM_TIME ?? data.INVITE_TIME ?? data.INVITE_TIME.Value;
                        examDepartmentTracking.DEPARTMENT_ID = data.INVITE_DEPARMENT_ID;
                    }

                    //Dien bien = noi dung kham cua BS chuyen khoa (Huong xu ly voi tien me)
                    examDepartmentTracking.CONTENT = data.EXAM_EXECUTE_CONTENT;
                    //Y lenh = Y lenh kham (Y lenh truoc mo voi tien me)
                    examDepartmentTracking.MEDICAL_INSTRUCTION = data.EXAM_EXCUTE;

                    examDepartmentTracking.ICD_CODE = data.ICD_CODE;
                    examDepartmentTracking.ICD_NAME = data.ICD_NAME;
                    examDepartmentTracking.ICD_SUB_CODE = data.ICD_SUB_CODE;
                    examDepartmentTracking.ICD_TEXT = data.ICD_TEXT;
                    examDepartmentTracking.ROOM_ID = data.ROOM_ID;
                    if (!DAOWorker.HisTrackingDAO.Create(examDepartmentTracking))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTracking_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("tracking", tracking));
                    }
                    data.EXAM_EXECUTE_TRACKING_ID = examDepartmentTracking.ID;
                    beforeCreateHisTrackings.Add(examDepartmentTracking);
                }

                //Client gui dien bien/y lenh (CONTENT/MEDICAL_INSTRUCTION) khac ban ghi cu -> ghi vao to dieu tri.
                //Hoi chan (INVITE_TYPE = 2) + HIS.Desktop.Plugins.ApprovaleDebate.WriteTrackingOption = 3: chi luu tren phieu,
                //KHONG ghi vao to dieu tri (to moi la to cua BS moi, ghi vao se hien ten BS moi)
                bool isWriteContentToTracking = (!string.Equals(raw.CONTENT, data.CONTENT) || !string.Equals(raw.MEDICAL_INSTRUCTION, data.MEDICAL_INSTRUCTION))
                    && !(data.INVITE_TYPE == INVITE_TYPE__HOI_CHAN && HisTrackingCFG.IS_DEBATE_CONTENT_EXAM_ONLY);

                //Hoi chan (INVITE_TYPE = 2): khong tu tao to moi khi phieu chua co to, tru khi client gui dien bien/y lenh khac ban ghi cu
                if (!raw.TRACKING_ID.HasValue && data.INVITE_TYPE == INVITE_TYPE__HOI_CHAN && !isWriteContentToTracking)
                {
                    result = true;
                }
                else if (!raw.TRACKING_ID.HasValue)
                {
                    tracking = new HIS_TRACKING();
                    tracking.TREATMENT_ID = data.TREATMENT_ID ?? data.TREATMENT_ID.Value;
                    //To moi kham -> thoi gian = thoi gian moi kham (INVITE_TIME), fallback EXAM_TIME
                    if (data.INVITE_TIME.HasValue)
                    {
                        tracking.TRACKING_TIME = data.INVITE_TIME.Value;
                    }
                    else if (data.EXAM_TIME.HasValue)
                    {
                        tracking.TRACKING_TIME = data.EXAM_TIME.Value;
                    }
                    //if (!String.IsNullOrWhiteSpace(data.INVITE_CONTENT))
                    //{
                    //    tracking.CONTENT = data.INVITE_CONTENT;
                    //}
                    //else if (!String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) || !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                    //{
                    //    if (!String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                    //    {
                    //        tracking.CONTENT = data.EXAM_EXECUTE_CONTENT + Environment.NewLine + data.EXAM_EXCUTE;
                    //    }
                    //    else if (String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                    //    {
                    //        tracking.CONTENT = data.EXAM_EXECUTE_CONTENT;
                    //    }
                    //    else
                    //    {
                    //        tracking.CONTENT = data.EXAM_EXECUTE_CONTENT;
                    //    }

                    //}
                    tracking.ICD_CODE = data.ICD_CODE;
                    tracking.ICD_NAME = data.ICD_NAME;
                    tracking.ICD_SUB_CODE = data.ICD_SUB_CODE;
                    tracking.ICD_TEXT = data.ICD_TEXT;
                    tracking.DEPARTMENT_ID = data.INVITE_DEPARMENT_ID;
                    tracking.ROOM_ID = data.ROOM_ID;
                    tracking.CONTENT = data.CONTENT;
                    tracking.MEDICAL_INSTRUCTION = data.MEDICAL_INSTRUCTION;
                    if (!DAOWorker.HisTrackingDAO.Create(tracking))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTracking_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTracking that bai." + LogUtil.TraceData("tracking", tracking));
                    }
                    result = true;
                    beforeCreateHisTrackings.Add(tracking);
                }
                else
                {
                    bool isUpdate = false;
                    HIS_TRACKING trackingUpdate = new HIS_TRACKING();
                    if (isWriteContentToTracking)
                    {
                        isUpdate = true;
                        beforeUpdateHisTrackings.Add(trackingBeforeUpdate);
                        AutoMapper.Mapper.CreateMap<HIS_TRACKING, HIS_TRACKING>();
                        trackingUpdate = AutoMapper.Mapper.Map<HIS_TRACKING>(trackingBeforeUpdate);
                        trackingUpdate.CONTENT = data.CONTENT;
                        trackingUpdate.MEDICAL_INSTRUCTION = data.MEDICAL_INSTRUCTION;
                        //Khi bat cau hinh tao to dieu tri rieng cho khoa kham (CREATE_FOR_EXAM_DEPARTMENT),
                        //to moi kham (to nay) phai giu nguyen thoi gian moi kham (INVITE_TIME), khong nhay sang EXAM_TIME khi duyet.
                        if (!HisTrackingCFG.IS_CREATE_FOR_EXAM_DEPARTMENT)
                        {
                            trackingUpdate.TRACKING_TIME = data.EXAM_TIME.HasValue ? data.EXAM_TIME.Value : trackingUpdate.TRACKING_TIME;
                        }
                    }
                    else if (!string.Equals(raw.INVITE_CONTENT, data.INVITE_CONTENT))
                    {
                        isUpdate = true;
                        beforeUpdateHisTrackings.Add(trackingBeforeUpdate);
                        AutoMapper.Mapper.CreateMap<HIS_TRACKING, HIS_TRACKING>();
                        trackingUpdate = AutoMapper.Mapper.Map<HIS_TRACKING>(trackingBeforeUpdate);
                        trackingUpdate.CONTENT = data.INVITE_CONTENT;
                        //Khi bat cau hinh tao to dieu tri rieng cho khoa kham (CREATE_FOR_EXAM_DEPARTMENT),
                        //to moi kham (to nay) phai giu nguyen thoi gian moi kham (INVITE_TIME), khong nhay sang EXAM_TIME khi duyet.
                        if (!HisTrackingCFG.IS_CREATE_FOR_EXAM_DEPARTMENT)
                        {
                            trackingUpdate.TRACKING_TIME = data.EXAM_TIME.HasValue ? data.EXAM_TIME.Value : trackingUpdate.TRACKING_TIME;
                        }
                    }
                    //Khi bat cau hinh tao to dieu tri rieng cho khoa kham (CREATE_FOR_EXAM_DEPARTMENT),
                    //noi dung duyet (EXAM_EXECUTE_CONTENT/EXAM_EXCUTE) da duoc ghi vao to khoa kham moi tao o khoi tren.
                    //KHONG duoc de len to moi kham (to nay) -> phai giu nguyen noi dung moi kham (INVITE_CONTENT) ban dau.
                    //Hoi chan (INVITE_TYPE = 2): y kien BS hoi chan chi luu tren phieu, KHONG de len to moi cua khoa moi
                    else if (!HisTrackingCFG.IS_CREATE_FOR_EXAM_DEPARTMENT && data.INVITE_TYPE != INVITE_TYPE__HOI_CHAN
                        && (!string.Equals(raw.EXAM_EXECUTE_CONTENT, data.EXAM_EXECUTE_CONTENT) || !string.Equals(raw.EXAM_EXCUTE, data.EXAM_EXCUTE)))
                    {
                        isUpdate = true;
                        AutoMapper.Mapper.CreateMap<HIS_TRACKING, HIS_TRACKING>();
                        trackingUpdate = AutoMapper.Mapper.Map<HIS_TRACKING>(trackingBeforeUpdate);
                        beforeUpdateHisTrackings.Add(trackingBeforeUpdate);
                        //Khi bat cau hinh tao to dieu tri rieng cho khoa kham (CREATE_FOR_EXAM_DEPARTMENT),
                        //to moi kham (to nay) phai giu nguyen thoi gian moi kham (INVITE_TIME), khong nhay sang EXAM_TIME khi duyet.
                        if (!HisTrackingCFG.IS_CREATE_FOR_EXAM_DEPARTMENT)
                        {
                            trackingUpdate.TRACKING_TIME = data.EXAM_TIME.HasValue ? data.EXAM_TIME.Value : trackingUpdate.TRACKING_TIME;
                        }
                        if (!String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                        {
                            trackingUpdate.CONTENT = data.EXAM_EXECUTE_CONTENT + Environment.NewLine + data.EXAM_EXCUTE;
                        }
                        else if (String.IsNullOrWhiteSpace(data.EXAM_EXECUTE_CONTENT) && !String.IsNullOrWhiteSpace(data.EXAM_EXCUTE))
                        {
                            trackingUpdate.CONTENT = data.EXAM_EXECUTE_CONTENT;
                        }
                        else
                        {
                            trackingUpdate.CONTENT = data.EXAM_EXECUTE_CONTENT;
                        }
                    }
                    if (isUpdate && !DAOWorker.HisTrackingDAO.Update(trackingUpdate))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTracking_CapNhatThatBai);
                        throw new Exception("Sua thong tin HisTracking that bai." + LogUtil.TraceData("trackingUpdate", trackingUpdate));
                    }
                    result = true;
                }

            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool UpdateList(List<HIS_SPECIALIST_EXAM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                List<HIS_SPECIALIST_EXAM> listRaw = new List<HIS_SPECIALIST_EXAM>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.VerifyUrgencyLevel(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSpecialistExamDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSpecialistExam that bai." + LogUtil.TraceData("listData", listData));
                    }

                    this.beforeUpdateHisSpecialistExams.AddRange(listRaw);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool UnApproval(HIS_SPECIALIST_EXAM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSpecialistExamCheck checker = new HisSpecialistExamCheck(param);
                HisTrackingCheck trackingChecker = new HisTrackingCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

                HIS_TRACKING trackingRaw = null;

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyUrgencyLevel(data);
                HIS_SPECIALIST_EXAM raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.IsNotLockedByDebate(raw);
                if (data.EXAM_EXECUTE_TRACKING_ID.HasValue)
                {
                    valid = valid && trackingChecker.VerifyId(data.EXAM_EXECUTE_TRACKING_ID.Value, ref trackingRaw);
                }
                //valid = valid && treatmentChecker.VerifyId(data.TREATMENT_ID.Value, ref treatment);

                if (valid)
                {
                    data.EXAM_EXECUTE_TRACKING_ID = null;

                    if (!DAOWorker.HisSpecialistExamDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSpecialistExam_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSpecialistExam that bai." + LogUtil.TraceData("data", data));
                    } 
                    this.beforeUpdateHisSpecialistExams.Add(raw);

                    if (trackingRaw != null && !DAOWorker.HisTrackingDAO.Truncate(trackingRaw))
                    {
                        throw new Exception("Xoa to dieu tri HisTracking that bai");
                    }
                    result = true;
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSpecialistExams))
            {
                if (!DAOWorker.HisSpecialistExamDAO.UpdateList(this.beforeUpdateHisSpecialistExams))
                {
                    LogSystem.Warn("Rollback du lieu HisSpecialistExam that bai, can kiem tra lai." + LogUtil.TraceData("HisSpecialistExams", this.beforeUpdateHisSpecialistExams));
                }
                this.beforeUpdateHisSpecialistExams = null;
            }
            if (IsNotNullOrEmpty(this.beforeCreateHisTrackings))
            {
                if (!DAOWorker.HisTrackingDAO.TruncateList(this.beforeCreateHisTrackings))
                {
                    LogSystem.Warn("Rollback du lieu HisTracking that bai, can kiem tra lai." + LogUtil.TraceData("HisTrackings", this.beforeCreateHisTrackings));
                }
                this.beforeCreateHisTrackings = null;
            }
            if (IsNotNullOrEmpty(this.beforeUpdateHisTrackings))
            {
                if (!DAOWorker.HisTrackingDAO.UpdateList(this.beforeUpdateHisTrackings))
                {
                    LogSystem.Warn("Rollback du lieu HisTracking that bai, can kiem tra lai." + LogUtil.TraceData("HisTrackings", this.beforeUpdateHisTrackings));
                }
                this.beforeUpdateHisTrackings = null;
            }
        }
    }
}
