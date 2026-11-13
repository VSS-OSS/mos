using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Ket qua doc day du 1 ca benh ECDS theo ma ho so dieu tri (GetFull):
    /// </summary>
    public class HisEcdsDiseaseCaseFullSDO
    {
        /// <summary>Ca benh (cha) - lay tu view V_HIS_ECDS_DISEASE_CASE.</summary>
        public V_HIS_ECDS_DISEASE_CASE DiseaseCase { get; set; }
    }
}
