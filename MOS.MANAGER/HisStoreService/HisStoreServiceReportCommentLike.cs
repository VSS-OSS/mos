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
    public class ReportCommentLikeInputData
    {
        public string CommentId { get; set; } //Id nhận xét cần Thích/ Bỏ thích
        public string CustLoginname { get; set; }
        public string CustUsername { get; set; }
    }

    class HisStoreServiceReportCommentLike : BusinessBase
    {
        internal HisStoreServiceReportCommentLike()
            : base()
        {
            this.Init();
        }

        internal HisStoreServiceReportCommentLike(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(ReportCommentLikeInputSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisStoreServiceCheck checker = new HisStoreServiceCheck(param);
                valid = valid && checker.VerifyRequireFieldReportCommentLike(data);
                valid = valid && checker.IsValidConfigOhs();
                if (valid)
                {
                    string uriApi = string.Format("api/OhsStoreService/{0}/ReportCommentLike", SystemConfigs.CFG__CLIENT_CODE);
                    //baseUrl/uri_api?{các param nếu có}
                    var urlApi = string.Format("{0}{1}", SystemConfigs.CFG__BASE_URL, uriApi);

                    ReportCommentLikeInputData body = new ReportCommentLikeInputData();
                    body.CommentId = data.CommentId;
                    body.CustLoginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    body.CustUsername = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                    var ro = MOS.OhsManager.OhsApiProcessorBase.post_sync<bool>(urlApi, body);
                    if (ro != null)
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
                        return result;
                    }
                    else
                    {
                        LogSystem.Info(LogUtil.TraceData("Input", body));
                        throw new Exception("Gọi api Thích/ Bỏ thích nhận xét báo cáo chợ His mở thất bại." + LogUtil.TraceData("urlApi", urlApi));
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
