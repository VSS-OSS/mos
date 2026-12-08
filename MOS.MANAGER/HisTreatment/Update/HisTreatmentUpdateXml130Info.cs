using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update
{
    class HisTreatmentUpdateXml130Info: BusinessBase
    {
        //vCong60263: loai du lieu gui cua nhat ky - 1 = XML 130 len Cong giam dinh BHYT
        private const short XML_TYPE_130 = 1;
        //vCong60263: hinh thuc gui mac dinh khi may tram khong gui len (ban cai cu) = can bo gui tay
        private const short SEND_MODE_MANUAL = 2;
        private const short SEND_MODE_AUTO = 1;
        //Quy uoc san co cua XML130_RESULT tren HIS_TREATMENT: 2 = gui thanh cong, 1 = gui that bai
        private const long XML130_RESULT_SUCCESS = 2;
        //Quy uoc SEND_RESULT cua nhat ky: 1 = thanh cong, 0 = that bai
        private const short SEND_RESULT_SUCCESS = 1;
        private const short SEND_RESULT_FAIL = 0;
        //Do dai cot SEND_DESC cua HIS_TREATMENT_XML_LOG
        private const int SEND_DESC_MAX_LENGTH = 2000;
        //Do dai cot XML130_DESC cua HIS_TREATMENT: VARCHAR2(2000) - tinh theo BYTE
        private const int XML130_DESC_MAX_LENGTH = 2000;
        private const int MACHINE_NAME_MAX_LENGTH = 100;
        private const int SEND_ROUND_CODE_MAX_LENGTH = 50;

        internal HisTreatmentUpdateXml130Info(CommonParam param)
            : base(param)
        {

        }
        internal bool UpdateXml130Info(HisTreatmentXmlResultSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT treatment = null;
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                valid = valid && this.VerifyRequireField(data);
                valid = valid && checker.VerifyId(data.TreatmentId, ref treatment);
                if (valid)
                {
                    //vCong60263: chi xuat file XML ra thu muc thi KHONG tinh la da gui len cong
                    //-> khong ghi thoi diem gui, khong ghi nhat ky. Ban cu khong truyen co nay (rong)
                    //van duoc hieu la co gui, nen hanh vi cua cac vien dang chay khong doi.
                    bool isSent = !data.IsSent.HasValue || data.IsSent.Value;

                    //Cong tiep nhan co the tra ve thong diep rat dai. XML130_DESC chi chua 2000 BYTE,
                    //tieng Viet 2-3 byte/ky tu nen khong cat la cau UPDATE nem ORA-12899:
                    //ho so da len Cong nhung HIS coi nhu chua gui -> luot sau gui trung.
                    string description = Truncate(data.Description, XML130_DESC_MAX_LENGTH);

                    if (isSent)
                    {
                        //thoi diem gui - lay theo may tram neu co truyen len, nguoc lai lay gio may chu
                        long sendTime = GetSendTime(data);

                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML130_RESULT = :param1, XML130_DESC = :param2, XML130_CHECK_CODE = :param3, XML130_SEND_TIME = :param4 WHERE ID = :param5", data.XmlResult, description, data.CheckCode, sendTime, treatment.ID))
                        {
                            throw new Exception("Update XML130_RESULT,XML130_DESC,XML130_CHECK_CODE,XML130_SEND_TIME cho HIS_TREATMENT that bai");
                        }
                        result = true;

                        //ghi mot dong nhat ky. Ghi nhat ky that bai KHONG lam hong viec ghi nhan ket qua gui o tren.
                        this.WriteSendLog(data, treatment, sendTime);
                    }
                    else
                    {
                        //Giu nguyen XML130_SEND_TIME dang co: lan truoc gui that thi thoi diem do van dung.
                        if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET XML130_RESULT = :param1, XML130_DESC = :param2, XML130_CHECK_CODE = :param3 WHERE ID = :param4", data.XmlResult, description, data.CheckCode, treatment.ID))
                        {
                            throw new Exception("Update XML130_RESULT,XML130_DESC,XML130_CHECK_CODE cho HIS_TREATMENT that bai");
                        }
                        result = true;
                        LogSystem.Info("XML130: chi xuat file XML, khong gui len cong -> khong ghi thoi diem gui va nhat ky. TreatmentId: " + treatment.ID);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// vCong60263: thoi diem gui. Uu tien gia tri may tram gui len (gio thuc te gui),
        /// chi nhan khi dung dinh dang yyyyMMddHHmmss; nguoc lai lay gio may chu.
        /// </summary>
        private long GetSendTime(HisTreatmentXmlResultSDO data)
        {
            try
            {
                if (data.SendTime.HasValue
                    && Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(data.SendTime.Value).HasValue)
                {
                    return data.SendTime.Value;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn("XML130_SEND_TIME: thoi diem gui may tram truyen len khong hop le, lay gio may chu.", ex);
            }
            return Inventec.Common.DateTime.Get.Now().Value;
        }

        /// <summary>
        /// vCong60263: ghi mot dong vao so nhat ky gui XML.
        /// Chi chay khi vien bat cau hinh MOS.HIS_TREATMENT.XML130_SAVE_SEND_LOG = 1.
        /// Vien khong bat: thoat ngay, khong them truy van nao.
        /// </summary>
        private void WriteSendLog(HisTreatmentXmlResultSDO data, HIS_TREATMENT treatment, long sendTime)
        {
            try
            {
                if (!HisTreatmentCFG.XML130_SAVE_SEND_LOG)
                {
                    return;
                }

                HIS_TREATMENT_XML_LOG log = new HIS_TREATMENT_XML_LOG();
                log.TREATMENT_ID = treatment.ID;
                log.TREATMENT_CODE = treatment.TREATMENT_CODE;
                log.PATIENT_CODE = treatment.TDL_PATIENT_CODE;
                log.XML_TYPE = XML_TYPE_130;
                log.SEND_TIME = sendTime;
                log.SEND_MODE = GetSendMode(data);
                log.SEND_RESULT = data.XmlResult == XML130_RESULT_SUCCESS ? SEND_RESULT_SUCCESS : SEND_RESULT_FAIL;
                log.SEND_DESC = Truncate(data.Description, SEND_DESC_MAX_LENGTH);
                log.CHECK_CODE = data.CheckCode;
                log.MACHINE_NAME = Truncate(data.MachineName, MACHINE_NAME_MAX_LENGTH);
                log.SEND_ROUND_CODE = Truncate(data.SendRoundCode, SEND_ROUND_CODE_MAX_LENGTH);

                //CommonParam rieng: loi ghi nhat ky khong duoc lam hong ket qua tra ve cua luong gui
                CommonParam logParam = new CommonParam();
                if (!new MOS.MANAGER.HisTreatmentXmlLog.HisTreatmentXmlLogCreate(logParam).Create(log))
                {
                    LogSystem.Warn("XML130_SEND_LOG: ghi nhat ky that bai (bo qua, khong anh huong ket qua gui). TreatmentId: " + treatment.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("XML130_SEND_LOG: loi ghi nhat ky (bo qua, khong anh huong ket qua gui). TreatmentId: "
                    + (treatment != null ? treatment.ID : 0), ex);
            }
        }

        private static short GetSendMode(HisTreatmentXmlResultSDO data)
        {
            if (data.SendMode.HasValue
                && (data.SendMode.Value == SEND_MODE_AUTO || data.SendMode.Value == SEND_MODE_MANUAL))
            {
                return data.SendMode.Value;
            }
            //Ban cai cu khong gui len: hieu la can bo gui tay
            return SEND_MODE_MANUAL;
        }

        /// <summary>
        /// Cat chuoi cho vua cot VARCHAR2(n BYTE) cua Oracle - dem theo SO BYTE, khong phai so ky tu.
        /// Tieng Viet co dau chiem 2-3 byte moi ky tu, cat theo so ky tu van co the vuot cot -> ORA-12899
        /// -> cau INSERT nhat ky hong (loi bi nuot, mat dong nhat ky ma khong ai biet).
        /// Cat theo ranh gioi ky tu, khong cat giua mot ky tu nhieu byte.
        /// </summary>
        private static string Truncate(string value, int maxByteLength)
        {
            if (string.IsNullOrEmpty(value) || maxByteLength <= 0)
            {
                return value;
            }
            System.Text.Encoding encoding = System.Text.Encoding.UTF8;
            if (encoding.GetByteCount(value) <= maxByteLength)
            {
                return value;
            }
            char[] chars = value.ToCharArray();
            byte[] buffer = new byte[maxByteLength];
            int charsUsed, bytesUsed;
            bool completed;
            encoding.GetEncoder().Convert(chars, 0, chars.Length, buffer, 0, maxByteLength,
                false, out charsUsed, out bytesUsed, out completed);
            return value.Substring(0, charsUsed);
        }

        private bool VerifyRequireField(HisTreatmentXmlResultSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("data.TreatmentId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Error(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
