using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisMachine;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceSpeciality;
using MOS.MANAGER.HisSpeciality;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisServiceReq.Common.Update.Status;
using MOS.MANAGER.HisServiceReq.Pacs;
using MOS.MANAGER.HisServiceReq.Test.LisIntegrateThread;
using MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor;
using MOS.MANAGER.HisServiceReq.Test.LisSenderV1;
using MOS.MANAGER.HisServiceReq.Test.SendResultToLabconn;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using MOS.MANAGER.HisTreatment.Util;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.NmsNotification;
using MOS.MANAGER.HisCard;
using MOS.MANAGER.HisExecuteRoleUser;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisEkip;
using MOS.MANAGER.HpsNotification;

namespace MOS.MANAGER.HisServiceReq.Update.Status
{
    partial class HisServiceReqUpdateStart : BusinessBase
    {
        private HIS_SERVICE_REQ before = null;
        private HisEkipUserTruncate hisEkipUserTruncate;
        private HisEkipTruncate hisEkipTruncate;
        private HisSereServUpdate hisSereServUpdate;
        private HisServiceReqUpdateStartProcessorEkip hisServiceReqUpdateStartProcessorEkip;

        class ThreadExportXmlData
        {
            public HIS_TREATMENT Treatment { get; set; }
            public HIS_BRANCH Branch { get; set; }
            public HIS_SERVICE_REQ ServiceReq { get; set; }
            public HIS_PATIENT_TYPE_ALTER PatientTypeAlter { get; set; }
        }

        internal HisServiceReqUpdateStart()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqUpdateStart(CommonParam param)
            : base(param)
        {
            this.Init();
        }
        private void Init()
        {
            this.hisEkipTruncate = new HisEkipTruncate(param);
            this.hisEkipUserTruncate = new HisEkipUserTruncate(param);
            this.hisSereServUpdate = new HisSereServUpdate(param);
            this.hisServiceReqUpdateStartProcessorEkip = new HisServiceReqUpdateStartProcessorEkip(param);
        }

