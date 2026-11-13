using EMR.TDO;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.EmrIntegrate
{
    public partial class EmrDocumentManager : BusinessBase
    {
        public EmrDocumentManager()
            : base()
        {

        }

        public EmrDocumentManager(CommonParam param)
            : base(param)
        {

        }

        internal DocumentTDO CreateByTdo(DocumentTDO dataDoc, string tokenCode = null)
        {
            CommonParam paramCommon = new CommonParam();
            DocumentTDO data = null;
            try
            {
                //LogSystem.Info("dataDoc " + LogUtil.TraceData("EMR.URI.EmrDocument.CREATE_BY_TDO ", dataDoc));
                data = ApiConsumerManager.ApiConsumerStore.EmrConsumerWrapper.Post<DocumentTDO>(true, EMR.URI.EmrDocument.CREATE_BY_TDO, paramCommon, dataDoc);
                //LogSystem.Info("rs " + LogUtil.TraceData("EmrConsumer. ", data));
                if (data != null)
                {
                    if (paramCommon.BugCodes != null)
                    {
                        param.Messages.AddRange(paramCommon.BugCodes);
                    }
                    if (paramCommon.Messages != null)
                    {
                        param.Messages.AddRange(paramCommon.Messages);
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error("Call api " + EMR.URI.EmrDocument.CREATE_BY_TDO + " return fail ____"
                         + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tokenCode), tokenCode)
                         + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data)
                         + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => paramCommon), paramCommon)
                         );
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataDoc), dataDoc), ex);
                data = null;
            }

            return data;
        }

        internal bool DeleteByCode(string documentCode)
        {
            bool result = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(documentCode))
                {
                    CommonParam paramCommon = new CommonParam();
                    result = ApiConsumerManager.ApiConsumerStore.EmrConsumerWrapper.Post<bool>(true, "api/EmrDocument/DeleteByCode", paramCommon, documentCode);
                    if (!result)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Call api EmrDocument/DeleteByCode return fail ____"
                             + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => documentCode), documentCode)
                             + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => paramCommon), paramCommon)
                             );
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
