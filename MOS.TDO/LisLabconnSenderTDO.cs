using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class LisLabconnSenderTDO
    {
        public string MaHS { get; set; }
        public string MaBN { get; set; }
        public string HoTen { get; set; }
        public long NamSinh { get; set; }
        public string NgayChiDinh { get; set; }
        public string GioiTinh { get; set; }
        public long SLDichVu { get; set; }
        public string GhiChu { get; set; }
    }

    public class UpdatePatientInfoTDO
    {
        public string MaHoSo { get; set; }
        public string NgayChiDinh { get; set; }
        public string SoBH { get; set; }
        public string MaBN { get; set; }
        public string HoTen { get; set; }
        public long NamSinh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string ChanDoan { get; set; }
        public bool CapCuu { get; set; }
    }

    public class LabconnResponseTDO
    {
        public string ErrorMessage { get; set; }
        public bool IsSuccess { get; set; }
    }

    public class UpdatePatientInfoV2TDO
    {
        public string PatientId { get; set; }
        public string PatientName { get; set; }
        public string Sex { get; set; }
        public string DateOfBirth { get; set; }
        public string InsureNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string CitizenIdentity { get; set; }
        public string Nationality { get; set; }
    }

    public class LabconnV2ResponseTDO
    {
        public LabconnErrResponseTDO Err { get; set; }
        public bool IsSuccess { get; set; }
    }

    public class LabconnErrResponseTDO
    {
        public string MsgCode { get; set; }
        public string MsgString { get; set; }
    }


}
