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
        /// Tra cuu so thu tu phat thuoc cua benh nhan ngoai tru trong ngay (=SYSDATE).
        /// stt = HIS_EXP_MEST.NUM_ORDER (so thu tu da duoc cap). (API /api/phat-thuoc/benh-nhan)
        /// </summary>
        internal PhatThuocBenhNhanSDO GetPhatThuocBenhNhan(string mabn, string ngay)
        {
            PhatThuocBenhNhanSDO result = null;
            try
            {
                if (!IsNotNull(mabn))
                {
                    return result;
                }

                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                // Mac dinh trong ngay (=SYSDATE); neu truyen ngay (YYYYMMDD) thi loc theo ngay do (phuc vu test).
                string ngayExpr = "TO_NUMBER(TO_CHAR(SYSDATE,'YYYYMMDD') || '000000')";
                if (IsNotNull(ngay))
                {
                    string safeNgay = new string(ngay.Where(char.IsDigit).ToArray());
                    if (safeNgay.Length >= 8)
                    {
                        long createDate = 0;
                        if (long.TryParse(safeNgay.Substring(0, 8) + "000000", out createDate))
                        {
                            ngayExpr = ":" + SqlBind.AddP(sqlParams, createDate);
                        }
                    }
                }

                string query = "SELECT * FROM (" +
                    "SELECT E.NUM_ORDER AS \"stt\", " +
                    "P.PATIENT_CODE AS \"mabn\", " +
                    "P.VIR_PATIENT_NAME AS \"hoten\", " +
                    "TO_NUMBER(SUBSTR(TO_CHAR(P.DOB),1,4)) AS \"namsinh\", " +
                    "E.TDL_TREATMENT_CODE AS \"maql\" " +
                    "FROM HIS_EXP_MEST E JOIN HIS_PATIENT P ON E.TDL_PATIENT_ID = P.ID " +
                    "WHERE E.TDL_PATIENT_CODE = :" + SqlBind.AddP(sqlParams, mabn) + " " +
                    "AND E.CREATE_DATE = " + ngayExpr + " " +
                    "AND E.NUM_ORDER IS NOT NULL " +
                    "AND NVL(E.IS_DELETE,0) = 0 " +
                    "ORDER BY E.NUM_ORDER DESC" +
                    ") WHERE ROWNUM = 1";

                List<PhatThuocBenhNhanSDO> listResult = DAOWorker.SqlDAO.GetSql<PhatThuocBenhNhanSDO>(query, sqlParams);
                if (listResult == null)
                {
                    Inventec.Common.Logging.LogSystem.Error(string.Format("Khong tim thay so phat thuoc theo mabn:{0}", mabn));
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
