using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisExamRegisterDkkSDO
    {
        public string CardCode { get; set; }
        public string CardServiceCode { get; set; }
        public string PeopleCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long Dob { get; set; }
        public long RequestRoomId { get; set; }
        public short? IsHasNotDayDob { get; set; }
        public string GenderCode { get; set; }
        public string BhytNumber { get; set; }
        public long? BhytFromTime { get; set; }
        public long? BhytToTime { get; set; }
        public string BhytAddress { get; set; }
        public string MediOrgCode { get; set; }
        public string MediOrgName { get; set; }
        public string LiveCode { get; set; }
        public string HospitalCode { get; set; }
        public string ServiceCode { get; set; }
        public string RoomCode { get; set; }
        public string PatientTypeCode { get; set; }
        public long RegisterDate { get; set; }
        public string RegisterReason { get; set; }
        public string RegisterSymptom { get; set; }
        public bool Join5Year { get; set; }
        public bool Paid6Month { get; set; }
        public string PeopleRegisterCode { get; set; }
        public long? PatientId { get; set; }

        public string Address { get; set; }
        public string CccdNumber { get; set; }
        public long? CccdDate { get; set; }
        public string CccdPlace { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string EthnicCode { get; set; }
        public string EthnicName { get; set; }
        public string CommuneCode { get; set; }
        public string CommuneName { get; set; }
        public string DistrictCode { get; set; }
        public string DistrictName { get; set; }
        public string ProvinceCode { get; set; }
        public string ProvinceName { get; set; }
        public string PatientAvatar { get; set; }//chuỗi mã hóa base64 của file ảnh

        public string CareerCode { get; set; }
        public string MpsNationalCode { get; set; }

        public bool IsPriority { get; set; } //La doi tuong bn uu tien
        public bool IsRegisterByApp { get; set; }
        public bool IsNotRequireFee { get; set; } //la thu sau

        //Cac co BN: true = danh dau; false = giu nguyen co dang luu cua BN
        public bool IsChronic { get; set; } //Man tinh
        public bool IsTuberculosis { get; set; } //BN lao
        public bool IsHiv { get; set; } //BN HIV/AIDS
        public bool IsCapd { get; set; } //BN CAPD

        //Thong tin nguoi nha
        public string RelativeName { get; set; }
        public string RelativeType { get; set; }
        public string RelativeAddress { get; set; }
        public string RelativePhone { get; set; }
        public string RelativeCmndNumber { get; set; }

        public string Weight { get; set; }
        public string Height { get; set; }
        public string Temperature { get; set; }

        //Danh sach dich vu / phong kham can dang ky (dang ky nhieu phong kham trong 1 lan tiep don).
        //Neu co du lieu thi se duoc uu tien su dung thay cho cap ServiceCode/RoomCode (chi dang ky duoc 1 dich vu)
        public List<ServiceReqDetailSDO> ServiceReqDetails { get; set; }
    }
}
