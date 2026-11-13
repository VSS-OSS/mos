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
        /// Tra cuu thong tin hanh chinh benh nhan theo ma benh nhan (API /api/benh-nhan/hanh-chanh)
        /// </summary>
        internal HanhChanhBenhNhanSDO GetHanhChanhBenhNhan(string mabn)
        {
            HanhChanhBenhNhanSDO result = null;
            try
            {
                if (!IsNotNull(mabn))
                {
                    return result;
                }

                string query = "SELECT P.PATIENT_CODE AS \"mabn\", " +
                    "P.VIR_PATIENT_NAME AS \"hoten\", " +
                    "(CASE WHEN NVL(P.IS_HAS_NOT_DAY_DOB,0) = 1 THEN SUBSTR(TO_CHAR(P.DOB),1,4) " +
                    "ELSE TO_CHAR(TO_DATE(SUBSTR(TO_CHAR(P.DOB),1,8),'YYYYMMDD'),'DD/MM/YYYY') END) AS \"ngaysinh\", " +
                    "TO_NUMBER(SUBSTR(TO_CHAR(P.DOB),1,4)) AS \"namsinh\", " +
                    "(SELECT G.GENDER_NAME FROM HIS_GENDER G WHERE G.ID = P.GENDER_ID) AS \"phai\", " +
                    "NVL(P.VIR_ADDRESS, P.ADDRESS) AS \"diachi\" " +
                    "FROM HIS_PATIENT P WHERE P.PATIENT_CODE = :param1";

                List<HanhChanhBenhNhanSDO> listResult = DAOWorker.SqlDAO.GetSql<HanhChanhBenhNhanSDO>(query, mabn);
                if (listResult == null)
                {
                    Inventec.Common.Logging.LogSystem.Error(string.Format("Khong tim thay thong tin hanh chinh benh nhan theo mabn:{0}", mabn));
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
