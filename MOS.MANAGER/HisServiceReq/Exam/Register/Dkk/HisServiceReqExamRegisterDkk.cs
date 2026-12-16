using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.Token;
using MOS.LibraryHein.Bhyt.HeinRightRoute;
using MOS.LibraryHein.Bhyt.HeinUpToStandard;
using MOS.LibraryHein.Bhyt.HeinJoin5Year;
using MOS.LibraryHein.Bhyt.HeinPaid6Month;
using MOS.UTILITY;
using System.Globalization;
using MOS.MANAGER.HisServiceFollow;
using MOS.ServicePaty;
using Inventec.Token.ResourceSystem;
using System.Threading.Tasks;
using MOS.LibraryHein.Bhyt.HeinLevel;
using MOS.LibraryHein.Bhyt.HeinHasBirthCertificate;
using MOS.MANAGER.HisGender;
using MOS.Filter;
using System.IO;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using AutoMapper;
using MOS.MANAGER.HisDhst;

namespace MOS.MANAGER.HisServiceReq.Exam.Register.Dkk
{
    /// <summary>
    /// Dang ky kham tren cay kiosk
    /// </summary>
    partial class HisServiceReqExamRegisterDkk : BusinessBase
    {
        private HisServiceReqExamRegister hisServiceReqExamRegister;
        private HisDhstCreate hisDhstCreate;

        //vCong 62522: dich vu nhan dien khuon mat VVN (bo sung anh benh nhan vao kho nhan dien)
        private static readonly MOS.MANAGER.Base.IntegrationError.IntegrationPartner VVN_PARTNER = MOS.MANAGER.Base.IntegrationError.IntegrationPartner.Ai("dịch vụ nhận diện khuôn mặt VVN");

        internal HisServiceReqExamRegisterDkk()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqExamRegisterDkk(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqExamRegister = new HisServiceReqExamRegister(param);
            this.hisDhstCreate = new HisDhstCreate(param);
        }

