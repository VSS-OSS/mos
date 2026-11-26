namespace MOS.SDO
{
    /// <summary>
    /// Input of api/HisTreatmentOutPaper/Save.
    /// Discharge paper content stored separately from HIS_TREATMENT / HIS_TREATMENT_EXT
    /// (does not affect XML130 or treatment finish).
    /// </summary>
    public class HisTreatmentOutPaperSDO
    {
        public long TreatmentId { get; set; }
        public string TreatmentMethod { get; set; }
        public string Advise { get; set; }
        public string Surgery { get; set; }
        public string ClinicalNote { get; set; }
        public string SubclinicalResult { get; set; }
    }
}
