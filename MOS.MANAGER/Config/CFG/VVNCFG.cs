using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class VVNCFG
    {
        private static string CONFIG_VVN_INFO_CONNECT = System.Configuration.ConfigurationManager.AppSettings["MOS.MANAGER.CONFIG.VVN.INFO_CONNECT"];
        private const string VVN__USER_NAME_CFG = "MOS.VVN.USER_NAME";//Tài khoản kết nối
        private const string VVN__KEY_CFG = "MOS.VVN.KEY";//Key kết nối
        private const string VVN__FACE_RECOGNITION_ADDRESS_CFG = "MOS.VVN.FACE_RECOGNITION_ADDRESS";//Địa chỉ api nhận diện khuôn mặt
        private const string VVN__FACE_REGISTER_ADDRESS_CFG = "MOS.VVN.FACE_REGISTER_ADDRESS";//Địa chỉ api bổ sung ảnh vào kho dữ liệu
        private const string VVN__FACE_VERIFICATION_ADDRESS_CFG = "MOS.VVN.FACE_VERIFICATION_ADDRESS";//Địa chỉ api xác thực khuôn mặt

        private static string userName;
        public static string VVN__USER_NAME
        {
            get
            {
                if (String.IsNullOrWhiteSpace(userName))
                {
                    userName = ConfigUtil.GetStrConfig(VVN__USER_NAME_CFG);
                }
                return userName;
            }
        }
        private static string key;
        public static string VVN__KEY
        {
            get
            {
                if (String.IsNullOrWhiteSpace(key))
                {
                    key = ConfigUtil.GetStrConfig(VVN__KEY_CFG);
                }
                return key;
            }
        }
        private static string faceRecognitionAddress;
        public static string VVN__FACE_RECOGNITION_ADDRESS
        {
            get
            {
                if (String.IsNullOrWhiteSpace(faceRecognitionAddress))
                {
                    faceRecognitionAddress = ConfigUtil.GetStrConfig(VVN__FACE_RECOGNITION_ADDRESS_CFG);
                }
                return faceRecognitionAddress;
            }
        }
        private static string faceRegisterAddress;
        public static string VVN__FACE_REGISTER_ADDRESS
        {
            get
            {
                if (String.IsNullOrWhiteSpace(faceRegisterAddress))
                {
                    faceRegisterAddress = ConfigUtil.GetStrConfig(VVN__FACE_REGISTER_ADDRESS_CFG);
                }
                return faceRegisterAddress;
            }
        }
        private static string faceVerificationAddress;
        public static string VVN__FACE_VERIFICATION_ADDRESS
        {
            get
            {
                if (String.IsNullOrWhiteSpace(faceVerificationAddress))
                {
                    faceVerificationAddress = ConfigUtil.GetStrConfig(VVN__FACE_VERIFICATION_ADDRESS_CFG);
                }
                return faceVerificationAddress;
            }
        }
        private static VvnInfoConnect infoConnect;
        internal static VvnInfoConnect INFO_CONNECT
        {
            get
            {
                if (infoConnect == null)
                {
                    infoConnect = GetInfoConnect();
                }
                return infoConnect;
            }
            set
            {
                infoConnect = value;
            }
        }

        private static VvnInfoConnect GetInfoConnect()
        {
            VvnInfoConnect result = new VvnInfoConnect();
            try
            {
                if (String.IsNullOrWhiteSpace(CONFIG_VVN_INFO_CONNECT))
                {
                    throw new ArgumentNullException("CONFIG_VVN_INFO_CONNECT");
                }

                List<string> list = CONFIG_VVN_INFO_CONNECT.Split('|').ToList();
                if (list == null || list.Count < 3)
                {
                    throw new ArgumentNullException("Cau Hinh VVN CONNECT INFO thieu thong tin");
                }

                result.User = list[0];
                result.Key = list[1];
                result.RecognitionAddress = list[2];
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new VvnInfoConnect();
            }
            return result;
        }

        public static void Reload()
        {
            infoConnect = GetInfoConnect();
            userName = ConfigUtil.GetStrConfig(VVN__USER_NAME_CFG);
            key = ConfigUtil.GetStrConfig(VVN__KEY_CFG);
            faceRecognitionAddress = ConfigUtil.GetStrConfig(VVN__FACE_RECOGNITION_ADDRESS_CFG);
            faceRegisterAddress = ConfigUtil.GetStrConfig(VVN__FACE_REGISTER_ADDRESS_CFG);
            faceVerificationAddress = ConfigUtil.GetStrConfig(VVN__FACE_VERIFICATION_ADDRESS_CFG);
        }
    }

    class VvnInfoConnect
    {
        public string User { get; set; }
        public string Key { get; set; }
        public string RecognitionAddress { get; set; }
    }
}
