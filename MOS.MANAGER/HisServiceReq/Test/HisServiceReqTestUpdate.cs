using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEkip;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisBloodType;
using MOS.MANAGER.HisExpMestBlood;
using MOS.MANAGER.HisMachine;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPtttMethod;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisSereServPttt;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common.Update.Status;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReq.Update.Status;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace MOS.MANAGER.HisServiceReq.Test
{
    partial class HisServiceReqTestUpdate : BusinessBase
    {
        internal HisServiceReqTestUpdate()
            : base()
        {

        }

        internal HisServiceReqTestUpdate(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        private bool IsNotEnoughResult(List<HIS_SERE_SERV> sereServs, List<HIS_SERE_SERV_EXT> listSSExtHasResult)
        {
            if (HisServiceReqCFG.AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE && IsNotNullOrEmpty(sereServs))
            {
                List<long> executeIds = sereServs.Where(o => o.IS_NO_EXECUTE != Constant.IS_TRUE).Select(o => o.ID).ToList();
                if (IsNotNullOrEmpty(executeIds))
                {
                    List<long> hasResultIds = listSSExtHasResult != null ? listSSExtHasResult.Select(o => o.SERE_SERV_ID).ToList() : new List<long>();
                    return executeIds.Exists(id => !hasResultIds.Contains(id));
                }
            }
            return IsNotNullOrEmpty(sereServs) && sereServs.Count != listSSExtHasResult.Count;
        }

        private bool ProcessEkip(List<EkipResultTDO> EkipDatas, ref HIS_EKIP ekip)
        {
            bool result = true;
            try
            {
                HisEkipCreate ekipCreate = new HisEkipCreate(param);
                HisEkipUserCreate ekipUserCreate = new HisEkipUserCreate(param);
                List<HIS_EKIP_USER> ekipUsers = new List<HIS_EKIP_USER>();
                ekip = new HIS_EKIP();
                if (!ekipCreate.Create(ekip))
                {
                    throw new Exception("Tao HisEkip that bai: ");
                }
                foreach (EkipResultTDO tdo in EkipDatas)
                {
                    HIS_EKIP_USER user = new HIS_EKIP_USER();
                    user.EKIP_ID = ekip.ID;
                    user.EXECUTE_ROLE_ID = HisExecuteRoleCFG.DATA.Where(o => o.EXECUTE_ROLE_CODE == tdo.ExecuteRoleCode).First().ID;
                    user.LOGINNAME = tdo.Loginname;
                    user.USERNAME = tdo.Username;
                    ekipUsers.Add(user);
                }
                if (IsNotNullOrEmpty(ekipUsers) && !ekipUserCreate.CreateList(ekipUsers))
                {
                    throw new Exception("Tao EkipUser that bai: ");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Co loi xay ra: " + ex);
                return false;
            }
            return result;
        }

        /// <summary>
        /// Du lieu snapshot giao cho tien trinh nen canh bao Dieu phoi CLS.
        /// Chi giu gia tri nguyen thuy, KHONG giu tham chieu den entity ma luong chinh con dang xu ly
        /// (serviceReq/sereServs con bi cap nhat tiep sau khi thread da chay).
        /// </summary>
        private class ClsAlertThreadData
        {
            public long RequestRoomId { get; set; }
            public string TreatmentCode { get; set; }
            public string ServiceReqCode { get; set; }
            public string PatientName { get; set; }
            public string ServiceNames { get; set; }
            public List<ClsAlertTeinValue> Teins { get; set; }
        }

        /// <summary>
        /// Snapshot 1 chi so ket qua can doi chieu nguong canh bao.
        /// </summary>
        private class ClsAlertTeinValue
        {
            public long TestIndexId { get; set; }
            public string Value { get; set; }
        }

        /// <summary>
        /// Khoi tao tien trinh nen (thread rieng) kiem tra ket qua vuot nguong va tao ban tin
        /// canh bao Dieu phoi CLS. Tach thread de KHONG lam cham luong tra ket qua xet nghiem:
        /// cac phan ton thoi gian (nap HisTestIndexRangeCFG/HisRoomCFG, truy van chong trung TITLE,
        /// insert HIS_ALERT, day ban tin PubSub) deu chay o thread nay.
        /// </summary>
        private void InitThreadCheckAndCreateClsAlert(HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> sereServs,
            List<HIS_SERE_SERV_TEIN> listToCreate, List<HIS_SERE_SERV_TEIN> listToUpdate)
        {
            try
            {
                //Snapshot chay tren luong chinh (chi doc bo nho, khong truy van) roi moi giao cho thread
                ClsAlertThreadData threadData = this.BuildClsAlertThreadData(serviceReq, sereServs, listToCreate, listToUpdate);
                if (threadData == null)
                {
                    return;
                }

                Thread thread = new Thread(new ParameterizedThreadStart(this.CheckAndCreateClsAlert));
                thread.IsBackground = true;
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                //Tien trinh rieng - khong duoc anh huong den viec tra ket qua xet nghiem
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Loc nhanh tren luong chinh: chi tao snapshot khi y lenh thuoc dien can canh bao va
        /// co ket qua vua tao/cap nhat. Tra ve null = khong can chay tien trinh nen.
        /// </summary>
        private ClsAlertThreadData BuildClsAlertThreadData(HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> sereServs,
            List<HIS_SERE_SERV_TEIN> listToCreate, List<HIS_SERE_SERV_TEIN> listToUpdate)
        {
            try
            {
                if (serviceReq == null)
                {
                    return null;
                }
                //Chi ap dung cho Xet nghiem (2) / Giai phau benh ly (13)
                if (serviceReq.SERVICE_REQ_TYPE_ID != 2 && serviceReq.SERVICE_REQ_TYPE_ID != 13)
                {
                    return null;
                }

                //Gom cac ket qua vua tao/cap nhat
                List<HIS_SERE_SERV_TEIN> teins = new List<HIS_SERE_SERV_TEIN>();
                if (IsNotNullOrEmpty(listToCreate)) teins.AddRange(listToCreate);
                if (IsNotNullOrEmpty(listToUpdate)) teins.AddRange(listToUpdate);
                if (!IsNotNullOrEmpty(teins))
                {
                    return null;
                }

                //Chi giu chi so co TEST_INDEX_ID va co gia tri de doi chieu nguong
                List<ClsAlertTeinValue> teinValues = teins
                    .Where(o => o != null && o.TEST_INDEX_ID.HasValue && !string.IsNullOrWhiteSpace(o.VALUE))
                    .Select(o => new ClsAlertTeinValue { TestIndexId = o.TEST_INDEX_ID.Value, Value = o.VALUE })
                    .ToList();
                if (!IsNotNullOrEmpty(teinValues))
                {
                    return null;
                }

                //Ten dich vu cua y lenh (tu sereServs)
                string serviceNames = IsNotNullOrEmpty(sereServs)
                    ? string.Join(", ", sereServs.Where(o => o.IS_DELETE != Constant.IS_TRUE && !string.IsNullOrWhiteSpace(o.TDL_SERVICE_NAME))
                                                 .Select(o => o.TDL_SERVICE_NAME).Distinct())
                    : "";

                return new ClsAlertThreadData
                {
                    RequestRoomId = serviceReq.REQUEST_ROOM_ID,
                    TreatmentCode = serviceReq.TDL_TREATMENT_CODE,
                    ServiceReqCode = serviceReq.SERVICE_REQ_CODE,
                    PatientName = serviceReq.TDL_PATIENT_NAME,
                    ServiceNames = serviceNames,
                    Teins = teinValues
                };
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Tien trinh nen: tu snapshot ket qua vua tao/cap nhat, kiem tra co chi so vuot nguong khong;
        /// neu co thi tao ban tin canh bao Dieu phoi CLS (HIS_ALERT).
        /// Chay tren thread rieng nen dung CommonParam moi (khong dung chung param cua luong chinh
        /// de loi/thong bao o day khong lam sai ket qua tra ve cua api) va tu nuot moi loi (chi log).
        /// </summary>
        private void CheckAndCreateClsAlert(object data)
        {
            try
            {
                ClsAlertThreadData threadData = data as ClsAlertThreadData;
                if (threadData == null)
                {
                    return;
                }

                //Kiem tra vuot nguong (doi chieu HisTestIndexRangeCFG theo TEST_INDEX_ID)
                if (!this.HasOverThresholdTein(threadData.Teins))
                {
                    return;
                }

                ClsAlertCandidate candidate = new ClsAlertCandidate
                {
                    RequestRoomId = threadData.RequestRoomId,
                    TreatmentCode = threadData.TreatmentCode,
                    ServiceReqCode = threadData.ServiceReqCode,
                    PatientName = threadData.PatientName,
                    ServiceNames = threadData.ServiceNames
                };

                new MOS.MANAGER.HisServiceReq.HisServiceReqClsAlertProcessor(new CommonParam())
                    .CreateAlerts(new List<ClsAlertCandidate> { candidate });
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Kiem tra danh sach ket qua co chi so nao vuot nguong canh bao khong
        /// (VALUE &lt;= WARNING_MIN_VALUE hoac VALUE &gt;= WARNING_MAX_VALUE), doi chieu HIS_TEST_INDEX_RANGE theo TEST_INDEX_ID.
        /// </summary>
        private bool HasOverThresholdTein(List<ClsAlertTeinValue> teins)
        {
            try
            {
                if (!IsNotNullOrEmpty(teins) || HisTestIndexRangeCFG.DATA == null)
                {
                    return false;
                }
                foreach (ClsAlertTeinValue t in teins)
                {
                    if (t == null) continue;
                    double val;
                    if (!TryParseNumber(t.Value, out val)) continue;

                    List<HIS_TEST_INDEX_RANGE> ranges = HisTestIndexRangeCFG.DATA.Where(r => r.TEST_INDEX_ID == t.TestIndexId && (!string.IsNullOrWhiteSpace(r.WARNING_MIN_VALUE) || !string.IsNullOrWhiteSpace(r.WARNING_MAX_VALUE))).ToList();
                    foreach (HIS_TEST_INDEX_RANGE r in ranges)
                    {
                        double wmin, wmax;
                        bool hasMin = TryParseNumber(r.WARNING_MIN_VALUE, out wmin);
                        bool hasMax = TryParseNumber(r.WARNING_MAX_VALUE, out wmax);
                        if ((hasMin && val <= wmin) || (hasMax && val >= wmax))
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return false;
        }

        private static bool TryParseNumber(string s, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;
            return double.TryParse(s.Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Viec 59315: chi luong nhan ket qua qua api UpdateResult moi dien nguoi duyet xuong dich vu (khong ap dung Roche)
        /// </summary>
        private bool isFromUpdateResultApi = false;

        /// <summary>
        /// Cap nhat thong tin ket qua cua yeu cau xet nghiem
        /// </summary>
        /// <param name="data">Du lieu ket qua xet nghiem</param>
        /// <param name="isComparativeQuery">Tim kiem theo ma yeu cau: tuong doi hay tuyet doi</param>
        /// <param name="isFromUpdateResultApi">true: goi tu api HisTestServiceReq/UpdateResult</param>
        /// <returns></returns>
        internal bool UpdateResult(HisTestResultTDO data, bool useBarcode, bool isFromUpdateResultApi = false)
        {
            this.isFromUpdateResultApi = isFromUpdateResultApi;
            HisSereServTeinUpdate ssTeinUpdate = new HisSereServTeinUpdate(param);
            HisSereServTeinCreate ssTeinCreate = new HisSereServTeinCreate(param);
            HisSereServUpdate ssUpdate = new HisSereServUpdate(param);
            HisSereServPtttCreate ssPTTTCreate = new HisSereServPtttCreate(param);
            HisPatientUpdate hisPatientUpdate = new HisPatientUpdate(param);
            HisTreatmentUpdate hisTreatmentUpdate = new HisTreatmentUpdate(param);

            bool result = false;
            try
            {
                Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult BEGIN");
                Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu vào của api/HisTestServiceReq/UpdateResult");
                Inventec.Common.Logging.LogAction.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data));
                LogAction.Info(LogUtil.TraceData("useBarcode", useBarcode));
                bool valid = true;
                HIS_SERVICE_REQ serviceReq = null;
                List<HIS_SERE_SERV> lstSereServUpdateKip = null;
                List<HIS_PTTT_METHOD> lstPtttMethod = null;
                List<HIS_SERE_SERV_EXT> listSSExtHasResult = new List<HIS_SERE_SERV_EXT>();
                HisServiceReqCheck checker = new HisServiceReqCheck(param);
                HIS_EKIP ekip = null;
                valid = valid && IsNotNull(data);
                valid = valid && this.HasServiceReq(useBarcode, data, ref serviceReq);
                valid = valid && (serviceReq.IS_ANTIBIOTIC_RESISTANCE == Constant.IS_TRUE || IsNotNullOrEmpty(data.TestIndexDatas));
                valid = valid && checker.HasExecute(serviceReq);
                valid = valid && this.IsAllowCancelTreatment(data, serviceReq);
                valid = valid && this.VerifyEkipDatas(data.EkipDatas);
                valid = valid && this.VerifyPtttMethod(data.TestIndexDatas, ref lstPtttMethod);
                valid = valid && this.VerifyMachine(data, serviceReq);
                if (valid)
                {
                    Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult valid");
                    if (String.IsNullOrWhiteSpace(data.ExecuteLoginname))
                    {
                        data.ExecuteLoginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        data.ExecuteUsername = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    }
                    //Lay du lieu HisSereServ tuong ung voi ServiceReq o tren
                    List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                    if (!IsNotNullOrEmpty(sereServs))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        throw new Exception("Ko tim thay sereServs tuong ung voi SERVICE_REQ_ID: " + serviceReq.ID);
                    }
                    string machineName = "";
                    //Lay du lieu HisSereServTein can update
                    //Neu ton tai thong tin "vi khuan" thi la tra ket qua "vi sinh"
                    if (IsNotNullOrEmpty(data.TestIndexDatas) && (data.TestIndexDatas.Exists(t => !string.IsNullOrWhiteSpace(t.BacteriumCode)) || serviceReq.IS_ANTIBIOTIC_RESISTANCE == Constant.IS_TRUE))
                    {
                        serviceReq.IS_ANTIBIOTIC_RESISTANCE = Constant.IS_TRUE;
                        this.ProcessAntibioticResult(data, ssTeinUpdate, ssTeinCreate, ssUpdate, ssPTTTCreate, serviceReq, sereServs, lstPtttMethod, ref lstSereServUpdateKip, ref machineName, ref listSSExtHasResult);
                        Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult ProcessAntibioticResult");
                    }

                    //Neu ko ton tai thong tin "vi khuan" thi la xu ly nhu ket qua thuong
                    else if (IsNotNullOrEmpty(data.TestIndexDatas))
                    {
                        this.ProcessTestIndex(data, ssTeinUpdate, ssTeinCreate, ssUpdate, ssPTTTCreate, serviceReq, sereServs, lstPtttMethod, hisPatientUpdate, hisTreatmentUpdate, ref lstSereServUpdateKip, ref machineName, ref listSSExtHasResult);

                        //Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult ProcessTestIndex");
                    }
                    if (!IsNotNullOrEmpty(data.TestIndexDatas) && IsNotNullOrEmpty(sereServs))
                    {
                        List<long> sereServIds = sereServs.Select(o => o.ID).ToList();
                        List<HIS_SERE_SERV_EXT> lstSereServExt = new HisSereServExtGet().GetBySereServIds(sereServIds);
                        listSSExtHasResult = lstSereServExt != null ? lstSereServExt.Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE).ToList() : new List<HIS_SERE_SERV_EXT>();
                    }
                    if (IsNotNullOrEmpty(data.EkipDatas) && !this.ProcessEkip(data.EkipDatas, ref ekip))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEkip_ThemMoiThatBai);
                        throw new Exception("Xu ly tao ekip that bai");
                    }
                    Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult EkipDatas: " + IsNotNullOrEmpty(data.EkipDatas));
                    if (IsNotNullOrEmpty(lstSereServUpdateKip) && ekip != null)
                    {
                        Mapper.CreateMap<HIS_SERE_SERV, HIS_SERE_SERV>();
                        List<HIS_SERE_SERV> lstSsUpdate = new List<HIS_SERE_SERV>();
                        foreach (var item in lstSereServUpdateKip)
                        {
                            HIS_SERE_SERV SsUpdate = Mapper.Map<HIS_SERE_SERV>(item);
                            SsUpdate.EKIP_ID = ekip.ID;
                            lstSsUpdate.Add(SsUpdate);
                        }
                        if (!ssUpdate.UpdateList(lstSsUpdate, lstSereServUpdateKip, false))
                        {
                            throw new Exception("Cap nhat HIS_SERE_SERV that bai: ");
                        }
                    }

                    result = true;

                    if (serviceReq.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT && (!data.IsCancel.HasValue || !data.IsCancel.Value))
                    {
                        HIS_SERVICE_REQ serviceReqRaw = null;
                        serviceReq.ATTACHMENT_FILE_URL = data.AttachmentFileUrl;
                        serviceReq.IS_RESULTED = Constant.IS_TRUE;
                        if (data.SampleTime.HasValue)
                        {
                            serviceReq.SAMPLE_TIME = data.SampleTime;

                            if (HisServiceReqCFG.TEST_START_TIME_OPTION == HisServiceReqCFG.TestStartTimeOption.BY_SAMPLE_TIME)
                            {
                                serviceReq.START_TIME = data.SampleTime;
                            }
                        }

                        V_HIS_EXECUTE_ROOM room = HisExecuteRoomCFG.DATA.Where(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID).FirstOrDefault();
                        HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption? doNotFinish = null;
                        if (room != null)
                        {
                            doNotFinish = HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResult(room.BRANCH_ID);
                        }

                        List<HIS_SERE_SERV> sereServReceptions = IsNotNullOrEmpty(sereServs) ? sereServs.Where(o => (!o.IS_SPECIMEN.HasValue || o.IS_SPECIMEN != Constant.IS_TRUE) && (!o.IS_NO_EXECUTE.HasValue || o.IS_NO_EXECUTE != Constant.IS_TRUE)).ToList() : null;

                        //Tự động chuyển trạng thái về "Hoàn thành" (trường hợp này cả trả từng phần hay trả đủ kểt quả của các dịch vụ trong y lệnh đều tự động cập nhật hoành thành )
                        if (doNotFinish.HasValue && doNotFinish.Value == HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption.OPTION2)
                        {
                            if (data.FinishTime.HasValue)
                            {
                                serviceReq.FINISH_TIME = data.FinishTime;

                                if ((!serviceReq.START_TIME.HasValue && data.FinishTime < Inventec.Common.DateTime.Get.Now().Value)
                                    || serviceReq.START_TIME > data.FinishTime)
                                {
                                    serviceReq.START_TIME = data.FinishTime;
                                }
                            }
                            else
                            {
                                serviceReq.FINISH_TIME = Inventec.Common.DateTime.Get.Now();
                                if (!serviceReq.START_TIME.HasValue)
                                {
                                    serviceReq.START_TIME = serviceReq.FINISH_TIME;
                                }
                            }

                            //tra ket qua xet nghiem ko can verify treatment
                            if (!new HisServiceReqUpdateFinish().Finish(serviceReq, false, ref serviceReqRaw, data.ExecuteLoginname, data.ExecuteUsername))
                            {
                                LogSystem.Warn("Tu dong cap nhat trang thai His_service_req sang 'hoan thanh' that bai." + LogUtil.TraceData("hisServiceReq", serviceReq));
                            }
                            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult HisServiceReq Finish");
                        }
                        else if ((doNotFinish.HasValue && doNotFinish.Value == HisServiceReqCFG.DoNotFinishTestServiceReqWhenReceivingResultOption.OPTION1)
                            || (IsNotNullOrEmpty(sereServReceptions) && (Lis2CFG.LIS_INTEGRATION_TYPE == Lis2CFG.LisIntegrationType.LABCONN || LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LABCON))
                            || this.IsNotEnoughResult(sereServs, listSSExtHasResult))
                        {
                            //Ko ket thuc va dang o trang thai chua thuc hien thi chuyen sang trang thai "dang thuc hien"
                            if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                            {
                                if (!serviceReq.START_TIME.HasValue)
                                {
                                    serviceReq.START_TIME = Inventec.Common.DateTime.Get.Now();
                                }
                                serviceReq.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL;
                            }

                            //tra ket qua xet nghiem ko can verify treatment
                            if (!new HisServiceReqUpdate().Update(serviceReq, false))
                            {
                                LogSystem.Warn("Tu dong cap nhat trang thai His_service_req sang 'da co ket qua' that bai." + LogUtil.TraceData("hisServiceReq", serviceReq));
                            }
                            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult HisServiceReq Update");
                        }
                        else
                        {
                            if (data.FinishTime.HasValue)
                            {
                                serviceReq.FINISH_TIME = data.FinishTime;

                                if ((!serviceReq.START_TIME.HasValue && data.FinishTime < Inventec.Common.DateTime.Get.Now().Value)
                                    || serviceReq.START_TIME > data.FinishTime)
                                {
                                    serviceReq.START_TIME = data.FinishTime;
                                }
                            }
                            else
                            {
                                serviceReq.FINISH_TIME = Inventec.Common.DateTime.Get.Now();
                                if (!serviceReq.START_TIME.HasValue)
                                {
                                    serviceReq.START_TIME = serviceReq.FINISH_TIME;
                                }
                            }

                            //tra ket qua xet nghiem ko can verify treatment
                            if (!new HisServiceReqUpdateFinish().Finish(serviceReq, false, ref serviceReqRaw, data.ExecuteLoginname, data.ExecuteUsername))
                            {
                                LogSystem.Warn("Tu dong cap nhat trang thai His_service_req sang 'hoan thanh' that bai." + LogUtil.TraceData("hisServiceReq", serviceReq));
                            }
                            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult HisServiceReq Finish");
                        }
                    }
                    else if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT && (data.IsCancel.HasValue && data.IsCancel.Value))
                    {
                        if (!new HisServiceReqUpdateUnfinish().Run(serviceReq.ID))
                        {
                            LogSystem.Warn("Tu dong cap nhat trang thai His_service_req tu 'hoan thanh' sang 'dang thuc hien' that bai." + LogUtil.TraceData("serviceReq", serviceReq));
                        }
                        Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult HisServiceReq UnFinish");
                    }
                    else if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                    {
                        HIS_SERVICE_REQ serviceReqRaw = null;
                        if (!new HisServiceReqUpdateStart().Start(serviceReq, false, ref serviceReqRaw, data.ExecuteLoginname, data.ExecuteUsername, data.SampleTime))
                        {
                            LogSystem.Warn("Tu dong cap nhat trang thai His_service_req tu 'y/c' sang 'dang thuc hien' that bai." + LogUtil.TraceData("serviceReq", serviceReq));
                        }
                        Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult HisServiceReq start");
                    }

                    if (data.IsUpdateApprover || data.SampleLoginname != null || data.SampleUsername != null || data.ReceiveSampleTime.HasValue)
                    {
                        if (data.IsUpdateApprover)
                        {
                            serviceReq.RESULT_APPROVER_LOGINNAME = data.ApproverLoginname;
                            serviceReq.RESULT_APPROVER_USERNAME = data.ApproverUsername;
                        }

                        if (data.SampleLoginname != null || data.SampleUsername != null)
                        {
                            serviceReq.SAMPLER_LOGINNAME = data.SampleLoginname;
                            serviceReq.SAMPLER_USERNAME = data.SampleUsername;
                        }

                        if (data.ReceiveSampleTime.HasValue)
                        {
                            serviceReq.RECEIVE_SAMPLE_LOGINNAME = data.ReceiveSampleLoginname;
                            serviceReq.RECEIVE_SAMPLE_USERNAME = data.ReceiveSampleUsername;
                            serviceReq.RECEIVE_SAMPLE_TIME = data.ReceiveSampleTime;
                        }

                        string sql = "UPDATE HIS_SERVICE_REQ SET RESULT_APPROVER_LOGINNAME = :param1, RESULT_APPROVER_USERNAME = :param2, SAMPLER_LOGINNAME = :param3, SAMPLER_USERNAME = :param4, RECEIVE_SAMPLE_LOGINNAME = :param5, RECEIVE_SAMPLE_USERNAME = :param6, RECEIVE_SAMPLE_TIME = :param7  WHERE ID = :param8 ";
                        ///execute sql se thuc hien cuoi cung
                        if (!DAOWorker.SqlDAO.Execute(sql, serviceReq.RESULT_APPROVER_LOGINNAME, serviceReq.RESULT_APPROVER_USERNAME, serviceReq.SAMPLER_LOGINNAME, serviceReq.SAMPLER_USERNAME, serviceReq.RECEIVE_SAMPLE_LOGINNAME, serviceReq.RECEIVE_SAMPLE_USERNAME, serviceReq.RECEIVE_SAMPLE_TIME, serviceReq.ID))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("sqls Failed", sql));
                            throw new Exception("Cap nhat approver info cho HisServiceReq that bai");
                        }
                    }
                    Inventec.Common.Logging.LogAction.Info(LogUtil.TraceData("ProcessResult_Output", new
                    {
                        UpdateKipCount = lstSereServUpdateKip != null ? lstSereServUpdateKip.Count : 0,
                        HasResultExtCount = listSSExtHasResult != null ? listSSExtHasResult.Count : 0,
                        MachineNameRaw = machineName
                    }));
                    if (!string.IsNullOrWhiteSpace(machineName))
                    {
                        var distinctMachineNames = machineName.Split(new[] { ",", ";", "|" }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase);
                        machineName = string.Join("; ", distinctMachineNames);
                        string sql = "UPDATE HIS_SERVICE_REQ SET MACHINE_NAMES = :param1 WHERE ID = :param2";
                        ///execute sql se thuc hien cuoi cung
                        if (!DAOWorker.SqlDAO.Execute(sql, machineName, serviceReq.ID))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData("sqls Failed", sql));
                            throw new Exception("Cap nhat cac ten may xu ly dich vu tuong ung voi y lenh that bai");
                        }
                        new EventLogGenerator(EventLog.Enum.ChonMayXuLyChoDichVu, machineName)
                        .TreatmentCode(serviceReq.TDL_TREATMENT_CODE)
                        .ServiceReqCode(serviceReq.SERVICE_REQ_CODE).Run();
                    }
                    if (!string.IsNullOrEmpty(data.Note) || data.Note == null)
                    {
                        string sql = "UPDATE HIS_SERVICE_REQ SET NOTE = :param1 WHERE ID = :param2";
                        ///execute sql se thuc hien cuoi cung
                        if (!DAOWorker.SqlDAO.Execute(sql, data.Note, serviceReq.ID))
                        {
                            LogSystem.Warn("cap nhat NOTE trong His_service_req that bai." + LogUtil.TraceData("hisServiceReq", serviceReq));
                        }
                    }
                    Inventec.Common.Logging.LogAction.Info(LogUtil.TraceData("UpdateResult OUTPUT", new { Result = result, ServiceReqId = serviceReq.ID, StatusId = serviceReq.SERVICE_REQ_STT_ID, IsResulted = serviceReq.IS_RESULTED, MachineNames = machineName }));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult END");
            return result;
        }

        /// <summary>
        /// Y lenh con dich vu chua co ket qua hay khong (quyet dinh giu "dang xu ly" hay cho "hoan thanh").
        /// Cau hinh AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE bat: chi xet cac dich vu co thuc hien,
        /// dich vu "khong thuc hien" khong bao gio co ket qua nen khong tinh.
        /// Cau hinh tat (hoac y lenh khong con dich vu co thuc hien): giu nguyen dieu kien cu.
        /// </summary>
        private bool IsNotEnoughResult(List<HIS_SERE_SERV> sereServs, List<HIS_SERE_SERV_EXT> listSSExtHasResult)
        {
            if (HisServiceReqCFG.AUTO_FINISH_TEST_SERVICE_REQ_IGNORING_NO_EXECUTE && IsNotNullOrEmpty(sereServs))
            {
                List<long> executeIds = sereServs.Where(o => o.IS_NO_EXECUTE != Constant.IS_TRUE).Select(o => o.ID).ToList();
                if (IsNotNullOrEmpty(executeIds))
                {
                    List<long> hasResultIds = listSSExtHasResult != null ? listSSExtHasResult.Select(o => o.SERE_SERV_ID).ToList() : new List<long>();
                    return executeIds.Exists(id => !hasResultIds.Contains(id));
                }
            }
            return IsNotNullOrEmpty(sereServs) && sereServs.Count != listSSExtHasResult.Count;
        }

        private void ProcessTestIndex(HisTestResultTDO data, HisSereServTeinUpdate ssTeinUpdate, HisSereServTeinCreate ssTeinCreate, HisSereServUpdate ssUpdate, HisSereServPtttCreate ssPTTTCreate, HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> sereServs, List<HIS_PTTT_METHOD> lstPtttMethod, HisPatientUpdate hisPatientUpdate,
            HisTreatmentUpdate hisTreatmentUpdate, ref List<HIS_SERE_SERV> lstSereServUpdateKip, ref string machineName, ref List<HIS_SERE_SERV_EXT> listSSExtHasResult)
        {
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult ProcessTestIndex BEGIN");
            List<long> serviceIds = sereServs.Select(s => s.SERVICE_ID).ToList();
            List<long> sereServIds = sereServs.Select(o => o.ID).ToList();
            lstSereServUpdateKip = new List<HIS_SERE_SERV>();
            List<HisTestIndexResultTDO> lstTestIndexCodeData = data.TestIndexDatas.Where(o => !string.IsNullOrWhiteSpace(o.TestIndexCode)).ToList();
            List<string> testIndexCodes = IsNotNullOrEmpty(lstTestIndexCodeData) ? lstTestIndexCodeData.Select(o => o.TestIndexCode).ToList() : null;
            List<V_HIS_TEST_INDEX> hisTestIndexs = Config.HisTestIndexCFG.DATA_VIEW != null ? Config.HisTestIndexCFG.DATA_VIEW.Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE && serviceIds.Contains(o.TEST_SERVICE_TYPE_ID)).ToList() : null;

            List<V_HIS_SERE_SERV_TEIN> sereServTeins = this.GetHisSereServTein(sereServIds, testIndexCodes);

            List<HIS_SERE_SERV_PTTT> listSSPTTTCreate = new List<HIS_SERE_SERV_PTTT>();

            List<HIS_SERE_SERV_TEIN> listToUpdate = new List<HIS_SERE_SERV_TEIN>();
            List<HIS_SERE_SERV_TEIN> listToCreate = new List<HIS_SERE_SERV_TEIN>();
            Mapper.CreateMap<V_HIS_SERE_SERV_TEIN, HIS_SERE_SERV_TEIN>();

            HisSereServExtCreate ssExtCreate = new HisSereServExtCreate(param);
            HisSereServExtUpdate ssExtUpdate = new HisSereServExtUpdate(param);

            List<HIS_SERE_SERV_EXT> lstSereServExt = new HisSereServExtGet().GetBySereServIds(sereServIds);
            List<HIS_SERE_SERV_EXT> listExtUpdate = new List<HIS_SERE_SERV_EXT>();
            List<HIS_SERE_SERV_EXT> listExtCreate = new List<HIS_SERE_SERV_EXT>();
            List<HIS_SERE_SERV_EXT> listExtBefore = new List<HIS_SERE_SERV_EXT>();

            listSSExtHasResult = lstSereServExt != null ? lstSereServExt.Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE).ToList() : new List<HIS_SERE_SERV_EXT>();

            Dictionary<long, List<string>> dicExecuteName = new Dictionary<long, List<string>>();
            string firstExecuteLoginname = "";
            string firstExecuteUsername = "";

            var Groups = data.TestIndexDatas.GroupBy(g => g.ServiceCode).ToList();
            foreach (var group in Groups)
            {
                if (group.ToList().Where(o => !string.IsNullOrWhiteSpace(o.PtttMethodCode)).Select(o => o.PtttMethodCode).Distinct().ToList().Count() > 1)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceTest_MaPhuongPhapKhongHopLe);
                    throw new Exception("Ma phuong phap khong hop le");
                }
            }

            foreach (HisTestIndexResultTDO tdo in data.TestIndexDatas)
            {
                V_HIS_SERE_SERV_TEIN viewSSTein = sereServTeins != null ? sereServTeins.FirstOrDefault(o => o.TEST_INDEX_CODE == tdo.TestIndexCode) : null;
                if (viewSSTein != null)
                {
                    HIS_SERE_SERV ss = sereServs.FirstOrDefault(o => o.ID == viewSSTein.SERE_SERV_ID) ?? null;
                    if (ss != null && !lstSereServUpdateKip.Any(o => o.ID == ss.ID)) lstSereServUpdateKip.Add(ss);

                    if (!string.IsNullOrWhiteSpace(tdo.PtttMethodCode) && ss != null)
                    {
                        HIS_SERE_SERV_PTTT pttt = new HIS_SERE_SERV_PTTT();
                        pttt.SERE_SERV_ID = ss.ID;
                        pttt.PTTT_METHOD_ID = lstPtttMethod.Where(o => o.PTTT_METHOD_CODE == tdo.PtttMethodCode).FirstOrDefault().ID;
                        listSSPTTTCreate.Add(pttt);
                    }

                    HIS_SERE_SERV_TEIN ssTein = Mapper.Map<HIS_SERE_SERV_TEIN>(viewSSTein);
                    ssTein.VALUE = tdo.Value;
                    ssTein.RESULT_CODE = tdo.ResultCode;
                    ssTein.DESCRIPTION = tdo.Description;
                    ssTein.NOTE = tdo.Note;
                    ssTein.LEAVEN = tdo.Leaven;
                    ssTein.OLD_VALUE = tdo.OldValue;
                    ssTein.RESULT_DESCRIPTION = tdo.ResultDescription;

                    if (tdo.MachineId.HasValue)
                    {
                        ssTein.MACHINE_ID = tdo.MachineId;
                    }
                    else if (!String.IsNullOrEmpty(tdo.MayXetNghiemID))
                    {
                        HIS_MACHINE machine = HisMachineCFG.DATA != null ? HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == tdo.MayXetNghiemID) : null;
                        if (machine != null)
                        {
                            ssTein.MACHINE_ID = machine.ID;
                        }
                        else
                        {
                            LogSystem.Warn("Ma may xet nghiem khong chinh xac: " + tdo.MayXetNghiemID);
                        }
                    }

                    if (!String.IsNullOrWhiteSpace(tdo.ExecuteLoginname))
                    {
                        if (!dicExecuteName.ContainsKey(viewSSTein.SERE_SERV_ID))
                        {
                            dicExecuteName[viewSSTein.SERE_SERV_ID] = new List<string>();
                        }

                        dicExecuteName[viewSSTein.SERE_SERV_ID].Add(string.Format("{0}|{1}", tdo.ExecuteLoginname, tdo.ExecuteUsername));

                        if (String.IsNullOrWhiteSpace(firstExecuteLoginname))
                        {
                            firstExecuteLoginname = tdo.ExecuteLoginname;
                            firstExecuteUsername = tdo.ExecuteUsername;
                        }
                    }

                    listToUpdate.Add(ssTein);
                }
                else
                {
                    V_HIS_TEST_INDEX tIndex = hisTestIndexs != null ? hisTestIndexs.FirstOrDefault(o => o.TEST_INDEX_CODE == tdo.TestIndexCode) : null;
                    if (tIndex != null)
                    {
                        HIS_SERE_SERV_TEIN ssTein = new HIS_SERE_SERV_TEIN();
                        HIS_SERE_SERV ss = sereServs.FirstOrDefault(o => o.SERVICE_ID == tIndex.TEST_SERVICE_TYPE_ID);
                        if (ss != null && !lstSereServUpdateKip.Any(o => o.ID == ss.ID)) lstSereServUpdateKip.Add(ss);

                        if (!string.IsNullOrWhiteSpace(tdo.PtttMethodCode) && ss != null)
                        {
                            HIS_SERE_SERV_PTTT pttt = new HIS_SERE_SERV_PTTT();
                            pttt.SERE_SERV_ID = ss.ID;
                            pttt.PTTT_METHOD_ID = lstPtttMethod.Where(o => o.PTTT_METHOD_CODE == tdo.PtttMethodCode).FirstOrDefault().ID;
                            listSSPTTTCreate.Add(pttt);
                        }
                        ssTein.TEST_INDEX_ID = tIndex.ID;
                        ssTein.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                        ssTein.TDL_SERVICE_REQ_ID = serviceReq.ID;
                        ssTein.SERE_SERV_ID = ss.ID;
                        ssTein.VALUE = tdo.Value;
                        ssTein.RESULT_CODE = tdo.ResultCode;
                        ssTein.DESCRIPTION = tdo.Description;
                        ssTein.NOTE = tdo.Note;
                        ssTein.LEAVEN = tdo.Leaven;
                        ssTein.OLD_VALUE = tdo.OldValue;
                        ssTein.RESULT_DESCRIPTION = tdo.ResultDescription;

                        if (tdo.MachineId.HasValue)
                        {
                            ssTein.MACHINE_ID = tdo.MachineId;
                        }
                        else if (!String.IsNullOrEmpty(tdo.MayXetNghiemID))
                        {
                            HIS_MACHINE machine = HisMachineCFG.DATA != null ? HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == tdo.MayXetNghiemID) : null;
                            if (machine != null)
                            {
                                ssTein.MACHINE_ID = machine.ID;
                            }
                            else
                            {
                                LogSystem.Warn("Ma may xet nghiem khong chinh xac: " + tdo.MayXetNghiemID);
                            }
                        }

                        if (!String.IsNullOrWhiteSpace(tdo.ExecuteLoginname))
                        {
                            if (!dicExecuteName.ContainsKey(ssTein.SERE_SERV_ID))
                            {
                                dicExecuteName[ssTein.SERE_SERV_ID] = new List<string>();
                            }

                            dicExecuteName[ssTein.SERE_SERV_ID].Add(string.Format("{0}|{1}", tdo.ExecuteLoginname, tdo.ExecuteUsername));

                            if (String.IsNullOrWhiteSpace(firstExecuteLoginname))
                            {
                                firstExecuteLoginname = tdo.ExecuteLoginname;
                                firstExecuteUsername = tdo.ExecuteUsername;
                            }
                        }
                        listToCreate.Add(ssTein);
                    }
                }
            }

            if (dicExecuteName.Count > 0)
            {
                foreach (var item in dicExecuteName)
                {
                    string executeLoginname = "";
                    string executeUsername = "";
                    if (ProcessExecuteName(item.Value, ref executeLoginname, ref executeUsername))
                    {
                        HIS_SERE_SERV_EXT ext = lstSereServExt != null ? lstSereServExt.FirstOrDefault(o => o.SERE_SERV_ID == item.Key) : null;
                        if (ext != null)
                        {
                            Mapper.CreateMap<HIS_SERE_SERV_EXT, HIS_SERE_SERV_EXT>();
                            HIS_SERE_SERV_EXT before = Mapper.Map<HIS_SERE_SERV_EXT>(ext);
                            ext.CONCLUDE = data.Conclude;
                            ext.DESCRIPTION = data.Description;
                            if (ext.SUBCLINICAL_RESULT_LOGINNAME != executeLoginname)
                            {
                                ext.SUBCLINICAL_RESULT_LOGINNAME = executeLoginname;
                                ext.SUBCLINICAL_RESULT_USERNAME = executeUsername;
                            }

                            ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                            listExtUpdate.Add(ext);
                            listExtBefore.Add(before);

                        }
                        else if (ext == null)
                        {
                            HIS_SERE_SERV ss = sereServs.FirstOrDefault(o => o.ID == item.Key) ?? null;
                            if (IsNotNull(ss))
                            {
                                ext = new HIS_SERE_SERV_EXT();
                                ext.SUBCLINICAL_RESULT_LOGINNAME = executeLoginname;
                                ext.SUBCLINICAL_RESULT_USERNAME = executeUsername;
                                ext.SERE_SERV_ID = ss.ID;
                                ext.TDL_SERVICE_REQ_ID = ss.SERVICE_REQ_ID;
                                ext.TDL_TREATMENT_ID = ss.TDL_TREATMENT_ID;
                                ext.CONCLUDE = data.Conclude;
                                ext.DESCRIPTION = data.Description;
                                ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                                listExtCreate.Add(ext);
                            }
                        }
                    }
                }

                serviceReq.EXECUTE_LOGINNAME = firstExecuteLoginname;
                serviceReq.EXECUTE_USERNAME = firstExecuteUsername;
            }
            else if (IsNotNullOrEmpty(sereServs))
            {
                if (IsNotNullOrEmpty(listToCreate))
                {
                    foreach (var item in listToCreate)
                    {
                        HIS_SERE_SERV_EXT ext = lstSereServExt != null ? lstSereServExt.FirstOrDefault(o => o.SERE_SERV_ID == item.SERE_SERV_ID) : null;
                        if (ext != null && !listExtUpdate.Any(o => o.ID == ext.ID))
                        {
                            Mapper.CreateMap<HIS_SERE_SERV_EXT, HIS_SERE_SERV_EXT>();
                            HIS_SERE_SERV_EXT before = Mapper.Map<HIS_SERE_SERV_EXT>(ext);
                            ext.CONCLUDE = data.Conclude;
                            ext.DESCRIPTION = data.Description;
                            ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                            listExtUpdate.Add(ext);
                            listExtBefore.Add(before);
                        }
                        else if (ext == null && !listExtCreate.Any(o => o.SERE_SERV_ID == item.SERE_SERV_ID))
                        {
                            ext = new HIS_SERE_SERV_EXT();
                            ext.SERE_SERV_ID = item.SERE_SERV_ID;
                            ext.TDL_SERVICE_REQ_ID = item.TDL_SERVICE_REQ_ID;
                            ext.TDL_TREATMENT_ID = item.TDL_TREATMENT_ID;
                            ext.CONCLUDE = data.Conclude;
                            ext.DESCRIPTION = data.Description;

                            ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                            listExtCreate.Add(ext);
                        }
                    }
                }
                if (IsNotNullOrEmpty(listToUpdate))
                {
                    foreach (var item in listToUpdate)
                    {
                        HIS_SERE_SERV_EXT ext = lstSereServExt != null ? lstSereServExt.FirstOrDefault(o => o.SERE_SERV_ID == item.SERE_SERV_ID) : null;
                        if (ext != null && !listExtUpdate.Any(o => o.ID == ext.ID))
                        {
                            Mapper.CreateMap<HIS_SERE_SERV_EXT, HIS_SERE_SERV_EXT>();
                            HIS_SERE_SERV_EXT before = Mapper.Map<HIS_SERE_SERV_EXT>(ext);
                            ext.CONCLUDE = data.Conclude;
                            ext.DESCRIPTION = data.Description;
                            ext.HAS_RESULT_EXT = Constant.IS_TRUE;

                            listExtUpdate.Add(ext);
                            listExtBefore.Add(before);
                        }
                        else if (ext == null && IsNotNull(item) && !listExtCreate.Any(o => o.SERE_SERV_ID == item.SERE_SERV_ID))
                        {
                            ext = new HIS_SERE_SERV_EXT();
                            ext.SERE_SERV_ID = item.SERE_SERV_ID;
                            ext.TDL_SERVICE_REQ_ID = item.TDL_SERVICE_REQ_ID;
                            ext.TDL_TREATMENT_ID = item.TDL_TREATMENT_ID;
                            ext.CONCLUDE = data.Conclude;
                            ext.DESCRIPTION = data.Description;

                            ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                            listExtCreate.Add(ext);
                        }
                    }
                }
                //foreach (var item in sereServs)
                //{
                //    HIS_SERE_SERV_EXT ext = lstSereServExt != null ? lstSereServExt.FirstOrDefault(o => o.SERE_SERV_ID == item.ID) : null;

                //    if (ext != null)
                //    {
                //        Mapper.CreateMap<HIS_SERE_SERV_EXT, HIS_SERE_SERV_EXT>();
                //        HIS_SERE_SERV_EXT before = Mapper.Map<HIS_SERE_SERV_EXT>(ext);
                //        ext.CONCLUDE = data.Conclude;
                //        ext.DESCRIPTION = data.Description;
                //        ext.HAS_RESULT_EXT = Constant.IS_TRUE;

                //        listExtUpdate.Add(ext);
                //        listExtBefore.Add(before);
                //    }
                //    else if (ext == null)
                //    {
                //        if (IsNotNull(item))
                //        {
                //            ext = new HIS_SERE_SERV_EXT();
                //            ext.SERE_SERV_ID = item.ID;
                //            ext.TDL_SERVICE_REQ_ID = item.SERVICE_REQ_ID;
                //            ext.TDL_TREATMENT_ID = item.TDL_TREATMENT_ID;
                //            ext.CONCLUDE = data.Conclude;
                //            ext.DESCRIPTION = data.Description;

                //            ext.HAS_RESULT_EXT = Constant.IS_TRUE;

                //            listExtCreate.Add(ext);
                //        }
                //    }
                //}
            }

            //Viec 59315: dien nguoi duyet ket qua cap phieu xuong cac dich vu chua co nguoi tra ket qua theo dong
            List<long> resultSereServIds = listToUpdate.Select(o => o.SERE_SERV_ID).Union(listToCreate.Select(o => o.SERE_SERV_ID)).ToList();
            this.FillSubclinicalResultByApprover(data, serviceReq, sereServs, resultSereServIds, dicExecuteName.Keys.ToList(), lstSereServExt, listExtUpdate, listExtBefore, listExtCreate);

            if (IsNotNullOrEmpty(listExtUpdate) && !ssExtUpdate.UpdateList(listExtUpdate, listExtBefore))
            {
                throw new Exception("Cap nhat SereServExt that bai: ");
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate listExtUpdate: " + IsNotNullOrEmpty(listExtUpdate));

            if (IsNotNullOrEmpty(listExtCreate) && !ssExtCreate.CreateList(listExtCreate))
            {
                throw new Exception("Them moi SereServExt that bai: ");
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate listExtCreate: " + IsNotNullOrEmpty(listExtCreate));

            if (IsNotNullOrEmpty(listToUpdate) && !ssTeinUpdate.UpdateList(listToUpdate, serviceReq.TDL_PATIENT_DOB, serviceReq.TDL_PATIENT_GENDER_ID.Value))
            {
                throw new Exception("Cap nhat SereServTein that bai: ");
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate listToUpdate: " + IsNotNullOrEmpty(listToUpdate));

            if (IsNotNullOrEmpty(listToCreate) && !ssTeinCreate.CreateList(listToCreate, serviceReq.TDL_PATIENT_DOB, serviceReq.TDL_PATIENT_GENDER_ID.Value))
            {
                throw new Exception("Them moi SereServTein that bai: ");
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate listToCreate: " + IsNotNullOrEmpty(listToCreate));

            if (IsNotNullOrEmpty(listSSPTTTCreate) && !ssPTTTCreate.CreateList(listSSPTTTCreate))
            {
                throw new Exception("Them moi SereServPttt that bai: ");
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate listSSPTTTCreate: " + IsNotNullOrEmpty(listSSPTTTCreate));
            if (HisServiceReqCFG.ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING)
            {
                //Neu co tao/cap nhat SereServTein: kiem tra ket qua vuot nguong va tao canh bao Dieu phoi CLS
                //Chay o thread rieng de khong lam cham luong tra ket qua
                this.InitThreadCheckAndCreateClsAlert(serviceReq, sereServs, listToCreate, listToUpdate);
            }
            List<HIS_SERE_SERV_TEIN> sereSereTeinAfters = new List<HIS_SERE_SERV_TEIN>();

            if (IsNotNullOrEmpty(listToUpdate))
            {
                sereSereTeinAfters.AddRange(listToUpdate);
            }
            if (IsNotNullOrEmpty(listToCreate))
            {
                sereSereTeinAfters.AddRange(listToCreate);
            }

            //xu ly thong tin mau vao ho so Tài liệu 2281: 31003 - Bổ sung cập nhật thông tin nhóm máu và RH vào hồ sơ
            if (IsNotNullOrEmpty(sereSereTeinAfters) && IsNotNullOrEmpty(hisTestIndexs) && !this.ProcessUpdateBloodPatient(hisPatientUpdate, hisTreatmentUpdate, sereSereTeinAfters, hisTestIndexs))
            {
                Inventec.Common.Logging.LogTime.Info("ProcessUpdateBloodPatient update false");
            }

            //Tien trinh rieng: tu dong map ket qua xet nghiem hoa hop mau vao HIS_EXP_MEST_BLOOD.
            //Khong duoc anh huong den viec cap nhat ket qua (tu nuot loi ben trong).
            this.ProcessUpdateExpMestBloodHarmony(sereServs, sereSereTeinAfters, hisTestIndexs);
            if (IsNotNullOrEmpty(sereServTeins) && IsNotNullOrEmpty(sereSereTeinAfters))
            {
                List<V_HIS_SERE_SERV_TEIN> ssTeins = sereServTeins.Where(o => !sereSereTeinAfters.Select(p => p.ID).Contains(o.ID)).ToList();
                foreach (var item in ssTeins)
                {
                    HIS_SERE_SERV_TEIN Tein = new HIS_SERE_SERV_TEIN();
                    Tein.ID = item.ID;
                    Tein.MACHINE_ID = item.MACHINE_ID;
                    sereSereTeinAfters.Add(Tein);
                }
            }
            if (IsNotNullOrEmpty(sereSereTeinAfters))
            {
                sereSereTeinAfters = sereSereTeinAfters.OrderBy(o => o.SERE_SERV_ID).ToList();
                List<string> machineNameAfters = new List<string>();
                List<long> machineIdAfters = sereSereTeinAfters.Select(o => o.MACHINE_ID ?? 0).Distinct().ToList();
                if (IsNotNullOrEmpty(machineIdAfters))
                {
                    List<HIS_MACHINE> machineAlls = new HisMachineGet().GetByIds(machineIdAfters);
                    string machineNameUpdate = "";
                    if (IsNotNullOrEmpty(machineAlls))
                    {
                        long sereSereIdBefore = 0;
                        foreach (var item in sereSereTeinAfters)
                        {
                            if (sereSereIdBefore != item.SERE_SERV_ID)
                            {
                                HIS_MACHINE machine = machineAlls.FirstOrDefault(o => o.ID == item.MACHINE_ID);
                                if (machine != null)
                                {
                                    machineNameAfters.Add(machine.MACHINE_NAME);
                                    sereSereIdBefore = item.SERE_SERV_ID;
                                }
                            }
                        }
                        if (IsNotNullOrEmpty(machineNameAfters))
                        {
                            machineNameUpdate = string.Join(",", machineNameAfters);
                            if (machineNameUpdate != serviceReq.MACHINE_NAMES)
                            {
                                machineName = machineNameUpdate;
                            }
                        }
                    }
                }
            }
            if (IsNotNullOrEmpty(listExtUpdate))
            {
                List<long> ssId = listSSExtHasResult.Select(s => s.SERE_SERV_ID).ToList();
                listSSExtHasResult.AddRange(listExtUpdate.Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE && !ssId.Contains(o.SERE_SERV_ID)));
            }
            if (IsNotNullOrEmpty(listExtCreate))
            {
                listSSExtHasResult.AddRange(listExtCreate);
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqTestUpdate UpdateResult ProcessTestIndex END");
        }

        private void ProcessAntibioticResult(HisTestResultTDO data, HisSereServTeinUpdate ssTeinUpdate, HisSereServTeinCreate ssTeinCreate, HisSereServUpdate ssUpdate, HisSereServPtttCreate ssPTTTCreate, HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> sereServs, List<HIS_PTTT_METHOD> lstPtttMethod, ref List<HIS_SERE_SERV> lstSereServUpdateKip, ref string machineName, ref List<HIS_SERE_SERV_EXT> listSSExtHasResult)
        {
            HisSereServExtCreate ssExtCreate = new HisSereServExtCreate(param);
            HisSereServExtUpdate ssExtUpdate = new HisSereServExtUpdate(param);
            lstSereServUpdateKip = new List<HIS_SERE_SERV>();
            List<long> sereServIds = sereServs.Select(o => o.ID).ToList();
            List<V_HIS_SERE_SERV_TEIN> sereServTeins = this.GetHisSereServTein(sereServIds, null);

            List<HIS_SERE_SERV_TEIN> listToUpdate = new List<HIS_SERE_SERV_TEIN>();
            List<HIS_SERE_SERV_TEIN> listToCreate = new List<HIS_SERE_SERV_TEIN>();

            List<HIS_SERE_SERV_PTTT> listSSPTTTCreate = new List<HIS_SERE_SERV_PTTT>();

            List<HIS_SERE_SERV_EXT> lstSereServExt = new HisSereServExtGet().GetBySereServIds(sereServIds);
            List<HIS_SERE_SERV_EXT> listExtUpdate = new List<HIS_SERE_SERV_EXT>();
            List<HIS_SERE_SERV_EXT> listExtCreate = new List<HIS_SERE_SERV_EXT>();
            List<HIS_SERE_SERV_EXT> listExtBefore = new List<HIS_SERE_SERV_EXT>();

            listSSExtHasResult = lstSereServExt != null ? lstSereServExt.Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE).ToList() : new List<HIS_SERE_SERV_EXT>();

            //Xu ly de tu ma chi so, suy ra ma dich vu. Vi co 2 truong hop tra ve du lieu:
            //- Tich hop voi Roche --> tra ve ma chi so
            //- Tra ket qua vi sinh tren HisPro --> truyen vao ma dich vu

            //Tao d/s luu cac chi so duoc su dung de tranh truy van den danh muc nhieu lan (HisTestIndexCFG.DATA_VIEW)
            List<V_HIS_TEST_INDEX> indexes = new List<V_HIS_TEST_INDEX>();

            foreach (HisTestIndexResultTDO tdo in data.TestIndexDatas)
            {
                if (!IsNotNullOrEmpty(tdo.ServiceCode) && IsNotNullOrEmpty(tdo.TestIndexCode))
                {
                    V_HIS_TEST_INDEX testIndex = indexes.Where(o => o.TEST_INDEX_CODE == tdo.TestIndexCode).FirstOrDefault();
                    if (testIndex == null)
                    {
                        testIndex = HisTestIndexCFG.DATA_VIEW.Where(o => o.TEST_INDEX_CODE == tdo.TestIndexCode).FirstOrDefault();
                        if (testIndex != null)
                        {
                            indexes.Add(testIndex);
                        }
                    }

                    if (testIndex != null)
                    {
                        tdo.ServiceCode = testIndex.SERVICE_CODE;
                    }
                }
            }

            var Groups = data.TestIndexDatas.GroupBy(g => g.ServiceCode).ToList();
            foreach (var group in Groups)
            {
                if (String.IsNullOrWhiteSpace(group.Key))
                {
                    LogSystem.Warn("Tra ket qua Khang Sinh Do. Khong co thong tin ServiceCode: \n" + LogUtil.TraceData("Data", group.ToList()));
                    continue;
                }
                if (group.ToList().Where(o => !string.IsNullOrWhiteSpace(o.PtttMethodCode)).Select(o => o.PtttMethodCode).ToList().Distinct().Count() > 1)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceTest_MaPhuongPhapKhongHopLe);
                    throw new Exception("Ma phuong phap khong hop le");
                }
                HIS_SERE_SERV ss = sereServs.FirstOrDefault(o => o.TDL_SERVICE_CODE == group.Key);
                lstSereServUpdateKip.Add(ss);

                if (ss == null)
                {
                    LogSystem.Warn("Tra ket qua Khang Sinh Do. Khong lay duoc SereServ theo ServiceCode: \n" + LogUtil.TraceData("Data", group.ToList()));
                    continue;
                }

                HIS_SERE_SERV_EXT ext = lstSereServExt != null ? lstSereServExt.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID) : null;
                if (ext != null)
                {
                    Mapper.CreateMap<HIS_SERE_SERV_EXT, HIS_SERE_SERV_EXT>();
                    HIS_SERE_SERV_EXT before = Mapper.Map<HIS_SERE_SERV_EXT>(ext);
                    ext.CONCLUDE = group.FirstOrDefault().MicrobiologicalResult;
                    ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                    listExtUpdate.Add(ext);
                    listExtBefore.Add(before);
                }
                else if (ext == null)
                {
                    ext = new HIS_SERE_SERV_EXT();
                    ext.CONCLUDE = group.FirstOrDefault().MicrobiologicalResult;
                    ext.SERE_SERV_ID = ss.ID;
                    ext.TDL_SERVICE_REQ_ID = ss.SERVICE_REQ_ID;
                    ext.TDL_TREATMENT_ID = ss.TDL_TREATMENT_ID;
                    ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                    listExtCreate.Add(ext);
                }

                foreach (HisTestIndexResultTDO tdo in group.ToList())
                {
                    if (tdo.MicrobiologicalResult == MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.LisMicrobiologicResult__DuongTinh, "") && (String.IsNullOrWhiteSpace(tdo.BacteriumCode) || String.IsNullOrWhiteSpace(tdo.AntibioticCode)))
                    {
                        LogSystem.Warn("Tra ket qua Khang Sinh Do. Chi so khong co ma vi khuan va ma khang sinh: \n" + LogUtil.TraceData("TDO", tdo));
                        continue;
                    }

                    V_HIS_SERE_SERV_TEIN viewSSTein = sereServTeins != null ? sereServTeins.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID && (string.IsNullOrWhiteSpace(tdo.TestIndexCode) || tdo.TestIndexCode == o.TEST_INDEX_CODE) && o.BACTERIUM_CODE == tdo.BacteriumCode && o.ANTIBIOTIC_RESISTANCE_CODE == tdo.AntibioticCode) : null;

                    if (!string.IsNullOrWhiteSpace(tdo.PtttMethodCode) && ss != null)
                    {
                        HIS_SERE_SERV_PTTT pttt = new HIS_SERE_SERV_PTTT();
                        pttt.SERE_SERV_ID = ss.ID;
                        pttt.PTTT_METHOD_ID = lstPtttMethod.Where(o => o.PTTT_METHOD_CODE == tdo.PtttMethodCode).FirstOrDefault().ID;
                        listSSPTTTCreate.Add(pttt);
                    }

                    if (viewSSTein != null)
                    {
                        Mapper.CreateMap<V_HIS_SERE_SERV_TEIN, HIS_SERE_SERV_TEIN>();
                        HIS_SERE_SERV_TEIN ssTein = Mapper.Map<HIS_SERE_SERV_TEIN>(viewSSTein);
                        ssTein.BACTERIUM_AMOUNT = tdo.BacteriumAmount;
                        ssTein.BACTERIUM_DENSITY = tdo.BacteriumDensity;
                        ssTein.BACTERIUM_NAME = tdo.BacteriumName;
                        ssTein.BACTERIUM_CODE = tdo.BacteriumCode;
                        ssTein.ANTIBIOTIC_RESISTANCE_NAME = tdo.AntibioticName;
                        ssTein.BACTERIUM_NOTE = tdo.BacteriumNote;
                        ssTein.NOTE = tdo.Note;
                        ssTein.VALUE = tdo.Mic;
                        ssTein.SRI_CODE = tdo.SriCode;

                        if (tdo.MachineId.HasValue)
                        {
                            ssTein.MACHINE_ID = tdo.MachineId;
                        }
                        else if (!String.IsNullOrEmpty(tdo.MayXetNghiemID))
                        {
                            HIS_MACHINE machine = HisMachineCFG.DATA != null ? HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == tdo.MayXetNghiemID) : null;
                            if (machine != null)
                            {
                                ssTein.MACHINE_ID = machine.ID;
                            }
                            else
                            {
                                LogSystem.Warn("Ma may xet nghiem khong chinh xac: " + tdo.MayXetNghiemID);
                            }
                        }
                        listToUpdate.Add(ssTein);
                    }
                    else
                    {
                        HIS_SERE_SERV_TEIN ssTein = new HIS_SERE_SERV_TEIN();
                        ssTein.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                        ssTein.TDL_SERVICE_REQ_ID = serviceReq.ID;
                        ssTein.SERE_SERV_ID = ss.ID;
                        ssTein.BACTERIUM_CODE = tdo.BacteriumCode;
                        ssTein.BACTERIUM_NAME = tdo.BacteriumName;
                        ssTein.BACTERIUM_AMOUNT = tdo.BacteriumAmount;
                        ssTein.BACTERIUM_DENSITY = tdo.BacteriumDensity;
                        ssTein.ANTIBIOTIC_RESISTANCE_CODE = tdo.AntibioticCode;
                        ssTein.ANTIBIOTIC_RESISTANCE_NAME = tdo.AntibioticName;
                        ssTein.BACTERIUM_NOTE = tdo.BacteriumNote;
                        ssTein.NOTE = tdo.Note;
                        ssTein.VALUE = tdo.Mic;
                        ssTein.SRI_CODE = tdo.SriCode;

                        if (tdo.MachineId.HasValue)
                        {
                            ssTein.MACHINE_ID = tdo.MachineId;
                        }
                        else if (!String.IsNullOrEmpty(tdo.MayXetNghiemID))
                        {
                            HIS_MACHINE machine = HisMachineCFG.DATA != null ? HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == tdo.MayXetNghiemID) : null;
                            if (machine != null)
                            {
                                ssTein.MACHINE_ID = machine.ID;
                            }
                            else
                            {
                                LogSystem.Warn("Ma may xet nghiem khong chinh xac: " + tdo.MayXetNghiemID);
                            }
                        }
                        listToCreate.Add(ssTein);
                    }
                }
            }

            //Viec 59315: dich vu co ket qua vi sinh = dich vu da co SereServExt trong listExtUpdate/listExtCreate.
            //Luong vi sinh khong luu nguoi theo dong, nhung LIS co gui ExecuteLoginname o chi so nao thi dich vu do giu nguyen
            List<long> microResultSereServIds = listExtUpdate.Select(o => o.SERE_SERV_ID).Union(listExtCreate.Select(o => o.SERE_SERV_ID)).ToList();
            List<string> rowExecuteServiceCodes = data.TestIndexDatas.Where(o => !String.IsNullOrWhiteSpace(o.ExecuteLoginname) && !String.IsNullOrWhiteSpace(o.ServiceCode)).Select(o => o.ServiceCode).Distinct().ToList();
            List<long> microRowExecuteSereServIds = sereServs.Where(o => rowExecuteServiceCodes.Contains(o.TDL_SERVICE_CODE)).Select(o => o.ID).ToList();
            this.FillSubclinicalResultByApprover(data, serviceReq, sereServs, microResultSereServIds, microRowExecuteSereServIds, lstSereServExt, listExtUpdate, listExtBefore, listExtCreate);

            if (IsNotNullOrEmpty(listExtUpdate) && !ssExtUpdate.UpdateList(listExtUpdate, listExtBefore))
            {
                throw new Exception("Cap nhat SereServExt that bai: ");
            }

            if (IsNotNullOrEmpty(listExtCreate) && !ssExtCreate.CreateList(listExtCreate))
            {
                throw new Exception("Them moi SereServExt that bai: ");
            }

            if (IsNotNullOrEmpty(listToUpdate) && !ssTeinUpdate.UpdateList(listToUpdate, serviceReq.TDL_PATIENT_DOB, serviceReq.TDL_PATIENT_GENDER_ID.Value))
            {
                throw new Exception("Cap nhat SereServTein that bai: ");
            }

            if (IsNotNullOrEmpty(listToCreate) && !ssTeinCreate.CreateList(listToCreate, serviceReq.TDL_PATIENT_DOB, serviceReq.TDL_PATIENT_GENDER_ID.Value))
            {
                throw new Exception("Them moi SereServTein that bai: ");
            }

            if (IsNotNullOrEmpty(listSSPTTTCreate) && !ssPTTTCreate.CreateList(listSSPTTTCreate))
            {
                throw new Exception("Them moi SereServPttt that bai: ");
            }
            if (HisServiceReqCFG.ALLOW_NOTIFY_WHEN_TEST_VALUE_WARNING)
            {
                //Neu co tao/cap nhat SereServTein: kiem tra ket qua vuot nguong va tao canh bao Dieu phoi CLS
                //Chay o thread rieng de khong lam cham luong tra ket qua
                this.InitThreadCheckAndCreateClsAlert(serviceReq, sereServs, listToCreate, listToUpdate);
            }

            List<HIS_SERE_SERV_TEIN> sereSereTeinAfters = new List<HIS_SERE_SERV_TEIN>();

            if (IsNotNullOrEmpty(listToUpdate))
            {
                sereSereTeinAfters.AddRange(listToUpdate);
            }
            if (IsNotNullOrEmpty(listToCreate))
            {
                sereSereTeinAfters.AddRange(listToCreate);
            }
            if (IsNotNullOrEmpty(sereServTeins) && IsNotNullOrEmpty(sereSereTeinAfters))
            {
                List<V_HIS_SERE_SERV_TEIN> ssTeins = sereServTeins.Where(o => !sereSereTeinAfters.Select(p => p.ID).Contains(o.ID)).ToList();
                foreach (var item in ssTeins)
                {
                    HIS_SERE_SERV_TEIN Tein = new HIS_SERE_SERV_TEIN();
                    Tein.ID = item.ID;
                    Tein.MACHINE_ID = item.MACHINE_ID;
                    sereSereTeinAfters.Add(Tein);
                }
            }
            if (IsNotNullOrEmpty(sereSereTeinAfters))
            {
                sereSereTeinAfters = sereSereTeinAfters.OrderBy(o => o.SERE_SERV_ID).ToList();
                List<string> machineNameAfters = new List<string>();
                List<long> machineIdAfters = sereSereTeinAfters.Select(o => o.MACHINE_ID ?? 0).Distinct().ToList();
                if (IsNotNullOrEmpty(machineIdAfters))
                {
                    List<HIS_MACHINE> machineAlls = new HisMachineGet().GetByIds(machineIdAfters);
                    string machineNameUpdate = "";
                    if (IsNotNullOrEmpty(machineAlls))
                    {
                        long sereSereIdBefore = 0;
                        foreach (var item in sereSereTeinAfters)
                        {
                            if (sereSereIdBefore != item.SERE_SERV_ID)
                            {
                                HIS_MACHINE machine = machineAlls.FirstOrDefault(o => o.ID == item.MACHINE_ID);
                                if (machine != null)
                                {
                                    machineNameAfters.Add(machine.MACHINE_NAME);
                                    sereSereIdBefore = item.SERE_SERV_ID;
                                }
                            }
                        }
                        if (IsNotNullOrEmpty(machineNameAfters))
                        {
                            machineNameUpdate = string.Join(",", machineNameAfters);
                            if (machineNameUpdate != serviceReq.MACHINE_NAMES)
                            {
                                machineName = machineNameUpdate;
                            }
                        }
                    }
                }
            }
            if (IsNotNullOrEmpty(listExtUpdate))
            {
                List<long> ssId = listSSExtHasResult.Select(s => s.SERE_SERV_ID).ToList();
                listSSExtHasResult.AddRange(listExtUpdate.Where(o => o.HAS_RESULT_EXT == Constant.IS_TRUE && !ssId.Contains(o.SERE_SERV_ID)));
            }
            if (IsNotNullOrEmpty(listExtCreate))
            {
                listSSExtHasResult.AddRange(listExtCreate);
            }
        }

        private bool HasServiceReq(bool useBarcode, HisTestResultTDO data, ref HIS_SERVICE_REQ serviceReq)
        {
            bool result = false;
            try
            {
                if (data.ServiceReqId.HasValue)
                {
                    serviceReq = new HisServiceReqGet().GetById(data.ServiceReqId.Value);
                    if (serviceReq == null)
                    {
                        LogSystem.Error("Ko ton tai service_req tuong ung voi id:" + data.ServiceReqId);
                    }
                }
                else
                {
                    //Neu truy van theo barcode (fix voi roche)
                    if (useBarcode)
                    {
                        serviceReq = new HisServiceReqGet().GetByBarcode(data.ServiceReqCode);
                    }
                    else
                    {
                        serviceReq = new HisServiceReqGet().GetByServiceReqCode(data.ServiceReqCode);
                    }
                    if (serviceReq == null)
                    {
                        LogSystem.Error("Ko ton tai service_req tuong ung voi ma (barcode):" + data.ServiceReqCode);
                    }
                }

                result = serviceReq != null;
                if (!result)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                }
                if (!HisServiceReqCFG.IS_UPDATE_RESULT_AFTER_FINISH && (!data.IsCancel.HasValue || !data.IsCancel.Value) && serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_YLenhDaHoanThanhCanHuyKetQuaTruocKhiTraKetQuaMoi);
                    result = false;
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private bool IsAllowCancelTreatment(HisTestResultTDO data, HIS_SERVICE_REQ serviceReq)
        {
            bool result = true;
            try
            {
                bool verifyTreatment = HisServiceReqStatusCheck.IsNeedToVerifyTreatment(serviceReq);
                if (verifyTreatment)
                {
                    HIS_TREATMENT treatment = new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
                    if (treatment != null)
                    {
                        HisTreatmentCheck checker = new HisTreatmentCheck(param);
                        return checker.IsUnpause(treatment)
                            && checker.IsUnLock(treatment)
                            && checker.IsUnTemporaryLock(treatment)
                            && checker.IsUnLockHein(treatment);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Lay thong tin HisSereServTein dua vao danh sach sereServId va testIndexCode
        /// </summary>
        /// <param name="sereServIds"></param>
        /// <param name="testIndexCodes"></param>
        /// <returns></returns>
        private List<V_HIS_SERE_SERV_TEIN> GetHisSereServTein(List<long> sereServIds, List<string> testIndexCodes)
        {
            HisSereServTeinViewFilterQuery sereServTeinViewFilter = new HisSereServTeinViewFilterQuery();
            sereServTeinViewFilter.SERE_SERV_IDs = sereServIds;
            sereServTeinViewFilter.TEST_INDEX_CODEs = testIndexCodes;
            return new HisSereServTeinGet().GetView(sereServTeinViewFilter);
        }

        /// <summary>
        /// Cap nhat y lenh sang trang thai bat dau
        /// </summary>
        internal bool UpdateStart(string barcode, string loginName, string userName)
        {
            bool result = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(barcode))
                {
                    HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetByBarcode(barcode);

                    if (serviceReq == null)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        throw new Exception("Ko tim thay HIS_SERVICE_REQ tuong ung voi barcode: " + barcode);
                    }

                    HIS_SERVICE_REQ resultData = null;

                    //Chi thuc hien cap nhat khi dang o trang thai "chua xu ly"
                    if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL
                        && !new HisServiceReqUpdateStart().Start(serviceReq, false, ref resultData, loginName, userName))
                    {
                        LogSystem.Warn("Tu dong cap nhat trang thai His_service_req tu 'y/c' sang 'dang thuc hien' that bai." + LogUtil.TraceData("serviceReq", serviceReq));
                    }
                    else
                    {
                        result = true;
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

        private bool ProcessExecuteName(List<string> listName, ref string executeLoginname, ref string executeUsername)
        {
            bool result = true;
            try
            {
                List<string> loginname = new List<string>();
                List<string> username = new List<string>();

                listName = listName.Distinct().OrderBy(o => o).ToList();
                foreach (var item in listName)
                {
                    string[] splitName = item.Split('|');
                    loginname.Add(splitName[0]);
                    username.Add(splitName[1]);
                }

                executeLoginname = string.Join(";", loginname);
                executeUsername = string.Join(";", username);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Viec 59315: LIS chi gui nguoi duyet ket qua o cap phieu, khong gui nguoi doc theo tung chi so
        /// -> lay nguoi duyet lam nguoi tra ket qua (SUBCLINICAL_RESULT_LOGINNAME/USERNAME) cua dich vu:
        ///   - Co nguoi theo dong trong lan gui nay (rowExecuteSereServIds): giu nguyen.
        ///   - Co ket qua trong lan gui nay (resultSereServIds): ghi nguoi duyet; chua co SereServExt thi tao moi nhu hien nay.
        ///   - Khong co trong lan gui nay: chi dien khi da co ket qua tu truoc va chua co nguoi tra ket qua
        ///     (khong tao SereServExt cho dich vu chua co ket qua, khong ghi de nguoi da co).
        /// Khong dong vao nguoi thuc hien phieu. Chi bo sung vao listExtUpdate/listExtBefore/listExtCreate, luong goi tu ghi DB.
        /// </summary>
        private void FillSubclinicalResultByApprover(HisTestResultTDO data, HIS_SERVICE_REQ serviceReq, List<HIS_SERE_SERV> sereServs,
            List<long> resultSereServIds, List<long> rowExecuteSereServIds, List<HIS_SERE_SERV_EXT> lstSereServExt,
            List<HIS_SERE_SERV_EXT> listExtUpdate, List<HIS_SERE_SERV_EXT> listExtBefore, List<HIS_SERE_SERV_EXT> listExtCreate)
        {
            //Goi huy ket qua (IsCancel) cung bo qua
            if (!this.isFromUpdateResultApi || (data.IsCancel.HasValue && data.IsCancel.Value)
                || String.IsNullOrWhiteSpace(data.ApproverLoginname) || !IsNotNullOrEmpty(sereServs))
            {
                return;
            }

            V_HIS_EXECUTE_ROOM room = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID) : null;
            if (!HisServiceReqCFG.IsFillSubclinicalResultByApproverWhenReceivingTestResult(room != null ? (long?)room.BRANCH_ID : null))
            {
                return;
            }

            List<long> filledIds = new List<long>();
            foreach (HIS_SERE_SERV ss in sereServs)
            {
                if (rowExecuteSereServIds != null && rowExecuteSereServIds.Contains(ss.ID))
                {
                    continue;
                }

                bool hasResult = resultSereServIds != null && resultSereServIds.Contains(ss.ID);
                HIS_SERE_SERV_EXT ext = listExtUpdate.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID) ?? listExtCreate.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID);
                if (ext == null)
                {
                    HIS_SERE_SERV_EXT oldExt = lstSereServExt != null ? lstSereServExt.FirstOrDefault(o => o.SERE_SERV_ID == ss.ID) : null;
                    if (oldExt != null)
                    {
                        //Ban ghi dang khoa ma dua vao UpdateList se lam hong ca luot nhan ket qua -> bo qua
                        if (oldExt.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                            || (!hasResult && (oldExt.HAS_RESULT_EXT != Constant.IS_TRUE || !String.IsNullOrWhiteSpace(oldExt.SUBCLINICAL_RESULT_LOGINNAME))))
                        {
                            continue;
                        }
                        Mapper.CreateMap<HIS_SERE_SERV_EXT, HIS_SERE_SERV_EXT>();
                        listExtBefore.Add(Mapper.Map<HIS_SERE_SERV_EXT>(oldExt));
                        listExtUpdate.Add(oldExt);
                        ext = oldExt;
                    }
                    else if (hasResult)
                    {
                        ext = new HIS_SERE_SERV_EXT();
                        ext.SERE_SERV_ID = ss.ID;
                        ext.TDL_SERVICE_REQ_ID = ss.SERVICE_REQ_ID;
                        ext.TDL_TREATMENT_ID = ss.TDL_TREATMENT_ID;
                        ext.CONCLUDE = data.Conclude;
                        ext.DESCRIPTION = data.Description;
                        ext.HAS_RESULT_EXT = Constant.IS_TRUE;
                        listExtCreate.Add(ext);
                    }
                    else
                    {
                        continue;
                    }
                }

                ext.SUBCLINICAL_RESULT_LOGINNAME = data.ApproverLoginname;
                ext.SUBCLINICAL_RESULT_USERNAME = data.ApproverUsername;
                filledIds.Add(ss.ID);
            }

            if (filledIds.Count > 0)
            {
                LogSystem.Info("Dien nguoi duyet ket qua " + data.ApproverLoginname + " lam nguoi tra ket qua cho cac SERE_SERV_ID: " + string.Join(",", filledIds));
            }
        }

        private bool VerifyEkipDatas(List<EkipResultTDO> EkipDatas)
        {
            bool result = true;
            try
            {
                if (IsNotNullOrEmpty(EkipDatas))
                {
                    if (EkipDatas.Any(o => string.IsNullOrWhiteSpace(o.ExecuteRoleCode) || string.IsNullOrWhiteSpace(o.Loginname) || string.IsNullOrWhiteSpace(o.Username)))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceTest_ThieuThongTinKipThucHien);
                        return false;
                    }
                    if (EkipDatas.Any(e => !HisExecuteRoleCFG.DATA.Any(o => o.EXECUTE_ROLE_CODE == e.ExecuteRoleCode)))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceTest_MaVaiTrongKhongHopLe);
                        return false;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;

        }

        /// <summary>
        /// TK-271: chi ap dung cho api UpdateResult (LABCONN, isFromUpdateResultApi = true) khi bat khoa
        /// MOS.LIS.LABCONN.IS_REJECT_INVALID_MACHINE = 1. Moi chi so phai co may hop le:
        /// - Co MachineId: phai co trong danh muc may (HisMachineCFG.DATA) theo ID.
        /// - Khong co MachineId: MayXetNghiemID phai khac rong va co trong danh muc may theo MACHINE_CODE.
        /// Sai mot chi so la tu choi ca lan gui (chua luu gi), tra thong bao neu ro ma may sai va ghi log.
        /// </summary>
        private bool VerifyMachine(HisTestResultTDO data, HIS_SERVICE_REQ serviceReq)
        {
            bool result = true;
            try
            {
                if (!this.isFromUpdateResultApi || !LisLabconnCFG.IS_REJECT_INVALID_MACHINE
                    || data == null || !IsNotNullOrEmpty(data.TestIndexDatas))
                {
                    return true;
                }

                List<HIS_MACHINE> machines = HisMachineCFG.DATA ?? new List<HIS_MACHINE>();
                HashSet<long> machineIds = new HashSet<long>(machines.Select(o => o.ID));
                HashSet<string> machineCodes = new HashSet<string>(machines.Where(o => !String.IsNullOrWhiteSpace(o.MACHINE_CODE)).Select(o => o.MACHINE_CODE));

                List<HisTestIndexResultTDO> invalids = data.TestIndexDatas
                    .Where(o => o != null && (o.MachineId.HasValue
                        ? !machineIds.Contains(o.MachineId.Value)
                        : (String.IsNullOrWhiteSpace(o.MayXetNghiemID) || !machineCodes.Contains(o.MayXetNghiemID))))
                    .ToList();

                if (invalids.Count > 0)
                {
                    string wrongMachines = String.Join(", ", invalids.Select(o => this.GetMachineDisplay(o)).Distinct());
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReqTest_MaMayKhongTonTaiTrongDanhMuc, wrongMachines);

                    string serviceReqCode = !String.IsNullOrWhiteSpace(data.ServiceReqCode) ? data.ServiceReqCode
                        : (serviceReq != null ? serviceReq.SERVICE_REQ_CODE : (data.ServiceReqId.HasValue ? data.ServiceReqId.Value.ToString() : ""));
                    string details = String.Join("; ", invalids.Select(o => "ServiceCode=" + o.ServiceCode + ",TestIndexCode=" + o.TestIndexCode + ",May=" + this.GetMachineDisplay(o)));
                    LogSystem.Warn("TK-271 Tu choi ket qua xet nghiem do ma may khong hop le. ServiceReqCode=" + serviceReqCode
                        + ". Ma may sai: " + wrongMachines + ". Chi so: " + details);
                    result = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private string GetMachineDisplay(HisTestIndexResultTDO tdo)
        {
            if (tdo.MachineId.HasValue)
            {
                return "ID " + tdo.MachineId.Value;
            }
            return String.IsNullOrWhiteSpace(tdo.MayXetNghiemID) ? "rỗng" : tdo.MayXetNghiemID;
        }

        private bool VerifyPtttMethod(List<HisTestIndexResultTDO> TestIndexDatas, ref List<HIS_PTTT_METHOD> lstPtttMethod)
        {
            bool result = true;
            try
            {
                if (IsNotNullOrEmpty(TestIndexDatas) && TestIndexDatas.Any(o => !string.IsNullOrWhiteSpace(o.PtttMethodCode)))
                {
                    HisPtttMethodFilterQuery filter = new HisPtttMethodFilterQuery();
                    filter.PTTT_METHOD_CODEs = TestIndexDatas.Select(o => o.PtttMethodCode).ToList();
                    lstPtttMethod = new HisPtttMethodGet().Get(filter);
                    if (!IsNotNullOrEmpty(lstPtttMethod) || lstPtttMethod.Any(o => !TestIndexDatas.Any(t => t.PtttMethodCode == o.PTTT_METHOD_CODE)))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceTest_MaVaiTrongKhongHopLe);
                        return false;
                    }

                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private bool ProcessUpdateBloodPatient(HisPatientUpdate hisPatientUpdate, HisTreatmentUpdate hisTreatmentUpdate, List<HIS_SERE_SERV_TEIN> sereSereTeinAfters, List<V_HIS_TEST_INDEX> hisTestIndexs)
        {
            bool result = true;
            try
            {
                //nhom mau ABO
                List<V_HIS_TEST_INDEX> lstTestIndexBloodABOs = hisTestIndexs.Where(o => o.IS_BLOOD_ABO.HasValue && o.IS_BLOOD_ABO.Value == Constant.IS_TRUE && !string.IsNullOrWhiteSpace(o.RESULT_BLOOD_A) && !string.IsNullOrWhiteSpace(o.RESULT_BLOOD_B) && !string.IsNullOrWhiteSpace(o.RESULT_BLOOD_AB) && !string.IsNullOrWhiteSpace(o.RESULT_BLOOD_O)).ToList();
                if (IsNotNullOrEmpty(lstTestIndexBloodABOs))
                {
                    HIS_SERE_SERV_TEIN teinABO = sereSereTeinAfters.Where(o => o.TEST_INDEX_ID.HasValue && o.TDL_TREATMENT_ID.HasValue && lstTestIndexBloodABOs.Any(b => b.ID == o.TEST_INDEX_ID && (
                        o.VALUE.Trim().ToUpper().Contains(b.RESULT_BLOOD_A.Trim().ToUpper())
                        || o.VALUE.Trim().ToUpper().Contains(b.RESULT_BLOOD_B.Trim().ToUpper())
                        || o.VALUE.Trim().ToUpper().Contains(b.RESULT_BLOOD_AB.Trim().ToUpper())
                        || o.VALUE.Trim().ToUpper().Contains(b.RESULT_BLOOD_O.Trim().ToUpper())))).FirstOrDefault();
                    if (teinABO != null)
                    {
                        string aboCode = string.IsNullOrWhiteSpace(teinABO.VALUE) ? null : teinABO.VALUE.Trim().ToUpper();
                        this.ProcessPatientBlood(teinABO.TDL_TREATMENT_ID.Value, aboCode, null, hisPatientUpdate, hisTreatmentUpdate);
                    }
                }
                //nhom mau RH
                List<V_HIS_TEST_INDEX> lstTestIndexBloodRHs = hisTestIndexs.Where(o => o.IS_BLOOD_RH.HasValue && o.IS_BLOOD_RH.Value == Constant.IS_TRUE && !string.IsNullOrWhiteSpace(o.RESULT_BLOOD_RH_PLUS) && !string.IsNullOrWhiteSpace(o.RESULT_BLOOD_RH_MINUS)).ToList();
                if (IsNotNullOrEmpty(lstTestIndexBloodRHs))
                {
                    HIS_SERE_SERV_TEIN teinRH = sereSereTeinAfters.Where(o => o.TEST_INDEX_ID.HasValue && o.TDL_TREATMENT_ID.HasValue && lstTestIndexBloodRHs.Any(b => b.ID == o.TEST_INDEX_ID
                        && (o.VALUE.Trim().ToUpper().Contains(b.RESULT_BLOOD_RH_PLUS.Trim().ToUpper())
                        || o.VALUE.Trim().ToUpper().Contains(b.RESULT_BLOOD_RH_MINUS.Trim().ToUpper())))).FirstOrDefault();
                    if (teinRH != null)
                    {
                        V_HIS_TEST_INDEX cfgRH = lstTestIndexBloodRHs.FirstOrDefault(b => b.ID == teinRH.TEST_INDEX_ID);
                        string rhCode = this.ResolveRhCode(teinRH.VALUE, cfgRH);
                        this.ProcessPatientBlood(teinRH.TDL_TREATMENT_ID.Value, null, rhCode, hisPatientUpdate, hisTreatmentUpdate);
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void ProcessPatientBlood(long treatmentId, string aboCode, string rhCode, HisPatientUpdate hisPatientUpdate, HisTreatmentUpdate hisTreatmentUpdate)
        {
            try
            {
                HIS_TREATMENT treatment = new HisTreatmentGet().GetById(treatmentId);
                HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
                HIS_PATIENT patientBefore = null;
                HIS_TREATMENT treatmentBefore = null;
                if (!string.IsNullOrWhiteSpace(aboCode) && patient.BLOOD_ABO_CODE != aboCode)
                {
                    Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();
                    patientBefore = Mapper.Map<HIS_PATIENT>(patient);
                    patient.BLOOD_ABO_CODE = aboCode;
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    treatmentBefore = Mapper.Map<HIS_TREATMENT>(treatment);
                    treatment.TDL_PATIENT_BLOOD_ABO_CODE = aboCode;
                }
                else if (!string.IsNullOrWhiteSpace(rhCode) && patient.BLOOD_RH_CODE != rhCode)
                {
                    Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();
                    patientBefore = Mapper.Map<HIS_PATIENT>(patient);
                    patient.BLOOD_RH_CODE = rhCode;
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    treatmentBefore = Mapper.Map<HIS_TREATMENT>(treatment);
                    treatment.TDL_PATIENT_BLOOD_RH_CODE = rhCode;
                }

                if (patientBefore != null && !hisPatientUpdate.Update(patient, patientBefore))
                {
                    Inventec.Common.Logging.LogSystem.Info("update ProcessPatientBlood hisPatientUpdate that bai");
                }
                if (treatmentBefore != null && !hisTreatmentUpdate.Update(treatment, treatmentBefore))
                {
                    Inventec.Common.Logging.LogSystem.Info("update ProcessPatientBlood hisTreatmentUpdate that bai");
                }
            }
            catch (Exception ex)
            {
                //khong can rollbackdata vi truong hop nay luu du lieu khong can phai sua lai
                //hisPatientUpdate.RollbackData();
                //hisTreatmentUpdate.RollbackData();
                LogSystem.Error(ex);
            }

        }

        /// <summary>
        /// Suy ra ma RH chuan trong danh muc HIS_BLOOD_RH ('+' / '-') dua theo o cau hinh nao khop
        /// (RESULT_BLOOD_RH_PLUS / RESULT_BLOOD_RH_MINUS) - KHONG so cung voi ky tu "+"/"-" cua ket qua tra ve.
        /// Vi du: cau hinh RESULT_BLOOD_RH_PLUS = "RH+", tra ket qua "RH+" -> ghi '+'.
        /// Khong khop tra ve null (khong cap nhat).
        /// </summary>
        private string ResolveRhCode(string value, V_HIS_TEST_INDEX cfg)
        {
            if (cfg == null || string.IsNullOrWhiteSpace(value)) return null;
            string v = value.Trim().ToUpper();
            string plus = string.IsNullOrWhiteSpace(cfg.RESULT_BLOOD_RH_PLUS) ? null : cfg.RESULT_BLOOD_RH_PLUS.Trim().ToUpper();
            string minus = string.IsNullOrWhiteSpace(cfg.RESULT_BLOOD_RH_MINUS) ? null : cfg.RESULT_BLOOD_RH_MINUS.Trim().ToUpper();

            bool matchPlus = plus != null && v.Contains(plus);
            bool matchMinus = minus != null && v.Contains(minus);

            //ma RH chuan luu vao HIS_PATIENT.BLOOD_RH_CODE / HIS_TREATMENT.TDL_PATIENT_BLOOD_RH_CODE (theo danh muc HIS_BLOOD_RH)
            const string RH_PLUS = "+";
            const string RH_MINUS = "-";

            if (matchPlus && matchMinus)
            {
                //ca hai cung khop (vd cau hinh "+"/"-" nhung KQ = "RH+") -> uu tien chuoi cau hinh dai/dac trung hon
                return plus.Length >= minus.Length ? RH_PLUS : RH_MINUS;
            }
            if (matchPlus) return RH_PLUS;
            if (matchMinus) return RH_MINUS;
            return null;
        }

        #region XN hoa hop mau -> HIS_EXP_MEST_BLOOD (Tai lieu 2.2.3)

        /// <summary>
        /// Tien trinh rieng (Tai lieu 2.2.3) - CACH 2 (dung thiet ke): THUC XUAT mau truoc -> TRA ket qua XN sau.
        /// Luc tra ket qua thi dich vu mau + link cha-con da co san (do buoc thuc xuat tao), nen chi can:
        ///   - Loc dich vu con (co PARENT_ID) tro toi dich vu mau (PARENT_ID co BLOOD_ID).
        ///   - Lay ban ghi xuat mau theo BLOOD_ID.
        ///   - Giao cho BloodHarmonyMapper do ket qua (logic do dung chung voi luong thuc xuat - cach 1).
        /// Toan bo loi deu duoc nuot (chi log) de KHONG anh huong den viec cap nhat ket qua xet nghiem.
        /// </summary>
        private void ProcessUpdateExpMestBloodHarmony(List<HIS_SERE_SERV> sereServs, List<HIS_SERE_SERV_TEIN> sereServTeins, List<V_HIS_TEST_INDEX> hisTestIndexs)
        {
            try
            {
                if (!IsNotNullOrEmpty(sereServs) || !IsNotNullOrEmpty(sereServTeins) || !IsNotNullOrEmpty(hisTestIndexs))
                {
                    return;
                }

                //Chi xu ly khi co dich vu con tro toi dich vu cha (PARENT_ID) - dau hieu cua XN hoa hop gan vao mau
                List<HIS_SERE_SERV> childServs = sereServs.Where(o => o.PARENT_ID.HasValue).ToList();
                if (!IsNotNullOrEmpty(childServs))
                {
                    return;
                }

                //Dich vu cha (PARENT_ID cua dich vu con) = dich vu mau, da co BLOOD_ID (do buoc THUC XUAT tao).
                List<long> parentIds = childServs.Select(o => o.PARENT_ID.Value).Distinct().ToList();
                List<HIS_SERE_SERV> parentServs = new HisSereServGet().GetByIds(parentIds);
                List<HIS_SERE_SERV> bloodParents = IsNotNullOrEmpty(parentServs)
                    ? parentServs.Where(o => o.BLOOD_ID.HasValue).ToList()
                    : null;
                if (!IsNotNullOrEmpty(bloodParents))
                {
                    //Dich vu cha khong phai mau -> bo qua
                    return;
                }

                //Lay ban ghi xuat mau theo BLOOD_ID cua dich vu mau cha
                List<long> bloodIds = bloodParents.Select(o => o.BLOOD_ID.Value).Distinct().ToList();
                List<HIS_EXP_MEST_BLOOD> expMestBloods = new HisExpMestBloodGet().GetByBloodIds(bloodIds);
                if (!IsNotNullOrEmpty(expMestBloods))
                {
                    return;
                }

                //Do ket qua (logic do dung chung voi luong thuc xuat - cach 1)
                new BloodHarmonyMapper(param).Map(childServs, bloodParents, expMestBloods, sereServTeins, hisTestIndexs);
            }
            catch (Exception ex)
            {
                //Tien trinh rieng - khong duoc anh huong den ket qua xet nghiem
                LogSystem.Error(ex);
            }
        }

        #endregion
    }
}
