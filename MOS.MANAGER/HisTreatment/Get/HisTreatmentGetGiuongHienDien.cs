using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentGet : GetBase
    {
        // TREATMENT_TYPE_ID = 3 (Dieu tri noi tru)
        private const string TREATMENT_TYPE_ID_NOI_TRU = "3";

        /// <summary>
        /// Danh sach khoa dieu tri noi tru kem so hien dien, giuong thuc ke, giuong ke hoach
        /// tai thoi diem truy van. (API /api/khoa-phong/giuong-hiendien)
        /// - Danh sach khoa: ALLOW_TREATMENT_TYPE_IDS chua '3'
        /// - hiendien: dem HIS_TREATMENT (OUT_TIME null, noi tru) theo LAST_DEPARTMENT_ID
        /// </summary>
        internal List<GiuongHienDienSDO> GetGiuongHienDien()
        {
            List<GiuongHienDienSDO> result = new List<GiuongHienDienSDO>();
            try
            {
                string query = "SELECT D.ID AS \"idkhoaphong\", " +
                    "NVL(C.HIENDIEN, 0) AS \"hiendien\", " +
                    "NVL(D.REALITY_PATIENT_COUNT, 0) AS \"giuongthucke\", " +
                    "NVL(D.THEORY_PATIENT_COUNT, 0) AS \"giuongkehoach\" " +
                    "FROM HIS_DEPARTMENT D " +
                    "LEFT JOIN (" +
                    "SELECT LAST_DEPARTMENT_ID AS DEP_ID, COUNT(*) AS HIENDIEN " +
                    "FROM HIS_TREATMENT " +
                    "WHERE OUT_TIME IS NULL AND NVL(IS_DELETE,0) = 0 " +
                    "AND TDL_TREATMENT_TYPE_ID = " + TREATMENT_TYPE_ID_NOI_TRU + " " +
                    "GROUP BY LAST_DEPARTMENT_ID" +
                    ") C ON C.DEP_ID = D.ID " +
                    "WHERE NVL(D.IS_DELETE,0) = 0 AND NVL(D.IS_ACTIVE,1) = 1 " +
                    "AND ',' || D.ALLOW_TREATMENT_TYPE_IDS || ',' LIKE '%," + TREATMENT_TYPE_ID_NOI_TRU + ",%' " +
                    "ORDER BY D.ID";

                result = DAOWorker.SqlDAO.GetSql<GiuongHienDienSDO>(query);
                if (result == null)
                {
                    result = new List<GiuongHienDienSDO>();
                    Inventec.Common.Logging.LogSystem.Error("Khong lay duoc danh sach giuong/hien dien khoa noi tru");
                    Inventec.Common.Logging.LogSystem.Error("_____query: " + query);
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
    }
}
