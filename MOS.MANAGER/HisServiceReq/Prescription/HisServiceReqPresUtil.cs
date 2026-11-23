using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.Config.CFG;
using MOS.MANAGER.HisAntibioticNewReg;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Inventec.Common.DateTime;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisServiceReq.Prescription
{
    class HisServiceReqPresUtil : BusinessBase
    {

        internal HisServiceReqPresUtil()
            : base()
        {
        }

        internal HisServiceReqPresUtil(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Xu ly nghiep vu tu dong chuyen doi tuong thanh toan tu BHYT sang vien phi neu thuoc duoc ke da qua han thau
        /// </summary>
        /// <param name="expMestMedicines"></param>
        public bool ProcessAutoChangeBhytToHospitalFee(List<V_HIS_MEDICINE_2> choosenMedicines, List<HIS_MEDICINE_PATY> medicinePaties, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, HIS_EXP_MEST expMest)
        {
            return this.ProcessAutoChangeBhytToHospitalFee(choosenMedicines, medicinePaties, expMestMedicines, new List<HIS_EXP_MEST>() { expMest });
        }

        /// <summary>
        /// Xu ly nghiep vu tu dong chuyen doi tuong thanh toan tu BHYT sang vien phi neu thuoc duoc ke da qua han thau
        /// </summary>
        /// <param name="expMestMedicines"></param>
        public bool ProcessAutoChangeBhytToHospitalFee(List<V_HIS_MEDICINE_2> choosenMedicines, List<HIS_MEDICINE_PATY> medicinePaties, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, List<HIS_EXP_MEST> expMests)
        {
            if (HisServiceReqCFG.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED && IsNotNullOrEmpty(expMestMedicines))
            {
                List<HIS_EXP_MEST_MEDICINE> bhyts = expMestMedicines.Where(o => o.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT).ToList();

                if (IsNotNullOrEmpty(bhyts))
                {
                    foreach (HIS_EXP_MEST_MEDICINE exp in bhyts)
                    {
                        V_HIS_MEDICINE_2 medicine = choosenMedicines.Where(o => o.ID == exp.MEDICINE_ID).FirstOrDefault();
                        HIS_EXP_MEST expMest = expMests.Where(o => exp.EXP_MEST_ID.HasValue && exp.EXP_MEST_ID == o.ID).FirstOrDefault();

                        //Neu thuoc duoc ke co thong tin "han thau"
                        if (medicine.VALID_TO_TIME.HasValue && expMest != null && expMest.TDL_INTRUCTION_TIME.HasValue)
                        {
                            DateTime validToTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(medicine.VALID_TO_TIME.Value).Value;
                            DateTime instructionTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(expMest.TDL_INTRUCTION_TIME.Value).Value;

                            //Neu "han thau" da qua so ngay duoc thiet lap thi kiem tra xem thuoc do cho phep ban voi doi tuong vien phi ko
                            //- Neu co thi tu dong doi qua doi tuong vien phi va co tra ve thong bao
                            //- Neu khong thi hien thi thong bao, ket thuc xu ly (tra ve that bai)
                            if (validToTime.AddDays(HisServiceReqCFG.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY) < instructionTime)
                            {
                                string validTimeStr = Inventec.Common.DateTime.Convert.SystemDateTimeToDateString(validToTime);

                                if (medicine.IS_SALE_EQUAL_IMP_PRICE == Constant.IS_TRUE || (IsNotNullOrEmpty(medicinePaties) && medicinePaties.Exists(t => t.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE && t.MEDICINE_ID == medicine.ID)))
                                {
                                    exp.PATIENT_TYPE_ID = HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE;
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_LoThuocDaQuaHanThauHeThongTuDongChuyenDoiSangVienPhi, medicine.MEDICINE_TYPE_NAME, HisServiceReqCFG.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY.ToString(), validTimeStr);
                                }
                                else
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_LoThuocDaQuaHanThauKhongChoPhepKeBhyt, medicine.MEDICINE_TYPE_NAME, HisServiceReqCFG.AUTO_CHANGE_BHYT_TO_HOSPITAL_FEE_IF_BID_EXPIRED_DATE_IS_EXCEEDED__NUMBER_OF_DAY.ToString(), validTimeStr);
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        public static void SqlUpdateExpMest(List<HIS_EXP_MEST> expMests, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, ref List<string> sqls)
        {
            try
            {
                if (expMests == null)
                {
                    return;
                }
                foreach (HIS_EXP_MEST exp in expMests)
                {
                    List<HIS_EXP_MEST_MATERIAL> lstMaterial = expMestMaterials != null ? expMestMaterials.Where(o => o.EXP_MEST_ID == exp.ID).ToList() : null;
                    List<HIS_EXP_MEST_MEDICINE> lstMedicine = expMestMedicines != null ? expMestMedicines.Where(o => o.EXP_MEST_ID == exp.ID).ToList() : null;

                    decimal totalPrice = 0;

                    totalPrice += lstMaterial != null && lstMaterial.Count > 0 ? lstMaterial.Sum(o => o.AMOUNT * (o.PRICE ?? 0) * (1 + (o.VAT_RATIO ?? 0))) : 0;
                    totalPrice += lstMedicine != null && lstMedicine.Count > 0 ? lstMedicine.Sum(o => o.AMOUNT * (o.PRICE ?? 0) * (1 + (o.VAT_RATIO ?? 0))) : 0;
                    string hasNotPresStr = (lstMaterial != null && lstMaterial.Exists(o => o.IS_NOT_PRES == Constant.IS_TRUE)) || (lstMedicine != null && lstMedicine.Exists(o => o.IS_NOT_PRES == Constant.IS_TRUE)) ? Constant.IS_TRUE.ToString() : "NULL";
                    string isUsingApprovalRequired = HisMedicineTypeAcinCFG.APPROVAL_REQUIRED != null
                    && lstMedicine != null
                    && lstMedicine.Exists(t => t.TDL_MEDICINE_TYPE_ID.HasValue && HisMedicineTypeAcinCFG.APPROVAL_REQUIRED_MEDICINE_TYPE_IDS.Contains(t.TDL_MEDICINE_TYPE_ID.Value)) ? "1" : "NULL";

                    string updateSql = string.Format("UPDATE HIS_EXP_MEST SET TDL_TOTAL_PRICE = {0}, HAS_NOT_PRES = {1}, IS_USING_APPROVAL_REQUIRED = {2} WHERE ID = {3}", totalPrice.ToString("G27", CultureInfo.InvariantCulture), hasNotPresStr, isUsingApprovalRequired, exp.ID);
                    sqls.Add(updateSql);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Ban bind variable cua SqlUpdateExpMest: TDL_TOTAL_PRICE, HAS_NOT_PRES, IS_USING_APPROVAL_REQUIRED, ID bind qua sqlParams
        /// (thu tu AddP = thu tu placeholder trong cau lenh; moi cau them vao sqls ngay sau khi sinh)
        /// </summary>
        public static void SqlUpdateExpMest(List<HIS_EXP_MEST> expMests, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                if (expMests == null)
                {
                    return;
                }
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                foreach (HIS_EXP_MEST exp in expMests)
                {
                    List<HIS_EXP_MEST_MATERIAL> lstMaterial = expMestMaterials != null ? expMestMaterials.Where(o => o.EXP_MEST_ID == exp.ID).ToList() : null;
                    List<HIS_EXP_MEST_MEDICINE> lstMedicine = expMestMedicines != null ? expMestMedicines.Where(o => o.EXP_MEST_ID == exp.ID).ToList() : null;

                    decimal totalPrice = 0;

                    totalPrice += lstMaterial != null && lstMaterial.Count > 0 ? lstMaterial.Sum(o => o.AMOUNT * (o.PRICE ?? 0) * (1 + (o.VAT_RATIO ?? 0))) : 0;
                    totalPrice += lstMedicine != null && lstMedicine.Count > 0 ? lstMedicine.Sum(o => o.AMOUNT * (o.PRICE ?? 0) * (1 + (o.VAT_RATIO ?? 0))) : 0;
                    object hasNotPres = (lstMaterial != null && lstMaterial.Exists(o => o.IS_NOT_PRES == Constant.IS_TRUE)) || (lstMedicine != null && lstMedicine.Exists(o => o.IS_NOT_PRES == Constant.IS_TRUE)) ? (object)Constant.IS_TRUE : null;
                    object isUsingApprovalRequired = HisMedicineTypeAcinCFG.APPROVAL_REQUIRED != null
                    && lstMedicine != null
                    && lstMedicine.Exists(t => t.TDL_MEDICINE_TYPE_ID.HasValue && HisMedicineTypeAcinCFG.APPROVAL_REQUIRED_MEDICINE_TYPE_IDS.Contains(t.TDL_MEDICINE_TYPE_ID.Value)) ? (object)1 : null;

                    string pTotalPrice = SqlBind.AddP(sqlParams, totalPrice);
                    string pHasNotPres = SqlBind.AddP(sqlParams, hasNotPres);
                    string pIsUsingApprovalRequired = SqlBind.AddP(sqlParams, isUsingApprovalRequired);
                    string pId = SqlBind.AddP(sqlParams, exp.ID);
                    sqls.Add("UPDATE HIS_EXP_MEST SET TDL_TOTAL_PRICE = :" + pTotalPrice + ", HAS_NOT_PRES = :" + pHasNotPres + ", IS_USING_APPROVAL_REQUIRED = :" + pIsUsingApprovalRequired + " WHERE ID = :" + pId);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public static void SqlUpdateExpMest(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (expMest != null)
            {
                SqlUpdateExpMest(new List<HIS_EXP_MEST>() { expMest }, expMestMaterials, expMestMedicines, ref sqls, ref sqlParams);
            }
        }

        public static void SqlUpdateExpMest(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, ref List<string> sqls)
        {
            if (expMest != null)
            {
                SqlUpdateExpMest(new List<HIS_EXP_MEST>() { expMest }, expMestMaterials, expMestMedicines, ref sqls);
            }
        }

        public void InitThreadUpdateHisExpMest(List<HIS_EXP_MEST> expMests, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, List<HIS_EXP_MEST_MATERIAL> expMestMaterials)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(UpdateHisExpMest));
                thread.Priority = ThreadPriority.Lowest;
                UpdateHisExpMestThreadData threadData = new UpdateHisExpMestThreadData();
                threadData.expMests = expMests;
                threadData.expMestMedicines = expMestMedicines;
                threadData.expMestMaterials = expMestMaterials;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void UpdateHisExpMest(object data)
        {
            try
            {
                UpdateHisExpMestThreadData updateHisExpMestThreadData = (UpdateHisExpMestThreadData)data;
                List<HIS_EXP_MEST> expMests = updateHisExpMestThreadData.expMests;
                List<HIS_EXP_MEST_MEDICINE> expMestMedicines = updateHisExpMestThreadData.expMestMedicines;
                List<HIS_EXP_MEST_MATERIAL> expMestMaterials = updateHisExpMestThreadData.expMestMaterials;
                if (expMests == null)
                {
                    return;
                }
                List<HIS_EXP_MEST> source = new HisExpMestGet().GetByIds(expMests.Select((HIS_EXP_MEST o) => o.ID).ToList()) ?? new List<HIS_EXP_MEST>();
                List<string> list = new List<string>();
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                foreach (HIS_EXP_MEST exp in expMests)
                {
                    HIS_EXP_MEST hIS_EXP_MEST = source.Where((HIS_EXP_MEST o) => o.ID == exp.ID).FirstOrDefault();
                    if (hIS_EXP_MEST != null && exp.AGGR_EXP_MEST_ID != hIS_EXP_MEST.AGGR_EXP_MEST_ID)
                    {
                        List<long> list2 = (expMestMedicines?.Where((HIS_EXP_MEST_MEDICINE o) => o.EXP_MEST_ID == exp.ID).ToList())?.Select((HIS_EXP_MEST_MEDICINE o) => o.ID).ToList();
                        List<long> list3 = (expMestMaterials?.Where((HIS_EXP_MEST_MATERIAL o) => o.EXP_MEST_ID == exp.ID).ToList())?.Select((HIS_EXP_MEST_MATERIAL o) => o.ID).ToList();
                        if (IsNotNullOrEmpty(list2))
                        {
                            list.Add(DAOWorker.SqlDAO.AddInClause(list2, "UPDATE HIS_EXP_MEST_MEDICINE SET TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(dictionary, hIS_EXP_MEST.AGGR_EXP_MEST_ID) + " WHERE %IN_CLAUSE% ", "ID"));
                        }
                        if (IsNotNullOrEmpty(list3))
                        {
                            list.Add(DAOWorker.SqlDAO.AddInClause(list3, "UPDATE HIS_EXP_MEST_MATERIAL SET TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(dictionary, hIS_EXP_MEST.AGGR_EXP_MEST_ID) + " WHERE %IN_CLAUSE% ", "ID"));
                        }
                    }
                }
                if (!IsNotNullOrEmpty(list) || DAOWorker.SqlDAO.Execute(list, dictionary))
                {
                    return;
                }
                throw new Exception("sql update failed!");
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh cap nhat thong tin du thua du lieu phieu linh(TDL_AGGR_EXP_MEST_ID)", ex);
            }
        }
    }
}
