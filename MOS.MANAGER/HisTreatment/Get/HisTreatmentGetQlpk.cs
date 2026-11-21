using AutoMapper;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisServiceReqMety;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentGet : GetBase
    {
        private const int MaxReqCount = 100;

        internal List<ThongTinBenhNhanQlpkSDO> GetThongTinBenhNhanQlpk(string id, string tukhoa)
        {
            List<ThongTinBenhNhanQlpkSDO> result = new List<ThongTinBenhNhanQlpkSDO>();
            try
            {
                if (!IsNotNull(id) && !IsNotNull(tukhoa))
                {
                    return result;
                }
                string text = "SELECT PATIENT_CODE AS \"mabn\", VIR_PATIENT_NAME AS \"hoten\", SUBSTR(TO_CHAR(DOB),0,4) AS \"namsinh\", (CASE WHEN GENDER_ID = 1 THEN 1 ELSE 0 END) AS \"phai\", NVL(CCCD_NUMBER,CMND_NUMBER) AS \"cmnd\", ETHNIC_NAME AS \"dantoc\", PROVINCE_NAME AS \"tentt\", DISTRICT_NAME AS \"tenquan\", COMMUNE_NAME AS \"tenpxa\", ADDRESS AS \"thon\", NVL(MOBILE,PHONE) AS \"didong\" FROM HIS_PATIENT ";
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                if (IsNotNull(id))
                {
                    dictionary["pcode"] = id;
                    text += " WHERE PATIENT_CODE = :pcode";
                }
                else
                {
                    string value = "%" + tukhoa.ToLower() + "%";
                    text = text + " WHERE LOWER(VIR_PATIENT_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(MOBILE) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(PHONE) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(PROVINCE_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(DISTRICT_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(COMMUNE_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(ADDRESS) LIKE :" + SqlBind.AddP(dictionary, value);
                }
                result = DAOWorker.SqlDAO.GetSql<ThongTinBenhNhanQlpkSDO>(text, dictionary);
                if (result == null)
                {
                    LogSystem.Error($"khong tim thay benh nhan theo dieu kien loc id:{id}, tukhoa:{tukhoa}");
                    LogSystem.Error("_____query: " + text);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
                base.param.HasException = true;
            }
            return result;
        }

        internal List<DanhSachDangKyKhamQlpkSDO> GetDanhSachDangKyKhamQlpk(string fromdate, string todate, string trangthai, string tukhoa)
        {
            List<DanhSachDangKyKhamQlpkSDO> result = new List<DanhSachDangKyKhamQlpkSDO>();
            try
            {
                if (!IsNotNull(fromdate) && !IsNotNull(todate))
                {
                    return result;
                }
                string text = "SELECT P.PATIENT_CODE AS \"mabn\", P.VIR_PATIENT_NAME AS \"hoten\", SUBSTR(TO_CHAR(P.DOB),0,4) AS \"namsinh\", (CASE WHEN P.GENDER_ID = 1 THEN '1' ELSE '0' END) AS \"phai\", NVL(P.CCCD_NUMBER,P.CMND_NUMBER) AS \"cmnd\", P.ETHNIC_NAME AS \"dantoc\", P.PROVINCE_NAME AS \"tentt\", P.DISTRICT_NAME AS \"tenquan\", P.COMMUNE_NAME AS \"tenpxa\", P.ADDRESS AS \"thon\", NVL(P.MOBILE,P.PHONE) AS \"didong\",TO_DATE(T.IN_TIME, 'YYYYMMDDHH24MISS') AS \"ngayud\", T.ICD_CODE AS \"maicd\", NULL AS \"vviet\" FROM HIS_TREATMENT T JOIN HIS_PATIENT P ON T.PATIENT_ID = P.ID WHERE EXISTS (SELECT 1 FROM HIS_SERVICE_REQ WHERE T.ID = TREATMENT_ID AND IS_DELETE = 0 AND SERVICE_REQ_TYPE_ID = 1 AND (IS_NO_EXECUTE IS NULL OR IS_NO_EXECUTE <> 1))";
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                if (IsNotNull(fromdate))
                {
                    text += string.Format(" AND T.IN_TIME >= :{0}", SqlBind.AddP(dictionary, ConvertTimeStringToTimeNumber(fromdate, "000000")));
                }
                if (IsNotNull(todate))
                {
                    text += string.Format(" AND T.IN_TIME <= :{0}", SqlBind.AddP(dictionary, ConvertTimeStringToTimeNumber(todate, "235959")));
                }
                if (IsNotNull(trangthai))
                {
                    if (!(trangthai == "1"))
                    {
                        if (trangthai == "2")
                        {
                            text += " AND NOT EXISTS (SELECT 1 FROM HIS_SERVICE_REQ WHERE T.ID = TREATMENT_ID AND IS_DELETE = 0 AND SERVICE_REQ_TYPE_ID = 1 AND (IS_NO_EXECUTE IS NULL OR IS_NO_EXECUTE <> 1) AND START_TIME IS NOT NULL)";
                        }
                    }
                    else
                    {
                        text += " AND EXISTS (SELECT 1 FROM HIS_SERVICE_REQ WHERE T.ID = TREATMENT_ID AND IS_DELETE = 0 AND SERVICE_REQ_TYPE_ID = 1 AND (IS_NO_EXECUTE IS NULL OR IS_NO_EXECUTE <> 1) AND START_TIME IS NOT NULL)";
                    }
                }
                if (IsNotNull(tukhoa))
                {
                    string value = "%" + tukhoa.ToLower() + "%";
                    text = text + " AND (LOWER(P.VIR_PATIENT_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(P.MOBILE) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(P.PHONE) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(P.PROVINCE_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(P.DISTRICT_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(P.COMMUNE_NAME) LIKE :" + SqlBind.AddP(dictionary, value);
                    text = text + " OR LOWER(P.ADDRESS) LIKE :" + SqlBind.AddP(dictionary, value) + ")";
                }
                result = DAOWorker.SqlDAO.GetSql<DanhSachDangKyKhamQlpkSDO>(text, dictionary);
                if (result == null)
                {
                    result = new List<DanhSachDangKyKhamQlpkSDO>();
                    LogSystem.Error($"khong tim thay danh sach dang ky kham theo dieu kien loc fromdate:{fromdate}, todate:{todate}, trangthai:{trangthai},  tukhoa:{tukhoa}");
                    LogSystem.Error("_____query: " + text);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
                base.param.HasException = true;
            }
            return result;
        }

        internal List<DuLieuDonThuocQlpkSDO> GetDuLieuDonThuocQlpk(string id, string date)
        {
            List<DuLieuDonThuocQlpkSDO> list = new List<DuLieuDonThuocQlpkSDO>();
            try
            {
                if (!IsNotNull(id) && !IsNotNull(date))
                {
                    return list;
                }
                Mapper.CreateMap<DuLieuDonThuocQlpkSDO, DuLieuDonThuocQlpkSDO>();
                string format = "SELECT P.PATIENT_CODE AS \"mabn\", P.VIR_PATIENT_NAME AS \"hoten\", SUBSTR(TO_CHAR(P.DOB),0,4) AS \"namsinh\", (CASE WHEN P.GENDER_ID = 1 THEN 1 ELSE 0 END) AS \"phai\", NVL(P.CCCD_NUMBER,P.CMND_NUMBER) AS \"cmnd\", T.TDL_HEIN_CARD_NUMBER AS \"sothe\", P.ETHNIC_NAME AS \"dantoc\", P.PROVINCE_NAME AS \"tentt\", P.DISTRICT_NAME AS \"tenquan\", P.COMMUNE_NAME AS \"tenpxa\", P.ADDRESS AS \"thon\", TO_DATE(T.IN_TIME, 'YYYYMMDDHH24MISS') AS \"ngaykham\", T.ICD_NAME AS \"chandoan\", T.ADVISE AS \"ghichu\", T.DOCTOR_LOGINNAME AS \"mabacsy\", T.DOCTOR_USERNAME AS \"bacsy\", (SELECT PATIENT_TYPE_NAME FROM HIS_PATIENT_TYPE WHERE ID = T.TDL_PATIENT_TYPE_ID) AS \"doituong\" FROM HIS_TREATMENT T JOIN HIS_PATIENT P ON T.PATIENT_ID = P.ID WHERE TDL_PATIENT_CODE = :{0} AND IN_DATE = :{1}";
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                format = string.Format(format, SqlBind.AddP(dictionary, id), SqlBind.AddP(dictionary, ConvertTimeStringToTimeNumber(date, "000000")));
                List<DuLieuDonThuocQlpkSDO> sql = DAOWorker.SqlDAO.GetSql<DuLieuDonThuocQlpkSDO>(format, dictionary);
                LogSystem.Debug("GetDuLieuDonThuocQlpk__________1");
                if (sql == null)
                {
                    LogSystem.Error($"khong tim thay benh nhan theo dieu kien loc id:{id}, date:{date}");
                    LogSystem.Error("_____query: " + format);
                }
                else
                {
                    List<string> list2 = sql.Select((DuLieuDonThuocQlpkSDO s) => s.mabn).ToList();
                    Dictionary<string, object> expMestParams = new Dictionary<string, object>();
                    string arg = string.Join(",", list2.Select((string c) => ":" + SqlBind.AddP(expMestParams, c)));
                    string sql2 = $"SELECT * FROM HIS_EXP_MEST WHERE TDL_PATIENT_CODE IN ({arg}) AND SERVICE_REQ_ID IS NOT NULL";
                    LogSystem.Debug("GetDuLieuDonThuocQlpk__________2");
                    List<HIS_EXP_MEST> list3 = ((list2.Count > 0) ? DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST>(sql2, expMestParams) : null);
                    if (IsNotNullOrEmpty(list3))
                    {
                        List<HIS_EXP_MEST_MEDICINE> list4 = new List<HIS_EXP_MEST_MEDICINE>();
                        List<HIS_SERVICE_REQ_METY> list5 = new List<HIS_SERVICE_REQ_METY>();
                        List<HIS_EXP_MEST_MATERIAL> list6 = new List<HIS_EXP_MEST_MATERIAL>();
                        List<HIS_SERVICE_REQ_MATY> list7 = new List<HIS_SERVICE_REQ_MATY>();
                        string query = "SELECT * FROM HIS_EXP_MEST_MEDICINE WHERE %IN_CLAUSE%";
                        string query2 = "SELECT * FROM HIS_EXP_MEST_MATERIAL WHERE %IN_CLAUSE%";
                        string query3 = "SELECT * FROM HIS_SERVICE_REQ_METY WHERE %IN_CLAUSE%";
                        string query4 = "SELECT * FROM HIS_SERVICE_REQ_MATY WHERE %IN_CLAUSE%";
                        int num = 0;
                        while (list3.Count - num > 0)
                        {
                            List<HIS_EXP_MEST> source = list3.Skip(num).Take(100).ToList();
                            num += 100;
                            string sql3 = DAOWorker.SqlDAO.AddInClause(source.Select((HIS_EXP_MEST s) => s.ID).ToList(), query, "EXP_MEST_ID");
                            List<HIS_EXP_MEST_MEDICINE> sql4 = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST_MEDICINE>(sql3, new object[0]);
                            if (IsNotNullOrEmpty(sql4))
                            {
                                list4.AddRange(sql4);
                            }
                            string sql5 = DAOWorker.SqlDAO.AddInClause(source.Select((HIS_EXP_MEST s) => s.ID).ToList(), query3, "SERVICE_REQ_ID");
                            List<HIS_SERVICE_REQ_METY> sql6 = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ_METY>(sql5, new object[0]);
                            if (IsNotNullOrEmpty(sql6))
                            {
                                list5.AddRange(sql6);
                            }
                            string sql7 = DAOWorker.SqlDAO.AddInClause(source.Select((HIS_EXP_MEST s) => s.ID).ToList(), query2, "EXP_MEST_ID");
                            List<HIS_EXP_MEST_MATERIAL> sql8 = DAOWorker.SqlDAO.GetSql<HIS_EXP_MEST_MATERIAL>(sql7, new object[0]);
                            if (IsNotNullOrEmpty(sql8))
                            {
                                list6.AddRange(sql8);
                            }
                            string sql9 = DAOWorker.SqlDAO.AddInClause(source.Select((HIS_EXP_MEST s) => s.ID).ToList(), query4, "SERVICE_REQ_ID");
                            List<HIS_SERVICE_REQ_MATY> sql10 = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ_MATY>(sql9, new object[0]);
                            if (IsNotNullOrEmpty(sql10))
                            {
                                list7.AddRange(sql10);
                            }
                        }
                        foreach (HIS_EXP_MEST expMest in list3)
                        {
                            List<HIS_EXP_MEST_MEDICINE> list8 = list4.Where((HIS_EXP_MEST_MEDICINE o) => o.EXP_MEST_ID == expMest.ID).ToList();
                            List<HIS_SERVICE_REQ_METY> list9 = list5.Where((HIS_SERVICE_REQ_METY o) => o.SERVICE_REQ_ID == expMest.SERVICE_REQ_ID).ToList();
                            List<HIS_EXP_MEST_MATERIAL> list10 = list6.Where((HIS_EXP_MEST_MATERIAL o) => o.EXP_MEST_ID == expMest.ID).ToList();
                            List<HIS_SERVICE_REQ_MATY> list11 = list7.Where((HIS_SERVICE_REQ_MATY o) => o.SERVICE_REQ_ID == expMest.SERVICE_REQ_ID).ToList();
                            DuLieuDonThuocQlpkSDO duLieuDonThuocQlpkSDO = sql.FirstOrDefault((DuLieuDonThuocQlpkSDO o) => o.mabn == expMest.TDL_PATIENT_CODE);
                            if (!IsNotNull(duLieuDonThuocQlpkSDO) || (!IsNotNullOrEmpty(list8) && !IsNotNullOrEmpty(list9) && !IsNotNullOrEmpty(list10) && !IsNotNullOrEmpty(list11)))
                            {
                                continue;
                            }
                            DuLieuDonThuocQlpkSDO duLieuDonThuocQlpkSDO2 = Mapper.Map<DuLieuDonThuocQlpkSDO>(duLieuDonThuocQlpkSDO);
                            duLieuDonThuocQlpkSDO2.ThuocDieuTri = new List<ThuocDieuTriQlpkSDO>();
                            long num2 = 1L;
                            if (IsNotNullOrEmpty(list8))
                            {
                                var list12 = (from o in list8
                                    group o by new { o.TDL_MEDICINE_TYPE_ID, o.PRICE, o.PATIENT_TYPE_ID, o.IS_EXPEND }).ToList();
                                foreach (var medi in list12)
                                {
                                    ThuocDieuTriQlpkSDO thuocDieuTriQlpkSDO = new ThuocDieuTriQlpkSDO();
                                    HIS_MEDICINE_TYPE medicineType = HisMedicineTypeCFG.DATA.FirstOrDefault((HIS_MEDICINE_TYPE o) => o.ID == medi.First().TDL_MEDICINE_TYPE_ID);
                                    if (IsNotNull(medicineType))
                                    {
                                        thuocDieuTriQlpkSDO.cachdung = medi.First().TUTORIAL;
                                        thuocDieuTriQlpkSDO.ten = medicineType.MEDICINE_TYPE_NAME;
                                        thuocDieuTriQlpkSDO.tenhc = medicineType.ACTIVE_INGR_BHYT_NAME;
                                        HIS_SERVICE_UNIT hIS_SERVICE_UNIT = HisServiceUnitCFG.DATA.FirstOrDefault((HIS_SERVICE_UNIT o) => o.ID == medicineType.TDL_SERVICE_UNIT_ID);
                                        if (IsNotNull(hIS_SERVICE_UNIT))
                                        {
                                            thuocDieuTriQlpkSDO.dang = hIS_SERVICE_UNIT.SERVICE_UNIT_NAME;
                                        }
                                        if (medi.First().IS_EXPEND == 1)
                                        {
                                            thuocDieuTriQlpkSDO.madoituong = 5L;
                                        }
                                        else if (medi.First().PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                                        {
                                            thuocDieuTriQlpkSDO.madoituong = 1L;
                                        }
                                        else if (medi.First().PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE)
                                        {
                                            thuocDieuTriQlpkSDO.madoituong = 2L;
                                        }
                                        else if (medi.First().PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__SERVICE)
                                        {
                                            thuocDieuTriQlpkSDO.madoituong = 8L;
                                        }
                                        else
                                        {
                                            thuocDieuTriQlpkSDO.madoituong = 4L;
                                        }
                                        thuocDieuTriQlpkSDO.ngayud = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(expMest.FINISH_TIME ?? expMest.CREATE_TIME.GetValueOrDefault()) ?? DateTime.Now;
                                        thuocDieuTriQlpkSDO.slyeucau = medi.Sum((HIS_EXP_MEST_MEDICINE s) => s.AMOUNT);
                                        thuocDieuTriQlpkSDO.tt = num2;
                                        duLieuDonThuocQlpkSDO2.ThuocDieuTri.Add(thuocDieuTriQlpkSDO);
                                        num2++;
                                    }
                                }
                            }
                            if (IsNotNullOrEmpty(list10))
                            {
                                var list13 = (from o in list10
                                    group o by new { o.TDL_MATERIAL_TYPE_ID, o.PRICE, o.PATIENT_TYPE_ID, o.IS_EXPEND }).ToList();
                                foreach (var medi2 in list13)
                                {
                                    ThuocDieuTriQlpkSDO thuocDieuTriQlpkSDO2 = new ThuocDieuTriQlpkSDO();
                                    HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA.FirstOrDefault((HIS_MATERIAL_TYPE o) => o.ID == medi2.First().TDL_MATERIAL_TYPE_ID);
                                    if (IsNotNull(materialType))
                                    {
                                        thuocDieuTriQlpkSDO2.cachdung = medi2.First().TUTORIAL;
                                        thuocDieuTriQlpkSDO2.ten = materialType.MATERIAL_TYPE_NAME;
                                        thuocDieuTriQlpkSDO2.tenhc = materialType.MATERIAL_TYPE_NAME;
                                        HIS_SERVICE_UNIT hIS_SERVICE_UNIT2 = HisServiceUnitCFG.DATA.FirstOrDefault((HIS_SERVICE_UNIT o) => o.ID == materialType.TDL_SERVICE_UNIT_ID);
                                        if (IsNotNull(hIS_SERVICE_UNIT2))
                                        {
                                            thuocDieuTriQlpkSDO2.dang = hIS_SERVICE_UNIT2.SERVICE_UNIT_NAME;
                                        }
                                        if (medi2.First().IS_EXPEND == 1)
                                        {
                                            thuocDieuTriQlpkSDO2.madoituong = 5L;
                                        }
                                        else if (medi2.First().PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                                        {
                                            thuocDieuTriQlpkSDO2.madoituong = 1L;
                                        }
                                        else if (medi2.First().PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE)
                                        {
                                            thuocDieuTriQlpkSDO2.madoituong = 2L;
                                        }
                                        else if (medi2.First().PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__SERVICE)
                                        {
                                            thuocDieuTriQlpkSDO2.madoituong = 8L;
                                        }
                                        else
                                        {
                                            thuocDieuTriQlpkSDO2.madoituong = 4L;
                                        }
                                        thuocDieuTriQlpkSDO2.ngayud = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(expMest.FINISH_TIME ?? expMest.CREATE_TIME.GetValueOrDefault()) ?? DateTime.Now;
                                        thuocDieuTriQlpkSDO2.slyeucau = medi2.Sum((HIS_EXP_MEST_MATERIAL s) => s.AMOUNT);
                                        thuocDieuTriQlpkSDO2.tt = num2;
                                        duLieuDonThuocQlpkSDO2.ThuocDieuTri.Add(thuocDieuTriQlpkSDO2);
                                        num2++;
                                    }
                                }
                            }
                            if (IsNotNullOrEmpty(list9))
                            {
                                var list14 = (from o in list9
                                    group o by new { o.MEDICINE_TYPE_ID, o.MEDICINE_TYPE_NAME, o.PRICE }).ToList();
                                foreach (var medi3 in list14)
                                {
                                    ThuocDieuTriQlpkSDO thuocDieuTriQlpkSDO3 = new ThuocDieuTriQlpkSDO();
                                    HIS_MEDICINE_TYPE medicineType2 = HisMedicineTypeCFG.DATA.FirstOrDefault((HIS_MEDICINE_TYPE o) => o.ID == medi3.First().MEDICINE_TYPE_ID);
                                    if (IsNotNull(medicineType2))
                                    {
                                        thuocDieuTriQlpkSDO3.ten = medicineType2.MEDICINE_TYPE_NAME;
                                        thuocDieuTriQlpkSDO3.tenhc = medicineType2.ACTIVE_INGR_BHYT_NAME;
                                        HIS_SERVICE_UNIT hIS_SERVICE_UNIT3 = HisServiceUnitCFG.DATA.FirstOrDefault((HIS_SERVICE_UNIT o) => o.ID == medicineType2.TDL_SERVICE_UNIT_ID);
                                        if (IsNotNull(hIS_SERVICE_UNIT3))
                                        {
                                            thuocDieuTriQlpkSDO3.dang = hIS_SERVICE_UNIT3.SERVICE_UNIT_NAME;
                                        }
                                    }
                                    if (IsNotNull(thuocDieuTriQlpkSDO3.ten))
                                    {
                                        thuocDieuTriQlpkSDO3.ten = medi3.First().MEDICINE_TYPE_NAME;
                                    }
                                    if (IsNotNull(thuocDieuTriQlpkSDO3.tenhc))
                                    {
                                        thuocDieuTriQlpkSDO3.tenhc = medi3.First().MEDICINE_TYPE_NAME;
                                    }
                                    if (IsNotNull(thuocDieuTriQlpkSDO3.dang))
                                    {
                                        thuocDieuTriQlpkSDO3.dang = medi3.First().UNIT_NAME;
                                    }
                                    thuocDieuTriQlpkSDO3.cachdung = medi3.First().TUTORIAL;
                                    thuocDieuTriQlpkSDO3.madoituong = 2L;
                                    thuocDieuTriQlpkSDO3.ngayud = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(expMest.FINISH_TIME ?? expMest.CREATE_TIME.GetValueOrDefault()) ?? DateTime.Now;
                                    thuocDieuTriQlpkSDO3.slyeucau = medi3.Sum((HIS_SERVICE_REQ_METY s) => s.AMOUNT);
                                    thuocDieuTriQlpkSDO3.tt = num2;
                                    duLieuDonThuocQlpkSDO2.ThuocDieuTri.Add(thuocDieuTriQlpkSDO3);
                                    num2++;
                                }
                            }
                            if (IsNotNullOrEmpty(list11))
                            {
                                var list15 = (from o in list11
                                    group o by new { o.MATERIAL_TYPE_ID, o.MATERIAL_TYPE_NAME, o.PRICE }).ToList();
                                foreach (var medi4 in list15)
                                {
                                    ThuocDieuTriQlpkSDO thuocDieuTriQlpkSDO4 = new ThuocDieuTriQlpkSDO();
                                    HIS_MATERIAL_TYPE materialType2 = HisMaterialTypeCFG.DATA.FirstOrDefault((HIS_MATERIAL_TYPE o) => o.ID == medi4.First().MATERIAL_TYPE_ID);
                                    if (IsNotNull(materialType2))
                                    {
                                        thuocDieuTriQlpkSDO4.ten = materialType2.MATERIAL_TYPE_NAME;
                                        thuocDieuTriQlpkSDO4.tenhc = materialType2.MATERIAL_TYPE_NAME;
                                        HIS_SERVICE_UNIT hIS_SERVICE_UNIT4 = HisServiceUnitCFG.DATA.FirstOrDefault((HIS_SERVICE_UNIT o) => o.ID == materialType2.TDL_SERVICE_UNIT_ID);
                                        if (IsNotNull(hIS_SERVICE_UNIT4))
                                        {
                                            thuocDieuTriQlpkSDO4.dang = hIS_SERVICE_UNIT4.SERVICE_UNIT_NAME;
                                        }
                                    }
                                    if (IsNotNull(thuocDieuTriQlpkSDO4.ten))
                                    {
                                        thuocDieuTriQlpkSDO4.ten = medi4.First().MATERIAL_TYPE_NAME;
                                    }
                                    if (IsNotNull(thuocDieuTriQlpkSDO4.tenhc))
                                    {
                                        thuocDieuTriQlpkSDO4.tenhc = medi4.First().MATERIAL_TYPE_NAME;
                                    }
                                    if (IsNotNull(thuocDieuTriQlpkSDO4.dang))
                                    {
                                        thuocDieuTriQlpkSDO4.dang = medi4.First().UNIT_NAME;
                                    }
                                    thuocDieuTriQlpkSDO4.cachdung = medi4.First().TUTORIAL;
                                    thuocDieuTriQlpkSDO4.madoituong = 2L;
                                    thuocDieuTriQlpkSDO4.ngayud = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(expMest.FINISH_TIME ?? expMest.CREATE_TIME.GetValueOrDefault()) ?? DateTime.Now;
                                    thuocDieuTriQlpkSDO4.slyeucau = medi4.Sum((HIS_SERVICE_REQ_MATY s) => s.AMOUNT);
                                    thuocDieuTriQlpkSDO4.tt = num2;
                                    duLieuDonThuocQlpkSDO2.ThuocDieuTri.Add(thuocDieuTriQlpkSDO4);
                                    num2++;
                                }
                            }
                            list.Add(duLieuDonThuocQlpkSDO2);
                        }
                        LogSystem.Debug("GetDuLieuDonThuocQlpk__________4");
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                list = null;
                base.param.HasException = true;
            }
            return list;
        }

        internal DuLieuXetNghiemQlpkSDO GetDuLieuXetNghiemQlpk(string id, string date, string loaidulieu)
        {
            DuLieuXetNghiemQlpkSDO duLieuXetNghiemQlpkSDO = new DuLieuXetNghiemQlpkSDO();
            try
            {
                if (!IsNotNull(id) && !IsNotNull(date))
                {
                    return duLieuXetNghiemQlpkSDO;
                }
                V_HIS_PATIENT sqlSingle = DAOWorker.SqlDAO.GetSqlSingle<V_HIS_PATIENT>("SELECT * FROM V_HIS_PATIENT WHERE PATIENT_CODE = :param", new object[1] { id });
                if (!IsNotNull(sqlSingle))
                {
                    return duLieuXetNghiemQlpkSDO;
                }
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string text = string.Format("SELECT * FROM HIS_TREATMENT WHERE TDL_PATIENT_CODE = :{0} AND IN_DATE = :{1}", SqlBind.AddP(dictionary, id), SqlBind.AddP(dictionary, ConvertTimeStringToTimeNumber(date, "000000")));
                List<HIS_TREATMENT> sql = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(text, dictionary);
                if (sql == null)
                {
                    LogSystem.Error($"khong tim thay ho so dieu tri theo dieu kien loc id:{id}, date:{date}");
                    LogSystem.Error("_____query: " + text);
                }
                else
                {
                    List<HIS_SERVICE_REQ> list = new List<HIS_SERVICE_REQ>();
                    List<HIS_SERE_SERV> list2 = new List<HIS_SERE_SERV>();
                    List<V_HIS_SERE_SERV_TEIN> list3 = new List<V_HIS_SERE_SERV_TEIN>();
                    List<HIS_PATIENT_TYPE_ALTER> list4 = new List<HIS_PATIENT_TYPE_ALTER>();
                    List<HIS_SERVICE> source = new List<HIS_SERVICE>();
                    if (IsNotNull(loaidulieu) && (loaidulieu == "4" || loaidulieu == "10"))
                    {
                        long num = 0L;
                        if (!(loaidulieu == "4"))
                        {
                            if (loaidulieu == "10")
                            {
                                num = 4L;
                            }
                        }
                        else
                        {
                            num = 1L;
                        }
                        Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
                        source = DAOWorker.SqlDAO.GetSql<HIS_SERVICE>($"SELECT * FROM HIS_SERVICE WHERE SERVICE_TYPE_ID = {2L} AND TEST_TYPE_ID = :{SqlBind.AddP(dictionary2, num)}", dictionary2);
                    }
                    string query = $"SELECT * FROM HIS_SERVICE_REQ WHERE %IN_CLAUSE% AND IS_DELETE = 0 AND SERVICE_REQ_TYPE_ID = {2L}";
                    string query2 = $"SELECT * FROM HIS_SERE_SERV WHERE %IN_CLAUSE%  AND IS_DELETE = 0 AND TDL_SERVICE_TYPE_ID = {2L} ";
                    string query3 = "SELECT * FROM V_HIS_SERE_SERV_TEIN WHERE %IN_CLAUSE%";
                    string query4 = "SELECT * FROM HIS_PATIENT_TYPE_ALTER WHERE %IN_CLAUSE%";
                    if (IsNotNull(loaidulieu))
                    {
                        query2 = DAOWorker.SqlDAO.AddInClause(source.Select((HIS_SERVICE s) => s.ID).ToList(), query2, "SERVICE_ID");
                        query2 += " AND  %IN_CLAUSE% ";
                    }
                    int num2 = 0;
                    while (sql.Count - num2 > 0)
                    {
                        List<HIS_TREATMENT> source2 = sql.Skip(num2).Take(100).ToList();
                        num2 += 100;
                        string sql2 = DAOWorker.SqlDAO.AddInClause(source2.Select((HIS_TREATMENT s) => s.ID).ToList(), query, "TREATMENT_ID");
                        List<HIS_SERVICE_REQ> sql3 = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sql2, new object[0]);
                        if (IsNotNullOrEmpty(sql3))
                        {
                            list.AddRange(sql3);
                        }
                        string sql4 = DAOWorker.SqlDAO.AddInClause(source2.Select((HIS_TREATMENT s) => s.ID).ToList(), query2, "TDL_TREATMENT_ID");
                        List<HIS_SERE_SERV> sql5 = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql4, new object[0]);
                        if (IsNotNullOrEmpty(sql5))
                        {
                            list2.AddRange(sql5);
                            int num3 = 0;
                            while (sql5.Count - num3 > 0)
                            {
                                List<HIS_SERE_SERV> source3 = sql5.Skip(num3).Take(100).ToList();
                                num3 += 100;
                                string sql6 = DAOWorker.SqlDAO.AddInClause(source3.Select((HIS_SERE_SERV s) => s.ID).ToList(), query3, "SERE_SERV_ID");
                                List<V_HIS_SERE_SERV_TEIN> sql7 = DAOWorker.SqlDAO.GetSql<V_HIS_SERE_SERV_TEIN>(sql6, new object[0]);
                                if (IsNotNullOrEmpty(sql7))
                                {
                                    list3.AddRange(sql7);
                                }
                            }
                        }
                        string sql8 = DAOWorker.SqlDAO.AddInClause(source2.Select((HIS_TREATMENT s) => s.ID).ToList(), query4, "TREATMENT_ID");
                        List<HIS_PATIENT_TYPE_ALTER> sql9 = DAOWorker.SqlDAO.GetSql<HIS_PATIENT_TYPE_ALTER>(sql8, new object[0]);
                        if (IsNotNullOrEmpty(sql9))
                        {
                            list4.AddRange(sql9);
                        }
                    }
                    if (IsNotNullOrEmpty(list))
                    {
                        duLieuXetNghiemQlpkSDO.ChiDinhXetNghiem = new List<ChiDinhXetNghiemQlpkSDO>();
                        foreach (HIS_SERVICE_REQ serviceReq in list)
                        {
                            List<HIS_SERE_SERV> list5 = list2.Where((HIS_SERE_SERV o) => o.SERVICE_REQ_ID == serviceReq.ID).ToList();
                            HIS_TREATMENT hIS_TREATMENT = sql.FirstOrDefault((HIS_TREATMENT o) => o.ID == serviceReq.TREATMENT_ID);
                            List<HIS_PATIENT_TYPE_ALTER> list6 = list4.Where((HIS_PATIENT_TYPE_ALTER o) => o.TREATMENT_ID == serviceReq.TREATMENT_ID && o.LOG_TIME <= serviceReq.INTRUCTION_TIME).ToList();
                            if (!IsNotNullOrEmpty(list5) || !IsNotNull(hIS_TREATMENT))
                            {
                                continue;
                            }
                            foreach (HIS_SERE_SERV item in list5)
                            {
                                ChiDinhXetNghiemQlpkSDO chiDinhXetNghiemQlpkSDO = new ChiDinhXetNghiemQlpkSDO();
                                chiDinhXetNghiemQlpkSDO.mabn = sqlSingle.PATIENT_CODE;
                                chiDinhXetNghiemQlpkSDO.dantoc = sqlSingle.ETHNIC_NAME;
                                chiDinhXetNghiemQlpkSDO.diachi = sqlSingle.VIR_ADDRESS;
                                chiDinhXetNghiemQlpkSDO.didong = sqlSingle.PHONE;
                                chiDinhXetNghiemQlpkSDO.dienthoai = sqlSingle.MOBILE;
                                chiDinhXetNghiemQlpkSDO.hoten = sqlSingle.VIR_PATIENT_NAME;
                                chiDinhXetNghiemQlpkSDO.namsinh = sqlSingle.DOB.ToString().Substring(0, 4);
                                chiDinhXetNghiemQlpkSDO.ngaysinh = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(sqlSingle.DOB);
                                chiDinhXetNghiemQlpkSDO.noilamviec = sqlSingle.WORK_PLACE ?? sqlSingle.WORK_PLACE_NAME;
                                chiDinhXetNghiemQlpkSDO.phai = ((sqlSingle.GENDER_ID == 1) ? 1 : 0);
                                chiDinhXetNghiemQlpkSDO.tuoi = Inventec.Common.DateTime.Calculation.Age(sqlSingle.DOB);
                                chiDinhXetNghiemQlpkSDO.tuoivao = Inventec.Common.DateTime.Calculation.Age(sqlSingle.DOB, hIS_TREATMENT.IN_TIME).ToString() ?? "";
                                chiDinhXetNghiemQlpkSDO.noigioithieu = hIS_TREATMENT.MEDI_ORG_NAME;
                                chiDinhXetNghiemQlpkSDO.soluutru = hIS_TREATMENT.STORE_CODE;
                                chiDinhXetNghiemQlpkSDO.denngay = Inventec.Common.DateTime.Convert.TimeNumberToDateString(hIS_TREATMENT.TDL_HEIN_CARD_TO_TIME.GetValueOrDefault());
                                chiDinhXetNghiemQlpkSDO.sothe = hIS_TREATMENT.TDL_HEIN_CARD_NUMBER;
                                chiDinhXetNghiemQlpkSDO.tungay = Inventec.Common.DateTime.Convert.TimeNumberToDateString(hIS_TREATMENT.TDL_HEIN_CARD_FROM_TIME.GetValueOrDefault());
                                chiDinhXetNghiemQlpkSDO.traituyen = 0L;
                                if (list6 != null && list6.Count > 0 && list6.OrderByDescending((HIS_PATIENT_TYPE_ALTER o) => o.LOG_TIME).First().RIGHT_ROUTE_CODE == "DT")
                                {
                                    chiDinhXetNghiemQlpkSDO.traituyen = 1L;
                                }
                                chiDinhXetNghiemQlpkSDO.maicd = serviceReq.ICD_CODE;
                                chiDinhXetNghiemQlpkSDO.chandoan = serviceReq.ICD_NAME;
                                chiDinhXetNghiemQlpkSDO.mabs = serviceReq.REQUEST_LOGINNAME;
                                chiDinhXetNghiemQlpkSDO.tenbs = serviceReq.REQUEST_USERNAME;
                                chiDinhXetNghiemQlpkSDO.ngay = Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(serviceReq.INTRUCTION_DATE);
                                chiDinhXetNghiemQlpkSDO.thoigiantrakq = (serviceReq.FINISH_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(serviceReq.FINISH_TIME.GetValueOrDefault()) : null);
                                chiDinhXetNghiemQlpkSDO.tinhtrang = ((serviceReq.IS_EMERGENCY == 1) ? "Cấp cứu" : "Thường");
                                chiDinhXetNghiemQlpkSDO.ghichu = serviceReq.NOTE;
                                chiDinhXetNghiemQlpkSDO.stt = serviceReq.NUM_ORDER.GetValueOrDefault();
                                V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == serviceReq.REQUEST_ROOM_ID);
                                chiDinhXetNghiemQlpkSDO.tenkp = (IsNotNull(v_HIS_ROOM) ? v_HIS_ROOM.ROOM_NAME : " ");
                                chiDinhXetNghiemQlpkSDO.ten = item.TDL_SERVICE_NAME;
                                HIS_SERVICE_UNIT hIS_SERVICE_UNIT = HisServiceUnitCFG.DATA.FirstOrDefault((HIS_SERVICE_UNIT o) => o.ID == item.TDL_SERVICE_UNIT_ID);
                                chiDinhXetNghiemQlpkSDO.dvt = (IsNotNull(hIS_SERVICE_UNIT) ? hIS_SERVICE_UNIT.SERVICE_UNIT_NAME : "");
                                HIS_PATIENT_TYPE hIS_PATIENT_TYPE = HisPatientTypeCFG.DATA.FirstOrDefault((HIS_PATIENT_TYPE o) => o.ID == item.PATIENT_TYPE_ID);
                                chiDinhXetNghiemQlpkSDO.doituong = (IsNotNull(hIS_PATIENT_TYPE) ? hIS_PATIENT_TYPE.PATIENT_TYPE_NAME : "Khác");
                                chiDinhXetNghiemQlpkSDO.dongia = item.VIR_PRICE.GetValueOrDefault();
                                if (item.IS_EXPEND == 1)
                                {
                                    chiDinhXetNghiemQlpkSDO.madoituong = 5L;
                                }
                                else if (item.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE)
                                {
                                    chiDinhXetNghiemQlpkSDO.madoituong = 2L;
                                }
                                else if (item.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT)
                                {
                                    chiDinhXetNghiemQlpkSDO.madoituong = 1L;
                                    chiDinhXetNghiemQlpkSDO.gia_bh = item.VIR_PRICE.GetValueOrDefault();
                                }
                                else if (item.PATIENT_TYPE_ID == HisPatientTypeCFG.PATIENT_TYPE_ID__SERVICE)
                                {
                                    chiDinhXetNghiemQlpkSDO.madoituong = 8L;
                                    chiDinhXetNghiemQlpkSDO.gia_dv = item.VIR_PRICE.GetValueOrDefault();
                                }
                                else
                                {
                                    chiDinhXetNghiemQlpkSDO.madoituong = 4L;
                                }
                                chiDinhXetNghiemQlpkSDO.chenhlech = 0L;
                                chiDinhXetNghiemQlpkSDO.gia_cs = 0m;
                                chiDinhXetNghiemQlpkSDO.gia_ksk = 0m;
                                chiDinhXetNghiemQlpkSDO.gia_nn = 0m;
                                chiDinhXetNghiemQlpkSDO.gia_th = 0m;
                                chiDinhXetNghiemQlpkSDO.soluong = (long)item.AMOUNT;
                                chiDinhXetNghiemQlpkSDO.loaiba = 0L;
                                chiDinhXetNghiemQlpkSDO.loaivp = 0L;
                                chiDinhXetNghiemQlpkSDO.mavp = 0L;
                                chiDinhXetNghiemQlpkSDO.idnhomvp = 0L;
                                chiDinhXetNghiemQlpkSDO.nhomvp = "";
                                chiDinhXetNghiemQlpkSDO.tenloaivp = "";
                                chiDinhXetNghiemQlpkSDO.tennhomvp = "";
                                chiDinhXetNghiemQlpkSDO.tennn = "";
                                chiDinhXetNghiemQlpkSDO.sttloai = 0L;
                                chiDinhXetNghiemQlpkSDO.sttnhom = 0L;
                                chiDinhXetNghiemQlpkSDO.sttcho = 0L;
                                chiDinhXetNghiemQlpkSDO.trangthai = 0L;
                                chiDinhXetNghiemQlpkSDO.trieuchung = "";
                                chiDinhXetNghiemQlpkSDO.cholam = "";
                                chiDinhXetNghiemQlpkSDO.giongay = null;
                                chiDinhXetNghiemQlpkSDO.giaycamdoan = 0L;
                                chiDinhXetNghiemQlpkSDO.nguoiin = "";
                                chiDinhXetNghiemQlpkSDO.giuong = "";
                                chiDinhXetNghiemQlpkSDO.thuchien = "";
                                duLieuXetNghiemQlpkSDO.ChiDinhXetNghiem.Add(chiDinhXetNghiemQlpkSDO);
                            }
                        }
                    }
                    if (IsNotNullOrEmpty(list3))
                    {
                        duLieuXetNghiemQlpkSDO.KetQua = new List<KetQuaQlpkSDO>();
                        foreach (V_HIS_SERE_SERV_TEIN sereServTein in list3)
                        {
                            HIS_SERE_SERV sereServ = list2.FirstOrDefault((HIS_SERE_SERV o) => o.ID == sereServTein.SERE_SERV_ID);
                            if (!IsNotNull(sereServ))
                            {
                                continue;
                            }
                            HIS_SERVICE_REQ serviceReq2 = list.FirstOrDefault((HIS_SERVICE_REQ o) => o.ID == sereServ.SERVICE_REQ_ID);
                            if (!IsNotNull(serviceReq2))
                            {
                                continue;
                            }
                            HIS_TREATMENT hIS_TREATMENT2 = sql.FirstOrDefault((HIS_TREATMENT o) => o.ID == serviceReq2.TREATMENT_ID);
                            if (!IsNotNull(hIS_TREATMENT2))
                            {
                                continue;
                            }
                            KetQuaQlpkSDO ketQuaQlpkSDO = new KetQuaQlpkSDO();
                            ketQuaQlpkSDO.mabn = sqlSingle.PATIENT_CODE;
                            ketQuaQlpkSDO.hoten = sqlSingle.VIR_PATIENT_NAME;
                            ketQuaQlpkSDO.ngaysinh = sqlSingle.DOB.ToString().Substring(0, 4);
                            ketQuaQlpkSDO.phai = sqlSingle.GENDER_NAME;
                            ketQuaQlpkSDO.matt = sqlSingle.PROVINCE_CODE;
                            ketQuaQlpkSDO.tentt = sqlSingle.PROVINCE_NAME;
                            ketQuaQlpkSDO.maqu = sqlSingle.DISTRICT_CODE;
                            ketQuaQlpkSDO.tenquan = sqlSingle.DISTRICT_NAME;
                            ketQuaQlpkSDO.maphuongxa = sqlSingle.COMMUNE_CODE;
                            ketQuaQlpkSDO.tenpxa = sqlSingle.COMMUNE_NAME;
                            ketQuaQlpkSDO.thon = sqlSingle.ADDRESS;
                            ketQuaQlpkSDO.sonha = "";
                            ketQuaQlpkSDO.denngay = Inventec.Common.DateTime.Convert.TimeNumberToDateString(hIS_TREATMENT2.TDL_HEIN_CARD_TO_TIME.GetValueOrDefault());
                            ketQuaQlpkSDO.sothe = hIS_TREATMENT2.TDL_HEIN_CARD_NUMBER;
                            ketQuaQlpkSDO.tungay = Inventec.Common.DateTime.Convert.TimeNumberToDateString(hIS_TREATMENT2.TDL_HEIN_CARD_FROM_TIME.GetValueOrDefault());
                            ketQuaQlpkSDO.mabv = hIS_TREATMENT2.TDL_HEIN_MEDI_ORG_CODE;
                            ketQuaQlpkSDO.maicd = serviceReq2.ICD_CODE;
                            ketQuaQlpkSDO.chandoan = serviceReq2.ICD_NAME;
                            ketQuaQlpkSDO.ghichu = serviceReq2.NOTE;
                            ketQuaQlpkSDO.ktv = "";
                            ketQuaQlpkSDO.tenktv = "";
                            V_HIS_ROOM v_HIS_ROOM2 = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == serviceReq2.REQUEST_ROOM_ID);
                            ketQuaQlpkSDO.makp = (IsNotNull(v_HIS_ROOM2) ? v_HIS_ROOM2.ROOM_CODE : " ");
                            ketQuaQlpkSDO.tenkp = (IsNotNull(v_HIS_ROOM2) ? v_HIS_ROOM2.ROOM_NAME : " ");
                            ketQuaQlpkSDO.mabs = serviceReq2.REQUEST_LOGINNAME;
                            ketQuaQlpkSDO.tenbs = serviceReq2.REQUEST_USERNAME;
                            ketQuaQlpkSDO.ngay = Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(serviceReq2.INTRUCTION_DATE);
                            ketQuaQlpkSDO.mabsdoc = serviceReq2.EXECUTE_LOGINNAME;
                            ketQuaQlpkSDO.tenbsdoc = serviceReq2.EXECUTE_USERNAME;
                            ketQuaQlpkSDO.cholam = "";
                            HIS_PATIENT_TYPE hIS_PATIENT_TYPE2 = HisPatientTypeCFG.DATA.FirstOrDefault((HIS_PATIENT_TYPE o) => o.ID == sereServ.PATIENT_TYPE_ID);
                            ketQuaQlpkSDO.doituong = (IsNotNull(hIS_PATIENT_TYPE2) ? hIS_PATIENT_TYPE2.PATIENT_TYPE_NAME : "Khác");
                            ketQuaQlpkSDO.tendv = sereServ.TDL_SERVICE_NAME;
                            ketQuaQlpkSDO.ten_bv_ten = sereServ.TDL_SERVICE_NAME;
                            ketQuaQlpkSDO.nhanxet = "";
                            ketQuaQlpkSDO.ketluan = "";
                            IEnumerable<HIS_TEST_INDEX_RANGE> enumerable = HisTestIndexRangeCFG.DATA.Where((HIS_TEST_INDEX_RANGE o) => o.TEST_INDEX_ID == sereServTein.TEST_INDEX_ID);
                            foreach (HIS_TEST_INDEX_RANGE item2 in enumerable)
                            {
                                if (item2.IS_FEMALE == 1)
                                {
                                    ketQuaQlpkSDO.csbt_nu = item2.NORMAL_VALUE;
                                }
                                if (item2.IS_MALE == 1)
                                {
                                    ketQuaQlpkSDO.csbt_nam = item2.NORMAL_VALUE;
                                }
                            }
                            ketQuaQlpkSDO.ketqua_ct = sereServTein.DESCRIPTION;
                            ketQuaQlpkSDO.ghichu_ct = sereServTein.VALUE;
                            ketQuaQlpkSDO.ten_ten = sereServTein.TEST_INDEX_NAME;
                            ketQuaQlpkSDO.ten_nhom = sereServTein.TEST_INDEX_GROUP_NAME;
                            ketQuaQlpkSDO.dvt = sereServTein.TEST_INDEX_UNIT_NAME;
                            ketQuaQlpkSDO.ngaylaymau = "";
                            ketQuaQlpkSDO.nguoinhap = "";
                            ketQuaQlpkSDO.ten_bv_so = "";
                            ketQuaQlpkSDO.ten_loai = "";
                            ketQuaQlpkSDO.id = 0L;
                            ketQuaQlpkSDO.id_bv_chitiet = 0L;
                            ketQuaQlpkSDO.id_bv_so = 0L;
                            ketQuaQlpkSDO.id_bv_ten = 0L;
                            ketQuaQlpkSDO.id_loai = 0L;
                            ketQuaQlpkSDO.id_nhom = 0L;
                            ketQuaQlpkSDO.id_ten = 0L;
                            ketQuaQlpkSDO.maql = 0.0;
                            ketQuaQlpkSDO.sophieu = 0L;
                            ketQuaQlpkSDO.stt_bv_ten = 0L;
                            ketQuaQlpkSDO.stt_chitiet = 0L;
                            ketQuaQlpkSDO.stt_so = 0L;
                            ketQuaQlpkSDO.stt_ten = 0L;
                            ketQuaQlpkSDO.sttlaymau = "";
                            ketQuaQlpkSDO.tendoan = "";
                            ketQuaQlpkSDO.denghi = "";
                            ketQuaQlpkSDO.lanin = 0L;
                            ketQuaQlpkSDO.userid = 0L;
                            ketQuaQlpkSDO.vviet = "";
                            duLieuXetNghiemQlpkSDO.KetQua.Add(ketQuaQlpkSDO);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                duLieuXetNghiemQlpkSDO = null;
                base.param.HasException = true;
            }
            return duLieuXetNghiemQlpkSDO;
        }

        private long ConvertTimeStringToTimeNumber(string time, string hour)
        {
            long result = 0;
            try
            {
                if (!String.IsNullOrWhiteSpace(time))
                {
                    string[] timeAr = time.Split('-', ' ', ':');
                    if (timeAr != null && timeAr.Count() > 0)
                    {
                        string t = "";
                        foreach (var item in timeAr)
                        {
                            t += item;
                        }

                        t += hour;

                        try
                        {
                            result = Convert.ToInt64(t.Trim());
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = 0;
            }
            return result;
        }

        private class doituong
        {
            public const long BHYT = 1;
            public const long ThuPhi = 2;
            public const long Khac = 4;
            public const long HaoPhi = 5;
            public const long DichVu = 8;
        }
    }
}
