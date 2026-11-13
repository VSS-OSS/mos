using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit
{
    /// <summary>
    /// Kiem tra CSDL da duoc bo sung cac cot phuc vu lien thong EMRToolkit hay chua.
    ///
    /// Tien trinh phai chay duoc ca khi vien moi cap nhat ma nguon ma CHUA chay DDL:
    /// khi do chi ghi nhat ky nhac chay DDL, khong nem loi ORA-00904 ra ngoai.
    /// Ket qua kiem tra duoc nho lai (mot lan cho moi tien trinh) de khong tra
    /// USER_TAB_COLUMNS o moi chu ky quet.
    /// </summary>
    internal class EmrToolkitColumnUtil
    {
        private static bool? hasServiceReqColumn;
        private static bool? hasTestIndexCommonCode;
        private static readonly object locker = new object();

        /// <summary>Ban ghi mot dong ket qua tra USER_TAB_COLUMNS</summary>
        private class ColumnProbeADO
        {
            public string COLUMN_NAME { get; set; }
        }

        /// <summary>
        /// HIS_SERVICE_REQ da co cot trang thai day chua. Chua co thi tien trinh khong quet
        /// (quet cung khong ra gi) va ghi nhat ky nhac chay DDL.
        /// </summary>
        internal static bool HasServiceReqColumn()
        {
            try
            {
                lock (locker)
                {
                    if (!hasServiceReqColumn.HasValue)
                    {
                        hasServiceReqColumn = Exists("HIS_SERVICE_REQ", "EMR_TOOLKIT_RESULT");

                        if (!hasServiceReqColumn.Value)
                        {
                            LogSystem.Warn("EMRTOOLKIT: CSDL chua bo sung cot EMR_TOOLKIT_RESULT / EMR_TOOLKIT_DESC / EMR_TOOLKIT_TIME cho HIS_SERVICE_REQ. Chay script docs/SQL_EmrToolkit_LabResult.sql truoc khi bat lien thong.");
                        }
                    }
                    return hasServiceReqColumn.Value;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Danh muc chi so da co cot ma dung chung chua. Chua co thi payload tam dung
        /// TEST_INDEX_CODE (xem EmrToolkitSereServTeinADO.MaDungChung).
        /// </summary>
        internal static bool HasTestIndexCommonCode()
        {
            try
            {
                lock (locker)
                {
                    if (!hasTestIndexCommonCode.HasValue)
                    {
                        hasTestIndexCommonCode = Exists("HIS_TEST_INDEX", "COMMON_CODE");

                        if (!hasTestIndexCommonCode.Value)
                        {
                            LogSystem.Warn("EMRTOOLKIT: danh muc chi so chua co cot COMMON_CODE. Tam dung TEST_INDEX_CODE lam ma dung chung khi gui len cong.");
                        }
                    }
                    return hasTestIndexCommonCode.Value;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>Tra cuu tren tu dien du lieu — khong phu thuoc EFMODEL</summary>
        private static bool Exists(string tableName, string columnName)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format(
                    "SELECT COLUMN_NAME FROM USER_TAB_COLUMNS WHERE TABLE_NAME = :{0} AND COLUMN_NAME = :{1}",
                    SqlBind.AddP(sqlParams, tableName),
                    SqlBind.AddP(sqlParams, columnName));

                List<ColumnProbeADO> data = DAOWorker.SqlDAO.GetSql<ColumnProbeADO>(sql, sqlParams);
                return data != null && data.Count > 0;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