        /// <summary>
        /// Dang ky kham qua tong dai (DKK)
        /// </summary>
        /// <param name="tdo"></param>
        /// <param name="resultData"></param>
        /// <returns></returns>
        internal bool Run(HisExamRegisterDkkSDO sdo, bool setWorkPlaceInfo, ref HisServiceReqExamRegisterResultSDO resultData)
        {
            bool result = false;
            try
            {
                HisServiceReqExamRegisterSDO registerSDO = this.ToRegisterSdo(sdo, setWorkPlaceInfo);
                HIS_TREATMENT treatment = null;
                WorkPlaceSDO workPlace = null;
                result = this.hisServiceReqExamRegister.Create(registerSDO, true, setWorkPlaceInfo, ref resultData, ref treatment, ref workPlace);

                //Luu chieu cao/can nang vao HIS_DHST neu client gui len
                //DHST la thong tin phu — neu loi thi chi log warning, khong fail ca luong dang ky
                if (result && treatment != null && (!String.IsNullOrWhiteSpace(sdo.Height) || !String.IsNullOrWhiteSpace(sdo.Weight) || !String.IsNullOrWhiteSpace(sdo.Temperature)))
                {
                    try
                    {
                        HIS_DHST dhst = new HIS_DHST();
                        dhst.TREATMENT_ID = treatment.ID;
                        dhst.EXECUTE_ROOM_ID = sdo.RequestRoomId;
                        decimal height, weight, temperature = 0;
                        if (decimal.TryParse(sdo.Height, NumberStyles.Any, CultureInfo.CreateSpecificCulture("en-US"), out height))
                        {
                            dhst.HEIGHT = height;
                        }
                        if (decimal.TryParse(sdo.Weight, NumberStyles.Any, CultureInfo.CreateSpecificCulture("en-US"), out weight))
                        {
                            dhst.WEIGHT = weight;
                        }
                        if (decimal.TryParse(sdo.Temperature, NumberStyles.Any, CultureInfo.CreateSpecificCulture("en-US"), out temperature))
                        {
                            dhst.TEMPERATURE = temperature;
                        }
                        if (!this.hisDhstCreate.Create(dhst, false))
                        {
                            LogSystem.Warn("Tao HIS_DHST (chieu cao/can nang) that bai khi dang ky kham qua kiosk. TreatmentId=" + treatment.ID);
                        }
                    }
                    catch (Exception exDhst)
                    {
                        LogSystem.Warn("Exception khi tao HIS_DHST qua kiosk: " + exDhst.Message);
                    }
                }

                //tao thread update thong tin trieu chung, ly do kham
                ThreadUpdateServiceReqInfo(sdo, resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private HisServiceReqExamRegisterSDO ToRegisterSdo(HisExamRegisterDkkSDO sdo, bool setWorkPlaceInfo)
        {
            HisServiceReqExamRegisterSDO result = null;
            if (sdo != null)
            {
                long treatmentTime = sdo.RegisterDate > 0 ? sdo.RegisterDate : Inventec.Common.DateTime.Get.Now().Value;
                HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.Where(o => o.PATIENT_TYPE_CODE == sdo.PatientTypeCode).FirstOrDefault();
                V_HIS_ROOM room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.Where(o => o.ROOM_CODE == sdo.RoomCode && o.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL).FirstOrDefault() : null;
                if (setWorkPlaceInfo)
                {
                    room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.Where(o => o.ROOM_CODE == sdo.RoomCode && o.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL).FirstOrDefault() : null;
                }
                else
                {
                    room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.Where(o => o.ID == sdo.RequestRoomId && o.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL).FirstOrDefault() : null;
                }

                V_HIS_SERVICE sv = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.Where(o => o.SERVICE_CODE == sdo.ServiceCode).FirstOrDefault() : null;

                if (room == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Phong kham ko ton tai");
                }

                HIS_GENDER gender = HisGenderCFG.DATA.Where(o => o.GENDER_CODE == sdo.GenderCode).FirstOrDefault();

                HIS_BRANCH hisBranch = setWorkPlaceInfo ? new TokenManager(param).GetBranch() : room != null ? HisBranchCFG.DATA.Where(o => o.ID == room.BRANCH_ID).FirstOrDefault() : null;

                HIS_TREATMENT treatment = new HIS_TREATMENT();
                treatment.IS_REGISTER_BY_APP = sdo.IsRegisterByApp ? (short?)Constant.IS_TRUE : null;
                HIS_PATIENT_TYPE_ALTER hisPatientTypeAlter = new HIS_PATIENT_TYPE_ALTER();
                hisPatientTypeAlter.PATIENT_TYPE_ID = patientType.ID;
                hisPatientTypeAlter.TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM;//mac dinh la kham
                hisPatientTypeAlter.LOG_TIME = treatmentTime;
                hisPatientTypeAlter.EXECUTE_ROOM_ID = sdo.RequestRoomId;

                if (patientType.ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                {
                    hisPatientTypeAlter.ADDRESS = sdo.BhytAddress;
                    hisPatientTypeAlter.HEIN_CARD_FROM_TIME = sdo.BhytFromTime;
                    hisPatientTypeAlter.HEIN_CARD_NUMBER = sdo.BhytNumber;
                    hisPatientTypeAlter.HEIN_CARD_TO_TIME = sdo.BhytToTime;
                    hisPatientTypeAlter.HEIN_MEDI_ORG_CODE = sdo.MediOrgCode;
                    if (!String.IsNullOrWhiteSpace(sdo.MediOrgName))
                        hisPatientTypeAlter.HEIN_MEDI_ORG_NAME = sdo.MediOrgName;
                    else
                        hisPatientTypeAlter.HEIN_MEDI_ORG_NAME = GetMediOrgNameByCode(sdo.MediOrgCode);
                    hisPatientTypeAlter.LEVEL_CODE = hisBranch.HEIN_LEVEL_CODE;
                    hisPatientTypeAlter.LIVE_AREA_CODE = sdo.LiveCode;
                    //Neu dung noi KCB ban dau hoac BV la tuyen huyen hoac tuyen xa thi la dung tuyen, 
                    //con lai la trai tuyen (vi thuc te se ko co cac hinh thuc cap cuu, gioi thieu neu dang ky qua tong dai)
                    hisPatientTypeAlter.RIGHT_ROUTE_CODE = hisBranch.HEIN_MEDI_ORG_CODE == sdo.MediOrgCode || hisBranch.HEIN_LEVEL_CODE == HeinLevelCode.COMMUNE || hisBranch.HEIN_LEVEL_CODE == HeinLevelCode.DISTRICT ? HeinRightRouteCode.TRUE : HeinRightRouteCode.FALSE;
                    hisPatientTypeAlter.JOIN_5_YEAR = sdo.Join5Year ? HeinJoin5YearCode.TRUE : HeinJoin5YearCode.FALSE;
                    hisPatientTypeAlter.PAID_6_MONTH = sdo.Paid6Month ? HeinPaid6MonthCode.TRUE : HeinPaid6MonthCode.FALSE;
                    hisPatientTypeAlter.HAS_BIRTH_CERTIFICATE = HeinHasBirthCertificateCode.FALSE; //BN dang ky kiosk se ko co giay chung sinh
                }

                HIS_PATIENT hisPatient = null;
                hisPatient = new HIS_PATIENT();
                hisPatient.DOB = sdo.Dob;
                hisPatient.FIRST_NAME = sdo.FirstName;
                hisPatient.GENDER_ID = gender.ID;
                hisPatient.LAST_NAME = sdo.LastName;
                hisPatient.PERSON_CODE = sdo.PeopleCode;
                hisPatient.IS_HAS_NOT_DAY_DOB = sdo.IsHasNotDayDob;

                if (sdo.PatientId.HasValue && sdo.PatientId.Value > 0)
                {
                    hisPatient = new HisPatientGet(param).GetById(sdo.PatientId.Value);
                    if (hisPatient != null && string.IsNullOrWhiteSpace(hisPatient.PERSON_CODE))
                    {
                        hisPatient.PERSON_CODE = sdo.PeopleCode;
                    }
                }
                else if (!String.IsNullOrWhiteSpace(sdo.CardCode))
                {
                    var hisCard = new MOS.MANAGER.HisCard.HisCardGet(param).GetCardByCode(sdo.CardCode);
                    if (hisCard != null)
                    {
                        if (hisCard.PATIENT_ID.HasValue)
                        {
                            hisPatient = new HisPatientGet().GetById(hisCard.PATIENT_ID.Value);
                            if (hisPatient != null && string.IsNullOrWhiteSpace(hisPatient.PERSON_CODE))
                            {
                                hisPatient.PERSON_CODE = sdo.PeopleCode;
                            }
                        }

                        if (String.IsNullOrWhiteSpace(sdo.CardServiceCode))
                        {
                            sdo.CardServiceCode = hisCard.SERVICE_CODE;
                        }
                    }
                    hisPatient.HAS_CARD = Constant.IS_TRUE;
                    treatment.HAS_CARD = Constant.IS_TRUE;
                }

                //check neu khong co the thong minh ma co the bhyt ==> tim benh nhan co the tuong ung va kiem tra thong tin ten tuoi gioi tinh.
                if (!String.IsNullOrWhiteSpace(sdo.BhytNumber) && patientType.ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT && hisPatient.ID == 0)
                {
                    string sql = "SELECT * FROM HIS_PATIENT WHERE IS_ACTIVE=1 AND TDL_HEIN_CARD_NUMBER = :param1 ORDER BY ID DESC";
                    var lstPatient = DAOWorker.SqlDAO.GetSql<HIS_PATIENT>(sql, sdo.BhytNumber);
                    foreach (var item in lstPatient)
                    {
                        try
                        {
                            bool valid = true;
                            valid = valid && item.DOB == sdo.Dob;
                            valid = valid && item.GENDER_ID == gender.ID;
                            valid = valid && item.FIRST_NAME.Trim().ToLower() == sdo.FirstName.Trim().ToLower();
                            valid = valid && CheckLastName(item.LAST_NAME, sdo.LastName);
                            if (valid)
                            {
                                hisPatient = item;
                                break;
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                //check neu khong co the thong minh ma co the CccdNumber ==> tim benh nhan co CccdNumber tuong ung va kiem tra thong tin ten tuoi gioi tinh.
                if (!String.IsNullOrWhiteSpace(sdo.CccdNumber) && hisPatient.ID == 0)
                {
                    HisPatientAdvanceFilter filterPatient = new HisPatientAdvanceFilter() { CCCD_NUMBER__EXACT = sdo.CccdNumber };
                    var lstPatient = new HisPatientGet().GetSdoAdvance(filterPatient);
                    foreach (var item in lstPatient)
                    {
                        try
                        {
                            bool valid = true;
                            valid = valid && item.DOB == sdo.Dob;
                            valid = valid && item.GENDER_ID == gender.ID;
                            valid = valid && item.FIRST_NAME.Trim().ToLower() == sdo.FirstName.Trim().ToLower();
                            valid = valid && CheckLastName(item.LAST_NAME, sdo.LastName);
                            if (valid)
                            {
                                Mapper.CreateMap<HisPatientSDO, HIS_PATIENT>();
                                hisPatient = Mapper.Map<HIS_PATIENT>(item); //clone phuc vu rollback
                                //hisPatient = item;
                                break;
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }

                ProcessUpadatePatientInfo(sdo, ref hisPatient);
                ProcessPatientImage(sdo, ref hisPatient);

                HisPatientProfileSDO patientProfile = new HisPatientProfileSDO();
                patientProfile.HisPatient = hisPatient;
                patientProfile.HisPatientTypeAlter = hisPatientTypeAlter;
                patientProfile.TreatmentTime = treatmentTime;
                patientProfile.HisTreatment = treatment;
                patientProfile.RequestRoomId = sdo.RequestRoomId;
                patientProfile.CardCode = sdo.CardCode;
                patientProfile.CardServiceCode = sdo.CardServiceCode;
                patientProfile.DepartmentId = room.DEPARTMENT_ID;

                //Cac co BN (man tinh, lao, HIV, CAPD): chi bat co khi client truyen true, khong xoa co dang luu cua BN cu
                if (sdo.IsChronic)
                {
                    hisPatient.IS_CHRONIC = Constant.IS_TRUE;
                    patientProfile.IsChronic = true; //HisPatientRegister se gan HIS_TREATMENT.IS_CHRONIC
                }
                if (sdo.IsTuberculosis)
                {
                    hisPatient.IS_TUBERCULOSIS = Constant.IS_TRUE;
                }
                if (sdo.IsHiv)
                {
                    hisPatient.IS_HIV = Constant.IS_TRUE;
                    treatment.IS_HIV = Constant.IS_TRUE;
                }
                if (sdo.IsCapd)
                {
                    hisPatient.IS_CAPD = Constant.IS_TRUE;
                    patientProfile.IsCAPD = true; //HisPatientRegister se gan HIS_TREATMENT.IS_CAPD
                }

                result = new HisServiceReqExamRegisterSDO();
                result.InstructionTimes = new List<long>() { treatmentTime };
                result.InstructionTime = treatmentTime;
                result.HisPatientProfile = patientProfile;
                result.RequestRoomId = sdo.RequestRoomId;
                result.Priority = sdo.IsPriority ? 1 : 0;
                result.IsNotRequireFee = sdo.IsNotRequireFee ? (short?)Constant.IS_TRUE : null;
                if (IsNotNullOrEmpty(sdo.ServiceReqDetails))
                {
                    //Dang ky nhieu phong kham / nhieu dich vu: client da chuan bi san d/s y lenh
                    foreach (ServiceReqDetailSDO item in sdo.ServiceReqDetails)
                    {
                        if (item.PatientTypeId <= 0) item.PatientTypeId = patientType.ID;
                        if (item.Amount <= 0) item.Amount = 1;
                        if (!item.RoomId.HasValue || item.RoomId.Value <= 0) item.RoomId = room.ID;
                    }
                    result.ServiceReqDetails = sdo.ServiceReqDetails;
                }
                else
                {
                    ServiceReqDetailSDO service = new ServiceReqDetailSDO();
                    service.Amount = 1;
                    service.ServiceId = sv != null ? sv.ID : 0;
                    service.PatientTypeId = patientType.ID;
                    service.RoomId = room.ID;
                    result.ServiceReqDetails = new List<ServiceReqDetailSDO>() { service };
                }
            }
            return result;
        }


        private string GetMediOrgNameByCode(string mediOrgCode)
        {
            string result = mediOrgCode;
            try
            {
                if (IsNotNullOrEmpty(mediOrgCode))
                {
                    var mediOrg = HisMediOrgCFG.GetByCode(mediOrgCode);
                    if (mediOrg != null && mediOrg.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE) result = mediOrg.MEDI_ORG_NAME;
                }
            }
            catch (Exception ex)
            {
                result = mediOrgCode;
                Inventec.Common.Logging.LogSystem.Error(String.Format("Khong lay duoc ten CSKCBBD theo ma: {0}", mediOrgCode), ex);
            }
            return result;
        }

        private void ProcessUpadatePatientInfo(HisExamRegisterDkkSDO sdo, ref HIS_PATIENT hisPatient)
        {
            //Thong tin nguoi nha: chi gan khi co truyen gia tri (BN cu khong bi xoa thong tin da nhap truoc do)
            if (!String.IsNullOrWhiteSpace(sdo.RelativeName)) hisPatient.RELATIVE_NAME = sdo.RelativeName.Trim();
            if (!String.IsNullOrWhiteSpace(sdo.RelativeType)) hisPatient.RELATIVE_TYPE = sdo.RelativeType.Trim();
            if (!String.IsNullOrWhiteSpace(sdo.RelativeAddress)) hisPatient.RELATIVE_ADDRESS = sdo.RelativeAddress.Trim();
            if (!String.IsNullOrWhiteSpace(sdo.RelativePhone)) hisPatient.RELATIVE_PHONE = sdo.RelativePhone.Trim();
            if (!String.IsNullOrWhiteSpace(sdo.RelativeCmndNumber)) hisPatient.RELATIVE_CMND_NUMBER = sdo.RelativeCmndNumber.Trim();

            if ((String.IsNullOrWhiteSpace(hisPatient.REGISTER_CODE) && !String.IsNullOrWhiteSpace(sdo.PeopleRegisterCode))
                || (!String.IsNullOrWhiteSpace(hisPatient.REGISTER_CODE) && !String.IsNullOrWhiteSpace(sdo.PeopleRegisterCode) && hisPatient.REGISTER_CODE != sdo.PeopleRegisterCode))
            {
                hisPatient.REGISTER_CODE = sdo.PeopleRegisterCode;
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.CCCD_NUMBER) && !String.IsNullOrWhiteSpace(sdo.CccdNumber))
                || (!String.IsNullOrWhiteSpace(hisPatient.CCCD_NUMBER) && !String.IsNullOrWhiteSpace(sdo.CccdNumber)
                && (hisPatient.CCCD_NUMBER != sdo.CccdNumber || hisPatient.CMND_NUMBER != sdo.CccdNumber)))
            {
                if (sdo.CccdNumber.Length == 9)
                {
                    hisPatient.CMND_NUMBER = sdo.CccdNumber;
                    hisPatient.CMND_DATE = sdo.CccdDate;
                    hisPatient.CMND_PLACE = sdo.CccdPlace;
                }
                else if (sdo.CccdNumber.Length == 12)
                {
                    hisPatient.CCCD_NUMBER = sdo.CccdNumber;
                    hisPatient.CCCD_DATE = sdo.CccdDate;
                    hisPatient.CCCD_PLACE = sdo.CccdPlace;
                }
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.EMAIL) && !String.IsNullOrWhiteSpace(sdo.Email))
                || (!String.IsNullOrWhiteSpace(hisPatient.EMAIL) && !String.IsNullOrWhiteSpace(sdo.Email) && hisPatient.EMAIL != sdo.Email))
            {
                hisPatient.EMAIL = sdo.Email;
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.PHONE) && !String.IsNullOrWhiteSpace(sdo.Phone))
               || (!String.IsNullOrWhiteSpace(hisPatient.PHONE) && !String.IsNullOrWhiteSpace(sdo.Phone) && hisPatient.PHONE != sdo.Phone))
            {
                hisPatient.PHONE = sdo.Phone;
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.ETHNIC_CODE) && !String.IsNullOrWhiteSpace(sdo.EthnicCode))
               || (!String.IsNullOrWhiteSpace(hisPatient.ETHNIC_CODE) && !String.IsNullOrWhiteSpace(sdo.EthnicCode) && hisPatient.ETHNIC_CODE != sdo.EthnicCode))
            {
                hisPatient.ETHNIC_CODE = sdo.EthnicCode;
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.ETHNIC_NAME) && !String.IsNullOrWhiteSpace(sdo.EthnicName))
               || (!String.IsNullOrWhiteSpace(hisPatient.ETHNIC_NAME) && !String.IsNullOrWhiteSpace(sdo.EthnicName) && hisPatient.ETHNIC_NAME != sdo.EthnicName))
            {
                hisPatient.ETHNIC_NAME = sdo.EthnicName;
            }

            if (String.IsNullOrWhiteSpace(sdo.EthnicName) && !String.IsNullOrWhiteSpace(sdo.EthnicCode))
            {
                var sdaEthnic = SdaCFG.ETHNIC_DATA.Where(o => o.ETHNIC_CODE == sdo.EthnicCode).FirstOrDefault();
                hisPatient.ETHNIC_CODE = sdaEthnic != null ? sdaEthnic.ETHNIC_CODE : hisPatient.ETHNIC_CODE;
                hisPatient.ETHNIC_NAME = sdaEthnic != null ? sdaEthnic.ETHNIC_NAME : hisPatient.ETHNIC_NAME;
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.FIRST_NAME) && !String.IsNullOrWhiteSpace(sdo.FirstName))
               || (!String.IsNullOrWhiteSpace(hisPatient.FIRST_NAME) && !String.IsNullOrWhiteSpace(sdo.FirstName) && hisPatient.FIRST_NAME != sdo.FirstName))
            {
                hisPatient.FIRST_NAME = sdo.FirstName;
            }

