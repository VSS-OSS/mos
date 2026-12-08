using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMachine
{
    class HisMachineGetSql : BusinessBase
    {
        //API GetCounter bi client goi lien tuc (~23 lan/phut), cache ngan han de giam tai DB
        private const int COUNTER_CACHE_SECONDS = 30;
        private static readonly ConcurrentDictionary<string, CounterCacheItem> CounterCache = new ConcurrentDictionary<string, CounterCacheItem>();

        private class CounterCacheItem
        {
            public DateTime ExpireTime;
            public List<HisMachineCounterSDO> Data;
        }

        private static void PutCache(string key, List<HisMachineCounterSDO> data)
        {
            DateTime now = DateTime.Now;
            //Don cac key het han (ngay cu, phong khong con goi) de dictionary khong phinh
            foreach (var item in CounterCache.Where(o => o.Value.ExpireTime <= now).ToList())
            {
                CounterCacheItem removed;
                CounterCache.TryRemove(item.Key, out removed);
            }
            CounterCache[key] = new CounterCacheItem { ExpireTime = now.AddSeconds(COUNTER_CACHE_SECONDS), Data = data };
        }

        internal HisMachineGetSql()
            : base()
        {

        }

        internal HisMachineGetSql(CommonParam param)
            : base(param)
        {

        }

        internal List<HisMachineCounterSDO> GetCounter(HisMachineCounterFilter filter)
        {
            List<HisMachineCounterSDO> result = null;
            try
            {
                long intructionData = Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");

                if (filter.INTRUCTION_DATE.HasValue)
                {
                    intructionData = filter.INTRUCTION_DATE.Value;
                }
                List<long> ids = null;

                if (filter.ROOM_ID.HasValue)
                {
                    ids = HisMachineCFG.DATA.Where(o => !String.IsNullOrEmpty(o.ROOM_IDS) && String.Format(",{0},", o.ROOM_IDS).Contains(String.Format(",{0},", filter.ROOM_ID.Value))).Select(s => s.ID).ToList();
                }
                string isBHYTquery = "";
                if (filter.IS_BHYT.HasValue)
                {
                    if (filter.IS_BHYT.Value == true)
                    {
                        isBHYTquery = String.Format("AND SS.PATIENT_TYPE_ID = {0} ", HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT);
                    }
                    else
                    {
                        isBHYTquery = String.Format("AND SS.PATIENT_TYPE_ID <> {0} ", HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT);
                    }
                }

                string cacheKey = String.Format("{0}|{1}|{2}", intructionData, filter.ROOM_ID, filter.IS_BHYT);
                CounterCacheItem cached;
                if (CounterCache.TryGetValue(cacheKey, out cached) && cached.ExpireTime > DateTime.Now)
                {
                    return cached.Data;
                }

                StringBuilder sb = new StringBuilder();
                //Loc HIS_SERE_SERV theo ngay 1 lan (truoc day 2 CTE cung quet SS), roi tra EXT/TEIN theo SERE_SERV_ID
                sb.Append("WITH SS_DAY AS ( ");
                sb.Append("SELECT /*+ MATERIALIZE INDEX(SS (TDL_INTRUCTION_DATE)) */ SS.ID ");
                sb.Append("FROM HIS_SERE_SERV SS ");
                sb.Append("WHERE SS.TDL_INTRUCTION_DATE = :param1 ");
                sb.Append("AND (SS.IS_DELETE IS NULL OR SS.IS_DELETE <> 1) ");
                sb.Append("AND (SS.IS_NO_EXECUTE IS NULL OR SS.IS_NO_EXECUTE <> 1) ");
                sb.Append("AND SS.SERVICE_REQ_ID IS NOT NULL ");
                sb.Append(isBHYTquery);
                sb.Append("), ");
                //TOTAL_PROCESSED_SERVICE
                sb.Append("ProcessedService AS ( ");
                sb.Append("SELECT /*+ LEADING(D SSEX) USE_NL(SSEX) INDEX(SSEX (SERE_SERV_ID)) */ SSEX.MACHINE_ID, COUNT(*) AS TOTAL_PROCESSED_SERVICE ");
                sb.Append("FROM SS_DAY D ");
                sb.Append("JOIN HIS_SERE_SERV_EXT SSEX ON SSEX.SERE_SERV_ID = D.ID ");
                sb.Append("WHERE SSEX.MACHINE_ID IS NOT NULL ");
                sb.Append("GROUP BY SSEX.MACHINE_ID), ");
                //TOTAL_PROCESSED_SERVICE_TEIN
                sb.Append("ProcessedServiceTein AS ( ");
                sb.Append("SELECT /*+ LEADING(D SSTE) USE_NL(SSTE) INDEX(SSTE (SERE_SERV_ID)) */ SSTE.MACHINE_ID, COUNT(DISTINCT SSTE.SERE_SERV_ID) AS TOTAL_PROCESSED_SERVICE_TEIN ");
                sb.Append("FROM SS_DAY D ");
                sb.Append("JOIN HIS_SERE_SERV_TEIN SSTE ON SSTE.SERE_SERV_ID = D.ID ");
                sb.Append("WHERE SSTE.MACHINE_ID IS NOT NULL ");
                sb.Append("GROUP BY SSTE.MACHINE_ID) ");
                sb.Append("SELECT M.*, ");
                sb.Append("COALESCE(PS.TOTAL_PROCESSED_SERVICE, 0) AS TOTAL_PROCESSED_SERVICE, ");
                sb.Append("COALESCE(PT.TOTAL_PROCESSED_SERVICE_TEIN, 0) AS TOTAL_PROCESSED_SERVICE_TEIN ");
                sb.Append("FROM HIS_MACHINE M ");
                sb.Append("LEFT JOIN ProcessedService PS ON PS.MACHINE_ID = M.ID ");
                sb.Append("LEFT JOIN ProcessedServiceTein PT ON PT.MACHINE_ID = M.ID ");

                //DAO bind theo vi tri: :param1 (TDL_INTRUCTION_DATE) dung truoc IN-list
                Dictionary<string, object> ps = new Dictionary<string, object>();
                SqlBind.AddP(ps, intructionData);
                if (ids != null)
                {
                    ids.Add(-1);
                    sb.Append("WHERE " + SqlBind.AddIn(ps, "M.ID", ids) + " ");
                }
                result = DAOWorker.SqlDAO.GetSql<HisMachineCounterSDO>(sb.ToString(), ps);

                if (result != null)
                {
                    PutCache(cacheKey, result);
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
