using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Doi tuong phuc vu ke don noi tru
    /// </summary>
    public class InPatientPresSDO : PrescriptionSDO
    {
        public List<long> InstructionTimes { get; set; }
        public long? RemedyCount { get; set; }
        public long? ExecuteGroupId { get; set; }
        public bool IsHomePres { get; set; }
        public long? KidneyServiceReqId { get; set; }

        public string TreatEyeTensionLeft { get; set; }
        public string TreatEyeTensionRight { get; set; }
        public string TreatEyesightLeft { get; set; }
        public string TreatEyesightRight { get; set; }
        public string TreatEyesightGlassLeft { get; set; }
        public string TreatEyesightGlassRight { get; set; }

        public PrescriptionType PrescriptionTypeId { get; set; }
        public List<TrackingInfoSDO> TrackingInfos { get; set; }

        public long? ExpMestReasonId { get; set; }
        public long? DrugStoreId { get; set; } //medi_stock_id
        public short? IsTemporaryPres { get; set; } //đơn tạm
        //3.1.1 - Danh dau nhom A (chay than, KHONG mang ve) sau khi tach don:
        //xu ly nhu "don phu" (IS_SUB_PRES) -> giu thuoc tren don (service_req_mety) nhung
        //KHONG sinh phieu xuat, KHONG tru kha dung. Chi split moi set = true.
        public bool IsSubPres { get; set; }
    }
}
