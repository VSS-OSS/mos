using Inventec.Common.Logging;
using Inventec.Common.WebApiClient;
using Inventec.Core;
using LIS.SDO;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartment;
using MOS.MANAGER.HisKskContract;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor;
using MOS.MANAGER.HisTestIndex;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Token.ResourceSystem;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisServiceReq.Test.LisSenderV1
{
    class LisUtil : BusinessBase
    {
        public const long LIS_STT_ID__SUCCESS = (long)1;
        public const long LIS_STT_ID__UPDATE = (long)2;
        public const long LIS_STT_ID__UPDATE_FAILED = (long)3;

        private static readonly IntegrationPartner PARTNER = LisIntegrationErrorHelper.LisInventec;
        private const string API_CREATE = "/api/LisSample/CreateByServiceReqSDO";
        private const string API_DELETE = "/api/LisSample/DeleteByServiceReqCode";
        private const string HEADLINE_CREATE = "Gửi chỉ định xét nghiệm sang LIS thất bại";
        private const string HEADLINE_UPDATE = "Cập nhật chỉ định xét nghiệm sang LIS không thành công";
        private const string HEADLINE_DELETE = "Gửi hủy chỉ định xét nghiệm sang LIS thất bại";

        /// <summary>vCong 62522: đã đưa thông báo lỗi đã phân loại vào param trong lần gửi hiện tại (tránh báo trùng ở catch ngoài)</summary>
        private bool errorReported = false;

        internal LisUtil()
            : base()
        {

        }

        internal LisUtil(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        public bool SendOrderToLis(long serviceReqId, List<HIS_SERE_SERV> hisSereServs, ref List<string> sqls)
        {
            bool result = false;
            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LIS)
                {
                    HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(serviceReqId);
                    if (serviceReq == null || serviceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Khong co thong tin HIS_SERVICE_REQ thuoc loai XN tuong ung voi service_req_id:" + serviceReqId);
                    }

                    if (!IsNotNullOrEmpty(hisSereServs))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.LoiDuLieu);
                        throw new Exception("Khong co thong tin HIS_SERE_SERV tuong ung voi service_req_id:" + serviceReqId);
                    }

                    HIS_TREATMENT treatment = new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
                    HIS_KSK_CONTRACT contract = null;
                    if (treatment.TDL_KSK_CONTRACT_ID.HasValue)
                    {
                        contract = new HisKskContractGet().GetById(treatment.TDL_KSK_CONTRACT_ID.Value);
                    }

                    result = (new LisUtil(param)).SendOrderToLis(serviceReq, hisSereServs, contract, ref sqls);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Gui y/c xet nghiem sang he thong LIS cua Lis that bai. ", ex);
            }
            return result;
        }

        public bool SendOrderToLis(HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> hisSereServs, HIS_KSK_CONTRACT contract, ref List<string> sqls)
        {
            bool result = false;
            this.errorReported = false;
            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LIS)
                {
                    V_HIS_EXECUTE_ROOM hisExecuteRoom = HisExecuteRoomCFG.DATA
                        .Where(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID)
                        .FirstOrDefault();

                    V_HIS_ROOM hisRequestRoom = HisRoomCFG.DATA
                        .Where(o => o.ID == serviceReq.REQUEST_ROOM_ID).FirstOrDefault();

                    string lisAddress = null;

                    if (IsNotNullOrEmpty(LisCFG.LIS_ADDRESSES))
                    {
                        lisAddress = LisCFG.LIS_ADDRESSES
                            .Where(o => o.RoomCode == hisExecuteRoom.EXECUTE_ROOM_CODE)
                            .Select(o => o.Url).FirstOrDefault();
                    }

                    if (string.IsNullOrWhiteSpace(lisAddress))
                    {
                        this.SetMissingAddressError(hisExecuteRoom, serviceReq.EXECUTE_ROOM_ID);
                        throw new Exception("Chua cau hinh dia chi url he thong lis tuong ung voi phong XN: " + hisExecuteRoom.EXECUTE_ROOM_NAME + " - " + hisExecuteRoom.EXECUTE_ROOM_CODE);
                    }

                    V_HIS_SAMPLE_ROOM hisSampleRoom = HisSampleRoomCFG.DATA
                        .Where(o => o.ID == serviceReq.SAMPLE_ROOM_ID)
                        .FirstOrDefault();

                    HIS_TREATMENT hisTreatment = new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
                    HIS_PATIENT_TYPE hisPatientType = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.TDL_PATIENT_TYPE_ID);

                    List<ServiceReqSDO> sdos = new List<ServiceReqSDO>();
                    List<ServiceSDO> services = new List<ServiceSDO>();
                    string parentServiceCode = "";
                    foreach (HIS_SERE_SERV s in hisSereServs)
                    {
                        ServiceSDO service = new ServiceSDO();
                        V_HIS_SERVICE hs = HisServiceCFG.DATA_VIEW.Where(o => o.ID == s.SERVICE_ID).FirstOrDefault();
                        if (hs != null)
                        {
                            service.ServiceCode = hs.SERVICE_CODE;
                            service.ServiceName = hs.SERVICE_NAME;
                            if (hs.PARENT_ID.HasValue && String.IsNullOrWhiteSpace(parentServiceCode))
                            {
                                V_HIS_SERVICE pa = HisServiceCFG.DATA_VIEW.Where(o => o.ID == hs.PARENT_ID.Value).FirstOrDefault();
                                if (pa != null)
                                {
                                    parentServiceCode = pa.SERVICE_CODE;
                                }
                            }
                        }
                        service.ServiceNumOrder = s.ID;
                        service.TestIndexs = HisTestIndexCFG.DATA_VIEW
                        .Where(o => s.SERVICE_ID == o.TEST_SERVICE_TYPE_ID && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                        .Select(o => new TestIndexSDO
                        {
                            TestIndexCode = o.TEST_INDEX_CODE,
                            TestIndexName = o.TEST_INDEX_NAME,
                            TestIndexUnit = o.TEST_INDEX_UNIT_SYMBOL
                        }).ToList();
                        services.Add(service);
                    }

                    ServiceReqSDO sdo = new ServiceReqSDO();
                    sdo.FirstName = serviceReq.TDL_PATIENT_FIRST_NAME;
                    sdo.LastName = serviceReq.TDL_PATIENT_LAST_NAME;
                    sdo.PatientCode = serviceReq.TDL_PATIENT_CODE;
                    sdo.NumOrder = serviceReq.NUM_ORDER;
                    sdo.InstructionTime = serviceReq.INTRUCTION_TIME;
                    sdo.Dob = serviceReq.TDL_PATIENT_DOB;
                    sdo.GenderCode = this.GetGenderCode(serviceReq.TDL_PATIENT_GENDER_ID);
                    if (hisSampleRoom != null)
                    {
                        sdo.SampleRoomCode = hisSampleRoom.SAMPLE_ROOM_CODE;
                        sdo.SampleRoomName = hisSampleRoom.SAMPLE_ROOM_NAME;
                    }
                    if (hisExecuteRoom != null)
                    {
                        sdo.ExecuteRoomCode = hisExecuteRoom.EXECUTE_ROOM_CODE;
                        sdo.ExecuteRoomName = hisExecuteRoom.EXECUTE_ROOM_NAME;
                        sdo.ExecuteMediOrgCode = hisExecuteRoom.HEIN_MEDI_ORG_CODE;
                    }
                    if (hisRequestRoom != null)
                    {
                        sdo.RequestRoomCode = hisRequestRoom.ROOM_CODE;
                        sdo.RequestRoomName = hisRequestRoom.ROOM_NAME;
                        sdo.RequestDepartmentCode = hisRequestRoom.DEPARTMENT_CODE;
                        sdo.RequestDepartmentName = hisRequestRoom.DEPARTMENT_NAME;
                    }
                    sdo.RequestLoginname = serviceReq.REQUEST_LOGINNAME;
                    sdo.RequestUsername = serviceReq.REQUEST_USERNAME;
                    sdo.ServiceReqCode = serviceReq.SERVICE_REQ_CODE;
                    sdo.TreatmentCode = serviceReq.TDL_TREATMENT_CODE;
                    sdo.CallSampleOrder = serviceReq.CALL_SAMPLE_ORDER;
                    if (serviceReq.IS_SEND_BARCODE_TO_LIS == Constant.IS_TRUE)
                    {
                        sdo.Barcode = serviceReq.BARCODE;
                    }
                    sdo.Services = services;
                    sdo.IsAntibioticResistance = serviceReq.IS_ANTIBIOTIC_RESISTANCE == Constant.IS_TRUE;
                    if (contract != null && hisSereServs.Any(a => a.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__KSK))
                    {
                        sdo.KskContractCode = contract.KSK_CONTRACT_CODE;
                    }
                    sdo.ParentServiceCode = parentServiceCode;
                    sdo.HeinCardFromTime = IsNotNull(hisTreatment) ? hisTreatment.TDL_HEIN_CARD_FROM_TIME : null;
                    sdo.HeinCardToTime = IsNotNull(hisTreatment) ? hisTreatment.TDL_HEIN_CARD_TO_TIME : null;
                    sdo.PatientTypeName = IsNotNull(hisPatientType) ? hisPatientType.PATIENT_TYPE_NAME : "";
                    sdo.HeinMediOrgCode = serviceReq.TDL_HEIN_MEDI_ORG_CODE;
                    sdo.HeinMediOrgName = serviceReq.TDL_HEIN_MEDI_ORG_NAME;
                    sdo.HasNoDobDate = serviceReq.TDL_PATIENT_IS_HAS_NOT_DAY_DOB == Constant.IS_TRUE;
                    sdo.CommuneCode = serviceReq.TDL_PATIENT_COMMUNE_CODE;
                    sdo.CommuneName = serviceReq.TDL_PATIENT_COMMUNE_NAME;
                    sdo.DistrictCode = serviceReq.TDL_PATIENT_DISTRICT_CODE;
                    sdo.DistrictName = serviceReq.TDL_PATIENT_DISTRICT_NAME;
                    sdo.ProvinceCode = serviceReq.TDL_PATIENT_PROVINCE_CODE;
                    sdo.ProvinceName = serviceReq.TDL_PATIENT_PROVINCE_NAME;
                    sdo.NationalCode = serviceReq.TDL_PATIENT_NATIONAL_CODE;
                    sdo.NationalName = serviceReq.TDL_PATIENT_NATIONAL_NAME;
                    sdo.Address = serviceReq.TDL_PATIENT_ADDRESS;
                    sdo.PhoneNumber = serviceReq.TDL_PATIENT_PHONE;
                    sdo.CareerName = serviceReq.TDL_PATIENT_CAREER_NAME;
                    sdo.WorkPlace = serviceReq.TDL_PATIENT_WORK_PLACE_NAME;
                    sdo.HeinCardNumber = serviceReq.TDL_HEIN_CARD_NUMBER;
                    sdo.CccdNumber = serviceReq.TDL_PATIENT_CCCD_NUMBER;
                    sdo.CccdPlace = serviceReq.TDL_PATIENT_CCCD_PLACE;
                    sdo.CccdDate = serviceReq.TDL_PATIENT_CCCD_DATE;
                    sdo.CmndNumber = serviceReq.TDL_PATIENT_CMND_NUMBER;
                    sdo.CmndPlace = serviceReq.TDL_PATIENT_CMND_PLACE;
                    sdo.CmndDate = serviceReq.TDL_PATIENT_CMND_DATE;
                    if (serviceReq.IS_EMERGENCY == Constant.IS_TRUE)
                    {
                        sdo.IsEmergency = true;
                    }
                    else
                    {
                        sdo.IsEmergency = false;
                    }
                    sdo.TreatmentTypeId = IsNotNull(hisTreatment) ? hisTreatment.TDL_TREATMENT_TYPE_ID : null;

                    sdos.Add(sdo);
                    string tokenCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetTokenCode();
                    ApiConsumer serviceConsumer = new ApiConsumer(lisAddress, tokenCode, MOS.UTILITY.Constant.APPLICATION_CODE);

                    var ro = this.PostToLis(serviceConsumer, lisAddress, API_CREATE, sdos, HEADLINE_CREATE);
                    string sqlUpdate = "";

                    if (ro != null && ro.Param != null)
                    {
                        if (ro.Param.BugCodes != null)
                        {
                            param.BugCodes.AddRange(ro.Param.BugCodes);
                        }
                        //vCong 62522: LIS bao loi thi noi dung loi duoc gan nguon ben duoi (khong dua nguyen van tron)
                        if (ro.Param.Messages != null && ro.Success)
                        {
                            param.Messages.AddRange(ro.Param.Messages);
                        }
                    }

                    if (ro == null)
                    {
                        //vCong 62522: truoc day ro null gay NullReference roi bi catch nuot (van tra ve false)
                        IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.NoResponse(PARTNER, HEADLINE_CREATE));
                        this.errorReported = true;
                        throw new Exception("Gui y/c xet nghiem sang he thong LIS cua Lis that bai. LIS khong tra ve du lieu");
                    }

                    if (!ro.Success)
                    {
                        if (ro.Param != null && ro.Param.BugCodes != null && ro.Param.BugCodes.Contains("LIS015"))
                        {
                            sqlUpdate = String.Format("UPDATE HIS_SERVICE_REQ SET LIS_STT_ID = {0} WHERE ID = {1}", LIS_STT_ID__UPDATE_FAILED, serviceReq.ID);
                            LogSystem.Warn("Cap nhat y/c xet nghiem sang he thong LIS that bai: " + LogUtil.TraceData("ro", ro));
                            IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.FromApiResult(ro, PARTNER, HEADLINE_UPDATE));
                        }
                        else
                        {
                            IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.FromApiResult(ro, PARTNER, HEADLINE_CREATE));
                            this.errorReported = true;
                            throw new Exception("Gui y/c xet nghiem sang he thong LIS cua Lis that bai. Ket qua: " + LogUtil.TraceData("ro", ro));
                        }
                    }
                    else
                    {
                        if (serviceReq.LIS_STT_ID.HasValue && serviceReq.LIS_STT_ID.Value == LIS_STT_ID__UPDATE)
                        {
                            sqlUpdate = String.Format("UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, LIS_STT_ID = {0} WHERE ID = {1}", LIS_STT_ID__SUCCESS, serviceReq.ID);
                        }
                        else
                        {
                            sqlUpdate = String.Format("UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, LIS_STT_ID = {0} WHERE ID = {1} AND (LIS_STT_ID IS NULL OR LIS_STT_ID <> {2})", LIS_STT_ID__SUCCESS, serviceReq.ID, LIS_STT_ID__UPDATE);
                        }
                    }
                    if (!String.IsNullOrEmpty(sqlUpdate))
                    {
                        sqls.Add(sqlUpdate);
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: loi khi dung du lieu gui LIS (truoc khi goi) truoc day khong bao gi
                    IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_CREATE));
                }
            }
            return result;
        }

        public bool SendDeleteOrderToLis(long serviceReqId)
        {
            bool result = false;
            this.errorReported = false;
            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LIS)
                {
                    HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(serviceReqId);

                    if (serviceReq == null || serviceReq.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Khong co thong tin HIS_SERVICE_REQ thuoc loai XN tuong ung voi service_req_id:" + serviceReqId);
                    }

                    V_HIS_EXECUTE_ROOM hisExecuteRoom = HisExecuteRoomCFG.DATA
                        .Where(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID)
                        .FirstOrDefault();

                    string lisAddress = null;

                    if (IsNotNullOrEmpty(LisCFG.LIS_ADDRESSES))
                    {
                        lisAddress = LisCFG.LIS_ADDRESSES
                            .Where(o => o.RoomCode == hisExecuteRoom.EXECUTE_ROOM_CODE)
                            .Select(o => o.Url).FirstOrDefault();
                    }

                    if (string.IsNullOrWhiteSpace(lisAddress))
                    {
                        this.SetMissingAddressError(hisExecuteRoom, serviceReq.EXECUTE_ROOM_ID);
                        throw new Exception("Chua cau hinh dia chi url he thong lis tuong ung voi phong XN: " + hisExecuteRoom.EXECUTE_ROOM_NAME + " - " + hisExecuteRoom.EXECUTE_ROOM_CODE);
                    }

                    string tokenCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetTokenCode();
                    ApiConsumer serviceConsumer = new ApiConsumer(lisAddress, tokenCode, MOS.UTILITY.Constant.APPLICATION_CODE);

                    var ro = this.PostToLis(serviceConsumer, lisAddress, API_DELETE, serviceReq.SERVICE_REQ_CODE, HEADLINE_DELETE);
                    if (ro == null)
                    {
                        //vCong 62522: truoc day ro null gay NullReference roi bi catch nuot (van tra ve false)
                        IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.NoResponse(PARTNER, HEADLINE_DELETE));
                        this.errorReported = true;
                        return false;
                    }
                    if (!ro.Success)
                    {
                        LogSystem.Error(string.Format("Gui huy y/c xet nghiem (ma: {0}) sang he thong LIS cua Lis that bai. Ket qua: {1} ", serviceReq.SERVICE_REQ_CODE, LogUtil.TraceData("ro", ro)));
                        if (ro.Param != null && ro.Param.BugCodes != null && ro.Param.BugCodes.Contains("LIS001"))
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_YeuCauXetNghiemDaDuocLayMauHoacDaCoKetQua);
                        }
                        else
                        {
                            //vCong 62522: LIS tu choi huy vi ly do khac -> bao nguyen van loi phia LIS
                            IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.FromApiResult(ro, PARTNER, HEADLINE_DELETE));
                        }
                    }
                    result = ro.Success;
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            return result;
        }

        public bool SendDeleteOrderToLis(HIS_SERVICE_REQ serviceReq, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            errorReported = false;
            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                {
                    V_HIS_EXECUTE_ROOM hisExecuteRoom = HisExecuteRoomCFG.DATA.Where((V_HIS_EXECUTE_ROOM o) => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID).FirstOrDefault();
                    string text = null;
                    if (IsNotNullOrEmpty(LisCFG.LIS_ADDRESSES))
                    {
                        text = (from o in LisCFG.LIS_ADDRESSES
                            where o.RoomCode == hisExecuteRoom.EXECUTE_ROOM_CODE
                            select o.Url).FirstOrDefault();
                    }
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        SetMissingAddressError(hisExecuteRoom, serviceReq.EXECUTE_ROOM_ID);
                        throw new Exception("Chua cau hinh dia chi url he thong lis tuong ung voi phong XN: " + hisExecuteRoom.EXECUTE_ROOM_NAME + " - " + hisExecuteRoom.EXECUTE_ROOM_CODE);
                    }
                    string tokenCode = ResourceTokenManager.GetTokenCode();
                    ApiConsumer serviceConsumer = new ApiConsumer(text, tokenCode, "MOS");
                    ApiResultObject<bool> apiResultObject = PostToLis(serviceConsumer, text, "/api/LisSample/DeleteByServiceReqCode", serviceReq.SERVICE_REQ_CODE, "Gửi hủy chỉ định xét nghiệm sang LIS thất bại");
                    if (apiResultObject == null)
                    {
                        IntegrationErrorUtil.Add(base.param, LisIntegrationErrorHelper.NoResponse(PARTNER, "Gửi hủy chỉ định xét nghiệm sang LIS thất bại"));
                        errorReported = true;
                        return false;
                    }
                    string text2 = "";
                    if (!apiResultObject.Success)
                    {
                        text2 = "UPDATE HIS_SERVICE_REQ SET LIS_STT_ID = " + 3L + " WHERE ID = :" + SqlBind.AddP(sqlParams, serviceReq.ID);
                        LogSystem.Error(string.Format("Gui huy y/c xet nghiem (ma: {0}) sang he thong LIS cua Lis that bai. Ket qua: {1} ", serviceReq.SERVICE_REQ_CODE, LogUtil.TraceData("ro", apiResultObject)));
                        IntegrationErrorUtil.Add(base.param, LisIntegrationErrorHelper.FromApiResult(apiResultObject, PARTNER, "Gửi hủy chỉ định xét nghiệm sang LIS thất bại"));
                    }
                    else
                    {
                        text2 = "UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, LIS_STT_ID = " + 1L + " WHERE ID = :" + SqlBind.AddP(sqlParams, serviceReq.ID);
                    }
                    result = true;
                    if (!string.IsNullOrWhiteSpace(text2))
                    {
                        sqls.Add(text2);
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            return result;
        }

        private string GetGenderCode(long? genderId)
        {
            if (genderId.HasValue && genderId.Value > 0)
            {
                return HisGenderCFG.DATA.FirstOrDefault(o => o.ID == genderId.Value).GENDER_CODE;
            }
            return null;
        }

        /// <summary>vCong 62522: noi ro phong nao chua khai bao dia chi LIS va khoa cau hinh</summary>
        private void SetMissingAddressError(V_HIS_EXECUTE_ROOM hisExecuteRoom, long executeRoomId)
        {
            try
            {
                IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChuaCauHinhDiaChiKetNoiLis, PARTNER,
                    string.Format("Phòng xét nghiệm {0} chưa được khai báo địa chỉ máy chủ LIS trong cấu hình hệ thống MOS.LIS.ADDRESS",
                        hisExecuteRoom != null ? hisExecuteRoom.EXECUTE_ROOM_NAME + " (mã " + hisExecuteRoom.EXECUTE_ROOM_CODE + ")" : "(ID " + executeRoomId + ")"));
                this.errorReported = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// vCong 62522: goi API cua LIS; loi khi goi (mat ket noi, timeout, HTTP loi, du lieu tra ve sai dinh dang)
        /// duoc dua vao param kem nguon loi roi nem lai nguyen exception (giu nguyen luong xu ly cu)
        /// </summary>
        private Inventec.Core.ApiResultObject<bool> PostToLis(ApiConsumer serviceConsumer, string lisAddress, string api, object data, string headline)
        {
            try
            {
                return serviceConsumer.Post<Inventec.Core.ApiResultObject<bool>>(api, null, data);
            }
            catch (Exception ex)
            {
                IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.FromCallException(ex, PARTNER, LisIntegrationErrorHelper.JoinUrl(lisAddress, api), headline));
                this.errorReported = true;
                throw;
            }
        }
        public bool SendOrderToLis(long serviceReqId, List<HIS_SERE_SERV> hisSereServs, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                {
                    HIS_SERVICE_REQ byId = new HisServiceReqGet().GetById(serviceReqId);
                    if (byId == null || byId.SERVICE_REQ_TYPE_ID != 2)
                    {
                        BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Khong co thong tin HIS_SERVICE_REQ thuoc loai XN tuong ung voi service_req_id:" + serviceReqId);
                    }
                    if (!IsNotNullOrEmpty(hisSereServs))
                    {
                        BugUtil.SetBugCode(base.param, Bug.Enum.LoiDuLieu);
                        throw new Exception("Khong co thong tin HIS_SERE_SERV tuong ung voi service_req_id:" + serviceReqId);
                    }
                    HIS_TREATMENT byId2 = new HisTreatmentGet().GetById(byId.TREATMENT_ID);
                    HIS_KSK_CONTRACT contract = null;
                    if (byId2.TDL_KSK_CONTRACT_ID.HasValue)
                    {
                        contract = new HisKskContractGet().GetById(byId2.TDL_KSK_CONTRACT_ID.Value);
                    }
                    result = new LisUtil(base.param).SendOrderToLis(byId, hisSereServs, contract, ref sqls, ref sqlParams);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Gui y/c xet nghiem sang he thong LIS cua Lis that bai. ", ex);
            }
            return result;
        }

        public bool SendOrderToLis(HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> hisSereServs, HIS_KSK_CONTRACT contract, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            errorReported = false;
            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                {
                    V_HIS_EXECUTE_ROOM hisExecuteRoom = HisExecuteRoomCFG.DATA.Where((V_HIS_EXECUTE_ROOM o) => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID).FirstOrDefault();
                    V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.Where((V_HIS_ROOM o) => o.ID == serviceReq.REQUEST_ROOM_ID).FirstOrDefault();
                    string text = null;
                    if (IsNotNullOrEmpty(LisCFG.LIS_ADDRESSES))
                    {
                        text = (from o in LisCFG.LIS_ADDRESSES
                            where o.RoomCode == hisExecuteRoom.EXECUTE_ROOM_CODE
                            select o.Url).FirstOrDefault();
                    }
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        SetMissingAddressError(hisExecuteRoom, serviceReq.EXECUTE_ROOM_ID);
                        throw new Exception("Chua cau hinh dia chi url he thong lis tuong ung voi phong XN: " + hisExecuteRoom.EXECUTE_ROOM_NAME + " - " + hisExecuteRoom.EXECUTE_ROOM_CODE);
                    }
                    V_HIS_SAMPLE_ROOM v_HIS_SAMPLE_ROOM = HisSampleRoomCFG.DATA.Where((V_HIS_SAMPLE_ROOM o) => o.ID == serviceReq.SAMPLE_ROOM_ID).FirstOrDefault();
                    HIS_TREATMENT byId = new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
                    HIS_PATIENT_TYPE hIS_PATIENT_TYPE = HisPatientTypeCFG.DATA.FirstOrDefault((HIS_PATIENT_TYPE o) => o.ID == serviceReq.TDL_PATIENT_TYPE_ID);
                    List<ServiceReqSDO> list = new List<ServiceReqSDO>();
                    List<ServiceSDO> list2 = new List<ServiceSDO>();
                    string text2 = "";
                    foreach (HIS_SERE_SERV s in hisSereServs)
                    {
                        ServiceSDO serviceSDO = new ServiceSDO();
                        V_HIS_SERVICE hs = HisServiceCFG.DATA_VIEW.Where((V_HIS_SERVICE o) => o.ID == s.SERVICE_ID).FirstOrDefault();
                        if (hs != null)
                        {
                            serviceSDO.ServiceCode = hs.SERVICE_CODE;
                            serviceSDO.ServiceName = hs.SERVICE_NAME;
                            if (hs.PARENT_ID.HasValue && string.IsNullOrWhiteSpace(text2))
                            {
                                V_HIS_SERVICE v_HIS_SERVICE = HisServiceCFG.DATA_VIEW.Where((V_HIS_SERVICE o) => o.ID == hs.PARENT_ID.Value).FirstOrDefault();
                                if (v_HIS_SERVICE != null)
                                {
                                    text2 = v_HIS_SERVICE.SERVICE_CODE;
                                }
                            }
                        }
                        serviceSDO.ServiceNumOrder = s.ID;
                        serviceSDO.TestIndexs = (from o in HisTestIndexCFG.DATA_VIEW
                            where s.SERVICE_ID == o.TEST_SERVICE_TYPE_ID && o.IS_ACTIVE == 1
                            select new TestIndexSDO
                            {
                                TestIndexCode = o.TEST_INDEX_CODE,
                                TestIndexName = o.TEST_INDEX_NAME,
                                TestIndexUnit = o.TEST_INDEX_UNIT_SYMBOL
                            }).ToList();
                        list2.Add(serviceSDO);
                    }
                    ServiceReqSDO serviceReqSDO = new ServiceReqSDO();
                    serviceReqSDO.FirstName = serviceReq.TDL_PATIENT_FIRST_NAME;
                    serviceReqSDO.LastName = serviceReq.TDL_PATIENT_LAST_NAME;
                    serviceReqSDO.PatientCode = serviceReq.TDL_PATIENT_CODE;
                    serviceReqSDO.NumOrder = serviceReq.NUM_ORDER;
                    serviceReqSDO.InstructionTime = serviceReq.INTRUCTION_TIME;
                    serviceReqSDO.Dob = serviceReq.TDL_PATIENT_DOB;
                    serviceReqSDO.GenderCode = GetGenderCode(serviceReq.TDL_PATIENT_GENDER_ID);
                    if (v_HIS_SAMPLE_ROOM != null)
                    {
                        serviceReqSDO.SampleRoomCode = v_HIS_SAMPLE_ROOM.SAMPLE_ROOM_CODE;
                        serviceReqSDO.SampleRoomName = v_HIS_SAMPLE_ROOM.SAMPLE_ROOM_NAME;
                    }
                    if (hisExecuteRoom != null)
                    {
                        serviceReqSDO.ExecuteRoomCode = hisExecuteRoom.EXECUTE_ROOM_CODE;
                        serviceReqSDO.ExecuteRoomName = hisExecuteRoom.EXECUTE_ROOM_NAME;
                        serviceReqSDO.ExecuteMediOrgCode = hisExecuteRoom.HEIN_MEDI_ORG_CODE;
                    }
                    if (v_HIS_ROOM != null)
                    {
                        serviceReqSDO.RequestRoomCode = v_HIS_ROOM.ROOM_CODE;
                        serviceReqSDO.RequestRoomName = v_HIS_ROOM.ROOM_NAME;
                        serviceReqSDO.RequestDepartmentCode = v_HIS_ROOM.DEPARTMENT_CODE;
                        serviceReqSDO.RequestDepartmentName = v_HIS_ROOM.DEPARTMENT_NAME;
                    }
                    serviceReqSDO.RequestLoginname = serviceReq.REQUEST_LOGINNAME;
                    serviceReqSDO.RequestUsername = serviceReq.REQUEST_USERNAME;
                    serviceReqSDO.ServiceReqCode = serviceReq.SERVICE_REQ_CODE;
                    serviceReqSDO.TreatmentCode = serviceReq.TDL_TREATMENT_CODE;
                    serviceReqSDO.CallSampleOrder = serviceReq.CALL_SAMPLE_ORDER;
                    if (serviceReq.IS_SEND_BARCODE_TO_LIS == 1)
                    {
                        serviceReqSDO.Barcode = serviceReq.BARCODE;
                    }
                    serviceReqSDO.Services = list2;
                    serviceReqSDO.IsAntibioticResistance = serviceReq.IS_ANTIBIOTIC_RESISTANCE == 1;
                    if (contract != null && hisSereServs.Any((HIS_SERE_SERV a) => a.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__KSK))
                    {
                        serviceReqSDO.KskContractCode = contract.KSK_CONTRACT_CODE;
                    }
                    serviceReqSDO.ParentServiceCode = text2;
                    serviceReqSDO.HeinCardFromTime = (IsNotNull(byId) ? byId.TDL_HEIN_CARD_FROM_TIME : ((long?)null));
                    serviceReqSDO.HeinCardToTime = (IsNotNull(byId) ? byId.TDL_HEIN_CARD_TO_TIME : ((long?)null));
                    serviceReqSDO.PatientTypeName = (IsNotNull(hIS_PATIENT_TYPE) ? hIS_PATIENT_TYPE.PATIENT_TYPE_NAME : "");
                    serviceReqSDO.HeinMediOrgCode = serviceReq.TDL_HEIN_MEDI_ORG_CODE;
                    serviceReqSDO.HeinMediOrgName = serviceReq.TDL_HEIN_MEDI_ORG_NAME;
                    serviceReqSDO.HasNoDobDate = serviceReq.TDL_PATIENT_IS_HAS_NOT_DAY_DOB == 1;
                    serviceReqSDO.CommuneCode = serviceReq.TDL_PATIENT_COMMUNE_CODE;
                    serviceReqSDO.CommuneName = serviceReq.TDL_PATIENT_COMMUNE_NAME;
                    serviceReqSDO.DistrictCode = serviceReq.TDL_PATIENT_DISTRICT_CODE;
                    serviceReqSDO.DistrictName = serviceReq.TDL_PATIENT_DISTRICT_NAME;
                    serviceReqSDO.ProvinceCode = serviceReq.TDL_PATIENT_PROVINCE_CODE;
                    serviceReqSDO.ProvinceName = serviceReq.TDL_PATIENT_PROVINCE_NAME;
                    serviceReqSDO.NationalCode = serviceReq.TDL_PATIENT_NATIONAL_CODE;
                    serviceReqSDO.NationalName = serviceReq.TDL_PATIENT_NATIONAL_NAME;
                    serviceReqSDO.Address = serviceReq.TDL_PATIENT_ADDRESS;
                    serviceReqSDO.PhoneNumber = serviceReq.TDL_PATIENT_PHONE;
                    serviceReqSDO.CareerName = serviceReq.TDL_PATIENT_CAREER_NAME;
                    serviceReqSDO.WorkPlace = serviceReq.TDL_PATIENT_WORK_PLACE_NAME;
                    serviceReqSDO.HeinCardNumber = serviceReq.TDL_HEIN_CARD_NUMBER;
                    serviceReqSDO.CccdNumber = serviceReq.TDL_PATIENT_CCCD_NUMBER;
                    serviceReqSDO.CccdPlace = serviceReq.TDL_PATIENT_CCCD_PLACE;
                    serviceReqSDO.CccdDate = serviceReq.TDL_PATIENT_CCCD_DATE;
                    serviceReqSDO.CmndNumber = serviceReq.TDL_PATIENT_CMND_NUMBER;
                    serviceReqSDO.CmndPlace = serviceReq.TDL_PATIENT_CMND_PLACE;
                    serviceReqSDO.CmndDate = serviceReq.TDL_PATIENT_CMND_DATE;
                    if (serviceReq.IS_EMERGENCY == 1)
                    {
                        serviceReqSDO.IsEmergency = true;
                    }
                    else
                    {
                        serviceReqSDO.IsEmergency = false;
                    }
                    serviceReqSDO.TreatmentTypeId = (IsNotNull(byId) ? byId.TDL_TREATMENT_TYPE_ID : ((long?)null));
                    list.Add(serviceReqSDO);
                    string tokenCode = ResourceTokenManager.GetTokenCode();
                    ApiConsumer serviceConsumer = new ApiConsumer(text, tokenCode, "MOS");
                    ApiResultObject<bool> apiResultObject = PostToLis(serviceConsumer, text, "/api/LisSample/CreateByServiceReqSDO", list, "Gửi chỉ định xét nghiệm sang LIS thất bại");
                    string text3 = "";
                    if (apiResultObject != null && apiResultObject.Param != null)
                    {
                        if (apiResultObject.Param.BugCodes != null)
                        {
                            base.param.BugCodes.AddRange(apiResultObject.Param.BugCodes);
                        }
                        if (apiResultObject.Param.Messages != null && apiResultObject.Success)
                        {
                            base.param.Messages.AddRange(apiResultObject.Param.Messages);
                        }
                    }
                    if (apiResultObject == null)
                    {
                        IntegrationErrorUtil.Add(base.param, LisIntegrationErrorHelper.NoResponse(PARTNER, "Gửi chỉ định xét nghiệm sang LIS thất bại"));
                        errorReported = true;
                        throw new Exception("Gui y/c xet nghiem sang he thong LIS cua Lis that bai. LIS khong tra ve du lieu");
                    }
                    if (apiResultObject.Success)
                    {
                        text3 = ((!serviceReq.LIS_STT_ID.HasValue || serviceReq.LIS_STT_ID.Value != 2) ? ("UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, LIS_STT_ID = " + 1L + " WHERE ID = :" + SqlBind.AddP(sqlParams, serviceReq.ID) + " AND (LIS_STT_ID IS NULL OR LIS_STT_ID <> " + 2L + ")") : ("UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, LIS_STT_ID = " + 1L + " WHERE ID = :" + SqlBind.AddP(sqlParams, serviceReq.ID)));
                    }
                    else
                    {
                        if (apiResultObject.Param == null || apiResultObject.Param.BugCodes == null || !apiResultObject.Param.BugCodes.Contains("LIS015"))
                        {
                            IntegrationErrorUtil.Add(base.param, LisIntegrationErrorHelper.FromApiResult(apiResultObject, PARTNER, "Gửi chỉ định xét nghiệm sang LIS thất bại"));
                            errorReported = true;
                            throw new Exception("Gui y/c xet nghiem sang he thong LIS cua Lis that bai. Ket qua: " + LogUtil.TraceData("ro", apiResultObject));
                        }
                        text3 = "UPDATE HIS_SERVICE_REQ SET LIS_STT_ID = " + 3L + " WHERE ID = :" + SqlBind.AddP(sqlParams, serviceReq.ID);
                        LogSystem.Warn("Cap nhat y/c xet nghiem sang he thong LIS that bai: " + LogUtil.TraceData("ro", apiResultObject));
                        IntegrationErrorUtil.Add(base.param, LisIntegrationErrorHelper.FromApiResult(apiResultObject, PARTNER, "Cập nhật chỉ định xét nghiệm sang LIS không thành công"));
                    }
                    if (!string.IsNullOrEmpty(text3))
                    {
                        sqls.Add(text3);
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
                if (!errorReported)
                {
                    IntegrationErrorUtil.Add(base.param, IntegrationErrorMessage.FromException(ex, PARTNER, null, "Gửi chỉ định xét nghiệm sang LIS thất bại"));
                }
            }
            return result;
        }

    }
}
