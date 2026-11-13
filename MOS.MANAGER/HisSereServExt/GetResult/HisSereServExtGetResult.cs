using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsBackKhoa;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReq.Update.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServExt.GetResult
{
    class HisSereServExtGetResult : BusinessBase
    {
         internal HisSereServExtGetResult()
            : base()
        {
            this.Init();
        }

        internal HisSereServExtGetResult(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(long sere_serv_id)
        {
            bool valid = true;
            try
            {
                int pacsIntegrateOption = PacsCFG.PACS_INTEGRATE_OPTION;
                if (pacsIntegrateOption != 3)
                {
                    this.param.Messages.Add("Hệ thống PACS hiện tại chưa hỗ trợ tính năng này.");
                    return false;
                }
                HIS_SERE_SERV sereServ = new HisSereServGet().GetById(sere_serv_id);
                if (sereServ == null)
                {
                    this.param.Messages.Add("Không tồn tại dịch vụ tương ứng với ID gửi lên.");
                    return false;
                }
                var pacsProcessor = new PacsBackKhoaReadProcessor(param);
                var pacsResult = pacsProcessor.GetResultBySereServId(sere_serv_id);

                if (pacsResult == null)
                {
                    this.param.Messages.Add(string.Format("Dịch vụ {0} chưa có kết quả. Vui lòng kiểm tra lại.", sereServ.TDL_SERVICE_NAME));
                    return false;
                }
                var serviceReq = new HisServiceReqGet().GetById(sereServ.SERVICE_REQ_ID.Value);
                if (serviceReq != null)
                {
                    if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                        new HisServiceReqUpdateStart(param).StartWithTime(serviceReq, ref serviceReq);

                    bool allDone = new HisSereServGet().GetByServiceReqId(serviceReq.ID).All(x => x.IS_ACTIVE == 1);
                    if (serviceReq.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL && allDone)
                        new HisServiceReqUpdateFinish().FinishWithTime(serviceReq, ref serviceReq);

                    var ext = new HisSereServExtGet().GetBySereServId(sereServ.ID);
                    if (ext != null)
                    {
                        ext.CONCLUDE = pacsResult.Conclude;
                        ext.DESCRIPTION = pacsResult.Description;
                        //Ghi chu theo cau hinh MOS.PACS.SERVICE_TIME.OPTION giong hai cua nhan ket qua kia:
                        //mac dinh PACS lam chu (PACS co gui thi de, khong gui thi giu cua HIS),
                        //dat 1 thi HIS lam chu (hanh vi viec 3061-51474).
                        if (PacsCFG.SERVICE_TIME_OPTION == PacsServiceTimeOption.TAKE_FROM_PACS)
                        {
                            ext.NOTE = !String.IsNullOrWhiteSpace(pacsResult.Note) ? pacsResult.Note : ext.NOTE;
                        }
                        else
                        {
                            ext.NOTE = !String.IsNullOrWhiteSpace(ext.NOTE) ? ext.NOTE : pacsResult.Note;
                        }
                        new HisSereServExtUpdate().Update(ext, false);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
