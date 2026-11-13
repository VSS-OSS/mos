using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMatyReq;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisExpMestMetyReq;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisExpMestBltyReq;
using MOS.MANAGER.HisExpMest.Common.Create;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using MOS.MANAGER.HisTreatment;
using MOS.OracleUDT;
using MOS.DAO.Sql;
using System.Data;
using Oracle.DataAccess.Client;
using MOS.UTILITY;

namespace MOS.MANAGER.HisExpMest.AggrExam.Export
{
    /// <summary>
    /// Thực xuất phiếu lĩnh
    /// - Phải làm việc tại kho
    /// - Kiểm tra các đơn nội trú đã khóa hồ sơ chưa
    /// - Phải tồn tại thông tin duyệt chưa thực xuất
    /// - Thực xuất thuốc theo exp_mest_medicine/material. 
    /// Lưu ý: cần xử lý cả các exp_mest_medicine/material của phiếu bù lẻ
    /// - Cập nhật trạng thái của các phiếu con
    /// - Kiểm tra nếu tất cả các phiếu con đều đã thực xuất hết thì cập nhật phiếu lĩnh sang trạng thái đã hoàn thành
    /// - Tạo sere_serv tương ứng
    /// </summary>
    partial class HisExpMestAggrExamExport : BusinessBase
    {
        private ChildProcessor childProcessor;
        private ParentProcessor parentProcessor;
        private MaterialProcessor materialProcessor;
        private MedicineProcessor medicineProcessor;
        private List<HIS_PROCESSING_LOCK> recentCreateProcessLockings = new List<HIS_PROCESSING_LOCK>();

        internal HisExpMestAggrExamExport()
            : base()
        {
            this.Init();
        }

        internal HisExpMestAggrExamExport(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.childProcessor = new ChildProcessor(param);
            this.parentProcessor = new ParentProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.medicineProcessor = new MedicineProcessor(param);
        }

        internal bool Run(HisExpMestSDO data, ref HIS_EXP_MEST resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST> children = null;
                HIS_EXP_MEST aggrExpMest = null;
                HIS_TREATMENT treatment = null;
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                bool valid = true;
                HisExpMestAggrExamExportCheck checker = new HisExpMestAggrExamExportCheck(param);
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && checker.IsAllowed(data, ref aggrExpMest);
                valid = valid && (!aggrExpMest.TDL_TREATMENT_ID.HasValue || treatmentChecker.VerifyId(aggrExpMest.TDL_TREATMENT_ID.Value, ref treatment));
                valid = valid && checker.Children(data.ExpMestId, ref children, ref medicines, ref materials);
                valid = valid && checker.CheckUnpaidOutPatientPrescription(treatment, aggrExpMest, children);
                valid = valid && commonChecker.IsUnNotTaken(children);
                valid = valid && commonChecker.IsUnNoExecute(children);
                valid = valid && checker.CheckValidData(aggrExpMest, medicines, materials);
                if (valid)
                {
                    string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    string userName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    long? time = Inventec.Common.DateTime.Get.Now();
                    List<string> sqls = new List<string>();
                    //Ham sinh SQL tu gan khoa (SqlBind.AddP/AddIn); orchestrator chi tao Dictionary rong va Execute
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    if (!this.childProcessor.Run(children, time.Value, loginName, userName))
                    {
                        throw new Exception("childProcessor: Ket thuc nghiep vu");
                    }
                    if (!this.parentProcessor.Run(aggrExpMest, time.Value, loginName, userName))
                    {
                        throw new Exception("parentProcessor: Ket thuc nghiep vu");
                    }

                    if (!this.medicineProcessor.Run(aggrExpMest, ref medicines, loginName, userName, time, ref sqls, sqlParams))
                    {
                        throw new Exception("medicineProcessor: Ket thuc nghiep vu");
                    }
                    if (!this.materialProcessor.Run(aggrExpMest, ref materials, loginName, userName, time, ref sqls, sqlParams))
                    {
                        throw new Exception("materialProcessor: Ket thuc nghiep vu");
                    }

                    ///execute sql se thuc hien cuoi cung de de dang trong viec rollback
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    LogSystem.Info("HisExpMestAggrExport process end");
                    // Tra lai trang thai phieu sau khi da huy phieu
                    resultData = new HisExpMestGet().GetById(aggrExpMest.ID);
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisExpMest_ThucXuatPhieuXuat).ExpMestCode(aggrExpMest.EXP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                this.RollBack();
                result = false;
            }
            return result;
        }

