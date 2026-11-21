using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBid;
using MOS.MANAGER.HisSupplier;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;
using MOS.LibraryEventLog;

namespace MOS.MANAGER.HisMedicalContract.UpdateSdo
{
    class HisMedicalContractUpdateSdo : BusinessBase
    {
        private MedicalContractProcessor medicalContractProcessor;
        private MaterialProcessor materialProcessor;
        private MedicineProcessor medicineProcessor;

        internal HisMedicalContractUpdateSdo()
            : base()
        {
            this.Init();
        }

        internal HisMedicalContractUpdateSdo(CommonParam param)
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
                HIS_MEDICAL_CONTRACT data2 = null;
                List<HIS_BID_MATERIAL_TYPE> bidMaterialTypes = null;
                List<HIS_BID_MEDICINE_TYPE> bidMedicineTypes = null;
                List<HIS_MATERIAL_TYPE> materialTypes = null;
                List<HIS_MEDICINE_TYPE> medicineTypes = null;
                List<HIS_MEDI_CONTRACT_MATY> oldMatys = null;
                List<HIS_MEDI_CONTRACT_METY> oldMetys = null;
                List<HIS_MEDICINE> medicines = null;
                List<HIS_MATERIAL> materials = null;
                HisMedicalContractCheck hisMedicalContractCheck = new HisMedicalContractCheck(base.param);
                if (flag && hisMedicalContractCheck.VerifyRequireField(data, isUpdate: true) && hisMedicalContractCheck.ValidData(data) && hisMedicalContractCheck.IsDuplicateData(data.MaterialTypes, data.MedicineTypes) && hisMedicalContractCheck.VerifyId(data.Id.Value, ref data2) && hisMedicalContractCheck.IsUnLock(data2) && hisMedicalContractCheck.VerifyChangeInfo(data, data2, ref oldMatys, ref oldMetys, ref medicines, ref materials) && hisMedicalContractCheck.VerifyBidUpdate(data, ref bidMaterialTypes, ref bidMedicineTypes, oldMatys, oldMetys) && hisMedicalContractCheck.VerifyType(data, ref materialTypes, ref medicineTypes))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> changePriceLogs = new List<string>();
                    List<HIS_SALE_PROFIT_CFG> saleProfitCfgs = null;
                    if (!medicalContractProcessor.Run(data, data2))
                    {
                        throw new Exception("medicalContractProcessor. Rollback du lieu");
                    }
                    if (!materialProcessor.Run(data2, data.MaterialTypes, materialTypes, materials, oldMatys, ref sqls, ref sqlParams, ref changePriceLogs, ref saleProfitCfgs))
                    {
                        throw new Exception("materialProcessor. Rollback du lieu");
                    }
                    if (!medicineProcessor.Run(data2, data.MedicineTypes, medicineTypes, medicines, oldMetys, ref sqls, ref sqlParams, ref changePriceLogs, ref saleProfitCfgs))
                    {
                        throw new Exception("medicineProcessor. Rollback du lieu");
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls: " + sqls.ToString());
                    }
                    if (!IsNotNullOrEmpty(changePriceLogs))
                    {
                        new EventLogGenerator(EventLog.Enum.HisMedicalContract_Sua, data2.MEDICAL_CONTRACT_CODE, data2.MEDICAL_CONTRACT_NAME).Run();
                    }
                    else
                    {
                        string text = string.Join("; ", changePriceLogs);
                        new EventLogGenerator(EventLog.Enum.HisMedicalContract_SuaCoSuaGia, data2.MEDICAL_CONTRACT_CODE, data2.MEDICAL_CONTRACT_NAME, text).Run();
                    }
                    result = true;
                    resultData = data2;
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
