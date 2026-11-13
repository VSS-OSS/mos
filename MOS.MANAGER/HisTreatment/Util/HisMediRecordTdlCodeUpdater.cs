using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMediRecord;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Util
{
    /// <summary>
    /// Cap nhat danh sach ma cua ho so benh an (HIS_MEDI_RECORD):
    /// TDL_TREATMENT_CODES, TDL_TREATMENT_IN_CODES, TDL_STORE_BORDEREAU_CODES.
    ///
    /// Idempotent: chi noi them khi ma chua ton tai. Bat buoc phai idempotent vi
    /// (1) trigger HIS_TREATMENT_11 cung ghi cac cot nay,
    /// (2) cac dot dieu tri ngoai tru trong cung nam DUNG CHUNG mot IN_CODE.
    ///
    /// Co RollbackData() vi API ket thuc dieu tri khong chay trong DB transaction,
    /// moi phan ghi phai co nhanh bu tru tuong ung.
    /// </summary>
    class HisMediRecordTdlCodeUpdater : BusinessBase
    {
        private const string SQL_UPDATE_TDL_CODES =
            "UPDATE HIS_MEDI_RECORD SET TDL_TREATMENT_CODES = :param1, TDL_TREATMENT_IN_CODES = :param2, TDL_STORE_BORDEREAU_CODES = :param3 WHERE ID = :param4";

        /// <summary>Cac ma DA THUC SU duoc them vao, phuc vu rollback bu tru</summary>
        private List<AppendedItem> appendedItems = new List<AppendedItem>();

        private class AppendedItem
        {
            internal long MediRecordId { get; set; }
            internal string TreatmentCode { get; set; }
            internal string InCode { get; set; }
            internal string StoreBordereauCode { get; set; }
        }

        internal HisMediRecordTdlCodeUpdater()
            : base()
        {

        }

        internal HisMediRecordTdlCodeUpdater(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        /// <summary>
        /// Noi ma dot dieu tri / ma vao vien / ma bang ke luu tru cua treatment vao ho so benh an
        /// </summary>
        /// <param name="mediRecordId">Id ho so benh an (tu benh an)</param>
        /// <param name="treatment">Dot dieu tri da duoc gan vao ho so benh an</param>
        internal bool AppendCodes(long mediRecordId, HIS_TREATMENT treatment)
        {
            bool result = false;
            try
            {
                if (mediRecordId <= 0 || treatment == null)
                {
                    return true;//khong co du lieu de cap nhat
                }

                HIS_MEDI_RECORD mediRecord = new HisMediRecordGet().GetById(mediRecordId);
                if (mediRecord == null)
                {
                    LogSystem.Warn("Khong tim thay HIS_MEDI_RECORD de cap nhat danh sach ma. MediRecordId=" + mediRecordId);
                    return false;
                }

                bool addedTreatmentCode;
                bool addedInCode;
                bool addedBordereauCode;
                string treatmentCodes = AppendCode(mediRecord.TDL_TREATMENT_CODES, treatment.TREATMENT_CODE, out addedTreatmentCode);
                string inCodes = AppendCode(mediRecord.TDL_TREATMENT_IN_CODES, treatment.IN_CODE, out addedInCode);
                string bordereauCodes = AppendCode(mediRecord.TDL_STORE_BORDEREAU_CODES, treatment.STORE_BORDEREAU_CODE, out addedBordereauCode);

                //Khong co gi thay doi thi khong update (tranh khoa hang ho so vo ich)
                if (string.Equals(treatmentCodes, mediRecord.TDL_TREATMENT_CODES)
                    && string.Equals(inCodes, mediRecord.TDL_TREATMENT_IN_CODES)
                    && string.Equals(bordereauCodes, mediRecord.TDL_STORE_BORDEREAU_CODES))
                {
                    return true;
                }

                if (!DAOWorker.SqlDAO.Execute(SQL_UPDATE_TDL_CODES, treatmentCodes, inCodes, bordereauCodes, mediRecordId))
                {
                    throw new Exception("Cap nhat danh sach ma cua HIS_MEDI_RECORD that bai. MediRecordId=" + mediRecordId);
                }

                //Chi ghi nhan nhung ma MINH them vao.
                //Vi du IN_CODE da co san (dung chung giua cac dot cung nam) thi khong ghi nhan
                //-> rollback se khong go mat so vao vien cua cac dot khac.
                if (addedTreatmentCode || addedInCode || addedBordereauCode)
                {
                    AppendedItem item = new AppendedItem();
                    item.MediRecordId = mediRecordId;
                    item.TreatmentCode = addedTreatmentCode ? treatment.TREATMENT_CODE : null;
                    item.InCode = addedInCode ? treatment.IN_CODE : null;
                    item.StoreBordereauCode = addedBordereauCode ? treatment.STORE_BORDEREAU_CODE : null;
                    this.appendedItems.Add(item);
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
        /// Bu tru: go dung nhung ma da them vao (API khong chay trong DB transaction).
        /// Khong go nhung ma von da ton tai truoc do.
        /// </summary>
        internal void RollbackData()
        {
            if (this.appendedItems == null || this.appendedItems.Count == 0)
            {
                return;
            }
            try
            {
                for (int i = this.appendedItems.Count - 1; i >= 0; i--)
                {
                    AppendedItem item = this.appendedItems[i];

                    HIS_MEDI_RECORD mediRecord = new HisMediRecordGet().GetById(item.MediRecordId);
                    if (mediRecord == null)
                    {
                        continue;//dong ho so da bi processor khac xoa -> khong con gi de go
                    }

                    string treatmentCodes = RemoveCode(mediRecord.TDL_TREATMENT_CODES, item.TreatmentCode);
                    string inCodes = RemoveCode(mediRecord.TDL_TREATMENT_IN_CODES, item.InCode);
                    string bordereauCodes = RemoveCode(mediRecord.TDL_STORE_BORDEREAU_CODES, item.StoreBordereauCode);

                    if (!DAOWorker.SqlDAO.Execute(SQL_UPDATE_TDL_CODES, treatmentCodes, inCodes, bordereauCodes, item.MediRecordId))
                    {
                        LogSystem.Warn("Rollback danh sach ma cua HIS_MEDI_RECORD that bai, can kiem tra lai. MediRecordId=" + item.MediRecordId);
                    }
                }
                this.appendedItems = new List<AppendedItem>();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// So sanh nam bat dau dieu tri voi nam luu tru cua ho so benh an.
        /// Nguyen tac: dot dieu tri thuoc ve dong luu tru cua NAM BAT DAU DIEU TRI.
        /// </summary>
        internal static bool IsSameStoreYear(long inTime, HIS_MEDI_RECORD mediRecord)
        {
            if (mediRecord == null || inTime <= 0)
            {
                return false;
            }

            decimal treatYear = GetYear(inTime);
            if (treatYear <= 0)
            {
                return false;
            }

            decimal storeYear = 0;
            if (mediRecord.VIR_STORE_YEAR.HasValue)
            {
                storeYear = mediRecord.VIR_STORE_YEAR.Value;
            }
            else if (mediRecord.STORE_TIME.HasValue)
            {
                storeYear = GetYear(mediRecord.STORE_TIME.Value);
            }

            return storeYear > 0 && treatYear == storeYear;
        }

        /// <summary>Lay nam tu thoi gian dang so (yyyyMMddHHmmss)</summary>
        private static decimal GetYear(long timeNumber)
        {
            string value = timeNumber.ToString();
            if (value.Length < 4)
            {
                return 0;
            }
            decimal year;
            return decimal.TryParse(value.Substring(0, 4), out year) ? year : 0;
        }

        /// <summary>
        /// Noi mot ma vao chuoi CSV. Bo qua neu ma rong hoac da ton tai.
        /// Dong thoi chuan hoa chuoi: loai bo phan tu rong dang "A,,B" hoac "A,".
        /// Giu nguyen thu tu cu -> ma moi luon nam cuoi (dung "trinh tu thoi gian phat sinh").
        /// </summary>
        private static string AppendCode(string codes, string code, out bool added)
        {
            added = false;

            List<string> exists = Split(codes);

            if (!string.IsNullOrWhiteSpace(code) && !exists.Contains(code.Trim()))
            {
                exists.Add(code.Trim());
                added = true;
            }

            return Join(exists);
        }

        /// <summary>Go mot ma khoi chuoi CSV</summary>
        private static string RemoveCode(string codes, string code)
        {
            List<string> exists = Split(codes);
            if (!string.IsNullOrWhiteSpace(code))
            {
                string trimmed = code.Trim();
                exists.RemoveAll(o => o == trimmed);
            }
            return Join(exists);
        }

        private static List<string> Split(string codes)
        {
            return string.IsNullOrWhiteSpace(codes)
                ? new List<string>()
                : codes.Split(',').Select(o => o.Trim()).Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
        }

        private static string Join(List<string> codes)
        {
            return codes != null && codes.Count > 0 ? string.Join(",", codes) : null;
        }
    }
}
