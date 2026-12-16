using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisBloodAbo;
using MOS.MANAGER.HisBloodRh;
using MOS.MANAGER.HisBloodVolume;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;

namespace MOS.MANAGER.HisServiceReq.AssignService
{
    class ExternalBloodApiProcessor : BusinessBase
    {
        //vCong 62522: bao ro loi do ket noi / cau hinh / phia kho mau thay vi chi BugCode "du lieu dau vao khong hop le"
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Other("hệ thống kho máu Minh Tâm");
        private const string HEADLINE = "Gửi yêu cầu máu sang hệ thống kho máu Minh Tâm thất bại";
        private const string BASE_URL_CFG = "HIS.Desktop.Plugins.HisAssignBlood.MediStockExternal_MinhTam.BaseUrl";

        internal ExternalBloodApiProcessor()
            : base()
        {
        }

        internal ExternalBloodApiProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool SavePatient(HisServiceExternalBloodSDO data, HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq)
        {
            return this.Send(HEADLINE, true, () => this.PrepareRequestData(data, treatment, serviceReq));
        }

        /// <summary>
        /// BVNTP: gui 1 phieu cho 1 y lenh tui (chi dinh che pham mau theo tui). Dung chung API, thoi gian cho, cach nhan biet thanh cong
        /// voi SavePatient nhung KHONG ghi log noi dung phieu (co ho ten, dia chi, so the bao hiem cua benh nhan)
        /// </summary>
        /// <param name="headline">Cau bao loi mo dau, kem thu tu tui va ten che pham</param>
        internal bool SaveBloodBag(HIS_TREATMENT treatment, V_HIS_PATIENT patient, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV bloodSereServ, HIS_BLOOD_TYPE bloodType, int volume, string headline)
        {
            return this.Send(headline, false, () => this.PrepareBloodBagRequestData(treatment, patient, serviceReq, bloodSereServ, bloodType, volume));
        }

