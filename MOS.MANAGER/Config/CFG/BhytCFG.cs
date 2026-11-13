using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config.CFG
{
    class BhytCFG
    {
        private const string CHECK_HEIN_CARD_BHXH__ADDRESS_CFG = "HIS.CHECK_HEIN_CARD.BHXH__ADDRESS";
        private const string CHECK_HEIN_CARD_BHXH__API_CFG = "HIS.CHECK_HEIN_CARD.BHXH__API";
        private const string CHECK_HEIN_CARD_BHXH__ACCOUNT_CFG = "HIS.CHECK_HEIN_CARD.BHXH.LOGIN.USER_PASS";
        private const string CHECK_HEIN_CARD_BHXH__ADDRESS__OPTION_CFG = "HIS.CHECK_HEIN_CARD.BHXH__ADDRESS__OPTION";

        internal static string CHECK_HEIN_CARD_BHXH__hoTenCb = ConfigurationSettings.AppSettings["MOS.MANAGER.BhytCFG.hoTenCb"];
        internal static string CHECK_HEIN_CARD_BHXH__cccdCb = ConfigurationSettings.AppSettings["MOS.MANAGER.BhytCFG.cccdCb"];

        private static string checkHeinCardBhxhAddress;
        public static string CHECK_HEIN_CARD_BHXH__ADDRESS
        {
            get
            {
                if (checkHeinCardBhxhAddress == null)
                {
                    checkHeinCardBhxhAddress = ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__ADDRESS_CFG);
                }

                return checkHeinCardBhxhAddress;
            }
        }

        private static long? checkHeinCardBhxhAddressOption;
        public static long CHECK_HEIN_CARD_BHXH__ADDRESS__OPTION
        {
            get
            {
                if (!checkHeinCardBhxhAddressOption.HasValue)
                {
                    checkHeinCardBhxhAddressOption = ConfigUtil.GetLongConfig(CHECK_HEIN_CARD_BHXH__ADDRESS__OPTION_CFG);
                }

                return checkHeinCardBhxhAddressOption.Value;
            }
        }

        private static string checkHeinCardBhxhApi;
        public static string CHECK_HEIN_CARD_BHXH__API
        {
            get
            {
                if (checkHeinCardBhxhApi == null)
                {
                    checkHeinCardBhxhApi = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API_CFG), 0, '|');
                }

                return checkHeinCardBhxhApi;
            }
        }

        private static string checkHeinCardBhxhUsername;
        public static string CHECK_HEIN_CARD_BHXH__USERNAME
        {
            get
            {
                if (checkHeinCardBhxhUsername == null)
                {
                    checkHeinCardBhxhUsername = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__ACCOUNT_CFG), 0, ':');
                }

                return checkHeinCardBhxhUsername;
            }
        }

        private static string checkHeinCardBhxhPass;
        public static string CHECK_HEIN_CARD_BHXH__PASS
        {
            get
            {
                if (checkHeinCardBhxhPass == null)
                {
                    checkHeinCardBhxhPass = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__ACCOUNT_CFG), 1, ':');
                }

                return checkHeinCardBhxhPass;
            }
        }

        private static string checkHeinCardBhxhOfficername;
        public static string CHECK_HEIN_CARD_BHXH__OFFICERNAME
        {
            get
            {
                if (checkHeinCardBhxhOfficername == null)
                {
                    checkHeinCardBhxhOfficername = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API_CFG), 1, '|');
                }

                return checkHeinCardBhxhOfficername;
            }
        }

        private static string checkHeinCardBhxhCccdofficer;
        public static string CHECK_HEIN_CARD_BHXH__CCCDOFFICER
        {
            get
            {
                if (checkHeinCardBhxhCccdofficer == null)
                {
                    checkHeinCardBhxhCccdofficer = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API_CFG), 2, '|');
                }

                return checkHeinCardBhxhCccdofficer;
            }
        }

        private static string checkHeinHistoryKCB;
        public static string CHECK_HEIN_HISTORY_KCB
        {
            get
            {
                if (checkHeinHistoryKCB == null)
                {
                    checkHeinHistoryKCB = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API_CFG), 3, '|');
                }

                return checkHeinHistoryKCB;
            }
        }

        private static string Get(string value, int index, char splitChar)
        {
            string result = "";
            try
            {
                if (!String.IsNullOrEmpty(value))
                {
                    var data = value.Split(splitChar);
                    if (data != null && data.Length >= index)
                    {
                        result = data[index].Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                result = "";
            }
            return result;
        }

        public static void Reload()
        {
            checkHeinCardBhxhAddress = ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__ADDRESS_CFG);
            checkHeinCardBhxhApi = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API_CFG), 0, '|');
            checkHeinCardBhxhOfficername = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API), 1, '|');
            checkHeinCardBhxhCccdofficer = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API), 2, '|');
            checkHeinHistoryKCB = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__API), 3, '|');
            checkHeinCardBhxhUsername = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__ACCOUNT_CFG), 0, ':');
            checkHeinCardBhxhPass = Get(ConfigUtil.GetStrConfig(CHECK_HEIN_CARD_BHXH__ACCOUNT_CFG), 1, ':');
            checkHeinCardBhxhAddressOption = ConfigUtil.GetLongConfig(CHECK_HEIN_CARD_BHXH__ADDRESS__OPTION_CFG);
        }
    }
}