        internal bool Run(HisExpMestSDO data, ref List<V_HIS_EXP_MEST> resultData)
        {
            bool result = false;
            try
            {
                List<HIS_EXP_MEST> children = null;
                List<HIS_EXP_MEST> lstAggrExpMests = null;
                HIS_TREATMENT treatment = null;
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                bool valid = true;
                HisExpMestAggrExamExportCheck checker = new HisExpMestAggrExamExportCheck(param);
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                Dictionary<long, List<HIS_EXP_MEST>> dicChildExpMest = null;
                Dictionary<long, List<HIS_EXP_MEST_MATERIAL>> dicExpMestMaterial = null;
                Dictionary<long, List<HIS_EXP_MEST_MEDICINE>> dicExpMestMedicine = null;

                LogSystem.Info("HisExpMestAggrExport process Begin");
                valid = valid && commonChecker.VerifyRequireField(data);
                valid = valid && checker.IsAlloweds(data, ref lstAggrExpMests);
                valid = valid && this.ProcessingLock(lstAggrExpMests);
                valid = valid && commonChecker.IsSameTreatment(lstAggrExpMests);
                valid = valid && treatmentChecker.VerifyId(lstAggrExpMests.Where(o => o.TDL_TREATMENT_ID.HasValue).Select(o => o.TDL_TREATMENT_ID.Value).FirstOrDefault(), ref treatment);
                valid = valid && checker.Children(data, ref children, ref dicChildExpMest, ref medicines, ref dicExpMestMedicine, ref materials, ref dicExpMestMaterial);
                valid = valid && commonChecker.IsUnNotTaken(children);
                valid = valid && commonChecker.IsUnNoExecute(children);
                valid = valid && checker.CheckUnpaidOutPatientPrescription(treatment, lstAggrExpMests.FirstOrDefault(), children);
                foreach (var aggrExpMest in lstAggrExpMests)
                {
                    valid = valid && checker.CheckValidData(aggrExpMest,
                        dicExpMestMedicine.ContainsKey(aggrExpMest.ID) ? dicExpMestMedicine[aggrExpMest.ID] : new List<HIS_EXP_MEST_MEDICINE>(),
                        dicExpMestMaterial.ContainsKey(aggrExpMest.ID) ? dicExpMestMaterial[aggrExpMest.ID] : new List<HIS_EXP_MEST_MATERIAL>());
                }
                if (valid)
                {
                    string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    string userName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    long? time = Inventec.Common.DateTime.Get.Now();

                    // Tận dụng data đã có — không query thêm
                    TInt64 tAggrExpMestIds = new TInt64() { Int64Array = lstAggrExpMests.Select(o => o.ID).ToArray() };
                    TInt64 tChildIds = new TInt64() { Int64Array = children.Select(o => o.ID).ToArray() };
                    TInt64 tServiceReqIds = new TInt64()
                    {
                        Int64Array = children
                            .Where(o => o.SERVICE_REQ_ID.HasValue)
                            .Select(o => o.SERVICE_REQ_ID.Value).ToArray()
                    };
                    TInt64 tMedicineIds = new TInt64() { Int64Array = medicines.Select(o => o.ID).ToArray() };
                    TInt64 tMaterialIds = new TInt64() { Int64Array = materials.Select(o => o.ID).ToArray() };

                    string storedSql = "PRO_AGGR_EXAM_EXPORT";
                    OracleParameter param1 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TInt64>("P_AGGR_EXP_MEST_IDS", "HIS_RS.T_NUMBER", tAggrExpMestIds, ParameterDirection.Input);
                    OracleParameter param2 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TInt64>("P_CHILD_EXP_MEST_IDS", "HIS_RS.T_NUMBER", tChildIds, ParameterDirection.Input);
                    OracleParameter param3 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TInt64>("P_SERVICE_REQ_IDS", "HIS_RS.T_NUMBER", tServiceReqIds, ParameterDirection.Input);
                    OracleParameter param4 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TInt64>("P_MEDICINE_IDS", "HIS_RS.T_NUMBER", tMedicineIds, ParameterDirection.Input);
                    OracleParameter param5 = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TInt64>("P_MATERIAL_IDS", "HIS_RS.T_NUMBER", tMaterialIds, ParameterDirection.Input);
                    OracleParameter param6 = new OracleParameter("P_FINISH_TIME", OracleDbType.Int64, ParameterDirection.Input);
                    param6.Value = time;
                    OracleParameter param7 = new OracleParameter("P_LOGIN_NAME", OracleDbType.Varchar2, ParameterDirection.Input);
                    param7.Value = loginName;
                    OracleParameter param8 = new OracleParameter("P_USER_NAME", OracleDbType.Varchar2, ParameterDirection.Input);
                    param8.Value = userName;
                    OracleParameter param9 = new OracleParameter("O_RESULT", OracleDbType.Int64, ParameterDirection.Output);

                    object resultHolder = null;
                    if (DAOWorker.SqlDAO.ExecuteStoredUnmanagedNonQuery(OutputHandler, ref resultHolder, storedSql, param1, param2, param3, param4, param5, param6, param7, param8, param9))
                    {
                        result = (bool)resultHolder;
                    }

                    LogSystem.Info("HisExpMestAggrExport process end");
                    // Tra lai trang thai phieu sau khi da huy phieu
                    resultData = new HisExpMestGet().GetViewByIds(lstAggrExpMests.Select(o => o.ID).ToList());
                    foreach (var aggrExpMest in lstAggrExpMests)
                    {
                        new EventLogGenerator(EventLog.Enum.HisExpMest_ThucXuatPhieuXuat).ExpMestCode(aggrExpMest.EXP_MEST_CODE).Run();
                    }
                }
                this.TruncateProcessLocking();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                this.RollBack();
                result = false;
            }
            return result;
        }

