using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.OhsManager;
using MOS.SDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisStoreService
{
    public class HisStoreServiceGet : BusinessBase
    {
         public HisStoreServiceGet()
            : base()
        {

        }

         public HisStoreServiceGet(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Lấy danh sách báo cáo trên chợ nguồn mở
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal List<HisStoreServiceReportSDO> ReportGet(HisStoreServiceReportFilter filter)
        {
            List<HisStoreServiceReportSDO> result = null;
            try
            {
               bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/ReportGetPaging", SystemConfigs.CFG__CLIENT_CODE);

                    int? pageIndex = (param.Start ?? param.Limit) + 1;
                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}?Keyword={2}&ServiceCategoryCode={3}&FeeType={4}&OrderField={5}&OrderDirection={6}&PageSize={7}&PageIndex={8}", SystemConfigs.CFG__BASE_URL, uriApi, filter.Keyword, filter.ServiceCategoryCode, filter.FeeType, filter.OrderField, filter.OrderDirection, param.Limit, pageIndex);

                    var ro = MOS.OhsManager.OhsApiProcessorBase.get_async<List<HisStoreServiceReportSDO>>(urlApi);
                    if(ro == null)
                    {
                        throw new Exception("Lấy danh sách báo cáo trên chợ nguồn mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
                    }
                    else
                    {
                        result = ro.Data;
                        param.Count = (int)ro.TotalRecords;
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.Messages))
                        {
                            param.Messages.AddRange(ro.Param.Messages);
                        }
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.BugCodes))
                        {
                            param.BugCodes.AddRange(ro.Param.BugCodes);
                        }
                    }
                    
                    if (IsNotNullOrEmpty(result))
                    {
                        //Thuc hien phan trang lai theo du lieu param tu client
                        int start = param.Start.HasValue ? param.Start.Value : 0;
                        int limit = param.Limit.HasValue ? param.Limit.Value : Int32.MaxValue;
                        return result.Skip(start).Take(limit).ToList();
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


        /// <summary>
        /// Lấy danh phân loại báo cáo trên chợ nguồn mở
        /// </summary>
        /// <returns></returns>
        internal List<HisStoreServiceReportCategorySDO> ReportCategoryGet()
        {
            List<HisStoreServiceReportCategorySDO> result = null;
            try
            {
                bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/GetServiceCategory", SystemConfigs.CFG__CLIENT_CODE);
                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}", SystemConfigs.CFG__BASE_URL, uriApi);

                    var ro = MOS.OhsManager.OhsApiProcessorBase.get_async<List<HisStoreServiceReportCategorySDO>>(urlApi);
                    if (ro == null)
                    {
                        throw new Exception("Lấy danh sách phân loại báo cáo trên chợ nguồn mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
                    }
                    else
                    {
                        result = ro.Data;
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.Messages))
                        {
                            param.Messages.AddRange(ro.Param.Messages);
                        }
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.BugCodes))
                        {
                            param.BugCodes.AddRange(ro.Param.BugCodes);
                        }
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


        /// <summary>
        /// Lấy thông tin chi tiết báo cáo chợ nguồn mở
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal HisStoreServiceReportDetailSDO ReportGetDetail(string serviceCode)
        {
            HisStoreServiceReportDetailSDO result = new HisStoreServiceReportDetailSDO();
            try
            {
                bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.VerifyRequireField(serviceCode);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/ReportGetDetail", SystemConfigs.CFG__CLIENT_CODE);
                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}?ServiceCode={2}&CustLoginname={3}", SystemConfigs.CFG__BASE_URL, uriApi, serviceCode, Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());

                    var ro = MOS.OhsManager.OhsApiProcessorBase.get_async<HisStoreServiceReportDetailSDO>(urlApi);
                    if(ro == null)
                    {
                        throw new Exception("Lấy thông tin chi tiết báo cáo chợ nguồn mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
                    }
                    else
                    {
                        result = ro.Data;
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.Messages))
                        {
                            param.Messages.AddRange(ro.Param.Messages);
                        }
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.BugCodes))
                        {
                            param.BugCodes.AddRange(ro.Param.BugCodes);
                        }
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

        /// <summary>
        /// Lấy danh sách nhận xét của báo cáo trên chợ nguồn mở
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal List<ReportCommentGetPagingResultSDO> ReportCommentGetPaging(ReportCommentGetPagingFilter filter)
        {
            List<ReportCommentGetPagingResultSDO> result = null;
            try
            {
                bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.VerifyRequireField(filter.ServiceCode);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/ReportCommentGetPaging", SystemConfigs.CFG__CLIENT_CODE);

                    int? pageIndex = (param.Start ?? param.Limit) + 1;
                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}?ServiceCode={2}&ParentId={3}&CustLoginname={4}&PageSize={5}&PageIndex={6}", SystemConfigs.CFG__BASE_URL, uriApi, filter.ServiceCode, filter.ParentId, Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName(), param.Limit, pageIndex);

                    var ro = MOS.OhsManager.OhsApiProcessorBase.get_async<List<ReportCommentGetPagingResultSDO>>(urlApi);
                    if (ro == null)
                    {
                        throw new Exception("Lấy danh sách báo cáo trên chợ nguồn mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
                    }
                    else
                    {
                        result = ro.Data;
                        param.Count = (int)ro.TotalRecords;
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.Messages))
                        {
                            param.Messages.AddRange(ro.Param.Messages);
                        }
                        if (ro.Param != null && IsNotNullOrEmpty(ro.Param.BugCodes))
                        {
                            param.BugCodes.AddRange(ro.Param.BugCodes);
                        }
                    }

                    if (IsNotNullOrEmpty(result))
                    {
                        //Thuc hien phan trang lai theo du lieu param tu client
                        int start = param.Start.HasValue ? param.Start.Value : 0;
                        int limit = param.Limit.HasValue ? param.Limit.Value : Int32.MaxValue;
                        return result.Skip(start).Take(limit).ToList();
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
    }
}
