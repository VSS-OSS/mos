using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisMachine;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisServiceReq.Pacs;
using MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor;
using MOS.MANAGER.HisServiceReq.Test.LisSenderV1;
using MOS.MANAGER.HisServiceReq.Test.SendResultToLabconn;
using MOS.MANAGER.HisServiceReq.Test.LisIntegrateThread;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.MANAGER.Config.CFG;
using Inventec.Common.DateTime;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisServiceReq
{
    /// <summary>
    /// Xu ly nghiep vu nguoi dung chu dong gui chi dinh sang LIS/PACS
    /// </summary>
    partial class HisServiceReqRequestOrder : BusinessBase
    {
        internal HisServiceReqRequestOrder()
            : base()
        {

        }

        internal HisServiceReqRequestOrder(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// Gui lai y/c XN/PACS sang he thong LIS tich hop
        /// </summary>
        /// <param name="serviceReqId"></param>
        /// <returns></returns>
        internal bool Run(long serviceReqId)
        {
            bool flag = false;
            try
            {
                HIS_SERVICE_REQ sr = null;
                List<HIS_SERE_SERV> ss = null;
                if (IsAllowToSend(serviceReqId, ref sr, ref ss))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (sr.SERVICE_REQ_TYPE_ID == 2)
                    {
                        if (Lis2CFG.LIS_INTEGRATION_VERSION == Lis2CFG.LisIntegrationVersion.V2)
                        {
                            OrderData orderData = new OrderData();
                            orderData.ServiceReq = sr;
                            orderData.Availables = ss;
                            orderData.Inserts = ss;
                            ILisProcessor processor = LisFactory.GetProcessor(base.param);
                            List<string> messages = null;
                            if (Lis2CFG.LIS_INTEGRATION_TYPE == Lis2CFG.LisIntegrationType.LABCONN)
                            {
                                LogSystem.Info("Batdau goi api send to Labconn");
                                List<long> executeRoomId = DataPrepare.GetExecuteRoomId();
                                LogSystem.Info(LogUtil.TraceData("thong tin phong xu ly executeRoomIds:", executeRoomId));
                                if (IsNotNullOrEmpty(executeRoomId) && executeRoomId.Contains(orderData.ServiceReq.EXECUTE_ROOM_ID))
                                {
                                    if (new LisLabconnProcessor(base.param).ProcessDataToLabconn(new List<HIS_SERVICE_REQ> { orderData.ServiceReq }))
                                    {
                                        flag = true;
                                    }
                                    else
                                    {
                                        LogSystem.Warn("ProcessDataToLabconn that bai");
                                    }
                                }
                                else
                                {
                                    LogSystem.Warn("Y lenh hien tai khong thuoc phong xu ly trong cau hinh dia chi Lis");
                                }
                                LogSystem.Info("Ketthuc goi api send to Labconn");
                            }
                            else if (processor != null)
                            {
                                flag = processor.RequestOrder(orderData, ref messages);
                                if (flag && !new UpdateOrderStatus(base.param).UpdateSentOrder(new List<OrderData> { orderData }))
                                {
                                    LogSystem.Warn("Cap nhat trang thai 'Da gui sang LIS' that bai");
                                }
                            }
                        }
                        else if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                        {
                            flag = new LisUtil(base.param).SendOrderToLis(serviceReqId, ss, ref sqls, ref sqlParams);
                            if (flag && IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                            {
                                LogSystem.Warn("Cap nhat trang thai 'Da gui sang LIS/PACS' that bai");
                            }
                        }
                    }
                    else if (sr.ALLOW_SEND_PACS == 1)
                    {
                        PacsOrderData pacsOrderData = new PacsOrderData();
                        pacsOrderData.ServiceReq = sr;
                        pacsOrderData.Availables = ss;
                        pacsOrderData.Inserts = ss;
                        pacsOrderData.Treatment = ((sr != null) ? new HisTreatmentGet().GetById(sr.TREATMENT_ID) : null);
                        IPacsProcessor processor2 = PacsFactory.GetProcessor(base.param);
                        flag = processor2.SendOrder(pacsOrderData, ref sqls, ref sqlParams);
                        if (flag)
                        {
                            processor2.UpdateStatus(new List<PacsOrderData> { pacsOrderData }, sqls, ref sqlParams);
                        }
                    }
                    else
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisServiceReq_KhongChoPhepGuiSangHeThongTichHop);
                        LogSystem.Warn("Y lenh khong cho phep gui sang pacs");
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                flag = false;
            }
            return flag;
        }

        private bool IsAllowToSend(long serviceReqId, ref HIS_SERVICE_REQ sr, ref List<HIS_SERE_SERV> ss)
        {
            try
            {
                //Lay du lieu de check
                sr = new HisServiceReqGet().GetById(serviceReqId);
                V_HIS_TREATMENT_FEE_1 treatment = sr != null ? new HisTreatmentGet().GetFeeView1ById(sr.TREATMENT_ID) : null;
                ss = sr != null ? new HisSereServGet().GetByServiceReqId(sr.ID) : null;
                List<long> sereServIds = sr != null ? ss.Select(o => o.ID).ToList() : null;

                List<HIS_SERE_SERV_BILL> bills = new HisSereServBillGet().GetNoCancelBySereServIds(sereServIds);
                List<HIS_SERE_SERV_DEPOSIT> deposits = new HisSereServDepositGet().GetNoCancelBySereServIds(sereServIds);
                List<long> sereServDepositIds = deposits != null ? deposits.Select(o => o.ID).ToList() : null;
                List<HIS_SESE_DEPO_REPAY> repays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(sereServDepositIds);
                List<HIS_SERE_SERV_DEBT> debt = new HisSereServDebtGet().GetNoCancelBySereServIds(sereServIds);

                List<long> integrateTypeIds = new List<long>(){
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PHCN,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KHAC
                };

                if (sr == null || !integrateTypeIds.Contains(sr.SERVICE_REQ_TYPE_ID))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("du lieu ko ton tai hoac ko phai loai la XN");
                }
                if (IsNotNullOrEmpty(ss) && treatment != null && !SendIntegratorCheck.IsAllowSend(treatment, sr, ss, bills, deposits, repays, debt))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongChoPhepGuiSangHeThongTichHop);
                    return false;
                }

                if (IntegratedSystemCFG.INTRUCTION_TIME_MUST_BE_LESS_THAN_SYSTEM_TIME_OPTION)
                {
                    long thoiGianHtai = Inventec.Common.DateTime.Get.Now() ?? 0;
                    if (sr.INTRUCTION_TIME > thoiGianHtai)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ThoiGianYLenhLonHonThoiGianHienTai);
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
