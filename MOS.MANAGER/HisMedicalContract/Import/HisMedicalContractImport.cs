using Inventec.Core;
using Inventec.Common.Logging;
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
using MOS.LibraryBug;

namespace MOS.MANAGER.HisMedicalContract.Import
{
    class HisMedicalContractImport : BusinessBase
    {
        private List<HIS_MEDICAL_CONTRACT> recentHisMedicalContracts = null;

        internal HisMedicalContractImport()
            : base()
        {
            this.Init();
        }

        internal HisMedicalContractImport(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.recentHisMedicalContracts = new List<HIS_MEDICAL_CONTRACT>();
        }

        internal bool Run(List<HIS_MEDICAL_CONTRACT> listData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_BID data = null;
                HIS_SUPPLIER data2 = null;
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                List<HIS_BID_MATERIAL_TYPE> bidMaterialTypes = null;
                List<HIS_BID_MEDICINE_TYPE> bidMedicineTypes = null;
                List<HIS_MATERIAL_TYPE> materialTypes = null;
                List<HIS_MEDICINE_TYPE> medicineTypes = null;
                HisMedicalContractImportCheck hisMedicalContractImportCheck = new HisMedicalContractImportCheck(base.param);
                HisSupplierCheck hisSupplierCheck = new HisSupplierCheck(base.param);
                HisBidCheck hisBidCheck = new HisBidCheck(base.param);
                flag = flag && IsNotNullOrEmpty(listData) && hisMedicalContractImportCheck.IsDuplicateOrExists(listData);
                if (flag)
                {
                    foreach (HIS_MEDICAL_CONTRACT listDatum in listData)
                    {
                        flag = flag && hisMedicalContractImportCheck.VerifyRequireField(listDatum);
                        flag = flag && hisMedicalContractImportCheck.ValidData(listDatum);
                        flag = flag && hisMedicalContractImportCheck.IsDuplicateMatyAndMety(listDatum.HIS_MEDI_CONTRACT_MATY, listDatum.HIS_MEDI_CONTRACT_METY);
                        flag = flag && hisSupplierCheck.VerifyId(listDatum.SUPPLIER_ID, ref data2);
                        flag = flag && hisSupplierCheck.IsUnLock(data2);
                        flag = flag && (!listDatum.BID_ID.HasValue || hisBidCheck.VerifyId(listDatum.BID_ID.Value, ref data));
                        flag = flag && (!listDatum.BID_ID.HasValue || hisBidCheck.IsUnLock(data));
                        flag = flag && hisMedicalContractImportCheck.VerifyBid(listDatum, ref bidMaterialTypes, ref bidMedicineTypes);
                        flag = flag && hisMedicalContractImportCheck.VerifyType(listDatum, ref materialTypes, ref medicineTypes, ref sqls, ref sqlParams);
                    }
                    if (flag)
                    {
                        if (!DAOWorker.HisMedicalContractDAO.CreateList(listData))
                        {
                            BugUtil.SetBugCode(base.param, Bug.Enum.HisMedicalContract_ThemMoiThatBai);
                            throw new Exception("Them moi danh sach thong tin HisMedicalContract that bai." + LogUtil.TraceData("listData", listData));
                        }
                        if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                        {
                            throw new Exception("Nhap khau hop dong duoc update db that bai sqls: " + sqls.ToString());
                        }
                        recentHisMedicalContracts.AddRange(listData);
                        result = true;
                    }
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
                if (IsNotNullOrEmpty(this.recentHisMedicalContracts))
                {
                    if (!DAOWorker.HisMedicalContractDAO.TruncateList(this.recentHisMedicalContracts))
                    {
                        LogSystem.Warn("Rollback du lieu HisMedicalContract that bai, can kiem tra lai." + LogUtil.TraceData("recentHisMedicalContracts", this.recentHisMedicalContracts));
                    }
                    this.recentHisMedicalContracts = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
