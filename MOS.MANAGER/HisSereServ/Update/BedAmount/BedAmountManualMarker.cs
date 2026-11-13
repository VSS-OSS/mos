using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServExt;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.Update.BedAmount
{
    /// <summary>
    /// Danh dau dong giuong da duoc nguoi dung sua tay so luong (muc 3.1.3).
    /// Dung chung cho ca 2 endpoint UpdateBedAmount (so luong chinh thuc)
    /// va UpdateBedTempAmount (so luong tam tinh) - ca hai deu la thao tac
    /// nguoi dung chu dong sua tren man Lich su giuong nen deu phai duoc
    /// bo phan bo ton trong o cac lan chay sau.
    /// Chi hoat dong khi chinh sach BED_TEMP_POLICY_OPTION = 1.
    /// </summary>
    class BedAmountManualMarker : BusinessBase
    {
        /// <summary>
        /// Gia tri chinh sach tinh ngay giuong theo Bien ban 2885/BB-BM
        /// </summary>
        private const int BED_TEMP_POLICY_BB2885 = 1;

        /// <summary>
        /// Do dai toi da cua cot BED_CALC_NOTE: VARCHAR2(2000 BYTE).
        /// Tieng Viet co dau ton toi 3 byte/ky tu nen gioi han theo byte, khong theo ky tu
        /// </summary>
        private const int BED_CALC_NOTE_MAX_BYTE = 2000;

        private HisSereServExtCreate hisSereServExtCreate;
        private HisSereServExtUpdate hisSereServExtUpdate;

        internal BedAmountManualMarker()
            : base()
        {
            this.Init();
        }

        internal BedAmountManualMarker(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServExtCreate = new HisSereServExtCreate(param);
            this.hisSereServExtUpdate = new HisSereServExtUpdate(param);
        }

        /// <summary>
        /// Ghi dau sua tay + dien giai len phan mo rong cua dong dich vu.
        /// Co ban ghi mo rong thi cap nhat, chua co thi tao moi (nguyen tac 7 muc B.3).
        /// Tra ve true khi khong can lam gi (chinh sach tat) hoac ghi thanh cong.
        /// </summary>
        internal bool Run(HIS_SERE_SERV sereServ)
        {
            bool result = false;
            try
            {
                //Chinh sach chua bat -> khong lam gi, khong phat sinh truy van
                if (HisSereServCFG.BED_TEMP_POLICY_OPTION != BED_TEMP_POLICY_BB2885)
                {
                    return true;
                }

                if (sereServ == null)
                {
                    return false;
                }

                string note = this.BuildManualNote();

                HIS_SERE_SERV_EXT ext = new HisSereServExtGet(param).GetBySereServId(sereServ.ID);
                if (ext == null)
                {
                    ext = new HIS_SERE_SERV_EXT();
                    ext.SERE_SERV_ID = sereServ.ID;
                    ext.IS_BED_AMOUNT_MANUAL = Constant.IS_TRUE;
                    ext.BED_CALC_NOTE = note;

                    HisSereServExtUtil.SetTdl(ext, sereServ);

                    if (!this.hisSereServExtCreate.Create(ext))
                    {
                        LogSystem.Warn("Tao HIS_SERE_SERV_EXT de danh dau sua tay so luong giuong that bai."
                            + LogUtil.TraceData("sereServId", sereServ.ID));
                        return false;
                    }
                }
                else
                {
                    ext.IS_BED_AMOUNT_MANUAL = Constant.IS_TRUE;
                    ext.BED_CALC_NOTE = note;

                    if (!this.hisSereServExtUpdate.Update(ext, false))
                    {
                        LogSystem.Warn("Cap nhat HIS_SERE_SERV_EXT de danh dau sua tay so luong giuong that bai."
                            + LogUtil.TraceData("sereServId", sereServ.ID));
                        return false;
                    }
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Dien giai dang "Sua tay boi {nguoi dung} luc {gio}"
        /// </summary>
        private string BuildManualNote()
        {
            string loginName = null;
            try
            {
                loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            }
            catch (Exception ex)
            {
                //Khong lay duoc nguoi dung thi van ghi dien giai, khong chan nghiep vu
                LogSystem.Warn("Khong lay duoc ten dang nhap khi ghi dien giai sua tay so luong giuong. " + ex.Message);
            }

            string timeStr = Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(param.Now);

            string note = string.Format("Sua tay boi {0} luc {1}",
                string.IsNullOrWhiteSpace(loginName) ? "khong xac dinh" : loginName,
                timeStr);

            return TruncateByByte(note, BED_CALC_NOTE_MAX_BYTE);
        }

        /// <summary>
        /// Cat chuoi theo so BYTE (cot la VARCHAR2(n BYTE)), cat phan cuoi khi vuot.
        /// Cat theo ky tu de khong lam vo ky tu nhieu byte
        /// </summary>
        private static string TruncateByByte(string value, int maxByte)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            System.Text.Encoding encoding = System.Text.Encoding.UTF8;
            if (encoding.GetByteCount(value) <= maxByte)
            {
                return value;
            }

            int length = value.Length;
            while (length > 0 && encoding.GetByteCount(value.Substring(0, length)) > maxByte)
            {
                length--;
            }
            return value.Substring(0, length);
        }

        internal void RollbackData()
        {
            this.hisSereServExtCreate.RollbackData();
            this.hisSereServExtUpdate.RollbackData();
        }
    }
}
