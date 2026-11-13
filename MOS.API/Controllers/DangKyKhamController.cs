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
using MOS.MANAGER.HDBankRegister;
using System.Threading.Tasks;

namespace MOS.API.Controllers
{
    public class DangKyKhamController : BaseApiController
    {
        //static string FileCer = ConfigurationManager.AppSettings["MOS.MANAGER.HDBank.CertificatePath"];
        static string HashAlg = ConfigurationManager.AppSettings["MOS.MANAGER.HDBank.HashAlg"];
        static string MerchantId = ConfigurationManager.AppSettings["MOS.MANAGER.HDBank.MerchantId"];
        static string SerectKey = ConfigurationManager.AppSettings["MOS.MANAGER.HDBank.SerectKey"];

        [HttpGet]
        [ActionName("benhnhan")]
        [AllowAnonymous]
        public ApiResult benhnhan(string SO_GTTT = null, string LOAI_GTTT = null, string DIEN_THOAI = null)
        {
            try
            {
                ApiResultObject<HDBankResultTDO<THONGTINBENHNHAN>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp|SO_GTTT|LOAI_GTTT
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(SO_GTTT);
                checksums.Add(LOAI_GTTT);

                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, SerectKey);

                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    HDBankRegisterManager mng = new HDBankRegisterManager(CommonParam);
                    result = mng.GetBenhNhan(SO_GTTT, LOAI_GTTT, DIEN_THOAI);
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
                    result = new ApiResultObject<HDBankResultTDO<THONGTINBENHNHAN>>();
                    result.Data = new HDBankResultTDO<THONGTINBENHNHAN>();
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
                ApiResultObject<HDBankResultTDO<THONGTINBENHNHAN>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp|SO_GTTT|LOAI_GTTT
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(SO_GTTT);
                checksums.Add(LOAI_GTTT);

                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, SerectKey);

                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;

                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    HDBankRegisterManager mng = new HDBankRegisterManager(CommonParam);
                    result = await mng.bhyt(SO_GTTT, LOAI_GTTT, HO_TEN, NGAY_SINH, GIOI_TINH);
                    return new ApiResult(result.Data, this.ActionContext);
                }
                else
                {
                    result = new ApiResultObject<HDBankResultTDO<THONGTINBENHNHAN>>();
                    result.Data = new HDBankResultTDO<THONGTINBENHNHAN>();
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
        [ActionName("dich-vu-tree")]
        [AllowAnonymous]
        public ApiResult dichvutree()
        {
            try
            {
                ApiResultObject<HDBankResultTDO<List<LOAIKHAM>>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());

                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, SerectKey);

                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");

                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    HDBankRegisterManager mng = new HDBankRegisterManager(CommonParam);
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
                    result = new ApiResultObject<HDBankResultTDO<List<LOAIKHAM>>>();
                    result.Data = new HDBankResultTDO<List<LOAIKHAM>>();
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
        public ApiResult dangkykcb(DANGKYKCB dangky)
        {
            try
            {
                ApiResultObject<HDBankResultTDO<DANGKYKCBKETQUA>> result = null;
                //x-sign field: x-merchant-ID|x-timestamp|MA_BN
                List<string> checksums = new List<string>();
                checksums.Add(MerchantId);
                IEnumerable<string> timestamp = Request.Headers.GetValues("x-timestamp");
                checksums.Add(timestamp.FirstOrDefault());
                checksums.Add(dangky.THONG_TIN_BENH_NHAN.MA_BN);
                string dataHash = string.Join("|", checksums);
                string hashStr = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, SerectKey);
                IEnumerable<string> sign = Request.Headers.GetValues("x-sign");
                bool valid = true;
                valid = valid && sign.FirstOrDefault() == hashStr;
                if (valid)
                {
                    CommonParam CommonParam = new CommonParam();
                    HDBankRegisterManager mng = new HDBankRegisterManager(CommonParam);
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
                    result = new ApiResultObject<HDBankResultTDO<DANGKYKCBKETQUA>>();
                    result.Data = new HDBankResultTDO<DANGKYKCBKETQUA>();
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