using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    public class PacsAddress
    {
        public string RoomCode { get; set; }
        public string Address { get; set; }
        public int Port { get; set; }
        public string CloudInfo { get; set; }
    }

    public class PacsFileAddress
    {
        public string RoomCode { get; set; }
        public string Ip { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string SaveFolder { get; set; }
        public string ReadFolder { get; set; }
        public string Is_Ftp { get; set; }
        public string ResultFolder { get; set; }

        public MOS.UTILITY.FileHandlerType GetFileHandlerType()
        {
            return Is_Ftp == "1" ? MOS.UTILITY.FileHandlerType.FTP : MOS.UTILITY.FileHandlerType.SharedFolder;
        }
    }

    public class PacsApiInfo
    {
        public string AppCode { get; set; }
        public string Order { get; set; }
        public string Delete { get; set; }
        public string PatientInfo { get; set; }
        public string SendResult { get; set; }
        public string Extend { get; set; }
    }

    /// <summary>
    /// Cau hinh ket noi he thong PACS Carestream (BVND 115) - MOS.PACS.CARESTREAM_CONNECT_INFO
    /// Luu duoi dang JSON.
    /// </summary>
    public class CarestreamInfo
    {
        /// <summary>
        /// Base URL cua API RIS, KHONG kem duong dan /api.
        /// Vi du: https://carestream.bvnd115.com
        /// </summary>
        public string ApiBaseUrl { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }

        //---- Phuc vu XEM ANH ----------------------------------------------------------

        /// <summary>
        /// Base URL nguoi dung HIS truy cap duoc de xem anh. Vi du: https://carestream.bvnd115.com
        ///
        /// PACS co the gui link theo IP noi bo (192.168.12.6) trong khi may tram vao HIS bang ten mien.
        /// Khi cau hinh, HIS thay scheme/host/port cua link truoc khi luu, GIU NGUYEN phan urltoken.
        /// Bo trong = luu nguyen van link PACS gui sang.
        /// </summary>
        public string ViewerBaseUrl { get; set; }

        /// <summary>
        /// Tai khoan cua trinh xem anh Vue Motion - KHAC tai khoan goi API RIS (UserName/Password).
        /// Theo tai lieu HD HIS LAY LINK TICH HOP PACS: tai khoan nay chi co hieu luc khi goi API,
        /// khong dang nhap truc tiep tu trinh duyet duoc.
        /// Dung de HIS tu sinh link xem anh khi PACS chua day link sang.
        /// </summary>
        public string ViewerUserName { get; set; }
        public string ViewerPassword { get; set; }

        /// <summary>
        /// Du thong tin de HIS tu sinh link xem anh hay khong
        /// </summary>
        public bool IsViewerValid()
        {
            return !String.IsNullOrWhiteSpace(this.GetViewerBaseUrl())
                && !String.IsNullOrWhiteSpace(this.ViewerUserName)
                && !String.IsNullOrWhiteSpace(this.ViewerPassword);
        }

        /// <summary>
        /// Base URL xem anh; khong cau hinh rieng thi dung chung dia chi API RIS
        /// </summary>
        public string GetViewerBaseUrl()
        {
            return !String.IsNullOrWhiteSpace(this.ViewerBaseUrl) ? this.ViewerBaseUrl : this.ApiBaseUrl;
        }

        /// <summary>
        /// Du thong tin de goi API PACS hay khong
        /// </summary>
        public bool IsValid()
        {
            return !String.IsNullOrWhiteSpace(this.ApiBaseUrl)
                && !String.IsNullOrWhiteSpace(this.UserName)
                && !String.IsNullOrWhiteSpace(this.Password);
        }

    }

    public class SplitDescription
    {
        public string BAT_DAU { get; set; }
        public string KET_THUC { get; set; }
    }

    public class DescriptionDetail
    {
        public SplitDescription MO_TA { get; set; }
        public SplitDescription GHI_CHU { get; set; }
        public SplitDescription KET_LUAN { get; set; }
    }

    enum PacsConnectionType
    {
        TCP_IP = 1,
        FILE = 2,
        API = 3
    }

    enum PacsHL7Version
    {
        V231 = 1,
        V24 = 2,
        V27 = 3,
        V231V = 4,
    }

    /// <summary>
    /// Chon cac he thong PACS tich hop
    /// </summary>
    public enum PacsIntegrateOption
    {
        /// <summary>
        /// He thong PACS do Vietsens phat trien
        /// </summary>
        PACS_VIETSENS = 1,
        /// <summary>
        /// He thong PACS cua Sency
        /// </summary>
        PACS_SANCY = 2,
        /// <summary>
        /// He thong PACS cua Bach Khoa
        /// </summary>
        PACS_BACH_KHOA = 3,
        /// <summary>
        /// He thong PACS Carestream (Vue Motion) - tich hop RESTful API.
        /// PACS day ket qua hinh anh + link ve HIS qua /api/studycompleted;
        /// bac si doc phim nhap ket qua tren HIS, HIS gui lai PACS qua /api/newreport.
        /// </summary>
        PACS_CARESTREAM = 4
    }

    /// <summary>
    /// Chon 
    /// </summary>
    public enum PacsRequestUserInfoOption
    {
        /// <summary>
        /// Su dung chung chi hanh nghe
        /// </summary>
        DIPLOMA = 1,
        /// <summary>
        /// Su dung thong tin tai khoan (ten dang nhap, ho ten)
        /// </summary>
        ACCOUNT_INFO = 2
    }

    /// <summary>
    /// Khi PACS tra ket qua ve, xu ly thoi gian bat dau / ket thuc / doc ket qua nhu the nao.
    /// Cau hinh MOS.PACS.SERVICE_TIME.OPTION.
    /// </summary>
    public enum PacsServiceTimeOption
    {
        /// <summary>
        /// Khong cau hinh (ConfigUtil.GetIntConfig tra 0 khi thieu key) => PACS lam chu:
        /// PACS gui moc thoi gian nao thi ghi de moc do len gia tri HIS dang co,
        /// PACS khong gui thi van giu gia tri HIS.
        ///
        /// Day la hanh vi goc truoc viec 3061-51474 va la cach xu ly viec 55784: api/HisPacsServiceReq/Start
        /// da tu ghi BEGIN_TIME = gio he thong luc may bat dau chup (HisServiceReqPacsStart.ProcessSereServExt),
        /// nen neu cho HIS lam chu thi gio chup that cua PACS khong bao gio vao duoc.
        /// </summary>
        TAKE_FROM_PACS = 0,

        /// <summary>
        /// HIS lam chu: HIS dang co gia tri thi giu nguyen, HIS trong thi moi nhan cua PACS.
        ///
        /// Hanh vi cua viec 3061-51474 - dung cho vien muon bao ve du lieu ky thuat vien nhap tay,
        /// chap nhan viec gio bat dau bi khoa o gio he thong luc bat dau chup.
        /// </summary>
        KEEP_HIS = 1
    }

    public enum PatientInfoUpdateOption
    {
        /// <summary>
        /// Su dung ban tin ORM, va chi gui lai thong tin cua cac y lenh chua xu ly
        /// </summary>
        ORM = 1,
        /// <summary>
        /// Su dung ban tin ADTA08, va luon gui khong quan tam benh nhan co y lenh chua xu ly hay khong
        /// </summary>
        ADTA08 = 2
    }

    class PacsCFG
    {
        private const string PACS_INTEGRATE_OPTION_CFG = "MOS.PACS.INTEGRATE_OPTION";
        private const string PACS_ADDRESS_CFG = "MOS.PACS.ADDRESS";
        private const string PACS_ADDRESS_FILE_CFG = "MOS.PACS.FILE_ADDRESS";
        private const string CONNECTION_TYPE_CFG = "MOS.PACS.CONNECTION_TYPE";
        private const string HL7VERSION_CFG = "MOS.PACS.HL7VERSION";
        private const string FHIR_CONNECT_INFO_CFG = "MOS.PACS.FHIR_CONNECT_INFO";
        private const string PATIENT_CODE_PREFIX_CFG = "MOS.PACS.PATIENT_CODE_PREFIX";
        private const string PROCESS_DESCRIPTION_CFG = "MOS.PACS.PROCESS_DESCRIPTION";
        private const string REQUEST_USER_INFO_OPTION_CFG = "MOS.PACS.REQUEST_USER_INFO.OPTION";
        private const string IS_SET_BRANCH_CODE_CFG = "MOS.PACS.IS_SET_BRANCH_CODE";
        private const string EXECUTE_ROOM_OPTION_CODE_CFG = "MOS.PACS.EXECUTE_ROOM.OPTION";
        private const string REQUEST_ROOM_OPTION_CFG = "MOS.PACS.REQUEST_ROOM.OPTION";
        private const string WCF_ADDRESS_CFG = "MOS.PACS.SERVICE_PIS.WCF_ADDRESS";
        private const string PATIENT_INFO_UPDATE_OPTION_CFG = "MOS.PACS.PATIENT_INFO.UPDATE_OPTION";
        private const string SEND_WHEN_CHANGE_STATUS_CFG = "MOS.PACS.SEND_WHEN_CHANGE_STATUS";
        private const string API_INFORMATION_CFG = "MOS.PACS.API_INFORMATION";
        private const string CARESTREAM_CONNECT_INFO_CFG = "MOS.PACS.CARESTREAM_CONNECT_INFO";
        private const string INSTRUCTION_NOTE_OPTION_CFG = "MOS.PACS.INSTRUCTION_NOTE.OPTION";
        private const string SERVICE_TIME_OPTION_CFG = "MOS.PACS.SERVICE_TIME.OPTION";

        /// <summary>
        /// Da gui sang PACS thanh cong
        /// </summary>
        public const long PACS_STT_ID_SEND = (long)1;

        /// <summary>
        /// Da nhan ket qua tu PACS thanh cong
        /// </summary>
        public const long PACS_STT_ID_RESULT = (long)2;

        /// <summary>
        /// Da gui ket qua doc phim sang PACS thanh cong (dung cho PACS Carestream).
        /// Khi bac si sua ket qua thi tra ve PACS_STT_ID_RESULT de tien trinh gui lai.
        /// </summary>
        public const long PACS_STT_ID_REPORT_SENT = (long)3;

        private static bool? isSetBranchCode;
        public static bool IS_SET_BRANCH_CODE
        {
            get
            {
                if (!isSetBranchCode.HasValue)
                {
                    isSetBranchCode = ConfigUtil.GetIntConfig(IS_SET_BRANCH_CODE_CFG) == 1;
                }
                return isSetBranchCode.Value;
            }
        }

        private static bool? isSetBranchCodeByMediOrgCode;
        public static bool IS_SET_BRANCH_CODE_BY_MEDI_ORG_CODE
        {
            get
            {
                if (!isSetBranchCodeByMediOrgCode.HasValue)
                {
                    isSetBranchCodeByMediOrgCode = ConfigUtil.GetIntConfig(IS_SET_BRANCH_CODE_CFG) == 2;
                }
                return isSetBranchCodeByMediOrgCode.Value;
            }
        }

        private static string fhirConnectInfo;
        public static string FHIR_CONNECT_INFO
        {
            get
            {
                if (String.IsNullOrEmpty(fhirConnectInfo))
                {
                    fhirConnectInfo = ConfigUtil.GetStrConfig(FHIR_CONNECT_INFO_CFG);
                }
                return fhirConnectInfo;
            }
            set
            {
                fhirConnectInfo = value;
            }
        }

        private static int? pacsIntegrateOption;
        public static int PACS_INTEGRATE_OPTION
        {
            get
            {
                if (!pacsIntegrateOption.HasValue)
                {
                    pacsIntegrateOption = ConfigUtil.GetIntConfig(PACS_INTEGRATE_OPTION_CFG);
                }
                return pacsIntegrateOption.Value;
            }
        }

        private static PacsRequestUserInfoOption? requestUserInfoOption;
        public static PacsRequestUserInfoOption REQUEST_USER_INFO_OPTION
        {
            get
            {
                if (!requestUserInfoOption.HasValue)
                {
                    requestUserInfoOption = (PacsRequestUserInfoOption)ConfigUtil.GetIntConfig(REQUEST_USER_INFO_OPTION_CFG);
                }
                return requestUserInfoOption.Value;
            }
        }

        private static PacsHL7Version pacsHL7Version;
        public static PacsHL7Version PACS_HL7_VERSION
        {
            get
            {
                if (pacsHL7Version == 0)
                {
                    pacsHL7Version = (PacsHL7Version)ConfigUtil.GetIntConfig(HL7VERSION_CFG);
                }
                return pacsHL7Version;
            }
        }

        private static List<PacsAddress> pacsAddress;
        internal static List<PacsAddress> PACS_ADDRESS
        {
            get
            {
                if (pacsAddress == null)
                {
                    pacsAddress = GetAddress(PACS_ADDRESS_CFG);
                }
                return pacsAddress;
            }
        }

        private static PacsConnectionType connectionType;
        public static PacsConnectionType CONNECTION_TYPE
        {
            get
            {
                if (connectionType == 0)
                {
                    connectionType = (PacsConnectionType)ConfigUtil.GetIntConfig(CONNECTION_TYPE_CFG);
                }
                return connectionType;
            }
        }

        private static List<PacsFileAddress> pacsFileAddresses;
        public static List<PacsFileAddress> PACS_FILE_ADDRESSES
        {
            get
            {
                if (pacsFileAddresses == null)
                {
                    pacsFileAddresses = PacsCFG.ParseFileAddress(PACS_ADDRESS_FILE_CFG);
                }
                return pacsFileAddresses;
            }
        }

        private static List<PacsFileAddress> ParseFileAddress(string code)
        {
            try
            {
                List<PacsFileAddress> result = new List<PacsFileAddress>();
                string data = ConfigUtil.GetStrConfig(code);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    result = Newtonsoft.Json.JsonConvert.DeserializeObject<List<PacsFileAddress>>(data);
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private static List<PacsAddress> GetAddress(string code)
        {
            List<PacsAddress> result = new List<PacsAddress>();
            try
            {
                string value = ConfigUtil.GetStrConfig(code);
                if (String.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(code);
                }
                List<PacsAddress> adds = Newtonsoft.Json.JsonConvert.DeserializeObject<List<PacsAddress>>(value);
                if (adds == null || adds.Count == 0)
                {
                    throw new AggregateException(code);
                }

                foreach (var item in adds)
                {
                    if (item.RoomCode.Contains('|'))
                    {
                        string[] roomCodes = item.RoomCode.Split('|');
                        for (int i = 0; i < roomCodes.Length; i++)
                        {
                            if (!String.IsNullOrWhiteSpace(roomCodes[i]))
                            {
                                PacsAddress newRoom = new PacsAddress();
                                newRoom.Address = item.Address;
                                newRoom.Port = item.Port;
                                newRoom.RoomCode = roomCodes[i].Trim();
                                newRoom.CloudInfo = item.CloudInfo;
                                result.Add(newRoom);
                            }
                        }
                    }
                    else
                    {
                        result.Add(item);
                    }
                }

                //result.AddRange(adds);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new List<PacsAddress>();
            }
            return result;
        }

        private static PacsApiInfo GetPacsApiInfo(string code)
        {
            PacsApiInfo result = new PacsApiInfo();
            try
            {
                string value = ConfigUtil.GetStrConfig(code);
                if (!String.IsNullOrWhiteSpace(value))
                {
                    string[] detail = value.Split('|');
                    result.AppCode = detail.Length > 0 ? detail[0] : "";
                    result.Order = detail.Length > 1 ? detail[1] : "";
                    result.Delete = detail.Length > 2 ? detail[2] : "";
                    result.PatientInfo = detail.Length > 3 ? detail[3] : "";
                    result.SendResult = detail.Length > 4 ? detail[4] : "";
                    if (detail.Length > 5)
                    {
                        List<string> ext = new List<string>();
                        for (int i = 5; i < detail.Length; i++)
                        {
                            if (!String.IsNullOrWhiteSpace(detail[i]))
                            {
                                ext.Add(detail[i]);
                            }
                        }
                        result.Extend = string.Join("|", ext);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static string patientCodePrefix;
        public static string PATIENT_CODE_PREFIX
        {
            get
            {
                if (String.IsNullOrEmpty(patientCodePrefix))
                {
                    patientCodePrefix = ConfigUtil.GetStrConfig(PATIENT_CODE_PREFIX_CFG);
                }
                return patientCodePrefix;
            }
            set
            {
                patientCodePrefix = value;
            }
        }

        private static DescriptionDetail DescriptionDetail;
        public static DescriptionDetail PROCESS_DESCRIPTION
        {
            get
            {
                if (DescriptionDetail == null)
                {
                    var cfgValue = ConfigUtil.GetStrConfig(PROCESS_DESCRIPTION_CFG);
                    if (!String.IsNullOrWhiteSpace(cfgValue))
                    {
                        DescriptionDetail = Newtonsoft.Json.JsonConvert.DeserializeObject<DescriptionDetail>(cfgValue);
                    }
                }
                return DescriptionDetail;
            }
        }

        private static int? excuteRoomOption;
        public static int PACS_EXCUTE_ROOM_OPTION
        {
            get
            {
                if (!excuteRoomOption.HasValue)
                {
                    excuteRoomOption = ConfigUtil.GetIntConfig(EXECUTE_ROOM_OPTION_CODE_CFG);
                }
                return excuteRoomOption.Value;
            }
        }

        private static bool? isAllowRequestRoom;
        public static bool IS_ALLOW_REQUEST_ROOM
        {
            get
            {
                if (!isAllowRequestRoom.HasValue)
                {
                    isAllowRequestRoom = ConfigUtil.GetIntConfig(REQUEST_ROOM_OPTION_CFG) == 1;
                }
                return isAllowRequestRoom.Value;
            }
        }

        private static string wcfAddress;
        public static string WCF_ADDRESS
        {
            get
            {
                if (String.IsNullOrEmpty(wcfAddress))
                {
                    wcfAddress = ConfigUtil.GetStrConfig(WCF_ADDRESS_CFG);
                }
                return wcfAddress;
            }
        }

        private static PatientInfoUpdateOption? patientInfoUpdateOption;
        public static PatientInfoUpdateOption PATIENT_INFO_UPDATE_OPTION
        {
            get
            {
                if (!patientInfoUpdateOption.HasValue)
                {
                    patientInfoUpdateOption = (PatientInfoUpdateOption)ConfigUtil.GetIntConfig(PATIENT_INFO_UPDATE_OPTION_CFG);
                }
                return patientInfoUpdateOption.Value;
            }
        }

        private static PacsApiInfo apiInfo;
        public static PacsApiInfo PACS_API_INFO
        {
            get
            {
                if (apiInfo == null)
                {
                    apiInfo = GetPacsApiInfo(API_INFORMATION_CFG);
                }
                return apiInfo;
            }
        }

        private static CarestreamInfo carestreamInfo;
        internal static CarestreamInfo CARESTREAM_INFO
        {
            get
            {
                if (carestreamInfo == null)
                {
                    carestreamInfo = GetCarestreamInfo(CARESTREAM_CONNECT_INFO_CFG);
                }
                return carestreamInfo;
            }
        }

        private static CarestreamInfo GetCarestreamInfo(string code)
        {
            try
            {
                string value = ConfigUtil.GetStrConfig(code);
                if (String.IsNullOrWhiteSpace(value))
                {
                    LogSystem.Warn("Chua cau hinh " + code);
                    return null;
                }
                return Newtonsoft.Json.JsonConvert.DeserializeObject<CarestreamInfo>(value);
            }
            catch (Exception ex)
            {
                //khong nem exception de khong lam chet tien trinh gui PACS;
                //ben goi tu kiem tra null truoc khi dung
                LogSystem.Error("Loi doc cau hinh " + code, ex);
                return null;
            }
        }

        private static MOS.PACS.Fhir.FhirInstructionNoteOption? instructionNoteOption;
        /// <summary>
        /// Noi dat ghi chu chi dinh (HIS_SERE_SERV_EXT.INSTRUCTION_NOTE) trong ban tin FHIR gui sang PACS.
        ///
        /// khong cau hinh / khac 1 : gui rieng o serviceRequest.note (nhu cu)
        /// = 1 : ghep vao cuoi serviceRequest.reasonCode[0].text, khong gui note
        ///
        /// Chi anh huong PACS chuan FHIR (PACS_BACH_KHOA).
        /// </summary>
        public static MOS.PACS.Fhir.FhirInstructionNoteOption INSTRUCTION_NOTE_OPTION
        {
            get
            {
                if (!instructionNoteOption.HasValue)
                {
                    instructionNoteOption = ParseInstructionNoteOption(ConfigUtil.GetIntConfig(INSTRUCTION_NOTE_OPTION_CFG));
                }
                return instructionNoteOption.Value;
            }
        }

        /// <summary>
        /// Gia tri la khong hop le thi ve mac dinh NOTE_ELEMENT de khong doi hanh vi dang chay
        /// </summary>
        private static MOS.PACS.Fhir.FhirInstructionNoteOption ParseInstructionNoteOption(int value)
        {
            return value == (int)MOS.PACS.Fhir.FhirInstructionNoteOption.REASON_CODE_TEXT
                ? MOS.PACS.Fhir.FhirInstructionNoteOption.REASON_CODE_TEXT
                : MOS.PACS.Fhir.FhirInstructionNoteOption.NOTE_ELEMENT;
        }

        private static PacsServiceTimeOption? serviceTimeOption;
        /// <summary>
        /// Khi PACS tra ket qua ve thi xu ly thoi gian bat dau / ket thuc / doc ket qua nhu the nao.
        ///
        /// khong cau hinh / khac 1 : PACS gui moc nao thi ghi de moc do len gia tri HIS dang co
        ///                           (mac dinh, hanh vi goc, xu ly viec 55784)
        /// = 1 : HIS dang co gia tri thi giu nguyen, trong moi nhan cua PACS (hanh vi viec 3061-51474)
        ///
        /// Chi anh huong hai cua nhan ket qua: api/HisPacsServiceReq/UpdateResult (dung chung voi
        /// UpdateResultHl7) va tien trinh doc ket qua FHIR. Ghi chu (NOTE) KHONG chiu anh huong,
        /// luon giu cua HIS.
        /// </summary>
        public static PacsServiceTimeOption SERVICE_TIME_OPTION
        {
            get
            {
                if (!serviceTimeOption.HasValue)
                {
                    serviceTimeOption = ParseServiceTimeOption(ConfigUtil.GetIntConfig(SERVICE_TIME_OPTION_CFG));
                }
                return serviceTimeOption.Value;
            }
        }

        /// <summary>
        /// Gia tri khong hop le thi ve mac dinh TAKE_FROM_PACS
        /// </summary>
        private static PacsServiceTimeOption ParseServiceTimeOption(int value)
        {
            return value == (int)PacsServiceTimeOption.KEEP_HIS
                ? PacsServiceTimeOption.KEEP_HIS
                : PacsServiceTimeOption.TAKE_FROM_PACS;
        }

        private static bool? sendWhenChangeStatus;
        public static bool SEND_WHEN_CHANGE_STATUS
        {
            get
            {
                if (!sendWhenChangeStatus.HasValue)
                {
                    sendWhenChangeStatus = ConfigUtil.GetIntConfig(SEND_WHEN_CHANGE_STATUS_CFG) == 1;
                }
                return sendWhenChangeStatus.Value;
            }
        }

        private static MedilinkHL7.SDK.SendSANCY.VersionV2? libraryHL7Version;
        public static MedilinkHL7.SDK.SendSANCY.VersionV2 LIBRARY_HL7_VERSION
        {
            get
            {
                if (libraryHL7Version == null)
                {
                    switch (PACS_HL7_VERSION)
                    {
                        case PacsHL7Version.V231:
                            libraryHL7Version = MedilinkHL7.SDK.SendSANCY.VersionV2.V231;
                            break;
                        case PacsHL7Version.V24:
                            libraryHL7Version = MedilinkHL7.SDK.SendSANCY.VersionV2.V24;
                            break;
                        case PacsHL7Version.V27:
                            libraryHL7Version = MedilinkHL7.SDK.SendSANCY.VersionV2.V27;
                            break;
                        case PacsHL7Version.V231V:
                            libraryHL7Version = MedilinkHL7.SDK.SendSANCY.VersionV2.V231;
                            break;
                        default:
                            libraryHL7Version = MedilinkHL7.SDK.SendSANCY.VersionV2.V24;
                            break;
                    }
                }
                return libraryHL7Version.Value;
            }
        }

        public static void Reload()
        {
            var integrateOption = ConfigUtil.GetIntConfig(PACS_INTEGRATE_OPTION_CFG);

            var descriptionProcess = ConfigUtil.GetStrConfig(PROCESS_DESCRIPTION_CFG);
            if (!String.IsNullOrWhiteSpace(descriptionProcess))
            {
                DescriptionDetail = Newtonsoft.Json.JsonConvert.DeserializeObject<DescriptionDetail>(descriptionProcess);
            }

            var address = GetAddress(PACS_ADDRESS_CFG);
            pacsIntegrateOption = integrateOption;
            pacsAddress = address;            
            pacsFileAddresses = PacsCFG.ParseFileAddress(PACS_ADDRESS_FILE_CFG);
            connectionType = (PacsConnectionType)ConfigUtil.GetIntConfig(CONNECTION_TYPE_CFG);
            pacsHL7Version = (PacsHL7Version)ConfigUtil.GetIntConfig(HL7VERSION_CFG);
            fhirConnectInfo = ConfigUtil.GetStrConfig(FHIR_CONNECT_INFO_CFG);
            patientCodePrefix = ConfigUtil.GetStrConfig(PATIENT_CODE_PREFIX_CFG);
            requestUserInfoOption = (PacsRequestUserInfoOption)ConfigUtil.GetIntConfig(REQUEST_USER_INFO_OPTION_CFG);
            isSetBranchCode = ConfigUtil.GetIntConfig(IS_SET_BRANCH_CODE_CFG) == 1;
            excuteRoomOption = ConfigUtil.GetIntConfig(EXECUTE_ROOM_OPTION_CODE_CFG);
            isAllowRequestRoom = ConfigUtil.GetIntConfig(REQUEST_ROOM_OPTION_CFG) == 1;
            isSetBranchCodeByMediOrgCode = ConfigUtil.GetIntConfig(IS_SET_BRANCH_CODE_CFG) == 2;
            wcfAddress = ConfigUtil.GetStrConfig(WCF_ADDRESS_CFG);
            patientInfoUpdateOption = (PatientInfoUpdateOption)ConfigUtil.GetIntConfig(PATIENT_INFO_UPDATE_OPTION_CFG);
            sendWhenChangeStatus = ConfigUtil.GetIntConfig(SEND_WHEN_CHANGE_STATUS_CFG) == 1;
            instructionNoteOption = ParseInstructionNoteOption(ConfigUtil.GetIntConfig(INSTRUCTION_NOTE_OPTION_CFG));
            serviceTimeOption = ParseServiceTimeOption(ConfigUtil.GetIntConfig(SERVICE_TIME_OPTION_CFG));
            apiInfo = GetPacsApiInfo(API_INFORMATION_CFG);
            carestreamInfo = GetCarestreamInfo(CARESTREAM_CONNECT_INFO_CFG);
            libraryHL7Version = null;
        }
    }
}
