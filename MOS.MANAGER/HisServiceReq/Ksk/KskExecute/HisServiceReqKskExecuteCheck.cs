using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Ksk.KskExecute
{
    public class HisServiceReqKskExecuteCheck : BusinessBase
    {
        internal HisServiceReqKskExecuteCheck()
            : base()
        {
        }

        internal HisServiceReqKskExecuteCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(HisServiceReqKskExecuteSDO data)
        {
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.ServiceReqId)) throw new ArgumentNullException("data.ServiceReqId");

                return true;
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return false;
        }

        internal bool VerifyRequireField(HisServiceReqKskExecuteV2SDO data)
        {
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.ServiceReqId)) throw new ArgumentNullException("data.ServiceReqId");

                return true;
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return false;
        }

        /// <summary>
        /// Validate bo sung cho KskExecuteV2 (QD-BYT 2026): do dai LyDoKham va tap gia tri NGUON_CHI_TRA.
        /// </summary>
        internal bool VerifyBusinessDataV2(HisServiceReqKskExecuteV2SDO data)
        {
            try
            {
                if (data == null) return true;

                //1. Ly do kham khong duoc vuot qua 500 ky tu
                if (!string.IsNullOrEmpty(data.HospitalizationReason) && data.HospitalizationReason.Length > 500)
                {
                    LogSystem.Warn("HospitalizationReason vuot qua 500 ky tu");
                    param.Messages.Add("Lý do khám không được vượt quá 500 ký tự");
                    return false;
                }

                //2. Nguon chi tra (KSK_PAY_SOURCE) neu co phai thuoc tap {1,2,3,4,5,9}
                if (IsNotNull(data.KskOverEighteen) && IsNotNull(data.KskOverEighteen.HisKskOverEighteen))
                {
                    Nullable<short> nguonChiTra = data.KskOverEighteen.HisKskOverEighteen.KSK_PAY_SOURCE;
                    short[] validNguonChiTra = new short[] { 1, 2, 3, 4, 5, 9 };
                    if (nguonChiTra.HasValue && !validNguonChiTra.Contains(nguonChiTra.Value))
                    {
                        LogSystem.Warn("KSK_PAY_SOURCE khong hop le: " + nguonChiTra.Value);
                        param.Messages.Add("Nguồn chi trả không hợp lệ");
                        return false;
                    }
                }

                //3. Mau 06 TT 25/2026 (KSK dinh ky nguoi hanh nghe lai xe o to) - chi kiem tra khi client gui nhanh nay
                if (IsNotNull(data.KskProDriver) && IsNotNull(data.KskProDriver.HisKskProDriver)
                    && !this.VerifyKskProDriver(data.KskProDriver.HisKskProDriver))
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return false;
        }

        /// <summary>
        /// Kiem tra gia tri ma lua chon cua giay Mau 06 (HIS_KSK_PRO_DRIVER). Gia tri rong luon hop le
        /// (Luu luc nao cung duoc, nhu tab lai xe); chi chan khi gui ma ngoai danh sach hoac
        /// ket luan "dat nhung yeu cau kham lai" ma chua ghi thoi gian kham lai.
        /// </summary>
        private bool VerifyKskProDriver(EFMODEL.DataModels.HIS_KSK_PRO_DRIVER d)
        {
            short[] validPaySource = new short[] { 1, 2, 3, 4, 5, 9 };
            if (d.KSK_PAY_SOURCE.HasValue && !validPaySource.Contains(d.KSK_PAY_SOURCE.Value))
            {
                LogSystem.Warn("HIS_KSK_PRO_DRIVER.KSK_PAY_SOURCE khong hop le: " + d.KSK_PAY_SOURCE.Value);
                param.Messages.Add("Nguồn chi trả không hợp lệ");
                return false;
            }
            if (d.KSK_FORM_TYPE.HasValue && d.KSK_FORM_TYPE.Value != 5 && d.KSK_FORM_TYPE.Value != 6)
            {
                LogSystem.Warn("HIS_KSK_PRO_DRIVER.KSK_FORM_TYPE khong hop le: " + d.KSK_FORM_TYPE.Value);
                param.Messages.Add("Loại mẫu giấy khám sức khỏe lái xe không hợp lệ");
                return false;
            }
            if (d.LICENSE_ISSUE_TYPE.HasValue && (d.LICENSE_ISSUE_TYPE.Value < 1 || d.LICENSE_ISSUE_TYPE.Value > 3))
            {
                LogSystem.Warn("HIS_KSK_PRO_DRIVER.LICENSE_ISSUE_TYPE khong hop le: " + d.LICENSE_ISSUE_TYPE.Value);
                param.Messages.Add("Hình thức cấp giấy phép lái xe không hợp lệ");
                return false;
            }
            if (d.EXAM_PLACE_TYPE.HasValue && d.EXAM_PLACE_TYPE.Value != 1 && d.EXAM_PLACE_TYPE.Value != 2)
            {
                LogSystem.Warn("HIS_KSK_PRO_DRIVER.EXAM_PLACE_TYPE khong hop le: " + d.EXAM_PLACE_TYPE.Value);
                param.Messages.Add("Địa điểm khám không hợp lệ");
                return false;
            }
            if (d.DRIVER_CONCLUSION_TYPE.HasValue && (d.DRIVER_CONCLUSION_TYPE.Value < 1 || d.DRIVER_CONCLUSION_TYPE.Value > 5))
            {
                LogSystem.Warn("HIS_KSK_PRO_DRIVER.DRIVER_CONCLUSION_TYPE khong hop le: " + d.DRIVER_CONCLUSION_TYPE.Value);
                param.Messages.Add("Kết luận lái xe không hợp lệ");
                return false;
            }
            if (d.DRIVER_CONCLUSION_TYPE == 3 && string.IsNullOrWhiteSpace(d.REEXAM_NOTE))
            {
                param.Messages.Add("Kết luận \"Đạt tiêu chuẩn sức khỏe nhưng yêu cầu khám lại\": chưa nhập thời gian khám lại");
                return false;
            }
            if (d.SUGGEST_TYPE.HasValue && (d.SUGGEST_TYPE.Value < 1 || d.SUGGEST_TYPE.Value > 5))
            {
                LogSystem.Warn("HIS_KSK_PRO_DRIVER.SUGGEST_TYPE khong hop le: " + d.SUGGEST_TYPE.Value);
                param.Messages.Add("Đề nghị không hợp lệ");
                return false;
            }
            // 32 o tinh trang rang (TOOTH_xx): ma 0-9 theo chu thich Mau 06
            foreach (System.Reflection.PropertyInfo pi in typeof(EFMODEL.DataModels.HIS_KSK_PRO_DRIVER).GetProperties())
            {
                if (!pi.Name.StartsWith("TOOTH_")) continue;
                object v = pi.GetValue(d, null);
                if (v == null) continue;
                long n = Convert.ToInt64(v);
                if (n < 0 || n > 9)
                {
                    LogSystem.Warn("HIS_KSK_PRO_DRIVER." + pi.Name + " khong hop le: " + n);
                    param.Messages.Add("Tình trạng răng không hợp lệ");
                    return false;
                }
            }
            return true;
        }

        internal bool VerifyServiceReq(EFMODEL.DataModels.HIS_SERVICE_REQ data)
        {
            try
            {
                if (data.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongPhaiYeuCauKham);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return false;
        }
    }
}
