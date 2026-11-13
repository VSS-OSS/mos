using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisRecordInspectionImpFilter : FilterBase
    {
        /// <summary>
        /// Danh sach ho so dieu tri can lay thong tin tiep nhan giam dinh
        /// </summary>
        public List<long> TREATMENT_IDs { get; set; }
        /// <summary>
        /// Thoi diem nhap khau (tu), dinh dang yyyyMMddHHmmss
        /// </summary>
        public long? IMPORT_TIME_FROM { get; set; }
        /// <summary>
        /// Thoi diem nhap khau (den), dinh dang yyyyMMddHHmmss
        /// </summary>
        public long? IMPORT_TIME_TO { get; set; }

        public HisRecordInspectionImpFilter()
            : base()
        {
        }
    }
}
