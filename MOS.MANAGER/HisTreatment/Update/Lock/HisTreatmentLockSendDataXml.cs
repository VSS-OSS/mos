using HXT.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Common.WebApiClient;
using Inventec.Core;
using MOS.ApiConsumerManager;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.DateTime;
using MOS.LibraryHein.Bhyt;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;

namespace MOS.MANAGER.HisTreatment.Lock
{
    partial class HisTreatmentLockSendDataXml : BusinessBase
    {
        internal HisTreatmentLockSendDataXml()
            : base()
        {
            this.Init();
        }

        internal HisTreatmentLockSendDataXml(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
        }

        #region vCong 62522: phan loai nguon loi khi gui du lieu sang he thong XML cu (HXT)

        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Other("hệ thống dữ liệu XML cũ (HXT)");
        private const string HEADLINE = "Đồng bộ dữ liệu hồ sơ sang hệ thống dữ liệu XML cũ (HXT) thất bại";

        /// <summary>
        /// Thong bao loi (da phan loai nguon) cua lan Run gan nhat. Null khi thanh cong hoac ho so khong thuoc dien gui.
        /// Caller (vd HisTreatmentTransferXml) dung de bao ly do cho nguoi dung.
        /// </summary>
        internal string LastErrorMessage { get; private set; }

        private void SetError(string message)
        {
            if (String.IsNullOrWhiteSpace(message)) return;
            this.LastErrorMessage = message;
            IntegrationErrorUtil.Add(param, message);
        }

        #endregion

