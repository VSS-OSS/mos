using Inventec.Common.Logging;
using Inventec.Common.WebApiClient;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor.LisRoche
{
    class SendFileAddress
    {
        public string Ip { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string SaveFolder { get; set; }
        public string ReadFolder { get; set; }
        public FileHandlerType FileHandlerType { get; set; }
    }

    class RocheSender : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = LisIntegrationErrorHelper.LisRoche;
        private const string API_TRANSFER = "/api/v1/transfer";
        private const string HEADLINE = "Gửi dữ liệu xét nghiệm sang LIS Roche thất bại";

        private bool isHl7Message;

        /// <summary>vCong 62522: đã đưa thông báo lỗi đã phân loại vào param trong lần gửi hiện tại</summary>
        private bool errorReported = false;

        internal RocheSender(CommonParam param, bool isHl7)
            : base(param)
        {
            this.isHl7Message = isHl7;
        }

        public bool Run(string dataCode, long? executeRoomId, string data)
        {
            bool result = false;
            this.errorReported = false;
            try
            {
                string roomCode = executeRoomId.HasValue ? HisExecuteRoomCFG.DATA.Where(o => o.ROOM_ID == executeRoomId).Select(o => o.EXECUTE_ROOM_CODE).FirstOrDefault() : null;

                if (LisRocheCFG.CONNECTION_TYPE == RocheConnectionType.FILE)
                {
                    result = this.FileSend(dataCode, roomCode, data, LisRocheCFG.FILE_FORMAT_ORDER_PREFIX);
                }
                else if (LisRocheCFG.CONNECTION_TYPE == RocheConnectionType.TCP_IP)
                {
                    result = this.TcpIpSend(roomCode, data);
                }
                else
                {
                    //vCong 62522: truoc day khong bao gi, chi tra ve false
                    IntegrationErrorUtil.Add(param, IntegrationErrorMessage.ConfigError(PARTNER,
                        HEADLINE + ": chưa cấu hình kiểu kết nối LIS Roche (MOS.LIS.ROCHE.CONNECTION_TYPE = 1: TCP/IP, 2: file)"));
                    this.errorReported = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE));
                }
            }
            return result;

        }

        private bool TcpIpSend(string roomCode, string data)
        {
            string rocheAddress = rocheAddress = LisRocheCFG.TCP_IP_ADDRESSES
                        .Where(o => o.RoomCode == roomCode)
                        .Select(o => o.Url).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(rocheAddress))
            {
                //vCong 62522: noi ro phong nao chua khai bao dia chi va khoa cau hinh
                IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChuaCauHinhDiaChiKetNoiLis, PARTNER,
                    !String.IsNullOrWhiteSpace(roomCode)
                        ? string.Format("Phòng xét nghiệm mã {0} chưa được khai báo địa chỉ kết nối LIS Roche trong cấu hình hệ thống MOS.LIS.ROCHE.ADDRESS.TCP_IP", roomCode)
                        : "Không xác định được địa chỉ kết nối LIS Roche: cấu hình hệ thống MOS.LIS.ROCHE.ADDRESS.TCP_IP khai báo theo mã phòng xét nghiệm nhưng dữ liệu gửi đi không gắn với phòng xét nghiệm nào");
                this.errorReported = true;
                return false;
            }
            else
            {
                ApiConsumer serviceConsumer = new ApiConsumer(rocheAddress, MOS.UTILITY.Constant.APPLICATION_CODE);

                Inventec.Core.ApiResultObject<string> ro = null;
                try
                {
                    ro = serviceConsumer.Post<Inventec.Core.ApiResultObject<string>>(API_TRANSFER, null, data);
                }
                catch (Exception ex)
                {
                    //vCong 62522: loi khi goi (mat ket noi, timeout, HTTP loi...) -> bao kem nguon loi, giu nguyen luong cu (nem tiep)
                    IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.FromCallException(ex, PARTNER,
                        LisIntegrationErrorHelper.JoinUrl(rocheAddress, API_TRANSFER), HEADLINE));
                    this.errorReported = true;
                    throw;
                }
                if (ro == null || !ro.Success)
                {
                    LogSystem.Error("Gui y/c xet nghiem sang Roche that bai. Ket qua gui sang RIS: " + LogUtil.TraceData("ro", ro));
                    IntegrationErrorUtil.Add(param, LisIntegrationErrorHelper.FromApiResult(ro, PARTNER, HEADLINE));
                    this.errorReported = true;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        private bool FileSend(string orderCode, string roomCode, string data, string fileNamePrefix)
        {
            List<LisRocheFileAddress> configData = this.isHl7Message ? LisRocheCFG.FILE_HL7_ADDRESSES : LisRocheCFG.FILE_ADDRESSES;

            var Addresses = configData.Where(o=> roomCode == null || o.RoomCode == roomCode).GroupBy(o => new
            {
                o.Ip,
                o.Password,
                o.ReadFolder,
                o.SaveFolder,
                o.User,
                o.FileHandlerType
            }).ToList();

            List<SendFileAddress> toSendAddresses = new List<SendFileAddress>();

            foreach (var itemGroup in Addresses)
            {
                SendFileAddress addr = new SendFileAddress();
                addr.Ip = itemGroup.First().Ip;
                addr.Password =itemGroup.First().Password;
                addr.ReadFolder = itemGroup.First().ReadFolder;
                addr.SaveFolder = itemGroup.First().SaveFolder;
                addr.User = itemGroup.First().User;
                addr.FileHandlerType = itemGroup.First().FileHandlerType;
                toSendAddresses.Add(addr);
            }

            if (toSendAddresses == null || toSendAddresses.Count == 0)
            {
                //vCong 62522: noi ro khoa cau hinh thu muc trao doi file voi LIS Roche
                string cfgKey = this.isHl7Message ? "MOS.LIS.ROCHE.ADDRESS.FILE_HL7" : "MOS.LIS.ROCHE.ADDRESS.FILE";
                IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChuaCauHinhDiaChiKetNoiLis, PARTNER,
                    !String.IsNullOrWhiteSpace(roomCode)
                        ? string.Format("Phòng xét nghiệm mã {0} chưa được khai báo thư mục trao đổi file với LIS Roche trong cấu hình hệ thống {1}", roomCode, cfgKey)
                        : string.Format("Chưa khai báo thư mục trao đổi file với LIS Roche trong cấu hình hệ thống {0}", cfgKey));
                this.errorReported = true;
                return false;
            }
            else
            {
                bool result = true;
                foreach (SendFileAddress address in toSendAddresses)
                {
                    string fileName = string.Format("{0}_{1}_{2}.dat", fileNamePrefix, orderCode, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                    if (!FileHandler.Write(address.Ip, address.User, address.Password, data, fileName, address.SaveFolder, address.FileHandlerType))
                    {
                        result = false;
                        LogSystem.Error("Luu file tich hop xet nghiem sang he thong LIS cua Roche that bai.");
                        //vCong 62522: FileHandler (MOS.UTILITY) nuot exception, chi tra ve false -> bao dia chi thu muc + huong kiem tra
                        IntegrationErrorUtil.Add(param, IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER,
                            "Ghi file chỉ định sang thư mục trao đổi với LIS Roche thất bại",
                            string.Format("Thư mục {0} trên máy {1} ({2}). Máy chủ HIS không đăng nhập hoặc không ghi được vào thư mục chia sẻ/FTP này: kiểm tra mạng tới máy {1}, tài khoản/mật khẩu khai báo trong cấu hình {3} và quyền ghi thư mục; nguyên nhân cụ thể xem log máy chủ HIS",
                                address.SaveFolder, address.Ip, address.FileHandlerType, this.isHl7Message ? "MOS.LIS.ROCHE.ADDRESS.FILE_HL7" : "MOS.LIS.ROCHE.ADDRESS.FILE")));
                        this.errorReported = true;
                    }
                }

                return result;
            }
        }
    }
}
