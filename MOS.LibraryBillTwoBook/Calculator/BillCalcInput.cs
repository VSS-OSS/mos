using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    public class BillCalcInput
    {
        public HIS_SERE_SERV SereServ { get; set; }
        public HIS_SERE_SERV_BILL RecieptSSBill { get; set; } // null nếu không dùng
        public V_HIS_SERE_SERV_5 SereServ5 { get; set; }

        public long PatientTypeIdBhyt { get; set; }
        public long PatientTypeIdFee { get; set; }
        public long PatientTypeIdService { get; set; }
        public List<HIS_PATIENT_TYPE> LstPatientType { get; set; }
    }
}
