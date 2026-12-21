using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBaby.CreateTreatment
{
    /// <summary>
    /// TK-751: keep HIS_BABY.BABY_TREATMENT_ID when a business deletes the babies of a mother and inserts them again
    /// (treatment finish / update end info send the whole baby list).
    /// </summary>
    static class HisBabyTreatmentLinkUtil
    {
        /// <summary>
        /// Copy the link of an old baby to the new baby that has the same order, birth time and gender.
        /// Only an exact and unique match is linked; otherwise the link is dropped (logged) and the baby treatment
        /// can be linked again from the newborn screen.
        /// </summary>
        internal static void CarryOver(List<HIS_BABY> olds, List<HIS_BABY> news)
        {
            try
            {
                if (olds == null || news == null)
                {
                    return;
                }
                List<HIS_BABY> linkedOlds = olds.Where(o => o.BABY_TREATMENT_ID.HasValue).ToList();
                foreach (HIS_BABY old in linkedOlds)
                {
                    List<HIS_BABY> matches = news.Where(n => !n.BABY_TREATMENT_ID.HasValue
                        && n.BABY_ORDER == old.BABY_ORDER
                        && n.BORN_TIME == old.BORN_TIME
                        && n.GENDER_ID == old.GENDER_ID).ToList();
                    if (matches.Count == 1)
                    {
                        matches[0].BABY_TREATMENT_ID = old.BABY_TREATMENT_ID;
                    }
                    else
                    {
                        LogSystem.Warn("Khong giu duoc lien ket ho so cua tre khi ghi lai danh sach tre (khong khop duy nhat theo thu tu, gio sinh, gioi tinh)."
                            + " TREATMENT_ID me=" + old.TREATMENT_ID + ", BABY_ID cu=" + old.ID + ", BABY_TREATMENT_ID=" + old.BABY_TREATMENT_ID + ", so dong khop=" + matches.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
