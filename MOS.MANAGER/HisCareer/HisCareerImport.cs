using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareer
{
    class HisCareerImport : BusinessBase
    {
        internal HisCareerImport()
            : base()
        {

        }

        internal HisCareerImport(CommonParam paramImport)
            : base(paramImport)
        {

        }

        /// <summary>
        /// Import danh muc nghe nghiep theo QD 34/2020/QD-TTg (upsert theo CAREER_CODE):
        /// ma da ton tai → ghi de CAREER_NAME + 6 cot cap, khong bao loi trung; ma chua co → tao moi.
        /// </summary>
        internal bool ImportList(List<HIS_CAREER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCareerCheck checker = new HisCareerCheck(param);
                if (valid)
                {
                    foreach (var data in listData)
                    {
                        valid = valid && checker.VerifyRequireField(data);
                    }
                }
                if (valid)
                {
                    // File import co the co dong trung ma → lay dong cuoi cung
                    Dictionary<string, HIS_CAREER> importByCode = new Dictionary<string, HIS_CAREER>();
                    foreach (var data in listData)
                    {
                        importByCode[data.CAREER_CODE.Trim()] = data;
                    }

                    List<HIS_CAREER> dbCareers = new HisCareerGet(param).Get(new HisCareerFilterQuery());
                    if (dbCareers == null) dbCareers = new List<HIS_CAREER>();
                    Dictionary<string, HIS_CAREER> dbByCode = new Dictionary<string, HIS_CAREER>();
                    foreach (var data in dbCareers)
                    {
                        if (data != null && !String.IsNullOrEmpty(data.CAREER_CODE))
                        {
                            dbByCode[data.CAREER_CODE.Trim()] = data;
                        }
                    }

                    List<HIS_CAREER> createList = new List<HIS_CAREER>();
                    List<HIS_CAREER> updateList = new List<HIS_CAREER>();
                    foreach (var item in importByCode.Values)
                    {
                        HIS_CAREER existing = null;
                        if (dbByCode.TryGetValue(item.CAREER_CODE.Trim(), out existing))
                        {
                            existing.CAREER_NAME = item.CAREER_NAME;
                            existing.LEVEL2_NAME = item.LEVEL2_NAME;
                            existing.LEVEL3_NAME = item.LEVEL3_NAME;
                            existing.LEVEL4_NAME = item.LEVEL4_NAME;
                            updateList.Add(existing);
                        }
                        else
                        {
                            createList.Add(item);
                        }
                    }

                    List<HIS_CAREER> processList = new List<HIS_CAREER>();
                    processList.AddRange(createList);
                    processList.AddRange(updateList);
                    HisCareerFill.FillLevelInfo(processList, () => dbCareers);

                    result = true;
                    if (result && createList.Count > 0)
                    {
                        result = DAOWorker.HisCareerDAO.CreateList(createList);
                    }
                    if (result && updateList.Count > 0)
                    {
                        result = DAOWorker.HisCareerDAO.UpdateList(updateList);
                    }
                    if (result)
                    {
                        MOS.MANAGER.Config.HisCareerCFG.Reset();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }
    }
}
