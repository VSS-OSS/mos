using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisEventsCausesDeath;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.Config;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http;
using MOS.UTILITY;
using System.Xml.Linq;
using Newtonsoft.Json;
using MOS.MANAGER.HisTreatment;
using System.Threading;

namespace MOS.MANAGER.HisSevereIllnessInfo
{
    class HisSevereIllnessInfoDeathCaseSync : BusinessBase
    {
        internal HisSevereIllnessInfoDeathCaseSync()
            : base()
        {
            this.Init();
        }

        internal HisSevereIllnessInfoDeathCaseSync(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        #region vCong 62522: phan loai nguon loi khi dong bo ca tu vong len he thong quan ly tu vong

        private static readonly IntegrationPartner PARTNER = IntegrationPartner.HealthPortal("hệ thống báo cáo ca tử vong (Bộ Y tế)");
        private const MOS.LibraryMessage.Message.Enum MSG_LOGIN = MOS.LibraryMessage.Message.Enum.HisSevereIllnessInfo_DangNhapThatBai;
        private const string CONFIG_KEY = "MOS.HIS_SEVERE_ILLNESS_INFO.SYNC_INFO";
        private const string HEADLINE_SEND = "Gửi thông tin ca tử vong lên hệ thống báo cáo ca tử vong thất bại";

        /// <summary>Do dai (byte) cot HIS_SEVERE_ILLNESS_INFO.DEATH_CASE_SYNC_ERROR (VARCHAR2(4000))</summary>
        private const int SYNC_ERROR_MAX_BYTES = 4000;

        /// <summary>Loi khi goi dang nhap (HTTP loi / khong ket noi duoc) cua lan TakeToken gan nhat, da gan nguon loi</summary>
        private Exception loginException;

        #endregion

        internal bool DeathCaseSync(List<long> data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSevereIllnessInfoCheck checker = new HisSevereIllnessInfoCheck(param);
                valid = valid && IsNotNullOrEmpty(data);
                valid = valid && this.CheckValid();

                if (valid)
                {
                    TakeTokenResultSDO tokenSdo = this.TakeToken(HisSevereIllnessInfoCFG.SYNC_INFO_DATA.userName, HisSevereIllnessInfoCFG.SYNC_INFO_DATA.password, HisSevereIllnessInfoCFG.SYNC_INFO_DATA.url);
                    if (tokenSdo == null || tokenSdo.maKetQua != "200")
                    {
                        //vCong 62522: tach loi dang nhap: khong ket noi duoc / cong tra loi / tai khoan sai (truoc day chi "Dang nhap that bai")
                        if (this.loginException != null)
                        {
                            IntegrationErrorUtil.SetException(param, MSG_LOGIN, PARTNER, this.loginException);
                        }
                        else
                        {
                            IntegrationErrorUtil.SetLoginError(param, MSG_LOGIN, PARTNER,
                                tokenSdo != null && !String.IsNullOrWhiteSpace(tokenSdo.maKetQua) ? "Mã kết quả " + tokenSdo.maKetQua : null);
                        }
                        return false;
                    }
                    List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath = null;
                    List<V_HIS_TREATMENT_11> lstTreatment = null;
                    List<HIS_SEVERE_ILLNESS_INFO> lstHisSevereIllnessInfo = this.GetHisSevereIllnessInfo(data, ref lstTreatment, ref lstHisEventsCausesDeath);
                    if (IsNotNullOrEmpty(lstHisSevereIllnessInfo) && IsNotNullOrEmpty(lstTreatment))
                    {
                        foreach (var item in lstHisSevereIllnessInfo)
                        {
                            V_HIS_TREATMENT_11 trea = lstTreatment.Where(o => o.ID == item.TREATMENT_ID).FirstOrDefault();
                            List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeathInfo = lstHisEventsCausesDeath.Where(o => o.SEVERE_ILLNESS_INFO_ID == item.ID).ToList();
                            //Tao thread moi de gui du lieu tich hop sang HIS cu (PMS)
                            if (trea != null)
                            {
                                this.IntegrateThreadInit(HisSevereIllnessInfoCFG.SYNC_INFO_DATA.maCskcb, HisSevereIllnessInfoCFG.SYNC_INFO_DATA.url, tokenSdo.accessToken, item, trea, lstHisEventsCausesDeathInfo);
                            }
                        }
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        public bool CheckValid()
        {
            if (HisSevereIllnessInfoCFG.SYNC_INFO_DATA == null)
            {
                //vCong 62522: chua khai bao khoa cau hinh ket noi -> bao ro la thieu cau hinh (truoc day chi "Dang nhap that bai")
                IntegrationErrorUtil.SetConfigError(param, MSG_LOGIN, PARTNER, "Chưa cấu hình kết nối (" + CONFIG_KEY + ")");
                return false;
            }
            else if (String.IsNullOrWhiteSpace(HisSevereIllnessInfoCFG.SYNC_INFO_DATA.userName)
                || String.IsNullOrWhiteSpace(HisSevereIllnessInfoCFG.SYNC_INFO_DATA.password)
                || String.IsNullOrWhiteSpace(HisSevereIllnessInfoCFG.SYNC_INFO_DATA.url)
                || String.IsNullOrWhiteSpace(HisSevereIllnessInfoCFG.SYNC_INFO_DATA.maCskcb))
            {
                //vCong 62522: truoc day tra false khong kem thong bao
                IntegrationErrorUtil.SetConfigError(param, MSG_LOGIN, PARTNER, "Cấu hình kết nối " + CONFIG_KEY + " thiếu tên đăng nhập, mật khẩu, địa chỉ hoặc mã cơ sở KCB");
                return false;
            }
            return true;
        }


        private void IntegrateThreadInit(string maCskcb, string url, string token, HIS_SEVERE_ILLNESS_INFO severeIllnessInfo, V_HIS_TREATMENT_11 trea, List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath)
        {
            try
            {
                IntegrateSendSyncInfoThreadData threadData = new IntegrateSendSyncInfoThreadData();
                threadData.maCskcb = maCskcb;
                threadData.url = url;
                threadData.token = token;
                threadData.severeIllnessInfo = severeIllnessInfo;
                threadData.trea = trea;
                threadData.lstHisEventsCausesDeath = lstHisEventsCausesDeath;
                Thread thread = new Thread(new ParameterizedThreadStart(this.ProcessSendingIntegration));
                thread.Priority = ThreadPriority.Normal;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh gui thong tin dong bo ca tu vong: " + ex);
            }
        }

        private void ProcessSendingIntegration(object threadData)
        {
            try
            {
                IntegrateSendSyncInfoThreadData td = (IntegrateSendSyncInfoThreadData)threadData;
                string sendError = null;
                SendSyncInfoResultSDO sResult = this.SendSyncInfo(td.maCskcb, td.url, td.token, td.severeIllnessInfo, td.trea, td.lstHisEventsCausesDeath, ref sendError);
                HisSevereIllnessInfoUpdate SevereIllnessInfoUpdate = new HisSevereIllnessInfoUpdate(new CommonParam());
                this.ProcessUpdateResult(td.severeIllnessInfo, sResult, SevereIllnessInfoUpdate, sendError);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Tien trinh gui thong tin dong bo ca tu vong:" + ex);
            }

        }

        private TakeTokenResultSDO TakeToken(string userName, string password, string addressBase)
        {
            TakeTokenResultSDO sResult = new TakeTokenResultSDO();
            try
            {
                try
                {
                    ServicePointManager
                 .ServerCertificateValidationCallback +=
                 (sender, cert, chain, sslPolicyErrors) => true;
                    System.Net.ServicePointManager.SecurityProtocol =
            SecurityProtocolType.Tls12 |
            SecurityProtocolType.Tls11 |
            SecurityProtocolType.Tls;
                }
                catch (Exception exx)
                {
                    LogSystem.Warn("ServicePointManager.ServerCertificateValidationCallback error:", exx);
                }

                using (var client = new HttpClient())
                {
                    Inventec.Common.Logging.LogSystem.Error("Bat dau HttpClient ");
                    client.BaseAddress = new Uri(addressBase);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Add("accept", "application/json");

                    var values = new Dictionary<string, string>
                        {
                           { "userName", userName },
                           { "password", password }
                        };
                    var json = JsonConvert.SerializeObject(values);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    Inventec.Common.Logging.LogSystem.Info("Bat dau PostAsync TakeToken HttpResponseMessage ");
                    try
                    {
                        HttpResponseMessage response = client.PostAsync("api/TokenAuth/TakeToken", content).Result;

                        Inventec.Common.Logging.LogSystem.Info("Ket thuc PostAsync TakeToken HttpResponseMessage");
                        if (response.IsSuccessStatusCode)
                        {
                            sResult = response.Content.ReadAsAsync<TakeTokenResultSDO>().Result;
                            if (sResult == null || sResult.maKetQua != "200")
                            {
                                LogSystem.Error("Response :" + sResult);
                            }
                        }
                        else
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSevereIllnessInfo_DangNhapThatBai);
                            LogSystem.Error("Dang nhap That Bai >>>> :" + content);
                            //vCong 62522: 401/403 = tai khoan cau hinh, 404 = dia chi, 5xx = phia he thong nhan
                            this.loginException = IntegrationHttpError.FromStatus(PARTNER, (addressBase ?? "").TrimEnd('/') + "/api/TokenAuth/TakeToken", response);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("Dang nhap That Bai >>>> :" + content);

                        throw;
                    }

                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Dang nhap That Bai >>>> :" + ex);
                //vCong 62522: khong ket noi duoc / het thoi gian cho / dia chi sai
                this.loginException = IntegrationHttpError.WrapCall(ex, PARTNER, (addressBase ?? "").TrimEnd('/') + "/api/TokenAuth/TakeToken");
            }
            return sResult;
        }

        private SendSyncInfoResultSDO SendSyncInfo(string maCskcb, string url, string token, HIS_SEVERE_ILLNESS_INFO severeIllnessInfo, V_HIS_TREATMENT_11 trea, List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath, ref string errorMessage)
        {
            SendSyncInfoResultSDO sResult = new SendSyncInfoResultSDO();
            string fullUri = (url ?? "").TrimEnd('/') + "/api/services/app/QLTV_API/QLTVCaTuVongAPI";
            try
            {
                using (var client = new HttpClient())
                {
                    string requestUri = "api/services/app/QLTV_API/QLTVCaTuVongAPI";
                    var values = new Dictionary<string, string>
                    {
                           { "Authorization", string.Format("Bearer {0}", token) } 
                        };
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Add("accept", "application/json");
                    foreach (var kvp in values)
                    {
                        client.DefaultRequestHeaders.Add(kvp.Key, kvp.Value);
                    }
                    var resp = client.PostAsync(requestUri,
                        new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(new SendSyncInfoDataSDO()
                        {
                            maCskcb = maCskcb,
                            fileBase64Str = this.GenXml(trea, severeIllnessInfo, lstHisEventsCausesDeath)
                        })
                        , Encoding.UTF8, "application/json")).Result;

                    if (resp == null || !resp.IsSuccessStatusCode)
                    {
                        int statusCode = resp.StatusCode.GetHashCode();
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Lỗi khi gọi API: {0} + {1}. StatusCode: {2}", url, requestUri, statusCode));
                        //vCong 62522: 401/403 = token/tai khoan, 404 = dia chi cau hinh, 5xx = phia he thong nhan
                        errorMessage = IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, fullUri, resp), PARTNER, null, HEADLINE_SEND);
                        return null;
                    }
                    string responseData = resp.Content.ReadAsStringAsync().Result;
                    sResult = JsonConvert.DeserializeObject<SendSyncInfoResultSDO>(responseData);
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => responseData), responseData));
                    if (sResult == null)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Lỗi khi gọi API. Response {0}:", responseData));
                        errorMessage = IntegrationErrorMessage.FromException(IntegrationHttpError.ParseError(PARTNER, fullUri, responseData, null), PARTNER, null, HEADLINE_SEND);
                        return null;
                    }
                    else
                    {
                        if (sResult.maKetQua != "200")
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Ma ket qua tra ve khac 200. Response {0}:", responseData));
                            return sResult;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                //vCong 62522: chi ghi log nguon loi (luong cu khong cap nhat ket qua khi co exception)
                errorMessage = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, fullUri), PARTNER, null, HEADLINE_SEND);
                LogSystem.Warn("Dong bo ca tu vong (vCong62522): " + errorMessage);
            }
            return sResult;
        }

        private List<HIS_SEVERE_ILLNESS_INFO> GetHisSevereIllnessInfo(List<long> lstTreatmentID, ref List<V_HIS_TREATMENT_11> lstTreatment, ref List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath)
        {
            List<HIS_SEVERE_ILLNESS_INFO> result = null;
            try
            {
                HisTreatmentView11FilterQuery filterTreatment = new HisTreatmentView11FilterQuery();
                filterTreatment.IDs = lstTreatmentID;
                lstTreatment = new HisTreatmentGet().GetView11(filterTreatment);

                if (IsNotNullOrEmpty(lstTreatment))
                {
                    HisSevereIllnessInfoFilterQuery filter = new HisSevereIllnessInfoFilterQuery();
                    filter.TREATMENT_IDs = lstTreatmentID;
                    filter.IS_DEATH = true;
                    filter.IS_ACTIVE = Constant.IS_TRUE;
                    filter.IS_DEATH_CASE_SYNC_RESULT_SUCCESS = false;
                    result = new HisSevereIllnessInfoGet().Get(filter);
                    if (IsNotNullOrEmpty(result))
                    {
                        lstHisEventsCausesDeath = this.GetHisEventsCausesDeath(result.Select(o => o.ID).ToList());
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return result;
        }

        private List<HIS_EVENTS_CAUSES_DEATH> GetHisEventsCausesDeath(List<long> lstSevereIllNessInfoID)
        {
            List<HIS_EVENTS_CAUSES_DEATH> result = null;
            try
            {
                HisEventsCausesDeathFilterQuery filter = new HisEventsCausesDeathFilterQuery();
                filter.SEVERE_ILLNESS_INFO_IDs = lstSevereIllNessInfoID;
                filter.IS_ACTIVE = Constant.IS_TRUE;
                result = new HisEventsCausesDeathGet().Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return result;
        }

        private string GenXml(V_HIS_TREATMENT_11 trea, HIS_SEVERE_ILLNESS_INFO data, List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath)
        {
            List<string> lstIcdSubCode = !string.IsNullOrWhiteSpace(trea.ICD_SUB_CODE) ? trea.ICD_SUB_CODE.Split(';').ToList() : null;
            if (IsNotNullOrEmpty(lstIcdSubCode))
            {
                lstIcdSubCode = lstIcdSubCode.Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
            }
            HIS_BRANCH branch = HisBranchCFG.DATA != null ? HisBranchCFG.DATA.Where(o => o.ID == trea.BRANCH_ID).FirstOrDefault() : null;

            var xml = new XElement("HSDLGBT",
            new XElement("GIAYBAOTU",
                new XElement("SO_BAOTU", trea.DEATH_CERT_NUM),
                new XElement("MA_BN", trea.TDL_PATIENT_CODE),
                new XElement("MA_HSBA", trea.TREATMENT_CODE),
                new XElement("HO_TEN", trea.TDL_PATIENT_NAME),
                new XElement("NGUOI_THANTHICH", trea.TDL_PATIENT_RELATIVE_NAME),
                new XElement("NGAY_SINH", trea.TDL_PATIENT_DOB.ToString().Substring(0, 8)),
                new XElement("GIOI_TINH", this.GetGioiTinhXml(trea.TDL_PATIENT_GENDER_ID)),
                new XElement("MA_THE", trea.TDL_HEIN_CARD_NUMBER),
                new XElement("MA_DANTOC", trea.TDL_PATIENT_ETHNIC_CODE),
                new XElement("MA_QUOCTICH", trea.TDL_PATIENT_NATIONAL_CODE),
                new XElement("MATINH_THUONGTRU", trea.TDL_PATIENT_PROVINCE_CODE),
                new XElement("MAHUYEN_THUONGTRU", trea.TDL_PATIENT_DISTRICT_CODE),
                new XElement("MAXA_THUONGTRU", trea.TDL_PATIENT_COMMUNE_CODE),
                new XElement("DCHI_THUONGTRU", trea.TDL_PATIENT_ADDRESS),
                new XElement("MATINH_HIENTAI", ""),
                new XElement("MAHUYEN_HIENTAI", ""),
                new XElement("MAXA_HIENTAI", ""),
                new XElement("DCHI_HIENTAI", ""),
                new XElement("LOAI_GIAYTO", trea.DEATH_DOCUMENT_TYPE_CODE),
                new XElement("SO_GIAYTO", trea.DEATH_DOCUMENT_NUMBER),
                new XElement("NGAY_CAP", trea.DEATH_DOCUMENT_DATE.HasValue ? trea.DEATH_DOCUMENT_DATE.Value.ToString().Substring(0, 8) : null),
                new XElement("NOI_CAP", trea.DEATH_DOCUMENT_PLACE),
                new XElement("TINH_TRANG_TV", trea.DEATH_STATUS),
                new XElement("NGAYGIO_VV", trea.IN_TIME.ToString().Substring(0, 12)),
                new XElement("LOAI_VAO_VIEN", this.GetLoaiVaoVienXml(trea.TDL_TREATMENT_TYPE_ID)),
                new XElement("SU_DUNG_TEN_CO_SO_CHUYEN_TU_KHAC", ""),
                new XElement("NGAY_TV", trea.DEATH_TIME.HasValue ? trea.DEATH_TIME.Value.ToString().Substring(0, 12) : null),
                new XElement("MA_TINH_PHAT_HIEN", ""),
                new XElement("MA_HUYEN_PHAT_HIEN", ""),
                new XElement("MA_XA_PHAT_HIEN", ""),
                new XElement("DIA_CHI_PHAT_HIEN", ""),
                new XElement("DANH_SACH_PHAU_THUAT_THU_THUAT", ""),
                new XElement("CHAN_DOAN_KET_LUAN_TU_VONG", data.DEATH_MAIN_CAUSE),
                new XElement("MA_DINH_DANH", trea.DEATH_IDENTITY_NUMBER),
                new XElement("DANH_SACH_CHAN_DOAN",
                    new XElement("CHAN_DOAN",
                        new XElement("GHI_CHEP_CHAN_DOAN_BS", string.Format("{0};{1}", trea.ICD_NAME, trea.ICD_TEXT)),
                        new XElement("LIST_MA_ICD10",
                            new XElement("MAICD10", trea.ICD_CODE),
                               IsNotNullOrEmpty(lstIcdSubCode) ? lstIcdSubCode.ConvertAll(code =>
                                new XElement("MAICD10", code)) : null))),

                new XElement("TOM_TAT_BENH_AN", trea.MAIN_CAUSE),
                new XElement("NGUOI_GHIGIAY", trea.DEATH_CERT_ISSUER_USERNAME),
                new XElement("TTRUONG_DVI", branch != null ? branch.REPRESENTATIVE : ""),
                new XElement("CAN_BO_QUAN_LY_THONG_TIN", ""),
                new XElement("DANH_SACH_NGUYEN_NHAN_TU_VONG", IsNotNullOrEmpty(lstHisEventsCausesDeath.Where(o => o.IS_OTHER_CAUSE == Constant.IS_TRUE).ToList()) ? lstHisEventsCausesDeath.Where(o => o.IS_OTHER_CAUSE == Constant.IS_TRUE).ToList().Select(o =>
                    new XElement("NGUYEN_NHAN_TU_VONG",
                        new XElement("NGUYEN_NHAN", o.CAUSE_NAME),
                        new XElement("LIST_MA_ICD10",
                            new XElement("MAICD10", o.ICD_CODE)),
                        !string.IsNullOrWhiteSpace(o.UNIT_NAME) ? new XElement("LOAI_THOI_GIAN", this.GetLoaiThoiGianXml(o.UNIT_NAME)) : null,
                        new XElement("THOI_GIAN_NUMBER", o.HAPPEN_TIME))) : null),

                new XElement("DANH_SACH_BENH_LY_ANH_HUONG", IsNotNullOrEmpty(lstHisEventsCausesDeath.Where(o => o.IS_OTHER_CAUSE == null && o.EXTERNAL_CAUSE == null).ToList()) ? lstHisEventsCausesDeath.Where(o => o.IS_OTHER_CAUSE == null && o.EXTERNAL_CAUSE == null).ToList().Select(o =>
                    new XElement("BENH_LY_ANH_HUONG",
                        new XElement("NGUYEN_NHAN", o.CAUSE_NAME),
                        new XElement("LIST_MA_ICD10",
                            new XElement("MAICD10", o.ICD_CODE)),
                        !string.IsNullOrWhiteSpace(o.UNIT_NAME) ? new XElement("LOAI_THOI_GIAN", this.GetLoaiThoiGianXml(o.UNIT_NAME)) : null,
                        new XElement("THOI_GIAN_NUMBER", o.HAPPEN_TIME))) : null),

                new XElement("THUC_HIEN_PHAU_THUAT_TRONG_4_TUAN_QUA", data.IS_WITHIN_4_WEEK_SURGERY),
                new XElement("DANH_SACH_PHAU_THUAT_4_TUAN_QUA", ""),
                new XElement("TRUNG_CAU_GIAM_DINH", data.IS_USING_FORENSIC_EXAMINATION != null ? "1" : ""),
                new XElement("SU_DUNG_TRUNG_CAU_GIAM_DINH_NNTV", data.IS_USING_FORENSIC_EXAMINATION),
                new XElement("HINH_THUC_TU_VONG", data.DEATH_CAUSES_TYPE),
                new XElement("NNBN_NGAY_CHAN_THUONG", this.GetHappenTime(lstHisEventsCausesDeath)),
                new XElement("NNBN_MO_TA_CHAN_THUONG", IsNotNullOrEmpty(lstHisEventsCausesDeath.Where(o => o.EXTERNAL_CAUSE == "Nguyên nhân ngoài").ToList()) ? lstHisEventsCausesDeath.Where(o => o.EXTERNAL_CAUSE == "Nguyên nhân ngoài").First().DESCRIPTION : ""),
                new XElement("NNBN_NOI_XAY_RA", data.EXTERNAL_CAUSES),
                new XElement("NNBN_NOI_XAY_RA_KHAC", data.OTHER_EXTERNAL_CAUSES)
            ));
            Inventec.Common.Logging.LogSystem.Info("trea.DEATH_IDENTITY_NUMBER: " + trea.DEATH_IDENTITY_NUMBER);
            Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("HSDLGBT Data", xml.ToString()));
            //Inventec.Common.Logging.LogSystem.Info("HSDLGBT: " + xml.ToString());
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(xml.ToString()));
        }

        private string GetHappenTime(List<HIS_EVENTS_CAUSES_DEATH> lstHisEventsCausesDeath)
        {
            string time = null;
            if (IsNotNullOrEmpty(lstHisEventsCausesDeath))
            {
                var lstHisEvents = lstHisEventsCausesDeath.Where(o => o.EXTERNAL_CAUSE == "Nguyên nhân ngoài").ToList();
                if (IsNotNullOrEmpty(lstHisEvents))
                {
                    var happenTime = lstHisEvents.FirstOrDefault().HAPPEN_TIME;
                    if (happenTime.HasValue)
                    {
                        if (happenTime.ToString().Length > 8)
                        {
                            time = happenTime.ToString().Substring(0, 8);
                        }
                        else
                        {
                            time = happenTime.ToString();
                        }
                    }
                }
            }
            return time;
        }

        private void ProcessUpdateResult(HIS_SEVERE_ILLNESS_INFO info, SendSyncInfoResultSDO result, HisSevereIllnessInfoUpdate SevereIllnessInfoUpdate, string sendError)
        {
            try
            {
                info.DEATH_CASE_SYNC_RESULT = result != null && result.maKetQua == HisSevereIllnessInfoCFG.MaKetQua ? (int)HisSevereIllnessInfoCFG.SyncInfoResult.SUCCESS : (int)HisSevereIllnessInfoCFG.SyncInfoResult.FAIL;
                if (result != null)
                {
                    info.DEATH_CASE_SYNC_TIME = long.Parse(result.thoiGianTiepNhan);
                    info.DEATH_CASE_SYNC_ERROR = IsNotNullOrEmpty(result.danhSachMaLoi) ? string.Join(", ", result.danhSachMaLoi).ToString() : null;
                    if (result.maKetQua != HisSevereIllnessInfoCFG.MaKetQua)
                    {
                        //vCong 62522: he thong nhan tu choi ho so -> gan nguon loi, giu nguyen van ma ket qua + danh sach ma loi cua ho
                        info.DEATH_CASE_SYNC_ERROR = IntegrationErrorMessage.ToShort(IntegrationErrorMessage.PartnerError(PARTNER,
                            "Mã " + result.maKetQua + (IsNotNullOrEmpty(result.danhSachMaLoi) ? ": " + string.Join(", ", result.danhSachMaLoi) : ""), HEADLINE_SEND), SYNC_ERROR_MAX_BYTES);
                    }
                }
                else
                {
                    //vCong 62522: khong goi duoc / HTTP loi / phan hoi khong doc duoc -> ghi ly do da phan loai (truoc day de nguyen gia tri cu)
                    info.DEATH_CASE_SYNC_ERROR = IntegrationErrorMessage.ToShort(!String.IsNullOrWhiteSpace(sendError)
                        ? sendError
                        : IntegrationErrorMessage.NoResponse(PARTNER, "gửi thông tin ca tử vong"), SYNC_ERROR_MAX_BYTES);
                }
                if (info != null && !SevereIllnessInfoUpdate.Update(info))
                {
                    throw new Exception("Cap nhat HIS_SEVERE_ILLNESS_INFO that bai: ");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("Co loi xay ra, Cap nhat HIS_SEVERE_ILLNESS_INFO that bai:" + ex);
            }

        }

        private int GetLoaiThoiGianXml(string unitName)
        {
            int loaiThoiGian = 0;
            if (!string.IsNullOrWhiteSpace(unitName))
            {
                switch (unitName.ToUpper())
                {
                    case "PHÚT":
                        loaiThoiGian = 1;
                        break;
                    case "GIỜ":
                        loaiThoiGian = 2;
                        break;
                    case "NGÀY":
                        loaiThoiGian = 3;
                        break;
                    case "THÁNG":
                        loaiThoiGian = 4;
                        break;
                    case "NĂM":
                        loaiThoiGian = 5;
                        break;
                    default:
                        loaiThoiGian = 0; // hoặc throw new ArgumentException("UNIT_NAME không hợp lệ");
                        break;
                }
            }
            return loaiThoiGian;
        }

        private long? GetLoaiVaoVienXml(long? treatmentTypeId)
        {
            long? inTreatmentTypeID = null;
            if (treatmentTypeId.HasValue)
            {
                switch (treatmentTypeId.Value)
                {
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU:
                        inTreatmentTypeID = 1;
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU:
                        inTreatmentTypeID = 2;
                        break;
                    case IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY:
                        inTreatmentTypeID = 3;
                        break;
                    default:
                        inTreatmentTypeID = null; // hoặc throw new ArgumentException("UNIT_NAME không hợp lệ");
                        break;
                }
            }
            return inTreatmentTypeID;
        }

        private long GetGioiTinhXml(long genderId)
        {
            long gender = 0;
            switch (genderId)
            {
                case IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE:
                    gender = 1;
                    break;
                case IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE:
                    gender = 2;
                    break;
                case IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__UNKNOWN:
                    gender = 3;
                    break;
                default:
                    gender = 0; // hoặc throw new ArgumentException("UNIT_NAME không hợp lệ");
                    break;
            }
            return gender;
        }
    }
}
