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
        /// <summary>
        /// Tra cuu thong tin hanh chinh + thoi gian vao/ra vien theo so vao vien (IN_CODE).
        /// Chi ap dung benh nhan: da xuat vien (OUT_TIME), da thanh toan (IS_LOCK_FEE=1),
        /// da duyet ho so xuat vien (IS_APPROVE_FINISH=1). (API /api/hsba/sovaovien)
        /// </summary>
        internal HanhChinhSoVaoVienSDO GetHanhChinhSoVaoVien(string sovaovien)
        {
            HanhChinhSoVaoVienSDO result = null;
            try
            {
                if (!IsNotNull(sovaovien))
                {
                    return result;
                }

                string query = "SELECT T.IN_CODE AS \"sovaovien\", " +
                    "P.PATIENT_CODE AS \"mabn\", " +
                    "P.VIR_PATIENT_NAME AS \"hoten\", " +
                    "(SELECT G.GENDER_NAME FROM HIS_GENDER G WHERE G.ID = P.GENDER_ID) AS \"gioitinh\", " +
                    "(CASE WHEN NVL(P.IS_HAS_NOT_DAY_DOB,0) = 1 THEN SUBSTR(TO_CHAR(P.DOB),1,4) " +
                    "ELSE TO_CHAR(TO_DATE(SUBSTR(TO_CHAR(P.DOB),1,8),'YYYYMMDD'),'DD/MM/YYYY') END) AS \"ngaysinh\", " +
                    "TO_CHAR(TO_DATE(SUBSTR(TO_CHAR(T.IN_TIME),1,8),'YYYYMMDD'),'DD/MM/YYYY') AS \"ngayvao\", " +
                    "TO_CHAR(TO_DATE(SUBSTR(TO_CHAR(T.OUT_TIME),1,8),'YYYYMMDD'),'DD/MM/YYYY') AS \"ngayra\" " +
                    "FROM HIS_TREATMENT T JOIN HIS_PATIENT P ON T.PATIENT_ID = P.ID " +
                    "WHERE T.IN_CODE = :param1 " +
                    "AND T.OUT_TIME IS NOT NULL " +
                    "AND NVL(T.IS_LOCK_FEE,0) = 1 " +
                    "AND NVL(T.IS_APPROVE_FINISH,0) = 1";

                List<HanhChinhSoVaoVienSDO> listResult = DAOWorker.SqlDAO.GetSql<HanhChinhSoVaoVienSDO>(query, sovaovien);
                if (listResult == null)
                {
                    Inventec.Common.Logging.LogSystem.Error(string.Format("Khong tim thay thong tin theo sovaovien:{0}", sovaovien));
                    Inventec.Common.Logging.LogSystem.Error("_____query: " + query);
                }
                else
                {
                    result = listResult.FirstOrDefault();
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