        /// <summary>
        /// Bat dau xu ly dich vu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Start(long id, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            try
            {
                HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(id);
                result = this.Start(serviceReq, true, ref resultData, null, null);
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
        /// Bat dau xu ly dich vu (co thong tin thu ky)
        /// </summary>
        internal bool Start(HisServiceReqStartSDO data, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            try
            {
                if (!HisServiceReqSecretaryValidator.IsValid(param, data.SECRETARY_LOGINNAME, data.SECRETARY_USERNAME))
                {
                    return false;
                }
                HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(data.ID);
                result = this.Start(serviceReq, true, ref resultData, null, null, null, data.SECRETARY_LOGINNAME, data.SECRETARY_USERNAME);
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
        /// Bat dau xu ly dich vu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool StartWithTime(HIS_SERVICE_REQ data, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            try
            {
                if (!HisServiceReqSecretaryValidator.IsValid(param, data.SECRETARY_LOGINNAME, data.SECRETARY_USERNAME))
                {
                    return false;
                }
                HIS_SERVICE_REQ raw = new HisServiceReqGet().GetById(data.ID);
                result = this.Start(raw, true, ref resultData, data.EXECUTE_LOGINNAME, data.EXECUTE_USERNAME, data.START_TIME, data.SECRETARY_LOGINNAME, data.SECRETARY_USERNAME);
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
        /// Bat dau xu ly dich vu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Start(string code, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            try
            {
                string serviceReqCode = String.Format("{0:000000000000}", int.Parse(code));
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.SERVICE_REQ_CODE__EXACT = serviceReqCode;
                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);

                if (!IsNotNullOrEmpty(serviceReqs))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }
                result = this.Start(serviceReqs[0], true, ref resultData, null, null);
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
        /// Bat dau xu ly dich vu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Start(HIS_SERVICE_REQ serviceReq, bool mustVerifyStart, ref HIS_SERVICE_REQ resultData, string loginname, string username, long? startTime = null, string secretaryLoginname = null, string secretaryUsername = null)
        {
            bool result = false;
            try
            {
                Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                before = Mapper.Map<HIS_SERVICE_REQ>(serviceReq);

                if (!string.IsNullOrWhiteSpace(secretaryLoginname))
                {
                    serviceReq.SECRETARY_LOGINNAME = secretaryLoginname;
                    serviceReq.SECRETARY_USERNAME = secretaryUsername;
                }

                HisServiceReqCheck checker = new HisServiceReqCheck(param);
                bool valid = true;

                if (serviceReq != null && serviceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL && serviceReq.START_TIME != startTime)
                {
                    mustVerifyStart = false;
                }
                //Gan thong tin start_time de phuc vu ham check "start"
                if (startTime.HasValue)
                {
                    serviceReq.START_TIME = startTime.Value;
                }
                else
                {
                    serviceReq.START_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                }

                //Gan thong tin nguoi xu ly de phuc vu ham check "start"
                if (String.IsNullOrWhiteSpace(loginname) && !string.IsNullOrWhiteSpace(Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName()))
                {
                    serviceReq.EXECUTE_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    serviceReq.EXECUTE_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    serviceReq.EXECUTE_USER_TITLE = HisEmployeeUtil.GetTitle(serviceReq.EXECUTE_LOGINNAME);
                    WorkPlaceSDO workPlaceSdo = TokenManager.GetWorkPlace(serviceReq.EXECUTE_ROOM_ID);
                    serviceReq.EXE_DESK_ID = workPlaceSdo != null ? workPlaceSdo.DeskId : null;
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(username))
                    {
                        serviceReq.EXECUTE_USERNAME = username;
                    }
                    if (!string.IsNullOrWhiteSpace(loginname))
                    {
                        serviceReq.EXECUTE_LOGINNAME = loginname;
                        serviceReq.EXECUTE_USER_TITLE = HisEmployeeUtil.GetTitle(loginname);
                    }
                }
                serviceReq.EXE_WORKING_SHIFT_ID = TokenManager.GetWorkingShift();

                //Truoc day so START_TIME SAU khi vua gan bang now() nen voi Start thuong (khong truyen gio) dieu kien luon dung
                //=> y lenh dang xu ly (ca y lenh kham) van "bat dau lai" duoc, ghi de gio bat dau va nguoi thuc hien.
                //Nay chi bo qua kiem tra khi y lenh dang xu ly ma CHUA co gio bat dau (vd GPB sau khi lay mau) va goi Start thuong, giu hanh vi cu cho truong hop nay.
                //Y lenh khong phai kham dang xu ly da duoc noi o tren (mustVerifyStart = false); y lenh kham dang xu ly phai qua IsAllowedForStart => bi chan.
                if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL && !startTime.HasValue && before != null && !before.START_TIME.HasValue)
                {
                    valid = true;
                }
                else
                {
                    valid = !mustVerifyStart || checker.IsAllowedForStart(serviceReq);
                }
                valid = valid && this.IsValidWithSpeciality(serviceReq);
                if (valid)
                {
                    serviceReq.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL;
                    
                    if (this.ProcessStartUnstart(serviceReq, ref resultData))
                    {
                        result = true;
                        //Tao thread moi de gui du lieu tich hop
                        this.InitThreadSendAssign(resultData);

                        var executeRoomId = resultData.EXECUTE_ROOM_ID;
                        if (TheVietCFG.NUM_ORDER_BEFORE_NOTIFY_EXAM > 0 && HisExecuteRoomCFG.DATA.Exists(t => t.ROOM_ID == executeRoomId && t.IS_EXAM == Constant.IS_TRUE))
                        {
                            //Tao thread moi de gui thong bao NMS
                            this.InitThreadSendNotification(resultData);
                        }
                        if (serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                        {
                            //Tao thread moi de Tự động xuất XML checkin khi xử lý khám
                            this.IntegrateThreadInit(serviceReq);
                        }

                        if (!this.hisServiceReqUpdateStartProcessorEkip.Run(serviceReq))
                        {
                            LogSystem.Debug("Goi ham cap nhat hisServiceReqUpdateStartProcessorEkip that bai");
                        }

                        if (HisServiceReqCFG.AUTO_MOS_BENHNHAN_NOTIFY_OPTION 
                            && HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_NUM_ORDER_BEFORE.Value > 0
                            && HisExecuteRoomCFG.DATA.Exists(t => t.ROOM_ID == executeRoomId && t.IS_EXAM == Constant.IS_TRUE))
                        {
                            //Tao thread moi de gui thong bao NMS qua HPS
                            this.InitThreadSendNotificationPatientHPS(resultData);
                        }


                        new EventLogGenerator(EventLog.Enum.HisServiceReq_BatDauXuLy)
                            .TreatmentCode(serviceReq.TDL_TREATMENT_CODE)
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE).Run();
                    }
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

        /// <summary>
        /// Chan xu ly dich vu ngoai pham vi chuyen mon cua tai khoan dang nhap (theo cau hinh DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY)
        /// </summary>
        /// <param name="serviceReq"></param>
        /// <returns></returns>
        private bool IsValidWithSpeciality(HIS_SERVICE_REQ serviceReq)
        {
            bool valid = true;
            try
            {
                if (!HisServiceReqCFG.DO_NOT_EXECUTE_SERVICES_OUTSIDE_SPECIALITY)
                {
                    return true;
                }
                HIS_EMPLOYEE employee = HisEmployeeUtil.GetEmployee();
                if (employee == null || String.IsNullOrWhiteSpace(employee.SPECIALITY_CODES))
                {
                    return true;
                }
                List<string> specialityCodes = employee.SPECIALITY_CODES.Split(';').Select(o => o.Trim()).Where(o => !String.IsNullOrEmpty(o)).ToList();
                if (!IsNotNullOrEmpty(specialityCodes))
                {
                    return true;
                }
                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                if (!IsNotNullOrEmpty(sereServs))
                {
                    return true;
                }
                //Lay toan bo thiet lap "Dich vu - Pham vi chuyen mon" cua cac dich vu trong y lenh
                List<long> serviceIds = sereServs.Select(o => o.SERVICE_ID).Distinct().ToList();
                HisServiceSpecialityFilterQuery serviceSpecialityFilter = new HisServiceSpecialityFilterQuery();
                if (serviceIds.Count == 1)
                {
                    serviceSpecialityFilter.SERVICE_ID = serviceIds[0];
                }
                else
                {
                    serviceSpecialityFilter.SERVICE_IDs = serviceIds;
                }
                List<HIS_SERVICE_SPECIALITY> serviceSpecialities = new HisServiceSpecialityGet(param).Get(serviceSpecialityFilter);
                //Khong co dich vu nao duoc thiet lap pham vi chuyen mon => bo qua, khong canh bao
                if (!IsNotNullOrEmpty(serviceSpecialities))
                {
                    return true;
                }
                List<HIS_SPECIALITY> specialities = new HisSpecialityGet().Get(new HisSpecialityFilterQuery());
                List<long> specialityIds = IsNotNullOrEmpty(specialities) ? specialities.Where(o => specialityCodes.Contains(o.SPECIALITY_CODE)).Select(o => o.ID).ToList() : new List<long>();
                //Cac dich vu DA duoc thiet lap pham vi chuyen mon (chi kiem tra nhung dich vu nay)
                HashSet<long> configuredServiceIds = new HashSet<long>(serviceSpecialities.Select(o => o.SERVICE_ID));
                HashSet<long> allowedServiceIds = new HashSet<long>(serviceSpecialities.Where(o => specialityIds.Contains(o.SPECIALITY_ID)).Select(o => o.SERVICE_ID));
                foreach (var sereServ in sereServs)
                {
                    //Dich vu chua thiet lap "Dich vu - Pham vi chuyen mon" => bo qua, khong canh bao
                    if (!configuredServiceIds.Contains(sereServ.SERVICE_ID))
                    {
                        continue;
                    }
                    if (!allowedServiceIds.Contains(sereServ.SERVICE_ID))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_DichVuKhongThuocPhamViChuyenMon, sereServ.TDL_SERVICE_CODE, sereServ.TDL_SERVICE_NAME);
                        valid = false;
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

        internal bool Unstart(long id)
        {
            HIS_SERVICE_REQ resultData = new HIS_SERVICE_REQ();
            return this.Unstart(id, ref resultData);
        }

        /// <summary>
        /// Huy Bat dau xu ly dich vu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Unstart(long id, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            try
            {
                HIS_SERVICE_REQ raw = null;
                HIS_TREATMENT treatment = null;
                HisServiceReqCheck checker = new HisServiceReqCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisServiceReqStatusCheck startusChecker = new HisServiceReqStatusCheck(param);

                bool valid = checker.VerifyId(id, ref raw);
                valid = valid && checker.IsNotAprovedSurgeryRemuneration(raw);
                valid = valid && this.IsNotFinished(raw);
                valid = valid && treatmentChecker.VerifyId(raw.TREATMENT_ID, ref treatment);

                if (valid)
                {
                    if (raw.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && raw.TDL_PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT) 
                    {
                        HisServiceReqFilterQuery filters = new HisServiceReqFilterQuery();
                        filters.TREATMENT_ID = raw.TREATMENT_ID;
                        filters.TDL_PATIENT_TYPE_ID = raw.TDL_PATIENT_TYPE_ID;
                        filters.PARENT_ID = raw.ID;
                        string condition = string.Join(" AND ", new[]
                        {
                            "TREATMENT_ID = :TREATMENT_ID",
                            "(IS_DELETE IS NULL OR IS_DELETE <> 1)",
                            "(IS_NO_EXECUTE IS NULL OR IS_NO_EXECUTE <> 1)",
                            "TDL_PATIENT_TYPE_ID = :TDL_PATIENT_TYPE_ID",
                            "PARIENT_ID = :PARIENT_ID"
                        });

                        List<HIS_SERVICE_REQ> childPresReqs = new HisServiceReqGet().Get(filters);

                        if (IsNotNullOrEmpty(childPresReqs))
                        {
                            string serviceReqCodes = string.Join(", ", childPresReqs.Select(x => x.SERVICE_REQ_CODE));
                            MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.HisServiceReq_HuyBatDauYLenh, serviceReqCodes);
                            return false;
                        }
                    }
                    Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                    before = Mapper.Map<HIS_SERVICE_REQ>(raw);

                    raw.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                    List<HIS_SERE_SERV> sereServs = null;
                    // --- Bổ sung xử lý xóa số lưu trữ GPBL ---
                    try
                    {
                        sereServs = new HisSereServGet().GetByServiceReqId(raw.ID);
                        if (IsNotNullOrEmpty(sereServs))
                        {
                            foreach (var ss in sereServs)
                            {
                                var sereServExt = new HisSereServExtGet().GetBySereServId(ss.ID);
                                if (sereServExt != null)
                                {
                                    sereServExt.GPBL_STORE_CODE = null;
                                    if (!new HisSereServExtUpdate(param).Update(sereServExt, true))
                                    {
                                        throw new Exception("Cập nhật GPBL_STORE_CODE thất bại cho SERE_SERV_EXT ID: " + sereServExt.ID);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                        this.RollbackData();
                        param.HasException = true;
                        return false;
                    }

                    valid = valid && startusChecker.IsValidSrTypeCodeAndExeServiceModuleId(raw);
                    if (valid)
                    {
                        if (IsNotNullOrEmpty(sereServs))
                        {
                            List<HIS_SERE_SERV> sereServUpdates = new List<HIS_SERE_SERV>();
                            List<HIS_SERE_SERV> SereServbefores = new List<HIS_SERE_SERV>();
                            List<HIS_EKIP> ekipDeletes = new List<HIS_EKIP>();
                            foreach (var ss in sereServs)
                            {                                
                                if (ss.EKIP_ID.HasValue)
                                {
                                    HIS_EKIP ekip = new HisEkipGet().GetById(ss.EKIP_ID.Value);
                                    if (ekip != null)
                                    {
                                        ekipDeletes.Add(ekip);
                                    }
                                    List<HIS_EKIP_USER> ekUserDelertes = new HisEkipUserGet().GetByEkipId(ss.EKIP_ID.Value);
                                    if (IsNotNullOrEmpty(ekUserDelertes) && !this.hisEkipUserTruncate.TruncateList(ekUserDelertes))
                                    {
                                        throw new Exception("Xoa du lieu List<HIS_EKIP_USER> ekUserDelertes that bai");
                                    }

                                    HIS_SERE_SERV ssbefore = Mapper.Map<HIS_SERE_SERV>(ss);
                                    SereServbefores.Add(ssbefore);
                                    ss.EKIP_ID = null;
                                    sereServUpdates.Add(ss);
                                }
                            }
                            if (IsNotNullOrEmpty(sereServUpdates) && IsNotNullOrEmpty(SereServbefores))
                            {
                                if (!this.hisSereServUpdate.UpdateList(sereServUpdates, SereServbefores, false))
                                {
                                    throw new Exception("Cap nhat sere_serv that bai");
                                }
                            }
                            if (IsNotNullOrEmpty(ekipDeletes))
                            {
                                if (!this.hisEkipTruncate.TruncateList(ekipDeletes))
                                {
                                    throw new Exception("Xoa du lieu List<HIS_EKIP> ekipDeletes that bai");
                                }
                            }
                        }
                    }
                    raw.START_TIME = null;
                    raw.EXECUTE_USERNAME = null;
                    raw.EXECUTE_LOGINNAME = null;
                    raw.EXE_WORKING_SHIFT_ID = null;
                    raw.EXE_DESK_ID = null;

                    if (this.ProcessStartUnstart(raw, ref resultData))
                    {
                        result = true;
                        //Tao thread moi de gui du lieu tich hop
                        this.InitThreadSendAssign(resultData);

                        new EventLogGenerator(EventLog.Enum.HisServiceReq_HuyBatDau)
                            .TreatmentCode(raw.TDL_TREATMENT_CODE)
                            .ServiceReqCode(raw.SERVICE_REQ_CODE).Run();
                    }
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

        private bool ProcessStartUnstart(HIS_SERVICE_REQ raw, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            ///Neu la phieu chi dinh la xet nghiem thi ko can kiem tra ho so dieu tri van cho bat dau
            ///(do thuc te, BN se lam xet nghiem, va cho ket thuc ho so dieu tri luon, nhung ngay hom sau moi co ket qua)
            bool valid = true;

            bool verifyTreatment = HisServiceReqStatusCheck.IsNeedToVerifyTreatment(raw);

            if (verifyTreatment)
            {
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HIS_TREATMENT hisTreatment = null;
                valid = valid && treatmentChecker.IsUnLock(raw.TREATMENT_ID, ref hisTreatment);
                valid = valid && treatmentChecker.IsUnpause(hisTreatment);
                valid = valid && treatmentChecker.IsUnTemporaryLock(hisTreatment);
                valid = valid && treatmentChecker.IsUnLockHein(hisTreatment);
            }

            if (valid)
            {
                string sql = "UPDATE HIS_SERVICE_REQ SET START_TIME = :param1, SERVICE_REQ_STT_ID = :param2, EXECUTE_USERNAME = :param3, EXECUTE_LOGINNAME = :param4, EXE_WORKING_SHIFT_ID = :param5, EXE_DESK_ID = :param6, SAMPLE_TIME = :param7, EXECUTE_USER_TITLE = :param8, SECRETARY_LOGINNAME = :param9, SECRETARY_USERNAME = :param10 WHERE ID = :param11";
                if (!DAOWorker.SqlDAO.Execute(sql, raw.START_TIME, raw.SERVICE_REQ_STT_ID, raw.EXECUTE_USERNAME, raw.EXECUTE_LOGINNAME, raw.EXE_WORKING_SHIFT_ID, raw.EXE_DESK_ID, raw.SAMPLE_TIME, raw.EXECUTE_USER_TITLE, raw.SECRETARY_LOGINNAME, raw.SECRETARY_USERNAME, raw.ID))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                    throw new Exception("Cap nhat thong tin HisServiceReq that bai." + LogUtil.TraceData("raw", raw));
                }
                resultData = raw;
                result = true;
            }
            return result;
        }

        private bool IsNotFinished(HIS_SERVICE_REQ raw)
        {
            try
            {
                if (raw.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChiChoHuyBatDauKhiChuaKetThuc);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private void InitThreadSendNotification(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.SendNotification));
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(serviceReq);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotification(object data)
        {
            try
            {
                HIS_SERVICE_REQ serviceReq = (HIS_SERVICE_REQ)data;
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                filter.EXECUTE_ROOM_ID = serviceReq.EXECUTE_ROOM_ID;
                filter.INTRUCTION_DATE__EQUAL = serviceReq.INTRUCTION_DATE;
                var nextServiceReqs = new HisServiceReqGet().Get(filter);
                if (!IsNotNullOrEmpty(nextServiceReqs)) return;
                HIS_SERVICE_REQ serviceReqToNotify = nextServiceReqs.Where(o => o.NUM_ORDER >= ((serviceReq.NUM_ORDER ?? 0) + TheVietCFG.NUM_ORDER_BEFORE_NOTIFY_EXAM.Value)).OrderBy(o => o.NUM_ORDER).FirstOrDefault();
                if (serviceReqToNotify != null && !String.IsNullOrWhiteSpace(serviceReqToNotify.TDL_PATIENT_PHONE))
                {
                    string content = String.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_BacSyDaGoiDenSo_VuiLongCoMatTruocPhongKham_DeChuanBiVaoKham, param.LanguageCode), serviceReq.NUM_ORDER ?? 0, HisExecuteRoomCFG.DATA.First(t => t.ROOM_ID == serviceReq.EXECUTE_ROOM_ID && t.IS_EXAM == Constant.IS_TRUE).EXECUTE_ROOM_NAME);
                    string phoneNumber = serviceReqToNotify.TDL_PATIENT_PHONE;
                    var category = NmsNotificationSend.Category.VAO_KHAM;
                    bool result = new NmsNotificationSend(new CommonParam()).SendByIdentifierInfo(content, "", phoneNumber, category);
                    if (result)
                    {
                        Inventec.Common.Logging.LogSystem.Info(String.Format("Thanh cong gui thong bao den SDT:{0}.", phoneNumber));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void InitThreadSendNotificationPatientHPS(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.SendNotificationPatientHPS));
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(serviceReq);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotificationPatientHPS(object data)
        {
            try
            {
                HIS_SERVICE_REQ serviceReq = (HIS_SERVICE_REQ)data;

                if (serviceReq != null)
                {
                    //HIS_PATIENT patient = new HisPatientGet().GetById(serviceReq.TDL_PATIENT_ID);
                    //if (treatment == null || string.IsNullOrEmpty(treatment.PERSON_CODE)) return;

                    HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                    filter.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                    filter.EXECUTE_ROOM_ID = serviceReq.EXECUTE_ROOM_ID;
                    filter.INTRUCTION_DATE__EQUAL = serviceReq.INTRUCTION_DATE;
                    var nextServiceReqs = new HisServiceReqGet().Get(filter);
                    if (!IsNotNullOrEmpty(nextServiceReqs)) return;
                    HIS_SERVICE_REQ serviceReqToNotify = nextServiceReqs.Where(o => o.NUM_ORDER >= ((serviceReq.NUM_ORDER ?? 0) + HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_NUM_ORDER_BEFORE.Value)).OrderBy(o => o.NUM_ORDER).FirstOrDefault();
                    if (serviceReqToNotify != null)
                    {
                        V_HIS_TREATMENT treatment = new HisTreatmentGet().GetViewById(serviceReqToNotify.TREATMENT_ID);
                        if (treatment == null || string.IsNullOrEmpty(treatment.PERSON_CODE)) return;

                        string content = String.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_BacSyDaGoiDenSo_VuiLongCoMatTruocPhongKham_DeChuanBiVaoKham, param.LanguageCode), serviceReq.NUM_ORDER ?? 0, HisExecuteRoomCFG.DATA.First(t => t.ROOM_ID == serviceReq.EXECUTE_ROOM_ID && t.IS_EXAM == Constant.IS_TRUE).EXECUTE_ROOM_NAME);

                        List<string> personCode = new List<string>();
                        personCode.Add(treatment.PERSON_CODE);

                        var category = HpsNotificationSend.Category.VAO_KHAM;
                        bool result = new HpsNotificationSend(new CommonParam()).Send(content, treatment != null ? treatment.TREATMENT_CODE : null, personCode, category);
                        if (result)
                        {
                            Inventec.Common.Logging.LogSystem.Info(String.Format("Thanh cong gui thong bao den person:{0}.", personCode));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }


        private void InitThreadSendAssign(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.SendAssign));
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(serviceReq);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendAssign(object data)
        {
            try
            {
                HIS_SERVICE_REQ serviceReq = (HIS_SERVICE_REQ)data;
                new HisServiceReqSendAssignProcesser().Run(serviceReq);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void IntegrateThreadInit(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                Thread threadXml = new Thread(new ParameterizedThreadStart(this.ProcessCreateXml));
                threadXml.Priority = ThreadPriority.Lowest;
                threadXml.Start(serviceReq);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh gui thong tin service_req sang HMS", ex);
            }
        }

        private void ProcessCreateXml(object data)
        {
            try
            {
                HIS_SERVICE_REQ serviceReq = (HIS_SERVICE_REQ)data;
                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(sereServs))
                {
                    HIS_TREATMENT treatment = new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
                    if (treatment != null)
                    {
                        HIS_PATIENT_TYPE_ALTER pta = new HisPatientTypeAlterGet().GetLastByTreatmentId(treatment.ID);
                        HIS_BRANCH branch = new HisBranchGet().GetById(treatment.BRANCH_ID);

                        HisTreatmentAutoExportXmlProcessor xmlCheckInProcessor = new HisTreatmentAutoExportXmlProcessor();
                        xmlCheckInProcessor.Run(treatment, branch, pta, serviceReq);

                        //Dong bo ban tin trang thai KCB len Trung tam dieu hanh y te (QD 3176) — xem chu thich
                        //o HisServiceReqAssignServiceCreate.ProcessCreateXml. Ho so da sinh ban tin o buoc tiep don
                        //thi LastCheckInBytes = null va processor tu dung lai de gui (khong sinh trung ban tin).
                        new MOS.MANAGER.HisTreatment.Hoc3176.Hoc3176SyncProcessor().SyncCheckIn(
                            treatment, branch, pta, serviceReq, xmlCheckInProcessor.LastCheckInBytes);

                        //Dong bo trang thai "dang kham" len CSDL 4750, chi ap dung y lenh kham
                        if (serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                        {
                            new MOS.MANAGER.HisTreatment.Csdl4750.Csdl4750SyncProcessor().SyncExam(treatment);

                            //Dong bo bat dau kham len Cong tiep nhan KDLYT Vinh Long (2 cong doc lap, loi cong nay khong anh huong cong kia)
                            new MOS.MANAGER.HisTreatment.VlgKdlyt.VlgKdlytSyncProcessor().SyncExam(treatment);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Tien trinh nen xuat XML/dong bo bat dau kham loi", ex);
            }
        }

        public void RollbackData()
        {
            if (this.before != null)
            {
                if (!DAOWorker.HisServiceReqDAO.Update(this.before))
                {
                    LogSystem.Warn("Bat dau y lenh that bai. Rollback that bai");
                }
            }
            this.hisServiceReqUpdateStartProcessorEkip.RollbackData();
        }
    }
}
