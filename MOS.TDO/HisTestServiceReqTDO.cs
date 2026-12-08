using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class HisTestServiceReqTDO
    {
        public string PatientCode { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string ServiceReqCode { get; set; }
        public string OriginalServiceReqCode { get; set; }
        public long DateOfBirth { get; set; }
        public long CreateTime { get; set; }
        public long InstructionTime { get; set; }
        public string HeinCardNumber { get; set; }
        public string IcdCode { get; set; }
        public string IcdName { get; set; }
        public string HeinMediOrgCode { get; set; }
        public string HeinMediOrgName { get; set; }
        public string RequestLoginName { get; set; }
        public string RequestUserName { get; set; }
        public string RequestRoomName { get; set; }
        public string RequestRoomCode { get; set; }
        public string RequestDepartmentName { get; set; }
        public string RequestDepartmentCode { get; set; }
        public string PatientTypeName { get; set; }
        public string PatientTypeCode { get; set; }
        public string TreatmentTypeCode { get; set; }
        public string TreatmentTypeName { get; set; }
        public string TreatmentCode { get; set; }
        public string TurnCode { get; set; }
        public string ExecuteRoomName { get; set; }
        public string ExecuteRoomCode { get; set; }
        public string ExecuteDepartmentName { get; set; }
        public string ExecuteDepartmentCode { get; set; }
        public long? SamplingNumOrder { get; set; }
        public string PhoneNumber { get; set; }
        public string TestSampleTypeCode { get; set; }
        public string TestSampleTypeName { get; set; }
        public string CmndNumber { get; set; }
        public string CccdNumber { get; set; }
        public string PassportNumber { get; set; }

        public string NationalName { get; set; }
        public long Priority { get; set; }
        public string KskContractCode { get; set; }

        public string OriginalBarcode { get; set; }
        public long? SampleTime { get; set; }
        public string SampleLoginName { get; set; }
        public string SampleUserName { get; set; }
        public long? ReceiveSampleTime { get; set; }
        public string ReceiveSampleLoginname { get; set; }
        public string ReceiveSampleUsername { get; set; }

        public string IcdSubCode { get; set; }
        public string IcdText { get; set; }
        public long? HeinCardFromTime { get; set; }
        public long? HeinCardToTime { get; set; }

        public string PaanPositionCode { get; set; }//ma vi tri sinh thiet
        public string PaanPositionName { get; set; }
        public string PaanLiquidCode { get; set; }//Mã dung dịch cố định
        public string PaanLiquidName { get; set; }
        public long? LiquidTime { get; set; }//Thời gian cố định
        public long? InTime { get; set; }
        public long? ClinicalInTime { get; set; }//Thời gian vào điều trị

        public bool IsTreatmentFinish { get; set; } //trang thai ket thuc dieu tri, neu IS_PAUSE = 1 trong V_HIS_TREATMENT_FEE_1 IsTreatmentFinish = true va nguoc lai
        
        //Nhận giá trị true khi thỏa mãn đồng thời các điều kiện
        //Y lệnh không ở trạng thái hoàn thành(SERVICE_REQ_STT_ID khác 3(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)  trong HIS_SERVICE_REQ)
        //Hoặc thỏa mãn 1 trong các điều kiện
        //Hồ sơ chưa kết thúc điều trị(IS_PAUSE khác 1)
        //Hồ sơ đã kết thúc điều trị(IS_PAUSE = 1) và y lệnh không bắt buộc hoàn thành(IS_NOT_REQUIRED_COMPLETE = 1)
        //Ngước lại nhận giá trị false.
        public bool AllowUpdateResult { get; set; }

        public string Note { get; set; }
        public List<HisTestServiceTypeTDO> TestServiceTypeList { get; set; }

        //Thong tin bo sung cho LIS Labconn (viec 62057). Mac dinh "" de truong luon co trong JSON tra ve
        //(ApiResult bo qua truong null), khong co du lieu thi tra ""
        public string RelativeName { get; set; } //Ten nguoi than (TDL_PATIENT_RELATIVE_NAME)
        public string AssignReason { get; set; } //Ly do chi dinh: o "Ghi chu" man Chi dinh dich vu (HIS_SERVICE_REQ.DESCRIPTION)
        public string Height { get; set; } //Chieu cao (cm), lan do sinh hieu gan nhat co HEIGHT > 0
        public string Weight { get; set; } //Can nang (kg), lan do sinh hieu gan nhat co WEIGHT > 0
        public string BloodPressure { get; set; } //Huyet ap dang "120/80", lan do gan nhat co du ca 2 chi so > 0
        public string GestationalAge { get; set; } //Tuoi thai: HIS chua co cho nhap luc chi dinh, luon ""
        public string Para { get; set; } //PARA: HIS chua co cho nhap, luon ""

        public HisTestServiceReqTDO()
        {
            this.RelativeName = "";
            this.AssignReason = "";
            this.Height = "";
            this.Weight = "";
            this.BloodPressure = "";
            this.GestationalAge = "";
            this.Para = "";
        }
    }
}
