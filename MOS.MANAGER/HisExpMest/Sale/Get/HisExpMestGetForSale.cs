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

                    //Chuyen ca cau sang Dictionary (bind IN-list SERVICE_REQ_IDs tu request), AddP dung thu tu placeholder
                    Dictionary<string, object> psReq = new Dictionary<string, object>();
                    string sqlServiceReq = "SELECT * FROM HIS_SERVICE_REQ WHERE (SERVICE_REQ_TYPE_ID = :" + SqlBind.AddP(psReq, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT)
                        + " OR SERVICE_REQ_TYPE_ID = :" + SqlBind.AddP(psReq, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK)
                        + " OR SERVICE_REQ_TYPE_ID = :" + SqlBind.AddP(psReq, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT) + ") AND ";

                    if (filter.SERVICE_REQ_IDs != null && filter.SERVICE_REQ_IDs.Count > 0)
                    {
                        sqlServiceReq += SqlBind.AddIn(psReq, "ID", filter.SERVICE_REQ_IDs);
                    }
                    else if (!String.IsNullOrWhiteSpace(serviceReqCodeExact))
                    {
                        sqlServiceReq = sqlServiceReq + "SERVICE_REQ_CODE = :" + SqlBind.AddP(psReq, serviceReqCodeExact);
                    }
                    else
                    {
                        sqlServiceReq = sqlServiceReq + "TDL_TREATMENT_CODE = :" + SqlBind.AddP(psReq, filter.TREATMENT_CODE__EXACT);
                    }

                    List<HIS_SERVICE_REQ> serviceReqs = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sqlServiceReq, psReq);
                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        result = new HisExpMestForSaleSDO();
                        result.ServiceReqs = serviceReqs;
                        List<long> serviceReqIds = serviceReqs.Select(s => s.ID).ToList();

                        //moi cau 1 Dictionary rieng (GetSql bind theo thu tu them vao Dictionary)
                        Dictionary<string, object> psReqMety = new Dictionary<string, object>();
                        Dictionary<string, object> psReqMaty = new Dictionary<string, object>();
                        string sqlReqMety = "SELECT * FROM HIS_SERVICE_REQ_METY WHERE " + SqlBind.AddIn(psReqMety, "SERVICE_REQ_ID", serviceReqIds);
                        string sqlReqMaty = "SELECT * FROM HIS_SERVICE_REQ_MATY WHERE " + SqlBind.AddIn(psReqMaty, "SERVICE_REQ_ID", serviceReqIds);

                        result.ServiceReqMetys = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ_METY>(sqlReqMety, psReqMety);
                        result.ServiceReqMatys = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ_MATY>(sqlReqMaty, psReqMaty);

                        if (IsNotNullOrEmpty(result.ServiceReqMetys) || IsNotNullOrEmpty(result.ServiceReqMatys))
                        {
                            Dictionary<string, object> psExpMest = new Dictionary<string, object>();
                            string sqlExpMest = "SELECT * FROM V_HIS_EXP_MEST WHERE PRESCRIPTION_ID IS NOT NULL AND " + SqlBind.AddIn(psExpMest, "PRESCRIPTION_ID", serviceReqIds);
                            result.ExpMests = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST>(sqlExpMest, psExpMest);

                            if (IsNotNullOrEmpty(result.ExpMests))
                            {
                                List<V_HIS_EXP_MEST> expMestReqs = result.ExpMests.Where(o => o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST && !o.BILL_ID.HasValue).ToList();
                                if (IsNotNullOrEmpty(expMestReqs))
                                {
                                    List<long> expMestReqIds = expMestReqs.Select(s => s.ID).ToList();
                                    this.GetDetailAndBean(result, expMestReqIds);
                                }
                                else
                                {
                                    List<V_HIS_EXP_MEST> expMestDones = result.ExpMests.Where(p => p.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE
                                    || p.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                                    || p.BILL_ID.HasValue).ToList();
                                    if (IsNotNullOrEmpty(expMestDones) && expMestDones.Count == result.ExpMests.Count)
                                    {
                                        List<long> expMestDoneIds = expMestDones.Select(s => s.ID).ToList();
                                        this.GetDetailAndBean(result, expMestDoneIds);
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
        /// Lay chi tiet thuoc/vat tu (view) va bean cua cac phieu xuat; gom 2 nhanh trung lap cu, moi cau 1 Dictionary bind IN-list
        /// </summary>
        private void GetDetailAndBean(HisExpMestForSaleSDO result, List<long> expMestIds)
        {
            Dictionary<string, object> psMedicine = new Dictionary<string, object>();
            Dictionary<string, object> psMaterial = new Dictionary<string, object>();
            string sqlMedicine = "SELECT * FROM V_HIS_EXP_MEST_MEDICINE WHERE IS_DELETE = 0 AND " + SqlBind.AddIn(psMedicine, "EXP_MEST_ID", expMestIds);
            string sqlMaterial = "SELECT * FROM V_HIS_EXP_MEST_MATERIAL WHERE IS_DELETE = 0 AND " + SqlBind.AddIn(psMaterial, "EXP_MEST_ID", expMestIds);
            result.ViewMedicines = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST_MEDICINE>(sqlMedicine, psMedicine);
            result.ViewMaterials = DAOWorker.SqlDAO.GetSql<V_HIS_EXP_MEST_MATERIAL>(sqlMaterial, psMaterial);
            if (IsNotNullOrEmpty(result.ViewMedicines))
            {
                Dictionary<string, object> psMediBean = new Dictionary<string, object>();
                string sqlMediBean = "SELECT * FROM HIS_MEDICINE_BEAN WHERE EXP_MEST_MEDICINE_ID IS NOT NULL AND " + SqlBind.AddIn(psMediBean, "EXP_MEST_MEDICINE_ID", result.ViewMedicines.Select(s => s.ID).ToList());
                result.MedicineBeans = DAOWorker.SqlDAO.GetSql<HIS_MEDICINE_BEAN>(sqlMediBean, psMediBean);
            }
            if (IsNotNullOrEmpty(result.ViewMaterials))
            {
                Dictionary<string, object> psMateBean = new Dictionary<string, object>();
                string sqlMateBean = "SELECT * FROM HIS_MATERIAL_BEAN WHERE EXP_MEST_MATERIAL_ID IS NOT NULL AND " + SqlBind.AddIn(psMateBean, "EXP_MEST_MATERIAL_ID", result.ViewMaterials.Select(s => s.ID).ToList());
                result.MaterialBeans = DAOWorker.SqlDAO.GetSql<HIS_MATERIAL_BEAN>(sqlMateBean, psMateBean);
            }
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
