using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class AssignServiceLoadSDO
    {
        public long TreatmentId { get; set; }
        public long? DepartmentId { get; set; }
    }

//    Chức năng chỉ định dịch vụ hiện khi mở chức năng đáng sử lý nhiều api và thuật toán sử lý dữ liệu dài, cần cải thiện khả năng sử lý khi mở chức năng.
//Những api hiện có thể tối ưu gồm
//+ api/HisCashierRoom/GetView (hiện đang lấy all ko có điều kiện filter)
//+ api/HisTreatmentBedRoom/GetView (hiện tại đang lấy theo treatmentId đc chuyền vào)
//+ api/HisPatient/Get (hiện đang lấy HIS_PATIENT theo patient_id từ treatmentID đc chuyền vào)
//+ /api/HisSereServ/Get (lấy các dịch vụ theo hồ sơ treatmentId)
//+ api/HisService/GetView (lấy dịch vụ theo sere_serv lấy dc từ api trên)
//+ api/HisAppointmentServ/Get (lấy các HIS_APPOINTMENT_SERV theo treatment trường hợp ko có currentSereServ và currentSereServInEkip )
//+ api/HisTracking/Get (lấy HIS_TRACKING theo treatmentId và DEPARTMENT_ID từ v_his_room )
//+ api/HisTreatment/GetFeeView (lấy V_HIS_TREATMENT_FEE theo treatmentId)
//+ api/HisDHST/Get (lấy DHST treo treatmentId)

    public class AssignServiceLoadResultSDO
    {
        public List<V_HIS_CASHIER_ROOM> LstVCashierRooms { get; set; }
        public List<V_HIS_TREATMENT_BED_ROOM> LstVTreatmentBedRooms { get; set; }
        public HIS_PATIENT Patient { get; set; }
        public List<HIS_SERE_SERV> LstSereServs { get; set; }
        public List<V_HIS_SERVICE> LstVService { get; set; }
        public V_HIS_TREATMENT_FEE VTreatmentFee { get; set; }
        public List<HIS_TRACKING> LstTracking { get; set; }
        public List<HIS_DHST> LstDhst { get; set; }
    }
}
