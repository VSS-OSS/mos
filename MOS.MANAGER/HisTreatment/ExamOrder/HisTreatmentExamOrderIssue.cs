using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;

namespace MOS.MANAGER.HisTreatment.ExamOrder
{
    /// <summary>
    /// Cap so phieu bang ke (HIS_TREATMENT.SOPHIEUMAU38) chay tu 1 theo ngay.
    /// - Moi dien dieu tri mot day so rieng. Dien Kham tinh theo ngay vao vien (IN_DATE),
    ///   cac dien khac tinh theo ngay vao dieu tri (CLINICAL_IN_TIME).
    /// - Dien Kham chi cap cho ho so BHYT; cac dien khac cap cho moi doi tuong.
    /// - Tang bo dem (HIS_ORDINAL TYPE = 30) va ghi so vao HIS_TREATMENT do
    ///   PKG_TREATMENT_EXAM_ORDER.PRO_ISSUE thuc hien, loi thi thu tuc tu rollback (bo dem khong tang).
    /// Ho so da co so cua dien hien tai thi thu tuc tra lai so cu, khong cap moi.
    ///
    /// KHAC voi HisTreatmentReceptionNumOrderIssue: cap so that bai KHONG duoc lam hong
    /// viec luu chi dinh, ke don. Lop nay khong nem loi, khong dat thong bao vao param,
    /// chi ghi log va tra null.
    /// </summary>
    class HisTreatmentExamOrderIssue : BusinessBase
    {
        internal HisTreatmentExamOrderIssue()
            : base()
        {

        }

        internal HisTreatmentExamOrderIssue(CommonParam paramIssue)
            : base(paramIssue)
        {

        }

        /// <summary>
        /// Cap so phieu bang ke cho ho so dieu tri.
        /// </summary>
        /// <param name="treatmentId">HIS_TREATMENT.ID</param>
        /// <param name="onlyBhyt">
        /// true  = goi tu luu chi dinh dich vu, ke don ngoai tru: chi cap cho ho so BHYT.
        /// false = goi tu API in bang ke: cap cho moi ho so thuoc dien duoc cap.
        /// </param>
        /// <returns>So phieu, hoac null neu ho so khong thuoc dien duoc cap / cau hinh tat / cap loi</returns>
        internal long? Run(long treatmentId, bool onlyBhyt)
        {
            long? result = null;
            try
            {
                //Khong bat cau hinh thi xu ly nhu hien tai
                if (!HisTreatmentCFG.IS_ISSUE_EXAM_ORDER)
                {
                    return null;
                }

                if (treatmentId <= 0)
                {
                    LogSystem.Warn("Khong co ho so dieu tri, khong cap so phieu bang ke. TreatmentId: " + treatmentId);
                    return null;
                }

                long bhytPatientTypeId = HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
                if (bhytPatientTypeId <= 0)
                {
                    //Thu tuc can doi tuong BHYT de biet ho so co phai BHYT hay khong
                    LogSystem.Warn("Chua xac dinh duoc doi tuong BHYT (HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT), khong cap so phieu bang ke. TreatmentId: " + treatmentId);
                    return null;
                }

                result = this.Issue(treatmentId, bhytPatientTypeId, onlyBhyt);
            }
            catch (Exception ex)
            {
                //Cap so that bai khong duoc lam hong viec luu chi dinh, ke don
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Goi PKG_TREATMENT_EXAM_ORDER.PRO_ISSUE. Tra ve null neu loi hoac ho so khong duoc cap so
        /// </summary>
        private long? Issue(long treatmentId, long bhytPatientTypeId, bool onlyBhyt)
        {
            long? result = null;
            string storedSql = "PKG_TREATMENT_EXAM_ORDER.PRO_ISSUE";
            try
            {
                //Tham so duoc gan theo vi tri, thu tu phai dung thu tu khai bao cua thu tuc
                OracleParameter treatmentIdPar = new OracleParameter("P_TREATMENT_ID", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = treatmentId
                };
                OracleParameter bhytPatientTypeIdPar = new OracleParameter("P_BHYT_PATIENT_TYPE_ID", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = bhytPatientTypeId
                };
                OracleParameter onlyBhytPar = new OracleParameter("P_ONLY_BHYT", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = onlyBhyt ? 1 : 0
                };
                OracleParameter numOrderPar = new OracleParameter("P_NUM_ORDER", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Output
                };

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(OutputHandler, ref resultHolder, storedSql, treatmentIdPar, bhytPatientTypeIdPar, onlyBhytPar, numOrderPar))
                {
                    result = (long?)resultHolder;
                }
                else
                {
                    LogSystem.Error("Goi " + storedSql + " that bai. TreatmentId: " + treatmentId + ", OnlyBhyt: " + onlyBhyt);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        //Xu ly ket qua tra ve khi goi procedure
        private static void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                //P_NUM_ORDER la tham so cuoi cung
                OracleParameter outputParam = parameters != null && parameters.Length > 0 ? parameters[parameters.Length - 1] : null;
                if (outputParam != null && outputParam.Value != null && outputParam.Value != DBNull.Value)
                {
                    //Thu tuc tra NULL khi ho so khong duoc cap so (gia tri null cua Oracle co ToString() la "null")
                    string raw = outputParam.Value.ToString();
                    long numOrder;
                    if (!String.IsNullOrWhiteSpace(raw) && !MOS.UTILITY.Constant.DB_NULL_STR.Equals(raw) && long.TryParse(raw, out numOrder))
                    {
                        resultHolder = numOrder;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
