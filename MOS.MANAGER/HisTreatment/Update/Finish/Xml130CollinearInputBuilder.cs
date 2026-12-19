using His.Bhyt.ExportXml.XML130;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBaby;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisDebate;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMedimateUsed;
using MOS.MANAGER.HisHivTreatment;
using MOS.MANAGER.HisMedicalAssessment;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServPttt;
using MOS.MANAGER.HisSereServSuin;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisTracking;
using MOS.MANAGER.HisTuberculosisTreat;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Update.Finish
{
    /// <summary>
    /// vCong 64225 (PT-57) - Dung dau vao bo ket xuat XML 130 (His.Bhyt.ExportXml.XML130) cho MOT ho so tren may chu,
    /// de tu dong xuat XML thong tuyen theo chuan 3176 khi ket thuc dieu tri / luu tam.
    ///
    /// Nap du lieu dung theo cach man Xuat XML 130 (HIS.Desktop.Plugins.ExportXmlQD130, ham BuildInputAdoForXml)
    /// va ban mot-ho-so cua no tai man Ket thuc dieu tri (HIS.Desktop.Plugins.Library.XmlPrecheck, XmlPrecheckSingleLoader).
    /// ⚠️ Giu dong bo voi hai noi tren khi ben do doi quy tac nap du lieu.
    /// </summary>
    internal class Xml130CollinearInputBuilder : BusinessBase
    {
        internal const string KEY_QD130_CONNECTION_INFO = "HIS.QD_130_BYT.CONNECTION_INFO";
        internal const string KEY_QD130_XML1_MA_KHOA_OPTION = "HIS.QD_130_BYT.XML1.MA_KHOA_OPTION";
        internal const string KEY_QD130_LAY_CA_DVU_0_DONG = "HIS.QD_130_BYT.LAY_CA_DVU_0_DONG";

        internal const string MSG_KHONG_DOC_DUOC_HO_SO = "Không đọc được hồ sơ điều trị";
        internal const string MSG_KHONG_CO_DICH_VU = "Hồ sơ không có dịch vụ đủ điều kiện xuất XML";

        //Oracle chi cho toi da 1000 phan tu trong mot menh de IN (ORA-01795)
        private const int MAX_IN_CLAUSE_SIZE = 1000;

        /// <summary>
        /// Nap toan bo du lieu cua ho so va dung InputADO (IS_3176 = true, khong ky so).
        /// activeConfigs: moi HIS_CONFIG dang hieu luc (truyen nguyen cho thu vien nhu man Xuat XML 130).
        /// effectiveConfigs: moi khoa mot dong, da chon theo chi nhanh (xem ResolveEffectiveConfigs) - dung de doc khoa.
        /// Tra ve null khi khong dung duoc - ly do nghiep vu ghi vao messageError.
        /// </summary>
        internal InputADO Build(long treatmentId, List<HIS_CONFIG> activeConfigs, Dictionary<string, HIS_CONFIG> effectiveConfigs, ref string messageError)
        {
            try
            {
                V_HIS_TREATMENT_12 treatment = new HisTreatmentGet().GetView12ById(treatmentId);
                if (treatment == null)
                {
                    messageError = MSG_KHONG_DOC_DUOC_HO_SO;
                    LogSystem.Warn("Xml130Collinear - Khong doc duoc V_HIS_TREATMENT_12 cua ho so " + treatmentId);
                    return null;
                }

                //Dong dich vu: mac dinh khong loc theo doi tuong thanh toan (nhu man Xuat XML 130 khi de trong o Doi tuong thanh toan).
                //MOS.HIS_TREATMENT.XML_COLLINEAR.ONLY_BHYT_PATIENT_TYPE = 1: chi lay dich vu doi tuong thanh toan BHYT,
                //khop XML gui cong khi man Xuat XML 130 chon Doi tuong TT = BHYT (TKT-949).
                HisSereServView2FilterQuery ssFilter = new HisSereServView2FilterQuery();
                ssFilter.TREATMENT_ID = treatmentId;
                if (HisTreatmentCFG.IS_XML_COLLINEAR_ONLY_BHYT_PATIENT_TYPE)
                {
                    ssFilter.PATIENT_TYPE_ID = HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
                }
                List<V_HIS_SERE_SERV_2> sereServs = new HisSereServGet().GetView2(ssFilter) ?? new List<V_HIS_SERE_SERV_2>();

                //Cung bo loc dong dich vu voi man Xuat XML 130 (UCExportXml - lop loc 1)
                bool allowZeroPrice = GetConfigValue(effectiveConfigs, KEY_QD130_LAY_CA_DVU_0_DONG) == "1";
                List<V_HIS_SERE_SERV_2> usable = sereServs
                    .Where(o => o != null
                        && o.TDL_TREATMENT_ID.HasValue && o.TDL_TREATMENT_ID.Value == treatmentId
                        && o.AMOUNT > 0
                        && o.IS_EXPEND != Constant.IS_TRUE
                        && ((o.IS_NO_EXECUTE != Constant.IS_TRUE && (allowZeroPrice ? o.PRICE >= 0 : o.PRICE > 0))
                            || o.IS_NO_EXECUTE == Constant.IS_TRUE))
                    .ToList();

                LogSystem.Info("Xml130Collinear - Ho so " + treatmentId + ": " + sereServs.Count + " dong dich vu" + (HisTreatmentCFG.IS_XML_COLLINEAR_ONLY_BHYT_PATIENT_TYPE ? " (chi doi tuong thanh toan BHYT)" : "") + ", du dieu kien xuat: " + usable.Count);
                if (usable.Count == 0)
                {
                    messageError = MSG_KHONG_CO_DICH_VU;
                    return null;
                }

                InputADO ado = new InputADO();
                ado.Treatment = treatment;
                ado.ListSereServ = usable;
                ado.ListPatientTypeAlter = NullIfEmpty(new HisPatientTypeAlterGet().GetViewByTreatmentId(treatmentId));
                ado.ListDhst = NullIfEmpty(new HisDhstGet().GetByTreatmentId(treatmentId));
                ado.ListTracking = NullIfEmpty(new HisTrackingGet().GetByTreatmentId(treatmentId));
                ado.ListDebate = NullIfEmpty(new HisDebateGet().GetByTreatmentId(treatmentId));
                ado.ListBedLog = NullIfEmpty(new HisBedLogGet().GetViewByTreatmentId(treatmentId));
                ado.ListBaby = NullIfEmpty(new HisBabyGet().GetViewByTreatmentId(treatmentId));
                ado.ListSereServTein = NullIfEmpty(new HisSereServTeinGet().GetViewByTreatmentId(treatmentId));
                ado.ListSereServPttt = NullIfEmpty(new HisSereServPtttGet().GetViewByTreatmentId(treatmentId));

                HisMedicalAssessmentViewFilterQuery maFilter = new HisMedicalAssessmentViewFilterQuery();
                maFilter.TREATMENT_ID = treatmentId;
                ado.ListMedicalAssessment = NullIfEmpty(new HisMedicalAssessmentGet().GetView(maFilter));

                HisSereServSuinViewFilterQuery suinFilter = new HisSereServSuinViewFilterQuery();
                suinFilter.TDL_TREATMENT_IDs = new List<long> { treatmentId };
                ado.vSereServSuin = NullIfEmpty(new HisSereServSuinGet().GetView(suinFilter));

                //Ekip theo dong dich vu (lay theo toan bo dong cua ho so nhu man Xuat XML 130)
                List<long> ekipIds = sereServs.Where(o => o.EKIP_ID.HasValue && o.EKIP_ID.Value != 0)
                    .Select(o => o.EKIP_ID.Value).Distinct().ToList();
                if (ekipIds.Count > 0)
                {
                    List<HIS_EKIP_USER> ekips = new List<HIS_EKIP_USER>();
                    foreach (List<long> part in Chunk(ekipIds))
                    {
                        List<HIS_EKIP_USER> got = new HisEkipUserGet().GetByEkipIds(part);
                        if (got != null)
                        {
                            ekips.AddRange(got);
                        }
                    }
                    ado.ListEkipUser = ekips.Count > 0 ? ekips.Distinct().ToList() : null;
                }

                HisHivTreatmentFilterQuery hivFilter = new HisHivTreatmentFilterQuery();
                hivFilter.TREATMENT_ID = treatmentId;
                List<HIS_HIV_TREATMENT> hivs = new HisHivTreatmentGet().Get(hivFilter);
                if (hivs != null && hivs.Count > 0)
                {
                    ado.HivTreatment = hivs.OrderBy(o => o.ID).Last();
                }

                HisTuberculosisTreatFilterQuery tbFilter = new HisTuberculosisTreatFilterQuery();
                tbFilter.TREATMENT_ID = treatmentId;
                List<HIS_TUBERCULOSIS_TREAT> tbs = new HisTuberculosisTreatGet().Get(tbFilter);
                if (tbs != null && tbs.Count > 0)
                {
                    ado.TuberculosisTreat = tbs.OrderBy(o => o.ID).Last();
                }

                ado.ListExpMedimateUsed = this.LoadExpMedimateUsed(sereServs, usable);

                //Danh muc - lay tu du lieu dem cua MOS
                ado.TotalMaterialTypeData = HisMaterialTypeCFG.DATA;
                ado.TotalHeinMediOrgData = HisMediOrgCFG.DATA;
                ado.TotalConfigData = activeConfigs;
                ado.TotalPatientTypeData = HisPatientTypeCFG.DATA;
                ado.TotalIcdData = HisIcdCFG.DATA;
                ado.TotalSericeData = HisServiceCFG.DATA_VIEW;
                ado.TotalEmployeeData = new HisEmployeeGet().Get(new HisEmployeeFilterQuery());
                ado.TotalMachineData = HisMachineCFG.DATA;
                if (GetConfigValue(effectiveConfigs, KEY_QD130_XML1_MA_KHOA_OPTION) == "1")
                {
                    ado.ListDepartment = HisDepartmentCFG.DATA;
                }

                //Tham so ket noi Cong BHXH: luong nay KHONG gui cong, nhung bo dung tep van doc mot so tham so tu day
                string[] qd130 = ReadQd130ConnectionParts(effectiveConfigs);
                ado.serverInfo = new ServerInfo
                {
                    Address = qd130[0],
                    Username = qd130[1],
                    Password = qd130[2],
                    TypeXml = qd130[3],
                    Xml130Api = qd130[4],
                    XmlGdykApi = qd130[5]
                };

                //Chuan 3176 (nhu o "XML 3176" duoc tich tai man Xuat XML 130). Khong ky so: delegateSignXml de trong.
                ado.IS_3176 = true;
                return ado;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = MSG_KHONG_DOC_DUOC_HO_SO;
                return null;
            }
        }

        /// <summary>
        /// HIS_EXP_MEDIMATE_USED theo dong xuat kho cua ho so - cung quy tac voi ThreadGetSereServ2 tai man Xuat XML 130:
        /// thuoc loc theo danh sach EXP_MEST_MEDICINE_ID, vat tu chi lay dong Mau / Che pham mau (tung EXP_MEST_MATERIAL_ID).
        /// Sau do chi giu ban ghi khop voi cac dong dich vu dua vao XML (BuildExpMedimateUsedOfTreatment), bo trung theo ID.
        /// </summary>
        private List<HIS_EXP_MEDIMATE_USED> LoadExpMedimateUsed(List<V_HIS_SERE_SERV_2> sereServs, List<V_HIS_SERE_SERV_2> usable)
        {
            List<HIS_EXP_MEDIMATE_USED> result = new List<HIS_EXP_MEDIMATE_USED>();
            try
            {
                Dictionary<long, HIS_EXP_MEDIMATE_USED> usedById = new Dictionary<long, HIS_EXP_MEDIMATE_USED>();

                List<long> medicineIds = sereServs.Where(o => o.EXP_MEST_MEDICINE_ID.HasValue)
                    .Select(o => o.EXP_MEST_MEDICINE_ID.Value).Distinct().ToList();
                foreach (List<long> part in Chunk(medicineIds))
                {
                    HisExpMedimateUsedFilterQuery filter = new HisExpMedimateUsedFilterQuery();
                    filter.EXP_MEST_MEDICINE_IDs = part;
                    Collect(usedById, new HisExpMedimateUsedGet().Get(filter));
                }

                List<long> materialIds = sereServs.Where(o => o.EXP_MEST_MATERIAL_ID.HasValue
                        && o.TDL_HEIN_SERVICE_TYPE_ID.HasValue
                        && (o.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU
                            || o.TDL_HEIN_SERVICE_TYPE_ID.Value == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CPM))
                    .Select(o => o.EXP_MEST_MATERIAL_ID.Value).Distinct().ToList();
                foreach (long materialId in materialIds)
                {
                    HisExpMedimateUsedFilterQuery filter = new HisExpMedimateUsedFilterQuery();
                    filter.EXP_MEST_MATERIAL_ID = materialId;
                    Collect(usedById, new HisExpMedimateUsedGet().Get(filter));
                }

                if (usedById.Count == 0)
                {
                    return result;
                }

                Dictionary<long, List<HIS_EXP_MEDIMATE_USED>> byMedicine = new Dictionary<long, List<HIS_EXP_MEDIMATE_USED>>();
                Dictionary<long, List<HIS_EXP_MEDIMATE_USED>> byMaterial = new Dictionary<long, List<HIS_EXP_MEDIMATE_USED>>();
                foreach (HIS_EXP_MEDIMATE_USED u in usedById.Values)
                {
                    if (u.EXP_MEST_MEDICINE_ID.HasValue)
                    {
                        Add(byMedicine, u.EXP_MEST_MEDICINE_ID.Value, u);
                    }
                    if (u.EXP_MEST_MATERIAL_ID.HasValue)
                    {
                        Add(byMaterial, u.EXP_MEST_MATERIAL_ID.Value, u);
                    }
                }

                foreach (V_HIS_SERE_SERV_2 ss in usable)
                {
                    List<HIS_EXP_MEDIMATE_USED> found;
                    if (ss.EXP_MEST_MEDICINE_ID.HasValue && byMedicine.TryGetValue(ss.EXP_MEST_MEDICINE_ID.Value, out found))
                    {
                        result.AddRange(found);
                    }
                    if (ss.EXP_MEST_MATERIAL_ID.HasValue && byMaterial.TryGetValue(ss.EXP_MEST_MATERIAL_ID.Value, out found))
                    {
                        result.AddRange(found);
                    }
                }
                result = result.GroupBy(o => o.ID).Select(g => g.First()).ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error("Xml130Collinear - Nap HIS_EXP_MEDIMATE_USED loi: " + ex);
            }
            return result;
        }

        private static void Collect(Dictionary<long, HIS_EXP_MEDIMATE_USED> usedById, List<HIS_EXP_MEDIMATE_USED> items)
        {
            if (items == null)
            {
                return;
            }
            foreach (HIS_EXP_MEDIMATE_USED u in items)
            {
                if (u != null)
                {
                    usedById[u.ID] = u;
                }
            }
        }

        private static void Add(Dictionary<long, List<HIS_EXP_MEDIMATE_USED>> dic, long key, HIS_EXP_MEDIMATE_USED item)
        {
            List<HIS_EXP_MEDIMATE_USED> list;
            if (!dic.TryGetValue(key, out list))
            {
                list = new List<HIS_EXP_MEDIMATE_USED>();
                dic[key] = list;
            }
            list.Add(item);
        }

        private static List<T> NullIfEmpty<T>(List<T> items)
        {
            return items != null && items.Count > 0 ? items : null;
        }

        private static IEnumerable<List<long>> Chunk(List<long> ids)
        {
            for (int i = 0; i < ids.Count; i += MAX_IN_CLAUSE_SIZE)
            {
                yield return ids.Skip(i).Take(MAX_IN_CLAUSE_SIZE).ToList();
            }
        }

        /// <summary>
        /// Moi khoa cau hinh mot dong theo chi nhanh dang lam viec: chi xet dong chung (BRANCH_ID trong) va dong dung chi
        /// nhanh, uu tien dong dung chi nhanh - giong may tram (ConfigLoader chi nap 2 loai dong nay) va cac CFG cua MOS
        /// (vd HisCsdl4750CFG.ConnectionInfo).
        /// </summary>
        internal static Dictionary<string, HIS_CONFIG> ResolveEffectiveConfigs(List<HIS_CONFIG> activeConfigs, long? branchId)
        {
            Dictionary<string, HIS_CONFIG> result = new Dictionary<string, HIS_CONFIG>();
            if (activeConfigs == null)
            {
                return result;
            }
            foreach (HIS_CONFIG config in activeConfigs)
            {
                if (config == null || String.IsNullOrWhiteSpace(config.KEY))
                {
                    continue;
                }
                bool isBranchRow = config.BRANCH_ID.HasValue;
                if (isBranchRow && (!branchId.HasValue || config.BRANCH_ID.Value != branchId.Value))
                {
                    continue;
                }
                HIS_CONFIG current;
                if (!result.TryGetValue(config.KEY, out current) || (isBranchRow && !current.BRANCH_ID.HasValue))
                {
                    result[config.KEY] = config;
                }
            }
            return result;
        }

        /// <summary>Gia tri hieu luc cua khoa cau hinh: VALUE, trong thi DEFAULT_VALUE (giong ConfigUtil may tram)</summary>
        internal static string GetConfigValue(Dictionary<string, HIS_CONFIG> effectiveConfigs, string key)
        {
            HIS_CONFIG config;
            if (effectiveConfigs == null || !effectiveConfigs.TryGetValue(key, out config) || config == null)
            {
                return null;
            }
            return !String.IsNullOrEmpty(config.VALUE) ? config.VALUE : (config.DEFAULT_VALUE ?? "");
        }

        /// <summary>
        /// Sau thanh phan cua khoa HIS.QD_130_BYT.CONNECTION_INFO: dia chi, tai khoan, mat khau, loai tep XML,
        /// duong dan XML 130, duong dan XML giam dinh y khoa. Thieu thi tra chuoi rong.
        /// </summary>
        private static string[] ReadQd130ConnectionParts(Dictionary<string, HIS_CONFIG> configs)
        {
            string[] parts = new string[6] { "", "", "", "", "", "" };
            string raw = GetConfigValue(configs, KEY_QD130_CONNECTION_INFO);
            if (String.IsNullOrWhiteSpace(raw))
            {
                return parts;
            }
            string[] source = raw.Split('|');
            for (int i = 0; i < parts.Length && i < source.Length; i++)
            {
                parts[i] = (source[i] ?? "").Trim();
            }
            return parts;
        }
    }
}
