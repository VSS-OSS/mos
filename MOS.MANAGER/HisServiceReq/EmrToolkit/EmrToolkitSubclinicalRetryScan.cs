using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit
{
    /// <summary>
    /// Tien trinh nen quet cac phieu can lam sang da hoan thanh de day ket qua len cong EMRToolkit
    /// (ca phieu chua gui lan phieu gui that bai o chu ky truoc).
    ///
    /// Chi quet phieu thuoc HO SO DA KET THUC va nam trong khoang ngay khai o cau hinh —
    /// dieu kien thoi gian la BAT BUOC de khong quet toan bo CSDL gay qua tai.
    /// </summary>
    public class EmrToolkitSubclinicalRetryScan : BusinessBase
    {
        /// <summary>Chong chay chong tien trinh</summary>
        private static bool IS_SENDING = false;

        /// <summary>So phieu xu ly toi da moi lan quet, tranh don qua nhieu lenh goi len cong trong 1 chu ky</summary>
        private const int MAX_SERVICE_REQ_PER_RUN = 300;

        public static void Run()
        {
            try
            {
                if (IS_SENDING)
                {
                    LogSystem.Warn("Tien trinh tu dong SyncEmrToolkitSubclinical dang chay, khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_SENDING = true;
                new EmrToolkitSubclinicalRetryScan().Process();
                IS_SENDING = false;
            }
            catch (Exception ex)
            {
                IS_SENDING = false;
                LogSystem.Error(ex);
            }
        }

        private void Process()
        {
            try
            {
                //Cau hinh doc theo chi nhanh; tien trinh nen chay chung nen lay cau hinh chung (branchId = 0)
                EmrToolkitConnectionADO connection = HisEmrToolkitCFG.Connection(0);
                if (connection == null)
                {
                    //Chua khai bao ket noi = chua bat lien thong -> khong lam gi, khong coi la loi
                    return;
                }

                List<long> serviceReqTypeIds = connection.SyncServiceReqTypeIds();
                if (serviceReqTypeIds.Count == 0)
                {
                    //Chua bat loai can lam sang nao
                    return;
                }

                if (!EmrToolkitColumnUtil.HasServiceReqColumn())
                {
                    //Chua chay DDL -> da canh bao trong HasServiceReqColumn, khong quet nua
                    return;
                }

                List<HIS_SERVICE_REQ> serviceReqs = this.GetServiceReqs(connection, serviceReqTypeIds);
                int count = serviceReqs != null ? serviceReqs.Count : 0;

                //Ghi lai dieu kien quet de doi soat khi phieu khong duoc day: sai khoang ngay hay sai loai
                LogSystem.Info(string.Format(
                    "EMRTOOLKIT: [QUET] {0} phieu can day. Loai can lam sang: {1}; So ngay quet: {2}; Cong: {3}",
                    count,
                    string.Join(",", connection.SyncTypes != null ? connection.SyncTypes.Select(o => o.ToString()).ToArray() : new string[0]),
                    connection.ScanDayNumber,
                    connection.BaseUrl));

                if (count == 0)
                {
                    return;
                }

                if (count >= MAX_SERVICE_REQ_PER_RUN)
                {
                    LogSystem.Warn(string.Format("SyncEmrToolkitSubclinicalJob: so phieu vuot nguong {0}, phan con lai se duoc xu ly o chu ky sau", MAX_SERVICE_REQ_PER_RUN));
                }

                EmrToolkitSubclinicalSyncProcessor processor = new EmrToolkitSubclinicalSyncProcessor();
                foreach (HIS_SERVICE_REQ serviceReq in serviceReqs)
                {
                    try
                    {
                        processor.Sync(serviceReq, connection);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("SyncEmrToolkitSubclinicalJob: day phieu that bai. ServiceReqId: " + serviceReq.ID, ex);
                    }
                }

                LogSystem.Info(string.Format("EMRTOOLKIT: [QUET] ket thuc luot quet, da xu ly {0} phieu", count));
            }
            catch (Exception ex)
            {
                //ORA-00904 khi CSDL chua bo sung cot EMR_TOOLKIT_* -> chi ghi nhat ky, khong nem ra
                LogSystem.Error("SyncEmrToolkitSubclinicalJob: quet phieu that bai. Kiem tra CSDL da bo sung cac cot EMR_TOOLKIT_* chua.", ex);
            }
        }

        /// <summary>
        /// Phieu du dieu kien day:
        ///   - dung loai can lam sang duoc bat o cau hinh
        ///   - da hoan thanh (co ket qua chinh thuc)
        ///   - thuoc ho so DA KET THUC, ra vien trong khoang ngay quet
        ///   - chua gui (NULL/0) hoac gui that bai (2)
        /// </summary>
        private List<HIS_SERVICE_REQ> GetServiceReqs(EmrToolkitConnectionADO connection, List<long> serviceReqTypeIds)
        {
            try
            {
                long outTimeFrom = Convert.ToInt64(DateTime.Now.AddDays(-connection.ScanDayNumber).ToString("yyyyMMdd") + "000000");
                long outTimeTo = Inventec.Common.DateTime.Get.Now().Value;

                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                List<string> typeBinds = new List<string>();
                foreach (long typeId in serviceReqTypeIds)
                {
                    typeBinds.Add(":" + SqlBind.AddP(sqlParams, typeId));
                }

                //MAX_SERVICE_REQ_PER_RUN va danh sach loai la hang cua ma nguon, khong phai du lieu dau vao
                string sql = string.Format(@"SELECT REQ.* FROM HIS_SERVICE_REQ REQ
                               JOIN HIS_TREATMENT TREA ON TREA.ID = REQ.TREATMENT_ID
                              WHERE REQ.SERVICE_REQ_TYPE_ID IN ({1})
                                AND REQ.SERVICE_REQ_STT_ID = :{2}
                                AND (REQ.IS_DELETE IS NULL OR REQ.IS_DELETE <> 1)
                                AND NVL(REQ.EMR_TOOLKIT_RESULT, 0) IN (0, 2)
                                AND TREA.OUT_TIME IS NOT NULL
                                AND TREA.OUT_TIME >= :{3}
                                AND TREA.OUT_TIME <= :{4}
                                AND (TREA.IS_DELETE IS NULL OR TREA.IS_DELETE <> 1)
                              ORDER BY REQ.ID FETCH FIRST {0} ROWS ONLY",
                    MAX_SERVICE_REQ_PER_RUN,
                    string.Join(",", typeBinds),
                    SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT),
                    SqlBind.AddP(sqlParams, outTimeFrom),
                    SqlBind.AddP(sqlParams, outTimeTo));

                return DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sql, sqlParams);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return new List<HIS_SERVICE_REQ>();
            }
        }
    }
}
