using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit.Payload
{
    /// <summary>
    /// Dung payload cho dich vu XET NGHIEM: thong tin hanh chinh cua phieu
    /// kem DanhSachThamSo la cac chi so co ket qua cua dich vu do.
    /// </summary>
    internal class EmrToolkitTestPayloadBuilder : IEmrToolkitPayloadBuilder
    {
        public object Build(EmrToolkitSereServADO sereServ, EmrToolkitPayloadContextADO context, ref string message)
        {
            try
            {
                if (sereServ == null || context == null || context.ServiceReq == null)
                {
                    message = "Thieu du lieu dau vao de dung payload";
                    return null;
                }

                List<EmrToolkitSereServTeinADO> teins = this.GetTeins(sereServ, context);
                if (teins.Count == 0)
                {
                    message = "Dich vu khong co chi so nao co ket qua";
                    return null;
                }

                //Cong doc MaQuanLy de tra ho so dieu tri — sai thi Submit bao loi 500 va
                //cap DuLieu/KeyGiaiMa da tieu thu mat. Chan tu day, khong goi cong.
                string maQuanLy = GetMaQuanLy(context);
                if (string.IsNullOrWhiteSpace(maQuanLy))
                {
                    message = "Ma quan ly ho so dieu tri khong phai so lon hon 0, cong se tu choi";
                    return null;
                }

                V_HIS_SERVICE service = this.GetService(sereServ.SERVICE_ID);
                EmrToolkitTestPayloadADO payload = new EmrToolkitTestPayloadADO();

                payload.MaQuanLy = maQuanLy;
                payload.SoDinhDanhBenhNhan = context.PatientIdentifier;
                payload.MaBenhNhan = context.ServiceReq.TDL_PATIENT_CODE;
                payload.TenBenhNhan = context.ServiceReq.TDL_PATIENT_NAME;
                payload.Tuoi = this.GetAge(context.ServiceReq.TDL_PATIENT_DOB);
                payload.GioiTinh = context.ServiceReq.TDL_PATIENT_GENDER_ID ?? 0;
                payload.MaCSKCB = context.MaCskcb;
                payload.MaDichVu = this.GetServiceCode(service, sereServ.SERVICE_ID);
                payload.TenDichVu = service != null ? service.SERVICE_NAME : null;
                payload.BacSiChiDinh = context.RequestUsername;
                payload.KyThuatVien = context.ExecuteUsername;
                payload.ThoiGianLayMau = ToIsoTime(context.ServiceReq.START_TIME ?? context.ServiceReq.INTRUCTION_TIME);
                payload.ThoiGianTraKetQua = ToIsoTime(context.ServiceReq.FINISH_TIME);

                foreach (EmrToolkitSereServTeinADO tein in teins)
                {
                    EmrToolkitTestIndexADO item = new EmrToolkitTestIndexADO();
                    item.MaDungChung = tein.MaDungChung();
                    item.TenXetNghiem = tein.TEST_INDEX_NAME;
                    item.KetQua = tein.VALUE;
                    item.DonVi = tein.TEST_INDEX_UNIT_NAME;
                    item.KhoangThamChieu = tein.DESCRIPTION;
                    payload.DanhSachThamSo.Add(item);

                    if (string.IsNullOrWhiteSpace(tein.COMMON_CODE))
                    {
                        LogSystem.Warn(string.Format(
                            "EMRTOOLKIT: chi so {0} chua khai ma dung chung, tam dung ma chi so cua vien khi gui len cong",
                            tein.TEST_INDEX_CODE));
                    }
                }

                return payload;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                message = EmrToolkitApiClient.Truncate(ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Ma quan ly ho so dieu tri gui len cong: HIS_TREATMENT.TREATMENT_CODE.
        /// Tra ve null khi ma khong phai so duong — de ben goi dung lai truoc khi ma hoa.
        /// </summary>
        private static string GetMaQuanLy(EmrToolkitPayloadContextADO context)
        {
            try
            {
                if (context == null || context.Treatment == null) return null;

                string code = (context.Treatment.TREATMENT_CODE ?? "").Trim();
                if (string.IsNullOrWhiteSpace(code)) return null;

                decimal value;
                if (!decimal.TryParse(code, out value) || value <= 0)
                {
                    LogSystem.Warn(string.Format(
                        "EMRTOOLKIT: ma quan ly {0} khong phai so lon hon 0, cong khong nhan. TreatmentId: {1}",
                        code, context.Treatment.ID));
                    return null;
                }

                return code;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Chi so co ket qua cua dich vu — bo cac chi so chua nhap gia tri</summary>
        private List<EmrToolkitSereServTeinADO> GetTeins(EmrToolkitSereServADO sereServ, EmrToolkitPayloadContextADO context)
        {
            try
            {
                if (!context.TeinBySereServId.ContainsKey(sereServ.ID)) return new List<EmrToolkitSereServTeinADO>();

                return context.TeinBySereServId[sereServ.ID]
                    .Where(o => !string.IsNullOrWhiteSpace(o.VALUE))
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return new List<EmrToolkitSereServTeinADO>();
            }
        }

        private V_HIS_SERVICE GetService(long? serviceId)
        {
            try
            {
                if (!serviceId.HasValue) return null;
                List<V_HIS_SERVICE> services = HisServiceCFG.DATA_VIEW;
                return services != null ? services.FirstOrDefault(o => o.ID == serviceId.Value) : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Ma dich vu gui len cong: ma ky thuat dung chung chinh la ma da khai voi cong BHYT.
        /// Chua khai thi tam dung ma dich vu cua vien kem canh bao.
        /// </summary>
        private string GetServiceCode(V_HIS_SERVICE service, long? serviceId)
        {
            try
            {
                if (service == null) return null;

                if (!string.IsNullOrWhiteSpace(service.HEIN_SERVICE_BHYT_CODE))
                {
                    return service.HEIN_SERVICE_BHYT_CODE.Trim();
                }

                LogSystem.Warn(string.Format(
                    "EMRTOOLKIT: dich vu {0} chua khai ma BHYT, tam dung ma dich vu cua vien khi gui len cong",
                    service.SERVICE_CODE));
                return service.SERVICE_CODE;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Tuoi tinh theo nam sinh, dang so nam</summary>
        private string GetAge(long? dob)
        {
            try
            {
                if (!dob.HasValue || dob.Value <= 0) return null;

                DateTime? birthDay = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(dob.Value);
                if (!birthDay.HasValue) return null;

                int age = DateTime.Now.Year - birthDay.Value.Year;
                if (DateTime.Now.Month < birthDay.Value.Month
                    || (DateTime.Now.Month == birthDay.Value.Month && DateTime.Now.Day < birthDay.Value.Day))
                {
                    age--;
                }
                return age >= 0 ? age.ToString() : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Thoi gian HIS dang so yyyyMMddHHmmss -> ISO 8601 cho cong</summary>
        internal static string ToIsoTime(long? timeNumber)
        {
            try
            {
                if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;

                DateTime? value = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(timeNumber.Value);
                return value.HasValue ? value.Value.ToString("yyyy-MM-ddTHH:mm:ss") : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
