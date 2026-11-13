using Inventec.Common.Logging;
using Inventec.Core;
using MOS.ApiConsumerManager;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using MOS.Integration.ZaloSms;
using MOS.Integration.ZaloSms.Gateway;
using SMS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.SmsSubclinicalResultNotifyThread
{
    /// <summary>
    /// Phuc vu gui SMS thong bao da co ket qua CLS
    /// </summary>
    public class SmsSubclinicalResultNotifyThreadSender : BusinessBase
    {
        private static bool IS_SENDING = false;

        //vCong 62522: luong Zalo cu cua ket qua CLS goi API OneSMS (CONEK) bang tai khoan CONEK_USERNAME
        private static readonly IntegrationPartner ZALO_PARTNER = IntegrationPartner.Messaging("Zalo ZNS qua OneSMS (CONEK)");

        public static void Run()
        {
            try
            {
                if (IS_SENDING)
                {
                    LogSystem.Warn("Tien trinh xu ly nhan sms thong bao ket qua CLS dang chay, khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_SENDING = true;

                List<long> successList = new List<long>();
                ProcessSMS(ref successList);
                ProcessZNS(ref successList);

                if (successList != null && successList.Count > 0 && !new UpdateDataProcessor().Run(successList))
                {
                    LogSystem.Error("Cap nhat trang thai da nhan SMS thong bao ket qua CLS that bai");
                }
                IS_SENDING = false;
            }
            catch (Exception ex)
            {
                IS_SENDING = false;
                LogSystem.Error(ex);
            }
        }

        private static void ProcessSMS(ref List<long> successList)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(SmsCFG.MERCHANT_CODE) && !string.IsNullOrWhiteSpace(SmsCFG.SECURITY_CODE)
                    && SmsCFG.SUBCLINICAL_RESULT_NOTIFY_START_TIME > 0 //nghiep vu nay la nhan tin sms cho BN (gay anh huong BN) nen can bat buoc khai bao thoi diem bat dau chay
                    && (!string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT)
                    || !string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT)
                    )//bat buoc khai bao dinh dang sms 
                    )
                {
                    List<SubclinicalResultNotifySmsData> subclinicalData = null;
                    List<SubclinicalResultNotifySmsData> examData = null;
                    if (!string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT))
                    {
                        subclinicalData = PrepareDataProcessor.SubclinicalData();
                    }
                    if (!string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT))
                    {
                        examData = PrepareDataProcessor.ExamData();
                    }

                    if (subclinicalData != null && subclinicalData.Count > 0 && !string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT))
                    {
                        //Group de trong truong hop, BN co 2 chi dinh cung loai deu co ket qua thi chi nhan 1 sms
                        var group = subclinicalData.GroupBy(o => new { o.PatientName, o.Mobile, o.ServiceReqTypeName, o.DateOfBirth });

                        foreach (var g in group)
                        {
                            List<long> ids = g.Select(o => o.ServiceReqId).ToList();
                            SendSms(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT, ids, g.Key.Mobile, g.Key.DateOfBirth, g.Key.PatientName, g.Key.ServiceReqTypeName, null, null, ref successList);
                        }
                    }
                    if (examData != null && examData.Count > 0 && !string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT))
                    {
                        foreach (var exam in examData)
                        {
                            SendSms(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT, new List<long>() { exam.ServiceReqId }, exam.Mobile, exam.DateOfBirth, exam.PatientName, exam.ServiceReqTypeName, exam.ExecuteRoomName, exam.ResultingOrder, ref successList);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void SendSms(string smsFormat, List<long> ids, string mobile, long dateOfBirth, string patientName, string serviceReqTypeName, string executeRoomName, long? resultingOrder, ref List<long> successList)
        {
            string age = Inventec.Common.DateTime.Calculation.AgeCaption(dateOfBirth);//g.Key.DateOfBirth
            string resultingOrderStr = resultingOrder.HasValue ? resultingOrder.ToString() : "";
            executeRoomName = executeRoomName == null ? "" : executeRoomName;

            string content = smsFormat
                .Replace(SmsCFG.RESULT_NOTIFY_MESSAGE_FORMAT_KEY__AGE, age)
                .Replace(SmsCFG.RESULT_NOTIFY_MESSAGE_FORMAT_KEY__PATIENT_NAME, patientName) //g.Key.PatientName
                .Replace(SmsCFG.RESULT_NOTIFY_MESSAGE_FORMAT_KEY__SERVICE_REQ_TYPE_NAME, serviceReqTypeName) //g.Key.ServiceReqTypeName
                .Replace(SmsCFG.RESULT_NOTIFY_MESSAGE_FORMAT_KEY__EXECUTE_ROOM_NAME, executeRoomName)
                .Replace(SmsCFG.RESULT_NOTIFY_MESSAGE_FORMAT_KEY__RESULTING_ORDER, resultingOrderStr)
                ;

            content = Inventec.Common.String.Convert.UnSignVNese(content);
            content = content.ToUpper();

            SmsMtSDO mtSDO = new SmsMtSDO();
            mtSDO.Content = content;
            mtSDO.MerchantCode = SmsCFG.MERCHANT_CODE;
            mtSDO.SecurityCode = SmsCFG.SECURITY_CODE;
            mtSDO.Mobile = mobile;

            var rs = ApiConsumerStore.SmsConsumer.Post<SmsMtSDO>(true, "api/SmsMt/Create", new CommonParam(), mtSDO);
            if (rs != null && rs.ResponseCode == SmsCFG.RESPONSE_CODE__SUCCESS)
            {
                if (ids != null && ids.Count > 0)
                {
                    successList.AddRange(ids);
                }
            }
        }

        private static void ProcessZNS(ref List<long> successList)
        {
            try
            {
                // Giu dung dieu kien cu (che do 1 OneSMS hoac 2 FNS + tai khoan CONEK), KHONG dung SmsCFG.ZALO_ENABLE
                // (da mo rong cho che do 3 Zenify): vien chuyen sang Zenify ma con tai khoan CONEK cu thi luong nay
                // khong duoc ban tin qua OneSMS bang tai khoan cu voi ma mau cua Zenify.
                int zaloMode = SmsCFG.ZALO_MODE;
                if ((zaloMode == ZaloGatewayFactory.MODE_ONESMS || zaloMode == ZaloGatewayFactory.MODE_FNS)
                    && !string.IsNullOrWhiteSpace(SmsCFG.CONEK_USERNAME) && !string.IsNullOrWhiteSpace(SmsCFG.CONEK_PASSWORD)
                    && SmsCFG.SUBCLINICAL_RESULT_NOTIFY_START_TIME > 0 //nghiep vu nay la nhan tin sms cho BN (gay anh huong BN) nen can bat buoc khai bao thoi diem bat dau chay
                    && !string.IsNullOrWhiteSpace(SmsCFG.GetTemplateIdsKey("SUBCLINICAL_RESULT") ?? SmsCFG.GetTemplateIdsKey("EXAM_RESULT")))
                {
                    List<SubclinicalResultNotifySmsData> subclinicalData = PrepareDataProcessor.SubclinicalData(new List<long>(){
                                                                            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA,
                                                                            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL,
                                                                            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
                                                                            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
                                                                            IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
                                                                            //IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN,
                                                                        });
                    List<SubclinicalResultNotifySmsData> examData = PrepareDataProcessor.ExamData();

                    // Truoc day thieu MOS.SMS.ZALO_TEMPLATE_PARAMS thi GetTemplateParamsKey loi null nen luong nay khong gui duoc.
                    // GetTemplateParamsKey da an toan voi null -> chan rieng o day de vien chua khai anh xa khong tu dung gui tin that.
                    bool hasData = (subclinicalData != null && subclinicalData.Count > 0) || (examData != null && examData.Count > 0);
                    if (hasData && (SmsCFG.ZALO_TEMPLATE_PARAMS == null || SmsCFG.ZALO_TEMPLATE_PARAMS.Count == 0))
                    {
                        LogSystem.Warn("SmsSubclinicalResultNotifyThreadSender.ProcessZNS: chua khai MOS.SMS.ZALO_TEMPLATE_PARAMS -> bo qua, khong gui Zalo ket qua CLS.");
                        return;
                    }

                    if (subclinicalData != null && subclinicalData.Count > 0)
                    {
                        //Group de trong truong hop, BN co 2 chi dinh cung loai deu co ket qua thi chi nhan 1 sms
                        var group = subclinicalData.GroupBy(o => new { o.PatientName, o.Mobile, o.ServiceReqTypeName, o.DateOfBirth, o.ExecuteRoomName });
                        foreach (var g in group)
                        {
                            var data = g.FirstOrDefault();
                            List<long> ids = g.Select(o => o.ServiceReqId).ToList();
                            bool zaloSent = TrySendZaloNotification(SmsCFG.GetTemplateIdsKey("SUBCLINICAL_RESULT"),data, ids, ref successList);
                        }
                    }
                    if (examData != null && examData.Count > 0 && !string.IsNullOrWhiteSpace(SmsCFG.SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT))
                    {
                        foreach (var exam in examData)
                        {
                            TrySendZaloNotification(SmsCFG.GetTemplateIdsKey("EXAM_RESULT"), exam, new List<long>() { exam.ServiceReqId }, ref successList);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Thử gửi thông báo qua Zalo sử dụng thư viện MOS.Integration.ZaloSms.
        /// Trả về true nếu Zalo chấp nhận request (code = 0) và thêm ID vào successList.
        /// Nếu xảy ra lỗi hoặc Zalo trả về lỗi, hàm trả về false để luồng cũ gửi SMS như trước.
        /// </summary>
        private static bool TrySendZaloNotification(string templateID, SubclinicalResultNotifySmsData data, List<long> ids, ref List<long> successList)
        {
            if (String.IsNullOrWhiteSpace(templateID))
                templateID = SmsCFG.GetTemplateIdsKey("SUBCLINICAL_RESULT") ?? SmsCFG.GetTemplateIdsKey("EXAM_RESULT") ?? "519714";

            ZaloSmsOptions options = new ZaloSmsOptions();
            if (!string.IsNullOrWhiteSpace(SmsCFG.ZALO_API_BASE_URL))
            {
                options.BaseUrl = SmsCFG.ZALO_API_BASE_URL;
            }
            options.Username = SmsCFG.CONEK_USERNAME;
            options.Password = SmsCFG.CONEK_PASSWORD;
            options.BrandName = SmsCFG.ZALO_BRANDNAME;
            options.BrandNameSms = SmsCFG.ZALO_BRANDNAME_SMS;
            options.EnableResendSms = false;

            IZaloLogger logger = new ZaloLogger();
            IPhoneValidator phoneValidator = new PhoneValidator();
            IResponseHandler responseHandler = new ResponseHandler();

            using (IZaloApiClient apiClient = new ZaloApiClient(options, logger))
            {
                IZaloSmsService zaloService = new ZaloSmsService(apiClient, phoneValidator, responseHandler, logger, options);

                ZaloTemplateService service = new ZaloTemplateService(zaloService);

                SendMessageRequest request = new SendMessageRequest();
                request.PhoneNumber = data.Mobile;
                request.TemplateId = templateID;
                request.FallbackSmsContent = null;
                request.UseUnicode = true;

                // Xây dựng template_data từ thông tin sẵn có
                request.TemplateData = new Dictionary<string, string>();
                request.TemplateData[SmsCFG.GetTemplateParamsKey("ho_ten")] = data.PatientName ?? string.Empty;
                request.TemplateData[SmsCFG.GetTemplateParamsKey("nam_sinh")] = data.DateOfBirth.ToString().Substring(0, 4) ?? string.Empty;
                request.TemplateData[SmsCFG.GetTemplateParamsKey("ma_benh_nhan")] = data.PatientCode ?? string.Empty;
                request.TemplateData[SmsCFG.GetTemplateParamsKey("thoi_gian")] = Inventec.Common.DateTime.Convert.TimeNumberToDateString(data.IntrctionTime) ?? string.Empty;
                request.TemplateData[SmsCFG.GetTemplateParamsKey("ten_phong")] = data.ExecuteRoomName ?? string.Empty;
                request.TemplateData[SmsCFG.GetTemplateParamsKey("id")] = data.SereServId.ToString() ?? string.Empty;
                request.TemplateData[SmsCFG.GetTemplateParamsKey("sdt")] = data.Mobile ?? string.Empty;

                request.TemplateData[SmsCFG.GetTemplateParamsKey("ServiceReqTypeName")] = data.ServiceReqTypeName ?? string.Empty;

                // MODE 1 – Đơn giản: chỉ cần code=0 là coi như gửi thành công
                SendMessageResponse response = null;
                try
                {
                    response = zaloService.SendMessageAsync(request).Result;
                }
                catch (AggregateException agg)
                {
                    LogSystem.Error(agg);
                    //vCong 62522: job nen, khong co cot ly do -> ghi log da phan loai nguon loi (ket noi / cau hinh / phia nha cung cap / SDT sai)
                    LogSystem.Error(IntegrationErrorMessage.TagException(agg, ZALO_PARTNER) + " (gửi Zalo kết quả CLS, ServiceReqIds: " + (ids != null ? string.Join(",", ids) : "") + ")");
                    return false;
                }

                if (response != null && response.Success)
                {
                    if (ids != null && ids.Count > 0)
                    {
                        successList.AddRange(ids);
                    }

                    return true;
                }

                LogSystem.Warn((response != null
                        ? IntegrationErrorMessage.TagText(ErrorSource.Partner, ZALO_PARTNER, string.Format("Gửi Zalo kết quả CLS thất bại - Mã {0}: {1}", response.ErrorCode, response.ErrorMessage))
                        : IntegrationErrorMessage.TagText(ErrorSource.Connection, ZALO_PARTNER, "Gửi Zalo kết quả CLS: không nhận được phản hồi"))
                    + " (ServiceReqIds: " + (ids != null ? string.Join(",", ids) : "") + ")");
                return false;
            }
        }
    }
}
