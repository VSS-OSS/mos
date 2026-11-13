using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.MANAGER.HisMedicineType;
using MOS.SDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMestMedicine
{
    class HisExpMestMedicineMaker : BusinessBase
    {
        private HisExpMestMedicineCreate hisExpMestMedicineCreate;
        private List<HisMedicineBeanSplit> beanSplitors = new List<HisMedicineBeanSplit>();
        private HisMedicineBeanSplitPlus beanSpliterPlus;

        internal HisExpMestMedicineMaker(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisExpMestMedicineCreate = new HisExpMestMedicineCreate(param);
            this.beanSpliterPlus = new HisMedicineBeanSplitPlus(param);
        }

        internal bool Run(List<ExpMedicineTypeSDO> medicines, HIS_EXP_MEST expMest, long? expiredDate, string loginname, string username, long? approvalTime, bool isAuto, ref List<HIS_EXP_MEST_MEDICINE> resultData, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                if (IsNotNullOrEmpty(medicines) && expMest != null)
                {
                    List<HIS_EXP_MEST_MEDICINE> data = new List<HIS_EXP_MEST_MEDICINE>();
                    Dictionary<HIS_EXP_MEST_MEDICINE, List<long>> medicineDic = new Dictionary<HIS_EXP_MEST_MEDICINE, List<long>>();

                    if (expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BCS)
                    {
                        // Tach danh sach: co thong tin lo (MedicineId) va khong co thong tin lo
                        var bcsWithLot = medicines.Where(o => o.MedicineId.HasValue).ToList();
                        var bcsWithoutLot = medicines.Where(o => !o.MedicineId.HasValue).ToList();

                        // Xu ly phan khong co thong tin lo: chon lo tu dong nhu cu
                        if (IsNotNullOrEmpty(bcsWithoutLot))
                        {
                            Dictionary<ExpMedicineTypeSDO, List<HIS_MEDICINE_BEAN>> dicBeans = null;
                            List<HIS_MEDICINE_PATY> medicinePaties = null;

                            if (isAuto && HisExpMestCFG.ALLOW_APPROVE_LESS_THAN_REQUEST)
                            {
                                if (!this.beanSpliterPlus.SplitAndDecreaseByMedicineType(bcsWithoutLot, expMest.MEDI_STOCK_ID, expiredDate, null, ref dicBeans, ref medicinePaties))
                                {
                                    return false;
                                }
                                if (!IsNotNullOrEmpty(dicBeans))
                                {
                                    LogSystem.Info("Khong co thuoc nao du kha dung de duyet");
                                }
                            }
                            else
                            {
                                if (!this.beanSpliterPlus.SplitByMedicineType(bcsWithoutLot, expMest.MEDI_STOCK_ID, expiredDate, null, null, ref dicBeans, ref medicinePaties))
                                {
                                    return false;
                                }
                            }
                            if (IsNotNullOrEmpty(dicBeans))
                            {
                                foreach (var dic in dicBeans)
                                {
                                    ExpMedicineTypeSDO sdo = dic.Key;
                                    List<HIS_MEDICINE_BEAN> medicineBeans = dic.Value;
                                    var GBeans = medicineBeans.GroupBy(o => new { o.MEDICINE_ID, o.TDL_MEDICINE_TYPE_ID });
                                    foreach (var tmp in GBeans)
                                    {
                                        List<HIS_MEDICINE_BEAN> beans = tmp.ToList();

                                        HIS_EXP_MEST_MEDICINE exp = new HIS_EXP_MEST_MEDICINE();
                                        exp.EXP_MEST_ID = expMest.ID;
                                        exp.AMOUNT = beans.Sum(o => o.AMOUNT);
                                        exp.MEDICINE_ID = tmp.Key.MEDICINE_ID;
                                        exp.NUM_ORDER = sdo.NumOrder;
                                        exp.DESCRIPTION = sdo.Description;
                                        exp.EXP_MEST_METY_REQ_ID = sdo.ExpMestMetyReqId;
                                        exp.PRICE = sdo.Price;
                                        exp.TDL_MEDICINE_TYPE_ID = beans[0].TDL_MEDICINE_TYPE_ID;
                                        exp.VAT_RATIO = sdo.VatRatio;
                                        exp.PRICE = sdo.Price;
                                        exp.TDL_MEDI_STOCK_ID = expMest.MEDI_STOCK_ID;
                                        exp.APPROVAL_LOGINNAME = loginname;
                                        exp.APPROVAL_TIME = approvalTime;
                                        exp.APPROVAL_USERNAME = username;
                                        exp.TDL_AGGR_EXP_MEST_ID = expMest.AGGR_EXP_MEST_ID;
                                        exp.IS_NOT_PRES = sdo.IsNotPres;
                                        exp.PATIENT_TYPE_ID = sdo.PatientTypeId;
                                        exp.TDL_TREATMENT_ID = sdo.TreatmentId;
                                        data.Add(exp);
                                        medicineDic.Add(exp, beans.Select(o => o.ID).ToList());
                                    }
                                }
                            }
                        }

                        // Xu ly phan co thong tin lo: tao chi tiet xuat theo lo chi dinh
                        if (IsNotNullOrEmpty(bcsWithLot))
                        {
                            foreach (var sdo in bcsWithLot)
                            {
                                // Load bean chi cua lo chi dinh
                                HisMedicineBeanFilterQuery beanFilter = new HisMedicineBeanFilterQuery();
                                beanFilter.MEDICINE_IDs = new List<long> { sdo.MedicineId.Value };
                                beanFilter.MEDI_STOCK_ID = expMest.MEDI_STOCK_ID;
                                beanFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                                List<HIS_MEDICINE_BEAN> lotBeans = new HisMedicineBeanGet().Get(beanFilter);

                                if (!IsNotNullOrEmpty(lotBeans))
                                {
                                    V_HIS_MEDICINE_TYPE medicineType = new HisMedicineTypeGet().GetViewById(sdo.MedicineTypeId);
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisMedicineBean_ThuocKhaDungKhongDuDeThucHien, medicineType.MEDICINE_TYPE_NAME, "0", medicineType.SERVICE_UNIT_NAME, sdo.Amount.ToString(), medicineType.SERVICE_UNIT_NAME);
                                    throw new Exception("Lo thuoc chi dinh khong co bean kha dung. MedicineId: " + sdo.MedicineId);
                                }

                                decimal availAmount = lotBeans.Sum(o => o.AMOUNT);
                                if (availAmount < sdo.Amount)
                                {
                                    V_HIS_MEDICINE_TYPE medicineType = new HisMedicineTypeGet().GetViewById(sdo.MedicineTypeId);
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisMedicineBean_ThuocKhaDungKhongDuDeThucHien, medicineType.MEDICINE_TYPE_NAME, availAmount.ToString(), medicineType.SERVICE_UNIT_NAME, sdo.Amount.ToString(), medicineType.SERVICE_UNIT_NAME);
                                    throw new Exception("Lo thuoc chi dinh khong du ton. MedicineId: " + sdo.MedicineId + ", available: " + availAmount + ", required: " + sdo.Amount);
                                }

                                HisMedicineBeanSplit spliter = new HisMedicineBeanSplit(param);
                                this.beanSplitors.Add(spliter);

                                var lotSdo = new ExpMedicineTypeSDO
                                {
                                    MedicineTypeId = sdo.MedicineTypeId,
                                    Amount = sdo.Amount,
                                    PriorityMedicineId = sdo.MedicineId,
                                    PatientTypeId = sdo.PatientTypeId,
                                    ExpMestMetyReqId = sdo.ExpMestMetyReqId,
                                    NumOrder = sdo.NumOrder,
                                    Description = sdo.Description,
                                    Price = sdo.Price,
                                    VatRatio = sdo.VatRatio,
                                    IsNotPres = sdo.IsNotPres,
                                    DiscountRatio = sdo.DiscountRatio,
                                    Tutorial = sdo.Tutorial,
                                    Afternoon = sdo.Afternoon,
                                    Evening = sdo.Evening,
                                    Morning = sdo.Morning,
                                    Noon = sdo.Noon,
                                    HtuId = sdo.HtuId,
                                    TreatmentId = sdo.TreatmentId,
                                    UseTimeTo = sdo.UseTimeTo,
                                    NumOfDays = sdo.NumOfDays,
                                    PresAmount = sdo.PresAmount,
                                    DetachKeys = sdo.DetachKeys,
                                    ExpMestMedicineIds = sdo.ExpMestMedicineIds
                                };

                                List<HIS_MEDICINE_BEAN> medicineBeans = null;
                                List<HIS_MEDICINE_PATY> medicinePaties = null;
                                if (!spliter.SplitByMedicineType(new List<ExpMedicineTypeSDO> { lotSdo }, expMest.MEDI_STOCK_ID, expiredDate, lotBeans, null, ref medicineBeans, ref medicinePaties))
                                {
                                    return false;
                                }

                                HIS_EXP_MEST_MEDICINE exp = new HIS_EXP_MEST_MEDICINE();
                                exp.EXP_MEST_ID = expMest.ID;
                                exp.AMOUNT = medicineBeans.Sum(o => o.AMOUNT);
                                exp.MEDICINE_ID = sdo.MedicineId.Value;
                                exp.NUM_ORDER = sdo.NumOrder;
                                exp.DESCRIPTION = sdo.Description;
                                exp.EXP_MEST_METY_REQ_ID = sdo.ExpMestMetyReqId;
                                exp.PRICE = sdo.Price;
                                exp.TDL_MEDICINE_TYPE_ID = medicineBeans[0].TDL_MEDICINE_TYPE_ID;
                                exp.VAT_RATIO = sdo.VatRatio;
                                exp.PRICE = sdo.Price;
                                exp.TDL_MEDI_STOCK_ID = expMest.MEDI_STOCK_ID;
                                exp.APPROVAL_LOGINNAME = loginname;
                                exp.APPROVAL_TIME = approvalTime;
                                exp.APPROVAL_USERNAME = username;
                                exp.TDL_AGGR_EXP_MEST_ID = expMest.AGGR_EXP_MEST_ID;
                                exp.IS_NOT_PRES = sdo.IsNotPres;
                                exp.PATIENT_TYPE_ID = sdo.PatientTypeId;
                                exp.TDL_TREATMENT_ID = sdo.TreatmentId;
                                data.Add(exp);
                                medicineDic.Add(exp, medicineBeans.Select(o => o.ID).ToList());
                            }
                        }
                    }
                    else
                    {
                        // Tach danh sach: co thong tin lo (MedicineId) va khong co thong tin lo
                        var withLot = medicines.Where(o => o.MedicineId.HasValue).ToList();
                        var withoutLot = medicines.Where(o => !o.MedicineId.HasValue).ToList();

                        // Xu ly phan khong co thong tin lo: chon lo tu dong nhu cu
                        if (IsNotNullOrEmpty(withoutLot))
                        {
                            List<HIS_MEDICINE_BEAN> medicineBeans = null;
                            List<HIS_MEDICINE_PATY> medicinePaties = null;
                            HisMedicineBeanSplit spliter = new HisMedicineBeanSplit(param);
                            this.beanSplitors.Add(spliter);
                            if (!spliter.SplitByMedicineType(withoutLot, expMest.MEDI_STOCK_ID, expiredDate, null, null, ref medicineBeans, ref medicinePaties))
                            {
                                return false;
                            }

                            var group = medicineBeans.GroupBy(o => new { o.MEDICINE_ID, o.TDL_MEDICINE_TYPE_ID });
                            foreach (var tmp in group)
                            {
                                ExpMedicineTypeSDO sdo = withoutLot.Where(o => o.MedicineTypeId == tmp.Key.TDL_MEDICINE_TYPE_ID).FirstOrDefault();

                                List<HIS_MEDICINE_BEAN> beans = tmp.ToList();

                                HIS_EXP_MEST_MEDICINE exp = new HIS_EXP_MEST_MEDICINE();
                                exp.EXP_MEST_ID = expMest.ID;
                                exp.AMOUNT = beans.Sum(o => o.AMOUNT);
                                exp.MEDICINE_ID = tmp.Key.MEDICINE_ID;
                                exp.NUM_ORDER = sdo.NumOrder;
                                exp.DESCRIPTION = sdo.Description;
                                exp.EXP_MEST_METY_REQ_ID = sdo.ExpMestMetyReqId;
                                exp.PRICE = sdo.Price;
                                exp.TDL_MEDICINE_TYPE_ID = beans[0].TDL_MEDICINE_TYPE_ID;
                                exp.VAT_RATIO = sdo.VatRatio;
                                exp.PRICE = sdo.Price;
                                exp.TDL_MEDI_STOCK_ID = expMest.MEDI_STOCK_ID;
                                exp.APPROVAL_LOGINNAME = loginname;
                                exp.APPROVAL_TIME = approvalTime;
                                exp.APPROVAL_USERNAME = username;
                                exp.TDL_AGGR_EXP_MEST_ID = expMest.AGGR_EXP_MEST_ID;
                                exp.IS_NOT_PRES = sdo.IsNotPres;
                                exp.PATIENT_TYPE_ID = sdo.PatientTypeId;
                                data.Add(exp);
                                medicineDic.Add(exp, beans.Select(o => o.ID).ToList());
                            }
                        }

                        // Xu ly phan co thong tin lo: tao chi tiet xuat theo lo chi dinh
                        if (IsNotNullOrEmpty(withLot))
                        {
                            LogSystem.Info("HisExpMestMedicineMaker: withLot.Count = " + withLot.Count);
                            foreach (var sdo in withLot)
                            {
                                LogSystem.Info("HisExpMestMedicineMaker: Processing lot MedicineId = " + sdo.MedicineId + ", MedicineTypeId = " + sdo.MedicineTypeId + ", Amount = " + sdo.Amount);
                                // Load bean chi cua lo chi dinh
                                HisMedicineBeanFilterQuery beanFilter = new HisMedicineBeanFilterQuery();
                                beanFilter.MEDICINE_IDs = new List<long> { sdo.MedicineId.Value };
                                beanFilter.MEDI_STOCK_ID = expMest.MEDI_STOCK_ID;
                                beanFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                                List<HIS_MEDICINE_BEAN> lotBeans = new HisMedicineBeanGet().Get(beanFilter);
                                LogSystem.Info("HisExpMestMedicineMaker: lotBeans count = " + (lotBeans != null ? lotBeans.Count : 0) + ", totalAmount = " + (lotBeans != null ? lotBeans.Sum(o => o.AMOUNT) : 0));

                                if (!IsNotNullOrEmpty(lotBeans))
                                {
                                    V_HIS_MEDICINE_TYPE medicineType = new HisMedicineTypeGet().GetViewById(sdo.MedicineTypeId);
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisMedicineBean_ThuocKhaDungKhongDuDeThucHien, medicineType.MEDICINE_TYPE_NAME, "0", medicineType.SERVICE_UNIT_NAME, sdo.Amount.ToString(), medicineType.SERVICE_UNIT_NAME);
                                    throw new Exception("Lo thuoc chi dinh khong co bean kha dung. MedicineId: " + sdo.MedicineId);
                                }

                                decimal availAmount = lotBeans.Sum(o => o.AMOUNT);
                                if (availAmount < sdo.Amount)
                                {
                                    V_HIS_MEDICINE_TYPE medicineType = new HisMedicineTypeGet().GetViewById(sdo.MedicineTypeId);
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisMedicineBean_ThuocKhaDungKhongDuDeThucHien, medicineType.MEDICINE_TYPE_NAME, availAmount.ToString(), medicineType.SERVICE_UNIT_NAME, sdo.Amount.ToString(), medicineType.SERVICE_UNIT_NAME);
                                    throw new Exception("Lo thuoc chi dinh khong du ton. MedicineId: " + sdo.MedicineId + ", available: " + availAmount + ", required: " + sdo.Amount);
                                }

                                // Tach bean chi tu lo chi dinh (truyen lotBeans vao useMedicineBeans)
                                HisMedicineBeanSplit spliter = new HisMedicineBeanSplit(param);
                                this.beanSplitors.Add(spliter);

                                var lotSdo = new ExpMedicineTypeSDO
                                {
                                    MedicineTypeId = sdo.MedicineTypeId,
                                    Amount = sdo.Amount,
                                    PriorityMedicineId = sdo.MedicineId,
                                    PatientTypeId = sdo.PatientTypeId,
                                    ExpMestMetyReqId = sdo.ExpMestMetyReqId,
                                    NumOrder = sdo.NumOrder,
                                    Description = sdo.Description,
                                    Price = sdo.Price,
                                    VatRatio = sdo.VatRatio,
                                    IsNotPres = sdo.IsNotPres,
                                    DiscountRatio = sdo.DiscountRatio,
                                    Tutorial = sdo.Tutorial,
                                    Afternoon = sdo.Afternoon,
                                    Evening = sdo.Evening,
                                    Morning = sdo.Morning,
                                    Noon = sdo.Noon,
                                    HtuId = sdo.HtuId,
                                    TreatmentId = sdo.TreatmentId,
                                    UseTimeTo = sdo.UseTimeTo,
                                    NumOfDays = sdo.NumOfDays,
                                    PresAmount = sdo.PresAmount,
                                    DetachKeys = sdo.DetachKeys,
                                    ExpMestMedicineIds = sdo.ExpMestMedicineIds
                                };

                                // Truyen lotBeans vao useMedicineBeans de chi tach tu lo chi dinh
                                List<HIS_MEDICINE_BEAN> medicineBeans = null;
                                List<HIS_MEDICINE_PATY> medicinePaties = null;
                                if (!spliter.SplitByMedicineType(new List<ExpMedicineTypeSDO> { lotSdo }, expMest.MEDI_STOCK_ID, expiredDate, lotBeans, null, ref medicineBeans, ref medicinePaties))
                                {
                                    return false;
                                }

                                HIS_EXP_MEST_MEDICINE exp = new HIS_EXP_MEST_MEDICINE();
                                exp.EXP_MEST_ID = expMest.ID;
                                exp.AMOUNT = medicineBeans.Sum(o => o.AMOUNT);
                                exp.MEDICINE_ID = sdo.MedicineId.Value;
                                exp.NUM_ORDER = sdo.NumOrder;
                                exp.DESCRIPTION = sdo.Description;
                                exp.EXP_MEST_METY_REQ_ID = sdo.ExpMestMetyReqId;
                                exp.PRICE = sdo.Price;
                                exp.TDL_MEDICINE_TYPE_ID = medicineBeans[0].TDL_MEDICINE_TYPE_ID;
                                exp.VAT_RATIO = sdo.VatRatio;
                                exp.PRICE = sdo.Price;
                                exp.TDL_MEDI_STOCK_ID = expMest.MEDI_STOCK_ID;
                                exp.APPROVAL_LOGINNAME = loginname;
                                exp.APPROVAL_TIME = approvalTime;
                                exp.APPROVAL_USERNAME = username;
                                exp.TDL_AGGR_EXP_MEST_ID = expMest.AGGR_EXP_MEST_ID;
                                exp.IS_NOT_PRES = sdo.IsNotPres;
                                exp.PATIENT_TYPE_ID = sdo.PatientTypeId;
                                data.Add(exp);
                                medicineDic.Add(exp, medicineBeans.Select(o => o.ID).ToList());
                            }
                        }
                    }

                    if (IsNotNullOrEmpty(data) && !this.hisExpMestMedicineCreate.CreateListSql(data))
                    {
                        throw new Exception("Tao exp_mest_medicine that bai. Rollback du lieu");
                    }
                    this.SqlUpdateBean(medicineDic, ref sqls, sqlParams);

                    resultData = data;
                }
                return true;
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                return false;
            }
        }

        private void SqlUpdateBean(Dictionary<HIS_EXP_MEST_MEDICINE, List<long>> useBeandIdDic, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(useBeandIdDic))
            {
                foreach (HIS_EXP_MEST_MEDICINE expMestMedicine in useBeandIdDic.Keys)
                {
                    List<long> beanIds = useBeandIdDic[expMestMedicine];
                    //cap nhat danh sach cac bean da dung
                    string query = "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID = :" + SqlBind.AddP(sqlParams, expMestMedicine.ID) + " WHERE " + SqlBind.AddIn(sqlParams, "ID", beanIds);
                    sqls.Add(query);
                }
            }
        }

        internal void Rollback()
        {
            if (IsNotNullOrEmpty(this.beanSplitors))
            {
                foreach (var spliter in this.beanSplitors)
                {
                    spliter.RollBack();
                }
            }
            this.hisExpMestMedicineCreate.RollbackData();
        }
    }
}
