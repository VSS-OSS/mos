using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisNumOrderBlock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisNumOrderIssue
{
    internal class HisNumOrderIssueUtil : BusinessBase
    {		
        internal HisNumOrderIssueUtil()
            : base()
        {

        }

        internal HisNumOrderIssueUtil(CommonParam param)
            : base(param)
        {

        }

        public void Issue(long issueTime, long roomId, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, ref long? resultNumOrder, ref long? resultNumOrderIssueId, ref string fromTime, ref string toTime)
        {
            //Trong truong hop cau hinh cap STT theo block thoi gian
            if (HisRoomCFG.BLOCK_NUM_ORDER_ROOM_IDs != null && HisRoomCFG.BLOCK_NUM_ORDER_ROOM_IDs.Contains(roomId))
            {
                long issueDate = Inventec.Common.DateTime.Get.StartDay(issueTime).Value;

                //Neu da co STT thi lay theo STT duoc cap.
                //Client da giu cho truoc do: chot luot giu thanh dat that, va PHAI giu lai con tro
                //NUM_ORDER_ISSUE_ID (truoc day khong gan nen y lenh mat lien ket, dong giu thanh rac) - viec 54282
                if (numOrder.HasValue && numOrderIssueId.HasValue)
                {
                    HisNumOrderIssueHoldUtil holdUtil = new HisNumOrderIssueHoldUtil(param);
                    if (!holdUtil.ConfirmHold(numOrderIssueId.Value))
                    {
                        throw new Exception("Ket thuc xu ly");
                    }
                    resultNumOrder = numOrder.Value;
                    resultNumOrderIssueId = numOrderIssueId.Value;

                    //Dien lai khung gio: luong hen kham can NEXT_EXAM_FROM_TIME/TO_TIME
                    HIS_NUM_ORDER_BLOCK holdBlock = holdUtil.GetBlockOfIssue(numOrderIssueId.Value);
                    if (holdBlock != null)
                    {
                        fromTime = holdBlock.FROM_TIME;
                        toTime = holdBlock.TO_TIME;
                    }
                }
                //Neu chon block thi kiem tra xem block da co nguoi dat chua, chua dat thi tao "issue" de lay STT
                else if (numOrderBlockId.HasValue)
                {
                    HisNumOrderBlockOccupiedStatusFilter filter = new HisNumOrderBlockOccupiedStatusFilter();
                    filter.NUM_ORDER_BLOCK_ID = numOrderBlockId.Value;
                    filter.ISSUE_DATE = issueDate;
                    filter.ROOM_ID = roomId;
                    List<HisNumOrderBlockSDO> data = new HisNumOrderBlockGet().GetOccupiedStatus(filter);

                    if (!IsNotNullOrEmpty(data))
                    {
                        string date = Inventec.Common.DateTime.Convert.TimeNumberToDateString(issueDate);
                        V_HIS_ROOM room = HisRoomCFG.DATA.Where(o => o.ID == roomId).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamKhongHopLe, room.ROOM_NAME, date);
                        throw new Exception("Ket thuc xu ly");
                    }

                    List<HisNumOrderBlockSDO> availables = data != null ? data.Where(o => o.IS_ISSUED != Constant.IS_TRUE).ToList() : null;
                    if (!IsNotNullOrEmpty(availables))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamNayDaDuocDangKy);
                        throw new Exception("Ket thuc xu ly");
                    }

                    //Luot giu da het han van con nam trong bang: khong don thi INSERT se dam UK1
                    //du o do dang hien la con trong (viec 54282)
                    LogSystem.Info("HOLD54282 don luot giu het han truoc khi cap so. Block: " + numOrderBlockId.Value + ", Ngay: " + issueDate);
                    new HisNumOrderIssueHoldUtil(param).DeleteExpiredHold(numOrderBlockId.Value, issueDate);

                    HIS_NUM_ORDER_ISSUE numOrderIssue = new HIS_NUM_ORDER_ISSUE();
                    numOrderIssue.NUM_ORDER_BLOCK_ID = numOrderBlockId.Value;
                    numOrderIssue.ISSUE_DATE = issueDate;

                    if (!new HisNumOrderIssueCreate().Create(numOrderIssue))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamNayDaDuocDangKy);
                        throw new Exception("Ket thuc xu ly");
                    }

                    resultNumOrder = availables[0].NUM_ORDER;
                    resultNumOrderIssueId = numOrderIssue.ID;
                    fromTime = availables[0].FROM_TIME;
                    toTime = availables[0].TO_TIME;
                }
                //Neu ko chon thi tu dong lay block con trong nho nhat
                else
                {
                    string toTimeFrom = issueTime.ToString().Substring(8, 6);

                    HisNumOrderBlockOccupiedStatusFilter filter = new HisNumOrderBlockOccupiedStatusFilter();
                    filter.ISSUE_DATE = issueDate;
                    filter.ROOM_ID = roomId;
                    filter.TO_TIME__FROM = toTimeFrom;
                    List<HisNumOrderBlockSDO> sdo = new HisNumOrderBlockGet().GetOccupiedStatus(filter);
                    HisNumOrderBlockSDO available = sdo != null ? sdo.Where(o => o.IS_ISSUED != Constant.IS_TRUE).OrderBy(o => o.FROM_TIME).FirstOrDefault() : null;
                    if (available == null)
                    {
                        string date = Inventec.Common.DateTime.Convert.TimeNumberToDateString(issueDate);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_NgayNayDaDuocDangKyHet, date);
                        throw new Exception("Ket thuc xu ly");
                    }

                    //Nhu tren: don dong giu da het han cua chinh block sap cap so (viec 54282)
                    new HisNumOrderIssueHoldUtil(param).DeleteExpiredHold(available.NUM_ORDER_BLOCK_ID, issueDate);

                    HIS_NUM_ORDER_ISSUE numOrderIssue = new HIS_NUM_ORDER_ISSUE();
                    numOrderIssue.NUM_ORDER_BLOCK_ID = available.NUM_ORDER_BLOCK_ID;
                    numOrderIssue.ISSUE_DATE = issueDate;

                    if (!new HisNumOrderIssueCreate().Create(numOrderIssue))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisNumOrderIssue_KhungGioKhamNayDaDuocDangKy);
                        throw new Exception("Ket thuc xu ly");
                    }

                    resultNumOrder = available.NUM_ORDER;
                    fromTime = available.FROM_TIME;
                    toTime = available.TO_TIME;
                    resultNumOrderIssueId = numOrderIssue.ID;
                }
            }
        }

        public void SetNumOrder(HIS_SERVICE_REQ serviceReq)
        {
            this.SetNumOrder(serviceReq, null, null, null);
        }

        /// <summary>
        /// Nha dong cap so cua y lenh (huy y lenh, doi phong, doi ngay) - viec 54282.
        /// onlyFutureBlock = true: chi nha khi block con o tuong lai.
        /// Loi khi nha chi ghi log, khong lam vo nghiep vu chinh.
        /// </summary>
        public void ReleaseIssue(long? numOrderIssueId, bool onlyFutureBlock)
        {
            try
            {
                if (!numOrderIssueId.HasValue || numOrderIssueId.Value <= 0)
                {
                    return;
                }
                new HisNumOrderIssueHoldUtil(param).ReleaseIssueOfServiceReq(numOrderIssueId.Value, onlyFutureBlock);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public void SetNumOrder(HIS_SERVICE_REQ serviceReq, long? numOrderBlockId, long? numOrderIssueId, long? numOrder)
        {
            //Xu ly de lay STT kham
            long? resultNumOrder = null;
            long? resultNumOrderIssueId = null;
            string fromTime = null;
            string toTime = null;
            new HisNumOrderIssueUtil(param).Issue(serviceReq.INTRUCTION_TIME, serviceReq.EXECUTE_ROOM_ID, numOrderBlockId, numOrderIssueId, numOrder, ref resultNumOrder, ref resultNumOrderIssueId, ref fromTime, ref toTime);

            serviceReq.NUM_ORDER = resultNumOrder;
            serviceReq.NUM_ORDER_ISSUE_ID = resultNumOrderIssueId;
        }
    }
}
