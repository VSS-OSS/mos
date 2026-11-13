using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisCareer
{
    /// <summary>
    /// Tu suy ma/ten nghe nghiep cap 2/3/4 theo QD 34/2020/QD-TTg tu ma nghe cap 5.
    /// Ma khac 5 ky tu (bo ma cu) → 6 cot cap de trong, khong chan.
    /// </summary>
    internal static class HisCareerFill
    {
        internal const int CAREER_CODE__STANDARD_LENGTH = 5;

        internal static void FillLevelInfo(List<HIS_CAREER> listData, Func<List<HIS_CAREER>> dbCareerProvider)
        {
            if (listData == null || listData.Count == 0) return;
            List<HIS_CAREER> source = null;
            Func<List<HIS_CAREER>> lookupProvider = () =>
            {
                if (source == null)
                {
                    source = new List<HIS_CAREER>();
                    if (dbCareerProvider != null)
                    {
                        List<HIS_CAREER> dbCareers = dbCareerProvider();
                        if (dbCareers != null) source.AddRange(dbCareers);
                    }
                    source.AddRange(listData);
                }
                return source;
            };
            foreach (HIS_CAREER data in listData)
            {
                FillLevelInfo(data, lookupProvider);
            }
        }

        internal static void FillLevelInfo(HIS_CAREER data, Func<List<HIS_CAREER>> lookupProvider)
        {
            if (data == null) return;
            string careerCode = data.CAREER_CODE == null ? null : data.CAREER_CODE.Trim();
            if (String.IsNullOrEmpty(careerCode) || careerCode.Length != CAREER_CODE__STANDARD_LENGTH)
            {
                data.LEVEL2_CODE = null;
                data.LEVEL2_NAME = null;
                data.LEVEL3_CODE = null;
                data.LEVEL3_NAME = null;
                data.LEVEL4_CODE = null;
                data.LEVEL4_NAME = null;
                return;
            }

            data.LEVEL2_CODE = careerCode.Substring(0, 2);
            data.LEVEL3_CODE = careerCode.Substring(0, 3);
            data.LEVEL4_CODE = careerCode.Substring(0, 4);

            if (!String.IsNullOrEmpty(data.LEVEL2_NAME)
                && !String.IsNullOrEmpty(data.LEVEL3_NAME)
                && !String.IsNullOrEmpty(data.LEVEL4_NAME))
            {
                return;
            }

            List<HIS_CAREER> lookupSource = lookupProvider != null ? lookupProvider() : null;
            if (String.IsNullOrEmpty(data.LEVEL2_NAME))
            {
                data.LEVEL2_NAME = GetLevelName(lookupSource, data, o => o.LEVEL2_CODE, o => o.LEVEL2_NAME, data.LEVEL2_CODE, careerCode);
            }
            if (String.IsNullOrEmpty(data.LEVEL3_NAME))
            {
                data.LEVEL3_NAME = GetLevelName(lookupSource, data, o => o.LEVEL3_CODE, o => o.LEVEL3_NAME, data.LEVEL3_CODE, careerCode);
            }
            if (String.IsNullOrEmpty(data.LEVEL4_NAME))
            {
                data.LEVEL4_NAME = GetLevelName(lookupSource, data, o => o.LEVEL4_CODE, o => o.LEVEL4_NAME, data.LEVEL4_CODE, careerCode);
            }
        }

        private static string GetLevelName(List<HIS_CAREER> lookupSource, HIS_CAREER data, Func<HIS_CAREER, string> codeOf, Func<HIS_CAREER, string> nameOf, string levelCode, string careerCode)
        {
            string result = null;
            if (lookupSource != null)
            {
                HIS_CAREER match = lookupSource.FirstOrDefault(o => o != null
                    && !object.ReferenceEquals(o, data)
                    && codeOf(o) == levelCode
                    && !String.IsNullOrEmpty(nameOf(o)));
                if (match != null)
                {
                    result = nameOf(match);
                }
            }
            if (String.IsNullOrEmpty(result))
            {
                LogSystem.Warn("HisCareerFill: Khong tim thay ten nhom cap cha trong danh muc, de trong ten cap"
                    + LogUtil.TraceData("careerCode", careerCode)
                    + LogUtil.TraceData("levelCode", levelCode));
            }
            return result;
        }
    }
}