        //Xu ly ket qua tra ve khi goi procedure
        private void OutputHandler(ref object resultHolder, OracleDataReader dataReader, params OracleParameter[] parameters)
        {
            try
            {
                resultHolder = false;
                if (parameters[8] != null && parameters[8].Value != null && parameters[8].Value != DBNull.Value)
                {
                    resultHolder = Int32.Parse(parameters[8].Value.ToString()) == Constant.IS_TRUE;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool ProcessingLock(List<HIS_EXP_MEST> data)
        {
            bool result = true;
            try
            {
                List<HIS_PROCESSING_LOCK> lstProcessingLock = new List<HIS_PROCESSING_LOCK>();
                foreach (var item in data)
                {
                    HIS_PROCESSING_LOCK processingLock = new HIS_PROCESSING_LOCK();
                    processingLock.TABLE_NAME = "HIS_EXP_MEST";
                    processingLock.TABLE_ID = item.ID;
                    processingLock.PROCESS_TYPE = null;
                    lstProcessingLock.Add(processingLock);
                }

                if (!DAOWorker.HisProcessingLockDAO.CreateList(lstProcessingLock))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisProcessingLock_DuLieuDangDuocXuLy);
                    throw new Exception("Them moi HIS_PROCESSING_LOCK that bai" + LogUtil.TraceData("HIS_PROCESSING_LOCK", lstProcessingLock));
                }
                recentCreateProcessLockings.AddRange(lstProcessingLock);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return result;
        }

        internal void TruncateProcessLocking()
        {
            if (IsNotNullOrEmpty(this.recentCreateProcessLockings))
            {
                Inventec.Common.Logging.LogSystem.Info("processingLock Truncate FirstOrDefault: " + recentCreateProcessLockings.FirstOrDefault().ID);
                if (!DAOWorker.HisProcessingLockDAO.TruncateList(this.recentCreateProcessLockings))
                {
                    LogSystem.Warn("Rollback du lieu HisProcessLocking that bai." + LogUtil.TraceData("recentCreateProcessLockings", this.recentCreateProcessLockings));
                }
                this.recentCreateProcessLockings = null;
            }
        }

        private void RollBack()
        {
            this.TruncateProcessLocking();
            this.childProcessor.Rollback();
            this.parentProcessor.Rollback();
        }
    }
}
