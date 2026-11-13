using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using System.Collections.Generic;
using MOS.MANAGER.HisBid;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Linq;

namespace MOS.MANAGER.CongMuaSam
{
    /// <summary>
    /// Kiem tra voi Cong mua sam truoc khi sua, xoa, huy phieu nhap tu NCC va phieu xuat tra NCC
    /// (Tai lieu API v0.3 muc 5). Tat cong tac MOS.CONG_MUA_SAM.IS_ENABLED: khong goi, khong chan.
    /// </summary>
    class CongMuaSamCheck : BusinessBase
    {
        internal const string REASON_CANCEL_IMPORT = "Huỷ thực nhập";
        internal const string REASON_TO_DRAFT = "Đưa về nháp";
        internal const string REASON_REJECT = "Từ chối phiếu";
        internal const string REASON_CANCEL_EXPORT = "Huỷ thực xuất";

        internal CongMuaSamCheck(CommonParam param)
            : base(param)
        {
        }

        // ===================== Dieu kien ap dung =====================

        /// <summary>
        /// Phieu nhap tu NCC da thuc nhap. Cong mua sam chi luu phieu IMPORTED (Tai lieu API v0.3 muc 4.4),
        /// phieu chua thuc nhap chac chan khong co tren Cong mua sam nen khong goi (tranh chan khi mat ket noi).
        /// </summary>
        internal static bool IsApplied(HIS_IMP_MEST impMest)
        {
            return HisCongMuaSamCFG.IS_ENABLED && impMest != null
                && impMest.IMP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC
                && impMest.IMP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_STT.ID__IMPORT;
        }

        /// <summary>Phieu xuat tra NCC da thuc xuat (Cong mua sam chi luu phieu EXPORTED).</summary>
        internal static bool IsApplied(HIS_EXP_MEST expMest)
        {
            return HisCongMuaSamCFG.IS_ENABLED && expMest != null
                && expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__TNCC
                && expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE;
        }

        // ===================== Dung trong nghiep vu =====================

        internal bool CheckEdit(HIS_IMP_MEST impMest)
        {
            return !IsApplied(impMest) || this.CheckEdit(impMest.IMP_MEST_CODE, CmsReceiptGet.TYPE_IMPORT);
        }

        internal bool CheckEdit(HIS_EXP_MEST expMest)
        {
            return !IsApplied(expMest) || this.CheckEdit(expMest.EXP_MEST_CODE, CmsReceiptGet.TYPE_RETURN);
        }

        /// <summary>
        /// Mot phieu nhap tu NCC chi co hang cua mot quyet dinh thau (hop dong da duoc kiem tra o HisImpMestManuCheck).
        /// So sanh theo so quyet dinh: nhieu thau tren HIS cung so quyet dinh van coi la mot.
        /// </summary>
        internal bool CheckSingleBid(HisImpMestManuSDO data)
        {
            if (!HisCongMuaSamCFG.IS_ENABLED || data == null) return true;
            List<long> bidIds = new List<long>();
            if (data.ManuMedicines != null)
            {
                bidIds.AddRange(data.ManuMedicines.Where(o => o != null && o.Medicine != null && o.Medicine.BID_ID.HasValue).Select(o => o.Medicine.BID_ID.Value));
            }
            if (data.ManuMaterials != null)
            {
                bidIds.AddRange(data.ManuMaterials.Where(o => o != null && o.Material != null && o.Material.BID_ID.HasValue).Select(o => o.Material.BID_ID.Value));
            }
            bidIds = bidIds.Distinct().ToList();
            if (bidIds.Count <= 1) return true;

            List<HIS_BID> bids = new HisBidGet().GetByIds(bidIds) ?? new List<HIS_BID>();
            List<string> numbers = bids.Select(o => CmsUtil.Clean(o.BID_NUMBER)).Where(o => o != null)
                .GroupBy(o => o.ToUpper()).Select(g => g.First()).ToList();
            if (numbers.Count > 1)
            {
                MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.HisImpMest_PhieuNhapNccNhieuQuyetDinhHopDong, String.Join(", ", numbers));
                return false;
            }
            return true;
        }

        /// <summary>Sua gia, so lo, han dung cua lo: kiem tra theo phieu nhap tao ra lo.</summary>
        internal bool CheckEditLot(HIS_MEDICINE raw)
        {
            if (!HisCongMuaSamCFG.IS_ENABLED || raw == null) return true;
            return this.CheckEditLot(raw.TDL_IMP_MEST_CODE);
        }

