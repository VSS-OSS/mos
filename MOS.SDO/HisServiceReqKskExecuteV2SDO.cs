using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceReqKskExecuteV2SDO
    {
        public long ServiceReqId { get; set; }
        public long RequestRoomId { get; set; }

        /// <summary>
        /// Ly do kham - nhap tu form KSK; null neu khong nhap. Do dai <= 500 ky tu.
        /// Map ve HIS_SERVICE_REQ.HOSPITALIZATION_REASON khi != null.
        /// </summary>
        public string HospitalizationReason { get; set; }

        /// <summary>
        /// Loai KSK (KSK_TYPE_ID) do client gui len theo quy uoc V_HIS_KSK_SYNC:
        /// 1 Nguoi 6-&lt;18, 2 Nguoi >=18, 3 Lai xe, 6-17 tre/hoc sinh...
        /// Khi != null: KskExecuteV2 tao san 1 dong HIS_KSK_SYNC trang thai "Chua dong bo" (=1)
        /// de ho so hien dung khi FE loc theo trang thai dong bo (null se khong khop filter =1).
        /// null -> khong tao HIS_KSK_SYNC.
        /// </summary>
        public short? KskTypeId { get; set; }

        public KskGeneralV2SDO KskGeneral { get; set; }
        public KskOverEighteenV2SDO KskOverEighteen { get; set; }
        public KskUnderEighteenV2SDO KskUnderEighteen { get; set; }
        public KskPeriodDriverV2SDO KskPeriodDriver { get; set; }
        public HisKskOccupationalV2SDO KskOccupationalV2 { get; set; }
        public KskUnderSix2SDO KskUnderSix { get; set; }
        /// <summary>Tab "Ksk tam than" - Giay kham suc khoe tam than (Mau 04, TT 25/2026/TT-BYT). null -> bo qua.</summary>
        public KskMental2SDO KskMental { get; set; }
        /// <summary>
        /// Tab "Ksk dinh ky lai xe o to" - Giay KSK dinh ky doi voi nguoi hanh nghe lai xe o to
        /// (Mau 06, TT 25/2026/TT-BYT). null -> bo qua (client cu khong gui).
        /// </summary>
        public KskProDriver2SDO KskProDriver { get; set; }

        public HIS_KSK_DRIVER_CAR HisKskDriverCar { get; set; }
        public HIS_KSK_OTHER HisKskOther { get; set; }
    }

    public class KskGeneralV2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_GENERAL HisKskGeneral { get; set; }
    }

    public class KskOverEighteenV2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_OVER_EIGHTEEN HisKskOverEighteen { get; set; }
        public List<HIS_PERIOD_DRIVER_DITY> HisPeriodDriverDitys { get; set; }
    }

    public class KskUnderEighteenV2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_UNDER_EIGHTEEN HisKskUnderEighteen { get; set; }
        public List<HIS_KSK_UNEI_VATY> HisKskUneiVatys { get; set; }
    }

    public class KskUnderSix2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_UNDER_SIX HisKskUnderSix { get; set; }
    }

    public class KskMental2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_MENTAL HisKskMental { get; set; }
    }

    /// <summary>
    /// Mau 06 TT 25/2026: giay KSK dinh ky nguoi hanh nghe lai xe o to (HIS_KSK_PRO_DRIVER) + sinh hieu
    /// + cau tra loi 21 cau tien su (HIS_PERIOD_DRIVER_DITY theo KSK_PRO_DRIVER_ID).
    /// </summary>
    public class KskProDriver2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_PRO_DRIVER HisKskProDriver { get; set; }
        public List<HIS_PERIOD_DRIVER_DITY> HisPeriodDriverDitys { get; set; }
    }

    public class KskPeriodDriverV2SDO
    {
        public HIS_KSK_PERIOD_DRIVER HisKskPeriodDriver { get; set; }
        public List<HIS_PERIOD_DRIVER_DITY> HisPeriodDriverDitys { get; set; }
    }

    public class KskExecuteResultV2SDO
    {
        public V_HIS_SERVICE_REQ HisServiceReq { get; set; }
        public HIS_KSK_GENERAL HisKskGeneral { get; set; }
        public HIS_KSK_OVER_EIGHTEEN HisKskOverEighteen { get; set; }
        public HIS_KSK_UNDER_EIGHTEEN HisKskUnderEighteen { get; set; }
        public HIS_KSK_PERIOD_DRIVER HisKskPeriodDriver { get; set; }
        public HIS_KSK_DRIVER_CAR HisKskDriverCar { get; set; }
        public HIS_KSK_OTHER HisKskOther { get; set; }
        public HIS_KSK_OCCUPATIONAL KskOccupational { get; set; }
        public HIS_KSK_UNDER_SIX KskUnderSix { get; set; }
        public HIS_KSK_MENTAL KskMental { get; set; }
        /// <summary>Giay Mau 06 vua luu (co ID, so giay).</summary>
        public HIS_KSK_PRO_DRIVER KskProDriver { get; set; }
    }

    public class HisKskOccupationalV2SDO
    {
        public HIS_DHST HisDhst { get; set; }
        public HIS_KSK_OCCUPATIONAL HisKskOccupational { get; set; }

    }
}
