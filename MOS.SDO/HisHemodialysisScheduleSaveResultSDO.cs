using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Ket qua tao nhieu slot / sao chep lich: so them moi + so bi skip do trung (R6).
    /// </summary>
    public class HisHemodialysisScheduleSaveResultSDO
    {
        public int AddedCount { get; set; }
        public int SkippedCount { get; set; }
        public List<HIS_HEMODIALYSIS_SCHEDULE> AddedSchedules { get; set; }
    }
}