            if ((String.IsNullOrWhiteSpace(hisPatient.LAST_NAME) && !String.IsNullOrWhiteSpace(sdo.LastName))
               || (!String.IsNullOrWhiteSpace(hisPatient.LAST_NAME) && !String.IsNullOrWhiteSpace(sdo.LastName) && hisPatient.LAST_NAME != sdo.LastName))
            {
                hisPatient.LAST_NAME = sdo.LastName;
            }

            HIS_GENDER gender = HisGenderCFG.DATA.Where(o => o.GENDER_CODE == sdo.GenderCode).FirstOrDefault();
            if (gender != null && ((hisPatient.GENDER_ID != null && gender.ID != null)
               || (hisPatient.GENDER_ID != null && gender.ID != null && hisPatient.GENDER_ID != gender.ID)))
            {
                hisPatient.GENDER_ID = gender.ID;
            }

            if ((hisPatient.DOB != null && sdo.Dob != null)
               || (hisPatient.DOB != null && sdo.Dob != null && hisPatient.DOB != sdo.Dob))
            {
                hisPatient.DOB = sdo.Dob;
            }

            if (!String.IsNullOrWhiteSpace(sdo.CommuneCode) && !String.IsNullOrWhiteSpace(sdo.ProvinceCode))
            {
                hisPatient.ADDRESS = sdo.Address;
                hisPatient.COMMUNE_CODE = sdo.CommuneCode;
                hisPatient.COMMUNE_NAME = sdo.CommuneName;
                hisPatient.DISTRICT_CODE = sdo.DistrictCode;
                hisPatient.DISTRICT_NAME = sdo.DistrictName;
                hisPatient.PROVINCE_CODE = sdo.ProvinceCode;
                hisPatient.PROVINCE_NAME = sdo.ProvinceName;
            }
            else if (String.IsNullOrWhiteSpace(sdo.CommuneCode) || String.IsNullOrWhiteSpace(sdo.ProvinceCode))
            {
                //Benh nhan cu khong co thong tin tinh, huyen, xa
                if (String.IsNullOrWhiteSpace(hisPatient.COMMUNE_CODE) || String.IsNullOrWhiteSpace(hisPatient.PROVINCE_CODE))
                {
                    hisPatient.ADDRESS = sdo.Address;
                    hisPatient.COMMUNE_CODE = sdo.CommuneCode;
                    hisPatient.COMMUNE_NAME = sdo.CommuneName;
                    hisPatient.DISTRICT_CODE = sdo.DistrictCode;
                    hisPatient.DISTRICT_NAME = sdo.DistrictName;
                    hisPatient.PROVINCE_CODE = sdo.ProvinceCode;
                    hisPatient.PROVINCE_NAME = sdo.ProvinceName;
                }
                else
                {
                    if (String.IsNullOrWhiteSpace(hisPatient.ADDRESS) && !String.IsNullOrWhiteSpace(sdo.Address))
                    {
                        hisPatient.ADDRESS = sdo.Address;
                    }
                }
            }
            if (!String.IsNullOrWhiteSpace(sdo.MpsNationalCode))
            {
                var sdaNational = SdaCFG.NATIONAL_DATA.Where(o => o.MPS_NATIONAL_CODE == sdo.MpsNationalCode).FirstOrDefault();
                hisPatient.MPS_NATIONAL_CODE = sdaNational != null ? sdaNational.MPS_NATIONAL_CODE : hisPatient.MPS_NATIONAL_CODE;
                hisPatient.NATIONAL_CODE = sdaNational != null ? sdaNational.NATIONAL_CODE : hisPatient.NATIONAL_CODE;
                hisPatient.NATIONAL_NAME = sdaNational != null ? sdaNational.NATIONAL_NAME : hisPatient.NATIONAL_NAME;
            }
            HIS_CAREER career = HisCareerCFG.DATA.Where(o => o.CAREER_CODE == sdo.CareerCode).FirstOrDefault();
            if (IsNotNull(career))
            {
                hisPatient.CAREER_CODE = career.CAREER_CODE;
                hisPatient.CAREER_ID = career.ID;
                hisPatient.CAREER_NAME = career.CAREER_NAME;
            }
        }

