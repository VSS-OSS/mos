using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMaterialTypeMap;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisMaterialType
{
    class HisMaterialTypeUpdateMap : BusinessBase
    {
        private HisMaterialTypeMapCreate hisMaterialTypeMapCreate;

        internal HisMaterialTypeUpdateMap()
            : base()
        {
            this.hisMaterialTypeMapCreate = new HisMaterialTypeMapCreate(param);
        }

        internal HisMaterialTypeUpdateMap(CommonParam param)
            : base(param)
        {
            this.hisMaterialTypeMapCreate = new HisMaterialTypeMapCreate(param);
        }

        internal bool Run(HisMaterialTypeUpdateMapSDO data, ref HIS_MATERIAL_TYPE resultData)
        {
            bool result = false;
            try
            {
                HIS_MATERIAL_TYPE raw = null;
                long? currentMaterialTypeMapId = null;
                List<HIS_MATERIAL_TYPE> news = new List<HIS_MATERIAL_TYPE>();
                bool flag = true;
                HisMaterialTypeCheck hisMaterialTypeCheck = new HisMaterialTypeCheck(base.param);
                if (flag && hisMaterialTypeCheck.VerifyRequireField(data) && hisMaterialTypeCheck.VerifyId(data.MaterialTypeId, ref raw) && hisMaterialTypeCheck.VerifyIds(data.MapMaterialTypeIds, news))
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    List<HIS_MATERIAL_TYPE> list2 = null;
                    List<long> list3 = null;
                    if (raw.MATERIAL_TYPE_MAP_ID.HasValue)
                    {
                        currentMaterialTypeMapId = raw.MATERIAL_TYPE_MAP_ID.Value;
                        list2 = new HisMaterialTypeGet().GetByMaterialTypeMapId(raw.MATERIAL_TYPE_MAP_ID.Value)?.Where((HIS_MATERIAL_TYPE o) => o.ID != raw.ID).ToList();
                    }
                    if (IsNotNullOrEmpty(news) && news.Any((HIS_MATERIAL_TYPE a) => a.MATERIAL_TYPE_MAP_ID.HasValue))
                    {
                        list3 = (from s in news
                            where s.MATERIAL_TYPE_MAP_ID.HasValue
                            select s.MATERIAL_TYPE_MAP_ID.Value).Distinct().ToList();
                        if (!currentMaterialTypeMapId.HasValue)
                        {
                            currentMaterialTypeMapId = list3.FirstOrDefault();
                        }
                        if (currentMaterialTypeMapId.HasValue)
                        {
                            list3.Remove(currentMaterialTypeMapId.Value);
                        }
                    }
                    if (!currentMaterialTypeMapId.HasValue && IsNotNullOrEmpty(news))
                    {
                        ProcessorMaterialTypeMap(raw, ref currentMaterialTypeMapId);
                    }
                    List<HIS_MATERIAL_TYPE> list4 = list2?.Where((HIS_MATERIAL_TYPE o) => news == null || !news.Any((HIS_MATERIAL_TYPE a) => a.ID == o.ID)).ToList();
                    List<HIS_MATERIAL_TYPE> list5 = new List<HIS_MATERIAL_TYPE>();
                    if (raw.MATERIAL_TYPE_MAP_ID != currentMaterialTypeMapId)
                    {
                        list5.Add(raw);
                        raw.MATERIAL_TYPE_MAP_ID = currentMaterialTypeMapId;
                    }
                    if (IsNotNullOrEmpty(news))
                    {
                        list5.AddRange(news);
                    }
                    if (IsNotNullOrEmpty(list4))
                    {
                        list.Add(DAOWorker.SqlDAO.AddInClause(list4.Select((HIS_MATERIAL_TYPE s) => s.ID).ToList(), "UPDATE HIS_MATERIAL_TYPE SET MATERIAL_TYPE_MAP_ID = NULL WHERE %IN_CLAUSE% ", "ID"));
                    }
                    if (IsNotNullOrEmpty(list5))
                    {
                        list.Add(DAOWorker.SqlDAO.AddInClause(list5.Select((HIS_MATERIAL_TYPE s) => s.ID).ToList(), "UPDATE HIS_MATERIAL_TYPE SET MATERIAL_TYPE_MAP_ID = :" + SqlBind.AddP(dictionary, currentMaterialTypeMapId.Value) + " WHERE %IN_CLAUSE% ", "ID"));
                    }
                    if (IsNotNullOrEmpty(list3))
                    {
                        list.Add(DAOWorker.SqlDAO.AddInClause(list3, "UPDATE HIS_MATERIAL_TYPE SET MATERIAL_TYPE_MAP_ID = :" + SqlBind.AddP(dictionary, currentMaterialTypeMapId.Value) + " WHERE %IN_CLAUSE% ", "MATERIAL_TYPE_MAP_ID"));
                    }
                    if (IsNotNullOrEmpty(list) && !DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        throw new Exception("Sql: " + list.ToString());
                    }
                    result = true;
                    resultData = raw;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                Rollback();
                result = false;
                base.param.HasException = true;
            }
            return result;
        }

        private void ProcessorMaterialTypeMap(HIS_MATERIAL_TYPE raw, ref long? currentMaterialTypeMapId)
        {
            HIS_MATERIAL_TYPE_MAP map = new HIS_MATERIAL_TYPE_MAP();
            map.MATERIAL_TYPE_MAP_CODE = raw.MATERIAL_TYPE_CODE;
            map.MATERIAL_TYPE_MAP_NAME = raw.MATERIAL_TYPE_NAME;

            if (!this.hisMaterialTypeMapCreate.Create(map))
            {
                throw new Exception("hisMaterialTypeMapCreate. Ket thuc nghiep vu");
            }
            currentMaterialTypeMapId = map.ID;
        }

        private void Rollback()
        {
            this.hisMaterialTypeMapCreate.RollbackData();
        }
    }
}
