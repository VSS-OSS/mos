using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh quy trinh cung ung hang hoa (du tru kinh phi, duyet, dat hang theo nha cung cap)
    /// </summary>
    class HisAnticipateSupplyCFG
    {
        private const string MEDI_STOCK_CODES_CFG = "MOS.HIS_ANTICIPATE.SUPPLY.MEDI_STOCK_CODES";
        private const string PHARMACY_CONFIRM_MEDI_STOCK_CODES_CFG = "MOS.HIS_ANTICIPATE.SUPPLY.PHARMACY_CONFIRM_MEDI_STOCK_CODES";
        private const string ODD_MEDI_STOCK_CODES_CFG = "MOS.HIS_ANTICIPATE.SUPPLY.ODD_MEDI_STOCK_CODES";

        public const string CONTROL_CODE__APPROVE = "HIS000062";
        public const string CONTROL_CODE__PHARMACY_CONFIRM = "HIS000063";
        public const string CONTROL_CODE__ORDER = "HIS000064";
        public const string CONTROL_CODE__SEND_MAIL = "HIS000065";

        private static List<string> mediStockCodes;
        /// <summary>
        /// Ma cac kho chan di theo quy trinh cung ung. Rong = tat toan bo tinh nang
        /// </summary>
        internal static List<string> MEDI_STOCK_CODES
        {
            get
            {
                if (mediStockCodes == null)
                {
                    mediStockCodes = GetCodes(MEDI_STOCK_CODES_CFG);
                }
                return mediStockCodes;
            }
        }

        private static List<string> pharmacyConfirmMediStockCodes;
        /// <summary>
        /// Ma cac kho ma phieu du tru phai qua Duoc xac nhan truoc ke toan (kho hoa chat xet nghiem)
        /// </summary>
        internal static List<string> PHARMACY_CONFIRM_MEDI_STOCK_CODES
        {
            get
            {
                if (pharmacyConfirmMediStockCodes == null)
                {
                    pharmacyConfirmMediStockCodes = GetCodes(PHARMACY_CONFIRM_MEDI_STOCK_CODES_CFG);
                }
                return pharmacyConfirmMediStockCodes;
            }
        }

        private static List<string> oddMediStockCodes;
        /// <summary>
        /// Ma cac kho le (kho cap phat noi tru/ngoai tru) dung cho so xuat tham khao va cong vao ton tham khao
        /// </summary>
        internal static List<string> ODD_MEDI_STOCK_CODES
        {
            get
            {
                if (oddMediStockCodes == null)
                {
                    oddMediStockCodes = GetCodes(ODD_MEDI_STOCK_CODES_CFG);
                }
                return oddMediStockCodes;
            }
        }

        /// <summary>
        /// Id cac kho trong pham vi; doi tu ma theo danh muc kho moi lan goi de khong phu thuoc thu tu nap lai cau hinh
        /// </summary>
        internal static List<long> MEDI_STOCK_IDS
        {
            get
            {
                return ToMediStockIds(MEDI_STOCK_CODES);
            }
        }

        internal static List<long> PHARMACY_CONFIRM_MEDI_STOCK_IDS
        {
            get
            {
                return ToMediStockIds(PHARMACY_CONFIRM_MEDI_STOCK_CODES);
            }
        }

        internal static List<long> ODD_MEDI_STOCK_IDS
        {
            get
            {
                return ToMediStockIds(ODD_MEDI_STOCK_CODES);
            }
        }

        private static List<string> GetCodes(string key)
        {
            List<string> result = new List<string>();
            try
            {
                List<string> codes = ConfigUtil.GetStrConfigs(key);
                if (codes != null)
                {
                    result = codes.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static List<long> ToMediStockIds(List<string> codes)
        {
            if (codes == null || codes.Count == 0 || HisMediStockCFG.DATA == null)
            {
                return new List<long>();
            }
            return HisMediStockCFG.DATA.Where(o => codes.Contains(o.MEDI_STOCK_CODE)).Select(o => o.ID).ToList();
        }

        public static void Reload()
        {
            mediStockCodes = GetCodes(MEDI_STOCK_CODES_CFG);
            pharmacyConfirmMediStockCodes = GetCodes(PHARMACY_CONFIRM_MEDI_STOCK_CODES_CFG);
            oddMediStockCodes = GetCodes(ODD_MEDI_STOCK_CODES_CFG);
        }
    }
}
