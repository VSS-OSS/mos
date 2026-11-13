using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisKskContract.Import
{
    /// <summary>
    /// Kiem tra trung benh nhan khi import danh sach kham suc khoe theo hop dong (57616).
    ///
    /// Can cu dinh danh la SO GIAY TO TUY THAN: CCCD hoac CMND, chi can mot trong hai.
    /// Doi chieu cheo voi ca hai cot CCCD_NUMBER va CMND_NUMBER cua benh nhan da co,
    /// vi mot so co the duoc luu o cot nay hoac cot kia tuy thoi diem tiep don.
    /// Dong import khong co ca hai so luon duoc xac dinh la benh nhan moi
    /// - KHONG doi chieu theo thong tin hanh chinh.
    ///
    /// Du lieu tra cuu duoc lay theo LO (mot lan goi DB cho ca file),
    /// KHONG duoc goi DB theo tung dong import.
    /// </summary>
    class KskPatientMatcher : BusinessBase
    {
        /// <summary>Tra cuu benh nhan da co theo so giay to tuy than (CCCD hoac CMND)</summary>
        private Dictionary<string, HIS_PATIENT> matchByIdentification = new Dictionary<string, HIS_PATIENT>();

        internal KskPatientMatcher()
            : base()
        {

        }

        internal KskPatientMatcher(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Chuan hoa chuoi truoc khi doi chieu: bo khoang trang thua o dau, cuoi
        /// va giua cac tu, khong phan biet chu hoa chu thuong.
        /// </summary>
        internal static string Normalize(string value)
        {
            if (String.IsNullOrWhiteSpace(value)) return null;

            StringBuilder builder = new StringBuilder();
            bool previousIsSpace = false;
            foreach (char c in value.Trim())
            {
                if (Char.IsWhiteSpace(c))
                {
                    if (!previousIsSpace) builder.Append(" ");
                    previousIsSpace = true;
                }
                else
                {
                    builder.Append(Char.ToLowerInvariant(c));
                    previousIsSpace = false;
                }
            }
            string result = builder.ToString().Trim();
            return result.Length > 0 ? result : null;
        }

        /// <summary>
        /// So giay to tuy than cua mot benh nhan: uu tien CCCD, khong co thi lay CMND.
        /// Tra ve null neu khong co ca hai.
        /// </summary>
        internal static string GetIdentificationNumber(HIS_PATIENT patient)
        {
            if (patient == null) return null;
            if (!String.IsNullOrWhiteSpace(patient.CCCD_NUMBER)) return patient.CCCD_NUMBER.Trim();
            if (!String.IsNullOrWhiteSpace(patient.CMND_NUMBER)) return patient.CMND_NUMBER.Trim();
            return null;
        }

        /// <summary>
        /// Nap truoc toan bo du lieu doi chieu cua ca file import.
        /// </summary>
        internal void Prepare(List<HisKskPatientSDO> rows)
        {
            try
            {
                if (rows == null || rows.Count <= 0) return;

                List<string> identificationNumbers = new List<string>();
                foreach (HisKskPatientSDO row in rows)
                {
                    if (row == null) continue;
                    string number = GetIdentificationNumber(row.Patient);
                    if (number != null) identificationNumbers.Add(number);
                }

                if (identificationNumbers.Count <= 0) return;

                List<HIS_PATIENT> patients = new HisPatientGet(new CommonParam())
                    .GetByIdentificationNumbers(identificationNumbers);
                if (patients == null || patients.Count <= 0) return;

                foreach (HIS_PATIENT patient in OrderByCreatedFirst(patients))
                {
                    // Danh chi muc theo CA HAI cot de doi chieu cheo: dong import ghi so o CMND
                    // van khop duoc benh nhan luu so do o CCCD va nguoc lai.
                    this.AddKey(patient.CCCD_NUMBER, patient);
                    this.AddKey(patient.CMND_NUMBER, patient);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.matchByIdentification.Clear();
            }
        }

        /// <summary>
        /// Danh sach da sap theo thu tu tao som nhat truoc nen chi nhan phan tu dau tien.
        /// Cac benh nhan cung so giay to xuat hien sau bi bo qua.
        /// </summary>
        private void AddKey(string number, HIS_PATIENT patient)
        {
            string key = Normalize(number);
            if (key == null) return;
            if (!this.matchByIdentification.ContainsKey(key))
            {
                this.matchByIdentification.Add(key, patient);
            }
        }

        /// <summary>
        /// Bo benh nhan da xoa mem va sap xep theo thu tu tao som nhat truoc.
        /// Dong import trung nhieu benh nhan se duoc gan vao benh nhan tao som nhat.
        /// </summary>
        private static IEnumerable<HIS_PATIENT> OrderByCreatedFirst(List<HIS_PATIENT> patients)
        {
            return patients
                .Where(o => o.IS_DELETE != Constant.IS_TRUE)
                .OrderBy(o => o.CREATE_TIME ?? 0)
                .ThenBy(o => o.ID);
        }

        /// <summary>
        /// Doi chieu mot dong import voi du lieu da co tren he thong theo so giay to tuy than.
        /// </summary>
        /// <param name="sdo">Dong import can doi chieu</param>
        /// <param name="matched">Benh nhan da co duoc xac dinh la trung</param>
        /// <returns>True neu xac dinh la benh nhan da co tren he thong</returns>
        internal bool TryMatch(HisKskPatientSDO sdo, out HIS_PATIENT matched)
        {
            matched = null;

            try
            {
                if (sdo == null) return false;

                string key = Normalize(GetIdentificationNumber(sdo.Patient));
                if (key == null) return false;

                return this.matchByIdentification.TryGetValue(key, out matched);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                matched = null;
                return false;
            }
        }

        /// <summary>
        /// Khoa dinh danh cua mot dong import, dung de phat hien nhieu dong trong cung
        /// mot file cung la mot benh nhan. Tra ve null neu dong khong co ca CCCD lan CMND -
        /// khi do khong co can cu de khang dinh hai dong la cung mot nguoi.
        /// </summary>
        internal static string BuildFileKey(HisKskPatientSDO sdo)
        {
            if (sdo == null) return null;

            string key = Normalize(GetIdentificationNumber(sdo.Patient));
            if (key == null) return null;

            return KskPatientMatchType.IDENTIFICATION + "|" + key;
        }
    }
}
