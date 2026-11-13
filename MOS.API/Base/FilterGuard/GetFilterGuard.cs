using Inventec.Common.Logging;
using MOS.Filter;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace MOS.API.Base.FilterGuard
{
    /// <summary>
    /// Kết quả soi một request.
    /// </summary>
    public class GuardResult
    {
        /// <summary>Request thuộc diện được bảo vệ và KHÔNG có điều kiện lọc nào có nghĩa.</summary>
        public bool NoFilter { get; set; }
        /// <summary>Đã ép filter về vô nghiệm, api sẽ trả danh sách rỗng.</summary>
        public bool Blocked { get; set; }
        /// <summary>Các trường client có truyền lên nhưng không được tính là điều kiện lọc.</summary>
        public string SentFields { get; set; }

        /// <summary>
        /// true = client CÓ gửi trường trông như điều kiện lọc, nhưng Query() của api này không đọc chúng
        /// nên xuống DB vẫn là không có mệnh đề WHERE. Đây là ca khó thấy nhất, cần phân biệt trong log.
        /// </summary>
        public bool IneffectiveFields { get; set; }
    }

    /// <summary>
    /// Bắt buộc các api GET của bảng NGHIỆP VỤ phải có điều kiện lọc.
    ///
    /// Vì sao cần: quy ước chung của MOS là filter rỗng thì <c>listXExpression</c> rỗng, DAO không sinh
    /// mệnh đề WHERE nào, và câu lệnh trở thành quét toàn bảng (xem MOS.DAO\...\XGet.cs). Với bảng danh mục
    /// thì vô hại, nhưng với bảng phát sinh dữ liệu hàng ngày (HIS_SERE_SERV, HIS_SERVICE_REQ,
    /// HIS_TREATMENT, HIS_PATIENT...) thì một lượt gọi rỗng kéo cả bảng ra RAM rồi serialize sang JSON.
    ///
    /// Cách chặn: KHÔNG sửa 1000+ file <c>*FilterQuery.cs</c>. Guard ép hai trường có sẵn ở
    /// <see cref="FilterBase"/> là <c>ID = -1</c> và <c>IDs = [-1]</c>. Hai trường này được
    /// <c>Query()</c> của gần như toàn bộ filter xử lý sẵn, nên câu lệnh thành vô nghiệm và api trả về
    /// danh sách rỗng ĐÚNG shape cũ (<c>{ Data: [], Success: true }</c>) - client cũ không vỡ.
    /// Đây cũng chính là quy ước sẵn có của codebase: nhánh catch của <c>Query()</c> thêm
    /// <c>o.ID == NEGATIVE_ID</c> để trả về rỗng.
    ///
    /// Danh sách controller được bảo vệ và các trường không tính là điều kiện lọc khai báo ở
    /// App_Data\GetFilterGuard.json.
    /// </summary>
    public static class GetFilterGuard
    {
        /// <summary>Khoá lưu kết quả vào Request.Properties để handler đọc lại lúc trả response.</summary>
        public const string RequestPropertyKey = "MOS.API.GetFilterGuard.Result";

        /// <summary>Header báo cho client biết request thiếu điều kiện lọc: warn = còn trả dữ liệu, blocked = đã chặn.</summary>
        public const string ResponseHeaderName = "X-MOS-Filter-Guard";

        private const string ApiDataPropertyName = "ApiData";
        private const long SentinelId = -1L;

        //Reflection là thứ đắt nhất trong luồng này nên cache theo Type, dùng lại cho mọi request
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> readablePropertyCache =
            new ConcurrentDictionary<Type, PropertyInfo[]>();
        private static readonly ConcurrentDictionary<Type, PropertyInfo> apiDataPropertyCache =
            new ConcurrentDictionary<Type, PropertyInfo>();
        private static readonly ConcurrentDictionary<Type, MethodInfo> queryMethodCache =
            new ConcurrentDictionary<Type, MethodInfo>();
        private static readonly ConcurrentDictionary<Type, FieldInfo[]> expressionFieldCache =
            new ConcurrentDictionary<Type, FieldInfo[]>();

        /// <summary>
        /// Các bộ (kiểu filter + tập trường) đã xác nhận là CÓ tác dụng thật.
        ///
        /// Chỉ nhớ kết luận "có tác dụng", tuyệt đối không nhớ kết luận "không có tác dụng". Lý do:
        /// một số Query() xét cả GIÁ TRỊ chứ không chỉ xét có gán hay chưa
        /// (<c>if (this.IS_EXPEND.HasValue &amp;&amp; this.IS_EXPEND.Value)</c>), nên cùng một tập trường
        /// vẫn có thể ra kết luận khác nhau. Nhớ sai theo hướng "có tác dụng" thì chỉ là bỏ lọt một
        /// request - đúng bằng hành vi cũ. Nhớ sai theo hướng "không có tác dụng" thì CHẶN OAN một
        /// request hợp lệ, tức làm trắng màn hình nghiệp vụ. Chỉ chấp nhận rủi ro theo hướng thứ nhất.
        ///
        /// Nhờ vậy luồng bình thường (client gọi đúng cách) chỉ trả giá cho lần gọi đầu tiên.
        /// </summary>
        private static readonly ConcurrentDictionary<string, bool> effectiveFieldSetCache =
            new ConcurrentDictionary<string, bool>();

        /// <summary>
        /// Soi một request GET. Trả về null nếu request không thuộc diện bảo vệ hoặc đã có điều kiện lọc.
        /// Ở mode Enforce, hàm này SỬA trực tiếp đối tượng filter (ép về vô nghiệm).
        /// </summary>
        public static GuardResult Inspect(object apiParam, string controller, string action)
        {
            try
            {
                GetFilterGuardSettings settings = GetFilterGuardConfig.Current;
                if (settings.ResolvedMode == GuardMode.Off)
                {
                    return null;
                }
                if (settings.OnlyGetActionsResolved && !IsGetAction(action))
                {
                    return null;
                }

                GetFilterGuardRule rule = FindRule(settings, controller, action);
                if (rule == null)
                {
                    return null;
                }

                object apiData = GetApiData(apiParam);
                //ApiData null thì Manager đã tự trả về rỗng (valid = IsNotNull(filter) sai) => không cần ép gì
                if (apiData == null)
                {
                    return null;
                }

                FilterBase filter = apiData as FilterBase;
                if (filter == null)
                {
                    //Action nhận SDO/entity chứ không nhận filter chuẩn: không thuộc phạm vi guard
                    return null;
                }

                string ignoredButSent;
                List<PropertyInfo> candidates = FindCandidateFields(filter, settings, rule, out ignoredButSent);

                string sentFields;
                if (candidates.Count > 0)
                {
                    if (!settings.VerifyEffectiveConditionResolved)
                    {
                        return null;
                    }

                    //Co truong trong dien tinh la dieu kien loc, nhung phai kiem tiep: Query() cua api
                    //nay co THUC SU doc chung khong. Xem VerifyEffectiveCondition trong file cau hinh.
                    if (IsEffective(filter, candidates) != EffectiveVerdict.Ineffective)
                    {
                        return null;
                    }

                    sentFields = Join(candidates);
                }
                else
                {
                    sentFields = ignoredButSent;
                }

                GuardResult result = new GuardResult();
                result.NoFilter = true;
                result.SentFields = sentFields;
                result.IneffectiveFields = candidates.Count > 0;

                if (settings.ResolvedMode == GuardMode.Enforce)
                {
                    result.Blocked = ApplySentinel(filter);
                    if (!result.Blocked)
                    {
                        //Filter không có ID/IDs để ép => không chặn được kiểu này. Vẫn trả dữ liệu
                        //(không dám đổi shape response) nhưng ghi log ERROR để biết mà xử riêng.
                        LogSystem.Error("MOS.API.GetFilterGuard: khong ep duoc filter ve vo nghiem cho "
                            + controller + "/" + action + " (kieu " + filter.GetType().Name
                            + " khong co ID/IDs ghi duoc). Can bo controller nay khoi GetFilterGuard.json"
                            + " hoac chan rieng trong Query().");
                    }
                }

                WriteLog(controller, action, settings.ResolvedMode, result);
                return result;
            }
            catch (Exception ex)
            {
                //Guard hỏng KHÔNG được phép làm chết api
                LogSystem.Error("MOS.API.GetFilterGuard: loi khi soi dieu kien loc cua "
                    + controller + "/" + action + " => bo qua, giu hanh vi cu.", ex);
                return null;
            }
        }

        private static bool IsGetAction(string action)
        {
            return !string.IsNullOrWhiteSpace(action)
                && action.StartsWith("Get", StringComparison.OrdinalIgnoreCase);
        }

        private static GetFilterGuardRule FindRule(GetFilterGuardSettings settings, string controller, string action)
        {
            if (string.IsNullOrWhiteSpace(controller))
            {
                return null;
            }

            List<GetFilterGuardRule> rules;
            if (!settings.RulesByController.TryGetValue(controller, out rules) || rules == null)
            {
                return null;
            }

            //Dòng khai ĐÍCH DANH action thắng dòng "*", để khai được đặc thù của từng api mà không
            //phải liệt kê lại toàn bộ các action còn lại của controller.
            foreach (GetFilterGuardRule rule in rules)
            {
                if (rule != null && MatchesActionExactly(rule, action))
                {
                    return rule;
                }
            }
            foreach (GetFilterGuardRule rule in rules)
            {
                if (rule != null && GetFilterGuardSettings.IsWildcardRule(rule))
                {
                    return rule;
                }
            }
            return null;
        }

        private static bool MatchesActionExactly(GetFilterGuardRule rule, string action)
        {
            if (rule.Actions == null || string.IsNullOrWhiteSpace(action))
            {
                return false;
            }
            foreach (string item in rule.Actions)
            {
                if (!string.IsNullOrWhiteSpace(item)
                    && item.Trim().Equals(action, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static object GetApiData(object apiParam)
        {
            if (apiParam == null)
            {
                return null;
            }
            Type type = apiParam.GetType();
            PropertyInfo property = apiDataPropertyCache.GetOrAdd(type,
                t => t.GetProperty(ApiDataPropertyName, BindingFlags.Public | BindingFlags.Instance));
            if (property == null || !property.CanRead)
            {
                return null;
            }
            return property.GetValue(apiParam, null);
        }

        /// <summary>
        /// Các trường client CÓ gán giá trị và thuộc diện được tính là điều kiện lọc (theo tên).
        /// <paramref name="ignoredButSent"/> trả về các trường có gửi nhưng bị loại theo cấu hình,
        /// để đọc log là biết ngay client đang gửi gì.
        /// </summary>
        private static List<PropertyInfo> FindCandidateFields(object filter, GetFilterGuardSettings settings,
            GetFilterGuardRule rule, out string ignoredButSent)
        {
            List<PropertyInfo> candidates = new List<PropertyInfo>();
            List<string> ignored = new List<string>();

            HashSet<string> requireAny = ToSet(rule.RequireAny);
            HashSet<string> extraNonSelective = ToSet(rule.ExtraNonSelectiveFields);

            PropertyInfo[] properties = readablePropertyCache.GetOrAdd(filter.GetType(),
                t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                      .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                      .ToArray());

            foreach (PropertyInfo property in properties)
            {
                object value;
                try
                {
                    value = property.GetValue(filter, null);
                }
                catch (Exception)
                {
                    //Property tính toán bị lỗi thì bỏ qua, không coi là điều kiện lọc
                    continue;
                }

                if (!IsAssigned(value))
                {
                    continue;
                }

                bool counted = !settings.NonSelectiveSet.Contains(property.Name)
                    && (extraNonSelective == null || !extraNonSelective.Contains(property.Name))
                    && (requireAny == null || requireAny.Contains(property.Name));

                if (counted)
                {
                    candidates.Add(property);
                }
                else
                {
                    ignored.Add(property.Name);
                }
            }

            ignoredButSent = string.Join(",", ignored.ToArray());
            return candidates;
        }

        /// <summary>
        /// Khoá cache: kiểu filter + tập trường. Thứ tự trường luôn ổn định vì danh sách property được
        /// lấy từ cache theo cùng một thứ tự phản chiếu, nên không cần sắp xếp lại.
        /// </summary>
        private static string BuildFieldSetKey(Type type, List<PropertyInfo> candidates)
        {
            System.Text.StringBuilder builder = new System.Text.StringBuilder(type.FullName);
            for (int i = 0; i < candidates.Count; i++)
            {
                builder.Append('|').Append(candidates[i].Name);
            }
            return builder.ToString();
        }

        private static string Join(List<PropertyInfo> properties)
        {
            string[] names = new string[properties.Count];
            for (int i = 0; i < properties.Count; i++)
            {
                names[i] = properties[i].Name;
            }
            return string.Join(",", names);
        }

        /// <summary>
        /// Các trường client gửi lên có thực sự sinh ra điều kiện truy vấn hay không.
        /// </summary>
        private enum EffectiveVerdict
        {
            /// <summary>Có sinh thêm điều kiện - request hợp lệ, guard không can thiệp.</summary>
            Effective = 0,
            /// <summary>Không sinh thêm điều kiện nào - xuống DB vẫn là quét toàn bảng.</summary>
            Ineffective = 1,
            /// <summary>Không kết luận được (không gọi được Query(), nhân bản lỗi...) - phải cho qua.</summary>
            Unknown = 2
        }

        /// <summary>
        /// Đo đóng góp THẬT của các trường client gửi lên, bằng cách gọi chính <c>Query()</c> của filter đó
        /// hai lần trên hai bản nhân bản:
        ///
        ///   A = số điều kiện sinh ra khi giữ nguyên filter client gửi
        ///   B = số điều kiện sinh ra khi XOÁ hết các trường đang xét
        ///
        /// A > B nghĩa là các trường đó có tác dụng thật. A == B nghĩa là <c>Query()</c> không đọc chúng,
        /// và câu lệnh xuống DB không có thêm mệnh đề WHERE nào - đúng cái bug đang muốn chặn.
        ///
        /// Phải nhân bản chứ không được gọi trên chính đối tượng gốc: <c>Query()</c> cộng dồn vào field
        /// <c>listXExpression</c> CỦA THỂ HIỆN, gọi hai lần trên cùng một thể hiện sẽ làm nhân đôi điều kiện
        /// ở lượt Manager gọi sau đó.
        /// </summary>
        private static EffectiveVerdict IsEffective(object filter, List<PropertyInfo> candidates)
        {
            try
            {
                Type type = filter.GetType();

                string cacheKey = BuildFieldSetKey(type, candidates);
                if (effectiveFieldSetCache.ContainsKey(cacheKey))
                {
                    return EffectiveVerdict.Effective;
                }

                MethodInfo query = queryMethodCache.GetOrAdd(type,
                    t => t.GetMethod("Query", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                        null, Type.EmptyTypes, null));
                if (query == null)
                {
                    return EffectiveVerdict.Unknown;
                }

                object full = ShallowCopy(filter, type, null);
                object stripped = ShallowCopy(filter, type, candidates);
                if (full == null || stripped == null)
                {
                    return EffectiveVerdict.Unknown;
                }

                int countFull = CountConditions(full, query);
                int countStripped = CountConditions(stripped, query);
                if (countFull < 0 || countStripped < 0)
                {
                    return EffectiveVerdict.Unknown;
                }

                if (countFull > countStripped)
                {
                    effectiveFieldSetCache.TryAdd(cacheKey, true);
                    return EffectiveVerdict.Effective;
                }
                return EffectiveVerdict.Ineffective;
            }
            catch (Exception ex)
            {
                LogSystem.Warn("MOS.API.GetFilterGuard: khong do duoc dong gop cua dieu kien loc cho "
                    + filter.GetType().Name + " => cho qua.", ex);
                return EffectiveVerdict.Unknown;
            }
        }

        /// <summary>
        /// Nhân bản filter. <paramref name="reset"/> là danh sách property cần trả về giá trị mặc định
        /// (dùng để dựng bản "đã xoá hết điều kiện lọc" làm mốc so sánh).
        /// Danh sách được nhân bản riêng để <c>Query()</c> của bản sao không chạm vào dữ liệu của bản gốc.
        /// </summary>
        private static object ShallowCopy(object source, Type type, List<PropertyInfo> reset)
        {
            try
            {
                object target = Activator.CreateInstance(type);
                HashSet<string> resetNames = null;
                if (reset != null)
                {
                    resetNames = new HashSet<string>(StringComparer.Ordinal);
                    foreach (PropertyInfo property in reset)
                    {
                        resetNames.Add(property.Name);
                    }
                }

                PropertyInfo[] properties = readablePropertyCache.GetOrAdd(type,
                    t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                          .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                          .ToArray());

                foreach (PropertyInfo property in properties)
                {
                    if (!property.CanWrite)
                    {
                        continue;
                    }
                    if (resetNames != null && resetNames.Contains(property.Name))
                    {
                        continue;   //để nguyên giá trị mặc định của thể hiện mới
                    }

                    object value = property.GetValue(source, null);
                    IList list = value as IList;
                    if (list != null && !property.PropertyType.IsArray)
                    {
                        IList copy = Activator.CreateInstance(property.PropertyType) as IList;
                        if (copy != null)
                        {
                            foreach (object item in list)
                            {
                                copy.Add(item);
                            }
                            value = copy;
                        }
                    }
                    property.SetValue(target, value, null);
                }
                return target;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Số điều kiện THẬT mà Query() sinh ra. Trả về -1 nếu không đo được.
        ///
        /// Không đếm biểu thức sentinel (<c>ID == NEGATIVE_ID</c>) mà chính Query() tự thêm khi chưa có
        /// điều kiện nào selective (xem ExpressionPropertySuffixChecker). Nếu đếm cả nó thì nó triệt tiêu
        /// với điều kiện thật vừa thêm vào và phép so sánh A/B luôn ra bằng nhau.
        /// </summary>
        private static int CountConditions(object filterClone, MethodInfo query)
        {
            try
            {
                object stagingObject = query.Invoke(filterClone, null);
                if (stagingObject == null)
                {
                    return -1;
                }

                int count = 0;
                FieldInfo[] fields = expressionFieldCache.GetOrAdd(stagingObject.GetType(),
                    t => t.GetFields(BindingFlags.Public | BindingFlags.Instance)
                          .Where(f => typeof(IEnumerable).IsAssignableFrom(f.FieldType)
                                      && f.FieldType != typeof(string))
                          .ToArray());

                foreach (FieldInfo field in fields)
                {
                    IEnumerable list = field.GetValue(stagingObject) as IEnumerable;
                    if (list == null)
                    {
                        continue;
                    }
                    foreach (object item in list)
                    {
                        LambdaExpression lambda = item as LambdaExpression;
                        if (lambda == null || IsSentinelExpression(lambda))
                        {
                            continue;
                        }
                        count++;
                    }
                }
                return count;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// Biểu thức có phải là điều kiện vô nghiệm <c>o.ID == -1</c> hay không.
        ///
        /// Kiểm theo CẤU TRÚC cây biểu thức, không dùng <c>lambda.ToString()</c>: ToString dựng chuỗi
        /// đệ quy cho cả cây, và một số StagingObject có tới 18 danh sách biểu thức (HisSereServSO),
        /// đo được là nó chiếm gần hết chi phí của bước kiểm này.
        /// </summary>
        private static bool IsSentinelExpression(LambdaExpression lambda)
        {
            BinaryExpression binary = lambda.Body as BinaryExpression;
            if (binary == null || binary.NodeType != ExpressionType.Equal)
            {
                return false;
            }

            MemberExpression left = binary.Left as MemberExpression;
            if (left == null || !string.Equals(left.Member.Name, "ID", StringComparison.Ordinal))
            {
                return false;
            }

            //Ve phai: hoac hang so -1, hoac field NEGATIVE_ID (FilterBase va
            //ExpressionPropertySuffixChecker deu dat ten nay)
            ConstantExpression constant = binary.Right as ConstantExpression;
            if (constant != null)
            {
                return constant.Value is long && (long)constant.Value == SentinelId
                    || constant.Value is int && (int)constant.Value == -1;
            }

            MemberExpression right = binary.Right as MemberExpression;
            return right != null && string.Equals(right.Member.Name, "NEGATIVE_ID", StringComparison.Ordinal);
        }

        private static HashSet<string> ToSet(List<string> values)
        {
            if (values == null || values.Count == 0)
            {
                return null;
            }
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    set.Add(value.Trim());
                }
            }
            return set.Count > 0 ? set : null;
        }

        /// <summary>
        /// Client có thực sự gán giá trị cho trường này hay không.
        /// Kiểu nullable không gán thì boxing ra null. Kiểu giá trị không nullable (bool, long, short)
        /// thì không phân biệt được "không gửi" với "gửi giá trị mặc định", nên coi giá trị mặc định
        /// (false, 0) là KHÔNG gán - đúng với thực tế các cờ như IS_ACTIVE, HAS_EXECUTE.
        /// </summary>
        private static bool IsAssigned(object value)
        {
            if (value == null)
            {
                return false;
            }

            string text = value as string;
            if (text != null)
            {
                return !string.IsNullOrWhiteSpace(text);
            }

            ICollection collection = value as ICollection;
            if (collection != null)
            {
                return collection.Count > 0;
            }

            IEnumerable enumerable = value as IEnumerable;
            if (enumerable != null)
            {
                return enumerable.GetEnumerator().MoveNext();
            }

            Type type = value.GetType();
            if (type.IsValueType)
            {
                return !value.Equals(Activator.CreateInstance(type));
            }

            return true;
        }

        /// <summary>
        /// Ép filter về vô nghiệm bằng hai trường sẵn có của <see cref="FilterBase"/>.
        /// Đặt cả ID và IDs để tăng khả năng ít nhất một trong hai được Query() của filter đó xử lý.
        /// </summary>
        private static bool ApplySentinel(object filter)
        {
            bool applied = false;
            Type type = filter.GetType();

            PropertyInfo ids = type.GetProperty("IDs", BindingFlags.Public | BindingFlags.Instance);
            if (ids != null && ids.CanWrite && ids.PropertyType == typeof(List<long>))
            {
                ids.SetValue(filter, new List<long> { SentinelId }, null);
                applied = true;
            }

            PropertyInfo id = type.GetProperty("ID", BindingFlags.Public | BindingFlags.Instance);
            if (id != null && id.CanWrite && id.PropertyType == typeof(long?))
            {
                id.SetValue(filter, (long?)SentinelId, null);
                applied = true;
            }

            return applied;
        }

        private static void WriteLog(string controller, string action, GuardMode mode, GuardResult result)
        {
            try
            {
                string loginName = string.Empty;
                try
                {
                    loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                }
                catch
                {
                }

                //Ghi cùng file Logs\LogTime.txt với api chậm: cùng một mục đích theo dõi hiệu năng.
                //Grep bằng "NOFILTER" để lọc riêng nhóm này.
                //cause=EMPTY      : khong gui truong nao duoc tinh la dieu kien loc
                //cause=INEFFECTIVE: co gui, nhung Query() cua api nay khong doc den => van quet toan bang.
                //                   Ca nay client tuong la minh da loc roi nen kho thay nhat, va truong
                //                   sent= chinh la danh sach truong can bo di / thay bang truong khac.
                LogTime.Warn(string.Format(CultureInfo.InvariantCulture,
                    "NOFILTER mode={0} blocked={1} cause={2} controller={3} action={4} user={5} sent={6}",
                    mode,
                    result.Blocked ? 1 : 0,
                    result.IneffectiveFields ? "INEFFECTIVE" : "EMPTY",
                    controller,
                    action,
                    loginName,
                    string.IsNullOrEmpty(result.SentFields) ? "-" : result.SentFields));
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }
    }
}
