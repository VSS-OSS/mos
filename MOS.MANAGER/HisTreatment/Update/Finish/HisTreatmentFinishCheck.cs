using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisDeathCertBook;
using MOS.MANAGER.HisDepartment;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisDocumentBook;
using MOS.MANAGER.HisExecuteRoom;
using MOS.MANAGER.HisExpMedimateUsed;
using MOS.MANAGER.HisIcd;
using MOS.MANAGER.HisProgram;
using MOS.MANAGER.HisRationSum;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatmentEndType;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.Finish
{
    class HisTreatmentFinishCheck : BusinessBase
    {
        internal HisTreatmentFinishCheck()
            : base()
        {
        }

        internal HisTreatmentFinishCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsValidForFinish(HisTreatmentFinishSDO data, HIS_TREATMENT treatment, List<HIS_SERE_SERV> existsSereServs, List<HIS_PATIENT_TYPE_ALTER> ptas, ref HIS_DEPARTMENT_TRAN lastDt, ref WorkPlaceSDO workPlace, ref HIS_PROGRAM program, ref V_HIS_DEATH_CERT_BOOK deathCertBook, ref List<HIS_SERVICE_REQ> serviceReqs)
        {
            bool valid = true;
            try
            {
                HIS_PATIENT_TYPE_ALTER lastPta = ptas != null ? ptas.OrderByDescending(o => o.LOG_TIME).FirstOrDefault() : null;
                //HIS_DEPARTMENT department = new HisDepartmentGet().GetById(lastDt.DEPARTMENT_ID);


                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                HisTreatmentCheckPrescription presChecker = new HisTreatmentCheckPrescription(param);
                HisDepartmentTranCheck dtChecker = new HisDepartmentTranCheck(param);

                valid = valid && checker.IsUnLock(treatment);
                valid = valid && checker.IsUnTemporaryLock(treatment);
                valid = valid && checker.IsUnpause(treatment);
                valid = valid && this.HasWorkPlaceInfo(data.EndRoomId, ref workPlace);
                valid = valid && checker.IsValidDepartment(data.TreatmentId, workPlace, ref lastDt);
                valid = valid && this.VerifyRequireField(data, lastPta, ref program);

                //Neu luu tam thi ko check cac nghiep vu duoi
                valid = valid && (data.IsTemporary || this.IsValidBhytClinicalEmergencyBedPolicy(data, treatment, existsSereServs));
                valid = valid && (data.IsTemporary || this.FinishTimeIsNotGreatherThenCurrentTime(data));
                valid = valid && this.IsValidOutTime(treatment, data, existsSereServs, ptas, lastPta, lastDt);
                valid = valid && (data.IsTemporary || this.VerifyFinishServiceReq(data, treatment, workPlace, lastPta, existsSereServs, ref serviceReqs));
                valid = valid && (data.IsTemporary || this.IsValidMinimumTimesForExam(treatment, serviceReqs, data.TreatmentFinishTime));
                valid = valid && (data.IsTemporary || this.IsIntructionTimeNotGreaterThanFinishTime(serviceReqs));
                valid = valid && (data.IsTemporary || this.VerifyApproveRation(serviceReqs, lastPta));
                valid = valid && (data.IsTemporary || presChecker.HasNoPostponePrescriptionByFinish(serviceReqs, lastPta, lastDt));
                valid = valid && (data.IsTemporary || dtChecker.IsFinishCoTreatment(lastDt));
                valid = valid && (data.IsTemporary || treatment.IS_OLD_TEMP_BED != Constant.IS_TRUE || dtChecker.HasNoTempBed(treatment.ID, lastDt.DEPARTMENT_ID)); //chi check giuong tam tinh voi cac ban ghi cu (cac ban ghi nay se chan vi ap dung theo co che cu)
                valid = valid && (data.IsTemporary || presChecker.IsMustApproveMobaPress(treatment));
                valid = valid && (data.IsTemporary || this.VerifyTimeSereServExt(data, treatment, existsSereServs, workPlace, serviceReqs));
                valid = valid && (data.IsTemporary || this.IsFinishMandatoryService(treatment, existsSereServs));
                valid = valid && checker.VerifyTreatmentFinishCheckTracking(data);
                valid = valid && (!data.IsExpXml4210Collinear || this.HasXml4210CollinearFolderPath());
                valid = valid && this.VerifyBlockAppointment(data, lastPta);
                valid = valid && this.IsValidDeathCertBook(data, workPlace, ref deathCertBook);
                valid = valid && this.ValidAppointment(data, existsSereServs);
                valid = valid && this.IsValidForCreateNewTreatment(data);
                valid = valid && this.IsValidIcdCode(treatment, data);
                valid = valid && this.IsValidAbortionInfo(data);
                valid = valid && this.IsValidTemporaryPres(serviceReqs);
                valid = valid && this.DoNotFinishTransactionNotIsActive(data);
                valid = valid && this.IsValidForCCCDCMNDHC(treatment);
                valid = valid && this.IsTreatmentEndTimeLock(data);
                valid = valid && this.IsValidForOneYear(data, treatment);
                valid = valid && (data.IsTemporary || this.IsValidUsedDrugQuantity(data, existsSereServs));
                valid = valid && (data.IsTemporary || this.IsValidPaylaterDebt(data));
                valid = valid && (data.IsTemporary || this.IsValidPayBeforeFinishDebt(data, treatment));
                //valid = valid && this.IsValidWeight(data);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private bool IsValidForCreateNewTreatment(HisTreatmentFinishSDO data)
        {
            try
            {
                if (data.IsCreateNewTreatment && !data.NewTreatmentInTime.HasValue)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaNhapThoiGianVaoVienCuaHoSoMoi);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return true;
        }
        private bool IsValidForCCCDCMNDHC(HIS_TREATMENT data)
        {
            try
            {
                if (HisTreatmentCFG.REQUIRE_CCCD_WHEN_FINISH && !data.TDL_PATIENT_IS_NO_CHECK_CCCD.HasValue)
                {
                    if (data.TDL_PATIENT_CCCD_NUMBER == null && data.TDL_PATIENT_CMND_NUMBER == null && data.TDL_PATIENT_PASSPORT_NUMBER == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoCoCCCDCMNDHCHayChua);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        private bool IsTreatmentEndTimeLock(HisTreatmentFinishSDO data)
        {
            try
            {
                string cfg = HisTreatmentCFG.UNABLE_TO_FINISH_AFTER_TIME_OPTION;
                if (string.IsNullOrWhiteSpace(cfg)) return true;

                string[] arr = cfg.Split('|');
                if (arr.Length != 2) return true;
                if (arr[0] != "1") return true;

                int limitHour;
                if (!int.TryParse(arr[1], out limitHour) || limitHour <= 0)
                    return true;

                DateTime outTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.TreatmentFinishTime) ?? DateTime.MinValue;
                if (outTime == DateTime.MinValue) return true;

                if ((DateTime.Now - outTime).TotalHours > limitHour)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatmentFinish_DaVuotQuaThoiGianChoPhep, limitHour.ToString());
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }

            return true;
        }

        private bool ValidAppointment(HisTreatmentFinishSDO data, List<HIS_SERE_SERV> existsSereServs)
        {
            try
            {
                if (HisTreatmentCFG.AUTO_CREATE_WHEN_APPOINTMENT &&
                    data.TreatmentEndTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__HEN)
                {
                    if (data.AppointmentExamRoomIds != null && data.AppointmentExamRoomIds.Count > 1)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChonNhieuHon1PhongKham);
                        return false;
                    }
                    if (IsNotNullOrEmpty(data.AppointmentExamRoomIds))
                    {
                        List<V_HIS_EXECUTE_ROOM> executeRooms = HisExecuteRoomCFG.DATA.Where(o => data.AppointmentExamRoomIds.Contains(o.ROOM_ID)).ToList();
                        if (IsNotNullOrEmpty(executeRooms))
                        {
                            List<V_HIS_EXECUTE_ROOM> listExecuteRoomNos = executeRooms.Where(o => o.ALLOW_NOT_CHOOSE_SERVICE == Constant.IS_FALSE).ToList();
                            HIS_SERE_SERV mainExam = null;
                            if (IsNotNullOrEmpty(existsSereServs))
                            {
                                if (data.ServiceReqId.HasValue)
                                {
                                    mainExam = existsSereServs.FirstOrDefault(o => o.SERVICE_REQ_ID == data.ServiceReqId.Value);
                                }
                                else
                                {
                                    mainExam = existsSereServs.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH &&
                                        o.IS_NO_EXECUTE != Constant.IS_TRUE).OrderByDescending(o => o.TDL_IS_MAIN_EXAM == 1 ? 1 : 0).FirstOrDefault();
                                }
                                if (!existsSereServs.Exists(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH) && IsNotNullOrEmpty(listExecuteRoomNos) && mainExam == null)
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongTimThayThongTinChiDinhKham);
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Khong cho phep luu neu ton tai BEGIN_TIME nho hon IN_TIME và END_TIME lon hon OUT_TIME
        /// </summary>
        /// <param name="treatment"></param>
        /// <param name="serviceReqs"></param>
        /// <returns></returns>
        public bool VerifyTimeSereServExt(HisTreatmentFinishSDO data, HIS_TREATMENT treatment, List<HIS_SERE_SERV> existsSereServs, WorkPlaceSDO workPlace, List<HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                List<long> autoFinishServiceIds = HisTreatmentCFG.AutoFinishServiceIds(workPlace.BranchId);
                //Chỉ chặn với thời gian kết thúc của các y lệnh, kết thúc dịch vụ có dịch vụ không được check “Không bắt buộc hoàn thành" không được lớn hơn thời gian ra viện
                if (HisTreatmentCFG.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME > 0)
                {
                    List<string> srCodes = serviceReqs.Where(o => o.IS_NOT_REQUIRED_COMPLETE == null || o.IS_NOT_REQUIRED_COMPLETE != Constant.IS_TRUE).Select(p => p.SERVICE_REQ_CODE).ToList();
                    List<HIS_SERE_SERV> checkSereServs = existsSereServs != null ? existsSereServs.Where(o =>
                        HisServiceTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.TDL_SERVICE_TYPE_ID)
                        && (autoFinishServiceIds == null || !autoFinishServiceIds.Contains(o.SERVICE_ID))
                        && (IsNotNullOrEmpty(srCodes) && srCodes.Contains(o.TDL_SERVICE_REQ_CODE))).ToList() : null;
                    if (IsNotNullOrEmpty(checkSereServs))
                    {
                        List<HIS_SERE_SERV_EXT> sereServExtCheck = new HisSereServExt.HisSereServExtGet().GetBySereServIds(checkSereServs.Select(s => s.ID).ToList());
                        long lastSereServEndTimeValue = 0;
                        HIS_SERE_SERV lastSereServ = null;
                        foreach (var item in checkSereServs)
                        {
                            HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExtCheck) ? sereServExtCheck.FirstOrDefault(o => o.SERE_SERV_ID == item.ID) : null;
                            HIS_SERVICE_REQ req = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.FirstOrDefault(o => o.ID == item.SERVICE_REQ_ID) : null;
                            if (ext != null && ext.END_TIME.HasValue && ext.END_TIME.Value > lastSereServEndTimeValue)
                            {
                                lastSereServEndTimeValue = ext.END_TIME.Value;
                                lastSereServ = item;
                            }
                            else if (req != null && req.FINISH_TIME.HasValue && req.FINISH_TIME.Value > lastSereServEndTimeValue)
                            {
                                lastSereServEndTimeValue = req.FINISH_TIME.Value;
                                lastSereServ = item;
                            }
                        }

                        if (lastSereServEndTimeValue > 0 && Inventec.Common.DateTime.Check.IsValidTime(lastSereServEndTimeValue) && lastSereServ != null)
                        {
                            int serviceFinishTimeMustBeLessThanOutTime = HisTreatmentCFG.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME;
                            var lastSereServEndTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(lastSereServEndTimeValue).Value;
                            lastSereServEndTime = lastSereServEndTime.AddSeconds(-lastSereServEndTime.Second);
                            var treatmentFinishTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.TreatmentFinishTime).Value;
                            treatmentFinishTime = treatmentFinishTime.AddSeconds(-treatmentFinishTime.Second);
                            if ((treatmentFinishTime - lastSereServEndTime).TotalMinutes < serviceFinishTimeMustBeLessThanOutTime)
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThoiGianKetThucDieuTriPhaiLonHonThoiGianKetThucDichVu___Phut, lastSereServ.TDL_SERVICE_NAME, Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(lastSereServEndTimeValue), serviceFinishTimeMustBeLessThanOutTime.ToString());
                                return false;
                            }
                        }
                    }
                }
                List<string> srCodeIsNotRequiedCompletes = serviceReqs.Where(o => o.IS_NOT_REQUIRED_COMPLETE == null || o.IS_NOT_REQUIRED_COMPLETE != Constant.IS_TRUE).Select(p => p.SERVICE_REQ_CODE).ToList();
                List<HIS_SERE_SERV> SereServs = existsSereServs != null ? existsSereServs.Where(o => IsNotNullOrEmpty(srCodeIsNotRequiedCompletes) && srCodeIsNotRequiedCompletes.Contains(o.TDL_SERVICE_REQ_CODE)).ToList() : null;

                if (IsNotNullOrEmpty(SereServs))
                {
                    List<HIS_SERE_SERV_EXT> sereServExts = new HisSereServExt.HisSereServExtGet().GetBySereServIds(SereServs.Select(s => s.ID).ToList());
                    List<HIS_SERE_SERV_EXT> lstSereServExtChecks = IsNotNullOrEmpty(sereServExts) ? sereServExts.Where(o => o.END_TIME > data.TreatmentFinishTime).ToList() : null;

                    if (IsNotNullOrEmpty(lstSereServExtChecks))
                    {
                        List<string> afterCode = new List<string>();
                        foreach (var item in lstSereServExtChecks)
                        {
                            afterCode.Add(string.Format("{0}-{1}",
                                SereServs.FirstOrDefault(o => o.ID == item.SERE_SERV_ID).TDL_SERVICE_NAME,
                                SereServs.FirstOrDefault(o => o.ID == item.SERE_SERV_ID).TDL_SERVICE_REQ_CODE));
                        }

                        if (IsNotNullOrEmpty(afterCode))
                        {
                            string tmp = string.Join(",", afterCode);
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacDichVuSauCoThoiGianKetThucXuLySauThoiGianRaVien, tmp);
                            return false;
                        }
                    }
                }

                //khong kiem tra cac dich vu la hao phi va khong thuc hien vi ko dua vao xml
                var ssHasExt = IsNotNullOrEmpty(existsSereServs) ? existsSereServs
                    .Where(o => HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.TDL_SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.TDL_SERVICE_REQ_TYPE_ID))
                    .Where(o => o.IS_EXPEND != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE && o.IS_NO_EXECUTE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .ToList() : null;
                if (IsNotNullOrEmpty(ssHasExt))
                {
                    HisSereServExtFilterQuery filter = new HisSereServExtFilterQuery();
                    filter.SERE_SERV_IDs = ssHasExt.Select(s => s.ID).ToList();
                    var sereServExts = new HisSereServExtGet().Get(filter);
                    if (IsNotNullOrEmpty(sereServExts))
                    {
                        var extBeforeIn = sereServExts.Where(o => o.BEGIN_TIME < treatment.IN_TIME).ToList();

                        List<string> beforeCode = new List<string>();
                        if (IsNotNullOrEmpty(extBeforeIn))
                        {
                            foreach (var item in extBeforeIn)
                            {
                                beforeCode.Add(string.Format("{0}-{1}",
                                    ssHasExt.FirstOrDefault(o => o.ID == item.SERE_SERV_ID).TDL_SERVICE_CODE,
                                    ssHasExt.FirstOrDefault(o => o.ID == item.SERE_SERV_ID).TDL_SERVICE_REQ_CODE));
                            }
                        }

                        if (IsNotNullOrEmpty(beforeCode))
                        {
                            string tmp = string.Join(",", beforeCode);
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacDichVuSauCoThoiGianBatDauXuLyTruocThoiGianVaoVien, tmp);
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// các dịch vụ bệnh nhân được chỉ định có nằm trong dịch vụ được khai báo ở key cấu hình “MOS.HIS_TREATMENT.AUTO_FINISH_SERVICE_REQ.SERVICE_CODE”
        /// </summary>
        /// <param name="treatment"></param>
        /// <param name="serviceReqs"></param>
        /// <returns></returns>
        public bool VerifyTimeSereServ(HisTreatmentFinishSDO data, List<HIS_SERE_SERV> existsSereServs, WorkPlaceSDO workPlace, List<HIS_SERVICE_REQ> serviceReqs, ref bool checkMinProcessTime, ref List<V_HIS_SERVICE> listServices)
        {
            try
            {
                if (HisTreatmentCFG.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME >= 0)
                {
                    List<long> autoFinishServiceIds = HisTreatmentCFG.AutoFinishServiceIds(workPlace.BranchId);
                    List<HIS_SERE_SERV> sereServAutoFinishServiceIds = existsSereServs != null ? existsSereServs.Where(o => IsNotNullOrEmpty(autoFinishServiceIds) && autoFinishServiceIds.Contains(o.SERVICE_ID)).ToList() : null;
                    if (IsNotNullOrEmpty(sereServAutoFinishServiceIds))
                    {
                        List<long> serviceIds = sereServAutoFinishServiceIds.Select(o => o.SERVICE_ID).ToList();
                        if (IsNotNullOrEmpty(serviceIds))
                        {
                            listServices = HisServiceCFG.HAS_MIN_PROCESS_TIME_DATA_VIEW.Where(o => serviceIds.Contains(o.ID)).ToList() ?? new List<V_HIS_SERVICE>();

                            if (IsNotNullOrEmpty(listServices))
                            {
                                var treatmentFinishTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.TreatmentFinishTime).Value;
                                treatmentFinishTime = treatmentFinishTime.AddSeconds(-treatmentFinishTime.Second);

                                long? minProcessTime = null;
                                List<string> messageErrors = new List<string>();
                                foreach (var sereServ in sereServAutoFinishServiceIds)
                                {
                                    var service = IsNotNull(sereServ) ? listServices.Where(o => o.ID == sereServ.SERVICE_ID).FirstOrDefault() : null;
                                    minProcessTime = IsNotNull(service) && service.MIN_PROCESS_TIME.HasValue ? service.MIN_PROCESS_TIME.Value : 0;
                                    HIS_SERVICE_REQ req = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.FirstOrDefault(o => o.ID == sereServ.SERVICE_REQ_ID) : null;
                                    if (req != null)
                                    {
                                        long startTimeValue = 0;
                                        if (req.START_TIME.HasValue)
                                        {
                                            startTimeValue = req.START_TIME.Value;
                                        }
                                        else
                                        {
                                            startTimeValue = req.INTRUCTION_TIME;
                                        }

                                        if (startTimeValue > 0)
                                        {
                                            var reqStartTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(startTimeValue).Value;
                                            reqStartTime = reqStartTime.AddSeconds(-reqStartTime.Second);

                                            if ((treatmentFinishTime - reqStartTime).TotalMinutes < minProcessTime)
                                            {
                                                string error = string.Format("Dịch vụ {0} của y lệnh {1} có thời gian xử lý nhỏ hơn {2} phút", sereServ.TDL_SERVICE_CODE, sereServ.TDL_SERVICE_REQ_CODE, minProcessTime.ToString());
                                                messageErrors.Add(error);
                                            }
                                            else
                                                checkMinProcessTime = true;
                                        }
                                    }
                                }
                                if (IsNotNullOrEmpty(messageErrors))
                                {
                                    string messageError = string.Join(". ", messageErrors);
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_DichVuCuaYLenhCoThoiGianXuLyNhoHon__Phut, messageError);
                                    return false;
                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Doi voi BN dieu tri noi tru co cong kham chinh thuoc phong kham cap cuu, 
        /// co thoi gian dieu tri be hon 4h nhung lai co chi dinh ngay giuong co gia
        /// lon hon 0 --> thi hien thi canh bao, ko cho phep ket thuc
        /// </summary>
        /// <param name="data"></param>
        /// <param name="treatment"></param>
        /// <param name="existsSereServs"></param>
        /// <returns></returns>
        public bool IsValidBhytClinicalEmergencyBedPolicy(HisTreatmentFinishSDO data, HIS_TREATMENT treatment, List<HIS_SERE_SERV> existsSereServs)
        {
            if (HisHeinBhytCFG.EMERGENCY_EXAM_POLICY_OPTION == HisHeinBhytCFG.EmergencyExamPolicyOption.BY_EXECUTE_ROOM
                && treatment.CLINICAL_IN_TIME.HasValue
                && IsNotNullOrEmpty(existsSereServs))
            {
                //Kiem tra xem BN co cong kham chinh o phong kham cap cuu ko
                //(Can cu vao phong xu ly cua dich vu kham duoc danh dau la kham chinh)
                HIS_SERE_SERV firstExam = null;
                if (HisTreatmentCFG.IS_PRICING_FIRST_EXAM_AS_MAIN_EXAM)
                {
                    firstExam = existsSereServs
                        .Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH
                            && o.IS_NO_EXECUTE != Constant.IS_TRUE && o.SERVICE_REQ_ID.HasValue)
                        .OrderBy(o => o.TDL_INTRUCTION_TIME).ThenBy(o => o.ID).FirstOrDefault();
                }
                else
                {
                    if (HisServiceReqCFG.AUTO_SET_MAIN_EXAM_WHICH_FINISH == HisServiceReqCFG.AutoSetMainExamWhichFinishOption.OPT2)
                    {
                        firstExam = existsSereServs
                            .Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH
                                && o.IS_NO_EXECUTE != Constant.IS_TRUE && o.SERVICE_REQ_ID.HasValue)
                            .OrderByDescending(o => o.TDL_IS_MAIN_EXAM == 1 ? 1 : 0)
                            .ThenBy(o => o.TDL_IS_MAIN_EXAM == 1 ? 0 : o.TDL_INTRUCTION_TIME)
                            .ThenBy(o => o.TDL_IS_MAIN_EXAM == 1 ? 0 : o.ID)
                            .FirstOrDefault();
                    }
                    else
                    {
                        firstExam = existsSereServs
                        .Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH
                            && o.IS_NO_EXECUTE != Constant.IS_TRUE && o.SERVICE_REQ_ID.HasValue)
                        .OrderByDescending(o => o.TDL_IS_MAIN_EXAM)
                        .ThenBy(o => o.TDL_INTRUCTION_TIME)
                        .ThenBy(o => o.ID).FirstOrDefault();
                    }
                }

                V_HIS_EXECUTE_ROOM firstExamRoom = firstExam != null ? HisExecuteRoomCFG.DATA.Where(o => o.ROOM_ID == firstExam.TDL_EXECUTE_ROOM_ID).FirstOrDefault() : null;

                DateTime? clinicalInTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.CLINICAL_IN_TIME.Value);
                DateTime? outTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.TreatmentFinishTime);
                if (clinicalInTime.HasValue && outTime.HasValue && firstExamRoom != null && firstExamRoom.IS_EMERGENCY == Constant.IS_TRUE)
                {
                    //Tinh thoi gian dieu tri noi tru
                    double hours = (outTime.Value - clinicalInTime.Value).TotalSeconds / 3600;

                    //Neu thoi gian dieu tri noi tru be hon 4h
                    //va ton tai du lieu "ngay giuong" co doi tuong thanh toan BHYT co gia > 0 
                    //thi hien thi canh bao, ko cho ket thuc dieu tri
                    bool existsBed = existsSereServs.Exists(o =>
                        o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G
                        && o.IS_NO_EXECUTE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                        && o.SERVICE_REQ_ID.HasValue
                        && o.IS_EXPEND != Constant.IS_TRUE && o.VIR_PRICE > 0
                        && o.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT);
                    if (hours < BhytConstant.CLINICAL_TIME_FOR_EMERGENCY && existsBed)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BenhNhanBhytCapCuuBeHon4hCoNgayGiuong);
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Kiem tra xem cac phieu chi dinh da duoc xu ly het chua (trong truong hop co cau hinh)
        /// </summary>
        /// <param name="data"></param>
        /// <param name="existsSereServs"></param>
        /// <returns></returns>
        public bool VerifyFinishServiceReq(HisTreatmentFinishSDO data, HIS_TREATMENT treatment, WorkPlaceSDO workPlace, HIS_PATIENT_TYPE_ALTER pta, List<HIS_SERE_SERV> existsSereServs, ref List<HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                //Va viec ket thuc ko phai la "luu tam thoi"
                if (!data.IsTemporary)
                {
                    HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                    filter.HAS_EXECUTE = true;
                    filter.TREATMENT_ID = data.TreatmentId;
                    serviceReqs = new HisServiceReqGet().Get(filter);

                    List<string> invalidFinishLists = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                        .Where(o => o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                            && (HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID))
                            && o.IS_NOT_REQUIRED_COMPLETE != Constant.IS_TRUE
                        && o.FINISH_TIME > data.TreatmentFinishTime)
                        .Select(o => o.SERVICE_REQ_CODE)
                        .ToList() : null;

                    if (IsNotNullOrEmpty(invalidFinishLists))
                    {
                        string codeStr = string.Join(",", invalidFinishLists);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThoiGianTraKetQuaLonHonThoiGianKetThucDieuTri, codeStr);
                        return false;
                    }

                    List<long> autoFinishServiceIds = HisTreatmentCFG.AutoFinishServiceIds(workPlace.BranchId);

                    if (HisTreatmentCFG.MUST_FINISH_ALL_EXAM_BEFORE_FINISH_TREATMENT)
                    {
                        //Kiem tra xem co y/c kham nao chua duoc ket thuc hay ko (ko tinh y/c kham hien tai)
                        List<HIS_SERVICE_REQ> unfinishExams = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                            .Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                                && o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH
                                && o.ID != data.ServiceReqId
                                && existsSereServs != null
                                && existsSereServs.Exists(t => t.SERVICE_REQ_ID == o.ID && (autoFinishServiceIds == null || !autoFinishServiceIds.Contains(t.SERVICE_ID))))
                            .ToList() : null;

                        if (IsNotNullOrEmpty(unfinishExams))
                        {
                            string examStr = "";
                            foreach (HIS_SERVICE_REQ exam in unfinishExams)
                            {
                                string executeRoomName = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.Where(o => exam.EXECUTE_ROOM_ID == o.ROOM_ID).Select(o => o.EXECUTE_ROOM_NAME).FirstOrDefault() : null;
                                examStr += string.Format("{0} ({1}), ", exam.SERVICE_REQ_CODE, executeRoomName);
                            }
                            examStr = examStr.Substring(0, examStr.Length - 2);

                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_YeuCauKhamChuaKetThucChiChoPhepXuTriKetThucKham, examStr);
                            return false;
                        }
                    }


                    //Neu co cau hinh "bat buoc ket thuc toan bo dich vu truoc khi ket thuc ho so dieu tri"
                    if (HisTreatmentCFG.MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT == HisTreatmentCFG.MustFinishAllServicesBeforeFinishTreatment.BLOCK_AND_WARNING)
                    {
                        //Neu co cau hinh danh sach dich vu tu dong hoan thanh thi 
                        //lay ra danh sach cac phieu y lenh de bo qua kiem tra
                        List<HIS_SERE_SERV> autos = existsSereServs != null ? existsSereServs
                            .Where(o => !o.IS_NO_EXECUTE.HasValue
                                && autoFinishServiceIds != null
                                && autoFinishServiceIds.Contains(o.SERVICE_ID)).ToList() : null;

                        List<long> notCheckIds = IsNotNullOrEmpty(autos) ? autos.Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList() : null;
                        //Neu trong yeu cau co nhieu dich vu, co dich vu tu dong ket thuc, dich vu khac thi khong tu dong thi van can check ket thuc
                        notCheckIds = IsNotNullOrEmpty(notCheckIds) ? notCheckIds.Where(o => !existsSereServs.Any(a => o == a.SERVICE_REQ_ID && !autos.Any(e => e.ID == a.ID))).ToList() : null;

                        //lay cac y lenh lam sang va can lam sang
                        List<HIS_SERVICE_REQ> unFinishServiceReqs = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                            .Where(o => notCheckIds == null || !notCheckIds.Contains(o.ID))
                            .Where(o => HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID))
                            .Where(o => o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL || o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                            //ko check doi voi dich vu kham ma nguoi dung dang ket thuc dieu tri tu man hinh xu ly cua dich vu kham day
                            //(trong truong hop ket thuc dieu tri o man hinh xu ly kham)
                            .Where(o => o.ID != data.ServiceReqId)
                            .Where(o => o.IS_NOT_REQUIRED_COMPLETE != 1)
                            .ToList() : null;
                        if (IsNotNullOrEmpty(unFinishServiceReqs))
                        {
                            string str = "";
                            foreach (HIS_SERVICE_REQ exam in unFinishServiceReqs)
                            {
                                string executeRoomName = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.Where(o => exam.EXECUTE_ROOM_ID == o.ROOM_ID).Select(o => o.EXECUTE_ROOM_NAME).FirstOrDefault() : null;
                                str += string.Format("{0} ({1}), ", exam.SERVICE_REQ_CODE, executeRoomName);
                            }
                            str = str.Substring(0, str.Length - 2);

                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacPhieuChiDinhSauChuaKetThuc, str);
                            return false;
                        }

                    }
                    else if (HisTreatmentCFG.MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT == HisTreatmentCFG.MustFinishAllServicesBeforeFinishTreatment.BLOCK_AND_WARNING_WITH_NOI_TRU
                        && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                    {
                        var invalidReqs = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.Where(o =>
                                                    o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                                                 && o.IS_NO_EXECUTE != Constant.IS_TRUE && o.IS_NOT_REQUIRED_COMPLETE != Constant.IS_TRUE
                                                 && (HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID))
                                             ).ToList() : null;
                        if (IsNotNullOrEmpty(invalidReqs))
                        {
                            List<string> codes = new List<string>();
                            foreach (var item in invalidReqs)
                            {
                                string executeRoomName = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.Where(o => item.EXECUTE_ROOM_ID == o.ROOM_ID).Select(o => o.EXECUTE_ROOM_NAME).FirstOrDefault() : null;
                                string code = string.Format("{0} ({1})", item.SERVICE_REQ_CODE, executeRoomName);
                                codes.Add(code);
                            }
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_CacPhieuChiDinhSauChuaHoanThanh, string.Join(", ", codes));
                            return false;
                        }
                    }
                    else if (HisTreatmentCFG.MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT == HisTreatmentCFG.MustFinishAllServicesBeforeFinishTreatment.BLOCK_AND_WARNING_WITH_CLS_AND_BLOOD)
                    {
                        //Neu co cau hinh danh sach dich vu tu dong hoan thanh thi 
                        //lay ra danh sach cac phieu y lenh de bo qua kiem tra
                        List<HIS_SERE_SERV> autos = existsSereServs != null ? existsSereServs
                            .Where(o => autoFinishServiceIds != null && autoFinishServiceIds.Contains(o.SERVICE_ID)).ToList() : null;

                        List<long> notCheckIds = IsNotNullOrEmpty(autos) ? autos.Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList() : null;
                        //Neu trong yeu cau co nhieu dich vu, co dich vu tu dong ket thuc, dich vu khac thi khong tu dong thi van can check ket thuc
                        notCheckIds = IsNotNullOrEmpty(notCheckIds) ? notCheckIds.Where(o => !existsSereServs.Any(a => o == a.SERVICE_REQ_ID && !autos.Any(e => e.ID == a.ID))).ToList() : null;
                        //lay cac y lenh lam sang va can lam sang va mau
                        List<HIS_SERVICE_REQ> unFinishServiceReqs = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                            .Where(o => notCheckIds == null || !notCheckIds.Contains(o.ID))
                            .Where(o => HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM)
                            .Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                            .Where(o => o.IS_NOT_REQUIRED_COMPLETE != 1)
                            .Where(o => o.ID != data.ServiceReqId)
                            .ToList() : null;

                        if (IsNotNullOrEmpty(unFinishServiceReqs))
                        {
                            List<string> codes = new List<string>();
                            foreach (var item in unFinishServiceReqs)
                            {
                                string executeRoomName = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.Where(o => item.EXECUTE_ROOM_ID == o.ROOM_ID).Select(o => o.EXECUTE_ROOM_NAME).FirstOrDefault() : null;
                                string code = "";
                                if (!string.IsNullOrWhiteSpace(executeRoomName))
                                {
                                    code = string.Format("{0} ({1})", item.SERVICE_REQ_CODE, executeRoomName);
                                }
                                else
                                {
                                    string mediStockName = HisMediStockCFG.DATA != null ? HisMediStockCFG.DATA.Where(o => item.EXECUTE_ROOM_ID == o.ROOM_ID).Select(o => o.MEDI_STOCK_NAME).FirstOrDefault() : null;
                                    code = string.Format("{0} ({1})", item.SERVICE_REQ_CODE, mediStockName);
                                }
                                codes.Add(code);
                            }
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_CacPhieuChiDinhSauChuaKetThuc, string.Join(", ", codes));
                            return false;
                        }
                    }
                    else if (HisTreatmentCFG.MUST_FINISH_ALL_SERVICES_BEFORE_FINISH_TREATMENT == HisTreatmentCFG.MustFinishAllServicesBeforeFinishTreatment.BLOCK_AND_WARNING_WITH_CLS_PAYMENT_BHYT)
                    {
                        //Neu co cau hinh danh sach dich vu tu dong hoan thanh thi 
                        //lay ra danh sach cac phieu y lenh de bo qua kiem tra
                        List<HIS_SERE_SERV> autos = existsSereServs != null ? existsSereServs
                            .Where(o => !o.IS_NO_EXECUTE.HasValue
                                && autoFinishServiceIds != null
                                && autoFinishServiceIds.Contains(o.SERVICE_ID)).ToList() : null;

                        List<long> notCheckIds = IsNotNullOrEmpty(autos) ? autos.Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList() : null;
                        //Neu trong yeu cau co nhieu dich vu, co dich vu tu dong ket thuc, dich vu khac thi khong tu dong thi van can check ket thuc
                        notCheckIds = IsNotNullOrEmpty(notCheckIds) ? notCheckIds.Where(o => !existsSereServs.Any(a => o == a.SERVICE_REQ_ID && !autos.Any(e => e.ID == a.ID))).ToList() : null;

                        //lay ra danh sach cac phieu y lenh de kiem tra
                        List<HIS_SERE_SERV> ssBhyt = existsSereServs != null ? existsSereServs
                            .Where(o => o.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT).ToList() : null;

                        List<long> ssBhytIds = IsNotNullOrEmpty(ssBhyt) ? ssBhyt.Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList() : null;

                        //lay cac y lenh lam sang va can lam sang
                        List<HIS_SERVICE_REQ> unFinishServiceReqs = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                            .Where(o => notCheckIds == null || !notCheckIds.Contains(o.ID))
                            .Where(o => HisServiceReqTypeCFG.CLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID) || HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.SERVICE_REQ_TYPE_ID))
                            .Where(o => o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL || o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                            //ko check doi voi dich vu kham ma nguoi dung dang ket thuc dieu tri tu man hinh xu ly cua dich vu kham day
                            //(trong truong hop ket thuc dieu tri o man hinh xu ly kham)
                            .Where(o => o.ID != data.ServiceReqId)
                            .Where(o => o.IS_NOT_REQUIRED_COMPLETE != 1)
                            .Where(o => IsNotNullOrEmpty(ssBhytIds) && ssBhytIds.Contains(o.ID))
                            .ToList() : null;

                        if (IsNotNullOrEmpty(unFinishServiceReqs))
                        {
                            string str = "";
                            foreach (HIS_SERVICE_REQ exam in unFinishServiceReqs)
                            {
                                string executeRoomName = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.Where(o => exam.EXECUTE_ROOM_ID == o.ROOM_ID).Select(o => o.EXECUTE_ROOM_NAME).FirstOrDefault() : null;
                                str += string.Format("{0} ({1}), ", exam.SERVICE_REQ_CODE, executeRoomName);
                            }
                            str = str.Substring(0, str.Length - 2);

                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacPhieuChiDinhSauChuaKetThuc, str);
                            return false;
                        }

                    }

                    //thoi gian ket thuc dich vu phai be hon thoi gian ra vien
                    if (HisTreatmentCFG.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME > 0)
                    {
                        List<string> srCodes = serviceReqs.Where(o => o.IS_NOT_REQUIRED_COMPLETE == null || o.IS_NOT_REQUIRED_COMPLETE != Constant.IS_TRUE).Select(p => p.SERVICE_REQ_CODE).ToList();
                        List<HIS_SERE_SERV> checkSereServ = existsSereServs != null ? existsSereServs.Where(o =>
                            HisServiceTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(o.TDL_SERVICE_TYPE_ID)
                            && (autoFinishServiceIds == null || !autoFinishServiceIds.Contains(o.SERVICE_ID))
                            && (IsNotNullOrEmpty(srCodes) && srCodes.Contains(o.TDL_SERVICE_REQ_CODE))).ToList() : null;
                        if (IsNotNullOrEmpty(checkSereServ))
                        {
                            List<HIS_SERE_SERV_EXT> sereServExtCheck = new HisSereServExt.HisSereServExtGet().GetBySereServIds(checkSereServ.Select(s => s.ID).ToList());
                            long lastSereServEndTimeValue = 0;
                            HIS_SERE_SERV lastSereServ = null;
                            foreach (var item in checkSereServ)
                            {
                                HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExtCheck) ? sereServExtCheck.FirstOrDefault(o => o.SERE_SERV_ID == item.ID) : null;
                                HIS_SERVICE_REQ req = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.FirstOrDefault(o => o.ID == item.SERVICE_REQ_ID) : null;
                                if (ext != null && ext.END_TIME.HasValue && ext.END_TIME.Value > lastSereServEndTimeValue)
                                {
                                    lastSereServEndTimeValue = ext.END_TIME.Value;
                                    lastSereServ = item;
                                }
                                else if (req != null && req.FINISH_TIME.HasValue && req.FINISH_TIME.Value > lastSereServEndTimeValue)
                                {
                                    lastSereServEndTimeValue = req.FINISH_TIME.Value;
                                    lastSereServ = item;
                                }
                            }

                            if (lastSereServEndTimeValue > 0 && Inventec.Common.DateTime.Check.IsValidTime(lastSereServEndTimeValue) && lastSereServ != null)
                            {
                                int serviceFinishTimeMustBeLessThanOutTime = HisTreatmentCFG.SERVICE_FINISH_TIME_MUST_BE_LESS_THAN_OUT_TIME;
                                var lastSereServEndTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(lastSereServEndTimeValue).Value;
                                lastSereServEndTime = lastSereServEndTime.AddSeconds(-lastSereServEndTime.Second);
                                var treatmentFinishTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.TreatmentFinishTime).Value;
                                treatmentFinishTime = treatmentFinishTime.AddSeconds(-treatmentFinishTime.Second);
                                if ((treatmentFinishTime - lastSereServEndTime).TotalMinutes < serviceFinishTimeMustBeLessThanOutTime)
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThoiGianKetThucDieuTriPhaiLonHonThoiGianKetThucDichVu___Phut, lastSereServ.TDL_SERVICE_NAME, Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(lastSereServEndTimeValue), serviceFinishTimeMustBeLessThanOutTime.ToString());
                                    return false;
                                }
                            }
                        }
                    }

                    //thoi gian ket thuc dich vu giuong phai be hon thoi gian ket thuc dieu tri
                    if (HisTreatmentCFG.IS_NOT_ALLOW_BED_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                    {
                        List<HIS_SERVICE_REQ> invalidBedLists = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.Where(o => o.BED_LOG_ID.HasValue).ToList() : null;

                        List<HIS_SERVICE_REQ> invalidBedFinishedLists = IsNotNullOrEmpty(invalidBedLists) ? invalidBedLists.Where(o => o.FINISH_TIME.HasValue && o.FINISH_TIME > data.TreatmentFinishTime).ToList() : null;
                        if (IsNotNullOrEmpty(invalidBedFinishedLists))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TonTaiLichSuYLenhGiuongCoThoiGianKetThucLonHonThoiGianRaVien, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.TreatmentFinishTime));
                            foreach (var item in invalidBedFinishedLists)
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_YLenhCoThoiGianKetThuc, item.SERVICE_REQ_CODE, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(item.FINISH_TIME.Value));
                            }
                        }
                        List<HIS_SERVICE_REQ> invalidBedFinishLists = IsNotNullOrEmpty(invalidBedLists) ? invalidBedLists.Where(o => !o.FINISH_TIME.HasValue).ToList() : null;
                        if (IsNotNullOrEmpty(invalidBedFinishLists))
                        {
                            HisBedLogFilterQuery filterBedLog = new HisBedLogFilterQuery();
                            filterBedLog.IDs = invalidBedFinishLists.Select(o => o.BED_LOG_ID.Value).Distinct().ToList();
                            filterBedLog.FINISH_TIME_FROM = data.TreatmentFinishTime;
                            List<HIS_BED_LOG> lstHisBedLogs = new HisBedLogGet().Get(filterBedLog);
                            if (IsNotNullOrEmpty(lstHisBedLogs))
                            {
                                if (!IsNotNullOrEmpty(invalidBedFinishedLists))
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TonTaiLichSuYLenhGiuongCoThoiGianKetThucLonHonThoiGianRaVien, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.TreatmentFinishTime));
                                }
                                foreach (var item in lstHisBedLogs)
                                {
                                    HIS_SERVICE_REQ ss = invalidBedFinishLists.FirstOrDefault(o => o.BED_LOG_ID.Value == item.ID);
                                    if (IsNotNull(ss))
                                    {
                                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_YLenhCoThoiGianKetThuc, ss.SERVICE_REQ_CODE, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(item.FINISH_TIME.Value));
                                    }
                                }
                            }
                        }
                        if (IsNotNullOrEmpty(param.Messages))
                        {
                            string message = string.Join("\n", param.Messages);
                            param.Messages = new List<string>() { message };
                            return false;
                        }
                    }

                    //thoi gian ket thuc y lenh thuoc/vat tu don dieu tri/tu truc be hon thoi gian ket thuc dieu tri
                    if (HisTreatmentCFG.IS_NOT_ALLOW__PRESCRIPTION_END_GREATER_THAN_FINISHING_WITH_STAY_IN_PATIENT && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                    {
                        List<HIS_SERVICE_REQ> invalidPresFinishLists = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                        .Where(o => o.FINISH_TIME.HasValue && (o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT || o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT) && o.FINISH_TIME > data.TreatmentFinishTime)
                        .ToList() : null;
                        if (IsNotNullOrEmpty(invalidPresFinishLists))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TonTaiLichSuYLenhThuocCoThoiGianKetThucLonHonThoiGianRaVien, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.TreatmentFinishTime));
                            foreach (var item in invalidPresFinishLists)
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_YLenhCoThoiGianKetThuc, item.SERVICE_REQ_CODE, Inventec.Common.DateTime.Convert.TimeNumberToTimeString(item.FINISH_TIME.Value));
                            }
                        }
                        if (IsNotNullOrEmpty(param.Messages))
                        {
                            string message = string.Join("\n", param.Messages);
                            param.Messages = new List<string>() { message };
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public bool IsValidOutTime(HIS_TREATMENT hisTreatment, HisTreatmentFinishSDO data, List<HIS_SERE_SERV> existedSereServs, List<HIS_PATIENT_TYPE_ALTER> ptas, HIS_PATIENT_TYPE_ALTER lastPta, HIS_DEPARTMENT_TRAN lastDt)
        {
            if (hisTreatment == null || hisTreatment.IN_TIME > data.TreatmentFinishTime)
            {
                string time = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(hisTreatment.IN_TIME);
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_ThoiGianRaVienKhongDuocNhoHonThoiGianVaoVien, time);
                return false;
            }

            if (hisTreatment.CLINICAL_IN_TIME.HasValue && hisTreatment.CLINICAL_IN_TIME.Value > data.TreatmentFinishTime)
            {
                string time = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(hisTreatment.CLINICAL_IN_TIME.Value);
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_ThoiGianRaVienKhongDuocNhoHonThoiGianNhapVien, time);
                return false;
            }

            if (!lastDt.DEPARTMENT_IN_TIME.HasValue)
            {
                HIS_DEPARTMENT department = HisDepartmentCFG.DATA
                    .Where(o => o.ID == lastDt.DEPARTMENT_ID)
                    .FirstOrDefault();
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisDepartmentTran_BenhNhanDangChoTiepNhanVaoKhoa, department.DEPARTMENT_NAME);
                return false;
            }

            V_HIS_ROOM hisRoom = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.Where(o => o.ID == data.EndRoomId).FirstOrDefault() : null;
            if (hisRoom == null || lastDt.DEPARTMENT_ID != hisRoom.DEPARTMENT_ID)
            {
                //neu key khac 1 va dien dieu tri la kham thi ko cho phep ket thuc
                if (!(HisTreatmentCFG.ALLOW_FINISH_DIFFERENT_DEPARTMENT == 1 && hisTreatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BenhNhanDaChuyenKhoiKhoaKhongChoPhepThucHienKetThuc);
                    return false;
                }
            }

            if (lastDt.DEPARTMENT_IN_TIME.HasValue && lastDt.DEPARTMENT_IN_TIME > data.TreatmentFinishTime)
            {
                string time = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(lastDt.DEPARTMENT_IN_TIME.Value);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThoiGianKetThucDieuTriKhongDuocNhoHonThoiGianVaoKhoa, time);
                return false;
            }

            if (lastPta == null || lastPta.LOG_TIME > data.TreatmentFinishTime)
            {
                string time = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(lastPta.LOG_TIME);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThoiGianKetThucDieuTriKhongDuocNhoHonThoiGianXacLapDoiTuongCuoiCung, time);
                return false;
            }

            //Kiem tra xem co y lenh nao co thoi gian lon hon thoi gian ra vien hay khong
            List<string> serviceReqCodes = existedSereServs != null ? existedSereServs
                .Where(o => o.AMOUNT > 0 && !o.IS_NO_EXECUTE.HasValue && o.TDL_INTRUCTION_TIME > data.TreatmentFinishTime)
                .Select(o => o.TDL_SERVICE_REQ_CODE).Distinct().ToList() : null;

            if (IsNotNullOrEmpty(serviceReqCodes))
            {
                string serviceReqCodeStr = string.Join(",", serviceReqCodes);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacPhieuChiDinhCoThoiGianYLenhLonHonThoiGianRaVien, serviceReqCodeStr);

                // Neu la "Luu Tam" thi van cho tiep tuc xu ly
                if (data.IsTemporary)
                {
                    return true;
                }
                return false;
            }

            return true;
        }

        public bool FinishTimeIsNotGreatherThenCurrentTime(HisTreatmentFinishSDO data)
        {
            long currentTime = Inventec.Common.DateTime.Get.Now().Value;
            if (HisTreatmentCFG.FINISH_TIME_NOT_GREATER_THAN_CURRENT_TIME && data.TreatmentFinishTime > currentTime)
            {
                string time = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(currentTime);
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_ThoiGianRaVienKhongDuocLonHonThoiGianHienTai, time);
                return false;
            }
            return true;
        }


        /// <summary>
        /// Kiem tra cac truong du lieu bat buoc khi thuc hien ket thuc treatment
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool VerifyRequireField(HisTreatmentFinishSDO data, HIS_PATIENT_TYPE_ALTER lastPta, ref HIS_PROGRAM program)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("data.TreatmentId");
                if (!IsGreaterThanZero(data.TreatmentEndTypeId)) throw new ArgumentNullException("data.TreatmentEndTypeId");

                //Neu ko nhap ket qua thi kiem tra xem co phai la Kham hay khong
                if (!IsNotNull(data.TreatmentResultId) && lastPta.TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM && lastPta.TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BatBuocPhaiNhapKetQuaDieuTriVoiBenhNhanDieuTri);
                    return false;
                }
                if (IsNotNullOrEmpty(data.AppointmentExamRoomIds))
                {
                    List<string> executeRoomNames = HisExecuteRoomCFG.DATA
                        .Where(o => data.AppointmentExamRoomIds.Contains(o.ROOM_ID) && o.IS_EXAM != Constant.IS_TRUE)
                        .Select(o => o.EXECUTE_ROOM_NAME)
                        .ToList();
                    if (IsNotNullOrEmpty(executeRoomNames))
                    {
                        string nameStr = string.Join(",", executeRoomNames);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongPhaiLaPhongKham, nameStr);
                        return false;
                    }
                }

                program = data.ProgramId.HasValue ? new HisProgramGet().GetById(data.ProgramId.Value) : null;

                if (data.CreateOutPatientMediRecord
                    || (lastPta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU && HisTreatmentCFG.MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT))
                {
                    if (program == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaCoThongTinChuongTrinh);
                        return false;
                    }
                    if (HisTreatmentCFG.AUTO_STORE_MEDI_RECORD_BY_PROGRAM && !program.DATA_STORE_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuongTrinhChuaThietLapTuBenhAn, program.PROGRAM_NAME);
                        return false;
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        public bool VerifyRequireField2(HisTreatmentFinishSDO data, HIS_PATIENT_TYPE_ALTER lastPta, ref HIS_PROGRAM program)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("data.TreatmentId");

                if (IsNotNullOrEmpty(data.AppointmentExamRoomIds))
                {
                    List<string> executeRoomNames = HisExecuteRoomCFG.DATA
                        .Where(o => data.AppointmentExamRoomIds.Contains(o.ROOM_ID) && o.IS_EXAM != Constant.IS_TRUE)
                        .Select(o => o.EXECUTE_ROOM_NAME)
                        .ToList();
                    if (IsNotNullOrEmpty(executeRoomNames))
                    {
                        string nameStr = string.Join(",", executeRoomNames);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_KhongPhaiLaPhongKham, nameStr);
                        return false;
                    }
                }

                program = data.ProgramId.HasValue ? new HisProgramGet().GetById(data.ProgramId.Value) : null;

                if (data.CreateOutPatientMediRecord
                    || (lastPta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU && HisTreatmentCFG.MUST_SET_PROGRAM_WHEN_FINISHING_IN_PATIENT))
                {
                    if (program == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaCoThongTinChuongTrinh);
                        return false;
                    }
                    if (HisTreatmentCFG.AUTO_STORE_MEDI_RECORD_BY_PROGRAM && !program.DATA_STORE_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuongTrinhChuaThietLapTuBenhAn, program.PROGRAM_NAME);
                        return false;
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        public bool HasXml4210CollinearFolderPath()
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(HisTreatmentCFG.XML4210_COLLINEAR_FOLDER_PATH))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaCauHinhThuMucLuuXmlThongTuyen);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        public bool VerifyBlockAppointment(HisTreatmentFinishSDO data, HIS_PATIENT_TYPE_ALTER lastPta)
        {
            bool valid = true;
            try
            {
                if (HisTreatmentCFG.BLOCK_APPOINTMENT_OPTION == 1
                    && data.TreatmentEndTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__HEN
                    && lastPta.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                {
                    if (lastPta.RIGHT_ROUTE_CODE == MOS.LibraryHein.Bhyt.HeinRightRoute.HeinRightRouteCode.FALSE)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_BenhNhanBhytTraiTuyenKhongChoPhepHenKham);
                        return false;
                    }

                    if (lastPta.HEIN_CARD_TO_TIME.HasValue && data.AppointmentTime.HasValue)
                    {
                        DateTime toData = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(lastPta.HEIN_CARD_TO_TIME.Value).Value;
                        DateTime appointmentDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.AppointmentTime.Value).Value;
                        if (appointmentDate.Date > toData.Date)
                        {
                            string to_str = Inventec.Common.DateTime.Convert.TimeNumberToDateString(lastPta.HEIN_CARD_TO_TIME.Value);
                            string appoint_str = Inventec.Common.DateTime.Convert.TimeNumberToDateString(data.AppointmentTime.Value);
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_NgayHenKhamLoHonNgayHanDenTheBHYT, appoint_str, to_str);
                            return false;
                        }
                    }
                }
                else if (HisTreatmentCFG.BLOCK_APPOINTMENT_OPTION == 2
                    && lastPta.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT  // Doi tuong benh nhan cua dien doi tuong moi nhat tuong ung voi ho so la BHYT theo cau hinh
                    && lastPta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM  // Dien dieu tri cua dien doi tuong moi nhat tuong ung voi ho so la Kham
                    && lastPta.RIGHT_ROUTE_TYPE_CODE == MOS.LibraryHein.Bhyt.HeinRightRouteType.HeinRightRouteTypeCode.APPOINTMENT  // Loai cua dien doi tuong moi nhat tuong ung voi ho so la Trai Tuyen Hen Kham
                    && data.TreatmentEndTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__HEN)  // Loai ket thuc dieu tri la Hen Kham
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_BenhNhanTraiTuyenHenKhamKhongChoPhepXuTriKetThucVoiLoaiLaHenKham);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        public bool VerifyApproveRation(List<HIS_SERVICE_REQ> serviceReqs, HIS_PATIENT_TYPE_ALTER lastPta)
        {
            bool valid = true;
            try
            {
                if (HisTreatmentCFG.MUST_APPROVE_RATION_BEFORE_FINISH != HisTreatmentCFG.MustApproveRationBeforeFinishTreatment.BLOCK)
                {
                    return true;
                }

                if (lastPta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM)
                {
                    return true;
                }

                List<HIS_SERVICE_REQ> reqRations = serviceReqs != null ?
                    serviceReqs.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__AN).ToList() : null;

                if (!IsNotNullOrEmpty(reqRations))
                {
                    return true;
                }

                List<long> rationIds = reqRations.Where(o => o.RATION_SUM_ID.HasValue).Select(s => s.RATION_SUM_ID.Value).ToList();

                List<HIS_RATION_SUM> rationSums = null;

                if (IsNotNullOrEmpty(rationIds))
                {
                    HisRationSumFilterQuery rationFilter = new HisRationSumFilterQuery();
                    rationFilter.IDs = rationIds;
                    rationFilter.RATION_SUM_STT_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_RATION_SUM_STT.ID__REQ, IMSys.DbConfig.HIS_RS.HIS_RATION_SUM_STT.ID__REJECT };
                    rationSums = new HisRationSumGet().Get(rationFilter);
                }

                List<string> reqNotRationSums = reqRations.Where(o => !o.RATION_SUM_ID.HasValue).Select(s => s.SERVICE_REQ_CODE).ToList();

                if (IsNotNullOrEmpty(reqNotRationSums) || IsNotNullOrEmpty(rationSums))
                {
                    List<string> msgs = new List<string>();

                    if (IsNotNullOrEmpty(rationSums))
                    {
                        foreach (var item in rationSums)
                        {
                            string maYLenhs = string.Join(",", reqRations.Where(o => o.RATION_SUM_ID == item.ID).Select(s => s.SERVICE_REQ_CODE).ToList());
                            msgs.Add(String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisServiceReq_MaPhieuTongHopSuatAnMaYLenh, param.LanguageCode), item.RATION_SUM_CODE, maYLenhs));
                        }
                    }

                    if (IsNotNullOrEmpty(reqNotRationSums))
                    {
                        string maYLenhs = string.Join(",", reqNotRationSums);
                        msgs.Add(String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisServiceReq_ChuaTongHopSuatAnMaYLenh, param.LanguageCode), maYLenhs));
                    }

                    string messages = String.Join(".\n", msgs);

                    valid = false;
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_YLenhChuaTongHopHoacDuyetSuatAn, messages);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        public bool IsValidDeathCertBook(HisTreatmentFinishSDO data, WorkPlaceSDO workPlace, ref V_HIS_DEATH_CERT_BOOK deathCertBook)
        {
            bool valid = true;
            try
            {
                if (data.DeathCertBookId.HasValue && data.TreatmentEndTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__CHET)
                {
                    deathCertBook = new HisDeathCertBookGet().GetViewById(data.DeathCertBookId.Value);

                    if (deathCertBook == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SoChungTuKhongTonTai);
                        return false;
                    }

                    if (deathCertBook.IS_ACTIVE != Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SoChungTuDangBiKhoa, deathCertBook.DEATH_CERT_BOOK_NAME);
                        return false;
                    }

                    if (deathCertBook.CURRENT_DEATH_CERT_NUM.HasValue && deathCertBook.CURRENT_DEATH_CERT_NUM >= (deathCertBook.FROM_NUM_ORDER + deathCertBook.TOTAL - 1))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SoChungTuDaHetSo, deathCertBook.DEATH_CERT_BOOK_NAME);
                        return false;
                    }

                    if (workPlace != null && deathCertBook.BRANCH_ID.HasValue && deathCertBook.BRANCH_ID != workPlace.BranchId)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SoChungTuThuocChiNhanhKhac, deathCertBook.DEATH_CERT_BOOK_NAME);
                        return false;
                    }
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


        internal bool IsValidMinimumTimesForExam(HIS_TREATMENT treatment, List<HIS_SERVICE_REQ> serviceReqs, long outTime)
        {
            bool result = true;
            if (HisTreatmentCFG.MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS.HasValue)
            {
                List<long> serviceTypeIds = new List<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT
                };

                if (IsNotNullOrEmpty(serviceReqs) && outTime > treatment.IN_TIME)
                {
                    var timeBetweenInAndOut = ProcessOutAndInTime(treatment.IN_TIME, outTime);

                    if (timeBetweenInAndOut > 0)
                    {
                        bool isNotValid = true;
                        isNotValid = isNotValid && (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM);
                        isNotValid = isNotValid && (treatment.TDL_PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT);
                        isNotValid = isNotValid && (treatment.IS_EMERGENCY != Constant.IS_TRUE);
                        isNotValid = isNotValid && serviceReqs.Exists(o => o.IS_NO_EXECUTE != Constant.IS_TRUE && o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT && IsNotNullOrEmpty(serviceTypeIds) && serviceTypeIds.Contains(o.SERVICE_REQ_TYPE_ID));
                        isNotValid = isNotValid && (Math.Floor(timeBetweenInAndOut) <= HisTreatmentCFG.MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS.Value);

                        if (isNotValid)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BenhNhanCoThoiGianKhamVaCLSItHonPhutChoPhepKetThuc, HisTreatmentCFG.MINIMUM_TIMES_FOR_EXAM_WITH_SUBCLINICALS.Value.ToString());
                            result = false;
                        }
                    }
                    else
                    {
                        LogSystem.Info(string.Format("Thoi gian vao vien lon hon thoi gian ra vien theo TREATMENT_CODE: {0}", treatment.TREATMENT_CODE));
                    }
                }
                else
                {
                    LogSystem.Info(string.Format("Khong co thong tin thoi gian ra vien hoac khong co serviceReps theo TREATMENT_CODE: {0}", treatment.TREATMENT_CODE));
                }
            }
            else
            {
                LogSystem.Info("Key cau hinh khai bao so phut cho cho phep ket thu dieu tri voi dien dieu tri kham chua duoc khai bao");
            }
            return result;
        }

        private double ProcessOutAndInTime(long inTime, long outTime)
        {
            DateTime? dateInTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(inTime);
            DateTime? dateOutTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(outTime);
            double minutes = dateInTime.HasValue && dateOutTime.HasValue ? (dateOutTime - dateInTime).Value.TotalMinutes : 0;
            return minutes;
        }

        public bool IsIntructionTimeNotGreaterThanFinishTime(List<HIS_SERVICE_REQ> serviceReqs)
        {
            bool result = true;
            if (HisTreatmentCFG.IS_INTRUCTION_TIME_MUST_NOT_GREATER_THAN_FINISH_TIME && IsNotNullOrEmpty(serviceReqs))
            {
                List<long> inValidTypeIds = new List<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM
                };

                var serviceReqNotValid = serviceReqs.Where(w => !inValidTypeIds.Contains(w.SERVICE_REQ_TYPE_ID) && w.INTRUCTION_TIME > w.FINISH_TIME).ToList();
                if (IsNotNullOrEmpty(serviceReqNotValid))
                {
                    var ids = serviceReqNotValid.Select(s => s.SERVICE_REQ_CODE).ToList();
                    string codes = string.Join(", ", ids);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CacYLenhCoThoiGianChiDinhLonHonThoiGianKetThuc, codes);
                    result = false;
                }
            }
            return result;
        }

        internal bool IsValidMinProcessTime(long? startTime, long? finishTime, List<HIS_SERE_SERV> recentSereServs, List<HIS_SERVICE_REQ> serviceReqs)
        {
            bool valid = true;
            try
            {
                if (startTime.HasValue && finishTime.HasValue && startTime > 0 && finishTime > 0
                    && recentSereServs != null && recentSereServs.Count > 0)
                {
                    DateTime? beginTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(startTime.Value);
                    DateTime? endTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(finishTime.Value);
                    var listServiceIds = recentSereServs.Select(o => o.SERVICE_ID).ToList() ?? new List<long>();
                    var listServices = HisServiceCFG.HAS_MIN_PROCESS_TIME_DATA_VIEW.Where(o => listServiceIds.Contains(o.ID)).ToList() ?? new List<V_HIS_SERVICE>();
                    if (beginTime.HasValue && endTime.HasValue)
                    {
                        List<long> listMinProcessTime_Invalid = new List<long>();
                        foreach (var sereServ in recentSereServs)
                        {
                            double minutes = (endTime - beginTime).Value.TotalMinutes;
                            var service = IsNotNull(sereServ) ? listServices.Where(o => o.ID == sereServ.SERVICE_ID).FirstOrDefault() : null;
                            var minProcessTime = IsNotNull(service) && service.MIN_PROCESS_TIME.HasValue ? service.MIN_PROCESS_TIME.Value : 0;
                            HIS_SERVICE_REQ req = IsNotNullOrEmpty(serviceReqs) ? serviceReqs.FirstOrDefault(o => o.ID == sereServ.SERVICE_REQ_ID) : null;
                            if (req != null)
                            {
                                long startTimeValue = 0;
                                if (req.START_TIME.HasValue)
                                {
                                    startTimeValue = req.START_TIME.Value;
                                }
                                else
                                {
                                    startTimeValue = req.INTRUCTION_TIME;
                                }

                                if (startTimeValue > 0)
                                {
                                    var reqStartTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(startTimeValue).Value;
                                    reqStartTime = reqStartTime.AddSeconds(-reqStartTime.Second);

                                    if ((endTime - reqStartTime).Value.TotalMinutes < minProcessTime)
                                    {
                                        listMinProcessTime_Invalid.Add(minProcessTime);
                                    }
                                }
                            }
                        }
                        if (listMinProcessTime_Invalid != null && listMinProcessTime_Invalid.Count > 0)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_BenhNhanCoThoiGianThucHienKhamItHonSoPhut, listMinProcessTime_Invalid.Max().ToString());
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsFinishMandatoryService(HIS_TREATMENT treatment, List<HIS_SERE_SERV> existsSereServs)
        {
            bool valid = true;
            try
            {
                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == treatment.TDL_TREATMENT_TYPE_ID).FirstOrDefault();

                if (treatmentType.REQUIRED_SERVICE_ID != null)
                {
                    if (!existsSereServs.Exists(o => o.SERVICE_ID == treatmentType.REQUIRED_SERVICE_ID &&
                        o.IS_DELETE != Constant.IS_TRUE && o.IS_NO_EXECUTE != Constant.IS_TRUE))
                    {
                        V_HIS_SERVICE vservice = HisServiceCFG.DATA_VIEW.Where(o => o.ID == treatmentType.REQUIRED_SERVICE_ID).FirstOrDefault();
                        string sv = string.Format("{0}-{1}", vservice.SERVICE_CODE, vservice.SERVICE_NAME);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BanCanChiDinhDichVu, sv);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;

        }

        internal bool IsValidIcdCode(HIS_TREATMENT treatment, HisTreatmentFinishSDO data)
        {
            bool valid = true;
            try
            {
                HIS_ICD icd = HisIcdCFG.DATA.Where(o => o.ICD_CODE == data.IcdCode).FirstOrDefault();
                if (icd != null && icd.DO_NOT_USE_HEIN == Constant.IS_TRUE)
                {
                    if (data != null && treatment.TDL_PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisIcd_MaBenhKhongDuocBaoHiemYTeThanhToan, data.IcdCode);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsValidFinishTime(OutPatientPresSDO data, HIS_SERVICE_REQ parent)
        {
            bool valid = true;
            try
            {
                if (parent != null && data.TreatmentFinishSDO != null && parent.START_TIME > data.TreatmentFinishSDO.TreatmentFinishTime)
                {
                    string beginTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(parent.START_TIME.Value);
                    string endTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(data.TreatmentFinishSDO.TreatmentFinishTime);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_YLenhCoThoiGianXuLyLonHonThoiGianKetthucDieutri
, parent.SERVICE_REQ_CODE, beginTime, endTime);
                    return false;

                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        //ktra thông tin pha thai
        internal bool IsValidAbortionInfo(HisTreatmentFinishSDO data)
        {
            bool valid = true;
            try
            {
                if (data != null
                    && ((data.TreatmentEndTypeExtId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE_EXT.ID__NGHI_OM) || (data.TreatmentEndTypeExtId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE_EXT.ID__NGHI_DUONG_THAI))
                    && (data.IsPregnancyTermination == true)
                    && ((data.GestationalAge == null) || (data.PregnancyTerminationReason == null) || (data.PregnancyTerminationTime == null)))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ThieuThongTinTuoiThaiHoacLyDoDinhChiThai);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        //ktra đơn tạm
        internal bool IsValidTemporaryPres(List<HIS_SERVICE_REQ> serviceReqs)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(serviceReqs))
                {
                    List<HIS_SERVICE_REQ> srs = serviceReqs.Where(o => o.IS_TEMPORARY_PRES == Constant.IS_TRUE).ToList();
                    if (IsNotNullOrEmpty(srs))
                    {
                        long hisServiceReq = srs.Count();
                        string serviceReqCodes = string.Join(",", srs.Select(s => s.SERVICE_REQ_CODE).Distinct());
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoConDonThuocTamChuaXuLy, hisServiceReq.ToString(), serviceReqCodes);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        //không cho phép kết thúc điều trị nếu tồn tại giao dịch đang bị khóa
        internal bool DoNotFinishTransactionNotIsActive(HisTreatmentFinishSDO data)
        {
            bool valid = true;
            try
            {
                if (data != null && !data.IsTemporary)
                {
                    HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                    filter.TREATMENT_ID = data.TreatmentId;
                    filter.IS_DELETE = Constant.IS_FALSE;
                    filter.IS_CANCEL = false;
                    filter.IS_ACTIVE = Constant.IS_FALSE;
                    List<HIS_TRANSACTION> transations = new HisTransactionGet().Get(filter);
                    if (IsNotNullOrEmpty(transations))
                    {
                        List<string> transactionCodes = transations.Select(o => o.TRANSACTION_CODE).ToList();
                        if (IsNotNullOrEmpty(transactionCodes))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDangBiTamKhoa, string.Join(", ", transactionCodes));
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        /// <summary>
        /// Canh bao cong no khi ket thuc ho so thuoc dien thu sau.
        /// </summary>
        internal bool IsValidPaylaterDebt(HisTreatmentFinishSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null || data.IsTemporary)
                {
                    return true;
                }

                HisTreatmentCFG.PaylaterWarningOption option = HisTreatmentCFG.PAYLATER_ON_FINISH_OPTION;
                if (option == HisTreatmentCFG.PaylaterWarningOption.DISABLED)
                {
                    return true;
                }

                //Nguoi dung da xac nhan van ket thuc thi bo qua DUNG buoc kiem tra cong no nay.
                //Khi cau hinh o muc chan han thi khong cho xac nhan de di tiep.
                if (data.IsConfirmedPaylaterDebt && option == HisTreatmentCFG.PaylaterWarningOption.WARNING)
                {
                    return true;
                }

                decimal unpaid = 0;
                if (!new HisTreatmentGet(param).IsPaylaterDebtOverThreshold(data.TreatmentId, ref unpaid))
                {
                    return true;
                }

                string unpaidText = unpaid.ToString("#,##0", System.Globalization.CultureInfo.InvariantCulture);
                if (option == HisTreatmentCFG.PaylaterWarningOption.BLOCK)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoThuSauConNo___KhongChoKetThuc, unpaidText);
                    return false;
                }

                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoThuSauConNo___XacNhanKetThuc, unpaidText);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        /// <summary>
        /// Chan ket thuc dieu tri khi ho so chua hoan tat vien phi.
        /// Chi ap voi ho so thuoc dien thanh toan truoc ket thuc dieu tri (QT06, QT06b),
        /// nguong no co dinh la 0 dong (QT07) - KHONG dung lai nguong canh bao no thu sau.
        /// </summary>
        internal bool IsValidPayBeforeFinishDebt(HisTreatmentFinishSDO data, HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                HisTreatmentCFG.PayBeforeFinishOption option = HisTreatmentCFG.PAY_BEFORE_FINISH_OPTION;
                if (option == HisTreatmentCFG.PayBeforeFinishOption.DISABLED)
                {
                    return true;
                }

                //Muc canh bao va nguoi dung da dong y thi bo qua DUNG buoc kiem tra vien phi nay.
                //Muc chan han thi co xac nhan khong co tac dung.
                if (data != null && data.IsConfirmedPayBeforeFinishDebt
                    && option == HisTreatmentCFG.PayBeforeFinishOption.WARNING)
                {
                    return true;
                }

                if (treatment == null)
                {
                    return true;
                }

                if (!new MOS.MANAGER.HisTreatment.PayBeforeFinish.PayBeforeFinishUtil(param).IsInScope(treatment))
                {
                    return true;
                }

                V_HIS_TREATMENT_FEE treatmentFee = new HisTreatmentGet(param).GetFeeViewById(treatment.ID);

                //Khong lay duoc ban ghi tien thi khong xac dinh duoc so con no.
                //Tuyet doi khong duoc coi la het no nen van chan.
                if (treatmentFee == null)
                {
                    this.SetPayBeforeFinishMessage(option, "?");
                    return false;
                }

                decimal unpaid = CommonUtil.NVL(new HisTreatmentGet(param).GetUnpaid(treatmentFee));
                if (unpaid <= 0)
                {
                    return true;
                }

                string unpaidText = unpaid.ToString("#,##0", System.Globalization.CultureInfo.InvariantCulture);
                this.SetPayBeforeFinishMessage(option, unpaidText);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        /// <summary>
        /// Dat cau thong bao cho dung muc cau hinh: chan han hay canh bao co xac nhan.
        /// </summary>
        private void SetPayBeforeFinishMessage(HisTreatmentCFG.PayBeforeFinishOption option, string unpaidText)
        {
            if (option == HisTreatmentCFG.PayBeforeFinishOption.WARNING)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaHoanTatVienPhi___XacNhanKetThuc, unpaidText);
                return;
            }

            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuaHoanTatVienPhi___KhongChoKetThuc, unpaidText);
        }

        //ktra cân nặng
        internal bool IsValidWeight(HisTreatmentFinishSDO data)
        {
            bool valid = true;
            try
            {
                if (data != null && HisTreatmentCFG.FINISH_DHST_REQUIRED_WEIGHT)
                {
                    List<HIS_DHST> dhsts = new HisDhstGet().GetByTreatmentId(data.TreatmentId);
                    List<HIS_DHST> lstDhstNotWeight = null;
                    List<HIS_DHST> lstDhstWeight = null;
                    if (IsNotNullOrEmpty(dhsts))
                    {
                        lstDhstNotWeight = dhsts.Where(o => o.WEIGHT == null || o.WEIGHT == 0).ToList();
                        lstDhstWeight = dhsts.Where(o => o.WEIGHT > 0).ToList();
                    }

                    if (!IsNotNullOrEmpty(dhsts) || (IsNotNullOrEmpty(lstDhstNotWeight) && !IsNotNullOrEmpty(lstDhstWeight)))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BatBuocNhapCanNang);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }


        internal bool IsValidForOneYear(HisTreatmentFinishSDO data, HIS_TREATMENT currentTreatment)
        {
            bool valid = true;
            try
            {
                if (data == null || currentTreatment == null)
                {
                    return true;
                }

                // Kiểm tra nếu mã bệnh chính được cấu hình VALID_1_YEAR = 1 và Loại ra viện là Chuyển viện
                HIS_ICD icd = HisIcdCFG.DATA != null ? HisIcdCFG.DATA.FirstOrDefault(o => o.ICD_CODE == data.IcdCode) : null;
                bool isOneYear = icd != null && icd.VALID_1_YEAR == Constant.IS_TRUE;
                bool isChuyenVien = data.TreatmentEndTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__CHUYEN;

                if (isOneYear && isChuyenVien)
                {
                    // Lấy hết bản ghi HIS_TREATMENT của bệnh nhân
                    HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
                    filter.PATIENT_ID = currentTreatment.PATIENT_ID;
                    
                    List<HIS_TREATMENT> allPatientTreatments = new HisTreatmentGet().Get(filter);
                    
                    if (IsNotNullOrEmpty(allPatientTreatments))
                    {
                        // Lọc theo điều kiện:
                        // - Được check "Có giá trị trong 1 năm" VALID_1_YEAR = 1
                        // - Có thời gian chuyển viện (OUT_TIME có giá trị)
                        // - Có mã bệnh chính (ICD_CODE) trùng với ICD_CODE của lần khám hiện tại
                        // - Loại kết thúc là chuyển viện
                        var filteredTreatments = allPatientTreatments
                            .Where(o => o.VALID_1_YEAR == Constant.IS_TRUE
                                && o.OUT_TIME.HasValue
                                && o.ICD_CODE == data.IcdCode
                                && o.TREATMENT_END_TYPE_ID.HasValue 
                                && o.TREATMENT_END_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__CHUYEN
                                && o.ID != currentTreatment.ID) // Loại trừ hồ sơ hiện tại
                            .ToList();
                        
                        if (IsNotNullOrEmpty(filteredTreatments))
                        {
                            // Lấy bản ghi có OUT_TIME lớn nhất (chuyển viện gần nhất)
                            HIS_TREATMENT latestTransfer = filteredTreatments
                                .OrderByDescending(o => o.OUT_TIME.Value)
                                .FirstOrDefault();
                            
                            if (latestTransfer != null && latestTransfer.OUT_TIME.HasValue)
                            {
                                // So sánh ngày kết thúc OUT_TIME - ngày kết thúc điều trị hiện tại
                                DateTime? previousOutTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(latestTransfer.OUT_TIME.Value);
                                DateTime? currentFinishTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.TreatmentFinishTime);
                                
                                if (previousOutTime.HasValue && currentFinishTime.HasValue)
                                {
                                    double daysDifference = (currentFinishTime.Value - previousOutTime.Value).TotalDays;
                                    
                                    // Nếu < 365 ngày thì trả về thông báo
                                    if (daysDifference < 365)
                                    {
                                        // Định dạng thời gian dd/mm/yyyy hh:mm
                                        string outTimeStr = Inventec.Common.DateTime.Convert.TimeNumberToDateString(latestTransfer.OUT_TIME.Value);
                                        string roomName = "";
                                        
                                        // Lấy tên phòng chuyển từ END_ROOM_ID
                                        if (latestTransfer.END_ROOM_ID.HasValue)
                                        {
                                            V_HIS_ROOM room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.FirstOrDefault(o => o.ID == latestTransfer.END_ROOM_ID.Value) : null;
                                            roomName = room != null ? room.ROOM_NAME : "";
                                        }                                        
                                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChuyenvienThoiHan1Nam, outTimeStr, roomName);
                                        valid = false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        /// <summary>
        /// Kiểm tra số lượng thuốc bệnh nhân đã dùng so với số lượng bác sĩ kê
        /// </summary>
        /// <param name="data"></param>
        /// <param name="existsSereServs"></param>
        /// <returns></returns>
        internal bool IsValidUsedDrugQuantity(HisTreatmentFinishSDO data, List<HIS_SERE_SERV> existsSereServs)
        {
            bool valid = true;
            try
            {
                if (!HisTreatmentCFG.CHECK_USED_DRUG_QUANTITY_MISMATCH)
                {
                    return true;
                }

                // Lấy ra HIS_SERE_SERV thỏa mãn đồng thời các điều kiện:
                // TREATMENT_ID = id của hồ sơ đang mở
                // TDL_SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC
                // IS_DELETE khác 1
                List<HIS_SERE_SERV> drugSereServs = existsSereServs != null ? existsSereServs.Where(o => o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC && o.IS_DELETE != Constant.IS_TRUE && o.EXP_MEST_MEDICINE_ID.HasValue).ToList() : null;

                if (!IsNotNullOrEmpty(drugSereServs))
                {
                    return true;
                }

                // Lấy danh sách EXP_MEST_MEDICINE_ID từ HIS_SERE_SERV
                List<long> expMestMedicineIds = drugSereServs.Where(o => o.EXP_MEST_MEDICINE_ID.HasValue).Select(o => o.EXP_MEST_MEDICINE_ID.Value).Distinct().ToList();

                if (!IsNotNullOrEmpty(expMestMedicineIds))
                {
                    return true;
                }

                // Lấy ra HIS_EXP_MEDIMATE_USED thỏa mãn đồng thời các điều kiện:
                // TDL_TREATMENT_ID = id của hồ sơ đang mở
                // EXP_MEST_MEDICINE_IDs = EXP_MEST_MEDICINE_ID (HIS_SERE_SERV)
                HisExpMedimateUsedFilterQuery filter = new HisExpMedimateUsedFilterQuery();
                filter.TDL_TREATMENT_ID = data.TreatmentId;
                filter.EXP_MEST_MEDICINE_IDs = expMestMedicineIds;
                List<HIS_EXP_MEDIMATE_USED> expMedimateUseds = new HisExpMedimateUsedGet().Get(filter);

                // Nếu HIS_EXP_MEDIMATE_USED có dữ liệu
                if (IsNotNullOrEmpty(expMedimateUseds))
                {
                    // Nhóm theo EXP_MEST_MEDICINE_ID và tính tổng AMOUNT
                    var usedGroupByExpMestMedicine = expMedimateUseds
                        .Where(o => o.EXP_MEST_MEDICINE_ID.HasValue)
                        .GroupBy(o => o.EXP_MEST_MEDICINE_ID.Value)
                        .ToDictionary(g => g.Key, g => g.Sum(x => x.AMOUNT ?? 0));

                    foreach (var sereServ in drugSereServs)
                    {
                        if (!sereServ.EXP_MEST_MEDICINE_ID.HasValue)
                        {
                            continue;
                        }

                        long expMestMedicineId = sereServ.EXP_MEST_MEDICINE_ID.Value;
                        decimal prescribedAmount = sereServ.AMOUNT; // Số lượng bác sĩ kê (YYY)

                        // Kiểm tra xem có dữ liệu đã dùng không
                        if (usedGroupByExpMestMedicine.ContainsKey(expMestMedicineId))
                        {
                            decimal usedAmount = usedGroupByExpMestMedicine[expMestMedicineId]; // Tổng số lượng thuốc đã dùng (XXX)

                            // Nếu tổng số lượng AMOUNT (HIS_EXP_MEDIMATE_USED) < số lượng bác sĩ kê AMOUNT (HIS_SERE_SERV)
                            if (usedAmount < prescribedAmount)
                            {
                                // Thông báo: "Tổng số lượng thuốc bệnh nhân đã dùng XXX nhỏ hơn tổng số lượng thuốc đã kê YYY của y lệnh ZZZ"
                                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatmentFinish_TongSoLuongBenhNhanDaDungThuoc, usedAmount.ToString(), prescribedAmount.ToString(), sereServ.TDL_SERVICE_REQ_CODE);
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }
    }
}
