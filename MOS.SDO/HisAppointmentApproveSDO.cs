using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    //Duyet kham lich hen (dat qua iHanoi) tren man Danh sach dat lich kham
    public class HisAppointmentApproveSDO
    {
        public long AppointmentId { get; set; }
        //Phong lam viec cua nguoi duyet
        public long RequestRoomId { get; set; }
        //Doi tuong sau khi da kiem tra the BHYT (BHYT hoac thu phi)
        public long PatientTypeId { get; set; }
        //Benh nhan cu tim thay theo CCCD/so the, null thi tao moi
        public long? PatientId { get; set; }
        //Thong tin the BHYT da kiem tra tren cong (HEIN_CARD_NUMBER, HEIN_CARD_FROM_TIME, HEIN_MEDI_ORG_CODE, RIGHT_ROUTE_CODE...)
        public HIS_PATIENT_TYPE_ALTER HisPatientTypeAlter { get; set; }
    }
}
