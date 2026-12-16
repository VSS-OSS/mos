using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.BloodStock
{
    /// <summary>
    /// BVNTP: lenh Bat dau/Ket thuc/Huy bat dau/Huy ket thuc cua tai khoan kho mau ngoai (Minh Tam) tren y lenh tui da gui kho
    /// chi doi trang thai kho (BLOOD_STOCK_STT), khong doi trang thai, gio bat dau/ket thuc, nguoi thuc hien cua y lenh
    /// (y lenh tui do Labconn dieu khien).
    /// </summary>
    class HisServiceReqBloodStockStatus : BusinessBase
    {
        internal HisServiceReqBloodStockStatus()
            : base()
        {
        }

        internal HisServiceReqBloodStockStatus(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Tra ve true neu lenh thuoc nhanh kho mau ngoai (da xu ly xong: ket qua o resultData, loi o param);
        /// false de API xu ly nhu cu.
        /// Cau hinh tai khoan kho mau trong hoac nguoi goi khong phai tai khoan kho mau => false ngay, khong truy van DB.
        /// </summary>
        /// <param name="id">ID y lenh (API theo ID)</param>
        /// <param name="code">Ma y lenh (API theo ma), dung khi khong co id</param>
        /// <param name="time">Gio kho mau gui kem (API "kem gio"), null = gio may chu</param>
        internal bool TryRun(long? id, string code, BloodStockCommand command, long? time, ref HIS_SERVICE_REQ resultData)
        {
            if (!HisServiceReqBloodStockUtil.IsExternalStockUser())
            {
                return false;
            }

            HIS_SERVICE_REQ serviceReq = null;
            if (id.HasValue && id.Value > 0)
            {
                serviceReq = new HisServiceReqGet().GetById(id.Value);
            }
            else
            {
                serviceReq = this.GetByCode(code);
            }

            //Khong phai y lenh tui da gui kho (don mau cua Ke don mau, y lenh thuong...) => nhu cu
            if (serviceReq == null || !serviceReq.BLOOD_STOCK_STT.HasValue)
            {
                return false;
            }

            this.Run(serviceReq, command, time, ref resultData);
            return true;
        }

        /// <summary>
        /// Tim y lenh chua xoa theo ma (chap nhan ma du 12 so hoac bo so 0 o dau)
        /// </summary>
        internal HIS_SERVICE_REQ GetByCode(string code)
        {
            string serviceReqCode = HisServiceReqBloodStockUtil.NormalizeServiceReqCode(code);
            if (serviceReqCode == null)
            {
                return null;
            }
            HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
            filter.SERVICE_REQ_CODE__EXACT = serviceReqCode;
            List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);
            return serviceReqs != null ? serviceReqs.FirstOrDefault(o => o.IS_DELETE != MOS.UTILITY.Constant.IS_TRUE) : null;
        }

        private void Run(HIS_SERVICE_REQ serviceReq, BloodStockCommand command, long? time, ref HIS_SERVICE_REQ resultData)
        {
            short current = serviceReq.BLOOD_STOCK_STT.Value;
            short target;
            BloodStockTransition transition = HisServiceReqBloodStockUtil.Transit(current, command, out target);

            if (transition == BloodStockTransition.SAME)
            {
                //Goi lap: tra thanh cong, khong doi gi
                resultData = serviceReq;
                return;
            }

            if (transition == BloodStockTransition.INVALID)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_TuiMauKhongTheChuyenTrangThaiKho,
                    serviceReq.SERVICE_REQ_CODE, HisServiceReqBloodStockUtil.GetSttName(current), HisServiceReqBloodStockUtil.GetCommandName(command));
                return;
            }

            if (command == BloodStockCommand.FINISH)
            {
                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                if (sereServs == null || !sereServs.Exists(HisServiceReqBloodStockUtil.IsBloodProduct))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_YLenhKhongConDongMauKhongTheXuat, serviceReq.SERVICE_REQ_CODE);
                    return;
                }
            }

            long stockTime = time.HasValue && time.Value > 0 ? time.Value : Inventec.Common.DateTime.Get.Now().Value;
            if (!HisServiceReqBloodStockUtil.UpdateStt(new List<long>() { serviceReq.ID }, target, stockTime))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                LogSystem.Error("Cap nhat BLOOD_STOCK_STT that bai. SERVICE_REQ_ID: " + serviceReq.ID);
                return;
            }

            serviceReq.BLOOD_STOCK_STT = target;
            serviceReq.BLOOD_STOCK_TIME = stockTime;
            new EventLogGenerator(EventLog.Enum.HisServiceReq_CapNhatTrangThaiTuiMauKhoMau, HisServiceReqBloodStockUtil.GetSttName(current), HisServiceReqBloodStockUtil.GetSttName(target))
                .TreatmentCode(serviceReq.TDL_TREATMENT_CODE)
                .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                .Run();
            resultData = serviceReq;
        }
    }
}
