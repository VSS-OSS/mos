using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisPriorityType;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common.Create;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisExpMest.Common.GetNumOrder;

namespace MOS.MANAGER.HisExpMest.AggrExam.ByTreatAndStock
{
    class HisExpMestAggrExamByTreatAndStock : BusinessBase
    {
        private HisExpMestCreate hisExpMestCreate;
        private List<HIS_EXP_MEST> lstExpMestRecentCreate = new List<HIS_EXP_MEST>();
        internal HisExpMestAggrExamByTreatAndStock()
            : base()
        {
            this.Init();
        }

        internal HisExpMestAggrExamByTreatAndStock(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMestCreate = new HisExpMestCreate(param);
        }

        internal bool Run(AggrExamByTreatAndStockSDO data, ref List<V_HIS_EXP_MEST> resultData)
        {
            bool result = false;
            try
            {
                HIS_TREATMENT treatment = null;
                List<HIS_EXP_MEST> children = null;
                bool valid = true;
                List<HIS_EXP_MEST> lstResultData = new List<HIS_EXP_MEST>();
                HisTreatmentCheck checker = new HisTreatmentCheck(param);
                HisExpMestAggrExamByTreatAndStockCheck commonChecker = new HisExpMestAggrExamByTreatAndStockCheck(param);
                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && commonChecker.IsValidTreatmentCode(data.TreatmentCode, ref treatment);
                valid = valid && commonChecker.IsPause(treatment);
                //valid = valid && checker.IsExamType(treatment);
                valid = valid && commonChecker.IsValidExpMest(treatment, data.MediStockId, ref children);
                valid = valid && commonChecker.IsPrescriptionSigned(treatment, children);
                if (valid)
                {
                    if (HisExpMestCFG.AGGR_EXAM_BY_TREATMENT_OPTION == HisExpMestCFG.AggrExamByTreatmentOption.OPTION1)
                    {
                        HIS_EXP_MEST aggr = children.FirstOrDefault(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK || o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL);
                        if (aggr != null)
                        {
                            lstResultData.Add(aggr);
                        }
                        else
                        {
                            // loc lai children lay ra cac don chua xuat
                            children = children.Where(o => o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REJECT).ToList();

                            HisPriorityTypeFilterQuery filter = new HisPriorityTypeFilterQuery();
                            filter.IS_FOR_PRESCRIPTION = true;
                            List<HIS_PRIORITY_TYPE> pTypes = new HisPriorityTypeGet().Get(filter);

                            // Tao don tong hop phong kham moi
                            HIS_EXP_MEST expMest = new HIS_EXP_MEST();
                            expMest.MEDI_STOCK_ID = data.MediStockId;
                            expMest.TDL_TREATMENT_ID = treatment.ID;
                            expMest.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                            expMest.TDL_PATIENT_ADDRESS = treatment.TDL_PATIENT_ADDRESS;
                            expMest.TDL_PATIENT_CODE = treatment.TDL_PATIENT_CODE;
                            expMest.TDL_PATIENT_DOB = treatment.TDL_PATIENT_DOB;
                            expMest.TDL_PATIENT_FIRST_NAME = treatment.TDL_PATIENT_FIRST_NAME;
                            expMest.TDL_PATIENT_GENDER_ID = treatment.TDL_PATIENT_GENDER_ID;
                            expMest.TDL_PATIENT_GENDER_NAME = treatment.TDL_PATIENT_GENDER_NAME;
                            expMest.TDL_PATIENT_ID = treatment.PATIENT_ID;
                            expMest.TDL_PATIENT_IS_HAS_NOT_DAY_DOB = treatment.TDL_PATIENT_IS_HAS_NOT_DAY_DOB;
                            expMest.TDL_PATIENT_LAST_NAME = treatment.TDL_PATIENT_LAST_NAME;
                            expMest.TDL_PATIENT_NAME = treatment.TDL_PATIENT_NAME;
                            expMest.TDL_PATIENT_TYPE_ID = treatment.TDL_PATIENT_TYPE_ID;
                            expMest.TDL_HEIN_CARD_NUMBER = treatment.TDL_HEIN_CARD_NUMBER;
                            expMest.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST;
                            if (children.Exists(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT))
                            {
                                expMest.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL;
                            }
                            else
                                expMest.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK;
                            expMest.EXP_MEST_REASON_ID = children.OrderBy(o => o.ID).FirstOrDefault().EXP_MEST_REASON_ID;
                            // Lay thong tin uu tien
                            HIS_EXP_MEST priority = IsNotNullOrEmpty(children) ? children.FirstOrDefault(o => o.PRIORITY.HasValue) : null;
                            if (priority != null)
                            {
                                expMest.PRIORITY = priority.PRIORITY;
                            }
                            if (IsNotNullOrEmpty(pTypes))
                            {
                                var dob = expMest.TDL_PATIENT_DOB.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(expMest.TDL_PATIENT_DOB.Value) : null;
                                long? patientAge = dob.HasValue ? (long?)(DateTime.Today.Year - dob.Value.Year) : null;
                                pTypes = pTypes.Where(o =>
                                        (o.AGE_FROM == null || o.AGE_FROM <= patientAge)
                                        && (o.AGE_TO == null || o.AGE_TO >= patientAge)
                                        && (String.IsNullOrEmpty(o.BHYT_PREFIXS) || (!String.IsNullOrEmpty(o.BHYT_PREFIXS) && StartIn(o.BHYT_PREFIXS, expMest.TDL_HEIN_CARD_NUMBER)))
                                        && ((o.AGE_FROM.HasValue && o.AGE_FROM > 0) || (o.AGE_TO.HasValue && o.AGE_TO > 0) || (!String.IsNullOrEmpty(o.BHYT_PREFIXS)))
                                        ).ToList();
                                if (IsNotNullOrEmpty(pTypes))
                                {
                                    expMest.PRIORITY = Constant.IS_TRUE;
                                }
                            }
                            HIS_EXP_MEST priorityType = IsNotNullOrEmpty(children) ? children.FirstOrDefault(o => o.PRIORITY_TYPE_ID.HasValue) : null;
                            if (priorityType != null)
                            {
                                expMest.PRIORITY_TYPE_ID = priorityType.PRIORITY_TYPE_ID;
                            }

                            var stock = HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == data.MediStockId);
                            if (stock != null)
                            {
                                expMest.REQ_ROOM_ID = stock.ROOM_ID;
                            }

                            if (!this.hisExpMestCreate.Create(expMest))
                            {
                                throw new Exception("Tao phieu tong hop kham that bai. Ket thuc nghiep vu");
                            }

                            List<string> sqls = new List<string>();
                            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                            //update exp_mest con
                            string sqlExpMest = "UPDATE HIS_EXP_MEST SET AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID) + ", TDL_AGGR_EXP_MEST_CODE = :" + SqlBind.AddP(sqlParams, expMest.EXP_MEST_CODE) + " WHERE " + SqlBind.AddIn(sqlParams, "ID", children.Select(o => o.ID).ToList());
                            sqls.Add(sqlExpMest);

                            //update exp_mest_medicine
                            string sqlMedicine = "UPDATE HIS_EXP_MEST_MEDICINE SET TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID) + " WHERE " + SqlBind.AddIn(sqlParams, "EXP_MEST_ID", children.Select(o => o.ID).ToList());
                            sqls.Add(sqlMedicine);

                            //update exp_mest_material
                            string sqlMaterial = "UPDATE HIS_EXP_MEST_MATERIAL SET TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID) + " WHERE " + SqlBind.AddIn(sqlParams, "EXP_MEST_ID", children.Select(o => o.ID).ToList());
                            sqls.Add(sqlMaterial);

                            if (IsNotNullOrEmpty(sqls))
                            {
                                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                                {
                                    throw new Exception("Update child exp mest that bai. Rollback du lieu");
                                }
                            }
                            lstResultData.Add(expMest);
                        }

                        // Nhat ky tac dong
                        Dictionary<HIS_EXP_MEST, List<HIS_EXP_MEST>> dicExpMestAggr = new Dictionary<HIS_EXP_MEST, List<HIS_EXP_MEST>>();
                        dicExpMestAggr.Add(lstResultData.FirstOrDefault(), children);
                        resultData = new HisExpMestGet().GetViewByIds(lstResultData.Select(o => o.ID).ToList());
                        HisAggrExpMestLog.Run(dicExpMestAggr, LibraryEventLog.EventLog.Enum.HisExpMest_TongHopDonPhongKham);
                    }
                    else if (!AggrExamByTreatment(data, children, treatment, ref resultData))
                    {
                        throw new Exception("AggrExamByTreatment exp mest that bai. Rollback du lieu");
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.RollBack();
                result = false;
            }
            return result;
        }

        private bool StartIn(string BHYT_PREFIXS, string heincardnumber)
        {
            bool valid = false;
            try
            {
                List<string> checkData = null;
                if (!String.IsNullOrEmpty(BHYT_PREFIXS) && !String.IsNullOrEmpty(heincardnumber))
                {
                    var arrPrefixs = BHYT_PREFIXS.Split(new string[] { ",", ";" }, StringSplitOptions.RemoveEmptyEntries);
                    if (arrPrefixs != null && arrPrefixs.Count() > 0)
                    {
                        checkData = arrPrefixs.ToList().Where(o => heincardnumber.StartsWith(o)).ToList();
                        valid = (checkData != null && checkData.Count > 0) ? true : false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return valid;
        }

        private bool AggrExamByTreatment(AggrExamByTreatAndStockSDO data, List<HIS_EXP_MEST> lstChildrens, HIS_TREATMENT treatment, ref List<V_HIS_EXP_MEST> expMestMediStock)
        {
            bool result = true;
            try
            {
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                List<HIS_EXP_MEST> lstResultData = new List<HIS_EXP_MEST>();

                Dictionary<long, List<HIS_EXP_MEST>> dicMediStock = lstChildrens.GroupBy(o => o.MEDI_STOCK_ID).ToDictionary(g => g.Key, g => g.ToList());
                Dictionary<HIS_EXP_MEST, List<HIS_EXP_MEST>> dicResult = new Dictionary<HIS_EXP_MEST, List<HIS_EXP_MEST>>();
                Dictionary<AreaOrderInfo, List<long>> dicArea = new Dictionary<AreaOrderInfo, List<long>>();
                foreach (var item in dicMediStock)
                {
                    HIS_EXP_MEST resultData = new HIS_EXP_MEST();
                    HIS_EXP_MEST aggr = item.Value.FirstOrDefault(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK || o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL);
                    if (aggr != null)
                    {
                        resultData = aggr;
                        lstResultData.Add(resultData);
                        V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == aggr.REQ_ROOM_ID);
                        if (room != null)
                        {
                            string date = DateTime.Now.ToString("ddMMyy");
                            long areaId = room.AREA_ID.HasValue ? room.AREA_ID.Value : Constant.IS_FALSE;
                            var existKey = dicArea.Keys.FirstOrDefault(k => k.AreaId == areaId);
                            if (existKey == null)
                            {
                                var newKey = new AreaOrderInfo
                                {
                                    AreaId = areaId,
                                    NumOrder = aggr.NUM_ORDER.Value
                                };
                                dicArea[newKey] = new List<long> { room.ID };
                            }
                            else
                            {
                                if (!dicArea[existKey].Contains(room.ID))
                                {
                                    dicArea[existKey].Add(room.ID);
                                }
                            }
                        }
                    }
                    else
                    {
                        // loc lai children lay ra cac don chua xuat
                        List<HIS_EXP_MEST> children = item.Value.Where(o => o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REJECT).ToList();
                        if (!IsNotNullOrEmpty(children))
                        {
                            continue;
                        }
                        HisPriorityTypeFilterQuery filter = new HisPriorityTypeFilterQuery();
                        filter.IS_FOR_PRESCRIPTION = true;
                        List<HIS_PRIORITY_TYPE> pTypes = new HisPriorityTypeGet().Get(filter);
                        // Tao don tong hop phong kham moi
                        resultData.MEDI_STOCK_ID = item.Key;
                        resultData.TDL_TREATMENT_ID = treatment.ID;
                        resultData.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                        resultData.TDL_PATIENT_ADDRESS = treatment.TDL_PATIENT_ADDRESS;
                        resultData.TDL_PATIENT_CODE = treatment.TDL_PATIENT_CODE;
                        resultData.TDL_PATIENT_DOB = treatment.TDL_PATIENT_DOB;
                        resultData.TDL_PATIENT_FIRST_NAME = treatment.TDL_PATIENT_FIRST_NAME;
                        resultData.TDL_PATIENT_GENDER_ID = treatment.TDL_PATIENT_GENDER_ID;
                        resultData.TDL_PATIENT_GENDER_NAME = treatment.TDL_PATIENT_GENDER_NAME;
                        resultData.TDL_PATIENT_ID = treatment.PATIENT_ID;
                        resultData.TDL_PATIENT_IS_HAS_NOT_DAY_DOB = treatment.TDL_PATIENT_IS_HAS_NOT_DAY_DOB;
                        resultData.TDL_PATIENT_LAST_NAME = treatment.TDL_PATIENT_LAST_NAME;
                        resultData.TDL_PATIENT_NAME = treatment.TDL_PATIENT_NAME;
                        resultData.TDL_PATIENT_TYPE_ID = treatment.TDL_PATIENT_TYPE_ID;
                        resultData.TDL_HEIN_CARD_NUMBER = treatment.TDL_HEIN_CARD_NUMBER;
                        resultData.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST;
                        if (children.Exists(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT))
                        {
                            resultData.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL;
                        }
                        else
                            resultData.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK;
                        resultData.EXP_MEST_REASON_ID = children.OrderBy(o => o.ID).FirstOrDefault().EXP_MEST_REASON_ID;
                        // Lay thong tin uu tien
                        HIS_EXP_MEST priority = IsNotNullOrEmpty(children) ? children.FirstOrDefault(o => o.PRIORITY.HasValue) : null;
                        if (priority != null)
                        {
                            resultData.PRIORITY = priority.PRIORITY;
                        }
                        if (IsNotNullOrEmpty(pTypes))
                        {
                            var dob = resultData.TDL_PATIENT_DOB.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(resultData.TDL_PATIENT_DOB.Value) : null;
                            long? patientAge = dob.HasValue ? (long?)(DateTime.Today.Year - dob.Value.Year) : null;
                            pTypes = pTypes.Where(o =>
                                    (o.AGE_FROM == null || o.AGE_FROM <= patientAge)
                                    && (o.AGE_TO == null || o.AGE_TO >= patientAge)
                                    && (String.IsNullOrEmpty(o.BHYT_PREFIXS) || (!String.IsNullOrEmpty(o.BHYT_PREFIXS) && StartIn(o.BHYT_PREFIXS, resultData.TDL_HEIN_CARD_NUMBER)))
                                    && ((o.AGE_FROM.HasValue && o.AGE_FROM > 0) || (o.AGE_TO.HasValue && o.AGE_TO > 0) || (!String.IsNullOrEmpty(o.BHYT_PREFIXS)))
                                    ).ToList();
                            if (IsNotNullOrEmpty(pTypes))
                            {
                                resultData.PRIORITY = Constant.IS_TRUE;
                            }
                        }
                        HIS_EXP_MEST priorityType = IsNotNullOrEmpty(children) ? children.FirstOrDefault(o => o.PRIORITY_TYPE_ID.HasValue) : null;
                        if (priorityType != null)
                        {
                            resultData.PRIORITY_TYPE_ID = priorityType.PRIORITY_TYPE_ID;
                        }

                        var stock = HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == item.Key);
                        if (stock != null)
                        {
                            resultData.REQ_ROOM_ID = stock.ROOM_ID;
                            V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == stock.ROOM_ID);
                            if (room != null)
                            {
                                string date = DateTime.Now.ToString("ddMMyy");
                                long areaId = room.AREA_ID.HasValue ? room.AREA_ID.Value : Constant.IS_FALSE;
                                var existKey = dicArea.Keys.FirstOrDefault(k => k.AreaId == areaId);
                                if (existKey == null)
                                {
                                    //Viec 57983: dung lai STT cua don con neu co, chua co thi cap moi nhu truoc
                                    long? numOrder = IsNotNullOrEmpty(children)
                                        ? children.Where(o => o.NUM_ORDER.HasValue).Select(o => o.NUM_ORDER).Min()
                                        : null;
                                    if (!numOrder.HasValue)
                                    {
                                        numOrder = new HisExpMestGetNumOrder().GetNumOrder(new ExpMestGetNumOrderSDO(long.Parse(date), areaId));
                                    }
                                    if (numOrder.HasValue)
                                    {
                                        var newKey = new AreaOrderInfo
                                        {
                                            AreaId = areaId,
                                            NumOrder = numOrder.Value
                                        };
                                        dicArea[newKey] = new List<long> { room.ID };
                                        resultData.NUM_ORDER = numOrder;
                                    }
                                }
                                else
                                {
                                    if (!dicArea[existKey].Contains(room.ID))
                                    {
                                        dicArea[existKey].Add(room.ID);
                                    }
                                    resultData.NUM_ORDER = existKey.NumOrder;
                                }
                            }
                        }

                        //tao phieu tong hop
                        if (!this.hisExpMestCreate.Create(resultData))
                        {
                            throw new Exception("Tao phieu tong hop kham that bai. Ket thuc nghiep vu");
                        }
                        lstResultData.Add(resultData);
                        lstExpMestRecentCreate.Add(resultData);
                        dicResult.Add(resultData, children);

                        //update exp_mest con
                        string sqlExpMest = "UPDATE HIS_EXP_MEST SET AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, resultData.ID) + ", TDL_AGGR_EXP_MEST_CODE = :" + SqlBind.AddP(sqlParams, resultData.EXP_MEST_CODE) + " WHERE " + SqlBind.AddIn(sqlParams, "ID", children.Select(o => o.ID).ToList());
                        sqls.Add(sqlExpMest);

                        //update exp_mest_medicine
                        string sqlMedicine = "UPDATE HIS_EXP_MEST_MEDICINE SET TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, resultData.ID) + " WHERE " + SqlBind.AddIn(sqlParams, "EXP_MEST_ID", children.Select(o => o.ID).ToList());
                        sqls.Add(sqlMedicine);

                        //update exp_mest_material
                        string sqlMaterial = "UPDATE HIS_EXP_MEST_MATERIAL SET TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, resultData.ID) + " WHERE " + SqlBind.AddIn(sqlParams, "EXP_MEST_ID", children.Select(o => o.ID).ToList());
                        sqls.Add(sqlMaterial);
                    }
                }

                //sql chay cuoi tranh truong hop rollback
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    throw new Exception("Update child exp mest that bai. Rollback du lieu");
                }

                if (IsNotNullOrEmpty(dicArea) && IsNotNullOrEmpty(lstResultData))
                {
                    List<HIS_EXP_MEST> lstExpMestAreaResult = new List<HIS_EXP_MEST>();

                    foreach (var item in dicArea)
                    {
                        HIS_EXP_MEST exp = lstResultData.FirstOrDefault(o => item.Value.Contains(o.REQ_ROOM_ID));
                        if (exp != null) lstExpMestAreaResult.Add(exp);
                    }
                    if (IsNotNullOrEmpty(lstExpMestAreaResult))
                    {
                        expMestMediStock = new HisExpMestGet().GetViewByIds(lstExpMestAreaResult.Select(o => o.ID).ToList());
                    }
                }
                // Nhat ky tac dong
                HisAggrExpMestLog.Run(dicResult, LibraryEventLog.EventLog.Enum.HisExpMest_TongHopDonPhongKham);
                result = true;

            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }




        private void RollBack()
        {
            this.hisExpMestCreate.RollbackData();
            if (IsNotNullOrEmpty(this.lstExpMestRecentCreate))
            {
                if (!DAOWorker.HisExpMestDAO.TruncateList(this.lstExpMestRecentCreate))
                {
                    LogSystem.Warn("Rollback thong tin HisExpMest that bai. Can kiem tra lai log.");
                }
                this.lstExpMestRecentCreate = null;
            }
        }
    }
}

public class AreaOrderInfo
{
    public long AreaId { get; set; }
    public long NumOrder { get; set; }
}