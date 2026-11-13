using System;
using System.Collections.Generic;
using System.Data;
using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using Oracle.ManagedDataAccess.Client;

namespace MOS.MANAGER.CodeGenerator.HisKsk
{
    /// <summary>
    /// Sinh so thu tu KSK (7 so, reset theo nam, rieng tung loai) qua package HIS_RS.PKG_KSK_CODE.PRO_GET.
    /// Dung cho 4 loai kham suc khoe: tren 18 / duoi 18 / duoi 6 tuoi / KSK khac.
    /// Chi sinh khi TAO MOI ho so ket luan (KskExecuteV2); sua lai thi giu nguyen so.
    /// Chong trung do package (bang dem + UPDATE...RETURNING) - giong so ra vien (PKG_TREATMENT_END_CODE).
    /// </summary>
    public class KskCodeGenerator
    {
        public const string TYPE_OVER_EIGHTEEN  = "OVER_EIGHTEEN";
        public const string TYPE_UNDER_EIGHTEEN = "UNDER_EIGHTEEN";
        public const string TYPE_UNDER_SIX      = "UNDER_SIX";
        public const string TYPE_OTHER          = "OTHER";
        public const string TYPE_MENTAL         = "MENTAL";
        /// <summary>Giay KSK dinh ky nguoi hanh nghe lai xe o to - Mau 06 TT 25/2026 (can PKG_KSK_CODE ban co loai PRO_DRIVER).</summary>
        public const string TYPE_PRO_DRIVER     = "PRO_DRIVER";

        /// <summary>
        /// Tra ve so thu tu ke tiep (vd '0000001') cho loai KSK.
        /// Nam dem theo mocTime (thoi gian VAO VIEN cua ho so dieu tri - HIS_TREATMENT.IN_TIME),
        /// dinh dang so Inventec yyyymmddhh24miss; neu null thi package tu lay nam theo SYSDATE.
        /// Tra null neu loi (ghi log) - khi do khong gan ma, ho so van luu binh thuong.
        /// </summary>
        internal static string GetNext(string kskType, long? mocTime)
        {
            string result = null;
            try
            {
                string storedSql = "PKG_KSK_CODE.PRO_GET";

                OracleParameter typePar = new OracleParameter("P_KSK_TYPE", OracleDbType.Varchar2, 20);
                typePar.Direction = ParameterDirection.Input;
                typePar.Value = kskType;

                OracleParameter timePar = new OracleParameter("P_TIME", OracleDbType.Int64);
                timePar.Direction = ParameterDirection.Input;
                // Co thoi gian vao vien -> dem theo nam vao vien; khong co -> NULL de package lay nam SYSDATE
                timePar.Value = (mocTime.HasValue && mocTime.Value > 0) ? (object)mocTime.Value : DBNull.Value;

                OracleParameter codePar = new OracleParameter("P_CODE", OracleDbType.Varchar2, 50);
                codePar.Direction = ParameterDirection.Output;

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(OutputHandler, ref resultHolder, storedSql, codePar, typePar, timePar))
                {
                    result = (string)resultHolder;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        // Xu ly ket qua tra ve khi goi procedure (doc P_CODE)
        private static void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                if (parameters[0] != null && parameters[0].Value != null && parameters[0].Value != DBNull.Value)
                {
                    resultHolder = parameters[0].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
