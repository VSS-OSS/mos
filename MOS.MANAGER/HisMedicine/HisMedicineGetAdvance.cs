using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMedicinePaty;
using MOS.MANAGER.HisMedicineType;
using MOS.MANAGER.HisMediStockMety;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;


namespace MOS.MANAGER.HisMedicine
{
    partial class HisMedicineGet : GetBase
    {
        private const string MEDICINE_PREFIX = "M";
        private const string MEDICINE_TYPE_PREFIX = "T";

        /// <summary>
        /// Lay danh sach medicine voi thong tin ton, kha dung ket hop voi tree medicine_type
        /// Va sap xep theo so luong ton kho cua thuoc
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal List<HisMedicineInStockSDO> GetInStockMedicineWithTypeTreeOrderByAmount(HisMedicineStockViewFilter filter)
        {
            try
            {
                //vCong 49141-GD2: Neu INCLUDE_MEDI_STOCK = TRUE thi dung cay ton theo TUNG KHO (mac dinh khong bat -> giu nguyen hanh vi cu)
                bool groupByMediStock = filter.INCLUDE_MEDI_STOCK.HasValue && filter.INCLUDE_MEDI_STOCK.Value;
                if (groupByMediStock)
                {
                    filter.GROUP_BY_MEDI_STOCK = true;
                }

                List<HisMedicineInStockSDO> inStockMedicines = this.GetInStockMedicine(filter);
                List<V_HIS_MEDICINE_TYPE> medicineTypes = new HisMedicineTypeGet().GetView(new HisMedicineTypeViewFilterQuery());

                //vCong 49141-GD2: dung cay rieng cho tung kho, gan thong tin kho (ID/CODE/NAME) vao tat ca node de client hien cot Kho + tra cuu nhap/xuat/ton theo tung kho
                if (groupByMediStock && inStockMedicines != null && inStockMedicines.Count > 0 && IsNotNullOrEmpty(medicineTypes))
                {
                    List<HisMedicineInStockSDO> resultByStock = new List<HisMedicineInStockSDO>();
                    var groups = inStockMedicines.GroupBy(o => o.MEDI_STOCK_ID).OrderBy(o => o.Key);
                    foreach (var group in groups)
                    {
                        long? mediStockId = group.Key;
                        string key = mediStockId.HasValue ? mediStockId.ToString() : "null";

                        List<HisMedicineInStockSDO> subListWithTree = this.GetInStockMedicineWithTypeTree(group.ToList<HisMedicineInStockSDO>(), medicineTypes, key);
                        if (subListWithTree == null || subListWithTree.Count == 0) continue;

                        //Lay bean co ten kho (tranh dong "loai rong" khong co ten kho)
                        var firstBean = group.FirstOrDefault(o => !string.IsNullOrEmpty(o.MEDI_STOCK_NAME)) ?? group.FirstOrDefault();
                        subListWithTree.ForEach(em =>
                        {
                            em.MEDI_STOCK_ID = mediStockId;
                            if (firstBean != null)
                            {
                                em.MEDI_STOCK_CODE = firstBean.MEDI_STOCK_CODE;
                                em.MEDI_STOCK_NAME = firstBean.MEDI_STOCK_NAME;
                            }
                        });

                        List<HisMedicineInStockSDO> rootListStock = subListWithTree.Where(o => string.IsNullOrEmpty(o.ParentNodeId)).ToList();
                        if (rootListStock != null && rootListStock.Count > 0)
                        {
                            List<HisMedicineInStockSDO> sortedSub = new List<HisMedicineInStockSDO>();
                            this.InStockMedicineTraversalToSortByAmount(rootListStock, subListWithTree, sortedSub);
                            resultByStock.AddRange(sortedSub);
                        }
                    }
                    return resultByStock;
                }

                List<HisMedicineInStockSDO> list = this.GetInStockMedicineWithTypeTree(inStockMedicines, medicineTypes, "");

                List<HisMedicineInStockSDO> sortedList = null;
                if (list != null)
                {
                    List<HisMedicineInStockSDO> rootList = list.Where(o => string.IsNullOrEmpty(o.ParentNodeId)).ToList();
                    if (rootList != null && rootList.Count > 0)
                    {
                        sortedList = new List<HisMedicineInStockSDO>();
                        this.InStockMedicineTraversalToSortByAmount(rootList, list, sortedList);
                    }
                }
                return sortedList;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// Lay danh sach medicine voi thong tin ton, kha dung ket hop voi tree medicine_type
        /// Va sap xep theo han su dung cua thuoc
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal List<List<HisMedicineInStockSDO>> GetInStockMedicineWithTypeTreeOrderByExpiredDate(HisMedicineStockViewFilter filter)
        {
            try
            {
                List<List<HisMedicineInStockSDO>> result = null;

                // Neu INCLUDE_MEDI_STOCK = TRUE thi khong group theo MEDI_STOCK
                if (filter.INCLUDE_MEDI_STOCK.HasValue && filter.INCLUDE_MEDI_STOCK.Value)
                {
                    filter.GROUP_BY_MEDI_STOCK = true;
                }
                  
                List<HisMedicineInStockSDO> inStockMedicines = this.GetInStockMedicine(filter);
                List<V_HIS_MEDICINE_TYPE> medicineTypes = new HisMedicineTypeGet().GetView(new HisMedicineTypeViewFilterQuery());

                if (inStockMedicines != null && inStockMedicines.Count > 0 && IsNotNullOrEmpty(medicineTypes))
                {
                    result = new List<List<HisMedicineInStockSDO>>();

                    // Neu INCLUDE_MEDI_STOCK = TRUE thi group them theo MEDI_STOCK_ID
                    if (filter.INCLUDE_MEDI_STOCK.HasValue && filter.INCLUDE_MEDI_STOCK.Value)
                    {
                        // Nhom theo EXPIRED_DATE va MEDI_STOCK_ID
                        var groups = inStockMedicines
                            .GroupBy(o => new { ExpiredDate = o.EXPIRED_DATE, MediStockId = o.MEDI_STOCK_ID })
                            .OrderByDescending(o => o.Key.ExpiredDate.HasValue)
                            .ThenBy(o => o.Key.ExpiredDate)
                            .ThenBy(o => o.Key.MediStockId);

                        foreach (var group in groups)
                        {
                            decimal? expiredDate = group.Key.ExpiredDate;
                            long? mediStockId = group.Key.MediStockId;
                            string key = (expiredDate.HasValue ? expiredDate.ToString() : "null") + "_" + (mediStockId.HasValue ? mediStockId.ToString() : "null");

                            List<HisMedicineInStockSDO> subListWithTree = this.GetInStockMedicineWithTypeTree(group.ToList<HisMedicineInStockSDO>(), medicineTypes, key);
                            subListWithTree.ForEach(em =>
                            {
                                em.EXPIRED_DATE = expiredDate;
                                // Neu INCLUDE_MEDI_STOCK = TRUE thi set them thong tin kho
                                if (mediStockId.HasValue)
                                {
                                    em.MEDI_STOCK_ID = mediStockId;
                                    // Lay thong tin ten kho tu bean dau tien
                                    var firstBean = group.FirstOrDefault();
                                    if (firstBean != null)
                                    {
                                        em.MEDI_STOCK_CODE = firstBean.MEDI_STOCK_CODE;
                                        em.MEDI_STOCK_NAME = firstBean.MEDI_STOCK_NAME;
                                    }
                                }
                            });

                            List<HisMedicineInStockSDO> rootList = subListWithTree.Where(o => string.IsNullOrEmpty(o.ParentNodeId)).ToList();
                            List<HisMedicineInStockSDO> sortedList = null;
                            if (rootList != null && rootList.Count > 0)
                            {
                                sortedList = new List<HisMedicineInStockSDO>();
                                this.InStockMedicineTraversalToSortByExpiredDate(rootList, subListWithTree, sortedList);
                            }
                            result.Add(sortedList);
                        }
                    }
                    else
                    {
                        // Nhom theo EXPIRED_DATE nhu hien tai (khong phan biet kho)
                        var groups = inStockMedicines
                            .GroupBy(o => o.EXPIRED_DATE)
                            .OrderByDescending(o => o.Key.HasValue)
                            .ThenBy(o => o.Key);

                        foreach (var group in groups)
                        {
                            decimal? expiredDate = group.Key;
                            string key = expiredDate.HasValue ? expiredDate.ToString() : "null";//fix "null" de phuc vu client hien thi

                            List<HisMedicineInStockSDO> subListWithTree = this.GetInStockMedicineWithTypeTree(group.ToList<HisMedicineInStockSDO>(), medicineTypes, key);
                            subListWithTree.ForEach(em =>
                            {
                                em.EXPIRED_DATE = expiredDate;
                            });

                            List<HisMedicineInStockSDO> rootList = subListWithTree.Where(o => string.IsNullOrEmpty(o.ParentNodeId)).ToList();
                            List<HisMedicineInStockSDO> sortedList = null;
                            if (rootList != null && rootList.Count > 0)
                            {
                                sortedList = new List<HisMedicineInStockSDO>();
                                this.InStockMedicineTraversalToSortByExpiredDate(rootList, subListWithTree, sortedList);
                            }
                            result.Add(sortedList);
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
        /// <summary>
        /// Lay danh sach cac medincine voi du lieu ton va kha dung
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal List<HisMedicineInStockSDO> GetInStockMedicine(HisMedicineStockViewFilter filter)
        {
            try
            {
                List<HisMedicineInStockSDO> list = new List<HisMedicineInStockSDO>();
                HisMedicineBeanViewFilterQuery hisMedicineBeanViewFilterQuery = new HisMedicineBeanViewFilterQuery();
                hisMedicineBeanViewFilterQuery.MEDI_STOCK_ID = filter.MEDI_STOCK_ID;
                hisMedicineBeanViewFilterQuery.MEDI_STOCK_IDs = filter.MEDI_STOCK_IDs;
                hisMedicineBeanViewFilterQuery.MEDICINE_ID = filter.ID;
                hisMedicineBeanViewFilterQuery.MEDICINE_IDs = filter.IDs;
                hisMedicineBeanViewFilterQuery.KEY_WORD = filter.KEY_WORD;
                hisMedicineBeanViewFilterQuery.MEDICINE_TYPE_IS_ACTIVE = filter.MEDICINE_TYPE_IS_ACTIVE;
                hisMedicineBeanViewFilterQuery.MEDICINE_TYPE_ID = filter.MEDICINE_TYPE_ID;
                hisMedicineBeanViewFilterQuery.IN_STOCK = HisMedicineBeanViewFilter.InStockEnum.YES;
                hisMedicineBeanViewFilterQuery.MEDICINE_IS_ACTIVE = filter.MEDICINE_IS_ACTIVE;
                List<V_HIS_MEDICINE_BEAN> view = new HisMedicineBeanGet().GetView(hisMedicineBeanViewFilterQuery);
                List<HIS_MEDI_STOCK_METY> list2 = null;
                bool flag = filter.INCLUDE_EXP_PRICE && filter.EXP_PATIENT_TYPE_ID.HasValue;
                List<HIS_MEDICINE_PATY> medicinePaty = GetMedicinePaty(view, filter);
                bool flag2 = filter.MEDI_STOCK_ID.HasValue || (filter.MEDI_STOCK_IDs != null && filter.MEDI_STOCK_IDs.Count == 1);
                if (flag2)
                {
                    HisMediStockMetyFilterQuery hisMediStockMetyFilterQuery = new HisMediStockMetyFilterQuery();
                    hisMediStockMetyFilterQuery.MEDI_STOCK_ID = filter.MEDI_STOCK_ID;
                    hisMediStockMetyFilterQuery.MEDI_STOCK_IDs = filter.MEDI_STOCK_IDs;
                    hisMediStockMetyFilterQuery.MEDICINE_TYPE_ID = filter.MEDICINE_TYPE_ID;
                    list2 = new HisMediStockMetyGet().Get(hisMediStockMetyFilterQuery);
                }
                if (filter.INCLUDE_EMPTY)
                {
                    List<long> list3 = new List<long> { filter.MEDI_STOCK_ID.GetValueOrDefault() };
                    if (filter.GROUP_BY_MEDI_STOCK || (filter.MEDI_STOCK_IDs != null && filter.MEDI_STOCK_IDs.Count == 1))
                    {
                        list3 = filter.MEDI_STOCK_IDs;
                    }
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string sql = "SELECT * FROM V_HIS_MEDICINE_TYPE METY WHERE EXISTS (SELECT 1 FROM V_HIS_IMP_MEST_MEDICINE IMME WHERE IMME.MEDICINE_TYPE_ID = METY.ID AND " + SqlBind.AddIn(dictionary, "IMME.MEDI_STOCK_ID", list3) + ")";
                    List<V_HIS_MEDICINE_TYPE> sql2 = DAOWorker.SqlDAO.GetSql<V_HIS_MEDICINE_TYPE>(sql, dictionary);
                    if (filter.MEDI_STOCK_IDs.Count > 1)
                    {
                        filter.INCLUDE_EMPTY_MEDICINE = null;
                    }
                    List<V_HIS_MEDICINE> list4 = null;
                    if (filter.INCLUDE_EMPTY_MEDICINE == true && IsNotNullOrEmpty(list3) && list3.Count == 1)
                    {
                        Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
                        string sql3 = "SELECT * FROM V_HIS_MEDICINE MEDI WHERE (EXISTS (SELECT 1 FROM V_HIS_IMP_MEST_MEDICINE IMME WHERE IMME.MEDICINE_ID = MEDI.ID AND IMME.MEDI_STOCK_ID IN (:" + SqlBind.AddP(dictionary2, list3[0]) + ") AND IMME.IMP_MEST_STT_ID = " + 5L + ") AND (NOT EXISTS (SELECT 1 FROM HIS_MEDICINE_BEAN BEA WHERE BEA.MEDICINE_ID = MEDI.ID AND BEA.MEDI_STOCK_ID IN (:" + SqlBind.AddP(dictionary2, list3[0]) + "))))";
                        list4 = DAOWorker.SqlDAO.GetSql<V_HIS_MEDICINE>(sql3, dictionary2);
                    }
                    foreach (long mediStockId in list3)
                    {
                        if (IsNotNullOrEmpty(list4))
                        {
                            foreach (V_HIS_MEDICINE medi in list4)
                            {
                                V_HIS_MEDICINE_TYPE mediType = HisMedicineTypeCFG.DATAVIEW.FirstOrDefault((V_HIS_MEDICINE_TYPE o) => o.ID == medi.MEDICINE_TYPE_ID);
                                HisMedicineInStockSDO hisMedicineInStockSDO = new HisMedicineInStockSDO();
                                Mapper.CreateMap<V_HIS_MEDICINE, HisMedicineInStockSDO>();
                                hisMedicineInStockSDO = Mapper.Map<HisMedicineInStockSDO>(medi);
                                hisMedicineInStockSDO.IS_LEAF = 1;
                                hisMedicineInStockSDO.MEDI_STOCK_ID = mediStockId;
                                hisMedicineInStockSDO.AvailableAmount = 0m;
                                hisMedicineInStockSDO.TotalAmount = 0m;
                                hisMedicineInStockSDO.MEDICINE_TYPE_IS_ACTIVE = mediType.IS_ACTIVE;
                                hisMedicineInStockSDO.PARENT_ID = mediType.PARENT_ID;
                                hisMedicineInStockSDO.ALERT_EXPIRED_DATE = mediType.ALERT_EXPIRED_DATE;
                                hisMedicineInStockSDO.NUM_ORDER = mediType.NUM_ORDER;
                                hisMedicineInStockSDO.MANUFACTURER_NAME = mediType.MANUFACTURER_NAME;
                                hisMedicineInStockSDO.IS_PRIORITY = medi.IS_PRIORITY;
                                if (flag2)
                                {
                                    HIS_MEDI_STOCK_METY hIS_MEDI_STOCK_METY = list2?.FirstOrDefault((HIS_MEDI_STOCK_METY o) => o.MEDI_STOCK_ID == mediStockId && o.MEDICINE_TYPE_ID == mediType.ID);
                                    hisMedicineInStockSDO.BaseAmount = hIS_MEDI_STOCK_METY?.ALERT_MAX_IN_STOCK;
                                    hisMedicineInStockSDO.ALERT_MIN_IN_STOCK = ((hIS_MEDI_STOCK_METY != null && hIS_MEDI_STOCK_METY.ALERT_MIN_IN_STOCK.HasValue) ? hIS_MEDI_STOCK_METY.ALERT_MIN_IN_STOCK : mediType.ALERT_MIN_IN_STOCK);
                                }
                                list.Add(hisMedicineInStockSDO);
                            }
                        }
                        foreach (V_HIS_MEDICINE_TYPE medicineType in sql2)
                        {
                            if (medicineType.IS_LEAF != 1 || (view != null && view.Where((V_HIS_MEDICINE_BEAN o) => o.MEDICINE_TYPE_ID == medicineType.ID).Any()))
                            {
                                continue;
                            }
                            HisMedicineInStockSDO hisMedicineInStockSDO2 = new HisMedicineInStockSDO();
                            hisMedicineInStockSDO2.ID = -1 * medicineType.ID;
                            hisMedicineInStockSDO2.IS_LEAF = medicineType.IS_LEAF;
                            hisMedicineInStockSDO2.MEDICINE_TYPE_IS_ACTIVE = medicineType.IS_ACTIVE;
                            hisMedicineInStockSDO2.MEDICINE_TYPE_ID = medicineType.ID;
                            hisMedicineInStockSDO2.MEDICINE_TYPE_CODE = medicineType.MEDICINE_TYPE_CODE;
                            hisMedicineInStockSDO2.MEDICINE_TYPE_NAME = medicineType.MEDICINE_TYPE_NAME;
                            hisMedicineInStockSDO2.MEDI_STOCK_ID = mediStockId;
                            hisMedicineInStockSDO2.PARENT_ID = medicineType.PARENT_ID;
                            hisMedicineInStockSDO2.SERVICE_ID = medicineType.SERVICE_ID;
                            hisMedicineInStockSDO2.SERVICE_UNIT_CODE = medicineType.SERVICE_UNIT_CODE;
                            hisMedicineInStockSDO2.SERVICE_UNIT_NAME = medicineType.SERVICE_UNIT_NAME;
                            hisMedicineInStockSDO2.ALERT_EXPIRED_DATE = medicineType.ALERT_EXPIRED_DATE;
                            hisMedicineInStockSDO2.NATIONAL_NAME = medicineType.NATIONAL_NAME;
                            hisMedicineInStockSDO2.ACTIVE_INGR_BHYT_CODE = medicineType.ACTIVE_INGR_BHYT_CODE;
                            hisMedicineInStockSDO2.ACTIVE_INGR_BHYT_NAME = medicineType.ACTIVE_INGR_BHYT_NAME;
                            hisMedicineInStockSDO2.CONCENTRA = medicineType.CONCENTRA;
                            hisMedicineInStockSDO2.MANUFACTURER_NAME = medicineType.MANUFACTURER_NAME;
                            hisMedicineInStockSDO2.LOCKING_REASON = medicineType.LOCKING_REASON;
                            hisMedicineInStockSDO2.REGISTER_NUMBER = medicineType.REGISTER_NUMBER;
                            hisMedicineInStockSDO2.TotalAmount = 0m;
                            hisMedicineInStockSDO2.AvailableAmount = 0m;
                            if (flag2)
                            {
                                HIS_MEDI_STOCK_METY hIS_MEDI_STOCK_METY2 = list2?.FirstOrDefault((HIS_MEDI_STOCK_METY o) => o.MEDI_STOCK_ID == mediStockId && o.MEDICINE_TYPE_ID == medicineType.ID);
                                hisMedicineInStockSDO2.BaseAmount = hIS_MEDI_STOCK_METY2?.ALERT_MAX_IN_STOCK;
                                hisMedicineInStockSDO2.ALERT_MIN_IN_STOCK = ((hIS_MEDI_STOCK_METY2 != null && hIS_MEDI_STOCK_METY2.ALERT_MIN_IN_STOCK.HasValue) ? hIS_MEDI_STOCK_METY2.ALERT_MIN_IN_STOCK : medicineType.ALERT_MIN_IN_STOCK);
                            }
                            list.Add(hisMedicineInStockSDO2);
                        }
                    }
                }
                if (IsNotNullOrEmpty(view))
                {
                    Dictionary<string, HisMedicineInStockSDO> dictionary3 = new Dictionary<string, HisMedicineInStockSDO>();
                    foreach (V_HIS_MEDICINE_BEAN bean in view)
                    {
                        string key = (filter.GROUP_BY_MEDI_STOCK ? $"{bean.MEDICINE_ID}-{bean.MEDI_STOCK_ID}" : bean.MEDICINE_ID.ToString());
                        if (dictionary3.ContainsKey(key))
                        {
                            HisMedicineInStockSDO hisMedicineInStockSDO3 = dictionary3[key];
                            hisMedicineInStockSDO3.TotalAmount += (decimal?)bean.AMOUNT;
                            hisMedicineInStockSDO3.AvailableAmount += (decimal?)((bean.IS_ACTIVE == 1 && bean.MEDICINE_IS_ACTIVE == 1) ? bean.AMOUNT : 0m);
                            if (string.IsNullOrWhiteSpace(hisMedicineInStockSDO3.LOCKING_REASON) && !string.IsNullOrWhiteSpace(bean.LOCKING_REASON))
                            {
                                hisMedicineInStockSDO3.LOCKING_REASON = bean.LOCKING_REASON;
                            }
                            continue;
                        }
                        HisMedicineInStockSDO hisMedicineInStockSDO4 = new HisMedicineInStockSDO();
                        hisMedicineInStockSDO4.ID = bean.MEDICINE_ID;
                        hisMedicineInStockSDO4.IS_LEAF = 1;
                        hisMedicineInStockSDO4.MEDICINE_TYPE_IS_ACTIVE = bean.MEDICINE_TYPE_IS_ACTIVE;
                        hisMedicineInStockSDO4.IS_ACTIVE = bean.MEDICINE_IS_ACTIVE;
                        hisMedicineInStockSDO4.MEDICINE_TYPE_ID = bean.MEDICINE_TYPE_ID;
                        hisMedicineInStockSDO4.MEDICINE_TYPE_CODE = bean.MEDICINE_TYPE_CODE;
                        hisMedicineInStockSDO4.MEDICINE_TYPE_NAME = bean.MEDICINE_TYPE_NAME;
                        hisMedicineInStockSDO4.MEDI_STOCK_ID = (filter.GROUP_BY_MEDI_STOCK ? bean.MEDI_STOCK_ID : filter.MEDI_STOCK_ID);
                        if (filter.GROUP_BY_MEDI_STOCK)
                        {
                            hisMedicineInStockSDO4.MEDI_STOCK_CODE = bean.MEDI_STOCK_CODE;
                            hisMedicineInStockSDO4.MEDI_STOCK_NAME = bean.MEDI_STOCK_NAME;
                        }
                        hisMedicineInStockSDO4.PARENT_ID = bean.PARENT_ID;
                        hisMedicineInStockSDO4.SERVICE_ID = bean.SERVICE_ID;
                        hisMedicineInStockSDO4.SUPPLIER_ID = bean.SUPPLIER_ID;
                        hisMedicineInStockSDO4.PACKAGE_NUMBER = bean.PACKAGE_NUMBER;
                        hisMedicineInStockSDO4.IMP_TIME = bean.IMP_TIME;
                        hisMedicineInStockSDO4.IMP_PRICE = bean.IMP_PRICE;
                        hisMedicineInStockSDO4.IMP_VAT_RATIO = bean.IMP_VAT_RATIO;
                        hisMedicineInStockSDO4.BID_NUMBER = bean.TDL_BID_NUMBER;
                        hisMedicineInStockSDO4.EXPIRED_DATE = bean.EXPIRED_DATE;
                        hisMedicineInStockSDO4.SERVICE_UNIT_CODE = bean.SERVICE_UNIT_CODE;
                        hisMedicineInStockSDO4.SERVICE_UNIT_NAME = bean.SERVICE_UNIT_NAME;
                        hisMedicineInStockSDO4.SUPPLIER_CODE = bean.SUPPLIER_CODE;
                        hisMedicineInStockSDO4.SUPPLIER_NAME = bean.SUPPLIER_NAME;
                        hisMedicineInStockSDO4.ALERT_EXPIRED_DATE = bean.ALERT_EXPIRED_DATE;
                        hisMedicineInStockSDO4.NATIONAL_NAME = bean.NATIONAL_NAME;
                        hisMedicineInStockSDO4.NUM_ORDER = bean.NUM_ORDER;
                        hisMedicineInStockSDO4.TotalAmount = bean.AMOUNT;
                        hisMedicineInStockSDO4.ACTIVE_INGR_BHYT_CODE = bean.ACTIVE_INGR_BHYT_CODE;
                        hisMedicineInStockSDO4.ACTIVE_INGR_BHYT_NAME = bean.ACTIVE_INGR_BHYT_NAME;
                        hisMedicineInStockSDO4.MANUFACTURER_NAME = bean.MANUFACTURER_NAME;
                        hisMedicineInStockSDO4.CONCENTRA = bean.CONCENTRA;
                        hisMedicineInStockSDO4.LOCKING_REASON = bean.LOCKING_REASON;
                        hisMedicineInStockSDO4.AvailableAmount = ((bean.IS_ACTIVE == 1) ? bean.AMOUNT : 0m);
                        hisMedicineInStockSDO4.REGISTER_NUMBER = bean.REGISTER_NUMBER;
                        hisMedicineInStockSDO4.IS_PRIORITY = bean.IS_PRIORITY;
                        hisMedicineInStockSDO4.DocumentNumber = bean.TDL_DOCUMENT_NUMBER;
                        if (flag2)
                        {
                            HIS_MEDI_STOCK_METY hIS_MEDI_STOCK_METY3 = list2?.FirstOrDefault((HIS_MEDI_STOCK_METY o) => o.MEDI_STOCK_ID == bean.MEDI_STOCK_ID && o.MEDICINE_TYPE_ID == bean.MEDICINE_TYPE_ID);
                            hisMedicineInStockSDO4.BaseAmount = hIS_MEDI_STOCK_METY3?.ALERT_MAX_IN_STOCK;
                            hisMedicineInStockSDO4.ALERT_MIN_IN_STOCK = ((hIS_MEDI_STOCK_METY3 != null && hIS_MEDI_STOCK_METY3.ALERT_MIN_IN_STOCK.HasValue) ? hIS_MEDI_STOCK_METY3.ALERT_MIN_IN_STOCK : bean.ALERT_MIN_IN_STOCK);
                        }
                        if (flag)
                        {
                            if (bean.TDL_IS_SALE_EQUAL_IMP_PRICE.HasValue && bean.TDL_IS_SALE_EQUAL_IMP_PRICE.Value == 1)
                            {
                                hisMedicineInStockSDO4.ExpPrice = bean.TDL_MEDICINE_IMP_PRICE;
                                hisMedicineInStockSDO4.ExpVatRatio = bean.TDL_MEDICINE_IMP_VAT_RATIO;
                            }
                            else
                            {
                                HIS_MEDICINE_PATY hIS_MEDICINE_PATY = medicinePaty?.FirstOrDefault((HIS_MEDICINE_PATY o) => o.MEDICINE_ID == bean.MEDICINE_ID);
                                if (hIS_MEDICINE_PATY != null)
                                {
                                    hisMedicineInStockSDO4.ExpPrice = hIS_MEDICINE_PATY.EXP_PRICE;
                                    hisMedicineInStockSDO4.ExpVatRatio = hIS_MEDICINE_PATY.EXP_VAT_RATIO;
                                }
                            }
                        }
                        dictionary3.Add(key, hisMedicineInStockSDO4);
                    }
                    list.AddRange(dictionary3.Values.ToList());
                }
                int count = (base.param.Start.HasValue ? base.param.Start.Value : 0);
                int count2 = (base.param.Limit.HasValue ? base.param.Limit.Value : int.MaxValue);
                base.param.Count = list.Count;
                return list.AsQueryable().OrderByProperty(filter.ORDER_FIELD, filter.ORDER_DIRECTION).Skip(count)
                    .Take(count2)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Xu ly de lay du lieu ton kho o 2 kho va hien thi tuong ung o 2 truong khac nhau
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        internal List<HisMedicineIn2StockSDO> GetIn2StockMedicine(HisMedicine2StockFilter filter)
        {
            List<HisMedicineIn2StockSDO> result = null;

            HisMedicineStockViewFilter firstFilter = new HisMedicineStockViewFilter();
            if (IsNotNullOrEmpty(filter.FIRST_MEDI_STOCK_IDs))
            {
                firstFilter.MEDI_STOCK_IDs = filter.FIRST_MEDI_STOCK_IDs;
                firstFilter.GROUP_BY_MEDI_STOCK = true;
            }
            else
            {
                firstFilter.MEDI_STOCK_ID = filter.FIRST_MEDI_STOCK_ID;
            }
            firstFilter.IS_ACTIVE = filter.IS_ACTIVE;
            firstFilter.IS_LEAF = filter.IS_LEAF;
            firstFilter.MEDICINE_TYPE_IS_ACTIVE = filter.MEDICINE_TYPE_IS_ACTIVE;
            firstFilter.ORDER_DIRECTION = filter.ORDER_DIRECTION;
            firstFilter.ORDER_FIELD = filter.ORDER_FIELD;

            List<HisMedicineInStockSDO> firstStock = this.GetInStockMedicine(firstFilter);

            HisMedicineStockViewFilter secondFilter = new HisMedicineStockViewFilter();
            secondFilter.MEDI_STOCK_ID = filter.SECOND_MEDI_STOCK_ID;
            secondFilter.IS_ACTIVE = filter.IS_ACTIVE;
            secondFilter.IS_LEAF = filter.IS_LEAF;
            secondFilter.MEDICINE_TYPE_IS_ACTIVE = filter.MEDICINE_TYPE_IS_ACTIVE;
            secondFilter.ORDER_DIRECTION = filter.ORDER_DIRECTION;
            secondFilter.ORDER_FIELD = filter.ORDER_FIELD;

            List<HisMedicineInStockSDO> secondStock = this.GetInStockMedicine(secondFilter);

            if (IsNotNullOrEmpty(firstStock) || IsNotNullOrEmpty(secondStock))
            {
                result = new List<HisMedicineIn2StockSDO>();
                Mapper.CreateMap<HisMedicineInStockSDO, HisMedicineIn2StockSDO>();

                //Duyet d/s kho 1 va tim cac du lieu o kho 2 tuong ung
                if (IsNotNullOrEmpty(firstStock))
                {
                    foreach (HisMedicineInStockSDO first in firstStock)
                    {
                        HisMedicineInStockSDO second = IsNotNullOrEmpty(secondStock) ? secondStock.Where(o => o.ID == first.ID).FirstOrDefault() : null;
                        HisMedicineIn2StockSDO s = Mapper.Map<HisMedicineIn2StockSDO>(first);
                        if (IsNotNullOrEmpty(filter.FIRST_MEDI_STOCK_IDs))
                        {
                            s.MEDI_STOCK_ID = first.MEDI_STOCK_ID;
                        }
                        else
                        {
                            s.MEDI_STOCK_ID = filter.FIRST_MEDI_STOCK_ID;
                        }
                        s.AvailableAmount = first.AvailableAmount;
                        s.TotalAmount = first.TotalAmount;

                        s.SECOND_MEDI_STOCK_ID = filter.SECOND_MEDI_STOCK_ID;
                        s.SecondAvailableAmount = second != null ? second.AvailableAmount : 0;
                        s.SecondTotalAmount = second != null ? second.TotalAmount : 0;

                        result.Add(s);
                    }
                }

                //Lay cac d/s co trong kho 2 va khong co trong kho 1
                List<HisMedicineInStockSDO> tmp = IsNotNullOrEmpty(secondStock) ? secondStock.Where(o => firstStock == null || !firstStock.Exists(t => t.ID == o.ID)).ToList() : null;
                if (IsNotNullOrEmpty(tmp))
                {
                    foreach (HisMedicineInStockSDO second in tmp)
                    {
                        if (IsNotNullOrEmpty(filter.FIRST_MEDI_STOCK_IDs))
                        {
                            foreach (var stock in filter.FIRST_MEDI_STOCK_IDs)
                            {
                                HisMedicineIn2StockSDO s = Mapper.Map<HisMedicineIn2StockSDO>(second);
                                s.MEDI_STOCK_ID = stock;
                                s.AvailableAmount = 0;
                                s.TotalAmount = 0;
                                s.SECOND_MEDI_STOCK_ID = second.MEDI_STOCK_ID;
                                s.SecondAvailableAmount = second.AvailableAmount;
                                s.SecondTotalAmount = second.TotalAmount;

                                result.Add(s);
                            }
                        }
                        else
                        {
                            HisMedicineIn2StockSDO s = Mapper.Map<HisMedicineIn2StockSDO>(second);
                            s.MEDI_STOCK_ID = filter.FIRST_MEDI_STOCK_ID;
                            s.AvailableAmount = 0;
                            s.TotalAmount = 0;
                            s.SECOND_MEDI_STOCK_ID = second.MEDI_STOCK_ID;
                            s.SecondAvailableAmount = second.AvailableAmount;
                            s.SecondTotalAmount = second.TotalAmount;

                            result.Add(s);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Lay danh sach medicine voi thong tin ton, kha dung ket hop voi cay medicine_type
        /// De build tree, su dung khai niem "nodeId". Trong do:
        /// - "nodeId" cua cac node la medicine_type = nodeIdPrefix + T + medicine_type_id
        /// - "nodeId" cua cac node la medicine = nodeIdPrefix + M + medicine_id
        /// (nodeIdPrefix: duoc su dung trong truong hop tra ve nhieu list tree (vd: theo han su dung, tuong ung voi moi han su dung la 1 tree, khi do, cac phan tu trong cac tree can nodeIdPrefix de dam bao tinh duy nhat)
        /// </summary>
        /// <param name="inStockMedicines"></param>
        /// <param name="nodeIdPrefix"></param>
        /// <returns></returns>
        private List<HisMedicineInStockSDO> GetInStockMedicineWithTypeTree(List<HisMedicineInStockSDO> inStockMedicines, List<V_HIS_MEDICINE_TYPE> medicineTypes, string nodeIdPrefix)
        {
            try
            {
                List<HisMedicineInStockSDO> result = null;
                if (inStockMedicines != null && inStockMedicines.Count > 0 && medicineTypes != null && medicineTypes.Count > 0)
                {
                    result = new List<HisMedicineInStockSDO>();
                    Mapper.CreateMap<V_HIS_MEDICINE_TYPE, HisMedicineInStockSDO>();


                    foreach (HisMedicineInStockSDO sdo in inStockMedicines)
                    {
                        sdo.ParentNodeId = nodeIdPrefix + MEDICINE_TYPE_PREFIX + sdo.MEDICINE_TYPE_ID;
                        sdo.NodeId = nodeIdPrefix + MEDICINE_PREFIX + sdo.ID;
                        sdo.isTypeNode = false;
                        result.Add(sdo);

                        //neu node nay chua duoc add vao danh sach
                        if (!result.Exists(o => o.NodeId == sdo.ParentNodeId))
                        {
                            V_HIS_MEDICINE_TYPE type = medicineTypes.Where(o => o.ID == sdo.MEDICINE_TYPE_ID).SingleOrDefault();
                            HisMedicineInStockSDO t = Mapper.Map<HisMedicineInStockSDO>(type);

                            t.TotalAmount = inStockMedicines.Where(o => o.MEDICINE_TYPE_ID == type.ID).Sum(o => o.TotalAmount);
                            t.AvailableAmount = inStockMedicines.Where(o => o.MEDICINE_TYPE_ID == type.ID).Sum(o => o.AvailableAmount);
                            t.NodeId = nodeIdPrefix + MEDICINE_TYPE_PREFIX + type.ID;
                            t.ParentNodeId = type.PARENT_ID.HasValue ? nodeIdPrefix + MEDICINE_TYPE_PREFIX + type.PARENT_ID : null;
                            t.isTypeNode = true;
                            t.BaseAmount = sdo.BaseAmount;
                            t.RealBaseAmount = sdo.RealBaseAmount;
                            t.ALERT_MIN_IN_STOCK = sdo.ALERT_MIN_IN_STOCK;
                            t.IS_PRIORITY = sdo.IS_PRIORITY;
                            t.MEDI_STOCK_ID = null;//set null tranh bi set sai du lieu khi dung mapper (vi trong HIS_MATERIAL_TYPE ko co MEDI_STOCK_ID)
                            result.Add(t);
                            this.MedicineTypeTraversalToBuildTree(type, medicineTypes, result, nodeIdPrefix);
                        }

                        // Chi hien thi baseAmount o cac dong cha (Dong lo khong hien thi)
                        sdo.BaseAmount = null;
                        sdo.RealBaseAmount = null;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Duyet danh sach de thuc hien build tree (tao du lieu co quan he "cha-con")
        /// Duyet tu node "la'" (leaf) dan len cac node phia tren
        /// </summary>
        /// <param name="child"></param>
        /// <param name="allMedicineTypes"></param>
        /// <param name="builtTrees"></param>
        private void MedicineTypeTraversalToBuildTree(V_HIS_MEDICINE_TYPE child, List<V_HIS_MEDICINE_TYPE> allMedicineTypes, List<HisMedicineInStockSDO> builtTrees, string nodeIdPrefix)
        {
            if (builtTrees == null)
            {
                builtTrees = new List<HisMedicineInStockSDO>();
            }

            //Tim medicine_type la cha cua "child"
            if (child.PARENT_ID.HasValue)
            {
                string nodeId = nodeIdPrefix + MEDICINE_TYPE_PREFIX + child.PARENT_ID.Value;
                HisMedicineInStockSDO sdo = builtTrees.Where(t => t.NodeId == nodeId).FirstOrDefault();
                V_HIS_MEDICINE_TYPE parent = allMedicineTypes.Where(o => o.ID == child.PARENT_ID).SingleOrDefault();

                //Neu chua co thi tao moi
                //Neu da co trong danh sach "builtTrees" thi cap nhat lai so luong
                if (sdo == null)
                {
                    if (parent != null)
                    {
                        Mapper.CreateMap<V_HIS_MEDICINE_TYPE, HisMedicineInStockSDO>();
                        sdo = Mapper.Map<HisMedicineInStockSDO>(parent);
                        sdo.NodeId = nodeId;
                        sdo.ParentNodeId = parent.PARENT_ID.HasValue ? nodeIdPrefix + MEDICINE_TYPE_PREFIX + parent.PARENT_ID : null;
                        sdo.isTypeNode = true;
                        sdo.MEDI_STOCK_ID = null;//set null tranh bi set sai du lieu khi dung mapper (vi trong HIS_MATERIAL_TYPE ko co MEDI_STOCK_ID)

                        builtTrees.Add(sdo);
                        sdo.TotalAmount = builtTrees.Where(o => o.ParentNodeId == sdo.NodeId).Sum(o => o.TotalAmount);
                        sdo.AvailableAmount = builtTrees.Where(o => o.ParentNodeId == sdo.NodeId).Sum(o => o.AvailableAmount);
                        this.MedicineTypeTraversalToBuildTree(parent, allMedicineTypes, builtTrees, nodeIdPrefix);
                    }
                }
                else
                {
                    sdo.TotalAmount = builtTrees.Where(o => o.ParentNodeId == sdo.NodeId).Sum(o => o.TotalAmount);
                    sdo.AvailableAmount = builtTrees.Where(o => o.ParentNodeId == sdo.NodeId).Sum(o => o.AvailableAmount);
                    this.MedicineTypeTraversalToBuildTree(parent, allMedicineTypes, builtTrees, nodeIdPrefix);
                }
            }
        }

        /// <summary>
        /// Sap xep theo cac thu tu uu tien sau:
        /// - Danh sach co so luong duoi muc canh bao nhung co amount > 0
        /// - Danh sach co so luong tren muc canh bao
        /// - Danh sach co so luong lon hon 0 nhung ko co muc canh bao
        /// - Danh sach co so luong bang 0
        /// - Sap xep theo NUM_ORDER
        /// </summary>
        /// <param name="listToSort"></param>
        /// <param name="all"></param>
        /// <param name="sortedList"></param>
        private void InStockMedicineTraversalToSortByAmount(List<HisMedicineInStockSDO> listToSort, List<HisMedicineInStockSDO> all, List<HisMedicineInStockSDO> sortedList)
        {
            if (sortedList == null)
            {
                sortedList = new List<HisMedicineInStockSDO>();
            }

            if (listToSort != null && listToSort.Count > 0)
            {
                //Danh sach co so luong duoi muc canh bao nhung co amount > 0
                List<HisMedicineInStockSDO> lessThanWarning = listToSort
                    .Where(o => o.ALERT_MIN_IN_STOCK.HasValue && o.TotalAmount.HasValue
                        && o.TotalAmount <= o.ALERT_MIN_IN_STOCK && o.TotalAmount > 0)
                    .OrderByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();

                //Danh sach co so luong tren muc canh bao
                List<HisMedicineInStockSDO> greaterThanWarning = listToSort
                    .Where(o => o.ALERT_MIN_IN_STOCK.HasValue
                        && o.TotalAmount.HasValue && o.TotalAmount > o.ALERT_MIN_IN_STOCK)
                    .OrderByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();

                //Danh sach co so luong lon hon 0 nhung ko co muc canh bao
                List<HisMedicineInStockSDO> greaterThan0AndNoWarning = listToSort
                    .Where(o => !o.ALERT_MIN_IN_STOCK.HasValue
                        && o.TotalAmount.HasValue && o.TotalAmount > 0)
                    .OrderByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();
                //Danh sach co so luong bang 0
                List<HisMedicineInStockSDO> equal0 = listToSort
                    .Where(o => !o.TotalAmount.HasValue || o.TotalAmount == 0)
                    .OrderBy(o => o.ALERT_MIN_IN_STOCK)
                    .ThenByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();

                sortedList.AddRange(lessThanWarning);
                sortedList.AddRange(greaterThanWarning);
                sortedList.AddRange(greaterThan0AndNoWarning);
                sortedList.AddRange(equal0);

                foreach (HisMedicineInStockSDO tmp in listToSort)
                {
                    List<HisMedicineInStockSDO> newListToSort = all.Where(o => o.ParentNodeId == tmp.NodeId).ToList();
                    InStockMedicineTraversalToSortByAmount(newListToSort, all, sortedList);
                }
            }
        }

        /// <summary>
        /// Sap xep theo cac thu tu uu tien sau:
        /// - Thuoc co han su dung nam trong khoang canh bao so voi ngay hien tai (tu nho den lon)
        /// - Thuoc co han su dung chua nam trong khoang canh bao so voi ngay hien tai (tu nho den lon)
        /// - Thuoc ko co thong tin han su dung
        /// - Sap xep theo NUM_ORDER
        /// </summary>
        /// <param name="listToSort"></param>
        /// <param name="all"></param>
        /// <param name="sortedList"></param>
        private void InStockMedicineTraversalToSortByExpiredDate(List<HisMedicineInStockSDO> listToSort, List<HisMedicineInStockSDO> all, List<HisMedicineInStockSDO> sortedList)
        {
            if (sortedList == null)
            {
                sortedList = new List<HisMedicineInStockSDO>();
            }

            if (listToSort != null && listToSort.Count > 0)
            {
                DateTime now = DateTime.Now;
                //Thuoc co han su dung nam trong khoang canh bao so voi ngay hien tai (tu nho den lon)
                List<HisMedicineInStockSDO> inWarningRange = listToSort
                    .Where(o => o.ALERT_EXPIRED_DATE.HasValue
                        && o.EXPIRED_DATE.HasValue
                        && Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).HasValue
                        && Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).Value.AddDays(-1 * o.ALERT_EXPIRED_DATE.Value) <= now)
                    .OrderBy(o => Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).Value.AddDays(-1 * o.ALERT_EXPIRED_DATE.Value))
                    .ThenByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();

                //Thuoc co han su dung chua nam trong khoang canh bao so voi ngay hien tai (tu nho den lon)
                List<HisMedicineInStockSDO> outWarningRange = listToSort
                    .Where(o => o.ALERT_EXPIRED_DATE.HasValue
                        && o.EXPIRED_DATE.HasValue
                        && Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).HasValue
                        && Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).Value.AddDays(-1 * o.ALERT_EXPIRED_DATE.Value) > now)
                    .OrderBy(o => Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).Value.AddDays(-1 * o.ALERT_EXPIRED_DATE.Value))
                    .ThenByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();

                //Thuoc ko co thong tin canh bao han su dung
                List<HisMedicineInStockSDO> noAlert = listToSort
                    .Where(o => !o.ALERT_EXPIRED_DATE.HasValue
                        || !o.EXPIRED_DATE.HasValue
                        || !Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime((long)o.EXPIRED_DATE.Value).HasValue)
                    .OrderByDescending(o => o.NUM_ORDER)
                    .ThenBy(o => o.MEDICINE_TYPE_NAME)
                    .ToList();

                sortedList.AddRange(inWarningRange);
                sortedList.AddRange(outWarningRange);
                sortedList.AddRange(noAlert);

                foreach (HisMedicineInStockSDO tmp in listToSort)
                {
                    List<HisMedicineInStockSDO> newListToSort = all.Where(o => o.ParentNodeId == tmp.NodeId).ToList();
                    InStockMedicineTraversalToSortByExpiredDate(newListToSort, all, sortedList);
                }
            }
        }

        private List<HIS_MEDICINE_PATY> GetMedicinePaty(List<V_HIS_MEDICINE_BEAN> vMedicineBeans, HisMedicineStockViewFilter filter)
        {
            List<HIS_MEDICINE_PATY> rs = null;
            if (IsNotNullOrEmpty(vMedicineBeans) && filter.INCLUDE_EXP_PRICE && filter.EXP_PATIENT_TYPE_ID.HasValue)
            {
                List<long> medicineIds = vMedicineBeans.Where(o => !o.TDL_IS_SALE_EQUAL_IMP_PRICE.HasValue || o.TDL_IS_SALE_EQUAL_IMP_PRICE.Value != Constant.IS_TRUE).Select(s => s.MEDICINE_ID).Distinct().ToList();
                if (IsNotNullOrEmpty(medicineIds))
                {
                    HisMedicinePatyFilterQuery mediPatyFilter = new HisMedicinePatyFilterQuery();
                    mediPatyFilter.MEDICINE_IDs = medicineIds;
                    mediPatyFilter.PATIENT_TYPE_ID = filter.EXP_PATIENT_TYPE_ID.Value;
                    mediPatyFilter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                    rs = new HisMedicinePatyGet().Get(mediPatyFilter);
                }
            }

            return rs;
        }
    }
}
