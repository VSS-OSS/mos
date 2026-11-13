using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.CreateByOutStockPres
{
    /// <summary>
    /// Dang ky ma QR voi ngan hang cho yeu cau thanh toan cua don thuoc mua ngoai.
    ///
    /// VI SAO PHAI CO BUOC NAY: ngan hang chay hai nhip - goi Inquiry hoi hoa don truoc,
    /// roi moi goi Payment. Nhip dau tu choi neu HIS_TRANS_REQ.QR_TIME rong.
    /// Ma QR_TIME chi duoc ghi khi goi nghiep vu dang ky (QrPaymentGenerate).
    ///
    /// Thu vien in don thuoc KHONG goi buoc nay - no chi doc cau hinh va doc phieu roi
    /// de mau in tu ve ma. Chi man tao ma QR vien phi moi goi, qua
    /// HIS.Desktop.Common.BankQrCode/QrCodeProcessor. Vi vay luong don thuoc phai tu dang ky,
    /// va dat o may chu de plugin ke don khong phai biet chuyen ngan hang.
    ///
    /// KHONG rang buoc ngan hang nao: ngan hang va thong tin ket noi deu lay tu cau hinh
    /// (QR_CONFIG_JSON cua phong, hoac nhom khoa HIS.Desktop.Plugins.PaymentQrCode.*Info),
    /// nen doi ngan hang chi can doi cau hinh.
    /// </summary>
    class OutStockPresQrGenerator : BusinessBase
    {
        private const string PAYMENT_QRCODE_CFG_PREFIX = "HIS.Desktop.Plugins.PaymentQrCode";

        /// <summary>
        /// Danh sach ma ngan hang, dung de suy ma tu ten khoa cau hinh.
        /// Xep BANK_VPBank_STR ("VPB") va cac ma ngan truoc de khong bi ma dai trum mat.
        /// </summary>
        private static readonly List<string> BANK_CODEs = new List<string>()
        {
            BankUtil.BANK_MBB_STR,
            BankUtil.BANK_VCB_STR,
            BankUtil.BANK_CTG_STR,
            BankUtil.BANK_NAPAS_STR,
            BankUtil.BANK_SHB_STR,
            BankUtil.BANK_VPBank_STR,
            BankUtil.BANK_DLTW_STR,
            BankUtil.BANK_TCB_STR,
            BankUtil.BANK_BIDV_STR,
            BankUtil.BANK_PVCB_STR,
            BankUtil.BANK_LPBank_STR,
            BankUtil.BANK_Vietinbank_STR
        };

        internal OutStockPresQrGenerator(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Tra ve false neu khong dang ky duoc. Khi do nghiep vu goi phai huy luon yeu cau
        /// thanh toan - tho khong co ma QR con hon in ra mot ma ma nguoi benh quet vao khong tra duoc.
        /// </summary>
        internal bool Run(HIS_TRANS_REQ transReq, long reqRoomId)
        {
            try
            {
                string bank = null;
                string bankConfig = null;
                if (!this.ResolveBankConfig(reqRoomId, ref bank, ref bankConfig))
                {
                    return false;
                }

                MOS.TDO.QrPaymentGenerateTDO tdo = new MOS.TDO.QrPaymentGenerateTDO();
                tdo.TransReqId = transReq.ID;
                tdo.Bank = bank;
                tdo.BankConfig = bankConfig;

                HIS_TRANS_REQ updated = null;
                //setWorkPlaceInfo = false: luong may goi may, khong co phien dang nhap de doc chi nhanh
                if (!new QrPaymentGenerate(param).Run(tdo, false, ref updated))
                {
                    Inventec.Common.Logging.LogSystem.Warn(String.Format(
                        "Dang ky ma QR voi ngan hang that bai. BANK: {0}, TRANS_REQ_CODE: {1}",
                        bank, transReq.TRANS_REQ_CODE));
                    return false;
                }

                if (updated != null)
                {
                    transReq.QR_TEXT = updated.QR_TEXT;
                    transReq.QR_TIME = updated.QR_TIME;
                    transReq.BANK = updated.BANK;
                    transReq.ORDER_CODE = updated.ORDER_CODE;
                    transReq.MERCHANT_CODE = updated.MERCHANT_CODE;
                    transReq.TERMINAL_ID = updated.TERMINAL_ID;
                    transReq.REQUEST_ID = updated.REQUEST_ID;
                }

                Inventec.Common.Logging.LogSystem.Info(String.Format(
                    "Da dang ky ma QR cho don thuoc mua ngoai. BANK: {0}, TRANS_REQ_CODE: {1}",
                    bank, transReq.TRANS_REQ_CODE));

                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Xac dinh ngan hang va cau hinh ket noi, theo dung thu tu uu tien ma thu vien in
        /// dang dung: cau hinh rieng cua phong truoc, khong co thi lay nhom cau hinh chung.
        /// </summary>
        private bool ResolveBankConfig(long reqRoomId, ref string bank, ref string bankConfig)
        {
            V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == reqRoomId);
            if (room != null && !String.IsNullOrWhiteSpace(room.QR_CONFIG_JSON))
            {
                RoomQrConfig roomConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<RoomQrConfig>(room.QR_CONFIG_JSON);
                if (roomConfig != null
                    && !String.IsNullOrWhiteSpace(roomConfig.BANK)
                    && !String.IsNullOrWhiteSpace(roomConfig.VALUE))
                {
                    bank = roomConfig.BANK.Trim();
                    bankConfig = roomConfig.VALUE;
                    return true;
                }

                Inventec.Common.Logging.LogSystem.Warn(
                    "Cau hinh ma QR cua phong thieu thong tin ngan hang. ROOM_ID: " + reqRoomId);
            }

            List<HIS_CONFIG> configs = Loader.CONFIGs
                .Where(o => o.KEY != null
                    && o.KEY.StartsWith(PAYMENT_QRCODE_CFG_PREFIX)
                    && o.KEY.Replace(" ", "").EndsWith("Info")
                    && !String.IsNullOrWhiteSpace(o.VALUE))
                .ToList();

            if (configs.Count == 0)
            {
                Inventec.Common.Logging.LogSystem.Warn(
                    "Chua khai bao cau hinh ngan hang cho ma QR (" + PAYMENT_QRCODE_CFG_PREFIX + ".*Info).");
                return false;
            }

            if (configs.Count > 1)
            {
                //Nhieu ngan hang cung khai thi khong the tu doan. Phong ke don phai khai QR_CONFIG_JSON
                //de chi ro dung mot ngan hang - giong cach thu vien in dang lam.
                Inventec.Common.Logging.LogSystem.Warn(String.Format(
                    "Co {0} cau hinh ngan hang cho ma QR nhung phong {1} chua khai QR_CONFIG_JSON nen khong xac dinh duoc dung ngan hang nao. Cac khoa: {2}",
                    configs.Count, reqRoomId, String.Join(", ", configs.Select(o => o.KEY))));
                return false;
            }

            bank = this.GetBankCode(configs[0].KEY);
            if (String.IsNullOrWhiteSpace(bank))
            {
                Inventec.Common.Logging.LogSystem.Warn(
                    "Khong suy duoc ma ngan hang tu khoa cau hinh: " + configs[0].KEY);
                return false;
            }

            bankConfig = configs[0].VALUE;
            return true;
        }

        private string GetBankCode(string configKey)
        {
            string key = configKey.Replace(" ", "");
            return BANK_CODEs.FirstOrDefault(o => key.IndexOf("." + o + "Info", StringComparison.OrdinalIgnoreCase) > -1);
        }

        /// <summary>
        /// Cau hinh ma QR khai rieng tren phong: {"BANK":"VCB","VALUE":"{...}"}
        /// </summary>
        private class RoomQrConfig
        {
            public string BANK { get; set; }
            public string VALUE { get; set; }
        }
    }
}
