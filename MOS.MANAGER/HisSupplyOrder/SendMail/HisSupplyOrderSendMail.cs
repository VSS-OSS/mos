using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// May chu thu gui don dat hang, doc tu 1 khoa MOS.SupplyOrder.SendMail trong Web.config cua MOS
    /// (khong de o HIS_CONFIG vi may tram tai ca bang cau hinh ve). Cung dinh dang khoa SAR.SendMail de trien khai chep dung lai:
    /// Bat/tat | Nguong tep dinh kem (MB) | May chu thu | Cong | Ma hoa ket noi | Hop thu gui | Ten hien thi | Mat khau
    /// vd: 1|10|smtp.gmail.com|587|1|hopthu@example.com|Khoa Duoc|matkhau. Mat khau dat cuoi de duoc phep chua dau |
    /// </summary>
    static class SupplyOrderMailConfig
    {
        private const string SEND_MAIL_KEY = "MOS.SupplyOrder.SendMail";
        private const long DEFAULT_MAX_ATTACH_SIZE_MB = 10;

        internal static bool IsEnable { get { return GetField(0) == "1"; } }

        internal static long MaxAttachSizeInMb
        {
            get
            {
                long parsed;
                string value = GetField(1);
                return !String.IsNullOrWhiteSpace(value) && long.TryParse(value, out parsed) && parsed > 0 ? parsed : DEFAULT_MAX_ATTACH_SIZE_MB;
            }
        }

        internal static string SmtpHost { get { return GetField(2); } }

        internal static int SmtpPort
        {
            get
            {
                int port;
                return int.TryParse(GetField(3), out port) ? port : 0;
            }
        }

        internal static bool SmtpEnableSsl { get { return GetField(4) == "1"; } }

        internal static string SmtpUserName { get { return GetField(5); } }

        internal static string SmtpDisplayName { get { return GetField(6); } }

        internal static string SmtpPassword { get { return GetField(7); } }

        internal static bool IsConfigured
        {
            get
            {
                return IsEnable && !String.IsNullOrWhiteSpace(SmtpHost) && SmtpPort > 0 && !String.IsNullOrWhiteSpace(SmtpUserName);
            }
        }

        private static string GetField(int index)
        {
            string value = ConfigurationManager.AppSettings[SEND_MAIL_KEY];
            if (value == null)
            {
                return null;
            }
            string[] fields = value.Split(new char[] { '|' }, 8);
            return index < fields.Length ? fields[index].Trim() : null;
        }
    }

    /// <summary>
    /// Gui email don dat hang cho NCC (api/HisSupplyOrder/SendMail). Khong tac dong trang thai don, khong tac dong luong (BR11, K06).
    /// Don -> trang thai thu Dang gui, gui qua may chu thu cau hinh, roi ghi Thanh cong / Loi kem thoi diem, nguoi nhan, loi.
    /// Khong ghi mat khau hoac noi dung dinh kem vao nhat ky.
    /// </summary>
    class HisSupplyOrderSendMail : BusinessBase
    {
        internal HisSupplyOrderSendMail()
            : base()
        {
        }

        internal HisSupplyOrderSendMail(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupplyOrderSendMailSDO data, ref HisSupplyOrderResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPLY_ORDER raw = null;
                List<MailAddress> toList = null;
                List<MailAddress> ccList = null;
                byte[] attachment = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.VerifyOrder(data, ref raw);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.MEDI_STOCK_ID);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__SEND_MAIL, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenGuiThu);
                valid = valid && this.CheckContent(data, ref toList, ref ccList, ref attachment);
                valid = valid && this.CheckMailServer();
                if (valid)
                {
                    string toText = String.Join(", ", toList.Select(o => o.Address));
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    if (!this.UpdateMailStt(raw.ID, HisSupplyOrderUtil.MAIL_STT__DANG_GUI, now, toText, null, loginname, true))
                    {
                        HisSupplyOrderUtil.SetMessageWhenFail(param, new List<HIS_SUPPLY_ORDER> { raw }, "Gui thu");
                        return false;
                    }

                    string error = this.Send(data, toList, ccList, attachment);
                    bool isSuccess = error == null;
                    long doneTime = Inventec.Common.DateTime.Get.Now().Value;
                    if (!this.UpdateMailStt(raw.ID, isSuccess ? HisSupplyOrderUtil.MAIL_STT__THANH_CONG : HisSupplyOrderUtil.MAIL_STT__LOI, doneTime, toText, error, loginname, false))
                    {
                        LogSystem.Warn("Cap nhat trang thai thu don dat hang that bai. ID: " + raw.ID);
                    }

                    new EventLogGenerator(EventLog.Enum.HisSupplyOrder_GuiThu, raw.SUPPLY_ORDER_CODE, toText,
                        isSuccess ? "Thành công" : ("Lỗi: " + error)).Run();

                    List<HisSupplyOrderResultSDO> results = HisSupplyOrderUtil.GetResults(new List<long> { raw.ID });
                    resultData = results.Count > 0 ? results[0] : null;
                    if (isSuccess)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_GuiThuThanhCong, raw.SUPPLY_ORDER_CODE, toText);
                    }
                    else
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_GuiThuThatBai, raw.SUPPLY_ORDER_CODE, error);
                    }
                    result = isSuccess;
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

        private bool VerifyOrder(HisSupplyOrderSendMailSDO data, ref HIS_SUPPLY_ORDER raw)
        {
            raw = new HisSupplyOrderGet().GetById(data.OrderId);
            if (raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            if (raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__DA_DAT)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongODaXacNhanDat, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            return true;
        }

        private bool CheckContent(HisSupplyOrderSendMailSDO data, ref List<MailAddress> toList, ref List<MailAddress> ccList, ref byte[] attachment)
        {
            if (String.IsNullOrWhiteSpace(data.ToEmail))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaNhapNguoiNhan);
                return false;
            }
            if (!this.ParseAddresses(data.ToEmail, ref toList) || !this.ParseAddresses(data.CcEmail, ref ccList))
            {
                return false;
            }
            if (toList.Count == 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaNhapNguoiNhan);
                return false;
            }
            if (Encoding.UTF8.GetByteCount(String.Join(", ", toList.Select(o => o.Address))) > HisSupplyOrderUtil.MAX_BYTE__MAIL_TO)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DanhSachNguoiNhanQuaDai, HisSupplyOrderUtil.MAX_BYTE__MAIL_TO.ToString());
                return false;
            }
            if (String.IsNullOrWhiteSpace(data.Subject) || String.IsNullOrWhiteSpace(data.Body))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaNhapTieuDeNoiDung);
                return false;
            }
            if (!String.IsNullOrWhiteSpace(data.AttachmentBase64))
            {
                try
                {
                    attachment = Convert.FromBase64String(data.AttachmentBase64);
                }
                catch (FormatException)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_TepDinhKemKhongHopLe);
                    return false;
                }
                if (attachment.LongLength > SupplyOrderMailConfig.MaxAttachSizeInMb * 1024 * 1024)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_TepDinhKemVuotDungLuong, SupplyOrderMailConfig.MaxAttachSizeInMb.ToString());
                    return false;
                }
                if (String.IsNullOrWhiteSpace(data.AttachmentName))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_TepDinhKemKhongHopLe);
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Danh sach dia chi cach nhau dau phay hoac cham phay; bo trung
        /// </summary>
        private bool ParseAddresses(string text, ref List<MailAddress> list)
        {
            list = new List<MailAddress>();
            if (String.IsNullOrWhiteSpace(text))
            {
                return true;
            }
            foreach (string s in text.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(o => o.Trim()).Where(o => o.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    MailAddress a = new MailAddress(s);
                    if (a.Address != s)
                    {
                        throw new FormatException();
                    }
                    list.Add(a);
                }
                catch (FormatException)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_EmailKhongHopLe, s);
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Chua khai may chu thu: bao loi, khong doi trang thai thu
        /// </summary>
        private bool CheckMailServer()
        {
            if (!SupplyOrderMailConfig.IsConfigured)
            {
                LogSystem.Warn("Khoa MOS.SupplyOrder.SendMail trong Web.config chua bat hoac chua khai bao du may chu thu, cong, hop thu gui.");
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaCauHinhMayChuGuiThu);
                return false;
            }
            return true;
        }

        private bool UpdateMailStt(long orderId, short mailStt, long time, string toText, string error, string loginname, bool isStart)
        {
            Dictionary<string, object> ps = new Dictionary<string, object>();
            List<string> sqls = new List<string>();
            sqls.Add("UPDATE HIS_SUPPLY_ORDER SET MAIL_STT = " + mailStt
                + ", LAST_MAIL_TIME = :" + SqlBind.AddP(ps, time)
                + ", LAST_MAIL_TO = :" + SqlBind.AddP(ps, toText)
                + ", LAST_MAIL_ERROR = :" + SqlBind.AddP(ps, error)
                + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                + " WHERE ID = :" + SqlBind.AddP(ps, orderId)
                + (isStart ? " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__DA_DAT : ""));
            sqls.Add(HisSupplyOrderUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
            return DAOWorker.SqlDAO.Execute(sqls, ps);
        }

        /// <summary>
        /// Gui 1 thu toi danh sach nguoi nhan. Tra ve null neu thanh cong, nguoc lai la mo ta loi may chu thu tra ve (khong chua thong tin dang nhap)
        /// </summary>
        private string Send(HisSupplyOrderSendMailSDO data, List<MailAddress> toList, List<MailAddress> ccList, byte[] attachment)
        {
            try
            {
                // Dich vu chay .NET 4.5 mac dinh chi bat TLS 1.0; may chu thu hien nay (vd Gmail) yeu cau TLS 1.2
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                using (SmtpClient client = new SmtpClient(SupplyOrderMailConfig.SmtpHost, SupplyOrderMailConfig.SmtpPort))
                using (MailMessage mail = new MailMessage())
                {
                    client.EnableSsl = SupplyOrderMailConfig.SmtpEnableSsl;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    if (!String.IsNullOrEmpty(SupplyOrderMailConfig.SmtpPassword))
                    {
                        client.Credentials = new NetworkCredential(SupplyOrderMailConfig.SmtpUserName, SupplyOrderMailConfig.SmtpPassword);
                    }
                    string displayName = SupplyOrderMailConfig.SmtpDisplayName;
                    mail.From = String.IsNullOrWhiteSpace(displayName)
                        ? new MailAddress(SupplyOrderMailConfig.SmtpUserName)
                        : new MailAddress(SupplyOrderMailConfig.SmtpUserName, displayName, Encoding.UTF8);
                    toList.ForEach(o => mail.To.Add(o));
                    ccList.ForEach(o => mail.CC.Add(o));
                    mail.Subject = data.Subject.Trim();
                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.Body = data.Body;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = false;
                    MemoryStream stream = null;
                    try
                    {
                        if (attachment != null)
                        {
                            stream = new MemoryStream(attachment);
                            Attachment a = new Attachment(stream, data.AttachmentName.Trim());
                            a.NameEncoding = Encoding.UTF8;
                            mail.Attachments.Add(a);
                        }
                        client.Send(mail);
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Dispose();
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                if (ex.InnerException != null && !String.IsNullOrWhiteSpace(ex.InnerException.Message))
                {
                    message += " " + ex.InnerException.Message;
                }
                LogSystem.Warn(String.Format("Gui email don dat hang that bai. ID={0}. {1}", data.OrderId, message));
                return HisAnticipateSupplyUtil.Cut(message, HisSupplyOrderUtil.MAX_BYTE__MAIL_ERROR / 4);
            }
        }
    }
}
