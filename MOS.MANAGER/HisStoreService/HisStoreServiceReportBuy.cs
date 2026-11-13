using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.OhsManager;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisStoreService
{
    public class ReportBuyInputData
    {
        public string ServiceCode { get; set; }
        public string CustLoginname { get; set; }
        public string CustUsername { get; set; }
    }

    class HisStoreServiceReportBuy: BusinessBase
    {
        internal HisStoreServiceReportBuy()
            : base()
        {
            this.Init();
        }

        internal HisStoreServiceReportBuy(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(HisStoreServiceReportBuyInputSDO data, ref HisStoreServiceReportBuySDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.VerifyRequireField(data.ServiceCode);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/ReportDownload", SystemConfigs.CFG__CLIENT_CODE);
                    ReportBuyInputData body = new ReportBuyInputData();
                    body.ServiceCode = data.ServiceCode;
                    body.CustLoginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    body.CustUsername = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}", SystemConfigs.CFG__BASE_URL, uriApi);

                    var ro = MOS.OhsManager.OhsApiProcessorBase.post_sync<HisStoreServiceReportBuySDO>(urlApi, body);
                    if (ro != null)
                    {
                        if (ro.Data != null)
                        {
                            resultData = ro.Data;
                        }
                        else
                        {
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
                    else
                    {
                        LogSystem.Info(LogUtil.TraceData("Input", data));
                        throw new Exception("Mua báo cáo trên chợ nguồn mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
            }
            return result;
        }
    }
}
