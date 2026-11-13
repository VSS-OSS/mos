using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace MOS.MANAGER.HisSereServTein
{
    class MaterialNormationData
    {
        public long ID { get; set; }
        public long? MACHINE_ID { get; set; }
        public long SERVICE_ID { get; set; }
        public long? MATERIAL_TYPE_ID { get; set; }
        public decimal? EXPEND_AMOUNT { get; set; }
        /// <summary>
        /// Co phai y lenh chua hoan thanh (1 = chua hoan thanh)
        /// </summary>
        public long? IS_UNFINISHED { get; set; }
        /// <summary>
        /// Co phai y lenh da gan phieu xuat truoc do (1 = da xuat)
        /// </summary>
        public long? IS_EXPORTED { get; set; }
    }

    partial class HisSereServTeinGet : GetBase
    {
        internal TestMaterialByNormationCollectionSDO GetMaterialAmountByNormation(HisSereServTeinAmountByNormationFilter filter)
        {
            try
            {
                TestMaterialByNormationCollectionSDO result = null;
                //Bo sung 2 co IS_UNFINISHED / IS_EXPORTED de FE biet dong nao duoc lay them.
                //LUU Y: EXP_MEST_ID nam o cap HIS_SERE_SERV_TEIN (moi chi so xet nghiem 1 dong) nen
                //KHONG duoc dua truc tiep vao SELECT DISTINCT - se lam tach dong va cong don trung
                //EXPEND_AMOUNT. Vi vay gom bang GROUP BY + MAX ve dung cap (sere_serv, hoa chat),
                //giu so dong ra y het ban cu.
                string query = "SELECT SS_ID ID, MACHINE_ID, SERVICE_ID, MATERIAL_TYPE_ID, EXPEND_AMOUNT"
                                + ", MAX(IS_UNFINISHED) IS_UNFINISHED, MAX(IS_EXPORTED) IS_EXPORTED"
                                + " FROM ("
                                + " SELECT DISTINCT SS.ID SS_ID, SST.MACHINE_ID, SS.SERVICE_ID, MSM.MATERIAL_TYPE_ID, MSM.EXPEND_AMOUNT"
                                + ", CASE WHEN SRQ.SERVICE_REQ_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                                + " THEN 0 ELSE 1 END IS_UNFINISHED"
                                + ", CASE WHEN SST.EXP_MEST_ID IS NULL THEN 0 ELSE 1 END IS_EXPORTED"
                                + " FROM HIS_SERE_SERV_TEIN SST "
                                + " JOIN HIS_SERE_SERV SS ON SS.ID = SST.SERE_SERV_ID "
                                + " JOIN HIS_SERVICE_REQ SRQ ON SRQ.ID = SST.TDL_SERVICE_REQ_ID "
                                + " JOIN HIS_MACHINE_SERV_MATY MSM ON MSM.SERVICE_ID = SS.SERVICE_ID AND MSM.MACHINE_ID = SST.MACHINE_ID "
                                + " WHERE SRQ.IS_DELETE = 0 AND SS.IS_DELETE = 0 AND SS.IS_NO_EXECUTE IS NULL "
                                + " AND SRQ.SERVICE_REQ_TYPE_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN
                                + " AND MSM.MATERIAL_TYPE_ID IS NOT NULL "
                                + " AND MSM.EXPEND_AMOUNT IS NOT NULL ";

                //Mac dinh giu nguyen hanh vi cu: chi lay y lenh da Hoan thanh
                if (filter.IS_INCLUDE_UNFINISHED != true)
                {
                    query += " AND SRQ.SERVICE_REQ_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT;
                }

                //Mac dinh giu nguyen hanh vi cu: chi lay y lenh chua gan phieu xuat
                if (filter.IS_INCLUDE_EXPORTED != true)
                {
                    query += " AND SST.EXP_MEST_ID IS NULL ";
                }

                if (filter.FINISH_TIME_FROM.HasValue)
                {
                    query += string.Format(" AND SRQ.FINISH_TIME >= {0}", filter.FINISH_TIME_FROM.Value);
                }
                if (filter.FINISH_TIME_TO.HasValue)
                {
                    query += string.Format(" AND SRQ.FINISH_TIME <= {0}", filter.FINISH_TIME_TO.Value);
                }
                if (filter.EXECUTE_ROOM_ID.HasValue)
                {
                    query += string.Format(" AND SRQ.EXECUTE_ROOM_ID = {0}", filter.EXECUTE_ROOM_ID.Value);
                }

                //Dong subquery va gom ve cap (sere_serv, hoa chat) - xem ghi chu o phan SELECT
                query += " ) GROUP BY SS_ID, MACHINE_ID, SERVICE_ID, MATERIAL_TYPE_ID, EXPEND_AMOUNT ";

                List<MaterialNormationData> tmp = DAOWorker.SqlDAO.GetSql<MaterialNormationData>(query);

                if (tmp != null && tmp.Count > 0)
                {
                    result = new TestMaterialByNormationCollectionSDO();
                    result.SereServIds = tmp.Select(o => o.ID).Distinct().ToList();
                    result.TestMaterialByNormations = tmp.GroupBy(o => o.MATERIAL_TYPE_ID).ToList()
                        .Select(g => new TestMaterialByNormationSDO {
                            MATERIAL_TYPE_ID = g.Key,
                            NORMATION_AMOUNT = g.Sum(t => t.EXPEND_AMOUNT.Value),
                            //So y lenh chua hoan thanh: chi > 0 khi filter.IS_INCLUDE_UNFINISHED = true
                            UNFINISHED_COUNT = g.Where(t => t.IS_UNFINISHED == 1).Select(t => t.ID).Distinct().Count(),
                            //So y lenh da gan phieu xuat: chi > 0 khi filter.IS_INCLUDE_EXPORTED = true
                            EXPORTED_COUNT = g.Where(t => t.IS_EXPORTED == 1).Select(t => t.ID).Distinct().Count()
                        }).ToList();
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

    }
}
