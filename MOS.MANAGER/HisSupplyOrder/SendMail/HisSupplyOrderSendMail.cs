using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisSupplyOrderDetail;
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
        //Gioi han 2 phut cho mot lan gui thu
        private const int SEND_TIMEOUT_MILLISECOND = 120000;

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
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_SUPPLY_ORDER raw = null;
                List<MailAddress> toList = null;
                List<MailAddress> ccList = null;
                byte[] attachment = null;
                bool isNewProcess = HisAnticipateSupplyCFG.IS_NEW_PROCESS;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.VerifyOrder(data, isNewProcess, ref raw);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.MEDI_STOCK_ID);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__SEND_MAIL, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenGuiThu);
                valid = valid && this.CheckContent(data, isNewProcess, ref toList, ref ccList, ref attachment);
                valid = valid && this.CheckMailServer();
                if (!valid)
                {
                    return false;
                }

                //Don nhap: gui mail dong thoi la xac nhan dat, phai qua het buoc kiem cua Xac nhan dat (gom quyen HIS000064)
                bool isDraft = isNewProcess && raw.SUPPLY_ORDER_STT == HisSupplyOrderUtil.STT__NHAP;
                HisSupplyOrderConfirm confirm = null;
                if (isDraft)
                {
                    confirm = new HisSupplyOrderConfirm(param);
                    HisSupplyOrderConfirmSDO confirmData = new HisSupplyOrderConfirmSDO();
                    confirmData.Orders = new List<HisSupplyOrderVersionSDO> { new HisSupplyOrderVersionSDO { OrderId = raw.ID, ModifyTime = raw.MODIFY_TIME ?? 0 } };
                    confirmData.IsOverWarningConfirmed = data.IsOverWarningConfirmed;
                    HisSupplyOrderConfirmResultSDO confirmResult = null;
                    if (!confirm.Check(confirmData, true, ref confirmResult))
                    {
                        //Chua gui thu, chua doi trang thai. Co canh bao dat vuot thi tra ve de may tram hoi lai
                        if (confirmResult != null && confirmResult.OverWarnings != null && confirmResult.OverWarnings.Count > 0)
                        {
                            resultData = new HisSupplyOrderResultSDO();
                            resultData.OverWarnings = confirmResult.OverWarnings;
                        }
                        return false;
                    }
                }

                string toText = String.Join(", ", toList.Select(o => o.Address));
                string ccText = ccList.Count > 0 ? String.Join(", ", ccList.Select(o => o.Address)) : null;
                string fromText = this.GetFromAddress(data, isNewProcess);
                long now = Inventec.Common.DateTime.Get.Now().Value;
                if (!this.UpdateMailStt(raw, isNewProcess, HisSupplyOrderUtil.MAIL_STT__DANG_GUI, now, toText, null, loginname, true))
                {
                    HisSupplyOrderUtil.SetMessageWhenFail(param, new List<HIS_SUPPLY_ORDER> { raw }, "Gui thu");
                    return false;
                }

                string error = this.Send(data, isNewProcess, toList, ccList, attachment);
                bool isSuccess = error == null;
                long doneTime = Inventec.Common.DateTime.Get.Now().Value;

                //Mot lan Execute: xac nhan dat (neu la don nhap va gui duoc) roi moi den trang thai thu
                bool saved = this.SaveAfterSend(raw, isNewProcess, isDraft, confirm, isSuccess, doneTime, toText, error, loginname);
                this.WriteMailLog(raw, isSuccess, doneTime, loginname, username, fromText, toText, ccText, data.Subject, error);

                if (isSuccess && isDraft && saved)
                {
                    confirm.WriteLog();
                }
                new EventLogGenerator(EventLog.Enum.HisSupplyOrder_GuiThu, raw.SUPPLY_ORDER_CODE, toText,
                    isSuccess ? "Thành công" : ("Lỗi: " + error)).Run();

                if (isSuccess && !saved)
                {
                    //Thu da di: khong bao "gui that bai" vi nguoi dung se gui lan hai. Tra null de may tram khong coi la thanh cong
                    this.HandleSentButNotSaved(raw, isDraft, toText, loginname);
                    resultData = null;
                    return false;
                }
                if (!saved)
                {
                    LogSystem.Warn("Cap nhat trang thai thu don dat hang that bai. ID: " + raw.ID);
                }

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
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Khoa tat: chi nhan don da xac nhan dat nhu truoc. Khoa bat: nhan ca don nhap, va phai dung phien ban may tram dang giu
        /// </summary>
        private bool VerifyOrder(HisSupplyOrderSendMailSDO data, bool isNewProcess, ref HIS_SUPPLY_ORDER raw)
        {
            raw = new HisSupplyOrderGet().GetById(data.OrderId);
            if (raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            if (!isNewProcess)
            {
                if (raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__DA_DAT)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongODaXacNhanDat, raw.SUPPLY_ORDER_CODE);
                    return false;
                }
                return true;
            }
            if (raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__DA_DAT && raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__NHAP)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongODaXacNhanDat, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            if (data.ModifyTime.HasValue && (raw.MODIFY_TIME ?? 0) != data.ModifyTime.Value)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            if (!HisSupplyOrderUtil.CheckNotSending(param, raw))
            {
                return false;
            }
            //Don nhap da gui thu thanh cong ma chua ghi nhan dat: khong gui lai, chi duoc Xac nhan dat
            if (raw.SUPPLY_ORDER_STT == HisSupplyOrderUtil.STT__NHAP && (raw.MAIL_STT ?? 0) == HisSupplyOrderUtil.MAIL_STT__THANH_CONG)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaGuiThuChuaGhiNhanDat, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            return true;
        }

        private bool CheckContent(HisSupplyOrderSendMailSDO data, bool isNewProcess, ref List<MailAddress> toList, ref List<MailAddress> ccList, ref byte[] attachment)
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
            if (isNewProcess && !this.CheckNewContent(data, toList, ccList))
            {
                return false;
            }
            if (isNewProcess && String.IsNullOrWhiteSpace(data.AttachmentBase64))
            {
                //Don dat hang phai co tep dinh kem
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_TepDinhKemKhongHopLe);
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
        /// Rang buoc them cua quy trinh moi: dia chi nguoi gui, nguoi nhan khong trung hop thu gui, do dai theo cot nhat ky
        /// </summary>
        private bool CheckNewContent(HisSupplyOrderSendMailSDO data, List<MailAddress> toList, List<MailAddress> ccList)
        {
            string sender = SupplyOrderMailConfig.SmtpUserName;
            if (!String.IsNullOrWhiteSpace(data.FromEmail))
            {
                List<MailAddress> fromList = null;
                if (!this.ParseAddresses(data.FromEmail, ref fromList) || fromList.Count != 1)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_HopThuGuiKhongHopLe);
                    return false;
                }
                if (HisAnticipateSupplyUtil.IsTooLong(fromList[0].Address, HisSupplyOrderUtil.MAX_BYTE__MAIL_FROM))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_HopThuGuiQuaDai, HisSupplyOrderUtil.MAX_BYTE__MAIL_FROM.ToString());
                    return false;
                }
                sender = fromList[0].Address;
            }
            //Moi dia chi nhan deu trung hop thu gui: thu quay ve chinh benh vien. Co them dia chi khac thi cho gui
            if (!String.IsNullOrWhiteSpace(sender) && toList.All(o => String.Equals(o.Address, sender, StringComparison.OrdinalIgnoreCase)))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_NguoiNhanTrungHopThuGui);
                return false;
            }
            if (ccList.Count > 0 && HisAnticipateSupplyUtil.IsTooLong(String.Join(", ", ccList.Select(o => o.Address)), HisSupplyOrderUtil.MAX_BYTE__MAIL_CC))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DanhSachCcQuaDai, HisSupplyOrderUtil.MAX_BYTE__MAIL_CC.ToString());
                return false;
            }
            if (HisAnticipateSupplyUtil.IsTooLong(data.Subject.Trim(), HisSupplyOrderUtil.MAX_BYTE__MAIL_SUBJECT))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_TieuDeThuQuaDai, HisSupplyOrderUtil.MAX_BYTE__MAIL_SUBJECT.ToString());
                return false;
            }
            return true;
        }

        private string GetFromAddress(HisSupplyOrderSendMailSDO data, bool isNewProcess)
        {
            if (isNewProcess && !String.IsNullOrWhiteSpace(data.FromEmail))
            {
                return data.FromEmail.Trim();
            }
            return SupplyOrderMailConfig.SmtpUserName;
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

        /// <summary>
        /// Danh dau Dang gui. Khoa bat: dung trang thai va phien ban vua doc, va don khong dang gui (lan gui truoc qua 10 phut thi cho gui lai)
        /// </summary>
        private bool UpdateMailStt(HIS_SUPPLY_ORDER raw, bool isNewProcess, short mailStt, long time, string toText, string error, string loginname, bool isStart)
        {
            Dictionary<string, object> ps = new Dictionary<string, object>();
            List<string> sqls = new List<string>();
            string sql = "UPDATE HIS_SUPPLY_ORDER SET MAIL_STT = " + mailStt
                + ", LAST_MAIL_TIME = :" + SqlBind.AddP(ps, time)
                + ", LAST_MAIL_TO = :" + SqlBind.AddP(ps, toText)
                + ", LAST_MAIL_ERROR = :" + SqlBind.AddP(ps, error)
                + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID);
            if (isStart)
            {
                sql += " AND SUPPLY_ORDER_STT = " + (isNewProcess ? raw.SUPPLY_ORDER_STT.ToString() : HisSupplyOrderUtil.STT__DA_DAT.ToString());
                if (isNewProcess)
                {
                    sql += " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + HisSupplyOrderUtil.SqlNotSending(ps);
                }
            }
            sqls.Add(HisSupplyOrderUtil.WithRaise(sql));
            return DAOWorker.SqlDAO.Execute(sqls, ps);
        }

        /// <summary>
        /// Cap nhat sau khi gui, mot lan Execute.
        /// Gui duoc + don nhap: cau xac nhan dat truoc, cau MAIL_STT = 3 sau (trigger da doi MODIFY_TIME o buoc danh dau Dang gui).
        /// Gui duoc + don da dat: chi MAIL_STT = 3. Gui loi: chi MAIL_STT = 4, don giu nguyen trang thai.
        /// </summary>
        private bool SaveAfterSend(HIS_SUPPLY_ORDER raw, bool isNewProcess, bool isDraft, HisSupplyOrderConfirm confirm, bool isSuccess,
            long doneTime, string toText, string error, string loginname)
        {
            Dictionary<string, object> ps = new Dictionary<string, object>();
            List<string> sqls = new List<string>();
            if (isSuccess && isDraft)
            {
                confirm.AddSaveSql(sqls, ps, true);
            }
            short mailStt = isSuccess ? HisSupplyOrderUtil.MAIL_STT__THANH_CONG : HisSupplyOrderUtil.MAIL_STT__LOI;
            string sql = "UPDATE HIS_SUPPLY_ORDER SET MAIL_STT = " + mailStt
                + ", LAST_MAIL_TIME = :" + SqlBind.AddP(ps, doneTime)
                + ", LAST_MAIL_TO = :" + SqlBind.AddP(ps, toText)
                + ", LAST_MAIL_ERROR = :" + SqlBind.AddP(ps, error)
                + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID);
            if (isNewProcess)
            {
                sql += " AND NVL(MAIL_STT, 0) = " + HisSupplyOrderUtil.MAIL_STT__DANG_GUI;
            }
            sqls.Add(HisSupplyOrderUtil.WithRaise(sql));
            return DAOWorker.SqlDAO.Execute(sqls, ps);
        }

        /// <summary>
        /// Thu da di ma cap nhat loi: chay lai mot lan rieng cau trang thai thu roi bao nguoi dung dung gui lai
        /// </summary>
        private void HandleSentButNotSaved(HIS_SUPPLY_ORDER raw, bool isDraft, string toText, string loginname)
        {
            try
            {
                Dictionary<string, object> ps = new Dictionary<string, object>();
                List<string> sqls = new List<string>();
                sqls.Add(HisSupplyOrderUtil.WithRaise("UPDATE HIS_SUPPLY_ORDER SET MAIL_STT = " + HisSupplyOrderUtil.MAIL_STT__THANH_CONG
                    + ", LAST_MAIL_TO = :" + SqlBind.AddP(ps, toText)
                    + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                    + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                    + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                    + " AND NVL(MAIL_STT, 0) = " + HisSupplyOrderUtil.MAIL_STT__DANG_GUI));
                if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                {
                    LogSystem.Warn("Khong cap nhat duoc trang thai thu sau khi thu da gui. ID: " + raw.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            MessageUtil.SetMessage(param, isDraft
                ? LibraryMessage.Message.Enum.HisSupplyOrder_ThuDaGuiChuaGhiNhanDat
                : LibraryMessage.Message.Enum.HisSupplyOrder_ThuDaGuiChuaCapNhatTrangThai, raw.SUPPLY_ORDER_CODE, toText);
        }

        /// <summary>
        /// Mot dong nhat ky cho moi lan gui, ca khi duoc lan khi loi. Ghi nhat ky hong thi chi ghi log, khong doi ket qua
        /// </summary>
        private void WriteMailLog(HIS_SUPPLY_ORDER raw, bool isSuccess, long sendTime, string loginname, string username,
            string fromText, string toText, string ccText, string subject, string error)
        {
            try
            {
                string groupCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode();
                Dictionary<string, object> ps = new Dictionary<string, object>();
                List<string> sqls = new List<string>();
                sqls.Add("INSERT INTO HIS_SUPPLY_ORDER_MAIL (CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                    + " SUPPLY_ORDER_ID, ORDER_VERSION, SEND_TIME, SEND_LOGINNAME, SEND_USERNAME, FROM_EMAIL, TO_EMAIL, CC_EMAIL, SUBJECT, IS_SUCCESS, ERROR_CONTENT)"
                    + " VALUES (:" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                    + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                    + ", :" + SqlBind.AddP(ps, groupCode)
                    + ", :" + SqlBind.AddP(ps, raw.ID)
                    + ", :" + SqlBind.AddP(ps, raw.ORDER_VERSION)
                    + ", :" + SqlBind.AddP(ps, sendTime)
                    + ", :" + SqlBind.AddP(ps, loginname)
                    + ", :" + SqlBind.AddP(ps, username)
                    + ", :" + SqlBind.AddP(ps, HisAnticipateSupplyUtil.Cut(fromText, HisSupplyOrderUtil.MAX_BYTE__MAIL_FROM / 4))
                    + ", :" + SqlBind.AddP(ps, HisAnticipateSupplyUtil.Cut(toText, HisSupplyOrderUtil.MAX_BYTE__MAIL_TO / 4))
                    + ", :" + SqlBind.AddP(ps, HisAnticipateSupplyUtil.Cut(ccText, HisSupplyOrderUtil.MAX_BYTE__MAIL_CC / 4))
                    + ", :" + SqlBind.AddP(ps, HisAnticipateSupplyUtil.Cut(subject != null ? subject.Trim() : null, HisSupplyOrderUtil.MAX_BYTE__MAIL_SUBJECT / 4))
                    + ", " + (isSuccess ? "1" : "0")
                    + ", :" + SqlBind.AddP(ps, HisAnticipateSupplyUtil.Cut(error, HisSupplyOrderUtil.MAX_BYTE__MAIL_ERROR / 4)) + ")");
                if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                {
                    LogSystem.Warn("Ghi nhat ky gui thu don dat hang that bai. ID: " + raw.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gui 1 thu toi danh sach nguoi nhan. Tra ve null neu thanh cong, nguoc lai la mo ta loi may chu thu tra ve (khong chua thong tin dang nhap)
        /// </summary>
        private string Send(HisSupplyOrderSendMailSDO data, bool isNewProcess, List<MailAddress> toList, List<MailAddress> ccList, byte[] attachment)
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
                    client.Timeout = SEND_TIMEOUT_MILLISECOND;
                    //Tai khoan dang nhap luon la hop thu cau hinh
                    if (!String.IsNullOrEmpty(SupplyOrderMailConfig.SmtpPassword))
                    {
                        client.Credentials = new NetworkCredential(SupplyOrderMailConfig.SmtpUserName, SupplyOrderMailConfig.SmtpPassword);
                    }
                    string displayName = SupplyOrderMailConfig.SmtpDisplayName;
                    MailAddress configured = String.IsNullOrWhiteSpace(displayName)
                        ? new MailAddress(SupplyOrderMailConfig.SmtpUserName)
                        : new MailAddress(SupplyOrderMailConfig.SmtpUserName, displayName, Encoding.UTF8);
                    string from = isNewProcess && !String.IsNullOrWhiteSpace(data.FromEmail) ? data.FromEmail.Trim() : null;
                    if (from != null && !String.Equals(from, SupplyOrderMailConfig.SmtpUserName, StringComparison.OrdinalIgnoreCase))
                    {
                        mail.From = String.IsNullOrWhiteSpace(displayName) ? new MailAddress(from) : new MailAddress(from, displayName, Encoding.UTF8);
                        mail.Sender = configured;
                        mail.ReplyToList.Add(new MailAddress(from));
                    }
                    else
                    {
                        mail.From = configured;
                    }
                    toList.ForEach(o => mail.To.Add(o));
                    ccList.ForEach(o => mail.CC.Add(o));
                    mail.Subject = data.Subject.Trim();
                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.Body = data.Body;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = false;
                    //Co ban HTML thi gui kem dang HTML, giu Body la ban chu thuong cho may doc thu khong doc duoc HTML
                    if (isNewProcess && !String.IsNullOrWhiteSpace(data.BodyHtml))
                    {
                        mail.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(data.BodyHtml, Encoding.UTF8, "text/html"));
                    }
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