        internal bool CheckEditMaterialLot(long materialId)
        {
            if (!HisCongMuaSamCFG.IS_ENABLED) return true;
            HIS_MATERIAL raw = new HisMaterialGet().GetById(materialId);
            return raw == null || this.CheckEditLot(raw.TDL_IMP_MEST_CODE);
        }

        private bool CheckEditLot(string impMestCode)
        {
            if (String.IsNullOrWhiteSpace(impMestCode)) return true;
            return this.CheckEdit(new HisImpMestGet().GetByCode(impMestCode));
        }

        /// <summary>action: ly do mac dinh (Huy thuc nhap...), null khi xoa phieu. userReason: ly do nguoi dung nhap.</summary>
        internal bool CheckDelete(HIS_IMP_MEST impMest, string action, string userReason)
        {
            return !IsApplied(impMest) || this.CheckDelete(impMest.IMP_MEST_CODE, CmsReceiptGet.TYPE_IMPORT, BuildReason(action, userReason));
        }

        internal bool CheckDelete(HIS_EXP_MEST expMest, string action, string userReason)
        {
            return !IsApplied(expMest) || this.CheckDelete(expMest.EXP_MEST_CODE, CmsReceiptGet.TYPE_RETURN, BuildReason(action, userReason));
        }

        private static string BuildReason(string action, string userReason)
        {
            string u = CmsUtil.Clean(userReason);
            if (action == null) return u;
            return u != null ? action + ": " + u : action;
        }

