using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.DAO.Sql
{
    class SqlHelper
    {
        private static int GetTemplateSize(int count)
        {
            if (count <= 50) return 50;
            if (count <= 100) return 100;
            if (count <= 200) return 200;
            if (count <= 500) return 500;
            if (count <= 700) return 700;
            if (count <= 1000) return 1000;

            return ((count + 999) / 1000) * 1000;
        }

        internal static void BuildInClause<T>(SqlBuildResult r, string col, string prefix, List<T> values, T fillerValue = default(T))
        {
            if (values == null)
                return;

            if (values.Count == 0)
            {
                r.Conditions.Add("1 = -1");
                return;
            }

            int templateSize = GetTemplateSize(values.Count);

            List<string> blocks = new List<string>();

            int paramIndex = 0;

            for (int blockStart = 0; blockStart < templateSize; blockStart += 1000)
            {
                int blockSize = Math.Min(1000, templateSize - blockStart);

                List<string> ps = new List<string>(blockSize);

                for (int i = 0; i < blockSize; i++)
                {
                    string p = prefix + "_" + paramIndex;

                    ps.Add(":" + p);

                    int valueIndex = blockStart + i;

                    r.Parameters[p] =
                        valueIndex < values.Count
                            ? (object)values[valueIndex]
                            : fillerValue;

                    paramIndex++;
                }

                blocks.Add(
                    string.Format(
                        "{0} IN ({1})",
                        col,
                        string.Join(",", ps)));
            }

            r.Conditions.Add(
                "(" + string.Join(" OR ", blocks) + ")");
        }

        internal static void BuildNotInClause<T>(SqlBuildResult r, string col, string prefix, List<T> values, T fillerValue = default(T))
        {
            if (values == null)
                return;

            if (values.Count == 0)
            {
                return;
            }

            int templateSize = GetTemplateSize(values.Count);

            List<string> blocks = new List<string>();

            int paramIndex = 0;

            for (int blockStart = 0; blockStart < templateSize; blockStart += 1000)
            {
                int blockSize = Math.Min(1000, templateSize - blockStart);

                List<string> ps = new List<string>(blockSize);

                for (int i = 0; i < blockSize; i++)
                {
                    string p = prefix + "_" + paramIndex;

                    ps.Add(":" + p);

                    int valueIndex = blockStart + i;

                    r.Parameters[p] =
                        valueIndex < values.Count
                            ? (object)values[valueIndex]
                            : fillerValue;

                    paramIndex++;
                }

                blocks.Add(
                    string.Format(
                        "{0} NOT IN ({1})",
                        col,
                        string.Join(",", ps)));
            }

            r.Conditions.Add(
                "(" + string.Join(" AND ", blocks) + ")");
        }

        internal static void AddParam(SqlBuildResult result, string condition, string paramName, object value)
        {
            result.Conditions.Add(condition);
            result.Parameters[paramName] = value;
        }

        internal static void AddExact(SqlBuildResult r, string col, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                string p = col;
                r.Conditions.Add(string.Format("{0} = :{1}", col, p));
                r.Parameters[p] = value;
            }
        }

        internal static void AddLocalParam(SqlBuildResult r, string name, object value)
        {
            if (!r.Parameters.ContainsKey(name))
                r.Parameters[name] = value;
        }

        /// <summary>
        /// Sinh 1 vế LIKE dùng bind variable: (LOWER(col) LIKE '%' || :param || '%' ESCAPE '\').
        /// Wildcard '%' ghép NGOÀI giá trị bind -> keyword được tham số hóa, tránh SQL injection.
        /// Đồng thời đăng ký param vào r.Parameters. Trả về chuỗi điều kiện để caller ghép OR.
        /// </summary>
        internal static string LikeTerm(SqlBuildResult r, string col, string paramName, string keyword)
        {
            r.Parameters[paramName] = keyword;
            return string.Format("(LOWER({0}) LIKE '%' || :{1} || '%' ESCAPE '\\')", col, paramName);
        }

        /// <summary>
        /// Thêm 1 khối "(LIKE col1 OR LIKE col2 OR ...)" cho cùng 1 keyword (1 bind param dùng lại).
        /// Bỏ qua khi keyword rỗng hoặc không có cột.
        /// </summary>
        internal static void AddKeywordOr(SqlBuildResult r, string paramName, string keyword, params string[] columns)
        {
            if (string.IsNullOrWhiteSpace(keyword) || columns == null || columns.Length == 0)
                return;

            List<string> parts = new List<string>(columns.Length);
            // Đăng ký param 1 lần; các cột dùng lại cùng :paramName (Oracle EF bind theo tên).
            r.Parameters[paramName] = keyword;
            foreach (var col in columns)
                parts.Add(string.Format("(LOWER({0}) LIKE '%' || :{1} || '%' ESCAPE '\\')", col, paramName));

            r.Conditions.Add("(" + string.Join(" OR ", parts) + ")");
        }
    }
}
