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
    public class ReportCommentInputData
    {
        public string ServiceCode { get; set; }
        public string Content { get; set; }
        public string ParentId { get; set; }
        public string CustLoginname { get; set; }
        public string CustUsername { get; set; }
    }
    class HisStoreServiceReportComment: BusinessBase
    {
        internal HisStoreServiceReportComment()
            : base()
        {
            this.Init();
        }

        internal HisStoreServiceReportComment(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(ReportCommentInputSDO data, ref ReportCommentResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.VerifyRequireFieldReportComment(data);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/ReportComment", SystemConfigs.CFG__CLIENT_CODE);
                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}", SystemConfigs.CFG__BASE_URL, uriApi);

                    ReportCommentInputData body = new ReportCommentInputData();
                    body.ServiceCode = data.ServiceCode;
                    body.Content = data.Content;
                    body.ParentId = data.ParentId;
                    body.CustLoginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    body.CustUsername = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                    var ro = MOS.OhsManager.OhsApiProcessorBase.post_sync<ReportCommentResultSDO>(urlApi, body);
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
                        LogSystem.Info(LogUtil.TraceData("Input", body));
                        throw new Exception("Gọi api nhận xét báo cáo chợ His mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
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
