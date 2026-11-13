using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq.Prescription.InPatient.Create.SaleExpMest;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Prescription.InPatient.Create
{
    public class SaleExpMestProcessor: BusinessBase
    {
        private SaleExpMestCreate saleExpMestCreate;

        internal SaleExpMestProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.saleExpMestCreate = new SaleExpMestCreate(param);
        }

        internal bool Run(InPatientPresSDO data, List<HIS_SERVICE_REQ> outStockServiceReqs, ref List<HIS_EXP_MEST> saleExpMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST> lstSaleExpMest = null;
                List<string> sql = new List<string>();

                if (HisServiceReqCFG.AUTO_CREATE_SALE_EXP_MEST == HisServiceReqCFG.AutoCreateSaleExpMestOption.OPTION_2 && HisServiceReqCFG.DEFAULT_DRUG_STORE_PATIENT_TYPE_ID > 0 && IsNotNullOrEmpty(outStockServiceReqs) && data.DrugStoreId.HasValue)
                {
                    //Khong lay cac thuoc/vat tu ngoai vien
                    List<PresOutStockMetySDO> meties = data.ServiceReqMeties != null ? data.ServiceReqMeties.Where(o => HisMedicineTypeCFG.DATA.Exists(t => t.IS_OUT_HOSPITAL != Constant.IS_TRUE && t.ID == o.MedicineTypeId)).ToList() : null;

                    List<PresOutStockMatySDO> maties = data.ServiceReqMaties != null ? data.ServiceReqMaties.Where(o => HisMaterialTypeCFG.DATA.Exists(t => t.IS_OUT_HOSPITAL != Constant.IS_TRUE && t.ID == o.MaterialTypeId)).ToList() : null;

                    if (IsNotNullOrEmpty(meties) || IsNotNullOrEmpty(maties))
                    {
                        result = this.saleExpMestCreate.Run(outStockServiceReqs, data.DrugStoreId.Value, HisServiceReqCFG.DEFAULT_DRUG_STORE_PATIENT_TYPE_ID, maties, meties, ref lstSaleExpMest, ref sql, ref sqlParams);
                        if (sqls == null)
                        {
                            sqls = new List<string>();
                        }
                        sqls.AddRange(sql);
                    }
                    else
                    {
                        result = true;
                    }
                }
                else
                {
                    result = true;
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

        internal void Rollback()
        {
            this.saleExpMestCreate.RollBack();
        }
    }
}
