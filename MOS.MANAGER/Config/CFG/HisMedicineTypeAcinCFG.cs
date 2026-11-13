using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMedicineTypeAcin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    public class HisMedicineTypeAcinCFG
    {
        private static bool approvalRequiredLoaded;
        private static List<V_HIS_MEDICINE_TYPE_ACIN> approvalRequired;
        public static List<V_HIS_MEDICINE_TYPE_ACIN> APPROVAL_REQUIRED
        {
            get
            {
                if (!approvalRequiredLoaded)
                {
                    HisMedicineTypeAcinViewFilterQuery filter = new HisMedicineTypeAcinViewFilterQuery();
                    filter.IS_APPROVAL_REQUIRED = true;
                    approvalRequired = new HisMedicineTypeAcinGet().GetView(filter);
                    approvalRequiredLoaded = true;
                }
                return approvalRequired;
            }
        }

        private static bool approvalRequiredMedicineTypeIdLoaded;
        private static List<long> approvalRequiredMedicineTypeIds;
        public static List<long> APPROVAL_REQUIRED_MEDICINE_TYPE_IDS
        {
            get
            {
                if (!approvalRequiredMedicineTypeIdLoaded)
                {
                    approvalRequiredMedicineTypeIds = APPROVAL_REQUIRED != null ? APPROVAL_REQUIRED.Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList() : null;
                    approvalRequiredMedicineTypeIdLoaded = true;
                }
                return approvalRequiredMedicineTypeIds;
            }
        }

        private static bool blockMedicineTypeIdLoaded;
        private static List<long> blockMedicineTypeIds;
        /// <summary>
        /// Cac MEDICINE_TYPE_ID thuoc hoat chat khang sinh can phe duyet muc Chan (APPROVAL_REQUIRED_LEVEL = 1).
        /// Muc Canh bao (= 2) hoac chua chon (null) khong nam trong danh sach nay.
        /// </summary>
        public static List<long> BLOCK_MEDICINE_TYPE_IDS
        {
            get
            {
                if (!blockMedicineTypeIdLoaded)
                {
                    blockMedicineTypeIds = APPROVAL_REQUIRED != null ? APPROVAL_REQUIRED.Where(o => o.APPROVAL_REQUIRED_LEVEL == 1).Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList() : null;
                    blockMedicineTypeIdLoaded = true;
                }
                return blockMedicineTypeIds;
            }
        }

        public static void Reload()
        {
            HisMedicineTypeAcinViewFilterQuery filter = new HisMedicineTypeAcinViewFilterQuery();
            filter.IS_APPROVAL_REQUIRED = true;
            approvalRequired = new HisMedicineTypeAcinGet().GetView(filter);
            approvalRequiredLoaded = true;

            approvalRequiredMedicineTypeIds = approvalRequired != null ? approvalRequired.Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList() : null;
            approvalRequiredMedicineTypeIdLoaded = true;

            blockMedicineTypeIds = approvalRequired != null ? approvalRequired.Where(o => o.APPROVAL_REQUIRED_LEVEL == 1).Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList() : null;
            blockMedicineTypeIdLoaded = true;
        }
    }
}
