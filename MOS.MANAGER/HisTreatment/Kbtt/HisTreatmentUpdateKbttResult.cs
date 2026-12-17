using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisTreatment.Kbtt
{
    /// <summary>
    /// Ghi ket qua khai bao luu tru (KBTT) len he thong Bo Cong an. FE goi API Bo Cong an roi gui ket qua ve day.
    /// Chi cap nhat 5 cot KBTT_RESULT, KBTT_TIME, KBTT_LOGINNAME, KBTT_USERNAME, KBTT_DESC bang cau lenh rieng,
    /// khong chan theo trang thai ho so.
    /// 5 cot nay nam trong DenyUpdate cua HIS_TREATMENT nen cac duong cap nhat ho so khac khong ghi de duoc
    /// </summary>
    class HisTreatmentUpdateKbttResult : BusinessBase
    {
        /// <summary>
        /// So ho so toi da mot luot goi
        /// </summary>
        private const int MAX_ITEM_PER_CALL = 200;

        /// <summary>
        /// Do dai toi da (byte) cua KBTT_LOGINNAME (VARCHAR2(50)), KBTT_USERNAME (VARCHAR2(100)), KBTT_DESC (VARCHAR2(4000))
        /// </summary>
        private const int MAX_LOGINNAME_BYTES = 50;
        private const int MAX_USERNAME_BYTES = 100;
        private const int MAX_DESC_BYTES = 4000;

        private const string SQL_SUCCESS = "UPDATE HIS_TREATMENT SET KBTT_RESULT = :{0}, KBTT_TIME = :{1}, KBTT_LOGINNAME = :{2}, KBTT_USERNAME = :{3}, KBTT_DESC = NULL WHERE ID = :{4}";

        //Ho so da khai bao thanh cong thi giu nguyen, khong ghi de bang ket qua loi (vd gui lai bi Bo bao trung)
        private const string SQL_FAIL = "UPDATE HIS_TREATMENT SET KBTT_RESULT = :{0}, KBTT_TIME = :{1}, KBTT_LOGINNAME = :{2}, KBTT_USERNAME = :{3}, KBTT_DESC = :{4} WHERE ID = :{5} AND (KBTT_RESULT IS NULL OR KBTT_RESULT <> :{6})";

        internal HisTreatmentUpdateKbttResult()
            : base()
        {

        }

        internal HisTreatmentUpdateKbttResult(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<HisTreatmentKbttResultSDO> data)
        {
            bool result = false;
            try
            {
                List<HisTreatmentKbttResultSDO> items = data != null ? data.Where(o => o != null && o.TreatmentId > 0).ToList() : null;
                if (!IsNotNullOrEmpty(items) || data.Count > MAX_ITEM_PER_CALL)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("UpdateKbttResult: danh sach trong hoac vuot " + MAX_ITEM_PER_CALL + " phan tu");
                    return false;
                }

                //Mot ho so gui trung trong lo thi lay ket qua sau cung
                items = items.GroupBy(o => o.TreatmentId).Select(g => g.Last()).ToList();

                long now = Inventec.Common.DateTime.Get.Now().Value;
                string loginname = TruncateByBytes(Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName(), MAX_LOGINNAME_BYTES);
                string username = TruncateByBytes(Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName(), MAX_USERNAME_BYTES);
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (HisTreatmentKbttResultSDO item in items)
                {
                    //Ho so khong ton tai thi cau lenh khong cap nhat dong nao, coi nhu bo qua
                    if (item.IsSuccess)
                    {
                        sqls.Add(String.Format(SQL_SUCCESS,
                            SqlBind.AddP(sqlParams, KbttResultOption.SUCCESS),
                            SqlBind.AddP(sqlParams, now),
                            SqlBind.AddP(sqlParams, loginname),
                            SqlBind.AddP(sqlParams, username),
                            SqlBind.AddP(sqlParams, item.TreatmentId)));
                    }
                    else
                    {
                        sqls.Add(String.Format(SQL_FAIL,
                            SqlBind.AddP(sqlParams, KbttResultOption.FAIL),
                            SqlBind.AddP(sqlParams, now),
                            SqlBind.AddP(sqlParams, loginname),
                            SqlBind.AddP(sqlParams, username),
                            SqlBind.AddP(sqlParams, TruncateByBytes(item.Description, MAX_DESC_BYTES)),
                            SqlBind.AddP(sqlParams, item.TreatmentId),
                            SqlBind.AddP(sqlParams, KbttResultOption.SUCCESS)));
                    }
                }

                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    throw new Exception("Cap nhat ket qua khai bao luu tru that bai");
                }

                LogSystem.Info(string.Format("UpdateKbttResult: ghi ket qua {0} ho so ({1} thanh cong), nguoi gui {2}. TreatmentIds: {3}",
                    items.Count, items.Count(o => o.IsSuccess), loginname, string.Join(",", items.Select(o => o.TreatmentId))));
                result = true;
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
        /// Cat chuoi theo so byte UTF-8 de khong vuot do dai cot VARCHAR2 (Oracle dem theo byte), khong cat giua ky tu
        /// </summary>
        private string TruncateByBytes(string value, int maxBytes)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            string trimmed = value.Trim();
            if (Encoding.UTF8.GetByteCount(trimmed) <= maxBytes)
            {
                return trimmed;
            }

            int bytes = 0;
            int length = 0;
            while (length < trimmed.Length)
            {
                int charCount = char.IsHighSurrogate(trimmed[length]) && length + 1 < trimmed.Length ? 2 : 1;
                int charBytes = Encoding.UTF8.GetByteCount(trimmed.Substring(length, charCount));
                if (bytes + charBytes > maxBytes)
                {
                    break;
                }
                bytes += charBytes;
                length += charCount;
            }
            return trimmed.Substring(0, length);
        }
    }
}
