using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBid;
using MOS.MANAGER.HisSupplier;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisMedicalContract.CreateSdo
{
    class HisMedicalContractCreateSdo : BusinessBase
    {
        private MedicalContractProcessor medicalContractProcessor;
        private MaterialProcessor materialProcessor;
        private MedicineProcessor medicineProcessor;

        private HIS_MEDICAL_CONTRACT recentContract;

        internal HisMedicalContractCreateSdo()
            : base()
        {
            this.Init();
        }

        internal HisMedicalContractCreateSdo(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.medicalContractProcessor = new MedicalContractProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
        }

        internal bool Run(HisMedicalContractSDO data, ref HIS_MEDICAL_CONTRACT resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_BID data2 = null;
                HIS_SUPPLIER data3 = null;
                List<HIS_BID_MATERIAL_TYPE> bidMaterialTypes = null;
                List<HIS_BID_MEDICINE_TYPE> bidMedicineTypes = null;
                List<HIS_MATERIAL_TYPE> materialTypes = null;
                List<HIS_MEDICINE_TYPE> medicineTypes = null;
                HisSupplierCheck hisSupplierCheck = new HisSupplierCheck(base.param);
                HisBidCheck hisBidCheck = new HisBidCheck(base.param);
                HisMedicalContractCheck hisMedicalContractCheck = new HisMedicalContractCheck(base.param);
                if (flag && hisMedicalContractCheck.VerifyRequireField(data, isUpdate: false) && hisMedicalContractCheck.ValidData(data) && hisMedicalContractCheck.IsDuplicateData(data.MaterialTypes, data.MedicineTypes) && hisSupplierCheck.VerifyId(data.SupplierId, ref data3) && hisSupplierCheck.IsUnLock(data3) && (!data.BidId.HasValue || hisBidCheck.VerifyId(data.BidId.Value, ref data2)) && (!data.BidId.HasValue || hisBidCheck.IsUnLock(data2)) && hisMedicalContractCheck.VerifyBid(data, ref bidMaterialTypes, ref bidMedicineTypes) && hisMedicalContractCheck.VerifyType(data, ref materialTypes, ref medicineTypes))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!medicalContractProcessor.Run(data, ref recentContract))
                    {
                        throw new Exception("medicalContractProcessor. Rollback du lieu");
                    }
                    if (!materialProcessor.Run(recentContract, data.MaterialTypes, materialTypes, ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialProcessor. Rollback du lieu");
                    }
                    if (!medicineProcessor.Run(recentContract, data.MedicineTypes, medicineTypes, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls: " + sqls.ToString());
                    }
                    result = true;
                    resultData = recentContract;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
                base.param.HasException = true;
                Rollback();
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                medicineProcessor.Rollback();
                materialProcessor.Rollback();
                medicalContractProcessor.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
