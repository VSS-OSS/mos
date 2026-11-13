using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream
{
    /// <summary>
    /// Dung du lieu gui sang PACS Carestream tu cac entity cua HIS.
    /// Dung chung cho ca /api/neworder va /api/newreport de MaChiDinh luon thong nhat.
    /// </summary>
    internal class CarestreamMapper
    {
        private const string FEMALE = "F";
        private const string MALE = "M";
        private const string OTHER = "O";

        /// <summary>
        /// Sinh MaChiDinh - khoa doi chieu giua HIS va PACS, phai on dinh trong suot vong doi ca chup.
        /// Dung SERE_SERV.ID: duy nhat tuyet doi, map nguoc mot buoc, va nam trong gioi han varchar(16).
        /// </summary>
        internal static string MakeOrderCode(HIS_SERE_SERV sereServ)
        {
            return sereServ.ID.ToString();
        }

        /// <summary>
        /// Dung du lieu chi dinh gui sang PACS: POST /api/neworder
        /// </summary>
        internal static PacsCarestreamOrderTDO MakeOrder(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq,
            HIS_SERE_SERV sereServ, string trangThai)
        {
            PacsCarestreamOrderTDO data = new PacsCarestreamOrderTDO();

            data.MaChiDinh = MakeOrderCode(sereServ);
            data.ThoiGianChiDinh = serviceReq.INTRUCTION_TIME.ToString();
            data.MaBenhNhan = MakePatientCode(treatment, serviceReq);
            data.TenBenhNhan = Cut(serviceReq.TDL_PATIENT_NAME, 50);
            data.NgaySinh = MakeDob(serviceReq.TDL_PATIENT_DOB);
            data.GioiTinh = MakeGender(treatment);
            data.DiaChi = Cut(serviceReq.TDL_PATIENT_ADDRESS, 500);
            data.SDT = Cut(MakePhone(serviceReq), 20);
            data.NoiChiDinh = Cut(MakeRequestPlace(serviceReq), 50);
            data.MaBacSiChiDinh = Cut(MakeRequestDoctorCode(serviceReq), 25);
            data.TenBacSiChiDinh = Cut(serviceReq.REQUEST_USERNAME, 50);
            data.MaDichVu = Cut(sereServ.TDL_SERVICE_CODE, 25);
            data.TenDichVu = Cut(sereServ.TDL_SERVICE_NAME, 100);
            data.ChanDoan = Cut(serviceReq.ICD_NAME, 100);
            data.NhomDichVu = sereServ.TDL_PACS_TYPE_CODE;
            data.TrangThai = trangThai;

            return data;
        }

        /// <summary>
        /// Dung du lieu ket qua doc phim gui sang PACS: POST /api/newreport
        /// </summary>
        internal static PacsCarestreamReportTDO MakeReport(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq,
            HIS_SERE_SERV sereServ, HIS_SERE_SERV_EXT ext, string pdfBase64)
        {
            PacsCarestreamReportTDO data = new PacsCarestreamReportTDO();

            data.MaChiDinh = MakeOrderCode(sereServ);
            data.MaBenhNhan = MakePatientCode(treatment, serviceReq);
            data.MaBSDocPhim = Cut(MakeResultDoctorCode(ext), 25);
            data.TenBSDocPhim = Cut(ext.SUBCLINICAL_RESULT_USERNAME, 50);
            data.NgayKQ = MakeResultTime(serviceReq, ext);
            data.MoTa = ext.DESCRIPTION;
            data.KetLuan = Cut(ext.CONCLUDE, 500);
            data.GhiChu = Cut(ext.NOTE, 500);
            data.KQ_Base64 = pdfBase64;

            return data;
        }

        /// <summary>
        /// Mo ta ngan gon du lieu gui di, dung de ghi log.
        /// Khong bao gio chua KQ_Base64.
        /// </summary>
        internal static string DescribeReport(PacsCarestreamReportTDO data)
        {
            if (data == null) return "";
            return String.Format("MaChiDinh={0}, MaBenhNhan={1}, MaBSDocPhim={2}, NgayKQ={3}, CoFilePdf={4}",
                data.MaChiDinh, data.MaBenhNhan, data.MaBSDocPhim, data.NgayKQ,
                !String.IsNullOrWhiteSpace(data.KQ_Base64) ? "1" : "0");
        }

        /// <summary>
        /// Ma benh nhan gui sang PACS, ghep them tien to neu benh vien co cau hinh.
        /// </summary>
        private static string MakePatientCode(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq)
        {
            string code = treatment != null && !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CODE)
                ? treatment.TDL_PATIENT_CODE
                : serviceReq.TDL_PATIENT_CODE;

            string prefix = PacsCFG.PATIENT_CODE_PREFIX;
            if (!String.IsNullOrWhiteSpace(prefix))
            {
                code = prefix + code;
            }
            return Cut(code, 25);
        }

        private static string MakeGender(HIS_TREATMENT treatment)
        {
            if (treatment == null)
            {
                return OTHER;
            }
            if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE)
            {
                return FEMALE;
            }
            if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE)
            {
                return MALE;
            }
            return OTHER;
        }

        /// <summary>
        /// TDL_PATIENT_DOB luu dang yyyyMMddHHmmss, PACS can yyyyMMdd
        /// </summary>
        private static string MakeDob(long dob)
        {
            if (dob <= 0)
            {
                return null;
            }
            return ((dob - dob % 1000000) / 1000000).ToString();
        }

        private static string MakePhone(HIS_SERVICE_REQ serviceReq)
        {
            return !String.IsNullOrWhiteSpace(serviceReq.TDL_PATIENT_MOBILE)
                ? serviceReq.TDL_PATIENT_MOBILE
                : serviceReq.TDL_PATIENT_PHONE;
        }

        /// <summary>
        /// Noi chi dinh: phong hoac khoa, theo cau hinh MOS.PACS.REQUEST_ROOM.OPTION
        /// </summary>
        private static string MakeRequestPlace(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (PacsCFG.IS_ALLOW_REQUEST_ROOM)
                {
                    V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.REQUEST_ROOM_ID);
                    if (room != null)
                    {
                        return room.ROOM_NAME;
                    }
                }

                HIS_DEPARTMENT department = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.REQUEST_DEPARTMENT_ID);
                return department != null ? department.DEPARTMENT_NAME : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Ma bac si chi dinh: chung chi hanh nghe hoac ten dang nhap,
        /// theo cau hinh MOS.PACS.REQUEST_USER_INFO.OPTION
        /// </summary>
        private static string MakeRequestDoctorCode(HIS_SERVICE_REQ serviceReq)
        {
            return MakeEmployeeCode(serviceReq.REQUEST_LOGINNAME);
        }

        private static string MakeResultDoctorCode(HIS_SERE_SERV_EXT ext)
        {
            return MakeEmployeeCode(ext.SUBCLINICAL_RESULT_LOGINNAME);
        }

        private static string MakeEmployeeCode(string loginname)
        {
            if (String.IsNullOrWhiteSpace(loginname))
            {
                return null;
            }

            try
            {
                if (PacsCFG.REQUEST_USER_INFO_OPTION == PacsRequestUserInfoOption.DIPLOMA)
                {
                    HIS_EMPLOYEE employee = HisEmployeeCFG.DATA.FirstOrDefault(o => o.LOGINNAME == loginname);
                    if (employee != null && !String.IsNullOrWhiteSpace(employee.DIPLOMA))
                    {
                        return employee.DIPLOMA;
                    }
                    //khong co chung chi hanh nghe thi van gui ten dang nhap de PACS khong tu choi ban tin
                    LogSystem.Warn("Nhan vien khong co chung chi hanh nghe, gui ten dang nhap: " + loginname);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return loginname;
        }

        /// <summary>
        /// Ngay tra ket qua: uu tien thoi diem doc ket qua, roi den ket thuc dich vu, cuoi cung la ket thuc y lenh.
        /// </summary>
        private static string MakeResultTime(HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV_EXT ext)
        {
            long? time = ext.RESULT_READ_TIME ?? ext.END_TIME ?? serviceReq.FINISH_TIME;
            return time.HasValue ? time.Value.ToString() : null;
        }

        private static string Cut(string value, int maxLength)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return value;
            }
            return Inventec.Common.String.CountVi.SubStringVi(value, maxLength);
        }
    }
}
