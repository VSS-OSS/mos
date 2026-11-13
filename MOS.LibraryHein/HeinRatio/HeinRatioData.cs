
namespace MOS.LibraryHein.Bhyt.HeinRatio
{
    class HeinRatioData
    {
        public string HeinBenefitCode { get; set; }
        public string HeinRatioTypeCode { get; set; }
        public string HeinLevel { get; set; }
        public string FacilityClassCode { get; set; }
        public string TreatmentTypeCode { get; set; }
        public string UpToStandardCode { get; set; }
        public string RightRouteCode { get; set; }
        public bool? NotOverLimit { get; set; }
        public long? PointFrom { get; set; }
        public long? PointTo { get; set; }
        public decimal Ratio { get; set; }
        public string FormerLevelCode { get; set; }

        public HeinRatioData()
        {
        }

        public HeinRatioData(string heinBenefitCode, string heinRatioTypeCode, string heinLevel, string treatmentTypeCode, string upToStandardCode, string rightRouteCode, bool? notOverLimit, decimal ratio)
        {
            this.HeinBenefitCode = heinBenefitCode;
            this.HeinRatioTypeCode = heinRatioTypeCode;
            this.HeinLevel = heinLevel;
            this.TreatmentTypeCode = treatmentTypeCode;
            this.UpToStandardCode = upToStandardCode;
            this.RightRouteCode = rightRouteCode;
            this.NotOverLimit = notOverLimit;
            this.Ratio = ratio;
        }

        public HeinRatioData(string heinBenefitCode, string heinRatioTypeCode, string heinLevel,
    string treatmentTypeCode, string upToStandardCode, string rightRouteCode,
    string facilityClassCode, string formerLevelCode,
    long? pointFrom, long? pointTo, decimal ratio)
            : this(heinBenefitCode, heinRatioTypeCode, heinLevel, treatmentTypeCode, upToStandardCode, rightRouteCode, facilityClassCode, formerLevelCode, pointFrom, pointTo, null, ratio)
        {
        }

        public HeinRatioData(string heinBenefitCode, string heinRatioTypeCode, string heinLevel,
    string treatmentTypeCode, string upToStandardCode, string rightRouteCode,
    string facilityClassCode, string formerLevelCode,
    long? pointFrom, long? pointTo, bool? notOverLimit, decimal ratio)
        {
            this.HeinBenefitCode = heinBenefitCode;
            this.HeinRatioTypeCode = heinRatioTypeCode;
            this.HeinLevel = heinLevel;
            this.TreatmentTypeCode = treatmentTypeCode;
            this.UpToStandardCode = upToStandardCode;
            this.RightRouteCode = rightRouteCode;
            this.FacilityClassCode = facilityClassCode;
            this.FormerLevelCode = formerLevelCode;
            this.PointFrom = pointFrom;
            this.PointTo = pointTo;
            this.Ratio = ratio;
            this.NotOverLimit = notOverLimit;
        }
    }
}
