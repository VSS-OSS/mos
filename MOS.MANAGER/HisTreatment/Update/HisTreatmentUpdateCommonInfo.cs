using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisIcd;
using MOS.MANAGER.HisMediRecord;
using MOS.MANAGER.HisPatientProgram;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisProgram;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Update.PayslipInfo;
using MOS.SDO;
using MOS.UTILITY;
using MOS.MANAGER.HisFundAllocation;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisTracking;
using MOS.MANAGER.HisTreatmentExt;
using MOS.MANAGER.HisTreatment.Update.Emergency;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentUpdateCommonInfo : BusinessBase
    {
        private HisMediRecordCreate hisMediRecordCreate;
        private HisPatientProgramCreate hisPatientProgramCreate;
        private HisSereServUpdatePayslipInfo hisSereServUpdatePayslipInfo;
        private HIS_TREATMENT beforeUpdate;
        private HisTreatmentExtUpdate HisTreatmentExtUpdate;
        private HisTreatmentExtCreate HisTreatmentExtCreate;
        private HisPatientTypeAlterTruncate chronicPtaTruncate;
        private HisTreatmentEmergencyInPatient emergencyInPatient;
        private bool isChronicPtaTruncated;

        internal HisTreatmentUpdateCommonInfo()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentUpdateCommonInfo(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisMediRecordCreate = new HisMediRecordCreate(param);
            this.hisPatientProgramCreate = new HisPatientProgramCreate(param);
            this.hisSereServUpdatePayslipInfo = new HisSereServUpdatePayslipInfo(param);
            this.HisTreatmentExtUpdate = new HisTreatmentExtUpdate(param);
            this.HisTreatmentExtCreate = new HisTreatmentExtCreate(param);
            this.chronicPtaTruncate = new HisPatientTypeAlterTruncate(param);
            this.emergencyInPatient = new HisTreatmentEmergencyInPatient(param);
        }

        internal bool Run(HIS_TREATMENT data, ref HIS_TREATMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLockHein(raw);
                valid = valid && checker.IsValidInOutTime(data.IN_TIME, data.OUT_TIME, data.CLINICAL_IN_TIME);
                valid = valid && checker.VerifyIntructionTime(data.OUT_TIME, data.ID);
                valid = valid && this.IsValidFundTime(data.FUND_FROM_TIME, data.FUND_TO_TIME);
                valid = valid && new HisFundAllocationFundInfoCheck(param).IsAllowChange(raw, data.FUND_ID, data.FUND_NUMBER, data.FUND_BUDGET);
                valid = valid && this.IsValidEmergencyInTimeChange(raw, data.IN_TIME);
                if (valid)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();

                    HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(raw);
                    this.beforeUpdate = before;

                    raw.ICD_CODE = data.ICD_CODE;
                    raw.ICD_NAME = data.ICD_NAME;
                    raw.ICD_CAUSE_CODE = data.ICD_CAUSE_CODE;
                    raw.ICD_CAUSE_NAME = data.ICD_CAUSE_NAME;
                    raw.ICD_SUB_CODE = data.ICD_SUB_CODE;
                    raw.ICD_TEXT = data.ICD_TEXT;
                    raw.IN_TIME = data.IN_TIME;
                    raw.OUT_TIME = data.OUT_TIME;
                    raw.CLINICAL_IN_TIME = data.CLINICAL_IN_TIME;
                    raw.IS_NOT_CHECK_LHMP = data.IS_NOT_CHECK_LHMP;
                    raw.IS_NOT_CHECK_LHSP = data.IS_NOT_CHECK_LHSP;
                    raw.TREATMENT_DAY_COUNT = data.TREATMENT_DAY_COUNT;
                    raw.TREATMENT_ORDER = data.TREATMENT_ORDER;
                    raw.NEED_SICK_LEAVE_CERT = data.NEED_SICK_LEAVE_CERT;
                    raw.FUND_ID = data.FUND_ID;
                    raw.FUND_BUDGET = data.FUND_BUDGET;
                    raw.FUND_COMPANY_NAME = data.FUND_COMPANY_NAME;
                    raw.FUND_CUSTOMER_NAME = data.FUND_CUSTOMER_NAME;
                    raw.FUND_FROM_TIME = data.FUND_FROM_TIME;
                    raw.FUND_ISSUE_TIME = data.FUND_ISSUE_TIME;
                    raw.FUND_NUMBER = data.FUND_NUMBER;
                    raw.FUND_PAY_TIME = data.FUND_PAY_TIME;
                    raw.FUND_TO_TIME = data.FUND_TO_TIME;
                    raw.FUND_TYPE_NAME = data.FUND_TYPE_NAME;
                    raw.OWE_TYPE_ID = data.OWE_TYPE_ID; 
                    raw.IS_EMERGENCY = data.IS_EMERGENCY;
                    //raw.IS_TUBERCULOSIS = data.IS_TUBERCULOSIS;
                    //raw.TUBERCULOSIS_CODE = data.TUBERCULOSIS_CODE;
                    //raw.IS_IN_CODE_REQUEST = data.CLINICAL_IN_TIME.HasValue ? new Nullable<short>(MOS.UTILITY.Constant.IS_TRUE) : null;

                    if (!DAOWorker.HisTreatmentDAO.Update(raw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatment that bai." + LogUtil.TraceData("data", data));
                    }
                    if (!this.ProcessEmergencyInTimeChange(raw))
                    {
                        this.Rollback();
                        return false;
                    }

                    resultData = raw;
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisTreatment_SuaThongTinChung, this.LogData(before), this.LogData(resultData))
                        .TreatmentCode(resultData.TREATMENT_CODE)
                        .Run();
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

        internal bool  Run(HisTreatmentCommonInfoUpdateSDO data, ref HisTreatmentCommonInfoUpdateSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HIS_TREATMENT_EXT treatmentExt = null;
                HIS_TREATMENT_EXT RecentTreatmentExt = null;
                HIS_PATIENT_TYPE_ALTER chronicPta = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && checker.VerifyId(data.Id, ref raw);
                valid = valid && checker.IsUnLockHein(raw);
                valid = valid && checker.IsValidInOutTime(data.InTime, data.OutTime, data.ClinicalInTime);
                valid = valid && checker.VerifyIntructionTime(data.OutTime, data.Id);
                valid = valid && this.IsValidFundTime(data.FundFromTime, data.FundToTime);
                valid = valid && new HisFundAllocationFundInfoCheck(param).IsAllowChange(raw, data.FundId, data.FundNumber, data.FundBudget);
                valid = valid && (!data.UpdateOtherPaySourceIdForSereServ || checker.IsUnLock(raw));
                valid = valid && (raw.IS_PAUSE != Constant.IS_TRUE || HisTreatmentCFG.UPDATE_INFO_OPTION);
                valid = valid && checker.IsValidDepartmentInTime(raw.ID, data.InTime);
                valid = valid && this.VerifyTreatmentFinishCheckTracking(data,raw);
                valid = valid && this.IsValidRemoveChronic(data, raw, ref chronicPta);
                valid = valid && this.IsValidEmergencyInTimeChange(raw, data.InTime);

                if (valid)
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();

                    HIS_TREATMENT before = Mapper.Map<HIS_TREATMENT>(raw);
                    this.beforeUpdate = before;
                    raw.ICD_CODE = data.IcdCode;
                    raw.ICD_NAME = data.IcdName;
                    raw.TRADITIONAL_ICD_CODE = data.TraditionalIcdCode;
                    raw.TRADITIONAL_ICD_NAME = data.TraditionalIcdName;
                    raw.TRADITIONAL_ICD_SUB_CODE = data.TraditionalIcdSubCode;
                    raw.TRADITIONAL_ICD_TEXT = data.TraditionalIcdText;
                    raw.ICD_CAUSE_CODE = data.IcdCauseCode;
                    raw.ICD_CAUSE_NAME = data.IcdCauseName;
                    raw.ICD_SUB_CODE = data.IcdSubCode;
                    raw.ICD_TEXT = data.IcdText;
                    raw.IN_TIME = data.InTime;
                    raw.OUT_TIME = data.OutTime;
                    raw.CLINICAL_IN_TIME = data.ClinicalInTime;
                    raw.IS_NOT_CHECK_LHMP = data.IsNotCheckLhmp ? (short?)Constant.IS_TRUE : null;
                    raw.IS_NOT_CHECK_LHSP = data.IsNotCheckLhsp ? (short?)Constant.IS_TRUE : null;
                    raw.TREATMENT_DAY_COUNT = data.TreatmentDayCount;
                    raw.TREATMENT_ORDER = data.TreatmentOrder;
                    raw.NEED_SICK_LEAVE_CERT = data.NeedSickLeaveCert;
                    raw.FUND_ID = data.FundId;
                    raw.FUND_BUDGET = data.FundBudget;
                    raw.FUND_COMPANY_NAME = data.FundCompanyName;
                    raw.FUND_CUSTOMER_NAME = data.FundCustomerName;
                    raw.FUND_FROM_TIME = data.FundFromTime;
                    raw.FUND_ISSUE_TIME = data.FundIssueTime;
                    raw.FUND_NUMBER = data.FundNumber;
                    raw.FUND_PAY_TIME = data.FundPayTime;
                    raw.FUND_TO_TIME = data.FundToTime;
                    raw.FUND_TYPE_NAME = data.FundTypeName;
                    raw.OWE_TYPE_ID = data.OweTypeId;
                    raw.OTHER_PAY_SOURCE_ID = data.OtherPaySourceId;
                    raw.DOCTOR_LOGINNAME = data.DoctorLoginName;
                    raw.DOCTOR_USERNAME = data.DoctorUserName;
                    raw.IS_EMERGENCY = data.IsEmergency ? (short?)Constant.IS_TRUE : null;
                    raw.IN_ICD_CODE = data.InIcdCode;
                    raw.IN_ICD_NAME = data.InIcdName;
                    raw.IN_ICD_SUB_CODE = data.InIcdSubCode;
                    raw.IN_ICD_TEXT = data.InIcdText;
                    raw.IS_TUBERCULOSIS = data.IsTuberculosis;
                    raw.TUBERCULOSIS_CODE = data.TuberculosisCode;
                    raw.HOSPITALIZATION_REASON = data.HospitalizationReason;
                    raw.HOSPITALIZE_REASON_CODE = data.HospitalizeReasonCode;
                    raw.HOSPITALIZE_REASON_NAME = data.HospitalizeReasonName;
                    raw.TDL_PATIENT_NOTE = data.TdlPatientNote;
                    raw.TREATMENT_METHOD = data.TreatmentMethod;
                    raw.PROVISIONAL_DIAGNOSIS = data.ProvisionalDiagnosis;
                    raw.HEIN_PATIENT_TYPE_CODE = data.HeinPatientTypeCode;
                    raw.CUSTOMER_SOURCE_CODE = data.CustomerSourceCode;
                    raw.CUSTOMER_SOURCE_NAME = data.CustomerSourceName;
                    raw.CUSTOMER_SOURCE_DETAIL = data.CustomerSourceDetail;
                    raw.GUARANTEE_LOGINNAME = data.guaranteeLoginname;
                    raw.GUARANTEE_USERNAME = data.guaranteeUsername;
                    raw.GUARANTEE_REASON = data.guaranteeReason;   
                    raw.CUS_SOURCE_DETAIL_LOGINNAMES = data.CustomerSourceDetail;
                    //Co man tinh theo dot dieu tri: chi ghi co ho so, khong ghi co benh nhan, khong sinh dong dien dieu tri
                    if (HisTreatmentCFG.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION && data.IsChronic.HasValue)
                    {
                        raw.IS_CHRONIC = data.IsChronic.Value ? (short?)Constant.IS_TRUE : null;
                    }
                    if (!DAOWorker.HisTreatmentDAO.Update(raw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatment that bai." + LogUtil.TraceData("data", data));
                    }

                    if (chronicPta != null)
                    {
                        if (!this.ProcessRemoveChronicPta(chronicPta))
                        {
                            //Nghiep vu xoa dien dieu tri tu choi (da co thong bao) hoac loi --> hoan tac phan da ghi
                            this.Rollback();
                            return false;
                        }
                        //Doc lai ho so: thu hoi dong dien da cap nhat lai dien dieu tri, CLINICAL_IN_TIME
                        raw = new HisTreatmentGet().GetById(raw.ID);
                    }

                    if (!this.ProcessEmergencyInTimeChange(raw))
                    {
                        this.Rollback();
                        return false;
                    }

                    this.ProcessSereServ(data, raw);
                    this.ProcessTreatmentExt(raw, data, ref treatmentExt, ref RecentTreatmentExt);

                    if (!this.chronicPtaTruncate.CommitDeferredTruncate())
                    {
                        throw new Exception("Xoa dong dien dieu tri ngoai tru do man tinh sinh that bai. Rollback du lieu");
                    }
                    result = true;

                    resultData = data;

                    resultData.InCode = raw.IN_CODE;
                    resultData.EndCode = raw.END_CODE;

                    HisTreatmentLog.Run(raw, before, data,treatmentExt,RecentTreatmentExt, LibraryEventLog.EventLog.Enum.HisTreatment_SuaThongTinChung1);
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

        internal bool Run(HisTreatmentUpdateCareLevelSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT raw = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && checker.VerifyId(data.Id, ref raw);
                valid = valid && checker.IsUnLockHein(raw);
                
                if (valid)
                {
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string sql = string.Format("UPDATE HIS_TREATMENT SET CARE_LEVEL_ID = :{0} WHERE ID = :{1}", SqlBind.AddP(sqlParams, data.CareLevelId), SqlBind.AddP(sqlParams, data.Id));
                    if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
                    {
                        LogSystem.Warn("Update CARE_LEVEL_ID HIS_TREATMENT that bai sql: " + sql.ToString());
                    }
                    result = true;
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

        private void ProcessTreatmentExt(HIS_TREATMENT treatment, HisTreatmentCommonInfoUpdateSDO data, ref HIS_TREATMENT_EXT treatmentExt, ref HIS_TREATMENT_EXT RecentTreatmentExt)
        {
            HisTreatmentExtFilterQuery filter = new HisTreatmentExtFilterQuery();
            filter.TREATMENT_ID = treatment.ID;
            List<HIS_TREATMENT_EXT> treatExts = new HisTreatmentExtGet().Get(filter);
            if (IsNotNullOrEmpty(treatExts))
            {
                Mapper.CreateMap<HIS_TREATMENT_EXT, HIS_TREATMENT_EXT>();
                RecentTreatmentExt = Mapper.Map<HIS_TREATMENT_EXT>(treatExts.FirstOrDefault()); //phuc vu rollback

                foreach (var treatExtUpdate in treatExts)
                {
                    treatExtUpdate.SUBCLINICAL_RESULT = data.SubclinicalResult;
                    treatExtUpdate.CLINICAL_NOTE = data.ClinicalNote;
                }
                if (!this.HisTreatmentExtUpdate.UpdateList(treatExts))
                {
                    throw new Exception("Update HIS_TREATMENT_EXT that bai. Rollback du lieu");
                }
                treatmentExt = treatExts.FirstOrDefault();
            }
            else
            {
                treatmentExt = new HIS_TREATMENT_EXT();
                treatmentExt.TREATMENT_ID = treatment.ID;
                treatmentExt.SUBCLINICAL_RESULT = data.SubclinicalResult;
                treatmentExt.CLINICAL_NOTE = data.ClinicalNote;
                if (!this.HisTreatmentExtCreate.Create(treatmentExt))
                {
                    throw new Exception("Create HIS_TREATMENT_EXT that bai.Rollback du lieu");
                }
            }
        }

        private bool IsValidFundTime(long? fundFromTime, long? fundToTime)
        {
            bool result = true;
            try
            {
                if (fundFromTime.HasValue && fundToTime.HasValue && fundToTime.Value < fundFromTime.Value)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThoigianHieuLucTuLonHonThoiGianHieuLucDen);
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            return result;
        }

        private string LogData(HIS_TREATMENT data)
        {
            if (data != null)
            {
                string thoiGianVaoVien = LogCommonUtil.GetEventLogContent(EventLog.Enum.ThoiGianVaoVien);
                string thoiGianNhapVien = LogCommonUtil.GetEventLogContent(EventLog.Enum.ThoiGianNhapVien);
                string thoiGianRaVien = LogCommonUtil.GetEventLogContent(EventLog.Enum.ThoiGianRaVien);
                string moGioiHanTienThuocBhyt = LogCommonUtil.GetEventLogContent(EventLog.Enum.MoGioiHanTienThuocBhyt);
                string moGioiHanTienBhytTheoChuyenKhoa = LogCommonUtil.GetEventLogContent(EventLog.Enum.MoGioiHanTienBhytTheoChuyenKhoa);
                string nguonChiTraKhac = LogCommonUtil.GetEventLogContent(EventLog.Enum.NguonChiTraKhac);
                string bsDieuTri = LogCommonUtil.GetEventLogContent(EventLog.Enum.BacSyDieuTri);
                string capCuu = LogCommonUtil.GetEventLogContent(EventLog.Enum.CapCuu);

                string otherPaySourceName = data.OTHER_PAY_SOURCE_ID.HasValue ? HisOtherPaySourceCFG.DATA.Where(o => o.ID == data.OTHER_PAY_SOURCE_ID.Value).Select(o => o.OTHER_PAY_SOURCE_NAME).FirstOrDefault() : "";

                string co = LogCommonUtil.GetEventLogContent(EventLog.Enum.Co);
                string khong = LogCommonUtil.GetEventLogContent(EventLog.Enum.Khong);

                string icd1 = data.ICD_CODE != null || data.ICD_NAME != null ? string.Format("({0}) {1}", CommonUtil.NVL(data.ICD_CODE), CommonUtil.NVL(data.ICD_NAME)) : "";
                string icd2 = data.ICD_SUB_CODE != null || data.ICD_TEXT != null ? string.Format("({0}) {1}", CommonUtil.NVL(data.ICD_SUB_CODE), CommonUtil.NVL(data.ICD_TEXT)) : "";

                string icdYhct1 = data.TRADITIONAL_ICD_CODE != null || data.TRADITIONAL_ICD_NAME != null ? string.Format("({0}) {1}", CommonUtil.NVL(data.TRADITIONAL_ICD_CODE), CommonUtil.NVL(data.TRADITIONAL_ICD_NAME)) : "";
                string icdYhct2 = data.TRADITIONAL_ICD_SUB_CODE != null || data.TRADITIONAL_ICD_TEXT != null ? string.Format("({0}) {1}", CommonUtil.NVL(data.TRADITIONAL_ICD_SUB_CODE), CommonUtil.NVL(data.TRADITIONAL_ICD_TEXT)) : "";

                string inTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.IN_TIME);
                string clinicalInTime = data.CLINICAL_IN_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.CLINICAL_IN_TIME.Value) : "";
                string outTime = data.OUT_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.OUT_TIME.Value) : "";
                string isNotCheckLhmp = data.IS_NOT_CHECK_LHMP == Constant.IS_TRUE ? co : khong;
                string isNotCheckLhsp = data.IS_NOT_CHECK_LHSP == Constant.IS_TRUE ? co : khong;
                string tenBsDieuTRi = string.Format("{0} - {1}", CommonUtil.NVL(data.DOCTOR_LOGINNAME), CommonUtil.NVL(data.DOCTOR_USERNAME));
                string isEmergency = data.IS_EMERGENCY == Constant.IS_TRUE ? co : khong;
                return string.Format("ICD: {0} - {1}. ICD YHCT: {2} - {3}. {4}: {5}. {6}: {7}. {8}: {9}. {10}: {11}. {12}: {13}. {14}: {15}. {16}: {17}. {18}: {19}", icd1, icd2, icdYhct1, icdYhct2, thoiGianVaoVien, inTime, thoiGianNhapVien, clinicalInTime, thoiGianRaVien, outTime, moGioiHanTienThuocBhyt, isNotCheckLhmp, moGioiHanTienBhytTheoChuyenKhoa, isNotCheckLhsp, nguonChiTraKhac, otherPaySourceName, bsDieuTri, tenBsDieuTRi, capCuu, isEmergency);
            }
            return "";
        }

        private void ProcessSereServ(HisTreatmentCommonInfoUpdateSDO sdo, HIS_TREATMENT treatment)
        {
            if (sdo.UpdateOtherPaySourceIdForSereServ)
            {
                List<HIS_SERE_SERV> hisSereServs = new HisSereServGet().GetByTreatmentId(sdo.Id);
                hisSereServs.ForEach(o => o.OTHER_PAY_SOURCE_ID = sdo.OtherPaySourceId);

                HisSereServPayslipSDO data = new HisSereServPayslipSDO();
                data.SereServs = hisSereServs;
                data.TreatmentId = treatment.ID;
                data.Field = UpdateField.OTHER_PAY_SOURCE_ID;

                List<HIS_SERE_SERV> resultData = null;
                if (!this.hisSereServUpdatePayslipInfo.Run(data, treatment, false, ref resultData))
                {
                    throw new Exception("Rollback du lieu");
                }
            }
        }

        /// <summary>
        /// Ket thuc dieu tri kiem tra xem co ton tai to dieu tri nao co
        /// thoi gian dieu tri lon hon thoi gian ket thuc dieu tri
        ///các tờ điều trị có thời gian tờ điều trị lớn hơn thời gian ra viện
        /// </summary>
        /// <param name="treatmentId"></param>
        /// <param name="outTime"></param>
        /// <returns></returns>
        private bool VerifyTreatmentFinishCheckTracking(HisTreatmentCommonInfoUpdateSDO sdo, HIS_TREATMENT treatment)
        {
            bool result = true;
            try
            {
                if (treatment != null && sdo.OutTime.HasValue)
                {
                    HisTrackingFilterQuery filter = new HisTrackingFilterQuery();
                    filter.TREATMENT_ID = treatment.ID;
                    filter.TRACKING_TIME_FROM = sdo.OutTime + 1;// TRACKING_TIME > outTime : default  TRACKING_TIME >= outTime
                    List<HIS_TRACKING> trackings = new HisTrackingGet().Get(filter);
                    if (trackings != null && trackings.Count > 0)
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_TonTaiToDieuTriCoThoiGianLonHonThoiGianRaVien);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        /// <summary>
        /// Bo tich "man tinh" (khi bat cau hinh MOS.HIS_TREATMENT.FINISH.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION) ma dong
        /// dien dieu tri cuoi la "Dieu tri ngoai tru" do man tinh sinh (IS_CREATED_BY_CHRONIC):
        /// - Ho so da ket thuc: tu choi ca lan luu, yeu cau mo lai ho so
        /// - Chua ket thuc: tra ve dong can thu hoi (thu hoi trong cung nghiep vu)
        /// Dong ngoai tru khong do man tinh sinh (bac sy tu chuyen) thi khong dong den.
        /// </summary>
        private bool IsValidRemoveChronic(HisTreatmentCommonInfoUpdateSDO sdo, HIS_TREATMENT treatment, ref HIS_PATIENT_TYPE_ALTER chronicPta)
        {
            bool result = true;
            try
            {
                if (!HisTreatmentCFG.CHRONIC_CHANGE_TREATMENT_TYPE_OPTION || sdo.IsChronic != false || treatment == null)
                {
                    return true;
                }

                List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet().GetByTreatmentId(treatment.ID);
                if (ptas == null || ptas.Count <= 1)
                {
                    return true;
                }

                HIS_PATIENT_TYPE_ALTER lastPta = ptas.OrderByDescending(o => o.LOG_TIME).ThenByDescending(o => o.ID).First();
                if (lastPta.TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                    || lastPta.IS_CREATED_BY_CHRONIC != Constant.IS_TRUE)
                {
                    return true;
                }

                if (treatment.IS_PAUSE == Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatient_HoSoDaKetThucKhongBoDuocManTinh, treatment.TREATMENT_CODE);
                    return false;
                }

                chronicPta = lastPta;
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Thu hoi dong dien dieu tri ngoai tru do man tinh sinh. Dong chi bi danh dau xoa, xoa vat ly
        /// (CommitDeferredTruncate) sau khi cap nhat thanh cong toan bo de con hoan tac duoc.
        /// </summary>
        private bool ProcessRemoveChronicPta(HIS_PATIENT_TYPE_ALTER chronicPta)
        {
            DeletePatientTypeAlterSDO deleteSdo = new DeletePatientTypeAlterSDO();
            deleteSdo.PatientTypeAlterId = chronicPta.ID;
            deleteSdo.IsDeleteInCode = false;
            if (!this.chronicPtaTruncate.Truncate(deleteSdo, true))
            {
                LogSystem.Warn("Thu hoi dong dien dieu tri ngoai tru do man tinh sinh that bai. PatientTypeAlterId=" + chronicPta.ID);
                return false;
            }
            this.isChronicPtaTruncated = true;
            return true;
        }

        /// <summary>
        /// Sua gio tiep don cua benh nhan tiep don tai phong Cap cuu: chan truong hop gio moi lam
        /// benh nhan TUT XUONG duoi moc trong khi da duoc ke giuong. Phai xoa giuong truoc roi moi sua.
        /// Cac truong hop con lai deu xu ly duoc, khong chan.
        /// </summary>
        private bool IsValidEmergencyInTimeChange(HIS_TREATMENT treatment, long newInTime)
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled || treatment == null || treatment.IN_TIME == newInTime)
                {
                    return true;
                }
                if (!EmergencyInPatientUtil.IsEmergencyTreatment(treatment))
                {
                    return true;
                }

                long now = Inventec.Common.DateTime.Get.Now().Value;
                bool willBeOverThreshold = EmergencyInPatientUtil.IsOverThreshold(newInTime, now);
                if (willBeOverThreshold || !EmergencyInPatientUtil.HasEmergencyPta(treatment.ID, param))
                {
                    return true;
                }

                if (this.emergencyInPatient.HasBed(treatment.ID))
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongSuaDuocGioTiepDonVaBenhNhanDaKeGiuong);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Tinh lai trang thai moc gio luu Cap cuu sau khi gio tiep don moi da duoc ghi xuong ho so:
        ///   - Tu duoi moc len tu moc tro len   --> tu chuyen sang dien Noi tru
        ///   - Tu tu moc tro len xuong duoi moc --> thu hoi dien Noi tru, hoan nguyen cong kham
        ///   - Truoc va sau deu tu moc tro len  --> cap nhat lai moc vao noi tru theo gio tiep don moi
        ///   - Truoc va sau deu duoi moc        --> khong lam gi
        /// Truong hop tut xuong duoi moc ma da ke giuong da bi chan tu buoc kiem tra.
        /// </summary>
        private bool ProcessEmergencyInTimeChange(HIS_TREATMENT treatment)
        {
            try
            {
                if (!EmergencyInPatientUtil.IsEnabled || treatment == null)
                {
                    return true;
                }
                if (!EmergencyInPatientUtil.IsEmergencyTreatment(treatment))
                {
                    return true;
                }

                long now = Inventec.Common.DateTime.Get.Now().Value;
                bool isOverThreshold = EmergencyInPatientUtil.IsOverThreshold(treatment, now);
                bool hasEmergencyPta = EmergencyInPatientUtil.HasEmergencyPta(treatment.ID, param);
                long requestRoomId = treatment.TDL_FIRST_EXAM_ROOM_ID.HasValue ? treatment.TDL_FIRST_EXAM_ROOM_ID.Value : 0;

                if (isOverThreshold && !hasEmergencyPta)
                {
                    return this.emergencyInPatient.Apply(treatment, requestRoomId);
                }
                if (!isOverThreshold && hasEmergencyPta)
                {
                    return this.emergencyInPatient.Revoke(treatment, requestRoomId);
                }
                if (isOverThreshold && hasEmergencyPta)
                {
                    return this.emergencyInPatient.SyncClinicalInTime(treatment);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        private void Rollback()
        {
            try
            {
                //Truoc rollback ho so: ban chup cua nghiep vu xoa dien chup SAU khi da ghi thong tin chung
                if (this.isChronicPtaTruncated)
                {
                    this.chronicPtaTruncate.RollbackData();
                }
                if (this.emergencyInPatient != null)
                {
                    this.emergencyInPatient.RollbackData();
                }
                this.hisMediRecordCreate.RollbackData();
                if (this.beforeUpdate != null && !DAOWorker.HisTreatmentDAO.Update(this.beforeUpdate))
                {
                    LogSystem.Warn("Rollback treatment that bai");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

        }
    }
}
