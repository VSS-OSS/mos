using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu tong hop cua ho so KSK (theo SERVICE_REQ_ID / TREATMENT_ID): tat ca cac bang lien quan
    /// (tru V_HIS_BABY). DHST duoc gom theo cac DHST_ID xuat hien tren cac ban ghi KSK + y lenh.
    /// Xem HisKskSyncController.GetKskData.
    /// </summary>
    public class HisKskDataSDO
    {
        #region Dot 1 - 8 bang KSK chinh + ho so lien quan (theo y lenh)
        public List<HIS_KSK_GENERAL> HisKskGenerals { get; set; }
        public List<HIS_KSK_OCCUPATIONAL> HisKskOccupationals { get; set; }
        public List<HIS_KSK_OVER_EIGHTEEN> HisKskOverEighteens { get; set; }
        public List<HIS_KSK_UNDER_EIGHTEEN> HisKskUnderEighteens { get; set; }
        public List<HIS_KSK_UNDER_SIX> HisKskUnderSixs { get; set; }
        public List<HIS_KSK_MENTAL> HisKskMentals { get; set; }
        /// <summary>Giay KSK dinh ky nguoi hanh nghe lai xe o to - Mau 06 TT 25/2026.</summary>
        public List<HIS_KSK_PRO_DRIVER> HisKskProDrivers { get; set; }
        public List<HIS_KSK_DRIVER_CAR> HisKskDriverCars { get; set; }
        public List<HIS_KSK_PERIOD_DRIVER> HisKskPeriodDrivers { get; set; }
        public List<HIS_KSK_OTHER> HisKskOthers { get; set; }
        public List<HIS_TREATMENT> HisTreatments { get; set; }
        public List<HIS_KSK_CONTRACT> HisKskContracts { get; set; }
        #endregion

        #region Dot 2 - du lieu con lay tu ID tren ban ghi KSK
        public List<HIS_DHST> HisDhsts { get; set; }
        public List<HIS_KSK_UNEI_VATY> HisKskUneiVatys { get; set; }
        public List<HIS_PERIOD_DRIVER_DITY> HisPeriodDriverDitys { get; set; }
        #endregion

        #region Dot 3 - danh muc theo ID xuat hien o dot 2
        public List<HIS_VACCINE_TYPE> HisVaccineTypes { get; set; }
        public List<HIS_DISEASE_TYPE> HisDiseaseTypes { get; set; }
        #endregion
    }
}
