using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBloodVolume;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.BloodStock
{
    /// <summary>
    /// BVNTP: luu chi dinh che pham mau theo tui => gui moi y lenh tui 1 phieu sang kho mau ngoai (Minh Tam).
    /// Goi sau khi da tao y lenh, dich vu (chua tra ket qua). Loi bat ky tui nao => throw de lop goi rollback ca lan chi dinh.
    /// </summary>
    class HisServiceReqBloodStockSend : BusinessBase
    {
        internal HisServiceReqBloodStockSend()
            : base()
        {
        }

        internal HisServiceReqBloodStockSend(CommonParam param)
            : base(param)
        {
        }

        /// <param name="bagServiceReqs">Cac y lenh tui vua tao, theo thu tu tui</param>
        internal void Run(HIS_TREATMENT treatment, List<HIS_SERVICE_REQ> bagServiceReqs)
        {
            //Cau hinh trong hoac lan luu khong co y lenh tui => nhu cu, khong truy van them
            if (!HisServiceReqBloodStockUtil.IsEnabled || !IsNotNullOrEmpty(bagServiceReqs))
            {
                return;
            }

            List<long> ids = bagServiceReqs.Select(o => o.ID).ToList();
            //Doc lai tu DB: ASSIGN_TURN_CODE do trigger sinh, TDL_* cua dich vu
            List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().GetByIds(ids);
            List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqIds(ids);

            //Chuan bi du lieu cho moi tui truoc khi gui tui nao: thieu khai bao loai mau thi bao loi, khong gui
            List<BagOrder> orders = new List<BagOrder>();
            foreach (long id in ids)
            {
                HIS_SERVICE_REQ serviceReq = serviceReqs != null ? serviceReqs.FirstOrDefault(o => o.ID == id) : null;
                HIS_SERE_SERV bloodSereServ = sereServs != null ? sereServs.FirstOrDefault(o => o.SERVICE_REQ_ID == id && HisServiceReqBloodStockUtil.IsBloodProduct(o)) : null;
                if (serviceReq == null || bloodSereServ == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Khong tim thay y lenh tui hoac dong che pham cua y lenh tui. SERVICE_REQ_ID: " + id);
                }

                //Loai mau dang hoat dong co ma trung ma dich vu che pham: lay ma thanh phan, the tich (nhu Ke don mau lay tu danh muc Loai mau)
                HIS_BLOOD_TYPE bloodType = HisBloodTypeCFG.DATA != null ? HisBloodTypeCFG.DATA.FirstOrDefault(o => o.IS_ACTIVE == Constant.IS_TRUE && o.BLOOD_TYPE_CODE == bloodSereServ.TDL_SERVICE_CODE) : null;
                if (bloodType == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_ChePhamMauChuaKhaiLoaiMauCungMa, bloodSereServ.TDL_SERVICE_CODE, bloodSereServ.TDL_SERVICE_NAME);
                    throw new Exception("Che pham chua khai loai mau cung ma. SERVICE_CODE: " + bloodSereServ.TDL_SERVICE_CODE);
                }

                int volume = 0;
                if (bloodType.BLOOD_VOLUME_ID > 0)
                {
                    HIS_BLOOD_VOLUME bloodVolume = new HisBloodVolumeGet().GetById(bloodType.BLOOD_VOLUME_ID);
                    if (bloodVolume != null && bloodVolume.VOLUME > 0)
                    {
                        volume = (int)bloodVolume.VOLUME;
                    }
                }
                orders.Add(new BagOrder() { ServiceReq = serviceReq, BloodSereServ = bloodSereServ, BloodType = bloodType, Volume = volume });
            }

            V_HIS_PATIENT patient = new HisPatientGet().GetViewById(treatment.PATIENT_ID);
            ExternalBloodApiProcessor processor = new ExternalBloodApiProcessor(param);
            for (int i = 0; i < orders.Count; i++)
            {
                BagOrder order = orders[i];
                string headline = string.Format("Gửi yêu cầu máu sang hệ thống kho máu Minh Tâm thất bại (túi {0}/{1} - {2})", i + 1, orders.Count, order.BloodSereServ.TDL_SERVICE_NAME);
                if (!processor.SaveBloodBag(treatment, patient, order.ServiceReq, order.BloodSereServ, order.BloodType, order.Volume, headline))
                {
                    LogSystem.Warn("Gui tui mau sang kho mau ngoai that bai. SERVICE_REQ_CODE: " + order.ServiceReq.SERVICE_REQ_CODE + ". Rollback chi dinh");
                    throw new Exception("Gui tui mau sang kho mau ngoai that bai. Rollback du lieu");
                }
                LogSystem.Info("Gui tui mau sang kho mau ngoai thanh cong. SERVICE_REQ_CODE: " + order.ServiceReq.SERVICE_REQ_CODE);
            }

            long now = Inventec.Common.DateTime.Get.Now().Value;
            if (!HisServiceReqBloodStockUtil.UpdateStt(ids, HisServiceReqBloodStockUtil.STT__DA_GUI_KHO, now))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                throw new Exception("Cap nhat BLOOD_STOCK_STT = Da gui kho that bai. Rollback du lieu");
            }
            foreach (BagOrder order in orders)
            {
                order.ServiceReq.BLOOD_STOCK_STT = HisServiceReqBloodStockUtil.STT__DA_GUI_KHO;
                order.ServiceReq.BLOOD_STOCK_TIME = now;
                new EventLogGenerator(EventLog.Enum.HisServiceReq_CapNhatTrangThaiTuiMauKhoMau, HisServiceReqBloodStockUtil.GetSttName(null), HisServiceReqBloodStockUtil.GetSttName(HisServiceReqBloodStockUtil.STT__DA_GUI_KHO))
                    .TreatmentCode(treatment.TREATMENT_CODE)
                    .ServiceReqCode(order.ServiceReq.SERVICE_REQ_CODE)
                    .Run();
            }
        }

        private class BagOrder
        {
            public HIS_SERVICE_REQ ServiceReq { get; set; }
            public HIS_SERE_SERV BloodSereServ { get; set; }
            public HIS_BLOOD_TYPE BloodType { get; set; }
            public int Volume { get; set; }
        }
    }
}
