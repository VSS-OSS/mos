using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisServiceReqExamRegisterSDO : AssignServiceSDO
    {
        //Profile data
        public HisPatientProfileSDO HisPatientProfile { get; set; }
        public long? AccountBookId { get; set; }
        public long? PayFormId { get; set; }
        public long? TransNumOrder { get; set; }
        public string CashierLoginName { get; set; }
        public string CashierUserName { get; set; }
        public long? CashierWorkingRoomId { get; set; }
        public bool IsAutoCreateBillForNonBhyt { get; set; }
        public bool IsAutoCreateDepositForNonBhyt { get; set; }
        public bool IsUsingEpayment { get; set; }

        /// <summary>
        /// Co xac nhan bo qua canh bao trung tiep don trong ngay.
        /// Khong gui (null) = client chua ho tro xac nhan, bo qua kiem tra.
        /// false = da ho tro nhung chua xac nhan. true = nhan vien da xac nhan, bo qua kiem tra
        /// </summary>
        public bool? IsConfirmDuplicateReception { get; set; }
    }
}
