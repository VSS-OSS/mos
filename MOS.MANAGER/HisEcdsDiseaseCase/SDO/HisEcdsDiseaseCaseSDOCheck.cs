using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO
{
    /// <summary>Kiem tra goi du lieu dau vao HisEcdsDiseaseCaseSDO (mau HisAllergyCardSDOCheck).</summary>
    class HisEcdsDiseaseCaseSDOCheck : BusinessBase
    {
        internal HisEcdsDiseaseCaseSDOCheck()
            : base()
        {

        }

        internal HisEcdsDiseaseCaseSDOCheck(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Kiem tra goi du lieu hop le. Chuan hoa 2 danh sach con null -&gt; rong
        /// (ca khong sot ret / khong di chuyen deu hop le).
        /// </summary>
        internal bool ValidData(HisEcdsDiseaseCaseSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNull(data.DiseaseCase)) throw new ArgumentNullException("data.DiseaseCase");

                if (data.MalariaMedicines == null) data.MalariaMedicines = new List<HIS_ECDS_MALARIA_MEDICINE>();
                if (data.TravelHistories == null) data.TravelHistories = new List<HIS_ECDS_TRAVEL_HISTORY>();
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
