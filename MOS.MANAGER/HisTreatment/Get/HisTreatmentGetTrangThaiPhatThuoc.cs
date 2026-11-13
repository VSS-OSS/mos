using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentGet : GetBase
    {
        // EXP_MEST_STT_ID = 5 (05 - Hoan thanh) = da phat thuoc.
        // Day la danh muc he thong (HIS_EXP_MEST_STT), dung chung moi co so nen giu la hang so.
        private const string EXP_MEST_STT_ID_HOAN_THANH = "5";

        // Ma quan ly hop le: chu, so, gach ngang, gach duoi, dau cham.
        // Cau lenh duoi day da bind bien nen day chi con la kiem tra dau vao (loai ma rac, gioi han do dai).
        private const string MAQL_PATTERN = "^[A-Za-z0-9_.-]+$";
        private const int MAQL_MAX_LENGTH = 50;

        /// <summary>
        /// Kiem tra trang thai phat thuoc theo danh sach maql (= HIS_TREATMENT.TREATMENT_CODE),
        /// khong gioi han ngay. Chi tra ve nhung maql da phat thuoc, lay lan phat thuoc gan nhat.
        /// (API POST /api/phat-thuoc/kiem-tra-trang-thai)
        ///
        /// KHONG loc theo kho: ID kho khac nhau o moi co so nen viet cung vao day la sai
        /// (truoc day cung MEDI_STOCK_ID = 234, sang co so dung kho 23 la API tra ve rong).
        /// Phieu xuat da hoan thanh gan voi ho so dieu tri thi coi nhu da phat thuoc, khong can biet kho nao.
        /// </summary>
        internal List<TrangThaiPhatThuocSDO> GetTrangThaiPhatThuoc(List<string> maqls)
        {
            List<TrangThaiPhatThuocSDO> result = new List<TrangThaiPhatThuocSDO>();
            try
            {
                if (maqls == null || maqls.Count == 0)
                {
                    return result;
                }

                List<string> safeMaqls = maqls
                    .Where(m => IsNotNull(m))
                    .Select(m => m.Trim())
                    .Where(m => m.Length > 0 && m.Length <= MAQL_MAX_LENGTH && Regex.IsMatch(m, MAQL_PATTERN))
                    .Distinct()
                    .ToList();

                if (safeMaqls.Count != maqls.Count)
                {
                    Inventec.Common.Logging.LogSystem.Warn(string.Format(
                        "GetTrangThaiPhatThuoc: bo qua {0}/{1} maql khong hop le", maqls.Count - safeMaqls.Count, maqls.Count));
                }
                if (safeMaqls.Count == 0)
                {
                    return result;
                }

                // Danh sach maql la du lieu dau vao (chuoi) -> bind tung phan tu, khong ghep chuoi vao cau lenh.
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string maqlInClause = string.Join(",", safeMaqls.Select(m => ":" + SqlBind.AddP(sqlParams, m)));

                // Khong loc theo ngay: 1 maql co the co nhieu phieu xuat -> lay lan phat thuoc gan nhat.
                string query = "SELECT E.TDL_TREATMENT_CODE AS \"maql\", " +
                    "TO_CHAR(TO_DATE(MAX(E.FINISH_TIME),'YYYYMMDDHH24MISS'),'YYYY-MM-DD\"T\"HH24:MI:SS') AS \"ngaygiophatthuoc\" " +
                    "FROM HIS_EXP_MEST E " +
                    "WHERE E.EXP_MEST_STT_ID = " + EXP_MEST_STT_ID_HOAN_THANH + " " +
                    "AND E.FINISH_TIME IS NOT NULL " +
                    "AND NVL(E.IS_DELETE,0) = 0 " +
                    "AND E.TDL_TREATMENT_CODE IN (" + maqlInClause + ") " +
                    "GROUP BY E.TDL_TREATMENT_CODE";

                result = DAOWorker.SqlDAO.GetSql<TrangThaiPhatThuocSDO>(query, sqlParams);
                if (result == null)
                {
                    result = new List<TrangThaiPhatThuocSDO>();
                    Inventec.Common.Logging.LogSystem.Error("Khong tim thay trang thai phat thuoc theo danh sach maql");
                    Inventec.Common.Logging.LogSystem.Error("_____query: " + query);
                }
                else if (result.Count == 0)
                {
                    Inventec.Common.Logging.LogSystem.Info("GetTrangThaiPhatThuoc khong co du lieu_____query: " + query);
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
