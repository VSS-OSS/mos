using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Pacs
{
    class HisServiceReqPacsTruncate : BusinessBase
    {
        internal HisServiceReqPacsTruncate()
            : base()
        {

        }

        internal HisServiceReqPacsTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(HIS_TREATMENT treatment, HIS_SERVICE_REQ data, List<HIS_SERE_SERV> sereServs)
        {
            bool result = false;
            try
            {
                if (data.IS_SENT_EXT.HasValue && (HisServiceReqTypeCFG.PACS_TYPE_IDs.Contains(data.SERVICE_REQ_TYPE_ID) || data.ALLOW_SEND_PACS == Constant.IS_TRUE))
                {
                    CommonParam pacsParam = new CommonParam();
                    IPacsProcessor processor = PacsFactory.GetProcessor(pacsParam);
                    PacsOrderData order = new PacsOrderData();
                    order.ServiceReq = data;
                    order.Treatment = treatment;
                    order.Deletes = sereServs.Where(o => o.IS_SENT_EXT == Constant.IS_TRUE).ToList();
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    result = processor != null ? processor.SendOrder(order, ref sqls, ref sqlParams) : false;
                    if (!result)
                    {
                        this.ReportPacsError(processor, pacsParam, data);
                    }
                }
                else
                {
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

        internal bool TruncateList(HIS_TREATMENT treatment, List<HIS_SERVICE_REQ> lstData, List<HIS_SERE_SERV> sereServs)
        {
            bool result = true;
            try
            {
                foreach (HIS_SERVICE_REQ data in lstData)
                {
                    if (data.IS_SENT_EXT.HasValue && (HisServiceReqTypeCFG.PACS_TYPE_IDs.Contains(data.SERVICE_REQ_TYPE_ID) || data.ALLOW_SEND_PACS == Constant.IS_TRUE))
                    {
                        CommonParam pacsParam = new CommonParam();
                        IPacsProcessor processor = PacsFactory.GetProcessor(pacsParam);
                        PacsOrderData order = new PacsOrderData();
                        order.ServiceReq = data;
                        order.Treatment = treatment;
                        order.Deletes = sereServs.Where(o => o.IS_SENT_EXT == Constant.IS_TRUE && o.SERVICE_REQ_ID == data.ID).ToList();
                        List<string> sqls = new List<string>();
                        Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                        if (result)
                        {
                            bool sent = processor != null ? processor.SendOrder(order, ref sqls, ref sqlParams) : false;
                            if (!sent)
                            {
                                this.ReportPacsError(processor, pacsParam, data);
                            }
                            result = sent;
                        }
                    }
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

        /// <summary>
        /// vCong 62522: gửi hủy sang PACS thất bại làm hủy chỉ định thất bại => đưa lý do (đã gắn nguồn lỗi) của processor
        /// (chạy trên CommonParam riêng) sang param trả về máy trạm, thay vì chỉ hiện lỗi chung.
        /// </summary>
        private void ReportPacsError(IPacsProcessor processor, CommonParam pacsParam, HIS_SERVICE_REQ data)
        {
            try
            {
                if (processor == null)
                {
                    IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChuaDuocCauHinhTichHopPacs, IntegrationPartner.Pacs(null),
                        String.Format("y lệnh {0} đã gửi sang PACS nhưng khóa cấu hình MOS.PACS.INTEGRATE_OPTION chưa chọn loại PACS tích hợp nên không gửi được lệnh hủy",
                            data != null ? data.SERVICE_REQ_CODE : ""));
                    return;
                }
                if (pacsParam != null && pacsParam.Messages != null)
                {
                    foreach (string msg in pacsParam.Messages)
                    {
                        if (IntegrationErrorMessage.IsBuilt(msg))
                        {
                            IntegrationErrorUtil.Add(param, msg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
