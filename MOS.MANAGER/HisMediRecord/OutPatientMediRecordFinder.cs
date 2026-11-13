using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMediRecord
{
    /// <summary>
    /// Tim ho so luu tru ngoai tru dang co cua benh nhan, de dot dieu tri moi
    /// thua huong ngay tu buoc tiep don (ma luu tru, loai benh an, vo benh an...).
    ///
    /// Khoa doi sanh duoc lam GIONG buoc ket thuc dieu tri
    /// (HisTreatmentFinish.ProcessMediRecord) de hai luong khong chon 2 ho so khac nhau.
    ///
    /// CHI TIM, KHONG TAO MOI: viec tao ho so va cap so luu tru van thuoc buoc ket thuc dieu tri.
    /// </summary>
    class OutPatientMediRecordFinder : BusinessBase
    {
        internal OutPatientMediRecordFinder()
            : base()
        {

        }

        internal OutPatientMediRecordFinder(CommonParam paramFind)
            : base(paramFind)
        {

        }

        /// <summary>
        /// Tim ho so luu tru cua benh nhan theo chuong trinh + nam bat dau dieu tri
        /// </summary>
        /// <param name="patientId">Benh nhan</param>
        /// <param name="programId">Chuong trinh dieu tri (phai co)</param>
        /// <param name="treatmentTypeId">Dien dieu tri - chi ap dung cho DIEU TRI NGOAI TRU</param>
        /// <param name="treatmentTime">Thoi diem bat dau dieu tri (yyyyMMddHHmmss)</param>
        /// <param name="isCapd">Ho so CAPD hay khong</param>
        /// <returns>Ho so tao som nhat thoa dieu kien, null neu khong co</returns>
        internal HIS_MEDI_RECORD Find(long patientId, long? programId, long? treatmentTypeId, long treatmentTime, bool isCapd)
        {
            try
            {
                //Chi ap dung cho dien DIEU TRI NGOAI TRU va bat buoc phai co chuong trinh
                if (patientId <= 0
                    || !programId.HasValue
                    || !treatmentTypeId.HasValue
                    || treatmentTypeId.Value != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU)
                {
                    return null;
                }

                string timeStr = treatmentTime > 0 ? treatmentTime.ToString() : null;
                if (string.IsNullOrWhiteSpace(timeStr) || timeStr.Length < 4)
                {
                    return null;
                }

                decimal storeYear;
                if (!decimal.TryParse(timeStr.Substring(0, 4), out storeYear))
                {
                    return null;
                }

                HisMediRecordFilterQuery filter = new HisMediRecordFilterQuery();
                filter.PATIENT_ID = patientId;
                filter.PROGRAM_ID = programId.Value;
                filter.VIR_STORE_YEAR__EQUAL = storeYear;

                //Giu giong buoc ket thuc dieu tri: tach rieng ho so CAPD
                string storeSuffix = "CAPD/" + timeStr.Substring(2, 2);
                if (HisTreatmentCFG.STORE_CODE_OPTION == (int)HisTreatmentCFG.StoreCodeOption.OPTION10 && isCapd)
                {
                    filter.STORE_CODE__END_WITH = storeSuffix;
                }

                List<HIS_MEDI_RECORD> mediRecords = new HisMediRecordGet().Get(filter);
                if (mediRecords == null || mediRecords.Count == 0)
                {
                    return null;
                }

                //Ho so khong phai CAPD thi khong duoc lay nham ho so CAPD
                if (!isCapd)
                {
                    mediRecords = mediRecords.Where(o => o.STORE_CODE != null && !o.STORE_CODE.EndsWith(storeSuffix)).ToList();
                }

                //Bo qua ho so dang bi khoa (giong HisMediRecordCheck.IsUnLock)
                mediRecords = mediRecords.Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();
                if (mediRecords.Count == 0)
                {
                    return null;
                }

                //Lay ho so tao som nhat
                return mediRecords.OrderBy(o => o.CREATE_TIME).ThenBy(o => o.ID).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