        /// <summary>
        /// 6.3 canEdit. Khong ket noi duoc: cho sua (man hinh da canh bao nguoi dung qua API kiem tra).
        /// </summary>
        private bool CheckEdit(string receiptNumber, string receiptType)
        {
            CmsCallResult<CmsReceiptStatusTDO> status = new CongMuaSamApiClient().GetStatus(receiptNumber, receiptType);
            if (!status.Connected)
            {
                LogSystem.Warn("CongMuaSam: khong kiem tra duoc phieu " + receiptNumber + " truoc khi sua, cho phep sua. " + status.Error);
                return true;
            }
            if (status.Data.found && !status.Data.canEdit)
            {
                MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.CongMuaSam_KhongChoPhepThucHien, receiptNumber, Reason(status.Data));
                return false;
            }
            return true;
        }

        /// <summary>
        /// 6.3 canDelete roi 6.4. Khong ket noi duoc: khong cho thuc hien.
        /// Phieu chua co tren Cong mua sam (found = false): cho thuc hien, khong goi 6.4.
        /// </summary>
        private bool CheckDelete(string receiptNumber, string receiptType, string reason)
        {
            CongMuaSamApiClient client = new CongMuaSamApiClient();
            CmsCallResult<CmsReceiptStatusTDO> status = client.GetStatus(receiptNumber, receiptType);
            if (!status.Connected)
            {
                this.SetCallError(LibraryMessage.Message.Enum.CongMuaSam_KhongKetNoiDuoc, status.Error, receiptNumber);
                return false;
            }
            if (!status.Data.found)
            {
                return true;
            }
            if (!status.Data.canDelete)
            {
                MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.CongMuaSam_KhongChoPhepThucHien, receiptNumber, Reason(status.Data));
                return false;
            }

            CmsReceiptDeleteSDO sdo = new CmsReceiptDeleteSDO();
            sdo.receiptNumber = receiptNumber;
            sdo.receiptType = receiptType;
            sdo.deletedByCode = this.UserName;
            sdo.deletedAt = CmsUtil.NowIso();
            sdo.reason = reason;
            CmsCallResult<CmsReceiptDeleteResultTDO> deleted = client.Delete(sdo);
            if (!deleted.Connected)
            {
                this.SetCallError(LibraryMessage.Message.Enum.CongMuaSam_KhongKetNoiDuoc, deleted.Error, receiptNumber);
                return false;
            }
            if (!deleted.Data.success)
            {
                string msg = deleted.Data.errors != null && deleted.Data.errors.Count > 0
                    ? String.Join("; ", deleted.Data.errors.Where(o => o != null).Select(o => o.message ?? o.code))
                    : deleted.Data.message;
                MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.CongMuaSam_HuyChungTuThatBai, receiptNumber, msg ?? "");
                //vCong 62522: Cong mua sam tra loi khi huy chung tu -> gan nguon loi, giu nguyen van mo ta cua ho
                string headline = this.FormatMessage(LibraryMessage.Message.Enum.CongMuaSam_HuyChungTuThatBai, receiptNumber, "");
                headline = headline != null ? headline.Trim().TrimEnd(':').Trim() : null;
                string built = !String.IsNullOrWhiteSpace(msg)
                    ? IntegrationErrorMessage.PartnerError(CongMuaSamApiClient.PARTNER, msg, headline)
                    : IntegrationErrorMessage.Build(ErrorSource.Partner, CongMuaSamApiClient.PARTNER, (headline ?? "Cổng mua sắm không huỷ được chứng từ") + ": Cổng mua sắm không trả về mô tả lỗi", null);
                this.ReplaceMessage(this.FormatMessage(LibraryMessage.Message.Enum.CongMuaSam_HuyChungTuThatBai, receiptNumber, msg ?? ""), built);
                return false;
            }
            // Neu buoc thuc hien tren HIS sau do loi, Cong mua sam tu tao lai chung tu khi lay lai phieu (muc 5.3)
            LogSystem.Info("CongMuaSam: da huy chung tu phieu " + receiptNumber + " (" + receiptType + ") tren Cong mua sam, ly do: " + reason);
            return true;
        }

        private static string Reason(CmsReceiptStatusTDO s)
        {
            return CmsUtil.Clean(s.reason) ?? CmsUtil.Clean(s.reasonCode) ?? "";
        }

        #region vCong 62522: bao nguon loi khi goi Cong mua sam

        /// <summary>Cau thong bao (co tham so) theo ngon ngu cua param</summary>
        private string FormatMessage(LibraryMessage.Message.Enum en, params string[] args)
        {
            try
            {
                string text = MessageUtil.GetMessage(en, this.param.LanguageCode);
                return text != null && args != null && args.Length > 0 ? String.Format(text, args) : text;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Thay cau thong bao thuong (da them boi MessageUtil.SetMessage, giu MessageCode) bang thong bao da phan loai nguon loi</summary>
        private void ReplaceMessage(string plainMessage, string built)
        {
            if (String.IsNullOrWhiteSpace(built)) return;
            if (!String.IsNullOrWhiteSpace(plainMessage) && this.param.Messages != null)
            {
                this.param.Messages.Remove(plainMessage);
            }
            IntegrationErrorUtil.Add(this.param, built);
        }

        /// <summary>
        /// Khong goi duoc / Cong mua sam tra loi: giu MessageCode + cau cu lam cau mo dau, kem nguon loi va nguoi can lien he
        /// (callError la thong bao da phan loai do CongMuaSamApiClient dung).
        /// </summary>
        private void SetCallError(LibraryMessage.Message.Enum en, string callError, params string[] args)
        {
            MessageUtil.SetMessage(this.param, en, args);
            if (!IntegrationErrorMessage.IsBuilt(callError)) return;
            string plain = this.FormatMessage(en, args);
            this.ReplaceMessage(plain, CongMuaSamApiClient.InsertHeadline(callError, plain));
        }

        #endregion

        // ===================== API kiem tra cho man hinh =====================

        internal CongMuaSamCheckResultSDO GetCheckResult(HIS_IMP_MEST impMest)
        {
            if (!IsApplied(impMest)) return Allowed();
            return this.GetCheckResult(impMest.IMP_MEST_CODE, CmsReceiptGet.TYPE_IMPORT);
        }

        internal CongMuaSamCheckResultSDO GetCheckResult(HIS_EXP_MEST expMest)
        {
            if (!IsApplied(expMest)) return Allowed();
            return this.GetCheckResult(expMest.EXP_MEST_CODE, CmsReceiptGet.TYPE_RETURN);
        }

        private static CongMuaSamCheckResultSDO Allowed()
        {
            return new CongMuaSamCheckResultSDO { CanEdit = true, CanDelete = true, IsConnected = true };
        }

        private CongMuaSamCheckResultSDO GetCheckResult(string receiptNumber, string receiptType)
        {
            CmsCallResult<CmsReceiptStatusTDO> status = new CongMuaSamApiClient().GetStatus(receiptNumber, receiptType);
            if (!status.Connected)
            {
                // Sua: cho sau khi canh bao; xoa, huy: khong cho
                return new CongMuaSamCheckResultSDO { CanEdit = true, CanDelete = false, IsConnected = false, Reason = status.Error };
            }
            if (!status.Data.found) return Allowed();
            return new CongMuaSamCheckResultSDO
            {
                CanEdit = status.Data.canEdit,
                CanDelete = status.Data.canDelete,
                IsConnected = true,
                Reason = (status.Data.canEdit && status.Data.canDelete) ? null : CmsUtil.Clean(status.Data.reason)
            };
        }
    }
}