        internal bool Run(HIS_TREATMENT data)
        {
            bool result = false;
            this.LastErrorMessage = null;
            try
            {
                string uri = "";
                string loginame = "";
                string password = "";

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && !String.IsNullOrWhiteSpace(Config.HisHeinApprovalCFG.SYNC_XML_FPT_OPTION);
                valid = valid && ProcessConfigData(Config.HisHeinApprovalCFG.SYNC_XML_FPT_OPTION, ref uri, ref loginame, ref password);
                valid = valid && ProcessLogin(uri, loginame, password);
                valid = valid && data.TDL_PATIENT_TYPE_ID == Config.HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
                if (valid)
                {
                    List<HXT_BENH_NHAN_VS> listBenhNhan = new List<HXT_BENH_NHAN_VS>();
                    ProcessDataBenhNhan(data, ref listBenhNhan);

                    if (IsNotNullOrEmpty(listBenhNhan))
                    {
                        CommonParam createParam = new CommonParam();
                        List<HXT_BENH_NHAN_VS> apiResult = ApiConsumerStore.hxtConsumerWrapper.Post<List<HXT_BENH_NHAN_VS>>(true, "/api/HxtBenhNhanVs/CreateList", createParam, listBenhNhan);
                        if (!IsNotNullOrEmpty(apiResult))
                        {
                            //vCong 62522: he thong HXT nhan yeu cau nhung khong tao duoc du lieu -> bao nguyen van thong bao cua ho (neu co)
                            string apiMessage = createParam.Messages != null && createParam.Messages.Count > 0 ? String.Join("; ", createParam.Messages) : null;
                            this.SetError(IntegrationErrorMessage.PartnerError(PARTNER, apiMessage, HEADLINE));
                            throw new Exception("Tao du lieu dong bo DB XML that bai");
                        }

                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                if (this.LastErrorMessage == null)
                {
                    //vCong 62522: loi doc cau hinh SYNC_XML_FPT_OPTION, ket noi, du lieu tra ve...
                    this.SetError(IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE));
                }
            }
            return result;
        }

        private void ProcessDataBenhNhan(HIS_TREATMENT data, ref List<HXT_BENH_NHAN_VS> listBenhNhan)
        {
            try
            {
                if (IsNotNullOrEmpty(listBenhNhan))
                {
                    listBenhNhan = new List<HXT_BENH_NHAN_VS>();
                }
                List<V_HIS_DEPARTMENT_TRAN> viewByTreatmentId = new HisDepartmentTranGet().GetViewByTreatmentId(data.ID);
                if (!IsNotNullOrEmpty(viewByTreatmentId))
                {
                    return;
                }
                viewByTreatmentId = (from o in viewByTreatmentId
                    orderby o.DEPARTMENT_IN_TIME, o.ID
                    select o).ToList();
                HIS_BRANCH hIS_BRANCH = HisBranchCFG.DATA.FirstOrDefault((HIS_BRANCH o) => o.ID == data.BRANCH_ID);
                V_HIS_TREATMENT_3 hisTreatment = new HisTreatmentGet().GetView3ById(data.ID);
                List<HIS_DHST> byTreatmentId = new HisDhstGet().GetByTreatmentId(data.ID);
                List<V_HIS_PATIENT_TYPE_ALTER> viewByTreatmentId2 = new HisPatientTypeAlterGet().GetViewByTreatmentId(data.ID);
                List<V_HIS_SERE_SERV_2> view2ByTreatmentId = new HisSereServGet().GetView2ByTreatmentId(data.ID);
                Dictionary<string, string> dicDisploma = new Dictionary<string, string>();
                List<HIS_EMPLOYEE> list = HisEmployeeCFG.DATA.Where((HIS_EMPLOYEE o) => !string.IsNullOrWhiteSpace(o.DIPLOMA)).ToList();
                if (IsNotNullOrEmpty(list))
                {
                    list = (from o in list
                        orderby o.MODIFY_TIME.GetValueOrDefault() descending
                        group o by o.LOGINNAME into s
                        select s.First()).ToList();
                    dicDisploma = list.ToDictionary((HIS_EMPLOYEE o) => o.LOGINNAME, (HIS_EMPLOYEE o) => o.DIPLOMA);
                }
                Dictionary<long, List<HXT_DICH_VU_VS>> dicDepartmentDetail = new Dictionary<long, List<HXT_DICH_VU_VS>>();
                ProcessDataSereServ(data, dicDisploma, ref dicDepartmentDetail);
                foreach (KeyValuePair<long, List<HXT_DICH_VU_VS>> dichvu in dicDepartmentDetail)
                {
                    HIS_DEPARTMENT department = HisDepartmentCFG.DATA.FirstOrDefault((HIS_DEPARTMENT o) => o.ID == dichvu.Key);
                    if (!IsNotNull(department))
                    {
                        continue;
                    }
                    HXT_BENH_NHAN_VS hXT_BENH_NHAN_VS = new HXT_BENH_NHAN_VS();
                    hXT_BENH_NHAN_VS.DEPARTMENT_CODE = department.DEPARTMENT_CODE;
                    hXT_BENH_NHAN_VS.DEPARTMENT_ID = department.ID;
                    hXT_BENH_NHAN_VS.DEPARTMENT_NAME = department.DEPARTMENT_NAME;
                    V_HIS_DEPARTMENT_TRAN departmentTran = viewByTreatmentId.LastOrDefault((V_HIS_DEPARTMENT_TRAN o) => o.DEPARTMENT_ID == department.ID) ?? new V_HIS_DEPARTMENT_TRAN();
                    if (departmentTran.PREVIOUS_ID.HasValue)
                    {
                        V_HIS_DEPARTMENT_TRAN v_HIS_DEPARTMENT_TRAN = viewByTreatmentId.FirstOrDefault((V_HIS_DEPARTMENT_TRAN o) => o.ID == departmentTran.PREVIOUS_ID);
                        hXT_BENH_NHAN_VS.PREVIOUS_DEPARTMENT_CODE = (IsNotNull(v_HIS_DEPARTMENT_TRAN) ? v_HIS_DEPARTMENT_TRAN.DEPARTMENT_CODE : "");
                    }
                    long value = departmentTran.DEPARTMENT_IN_TIME ?? hisTreatment.IN_TIME;
                    long num = 0L;
                    V_HIS_DEPARTMENT_TRAN nextDepartment = viewByTreatmentId.FirstOrDefault((V_HIS_DEPARTMENT_TRAN o) => o.PREVIOUS_ID == departmentTran.ID);
                    num = ((!IsNotNull(nextDepartment)) ? (hisTreatment.OUT_TIME ?? Inventec.Common.DateTime.Get.Now().GetValueOrDefault()) : (nextDepartment.DEPARTMENT_IN_TIME ?? hisTreatment.OUT_TIME ?? Inventec.Common.DateTime.Get.Now().GetValueOrDefault()));
                    hXT_BENH_NHAN_VS.IN_TIME = value;
                    hXT_BENH_NHAN_VS.OUT_TIME = num;
                    if (hisTreatment.TDL_TREATMENT_TYPE_ID == 3 || hisTreatment.TDL_TREATMENT_TYPE_ID == 2 || hisTreatment.TDL_TREATMENT_TYPE_ID == 4)
                    {
                        List<V_HIS_DEPARTMENT_TRAN> list2 = viewByTreatmentId.Where((V_HIS_DEPARTMENT_TRAN o) => o.DEPARTMENT_ID == department.ID && o.DEPARTMENT_IN_TIME.HasValue).ToList();
                        int num2 = 0;
                        foreach (V_HIS_DEPARTMENT_TRAN item in list2)
                        {
                            long valueOrDefault = item.DEPARTMENT_IN_TIME.GetValueOrDefault();
                            long num3 = 0L;
                            V_HIS_DEPARTMENT_TRAN v_HIS_DEPARTMENT_TRAN2 = viewByTreatmentId.FirstOrDefault((V_HIS_DEPARTMENT_TRAN o) => o.PREVIOUS_ID == item.ID);
                            num3 = ((!IsNotNull(v_HIS_DEPARTMENT_TRAN2)) ? (hisTreatment.OUT_TIME ?? Inventec.Common.DateTime.Get.Now().GetValueOrDefault()) : (v_HIS_DEPARTMENT_TRAN2.DEPARTMENT_IN_TIME ?? hisTreatment.OUT_TIME ?? Inventec.Common.DateTime.Get.Now().GetValueOrDefault()));
                            num2 += Calculation.DifferenceTime(valueOrDefault, num3, Calculation.UnitDifferenceTime.HOUR);
                        }
                        if (num2 > 4)
                        {
                            hXT_BENH_NHAN_VS.TREATMENT_DAY_COUNT = Math.Round((decimal)num2 / 24m, 1, MidpointRounding.AwayFromZero);
                        }
                        else
                        {
                            hXT_BENH_NHAN_VS.TREATMENT_DAY_COUNT = 0m;
                        }
                    }
                    else
                    {
                        hXT_BENH_NHAN_VS.TREATMENT_DAY_COUNT = hisTreatment.TREATMENT_DAY_COUNT;
                    }
                    V_HIS_PATIENT_TYPE_ALTER v_HIS_PATIENT_TYPE_ALTER = viewByTreatmentId2.FirstOrDefault((V_HIS_PATIENT_TYPE_ALTER o) => o.DEPARTMENT_TRAN_ID == departmentTran.ID);
                    if (!IsNotNull(v_HIS_PATIENT_TYPE_ALTER))
                    {
                        v_HIS_PATIENT_TYPE_ALTER = (from o in viewByTreatmentId2
                            orderby o.LOG_TIME descending, o.ID descending
                            select o).FirstOrDefault();
                    }
                    hXT_BENH_NHAN_VS.ADDRESS = ((!string.IsNullOrWhiteSpace(v_HIS_PATIENT_TYPE_ALTER.ADDRESS)) ? v_HIS_PATIENT_TYPE_ALTER.ADDRESS : hisTreatment.TDL_PATIENT_ADDRESS);
                    hXT_BENH_NHAN_VS.FREE_CO_PAID_TIME = v_HIS_PATIENT_TYPE_ALTER.FREE_CO_PAID_TIME;
                    hXT_BENH_NHAN_VS.HEIN_CARD_FROM_TIME = v_HIS_PATIENT_TYPE_ALTER.HEIN_CARD_FROM_TIME;
                    hXT_BENH_NHAN_VS.HEIN_CARD_NUMBER = v_HIS_PATIENT_TYPE_ALTER.HEIN_CARD_NUMBER;
                    hXT_BENH_NHAN_VS.HEIN_CARD_TO_TIME = v_HIS_PATIENT_TYPE_ALTER.HEIN_CARD_TO_TIME;
                    hXT_BENH_NHAN_VS.HEIN_MEDI_ORG_CODE = v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE;
                    hXT_BENH_NHAN_VS.JOIN_5_YEAR_TIME = v_HIS_PATIENT_TYPE_ALTER.JOIN_5_YEAR_TIME;
                    hXT_BENH_NHAN_VS.LIVE_AREA_CODE = v_HIS_PATIENT_TYPE_ALTER.LIVE_AREA_CODE;
                    hXT_BENH_NHAN_VS.RIGHT_ROUTE_CODE = v_HIS_PATIENT_TYPE_ALTER.RIGHT_ROUTE_CODE;
                    hXT_BENH_NHAN_VS.MALOAIKCB = v_HIS_PATIENT_TYPE_ALTER.TREATMENT_TYPE_ID;
                    hXT_BENH_NHAN_VS.HEIN_RATIO = new BhytHeinProcessor().GetDefaultHeinRatio(v_HIS_PATIENT_TYPE_ALTER.TREATMENT_TYPE_CODE, v_HIS_PATIENT_TYPE_ALTER.HEIN_CARD_NUMBER, v_HIS_PATIENT_TYPE_ALTER.LEVEL_CODE, v_HIS_PATIENT_TYPE_ALTER.RIGHT_ROUTE_CODE, v_HIS_PATIENT_TYPE_ALTER.FACILITY_CLASS, v_HIS_PATIENT_TYPE_ALTER.FORMER_LEVEL_CODE, v_HIS_PATIENT_TYPE_ALTER.CLASSIFY_POINT.GetValueOrDefault(), 0L);
                    if (v_HIS_PATIENT_TYPE_ALTER.RIGHT_ROUTE_CODE == "DT")
                    {
                        string text = ((!string.IsNullOrWhiteSpace(v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE)) ? v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE.Substring(0, 2) : "");
                        HIS_MEDI_ORG byCode = HisMediOrgCFG.GetByCode(v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE);
                        if (v_HIS_PATIENT_TYPE_ALTER.RIGHT_ROUTE_TYPE_CODE == "CC")
                        {
                            hXT_BENH_NHAN_VS.MA_LYDO_VVIEN = 2L;
                        }
                        else if (!string.IsNullOrWhiteSpace(v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE) && (v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE == hIS_BRANCH.HEIN_MEDI_ORG_CODE || (!string.IsNullOrWhiteSpace(hIS_BRANCH.ACCEPT_HEIN_MEDI_ORG_CODE) && hIS_BRANCH.ACCEPT_HEIN_MEDI_ORG_CODE.Contains(v_HIS_PATIENT_TYPE_ALTER.HEIN_MEDI_ORG_CODE))))
                        {
                            hXT_BENH_NHAN_VS.MA_LYDO_VVIEN = 1L;
                        }
                        else if (hIS_BRANCH.HEIN_LEVEL_CODE == "3" || hIS_BRANCH.HEIN_LEVEL_CODE == "4")
                        {
                            hXT_BENH_NHAN_VS.MA_LYDO_VVIEN = 3L;
                            if (text == hIS_BRANCH.HEIN_PROVINCE_CODE && byCode != null && (byCode.LEVEL_CODE == "3" || byCode.LEVEL_CODE == "4"))
                            {
                                hXT_BENH_NHAN_VS.MA_LYDO_VVIEN = 4L;
                            }
                        }
                        else
                        {
                            hXT_BENH_NHAN_VS.MA_LYDO_VVIEN = 1L;
                        }
                    }
                    else if (v_HIS_PATIENT_TYPE_ALTER.RIGHT_ROUTE_CODE == "TT")
                    {
                        hXT_BENH_NHAN_VS.MA_LYDO_VVIEN = 3L;
                    }
                    if (IsNotNullOrEmpty(byTreatmentId))
                    {
                        HIS_DHST hIS_DHST = (from o in byTreatmentId
                            orderby o.EXECUTE_TIME.GetValueOrDefault() descending, o.ID descending
                            select o).FirstOrDefault((HIS_DHST o) => o.WEIGHT.HasValue);
                        if (IsNotNull(hIS_DHST))
                        {
                            hXT_BENH_NHAN_VS.CANNANG = hIS_DHST.WEIGHT;
                        }
                    }
                    hXT_BENH_NHAN_VS.EXECUTE_TIME = hisTreatment.FEE_LOCK_TIME;
                    hXT_BENH_NHAN_VS.ICD_CODE = hisTreatment.ICD_CODE;
                    hXT_BENH_NHAN_VS.ICD_NAME = hisTreatment.ICD_NAME;
                    hXT_BENH_NHAN_VS.ICD_SUB_CODE = hisTreatment.ICD_SUB_CODE;
                    hXT_BENH_NHAN_VS.IN_CODE = hisTreatment.IN_CODE;
                    hXT_BENH_NHAN_VS.DOB = hisTreatment.TDL_PATIENT_DOB;
                    hXT_BENH_NHAN_VS.GENDER_ID = hisTreatment.TDL_PATIENT_GENDER_ID;
                    hXT_BENH_NHAN_VS.GENDER_NAME = hisTreatment.TDL_PATIENT_GENDER_NAME;
                    hXT_BENH_NHAN_VS.PATIENT_CODE = hisTreatment.TDL_PATIENT_CODE;
                    hXT_BENH_NHAN_VS.PATIENT_NAME = hisTreatment.TDL_PATIENT_NAME;
                    hXT_BENH_NHAN_VS.TRANSFER_IN_MEDI_ORG_CODE = hisTreatment.TRANSFER_IN_MEDI_ORG_CODE;
                    hXT_BENH_NHAN_VS.TREATMENT_CODE = hisTreatment.TREATMENT_CODE;
                    if (hisTreatment.TREATMENT_END_TYPE_ID == 2)
                    {
                        hXT_BENH_NHAN_VS.TINHTRANGRAVIEN = "2";
                    }
                    else if (hisTreatment.TREATMENT_END_TYPE_ID == 7)
                    {
                        hXT_BENH_NHAN_VS.TINHTRANGRAVIEN = "3";
                    }
                    else if (hisTreatment.TREATMENT_END_TYPE_ID == 8)
                    {
                        hXT_BENH_NHAN_VS.TINHTRANGRAVIEN = "4";
                    }
                    else if (hisTreatment.TREATMENT_END_TYPE_ID.HasValue)
                    {
                        hXT_BENH_NHAN_VS.TINHTRANGRAVIEN = "1";
                    }
                    if (hisTreatment.ACCIDENT_HURT_TYPE_ID.HasValue && !string.IsNullOrEmpty(hisTreatment.ACCIDENT_HURT_TYPE_BHYT_CODE))
                    {
                        hXT_BENH_NHAN_VS.ACCIDENT_HURT_TYPE_CODE = hisTreatment.ACCIDENT_HURT_TYPE_BHYT_CODE;
                    }
                    else
                    {
                        hXT_BENH_NHAN_VS.ACCIDENT_HURT_TYPE_CODE = "0";
                    }
                    HIS_TREATMENT_END_TYPE hIS_TREATMENT_END_TYPE = HisTreatmentEndTypeCFG.DATA.FirstOrDefault((HIS_TREATMENT_END_TYPE o) => o.ID == hisTreatment.TREATMENT_END_TYPE_ID);
                    if (IsNotNull(hIS_TREATMENT_END_TYPE))
                    {
                        hXT_BENH_NHAN_VS.TREATMENT_END_TYPE_CODE = hIS_TREATMENT_END_TYPE.TREATMENT_END_TYPE_CODE;
                        hXT_BENH_NHAN_VS.TREATMENT_END_TYPE_NAME = hIS_TREATMENT_END_TYPE.TREATMENT_END_TYPE_NAME;
                    }
                    if (IsNotNull(nextDepartment))
                    {
                        if (!IsNotNull(hIS_TREATMENT_END_TYPE) && !viewByTreatmentId2.Exists((V_HIS_PATIENT_TYPE_ALTER o) => o.DEPARTMENT_TRAN_ID == nextDepartment.ID))
                        {
                            hXT_BENH_NHAN_VS.TREATMENT_END_TYPE_CODE = "VV";
                            hXT_BENH_NHAN_VS.TREATMENT_END_TYPE_NAME = "Vào viện";
                        }
                        else
                        {
                            hXT_BENH_NHAN_VS.TREATMENT_END_TYPE_CODE = "CK";
                            hXT_BENH_NHAN_VS.TREATMENT_END_TYPE_NAME = "Chuyển khoa";
                        }
                    }
                    List<HXT_DICH_VU_VS> source = (List<HXT_DICH_VU_VS>)(hXT_BENH_NHAN_VS.HXT_DICH_VU_VS = dichvu.Value.ToList());
                    hXT_BENH_NHAN_VS.TOTAL_HEIN_PRICE = source.Sum((HXT_DICH_VU_VS s) => s.TOTAL_HEIN_PRICE.GetValueOrDefault());
                    hXT_BENH_NHAN_VS.TOTAL_OTHER_SOURCE_PRICE = source.Sum((HXT_DICH_VU_VS s) => s.TOTAL_OTHER_SOURCE_PRICE.GetValueOrDefault());
                    hXT_BENH_NHAN_VS.TOTAL_PATIENT_PRICE = source.Sum((HXT_DICH_VU_VS s) => s.TOTAL_PATIENT_PRICE.GetValueOrDefault());
                    hXT_BENH_NHAN_VS.TOTAL_PATIENT_PRICE_BHYT = source.Sum((HXT_DICH_VU_VS s) => s.TOTAL_PATIENT_PRICE_BHYT.GetValueOrDefault());
                    hXT_BENH_NHAN_VS.TOTAL_PRICE = source.Sum((HXT_DICH_VU_VS s) => s.TOTAL_PRICE.GetValueOrDefault());
                    hXT_BENH_NHAN_VS.BRANCH_MEDI_ORG_CODE = ((hIS_BRANCH != null) ? hIS_BRANCH.HEIN_MEDI_ORG_CODE : "");
                    hXT_BENH_NHAN_VS.END_DEPARTMENT_CODE = hisTreatment.END_BHYT_CODE;
                    if (hisTreatment.TREATMENT_RESULT_ID == 1)
                    {
                        hXT_BENH_NHAN_VS.KET_QUA_DTRI = "1";
                    }
                    else if (hisTreatment.TREATMENT_RESULT_ID == 2)
                    {
                        hXT_BENH_NHAN_VS.KET_QUA_DTRI = "2";
                    }
                    else if (hisTreatment.TREATMENT_RESULT_ID == 3)
                    {
                        hXT_BENH_NHAN_VS.KET_QUA_DTRI = "3";
                    }
                    else if (hisTreatment.TREATMENT_RESULT_ID == 4)
                    {
                        hXT_BENH_NHAN_VS.KET_QUA_DTRI = "4";
                    }
                    else if (hisTreatment.TREATMENT_RESULT_ID == 5)
                    {
                        hXT_BENH_NHAN_VS.KET_QUA_DTRI = "5";
                    }
                    listBenhNhan.Add(hXT_BENH_NHAN_VS);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Công khám thuộc khoa nào xử lý thì được tính cho khoa đó
        /// Thuốc/vật tư do phòng khám (phòng xử lý công khám) kê sẽ được tính cho khoa của phòng khám đó
        /// Với các thuốc/vật tư phát sinh khi thực hiện CLS sẽ được tính cho khoa chỉ định dịch vụ CLS đó.
        /// Các dịch vụ còn lại do khoa nào chỉ định thì được tính cho khoa đó.
        /// </summary>
        /// <param name="listSereServ"></param>
        /// <param name="dicDisploma"></param>
        /// <param name="dichvus"></param>
        private void ProcessDataSereServ(HIS_TREATMENT data, Dictionary<string, string> dicDisploma, ref Dictionary<long, List<HXT_DICH_VU_VS>> dicDepartmentDetail)
        {
            try
            {
                List<V_HIS_SERE_SERV_2> listSereServ = new HisSereServ.HisSereServGet().GetView2ByTreatmentId(data.ID);
                if (IsNotNullOrEmpty(listSereServ))
                {
                    listSereServ = listSereServ.Where(o =>
                            o.PRICE > 0 &&
                            o.AMOUNT > 0 &&
                            o.IS_EXPEND != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE &&
                            o.IS_NO_EXECUTE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).ToList();

                    if (!IsNotNullOrEmpty(listSereServ))
                    {
                        return;
                    }

                    List<V_HIS_BED_LOG> bedLogs = new HisBedLog.HisBedLogGet().GetViewByTreatmentId(data.ID);

                    List<long> ekipIds = listSereServ.Select(s => s.EKIP_ID ?? 0).Distinct().ToList();
                    List<HIS_EKIP_USER> hisEkipUsers = new HisEkipUser.HisEkipUserGet().GetByEkipIds(ekipIds);
                    List<HIS_SERVICE_REQ> listServiceReq = new HisServiceReq.HisServiceReqGet().GetByTreatmentId(data.ID);

                    Dictionary<long, List<V_HIS_SERE_SERV_2>> dicChildSereServ = new Dictionary<long, List<V_HIS_SERE_SERV_2>>();
                    foreach (var hisSereServ in listSereServ)
                    {
                        if (hisSereServ.PARENT_ID.HasValue)
                        {
                            if (!dicChildSereServ.ContainsKey(hisSereServ.PARENT_ID.Value))
                                dicChildSereServ[hisSereServ.PARENT_ID.Value] = new List<V_HIS_SERE_SERV_2>();
                            dicChildSereServ[hisSereServ.PARENT_ID.Value].Add(hisSereServ);
                        }
                    }

                    var listHighTech = listSereServ.Where(o => dicChildSereServ.ContainsKey(o.ID)).OrderBy(b => b.INTRUCTION_TIME).ToList();
                    Dictionary<long, string> dicHighTech = new Dictionary<long, string>();

                    List<HIS_ICD> icdNds = HisIcdCFG.DATA.Where(o => o.IS_HEIN_NDS == 1).ToList();

                    foreach (var sereServ in listSereServ)
                    {
                        long departmentId = 0;

                        ProcessGetDepartment(sereServ, listServiceReq, ref departmentId);

                        if (departmentId == 0)
                        {
                            continue;
                        }

                        if (!dicDepartmentDetail.ContainsKey(departmentId))
                        {
                            dicDepartmentDetail[departmentId] = new List<HXT_DICH_VU_VS>();
                        }

                        HXT_DICH_VU_VS dv = new HXT_DICH_VU_VS();
                        dv.AMOUNT = sereServ.AMOUNT;
                        dv.HEIN_SERVICE_BHYT_CODE = sereServ.TDL_HEIN_SERVICE_BHYT_CODE;
                        dv.HEIN_SERVICE_BHYT_NAME = sereServ.TDL_HEIN_SERVICE_BHYT_NAME;
                        dv.HST_BHYT_CODE = sereServ.TDL_HST_BHYT_CODE;
                        dv.INTRUCTION_TIME = sereServ.TDL_INTRUCTION_TIME;
                        dv.SERVICE_CODE = sereServ.TDL_SERVICE_CODE;
                        dv.SERVICE_NAME = sereServ.TDL_SERVICE_NAME;
                        dv.SERVICE_UNIT_NAME = sereServ.SERVICE_UNIT_NAME;

                        decimal t = 0;
                        if (sereServ.HEIN_LIMIT_PRICE.HasValue)
                        {
                            t = Math.Round(sereServ.HEIN_LIMIT_PRICE.Value / (sereServ.ORIGINAL_PRICE * (1 + sereServ.VAT_RATIO)), 2);
                        }
                        else if (sereServ.LIMIT_PRICE.HasValue)
                        {
                            t = Math.Round(sereServ.LIMIT_PRICE.Value / (sereServ.ORIGINAL_PRICE * (1 + sereServ.VAT_RATIO)), 2);
                        }
                        else
                        {
                            t = Math.Round(sereServ.PRICE / sereServ.ORIGINAL_PRICE, 2);
                        }

                        if (sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC
                            || sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT)
                        {
                            dv.HEIN_RATIO = t;
                            dv.SERVICE_RATIO = 1;
                        }
                        else
                        {
                            dv.HEIN_RATIO = 1;
                            dv.SERVICE_RATIO = t;
                        }

                        List<String> lstMaBacSi = new List<string>();
                        if (sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC)
                        {
                            if (!String.IsNullOrWhiteSpace(sereServ.REQUEST_LOGINNAME) && dicDisploma.ContainsKey(sereServ.REQUEST_LOGINNAME))
                            {
                                lstMaBacSi.Add(dicDisploma[sereServ.REQUEST_LOGINNAME]);
                            }
                        }
                        else if (sereServ.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G && sereServ.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC)
                        {
                            if (sereServ.EKIP_ID.HasValue && hisEkipUsers.Exists(o => o.EKIP_ID == sereServ.EKIP_ID.Value))
                            {
                                List<HIS_EKIP_USER> listEkipUsers = hisEkipUsers.Where(o => o.EKIP_ID == sereServ.EKIP_ID.Value).ToList();
                                foreach (var ekipUser in listEkipUsers)
                                {
                                    if (!String.IsNullOrWhiteSpace(ekipUser.LOGINNAME) && dicDisploma.ContainsKey(ekipUser.LOGINNAME))
                                    {
                                        lstMaBacSi.Add(dicDisploma[ekipUser.LOGINNAME]);
                                    }
                                }
                            }
                            else
                            {
                                if (!String.IsNullOrWhiteSpace(sereServ.REQUEST_LOGINNAME) && dicDisploma.ContainsKey(sereServ.REQUEST_LOGINNAME))
                                {
                                    lstMaBacSi.Add(dicDisploma[sereServ.REQUEST_LOGINNAME]);
                                }

                                if (!String.IsNullOrWhiteSpace(sereServ.EXECUTE_LOGINNAME) && dicDisploma.ContainsKey(sereServ.EXECUTE_LOGINNAME))
                                {
                                    lstMaBacSi.Add(dicDisploma[sereServ.EXECUTE_LOGINNAME]);
                                }
                            }
                        }
                        if (IsNotNullOrEmpty(lstMaBacSi))
                        {
                            dv.DIPLOMA = string.Join(";", lstMaBacSi.Distinct().ToList());
                        }

                        V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == sereServ.SERVICE_ID);
                        if (IsNotNull(service))
                        {
                            if (service.PARENT_ID.HasValue)
                            {
                                V_HIS_SERVICE parent = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == service.PARENT_ID.Value);
                                if (IsNotNull(parent))
                                {
                                    dv.PARENT_SERVICE_CODE = parent.SERVICE_CODE;
                                    dv.PARENT_SERVICE_NAME = parent.SERVICE_NAME;
                                }
                            }

                            if (service.DIIM_TYPE_ID.HasValue)
                            {
                                dv.SERVICE_TYPE_GROUP_NAME = service.DIIM_TYPE_NAME;
                            }
                            else if (service.FUEX_TYPE_ID.HasValue)
                            {
                                dv.SERVICE_TYPE_GROUP_NAME = service.FUEX_TYPE_NAME;
                            }
                            else if (service.TEST_TYPE_ID.HasValue)
                            {
                                dv.SERVICE_TYPE_GROUP_NAME = service.TEST_TYPE_NAME;
                            }

                            dv.SERVICE_TYPE_CODE = service.SERVICE_TYPE_CODE;
                            dv.SERVICE_TYPE_NAME = service.SERVICE_TYPE_NAME;
                        }

                        HIS_SERVICE_CONDITION serviceCondition = HisServiceConditionCFG.DATA.FirstOrDefault(o => o.ID == sereServ.SERVICE_CONDITION_ID);
                        if (IsNotNull(serviceCondition))
                        {
                            dv.SERVICE_CONDITION_CODE = serviceCondition.SERVICE_CONDITION_CODE;
                        }

                        HIS_PACKAGE package = HisPackageCFG.DATA.FirstOrDefault(o => o.ID == sereServ.PACKAGE_ID);
                        if (IsNotNull(package))
                        {
                            dv.PACKAGE_CODE = package.PACKAGE_CODE;
                        }

                        dv.PRICE = sereServ.VIR_PRICE ?? 0;
                        dv.ORIGINAL_PRICE = sereServ.ORIGINAL_PRICE;
                        dv.TOTAL_HEIN_PRICE = sereServ.VIR_TOTAL_HEIN_PRICE;
                        dv.TOTAL_OTHER_SOURCE_PRICE = (sereServ.OTHER_SOURCE_PRICE ?? 0) * (sereServ.AMOUNT);
                        dv.TOTAL_PATIENT_PRICE = sereServ.VIR_TOTAL_PATIENT_PRICE;
                        dv.TOTAL_PATIENT_PRICE_BHYT = sereServ.VIR_TOTAL_PATIENT_PRICE_BHYT;
                        dv.TOTAL_PRICE = sereServ.VIR_TOTAL_PRICE;

                        dv.DEPARTMENT_BHYT_CODE = sereServ.REQUEST_BHYT_CODE;
                        if (sereServ.PARENT_ID.HasValue)
                        {
                            //Thêm điều kiện "phòng chỉ định" phải cùng "phòng xử lý" của dịch vụ cha (KTC hoặc PTTT)
                            var parent = listHighTech.FirstOrDefault(o => o.ID == sereServ.PARENT_ID.Value);
                            if (parent != null)
                            {
                                if (parent.TDL_EXECUTE_DEPARTMENT_ID == sereServ.TDL_REQUEST_DEPARTMENT_ID)
                                {
                                    dv.DEPARTMENT_BHYT_CODE = parent.REQUEST_BHYT_CODE ?? "";
                                    dv.HEIN_PARENT_CODE = parent.TDL_HEIN_SERVICE_BHYT_CODE ?? "";
                                    dv.HEIN_PARENT_NAME = parent.TDL_HEIN_SERVICE_BHYT_NAME ?? "";
                                    if (!dicHighTech.ContainsKey(sereServ.PARENT_ID.Value))
                                    {
                                        dicHighTech[sereServ.PARENT_ID.Value] = "G" + (dicHighTech.Count + 1);
                                    }

                                    dv.GOI_VTYT = dicHighTech[sereServ.PARENT_ID.Value];
                                }
                            }
                        }


                        dv.CONCENTRA = sereServ.CONCENTRA;
                        dv.MEDICINE_USE_FORM_CODE = sereServ.MEDICINE_USE_FORM_CODE;
                        dv.TUTORIAL = sereServ.TUTORIAL;
                        dv.FINISH_TIME = sereServ.END_TIME ?? sereServ.FINISH_TIME;
                        dv.ICD_CODE = sereServ.ICD_CODE;
                        dv.ACTIVE_INGR_BHYT_CODE = sereServ.ACTIVE_INGR_BHYT_CODE;
                        dv.REGISTER_NUMBER = sereServ.MEDICINE_REGISTER_NUMBER;
                        dv.HEIN_LIMIT_PRICE = sereServ.HEIN_LIMIT_PRICE;
                        dv.BHYT_RATIO = sereServ.HEIN_RATIO;

                        if (sereServ.MEDICINE_ID.HasValue)
                        {
                            dv.BID_NUMBER = sereServ.MEDICINE_BID_NUMBER;
                            dv.BID_YEAR = sereServ.MEDICINE_BID_YEAR;
                            dv.BID_PACKAGE_CODE = sereServ.MEDICINE_BID_PACKAGE_CODE;
                            dv.BID_GROUP_CODE = sereServ.MEDICINE_BID_GROUP_CODE;
                        }
                        else if (sereServ.MATERIAL_ID.HasValue)
                        {
                            dv.BID_NUMBER = sereServ.MATERIAL_BID_NUMBER;
                            dv.BID_YEAR = sereServ.MATERIAL_BID_YEAR;
                            dv.BID_PACKAGE_CODE = sereServ.MATERIAL_BID_PACKAGE_CODE;
                            dv.BID_GROUP_CODE = sereServ.MATERIAL_BID_GROUP_CODE;
                        }

                        string maGiuong = "";
                        if (sereServ.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_NGT ||
                            sereServ.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_NT ||
                            sereServ.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_BN ||
                            sereServ.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__GI_L)
                        {
                            maGiuong = ".";
                            if (bedLogs != null && bedLogs.Count > 0)
                            {
                                var bedlog = bedLogs.Where(o => o.SERVICE_REQ_ID.HasValue && o.SERVICE_REQ_ID.Value == sereServ.SERVICE_REQ_ID && o.BED_SERVICE_TYPE_ID == sereServ.SERVICE_ID && o.SHARE_COUNT == sereServ.SHARE_COUNT).ToList();

                                //nếu không có service_req_id thì tìm theo thời gian y lệnh
                                if (bedlog == null || bedlog.Count <= 0)
                                {
                                    bedlog = bedLogs.Where(o => o.ID == sereServ.BED_LOG_ID).ToList();
                                }

                                //nếu không có service_req_id thì tìm theo thời gian y lệnh
                                if (bedlog == null || bedlog.Count <= 0)
                                {
                                    bedlog = bedLogs.Where(o => o.BED_SERVICE_TYPE_ID == sereServ.SERVICE_ID && o.SHARE_COUNT == sereServ.SHARE_COUNT && o.START_TIME <= sereServ.TDL_INTRUCTION_TIME && (o.FINISH_TIME.HasValue && o.FINISH_TIME.Value >= sereServ.TDL_INTRUCTION_TIME)).ToList();
                                }

                                if (bedlog != null && bedlog.Count > 0)
                                {
                                    List<string> bedCodes = bedlog.Select(s => s.BED_CODE).Distinct().ToList();
                                    maGiuong = String.Join(";", bedCodes);
                                }
                            }
                        }

                        dv.BED_CODE = maGiuong;

                        if (CheckBhytNsd(HisIcdCFG.ListIcdCode_Nds, HisIcdCFG.ListIcdCode_Nds_Te, sereServ.ICD_CODE, sereServ.HEIN_CARD_NUMBER, service, icdNds))
                        {
                            dv.TOTAL_OUT_DS = sereServ.VIR_TOTAL_HEIN_PRICE;
                        }
                        else
                        {
                            dv.TOTAL_OUT_DS = 0;
                        }

                        dicDepartmentDetail[departmentId].Add(dv);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Công khám thuộc khoa nào xử lý thì được tính cho khoa đó
        /// Thuốc/vật tư do phòng khám (phòng xử lý công khám) kê sẽ được tính cho khoa của phòng khám đó
        /// Với các thuốc/vật tư phát sinh khi thực hiện CLS sẽ được tính cho khoa chỉ định dịch vụ CLS đó.
        /// Các dịch vụ còn lại do khoa nào chỉ định thì được tính cho khoa đó.
        /// </summary>
        /// <param name="sereServ"></param>
        /// <param name="listServiceReq"></param>
        /// <param name="departmentId"></param>
        private void ProcessGetDepartment(V_HIS_SERE_SERV_2 sereServ, List<HIS_SERVICE_REQ> listServiceReq, ref long departmentId)
        {
            try
            {
                departmentId = sereServ.TDL_REQUEST_DEPARTMENT_ID;

                if (sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH)
                {
                    departmentId = sereServ.TDL_EXECUTE_DEPARTMENT_ID;
                }
                else if (sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC || sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT || sereServ.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU)
                {
                    HIS_SERVICE_REQ serviceReq = listServiceReq.FirstOrDefault(o => o.ID == sereServ.SERVICE_REQ_ID);
                    if (IsNotNull(serviceReq) && serviceReq.PARENT_ID.HasValue)
                    {
                        HIS_SERVICE_REQ parent = listServiceReq.FirstOrDefault(o => o.ID == serviceReq.PARENT_ID.Value);
                        if (IsNotNull(parent) && parent.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                        {
                            departmentId = parent.REQUEST_DEPARTMENT_ID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool ProcessLogin(string uri, string loginame, string password)
        {
            if (ApiConsumerStore.hxtConsumerWrapper == null || !ApiConsumerStore.hxtConsumerWrapper.LoginSuccess)
            {
                ApiConsumerStore.hxtConsumerWrapper = new ApiConsumerWrapper(true, MOS.UTILITY.Constant.APPLICATION_CODE, uri,
                              ConfigurationManager.AppSettings["Inventec.AcsConsumer.Base.Uri"],
                              loginame, password);
                ApiConsumerStore.hxtConsumerWrapper.UseRegistry(false);
            }

            if (!ApiConsumerStore.hxtConsumerWrapper.LoginSuccess)
            {
                //vCong 62522: dang nhap he thong HXT that bai (tai khoan trong SYNC_XML_FPT_OPTION hoac khong ket noi duoc)
                this.SetError(IntegrationErrorMessage.LoginError(PARTNER, "Đăng nhập không thành công với tài khoản cấu hình (MOS.HIS_HEIN_APPROVAL.SYNC_XML_FPT_OPTION: địa chỉ|tài khoản|mật khẩu), địa chỉ " + uri));
            }
            return ApiConsumerStore.hxtConsumerWrapper.LoginSuccess;
        }

        private bool ProcessConfigData(string config, ref string uri, ref string loginame, ref string password)
        {
            string[] split = config.Split('|');
            uri = split[0].Trim();
            loginame = split[1].Trim();
            password = split[2].Trim();
            return true;
        }

        private bool CheckBhytNsd(List<string> listIcdCode, List<string> listIcdCodeTe, string icdCode, string heinCardNumber, V_HIS_SERVICE service, List<HIS_ICD> icdNds)
        {
            var result = false;
            try
            {
                if (!String.IsNullOrWhiteSpace(heinCardNumber) &&
                    (heinCardNumber.Substring(0, 2).Equals("CA") ||
                    heinCardNumber.Substring(0, 2).Equals("CY") ||
                    heinCardNumber.Substring(0, 2).Equals("QN")))
                {
                    return true;
                }

                if ((listIcdCode == null || listIcdCode.Count == 0) && (listIcdCodeTe == null || listIcdCodeTe.Count == 0) && (icdNds == null || icdNds.Count == 0))
                {
                    return result;
                }

                if (service != null && service.IS_OUT_OF_DRG == 1 && !string.IsNullOrEmpty(icdCode))
                {
                    if (listIcdCode == null || listIcdCode.Count == 0)
                    {
                        listIcdCode = new List<string>();
                    }

                    if (listIcdCodeTe == null || listIcdCodeTe.Count == 0)
                    {
                        listIcdCodeTe = new List<string>();
                    }

                    if (icdNds == null || icdNds.Count == 0)
                    {
                        icdNds = new List<HIS_ICD>();
                    }

                    if ((listIcdCode.Contains(icdCode) || icdNds.Exists(o => o.ICD_CODE == icdCode)))
                        result = true;
                    else if (!String.IsNullOrWhiteSpace(heinCardNumber) && heinCardNumber.Substring(0, 2).Equals("TE") && (listIcdCodeTe.Contains(icdCode.Substring(0, 3)) || icdNds.Exists(o => o.ICD_CODE == icdCode)))
                        result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        class TreatmentResultBhytCFG
        {
            public const string Khoi = "1"; //khỏi
            public const string Do = "2"; //đỡ
            public const string KhongThayDoi = "3"; //không thay đổi
            public const string NangHon = "4"; //nặng hơn
            public const string TuVong = "5"; //tử vong
        }
    }
}
