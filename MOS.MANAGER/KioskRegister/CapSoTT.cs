using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisRegisterReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace MOS.MANAGER.KioskRegister
{
    /// <summary>
    /// Cap so thu tu tiep don co dinh danh nguoi benh cho cay Ki-ot.
    /// Ap quy tac khoang cho giua 2 lan cap so va quy tac gioi han so luong cua day.
    /// Khong tao ho so nguoi benh moi.
    /// </summary>
    class CapSoTT : BusinessBase
    {
        internal CapSoTT()
            : base()
        {

        }

        internal CapSoTT(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<TDO.KIOSK_CAPSOTT_RESULT> Run(TDO.KIOSK_CAPSOTT data)
        {
            TDO.KioskResultTDO<TDO.KIOSK_CAPSOTT_RESULT> result = new TDO.KioskResultTDO<TDO.KIOSK_CAPSOTT_RESULT>();
            try
            {
                //1. Kiem tra thong tin dinh danh: thieu hoac sai dinh dang -> 003
                string invalidIdentityMessage = null;
                if (!this.VerifyIdentity(data, ref invalidIdentityMessage))
                {
                    result.code = "003";
                    result.message = invalidIdentityMessage;
                    return result;
                }

                //2. Kiem tra day ton tai, dang hoat dong, con trong khung gio va chua vuot gioi han hang cho -> 004
                HIS_REGISTER_GATE gate = null;
                List<HIS_REGISTER_GATE> avails = KioskRegisterUtil.GetAvailableGates(null);
                if (IsNotNullOrEmpty(avails))
                {
                    gate = avails.FirstOrDefault(o => o.REGISTER_GATE_CODE == data.MA_DAY);
                }
                if (gate == null)
                {
                    result.code = "004";
                    result.message = "Hiện tại không cấp được số thứ tự của dãy này. Vui lòng thử lại sau";
                    return result;
                }

                DateTime now = DateTime.Now;

                //3. Tra ho so nguoi benh theo loai dinh danh. Khong tra ra thi van di tiep
                HisPatientSDO patient = this.GetPatient(data.LOAI_DINH_DANH, data.SO_DINH_DANH);

                //4. Moc bat dau chu ky hien tai cua day
                long cycleFromTime = KioskRegisterUtil.GetCycleFromTime(gate, now);

                //5. Cac ban ghi cap so con hieu luc cua cung so dinh danh tren dung day do trong chu ky
                List<HIS_REGISTER_REQ> issuedInCycle = this.GetIssuedInCycle(gate.ID, data.SO_DINH_DANH, cycleFromTime);
                HIS_REGISTER_REQ lastIssued = issuedInCycle != null
                    ? issuedInCycle.OrderByDescending(o => o.REGISTER_TIME).ThenByDescending(o => o.NUM_ORDER).FirstOrDefault()
                    : null;

                //6. Quy tac khoang cho giua 2 lan cap so -> 001
                if (gate.MIN_MINUTE_BETWEEN_ISSUE.HasValue && gate.MIN_MINUTE_BETWEEN_ISSUE.Value > 0 && lastIssued != null)
                {
                    DateTime? lastIssuedTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(lastIssued.REGISTER_TIME);
                    if (lastIssuedTime.HasValue)
                    {
                        double elapsedMinute = (now - lastIssuedTime.Value).TotalMinutes;
                        if (elapsedMinute < gate.MIN_MINUTE_BETWEEN_ISSUE.Value)
                        {
                            long remainMinute = (long)Math.Ceiling(gate.MIN_MINUTE_BETWEEN_ISSUE.Value - elapsedMinute);
                            result.code = "001";
                            result.message = String.Format("Bệnh nhân {0} đã được cấp số {1}, vui lòng đợi {2} phút",
                                patient != null ? patient.VIR_PATIENT_NAME : "",
                                lastIssued.NUM_ORDER,
                                remainMinute);
                            result.data = this.MakeResult(gate, lastIssued.NUM_ORDER, lastIssued.REGISTER_TIME, patient);
                            result.data.SO_PHUT_CON_LAI = remainMinute;
                            result.data.SO_LUOT_DA_CAP = issuedInCycle != null ? issuedInCycle.Count : 0;
                            return result;
                        }
                    }
                }

                //7. Quy tac gioi han so luong -> 002
                //Thiet lap gioi han so luot cap so (MAX_NUM_ORDER_PER_CCCD) do PTTK_54254 bo sung,
                //hien chua co tren HIS_REGISTER_GATE nen chua ap dung duoc quy tac nay.
                //Khi 54254 them cot: doc thiet lap tai day, dem issuedInCycle va tra ma 002 theo muc 3.1.2.

                //8-9. Cap so thu tu tiep theo cua day va ghi ban ghi cap so kem dinh danh
                HIS_REGISTER_REQ req = new HIS_REGISTER_REQ();
                req.REGISTER_GATE_ID = gate.ID;
                req.REGISTER_TIME = Convert.ToInt64(now.ToString("yyyyMMddHHmmss"));
                req.REGISTER_DATE = Convert.ToInt64(now.ToString("yyyyMMdd") + "000000");
                req.IDENTITY_TYPE = data.LOAI_DINH_DANH;
                req.IDENTITY_NUMBER = data.SO_DINH_DANH;
                if (patient != null)
                {
                    req.PATIENT_ID = patient.ID;
                }

                //NUM_ORDER do trigger HIS_REGISTER_REQ_4 cap tu HIS_ORDINAL -> giu nguyen co che sinh so hien co
                if (!new HisRegisterReqCreate(param).Create(req))
                {
                    LogSystem.Warn("Cap so thu tu tiep don that bai." + LogUtil.TraceData("req", req));
                    result.code = "004";
                    result.message = "Hiện tại không cấp được số thứ tự của dãy này. Vui lòng thử lại sau";
                    return result;
                }

                //Dong bo so da cap gan nhat len day de man Ki-ot va luong Goi so khong lech nhau
                this.UpdateCurrentIssuedNumber(gate.ID, req.NUM_ORDER, req.REGISTER_DATE);

                //10. Tra ma 000
                result.code = "000";
                result.message = "success";
                result.data = this.MakeResult(gate, req.NUM_ORDER, req.REGISTER_TIME, patient);
                result.data.SO_LUOT_DA_CAP = (issuedInCycle != null ? issuedInCycle.Count : 0) + 1;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return result;
        }

        /// <summary>
        /// Kiem tra bat buoc co loai dinh danh, so dinh danh va dung dinh dang cua loai
        /// </summary>
        private bool VerifyIdentity(TDO.KIOSK_CAPSOTT data, ref string message)
        {
            if (data == null || String.IsNullOrWhiteSpace(data.LOAI_DINH_DANH))
            {
                message = "Loại thông tin định danh không hợp lệ";
                return false;
            }

            if (String.IsNullOrWhiteSpace(data.SO_DINH_DANH))
            {
                message = "Vui lòng cung cấp thông tin định danh để lấy số thứ tự";
                return false;
            }

            string identityNumber = data.SO_DINH_DANH.Trim();
            switch (data.LOAI_DINH_DANH)
            {
                case KioskRegisterUtil.IDENTITY_TYPE__CCCD:
                    //Can cuoc cong dan: 12 chu so
                    if (!Regex.IsMatch(identityNumber, KioskRegisterUtil.PATTERN__CCCD))
                    {
                        message = "Thông tin định danh không hợp lệ. Vui lòng kiểm tra lại";
                        return false;
                    }
                    break;
                case KioskRegisterUtil.IDENTITY_TYPE__MDDYT:
                    //Ma dinh danh y te: 10 chu so (ma so BHXH) hoac 12 chu so (so CCCD)
                    if (!Regex.IsMatch(identityNumber, KioskRegisterUtil.PATTERN__MDDYT))
                    {
                        message = "Mã định danh y tế không hợp lệ";
                        return false;
                    }
                    break;
                case KioskRegisterUtil.IDENTITY_TYPE__BHYT:
                    //So the BHYT: 15 ky tu (dinh dang cu) hoac 17 ky tu (dinh dang moi)
                    if (!KioskRegisterUtil.IsValidHeinCardLength(identityNumber))
                    {
                        message = "Thông tin định danh không hợp lệ. Vui lòng kiểm tra lại";
                        return false;
                    }
                    break;
                default:
                    message = "Loại thông tin định danh không hợp lệ";
                    return false;
            }

            data.SO_DINH_DANH = identityNumber;
            return true;
        }

        /// <summary>
        /// Tra ho so nguoi benh theo loai dinh danh.
        /// Tra ra nhieu ho so thi lay ho so co lan tiep don gan nhat.
        /// </summary>
        private HisPatientSDO GetPatient(string identityType, string identityNumber)
        {
            try
            {
                HisPatientAdvanceFilter filter = new HisPatientAdvanceFilter();
                switch (identityType)
                {
                    case KioskRegisterUtil.IDENTITY_TYPE__CCCD:
                        filter.CCCD_NUMBER__EXACT = identityNumber;
                        break;
                    case KioskRegisterUtil.IDENTITY_TYPE__MDDYT:
                        //Ma dinh danh y te: ma so BHXH 10 chu so hoac so CCCD 12 chu so
                        filter.SOCIAL_INSURANCE_NUMBER__EXACT = identityNumber;
                        break;
                    case KioskRegisterUtil.IDENTITY_TYPE__BHYT:
                        filter.HEIN_CARD_NUMBER__EXACT = identityNumber;
                        break;
                    default:
                        return null;
                }

                List<HisPatientSDO> patients = new HisPatientGet(param).GetSdoAdvance(filter);
                if (!IsNotNullOrEmpty(patients))
                {
                    return null;
                }

                //Cac kenh tra cuu da sap xep theo lan tiep don gan nhat (LOG_TIME DESC)
                return patients.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Cac ban ghi cap so con hieu luc (chua bi huy) cua cung so dinh danh
        /// tren dung day do trong chu ky hien tai
        /// </summary>
        private List<HIS_REGISTER_REQ> GetIssuedInCycle(long registerGateId, string identityNumber, long cycleFromTime)
        {
            try
            {
                string sql = "SELECT REQ.* FROM HIS_REGISTER_REQ REQ"
                    + " WHERE REQ.REGISTER_GATE_ID = :param1"
                    + " AND REQ.IDENTITY_NUMBER = :param2"
                    + " AND REQ.REGISTER_TIME >= :param3"
                    + " AND NVL(REQ.IS_DELETE, 0) = 0";

                return DAOWorker.SqlDAO.GetSql<HIS_REGISTER_REQ>(sql, registerGateId, identityNumber, cycleFromTime);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Cap nhat so da cap gan nhat len day (chi tang, khong lui)
        /// </summary>
        private void UpdateCurrentIssuedNumber(long registerGateId, long numOrder, long? registerDate)
        {
            try
            {
                string sql = "UPDATE HIS_REGISTER_GATE"
                    + " SET CURRENT_ISSUED_NUMBER = :param1, ISSUED_NUMBER_DATE = :param2"
                    + " WHERE ID = :param3 AND NVL(CURRENT_ISSUED_NUMBER, 0) < :param4";

                if (!DAOWorker.SqlDAO.Execute(sql, numOrder, registerDate, registerGateId, numOrder))
                {
                    LogSystem.Warn("Cap nhat CURRENT_ISSUED_NUMBER cua day that bai."
                        + LogUtil.TraceData("registerGateId", registerGateId)
                        + LogUtil.TraceData("numOrder", numOrder));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private TDO.KIOSK_CAPSOTT_RESULT MakeResult(HIS_REGISTER_GATE gate, long numOrder, long? registerTime, HisPatientSDO patient)
        {
            TDO.KIOSK_CAPSOTT_RESULT result = new TDO.KIOSK_CAPSOTT_RESULT();
            result.STT = numOrder;
            result.MA_DAY = gate.REGISTER_GATE_CODE;
            result.TEN_DAY = gate.REGISTER_GATE_NAME;

            if (registerTime.HasValue)
            {
                DateTime? issuedTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(registerTime.Value);
                result.THOI_DIEM_CAP = issuedTime.HasValue ? issuedTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : null;
            }

            if (patient != null)
            {
                result.HO_TEN = patient.VIR_PATIENT_NAME;
                result.MA_BN = patient.PATIENT_CODE;
            }
            return result;
        }
    }
}
