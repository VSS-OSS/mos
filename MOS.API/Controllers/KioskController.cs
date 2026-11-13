using Inventec.Common.Logging;
using MOS.API.Base;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Net.Http;
using Inventec.Core;
using MOS.MANAGER.KioskRegister;
using System.Threading.Tasks;

namespace MOS.API.Controllers
{
    public class KioskController : BaseApiController
    {
        static string MerchantId = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.MerchantId"];
        static string Serectkey = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.Serectkey"];
        static string IpAccept = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.IpAccept"];
        static string CheckIp = ConfigurationManager.AppSettings["MOS.MANAGER.Kiosk.CheckIp"];

        [HttpGet]
        [ActionName("benhnhan")]
        [AllowAnonymous]
        public ApiResult benhnhan(string SO_GTTT = null, string LOAI_GTTT = null, string DIEN_THOAI = null, string MA_THE_BHYT = null)
        {
            try
            {
                LogSystem.Error("IP: " + GetIp());
                if (String.IsNullOrWhiteSpace(CheckIp) && !IpAccept.Contains(GetIp()))
                {
                    //throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.Forbidden, "Forbidden!"));
                }
                ApiResultObject<KioskResultTDO<KIOSKTHONGTINBENHNHAN>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp|SO_GTTT|LOAI_GTTT
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(SO_GTTT);
                checksums.Add(LOAI_GTTT);
                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);

                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.GetBenhNhan(SO_GTTT, LOAI_GTTT, DIEN_THOAI, MA_THE_BHYT);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSKTHONGTINBENHNHAN>>();
                    result.Data = new KioskResultTDO<KIOSKTHONGTINBENHNHAN>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("bhyt")]
        [AllowAnonymous]
        public async Task<ApiResult> bhyt(string SO_GTTT = null, string LOAI_GTTT = null, string HO_TEN = null, string NGAY_SINH = null, string GIOI_TINH = null)
        {
            try
            {
                LogSystem.Error("IP: " + GetIp());
                if (String.IsNullOrWhiteSpace(CheckIp) && !IpAccept.Contains(GetIp()))
                {
                    //throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.Forbidden, "Forbidden!"));
                }
                ApiResultObject<KioskResultTDO<KIOSKTHONGTINBENHNHAN>> result = null;

                //x-sign field: x-merchant-ID|x-timestamp|SO_GTTT|LOAI_GTTT
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(SO_GTTT);
                checksums.Add(LOAI_GTTT);

                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);

                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;

                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = await mng.bhyt(SO_GTTT, LOAI_GTTT, HO_TEN, NGAY_SINH, GIOI_TINH);
                    if (result != null)
                    {
                        return  new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSKTHONGTINBENHNHAN>>();
                    result.Data = new KioskResultTDO<KIOSKTHONGTINBENHNHAN>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        public string GetIp()
        {
            string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (string.IsNullOrEmpty(ip))
            {
                ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            return ip;
        }

        [HttpGet]
        [ActionName("dich-vu-tree")]
        [AllowAnonymous]
        public ApiResult dichvutree()
        {
            try
            {
                LogSystem.Error("IP: " + GetIp());
                if (String.IsNullOrWhiteSpace(CheckIp) && !IpAccept.Contains(GetIp()))
                {
                    //throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.Forbidden, "Forbidden!"));
                }

                ApiResultObject<KioskResultTDO<List<KIOSKLOAIKHAM>>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.dichvutree();
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<List<KIOSKLOAIKHAM>>>();
                    result.Data = new KioskResultTDO<List<KIOSKLOAIKHAM>>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("dangky-kcb")]
        [AllowAnonymous]
        public ApiResult dangkykcb(KIOSKDANGKYKCB dangky)
        {
            try
            {
                LogSystem.Error("IP: " + GetIp());
                if (String.IsNullOrWhiteSpace(CheckIp) && !IpAccept.Contains(GetIp()))
                {
                    //throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.Forbidden, "Forbidden!"));
                }
                ApiResultObject<KioskResultTDO<KIOSKDANGKYKCBKETQUA>> result = null;

                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(dangky.THONG_TIN_BENH_NHAN.MA_BN);
                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                Inventec.Common.Logging.LogSystem.Info("SignHash: " + hashStr);

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.dangkykcb(dangky);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSKDANGKYKCBKETQUA>>();
                    result.Data = new KioskResultTDO<KIOSKDANGKYKCBKETQUA>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Dang ky KCB cho phep dang ky nhieu phong kham / nhieu dich vu trong 1 lan tiep don.
        /// Di vao luong xu ly cua api HisServiceReq/ExamRegister (HisServiceReqExamRegister.Create)
        /// </summary>
        [HttpPost]
        [ActionName("dangky-kcb-v2")]
        [AllowAnonymous]
        public ApiResult dangkykcbv2(KIOSKDANGKYKCBV2 dangky)
        {
            try
            {
                LogSystem.Error("IP: " + GetIp());
                if (String.IsNullOrWhiteSpace(CheckIp) && !IpAccept.Contains(GetIp()))
                {
                    //throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.Forbidden, "Forbidden!"));
                }
                ApiResultObject<KioskResultTDO<KIOSKDANGKYKCBKETQUAV2>> result = null;

                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(dangky.THONG_TIN_BENH_NHAN.MA_BN);
                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                Inventec.Common.Logging.LogSystem.Info("SignHash: " + hashStr);

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.dangkykcbv2(dangky);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSKDANGKYKCBKETQUAV2>>();
                    result.Data = new KioskResultTDO<KIOSKDANGKYKCBKETQUAV2>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("nghe-nghiep")]
        [AllowAnonymous]
        public ApiResult nghenghiep()
        {
            try
            {
                ApiResultObject<KioskResultTDO<List<NGHENGHIEP>>> result = null;

                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.nghenghiep();
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<List<NGHENGHIEP>>>();
                    result.Data = new KioskResultTDO<List<NGHENGHIEP>>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("kcb-bandau")]
        [AllowAnonymous]
        public ApiResult kcbbd()
        {
            try
            {
                ApiResultObject<KioskResultTDO<List<KCB_BANDAU>>> result = null;

                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.kcbbd();
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<List<KCB_BANDAU>>>();
                    result.Data = new KioskResultTDO<List<KCB_BANDAU>>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("gia-dichvu")]
        [AllowAnonymous]
        public ApiResult giadichvu()
        {
            try
            {
                ApiResultObject<KioskResultTDO<List<KIOSKGIADICHVU>>> result = null;

                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.giadichvu();
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<List<KIOSKGIADICHVU>>>();
                    result.Data = new KioskResultTDO<List<KIOSKGIADICHVU>>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("CheckStatusPayment")]
        [AllowAnonymous]
        public ApiResult CheckStatusPayment(string SO_PHIEU, string MA_HO_SO)
        {
            try
            {
                ApiResultObject<KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>> result = null;
                if (string.IsNullOrWhiteSpace(SO_PHIEU) || string.IsNullOrWhiteSpace(MA_HO_SO))
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>>();
                    result.Data = new KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>();
                    result.Data.data = null;
                    result.Data.code = "03";
                    result.Data.message = "Thieu thong tin bat buoc";
                    return new ApiResult(result.Data, this.ActionContext);
                }
                if (string.IsNullOrWhiteSpace(Serectkey) || string.IsNullOrWhiteSpace(MerchantId))
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>>();
                    result.Data = new KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>();
                    result.Data.data = null;
                    result.Data.code = "02";
                    result.Data.message = "Thieu thong tin cau hinh bat buoc";
                    return new ApiResult(result.Data, this.ActionContext);
                }
                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                if (!string.IsNullOrWhiteSpace(SO_PHIEU))
                {
                    checksums.Add(SO_PHIEU);
                }
                if (!string.IsNullOrWhiteSpace(MA_HO_SO))
                {
                    checksums.Add(MA_HO_SO);
                }
                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                Inventec.Common.Logging.LogSystem.Info("SignHash: " + hashStr);

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.CheckStatusPayment(SO_PHIEU, MA_HO_SO);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>>();
                    result.Data = new KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("QrPayment")]
        [AllowAnonymous]
        public ApiResult QrPayment(KIOSK_QRPAYMENT qrPayment)
        {
            try
            {
                ApiResultObject<KioskResultTDO<KIOSK_QRPAYMENT_RESULT>> result = null;
                if (qrPayment == null || string.IsNullOrWhiteSpace(qrPayment.MA_HO_SO) || string.IsNullOrWhiteSpace(qrPayment.SO_PHIEU) || !qrPayment.SO_TIEN.HasValue)
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSK_QRPAYMENT_RESULT>>();
                    result.Data = new KioskResultTDO<KIOSK_QRPAYMENT_RESULT>();
                    result.Data.data = null;
                    result.Data.code = "03";
                    result.Data.message = "Thieu thong tin bat buoc";
                    return new ApiResult(result.Data, this.ActionContext);
                }
                if (string.IsNullOrWhiteSpace(Serectkey) || string.IsNullOrWhiteSpace(MerchantId))
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSK_QRPAYMENT_RESULT>>();
                    result.Data = new KioskResultTDO<KIOSK_QRPAYMENT_RESULT>();
                    result.Data.data = null;
                    result.Data.code = "02";
                    result.Data.message = "Thieu thong tin cau hinh bat buoc";
                    return new ApiResult(result.Data, this.ActionContext);
                }
                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(qrPayment.SO_PHIEU);
                checksums.Add(qrPayment.SO_TIEN.ToString());
                checksums.Add(qrPayment.MA_HO_SO);

                string dataHash = string.Join("|", checksums);

                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                Inventec.Common.Logging.LogSystem.Info("SignHash: " + hashStr);

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;


                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.QrPayment(qrPayment);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<KIOSK_QRPAYMENT_RESULT>>();
                    result.Data = new KioskResultTDO<KIOSK_QRPAYMENT_RESULT>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("phong-kham-counter")]
        [AllowAnonymous]
        public ApiResult phongkhamcounter(string MA_KHOA)
        {
            try
            {
                LogSystem.Error("IP: " + GetIp());
                if (String.IsNullOrWhiteSpace(CheckIp) && !IpAccept.Contains(GetIp()))
                {
                    //throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.Forbidden, "Forbidden!"));
                }
                ApiResultObject<KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp|SO_GTTT|LOAI_GTTT
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                if (!string.IsNullOrWhiteSpace(MA_KHOA))
                {
                    checksums.Add(MA_KHOA);
                }
                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, Serectkey);

                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    KioskRegisterManager mng = new KioskRegisterManager(CommonParam);
                    result = mng.GetPhongKhamCounter(MA_KHOA);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>>>();
                    result.Data = new KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>>();
                    result.Data.data = null;
                    result.Data.code = "999";
                    result.Data.message = "Sai xác thực chữ kí (sign)";
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
