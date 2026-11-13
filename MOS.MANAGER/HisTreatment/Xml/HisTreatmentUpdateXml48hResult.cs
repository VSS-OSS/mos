using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisTreatment.Xml
{
    /// <summary>
    /// Ghi ket qua tu dong xuat XML khi benh nhan vao khoa dieu tri du 48 gio (man hinh Xuat XML 130).
    /// Chi cap nhat 4 cot XML_48H_RESULT, XML_48H_TIME, XML_48H_FILE_PATH, XML_48H_DESC bang cau lenh rieng,
    /// khong chan theo trang thai ho so (da ket thuc dieu tri, da khoa vien phi van ghi duoc).
    /// 4 cot nay nam trong DenyUpdate cua HIS_TREATMENT nen cac duong cap nhat ho so khac khong ghi de duoc
    /// </summary>
    class HisTreatmentUpdateXml48hResult : BusinessBase
    {
        /// <summary>
        /// So ho so toi da mot luot goi
        /// </summary>
        private const int MAX_ITEM_PER_CALL = 200;

        /// <summary>
        /// Do dai toi da (byte) cua XML_48H_FILE_PATH (VARCHAR2(1000)) va XML_48H_DESC (VARCHAR2(4000))
        /// </summary>
        private const int MAX_FILE_PATH_BYTES = 1000;
        private const int MAX_DESC_BYTES = 4000;

        private const string SQL_SUCCESS = "UPDATE HIS_TREATMENT SET XML_48H_RESULT = :{0}, XML_48H_TIME = :{1}, XML_48H_FILE_PATH = :{2}, XML_48H_DESC = NULL WHERE ID = :{3}";

        //Ho so da xuat thanh cong thi giu nguyen, khong ghi de bang ket qua loi (vd 2 may cung xuat mot ho so)
        private const string SQL_FAIL = "UPDATE HIS_TREATMENT SET XML_48H_RESULT = :{0}, XML_48H_TIME = :{1}, XML_48H_FILE_PATH = NULL, XML_48H_DESC = :{2} WHERE ID = :{3} AND (XML_48H_RESULT IS NULL OR XML_48H_RESULT <> :{4})";

        internal HisTreatmentUpdateXml48hResult()
            : base()
        {

        }

        internal HisTreatmentUpdateXml48hResult(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<HisTreatmentXml48hResultSDO> data)
        {
            bool result = false;
            try
            {
                List<HisTreatmentXml48hResultSDO> items = data != null ? data.Where(o => o != null && o.TreatmentId > 0).ToList() : null;
                if (!IsNotNullOrEmpty(items) || data.Count > MAX_ITEM_PER_CALL)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("UpdateXml48hResult: danh sach trong hoac vuot " + MAX_ITEM_PER_CALL + " phan tu");
                    return false;
                }

                //Mot ho so gui trung trong lo thi lay ket qua sau cung
                items = items.GroupBy(o => o.TreatmentId).Select(g => g.Last()).ToList();

                long now = Inventec.Common.DateTime.Get.Now().Value;
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (HisTreatmentXml48hResultSDO item in items)
                {
                    //Ho so khong ton tai thi cau lenh khong cap nhat dong nao, coi nhu bo qua
                    if (item.IsSuccess)
                    {
                        sqls.Add(String.Format(SQL_SUCCESS,
                            SqlBind.AddP(sqlParams, Xml48hResultOption.SUCCESS),
                            SqlBind.AddP(sqlParams, now),
                            SqlBind.AddP(sqlParams, TruncateByBytes(item.FilePath, MAX_FILE_PATH_BYTES)),
                            SqlBind.AddP(sqlParams, item.TreatmentId)));
                    }
                    else
                    {
                        sqls.Add(String.Format(SQL_FAIL,
                            SqlBind.AddP(sqlParams, Xml48hResultOption.FAIL),
                            SqlBind.AddP(sqlParams, now),
                            SqlBind.AddP(sqlParams, TruncateByBytes(item.Description, MAX_DESC_BYTES)),
                            SqlBind.AddP(sqlParams, item.TreatmentId),
                            SqlBind.AddP(sqlParams, Xml48hResultOption.SUCCESS)));
                    }
                }

                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    throw new Exception("Cap nhat ket qua tu dong xuat XML 48 gio that bai");
                }

                LogSystem.Info(string.Format("UpdateXml48hResult: ghi ket qua {0} ho so ({1} thanh cong). TreatmentIds: {2}",
                    items.Count, items.Count(o => o.IsSuccess), string.Join(",", items.Select(o => o.TreatmentId))));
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