        /// <param name="logPayload">Ghi log noi dung phieu va phan hoi (giu nguyen hanh vi cu cua SavePatient)</param>
        private bool Send(string headline, bool logPayload, Func<object> makeRequestData)
        {
            bool result = false;
            string apiUrl = null;
            bool isCalling = false;
            try
            {
                string baseUrl = ConfigUtil.GetStrConfig(BASE_URL_CFG);
                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    LogSystem.Warn("Chua cau hinh BaseUrl cho API Kho mau Minh Tam");
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    IntegrationErrorUtil.Add(param, IntegrationErrorMessage.ConfigError(PARTNER,
                        headline + ": chưa cấu hình địa chỉ hệ thống kho máu (khóa " + BASE_URL_CFG + ")"));
                    return false;
                }

                apiUrl = string.Format("{0}/LisReceiver/web/SavePatient", baseUrl.TrimEnd('/'));

                var requestData = makeRequestData();
                string jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(requestData, Newtonsoft.Json.Formatting.Indented);
                if (logPayload)
                {
                    LogSystem.Info("API Kho mau Minh Tam - Request Data: " + jsonData);
                }

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                    isCalling = true;
                    HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                    string responseContent = response.Content.ReadAsStringAsync().Result;
                    isCalling = false;
                    if (logPayload)
                    {
                        LogSystem.Info("API Kho mau Minh Tam - Response Data: " + responseContent);
                    }
                    else
                    {
                        LogSystem.Info("API Kho mau Minh Tam - HTTP status: " + (int)response.StatusCode);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        try
                        {
                            var responseObj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(responseContent);
                            if (responseObj != null && responseObj.IsSuccess != null)
                            {
                                bool isSuccess = (bool)responseObj.IsSuccess;
                                if (isSuccess)
                                {
                                    result = true;
                                }
                                else
                                {
                                    string errorMessage = responseObj.ErrorMessage != null ? responseObj.ErrorMessage.ToString() : "IsSuccess = false, không kèm mô tả lỗi";
                                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                                    //vCong 62522: truoc day dua nguyen van loi kho mau len, nguoi dung khong biet loi tu dau
                                    IntegrationErrorUtil.Add(param, IntegrationErrorMessage.PartnerError(PARTNER, errorMessage, headline));
                                    result = false;
                                }
                            }
                            else
                            {
                                result = true;
                            }
                        }
                        catch
                        {
                            result = true;
                        }
                    }
                    else
                    {
                        string errorMessage = responseContent;
                        try
                        {
                            var errorObj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(responseContent);
                            if (errorObj != null && errorObj.ErrorMessage != null)
                            {
                                errorMessage = errorObj.ErrorMessage.ToString();
                            }
                        }
                        catch
                        {
                        }
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        //vCong 62522: HTTP loi -> phan loai theo ma (401/403/404 cau hinh, 502/503/504 ket noi, con lai phia kho mau)
                        IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(
                            IntegrationHttpError.FromStatus(PARTNER, apiUrl, (int)response.StatusCode, response.ReasonPhrase, errorMessage), PARTNER, null, headline));
                        result = false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Loi khi goi API Kho mau", ex);
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                //vCong 62522: truoc day khong co thong bao nao. Loi luc goi (mat ket noi, het thoi gian cho...) gan dia chi kho mau,
                //loi chuan bi du lieu truoc khi goi thi phan loai theo exception
                IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(
                    isCalling ? IntegrationHttpError.WrapCall(ex, PARTNER, apiUrl) : ex, PARTNER, null, headline));
                result = false;
            }
            return result;
        }

        /// <summary>
        /// BVNTP: phieu cua 1 y lenh tui: chi 1 dong che pham (so luong 1), khong co xet nghiem; nhom mau, Rh de trong
        /// (bac si ghi trong ghi chu, khong co cau truc)
        /// </summary>
        private object PrepareBloodBagRequestData(HIS_TREATMENT treatment, V_HIS_PATIENT patient, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV bloodSereServ, HIS_BLOOD_TYPE bloodType, int volume)
        {
            string dateTimeFormat = "dd/MM/yyyy HH:mm:ss";
            //Vien chot: thoi gian phieu = thoi gian y lenh
            string orderDate = DateTime.Now.ToString(dateTimeFormat);
            if (serviceReq.INTRUCTION_TIME > 0)
            {
                try
                {
                    orderDate = DateTime.ParseExact(serviceReq.INTRUCTION_TIME.ToString(), "yyyyMMddHHmmss", null).ToString(dateTimeFormat);
                }
                catch
                {
                    LogSystem.Warn("Khong parse duoc INTRUCTION_TIME, su dung thoi gian hien tai. SERVICE_REQ_CODE: " + serviceReq.SERVICE_REQ_CODE);
                }
            }

            string age = "";
            string sex = "";
            if (patient != null)
            {
                string dobStr = patient.DOB > 0 ? patient.DOB.ToString() : "";
                if (dobStr.Length >= 4)
                {
                    age = (DateTime.Now.Year - int.Parse(dobStr.Substring(0, 4))).ToString();
                }
                if (!string.IsNullOrWhiteSpace(patient.GENDER_NAME))
                {
                    sex = patient.GENDER_NAME.ToUpper().Contains("NAM") ? "M" : "F";
                }
            }

            V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.REQUEST_ROOM_ID);
            HIS_PATIENT_TYPE paty = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == bloodSereServ.PATIENT_TYPE_ID);

            List<object> listOrder = new List<object>();
            listOrder.Add(new
            {
                Quantity = "1",
                ElementID = bloodType.ELEMENT ?? "",
                Volume = volume
            });

            return new
            {
                PID = patient != null && !string.IsNullOrWhiteSpace(patient.PATIENT_CODE) ? patient.PATIENT_CODE : "",
                OrderID = serviceReq.SERVICE_REQ_CODE ?? "",
                SID = serviceReq.ASSIGN_TURN_CODE ?? "",
                ObjectID = paty != null && !string.IsNullOrWhiteSpace(paty.PATIENT_TYPE_CODE) ? paty.PATIENT_TYPE_CODE : "",
                TenDoiTuong = paty != null && !string.IsNullOrWhiteSpace(paty.PATIENT_TYPE_NAME) ? paty.PATIENT_TYPE_NAME : "",
                PatientName = patient != null && !string.IsNullOrWhiteSpace(patient.VIR_PATIENT_NAME) ? patient.VIR_PATIENT_NAME : "",
                InsureNumber = !string.IsNullOrWhiteSpace(treatment.TDL_HEIN_CARD_NUMBER) ? treatment.TDL_HEIN_CARD_NUMBER : "",
                TREATMENT_CODE = !string.IsNullOrWhiteSpace(treatment.TREATMENT_CODE) ? treatment.TREATMENT_CODE : "",
                OrderDate = orderDate,
                Age = age,
                Sex = sex,
                BloodGroup = "",
                Rh = "",
                Address = patient != null && !string.IsNullOrWhiteSpace(patient.VIR_ADDRESS) ? patient.VIR_ADDRESS : "",
                DoctorID = serviceReq.REQUEST_LOGINNAME ?? "",
                DoctorName = serviceReq.REQUEST_USERNAME ?? "",
                LocationID = requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.ROOM_CODE) ? requestRoom.ROOM_CODE : "",
                LocationName = requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.ROOM_NAME) ? requestRoom.ROOM_NAME : "",
                ListOrder = listOrder
            };
        }

        private object PrepareRequestData(HisServiceExternalBloodSDO data, HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                V_HIS_PATIENT patient = new HisPatientGet().GetViewById(treatment.PATIENT_ID);

                string dateTimeFormat = "dd/MM/yyyy HH:mm:ss";
                string orderDate = DateTime.Now.ToString(dateTimeFormat);
                if (data.InstructionTime > 0)
                {
                    try
                    {
                        DateTime instructionDateTime = DateTime.ParseExact(data.InstructionTime.ToString(), "yyyyMMddHHmmss", null);
                        orderDate = instructionDateTime.ToString(dateTimeFormat);
                    }
                    catch
                    {
                        LogSystem.Warn("Khong parse duoc InstructionTime, su dung thoi gian hien tai");
                    }
                }

                string age = "";
                string sex = "";
                if (patient != null)
                {
                    if (patient.DOB > 0)
                    {
                        string dobStr = patient.DOB.ToString();
                        if (dobStr.Length >= 4)
                        {
                            int birthYear = int.Parse(dobStr.Substring(0, 4));
                            age = (DateTime.Now.Year - birthYear).ToString();
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(patient.GENDER_NAME))
                    {
                        sex = patient.GENDER_NAME.ToUpper().Contains("NAM") ? "M" : "F";
                    }
                }

                string bloodGroup = "";
                string rh = "";
                if (data.BloodReqs != null && data.BloodReqs.Count > 0)
                {
                    var firstBloodReq = data.BloodReqs.First();
                    
                    if (firstBloodReq.BLOOD_ABO_ID > 0)
                    {
                        HIS_BLOOD_ABO bloodAbo = new HisBloodAboGet().GetById(firstBloodReq.BLOOD_ABO_ID);
                        if (bloodAbo != null && !string.IsNullOrWhiteSpace(bloodAbo.BLOOD_ABO_CODE))
                        {
                            bloodGroup = bloodAbo.BLOOD_ABO_CODE;
                        }
                    }

                    if (firstBloodReq.BLOOD_RH_ID > 0)
                    {
                        HIS_BLOOD_RH bloodRh = new HisBloodRhGet().GetById(firstBloodReq.BLOOD_RH_ID);
                        if (bloodRh != null && !string.IsNullOrWhiteSpace(bloodRh.BLOOD_RH_CODE))
                        {
                            rh = bloodRh.BLOOD_RH_CODE;
                        }
                    }
                }

                List<object> listOrder = new List<object>();
                if (data.BloodReqs != null && data.BloodReqs.Count > 0)
                {
                    foreach (var bloodReq in data.BloodReqs)
                    {
                        HIS_BLOOD_TYPE bloodType = HisBloodTypeCFG.DATA.FirstOrDefault(o => o.ID == bloodReq.BLOOD_TYPE_ID);
                        if (bloodType != null)
                        {
                            int volume = 0;
                            
                            if (bloodType.BLOOD_VOLUME_ID > 0)
                            {
                                HIS_BLOOD_VOLUME bloodVolume = new HisBloodVolumeGet().GetById(bloodType.BLOOD_VOLUME_ID);
                                if (bloodVolume != null && bloodVolume.VOLUME > 0)
                                {
                                    volume = (int)bloodVolume.VOLUME;
                                }
                            }
                            
                            listOrder.Add(new
                            {
                                Quantity = ((int)bloodReq.AMOUNT).ToString(),
                                ElementID = bloodType.ELEMENT ?? "",
                                Volume = volume
                            });
                        }
                    }
                }

                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.RequestRoomId);
                HIS_PATIENT_TYPE paty = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.TDL_PATIENT_TYPE_ID);

                var requestData = new
                {
                    PID = patient != null && !string.IsNullOrWhiteSpace(patient.PATIENT_CODE) ? patient.PATIENT_CODE : "",
                    OrderID = !string.IsNullOrWhiteSpace(serviceReq.SERVICE_REQ_CODE) ? serviceReq.SERVICE_REQ_CODE : "",
                    SID = !string.IsNullOrWhiteSpace(serviceReq.ASSIGN_TURN_CODE) ? serviceReq.ASSIGN_TURN_CODE : "",
                    ObjectID = paty != null && !string.IsNullOrWhiteSpace(paty.PATIENT_TYPE_CODE) ? paty.PATIENT_TYPE_CODE : "",
                    TenDoiTuong = paty != null && !string.IsNullOrWhiteSpace(paty.PATIENT_TYPE_NAME) ? paty.PATIENT_TYPE_NAME : "",
                    PatientName = patient != null && !string.IsNullOrWhiteSpace(patient.VIR_PATIENT_NAME) ? patient.VIR_PATIENT_NAME : "",
                    InsureNumber = !string.IsNullOrWhiteSpace(treatment.TDL_HEIN_CARD_NUMBER) ? treatment.TDL_HEIN_CARD_NUMBER : "",
                    TREATMENT_CODE = !string.IsNullOrWhiteSpace(treatment.TREATMENT_CODE) ? treatment.TREATMENT_CODE : "",
                    OrderDate = orderDate,
                    Age = age,
                    Sex = sex,
                    BloodGroup = bloodGroup,
                    Rh = rh,
                    Address = patient != null && !string.IsNullOrWhiteSpace(patient.VIR_ADDRESS) ? patient.VIR_ADDRESS : "",
                    DoctorID = !string.IsNullOrWhiteSpace(data.RequestLoginName) ? data.RequestLoginName : "",
                    DoctorName = !string.IsNullOrWhiteSpace(data.RequestUserName) ? data.RequestUserName : "",
                    LocationID = requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.ROOM_CODE) ? requestRoom.ROOM_CODE : "",
                    LocationName = requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.ROOM_NAME) ? requestRoom.ROOM_NAME : "",
                    ListOrder = listOrder
                };

                return requestData;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }
    }
}