        private bool CheckLastName(string patientLastname, string dkkLastname)
        {
            bool result = true;
            try
            {
                if ((String.IsNullOrWhiteSpace(patientLastname) && !String.IsNullOrWhiteSpace(dkkLastname)) || (!String.IsNullOrWhiteSpace(patientLastname) && String.IsNullOrWhiteSpace(dkkLastname)))
                {
                    throw new Exception("Lastname khac nhau");
                }

                if (!String.IsNullOrWhiteSpace(patientLastname) && !String.IsNullOrWhiteSpace(dkkLastname))
                {
                    patientLastname = patientLastname.Trim();
                    dkkLastname = dkkLastname.Trim();
                    string[] splitPatient = patientLastname.Split(' ');
                    string[] splitDkk = dkkLastname.Split(' ');

                    if (splitPatient.Count() == splitDkk.Count())
                    {
                        for (int i = 0; i < splitPatient.Count(); i++)
                        {
                            if (splitPatient[i].ToLower() != splitDkk[i].ToLower())
                            {
                                throw new Exception("Lastname khac nhau");
                            }
                        }
                    }
                    else
                    {
                        throw new Exception("Lastname khac nhau");
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
            throw new NotImplementedException();
        }

        private void ThreadUpdateServiceReqInfo(HisExamRegisterDkkSDO sdo, HisServiceReqExamRegisterResultSDO resultData)
        {
            try
            {
                foreach (var item in resultData.ServiceReqs)
                {
                    item.HOSPITALIZATION_REASON = sdo.RegisterReason;
                    item.NOTE = sdo.RegisterSymptom;
                }

                Task updateInfo = Task.Factory.StartNew((object obj) => UpdateServiceReqInfo(obj), resultData.ServiceReqs);
                updateInfo.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void UpdateServiceReqInfo(object obj)
        {
            try
            {
                if (obj != null && obj.GetType() == typeof(List<V_HIS_SERVICE_REQ>))
                {
                    var datas = obj as List<V_HIS_SERVICE_REQ>;
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (var item in datas)
                    {
                        // sqls.Add ngay sau khi sinh nen thu tu AddP = thu tu placeholder
                        string reasonKey = SqlBind.AddP(sqlParams, item.HOSPITALIZATION_REASON);
                        string noteKey = SqlBind.AddP(sqlParams, item.NOTE);
                        string idKey = SqlBind.AddP(sqlParams, item.ID);
                        sqls.Add("UPDATE HIS_SERVICE_REQ SET HOSPITALIZATION_REASON = :" + reasonKey + ", NOTE = :" + noteKey + " WHERE ID = :" + idKey);
                    }

                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Cap nhat his_service_req that bai.");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessPatientImage(HisExamRegisterDkkSDO data, ref HIS_PATIENT patient)
        {
            //vCong 62522: ghi nho dang o buoc nao (luu FSS / dang ky anh len VVN) de bao dung nguon loi thay cho "Luu hinh anh that bai" chung
            MOS.MANAGER.Base.IntegrationError.IntegrationPartner stagePartner = null;
            string stageUrl = null;
            try
            {
                if (!string.IsNullOrEmpty(data.PatientAvatar))
                {
                    List<FileHolder> fileHolders = new List<FileHolder>();
                    // Convert chuỗi base64 thành file
                    byte[] patientAvatarBytes = Convert.FromBase64String(data.PatientAvatar);
                    if (data.PatientAvatar != null && data.PatientAvatar.Length > 0)
                    {
                        FileHolder avaFile = new FileHolder();
                        MemoryStream avaStream = new MemoryStream();
                        avaStream.Write(patientAvatarBytes, 0, data.PatientAvatar.Length);
                        avaStream.Position = 0;
                        avaFile.Content = avaStream;
                        avaFile.FileName = patient.PATIENT_CODE + "_" + Constant.PATIENT_IMG_AVATAR + ".jpeg";
                        fileHolders.Add(avaFile);
                    }

                    if (IsNotNullOrEmpty(fileHolders))
                    {
                        stagePartner = MOS.MANAGER.Base.IntegrationError.IntegrationPartner.FileStorage;
                        List<FileUploadInfo> fileUploadInfos = FileUpload.UploadFile(Constant.APPLICATION_CODE, FileStoreLocation.PATIENT, fileHolders, true);
                        stagePartner = null;
                        if (fileUploadInfos != null && fileUploadInfos.Count == fileHolders.Count)
                        {
                            foreach (FileUploadInfo info in fileUploadInfos)
                            {
                                if (!String.IsNullOrWhiteSpace(info.OriginalName))
                                {
                                    if (info.OriginalName.Contains(Constant.PATIENT_IMG_AVATAR))
                                    {
                                        patient.AVATAR_URL = info.Url;
                                    }
                                }
                            }
                        }
                        else
                        {
                            MOS.MANAGER.Base.IntegrationError.IntegrationErrorUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatient_LuuAnhThatBai,
                                MOS.MANAGER.Base.IntegrationError.ErrorSource.Partner, MOS.MANAGER.Base.IntegrationError.IntegrationPartner.FileStorage,
                                string.Format("Máy chủ lưu trữ file trả về {0}/{1} file ảnh bệnh nhân", fileUploadInfos != null ? fileUploadInfos.Count : 0, fileHolders.Count));
                            LogSystem.Warn("Luu anh len FSS that bai PatientId: " + patient.ID);
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(VVNCFG.VVN__KEY) && !string.IsNullOrWhiteSpace(VVNCFG.VVN__FACE_REGISTER_ADDRESS))
                    {
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        using (HttpClient client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("key", VVNCFG.VVN__KEY);
                            var options = new
                            {
                                image = data.PatientAvatar,
                                unique_name = data.CccdNumber,
                                person_name = data.FirstName + " " + data.LastName,
                                same_person_thr = HisServiceReqCFG.SAME_PERSON_MATCHING_THRESHOLD,
                            };

                            // Serialize our concrete class into a JSON String
                            var stringPayload = JsonConvert.SerializeObject(options);
                            Inventec.Common.Logging.LogSystem.Debug("_______options : " + options);
                            var content = new StringContent(stringPayload, Encoding.UTF8, "application/json");

                            stagePartner = VVN_PARTNER;
                            stageUrl = VVNCFG.VVN__FACE_REGISTER_ADDRESS;
                            HttpResponseMessage response = client.PostAsync(VVNCFG.VVN__FACE_REGISTER_ADDRESS, content).Result;
                            if (response == null)
                            {
                                throw MOS.MANAGER.Base.IntegrationError.IntegrationHttpError.NoResponse(VVN_PARTNER, "bổ sung ảnh vào kho nhận diện khuôn mặt");
                            }
                            if (!response.IsSuccessStatusCode)
                            {
                                int statusCode = response.StatusCode.GetHashCode();
                                string errorData = null;
                                if (response.Content != null)
                                {
                                    try
                                    {
                                        errorData = response.Content.ReadAsStringAsync().Result;
                                        Inventec.Common.Logging.LogSystem.Error("errorData: " + errorData);
                                    }
                                    catch { }
                                }
                                //vCong 62522: truoc day "Vvn trả về thông tin lỗi. Mã lỗi: X" bi nuot thanh "Luu hinh anh that bai"
                                throw MOS.MANAGER.Base.IntegrationError.IntegrationHttpError.FromStatus(VVN_PARTNER, VVNCFG.VVN__FACE_REGISTER_ADDRESS, statusCode, response.ReasonPhrase, errorData);
                            }
                            string rs = null;
                            try
                            {
                                rs = response.Content.ReadAsStringAsync().Result;
                                Inventec.Common.Logging.LogSystem.Info("rs: " + rs);
                            }
                            catch (Exception ex)
                            {
                                Inventec.Common.Logging.LogSystem.Error(LogUtil.TraceData("rs", rs), ex);
                            }
                        }
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Error("Chua khai bao cau hinh MOS.VVN.FACE_REGISTER_ADDRESS va MOS.VVN.KEY");
                    }
                }
            }
            catch (Exception ex)
            {
                if (stagePartner != null)
                {
                    //Loi khi goi FSS / VVN: bao nguon loi (ket noi, cau hinh, phia doi tac); loi khac (anh base64 hong...) giu thong bao cu
                    if (stageUrl == null && MOS.MANAGER.Base.IntegrationError.IntegrationErrorClassifier.Classify(ex) == MOS.MANAGER.Base.IntegrationError.ErrorSource.Software)
                    {
                        //FSS client goi moi loi (FSS tra 4xx/5xx, BASE_URI rong...) vao FileUploadException -> loi phia may chu luu tru file
                        MOS.MANAGER.Base.IntegrationError.IntegrationErrorUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatient_LuuAnhThatBai,
                            MOS.MANAGER.Base.IntegrationError.ErrorSource.Partner, stagePartner, MOS.MANAGER.Base.IntegrationError.IntegrationErrorClassifier.GetDetail(ex));
                    }
                    else
                    {
                        MOS.MANAGER.Base.IntegrationError.IntegrationErrorUtil.SetException(param, LibraryMessage.Message.Enum.HisPatient_LuuAnhThatBai, stagePartner,
                            stageUrl != null ? MOS.MANAGER.Base.IntegrationError.IntegrationHttpError.WrapCall(ex, stagePartner, stageUrl) : ex);
                    }
                }
                else
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatient_LuuAnhThatBai);
                }
                LogSystem.Error(ex);
            }
        }
    }
}
