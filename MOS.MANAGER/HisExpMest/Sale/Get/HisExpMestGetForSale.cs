using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMaterialBean;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Sale.Get
{
    class HisExpMestGetForSale : GetBase
    {
        internal HisExpMestGetForSale()
            : base()
        {

        }

        internal HisExpMestGetForSale(CommonParam param)
            : base(param)
        {

        }

        internal HisExpMestForSaleSDO GetForSale(HisExpMestForSaleFilter filter)
        {
            HisExpMestForSaleSDO result = null;
            try
            {
                if (IsNotNull(filter)
                    && (!String.IsNullOrWhiteSpace(filter.SERVICE_REQ_CODE__EXACT) || !String.IsNullOrWhiteSpace(filter.TREATMENT_CODE__EXACT) || IsNotNullOrEmpty(filter.SERVICE_REQ_IDs) || !String.IsNullOrWhiteSpace(filter.ELECTRONIC_EXP_MEST_CODE__EXACT)))
                {
                    string serviceReqCodeExact = filter.SERVICE_REQ_CODE__EXACT;

                    //Nhánh MỚI: tra cứu theo mã đơn thuốc điện tử (liên thông ERX).
                    //Chỉ áp dụng khi không truyền mã y lệnh/mã điều trị/danh sách ID (các điều kiện cũ giữ nguyên).
                    if (String.IsNullOrWhiteSpace(serviceReqCodeExact)
                        && String.IsNullOrWhiteSpace(filter.TREATMENT_CODE__EXACT)
                        && !IsNotNullOrEmpty(filter.SERVICE_REQ_IDs)
                        && !String.IsNullOrWhiteSpace(filter.ELECTRONIC_EXP_MEST_CODE__EXACT))
                    {
                        //Chuẩn hóa: bỏ tiền tố mã cơ sở KCB (5 ký tự) + ký tự loại thuốc ở cuối, giải mã phần định danh đơn ra mã y lệnh.
                        serviceReqCodeExact = this.ExtractServiceReqCodeFromElectronicCode(filter.ELECTRONIC_EXP_MEST_CODE__EXACT);

                        //Không giải mã được -> trả kết quả rỗng (màn hình thông báo không tìm thấy đơn).
                        if (String.IsNullOrWhiteSpace(serviceReqCodeExact))
                        {
                            return null;
                        }
                    }

                    string sqlServiceReq = "SELECT * FROM HIS_SERVICE_REQ WHERE (SERVICE_REQ_TYPE_ID = :param1 OR SERVICE_REQ_TYPE_ID = :param2 OR SERVICE_REQ_TYPE_ID = :param3) AND ";

                    string code = "";
                    if (filter.SERVICE_REQ_IDs != null && filter.SERVICE_REQ_IDs.Count > 0)
                    {
                        code = "1";
                        sqlServiceReq += DAOWorker.SqlDAO.AddInClause(filter.SERVICE_REQ_IDs, " %IN_CLAUSE% ", "ID") + " AND 1 = :param4";
                    }
                    else if (!String.IsNullOrWhiteSpace(serviceReqCodeExact))
                    {
                        code = serviceReqCodeExact;
                        sqlServiceReq = sqlServiceReq + "SERVICE_REQ_CODE = :param4";
                    }
                    else
                    {
                        code = filter.TREATMENT_CODE__EXACT;
                        sqlServiceReq = sqlServiceReq + "TDL_TREATMENT_CODE = :param4";
                    }

                    List<HIS_SERVICE_REQ> serviceReqs = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sqlServiceReq, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT, code);
                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        result = new HisExpMestForSaleSDO();
                        result.ServiceReqs = serviceReqs;
                        List<long> serviceReqIds = serviceReqs.Select(s => s.ID).ToList();

                        string sqlReqMety = DAOWorker.SqlDAO.AddInClause(serviceReqIds, "SELECT * FROM HIS_SERVICE_REQ_METY WHERE %IN_CLAUSE%", "SERVICE_REQ_ID");
                        string sqlReqMaty = DAOWorker.SqlDAO.AddInClause(serviceReqIds, "SELECT * FROM HIS_SERVICE_REQ_MATY WHERE %IN_CLAUSE%", "SERVICE_REQ_ID");

                        result.ServiceReqMetys = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ_METY>(sqlReqMety);
                        result.ServiceReqMatys = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ_MATY>(sqlReqMaty);

                        if (IsNotNullOrEmpty(result.ServiceReqMetys) || IsNotNullOrEmpty(result.ServiceReqMatys))
                        {
                            string sqlExpMest = DAOWorker.SqlDAO.AddInClause(serviceReqIds, "SELECT * FROM V_HIS_EXP_MEST WHERE PRESCRIPTION_ID IS NOT NULL AND %IN_CLAUSE%", "PRESCRIPTION_ID");
                            result.ExpMests = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST>(sqlExpMest);

                            if (IsNotNullOrEmpty(result.ExpMests))
                            {
                                List<V_HIS_EXP_MEST> expMestReqs = result.ExpMests.Where(o => o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST && !o.BILL_ID.HasValue).ToList();
                                if (IsNotNullOrEmpty(expMestReqs))
                                {
                                    List<long> expMestReqIds = expMestReqs.Select(s => s.ID).ToList();
                                    string sqlMedicine = DAOWorker.SqlDAO.AddInClause(expMestReqIds, "SELECT * FROM V_HIS_EXP_MEST_MEDICINE WHERE IS_DELETE = 0 AND %IN_CLAUSE%", "EXP_MEST_ID");
                                    string sqlMaterial = DAOWorker.SqlDAO.AddInClause(expMestReqIds, "SELECT * FROM V_HIS_EXP_MEST_MATERIAL WHERE IS_DELETE = 0 AND %IN_CLAUSE%", "EXP_MEST_ID");
                                    result.ViewMedicines = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST_MEDICINE>(sqlMedicine);
                                    result.ViewMaterials = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST_MATERIAL>(sqlMaterial);
                                    if (IsNotNullOrEmpty(result.ViewMedicines))
                                    {
                                        string sqlMediBean = DAOWorker.SqlDAO.AddInClause(result.ViewMedicines.Select(s => s.ID).ToList(), "SELECT * FROM HIS_MEDICINE_BEAN WHERE EXP_MEST_MEDICINE_ID IS NOT NULL AND %IN_CLAUSE%", "EXP_MEST_MEDICINE_ID");
                                        result.MedicineBeans = DAOWorker.SqlDAO.GetSql<HIS_MEDICINE_BEAN>(sqlMediBean);
                                    }
                                    if (IsNotNullOrEmpty(result.ViewMaterials))
                                    {
                                        string sqlMateBean = DAOWorker.SqlDAO.AddInClause(result.ViewMaterials.Select(s => s.ID).ToList(), "SELECT * FROM HIS_MATERIAL_BEAN WHERE EXP_MEST_MATERIAL_ID IS NOT NULL AND %IN_CLAUSE%", "EXP_MEST_MATERIAL_ID");
                                        result.MaterialBeans = DAOWorker.SqlDAO.GetSql<HIS_MATERIAL_BEAN>(sqlMateBean);
                                    }
                                }
                                else
                                {
                                    List<V_HIS_EXP_MEST> expMestDones = result.ExpMests.Where(p => p.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE
                                    || p.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                                    || p.BILL_ID.HasValue).ToList();
                                    if (IsNotNullOrEmpty(expMestDones) && expMestDones.Count == result.ExpMests.Count)
                                    {
                                        List<long> expMestDoneIds = expMestDones.Select(s => s.ID).ToList();
                                        string sqlMedicine = DAOWorker.SqlDAO.AddInClause(expMestDoneIds, "SELECT * FROM V_HIS_EXP_MEST_MEDICINE WHERE IS_DELETE = 0 AND %IN_CLAUSE%", "EXP_MEST_ID");
                                        string sqlMaterial = DAOWorker.SqlDAO.AddInClause(expMestDoneIds, "SELECT * FROM V_HIS_EXP_MEST_MATERIAL WHERE IS_DELETE = 0 AND %IN_CLAUSE%", "EXP_MEST_ID");
                                        result.ViewMedicines = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST_MEDICINE>(sqlMedicine);
                                        result.ViewMaterials = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST_MATERIAL>(sqlMaterial);
                                        if (IsNotNullOrEmpty(result.ViewMedicines))
                                        {
                                            string sqlMediBean = DAOWorker.SqlDAO.AddInClause(result.ViewMedicines.Select(s => s.ID).ToList(), "SELECT * FROM HIS_MEDICINE_BEAN WHERE EXP_MEST_MEDICINE_ID IS NOT NULL AND %IN_CLAUSE%", "EXP_MEST_MEDICINE_ID");
                                            result.MedicineBeans = DAOWorker.SqlDAO.GetSql<HIS_MEDICINE_BEAN>(sqlMediBean);
                                        }
                                        if (IsNotNullOrEmpty(result.ViewMaterials))
                                        {
                                            string sqlMateBean = DAOWorker.SqlDAO.AddInClause(result.ViewMaterials.Select(s => s.ID).ToList(), "SELECT * FROM HIS_MATERIAL_BEAN WHERE EXP_MEST_MATERIAL_ID IS NOT NULL AND %IN_CLAUSE%", "EXP_MEST_MATERIAL_ID");
                                            result.MaterialBeans = DAOWorker.SqlDAO.GetSql<HIS_MATERIAL_BEAN>(sqlMateBean);
                                        }
                                    }
                                    else if (IsNotNullOrEmpty(expMestDones))
                                    {
                                        List<long> expMestDoneIds = expMestDones.Select(s => s.ID).ToList();
                                        result.Medicines = new HisExpMestMedicineGet().GetByExpMestIds(expMestDoneIds);
                                        result.Materials = new HisExpMestMaterialGet().GetByExpMestIds(expMestDoneIds);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Chuẩn hóa mã đơn thuốc điện tử (liên thông ERX) và giải mã ra mã y lệnh (SERVICE_REQ_CODE).
        /// Định dạng mã đầy đủ: [mã cơ sở KCB - 5 ký tự][phần định danh đơn = ERXCode.Encode(mã y lệnh)]-[ký tự loại thuốc: c/h/n]
        /// </summary>
        /// <returns>Mã y lệnh dạng 12 số, hoặc null nếu không giải mã được.</returns>
        private string ExtractServiceReqCodeFromElectronicCode(string rawCode)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(rawCode)) return null;
                string code = rawCode.Trim();

                //1. Bỏ ký tự loại thuốc ở cuối (dạng chuẩn "...-c/h/n"; biến thể không có dấu '-' thì bỏ 1 ký tự loại thuốc cuối)
                int dashIndex = code.LastIndexOf('-');
                if (dashIndex > 0 && (code.Length - dashIndex) <= 2)
                {
                    code = code.Substring(0, dashIndex);
                }
                else
                {
                    char last = Char.ToLower(code[code.Length - 1]);
                    if (last == 'c' || last == 'h' || last == 'n')
                    {
                        code = code.Substring(0, code.Length - 1);
                    }
                }

                //2. Bỏ tiền tố mã cơ sở KCB (luôn 5 ký tự - guard MediOrgCode.Length == 5 khi sinh mã) để lấy phần định danh đơn
                if (code.Length <= 5) return null;
                string electronicId = code.Substring(5);
                if (String.IsNullOrWhiteSpace(electronicId)) return null;

                //3. Giải mã phần định danh đơn ra ID mã y lệnh rồi định dạng về mã y lệnh 12 số
                long serviceReqId = HIS.ERXConnect.ERXCode.Decode(electronicId);
                if (serviceReqId <= 0) return null;

                return String.Format("{0:000000000000}", serviceReqId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
