using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;



namespace MOS.MANAGER.HisServiceReq
{
    /// <summary>
    /// Thong tin dau vao de tao 1 ban tin canh bao Dieu phoi CLS (WARNING = 3).
    /// </summary>
    internal class ClsAlertCandidate
    {
        public long RequestRoomId { get; set; }
        public string TreatmentCode { get; set; }
        public string ServiceReqCode { get; set; }
        public string PatientName { get; set; }
        public string ServiceNames { get; set; }
    }

    /// <summary>
    /// Dong tao ban tin HIS_ALERT cho chuc nang Dieu phoi CLS.
    /// Tao dang model entity (BridgeDAO tu sinh ID + audit) va tao theo LO (CreateList) de nhanh.
    /// Chong trung theo TITLE bang 1 truy van duy nhat.
    /// Dung chung cho: luong tai danh sach CLS va luong tra ket qua xet nghiem.
    /// </summary>
    class HisServiceReqClsAlertProcessor : BusinessBase
    {
        internal HisServiceReqClsAlertProcessor()
            : base()
        {
        }

        internal HisServiceReqClsAlertProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// Tao ban tin canh bao cho danh sach y lenh vuot nguong (moi ung vien = 1 y lenh).
        /// Audit (ID, CREATE_TIME, CREATOR, GROUP_CODE...) do BridgeDAO tu set tu token.
        /// </summary>
        internal void CreateAlerts(List<ClsAlertCandidate> candidates)
        {
            try
            {
                if (!IsNotNullOrEmpty(candidates))
                {
                    return;
                }

                //Chong trung trong cung lo + lay danh sach TITLE de kiem tra da ton tai
                Dictionary<string, ClsAlertCandidate> byTitle = new Dictionary<string, ClsAlertCandidate>();
                foreach (ClsAlertCandidate c in candidates)
                {
                    string title = BuildTitle(c);
                    if (!byTitle.ContainsKey(title))
                    {
                        byTitle[title] = c;
                    }
                }

                //Kiem tra cac TITLE da ton tai (1 truy van)
                HashSet<string> existedTitles = this.GetExistingTitles(byTitle.Keys.ToList());

                List<HIS_ALERT> alerts = new List<HIS_ALERT>();
                foreach (KeyValuePair<string, ClsAlertCandidate> kv in byTitle)
                {
                    if (existedTitles.Contains(kv.Key))
                    {
                        continue;
                    }
                    ClsAlertCandidate c = kv.Value;

                    //Xac dinh khoa nhan: tu REQUEST_ROOM_ID truy ra DEPARTMENT_ID cua phong
                    V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == c.RequestRoomId);
                    if (room == null)
                    {
                        LogSystem.Warn("Dieu phoi CLS: khong xac dinh duoc phong xu ly REQUEST_ROOM_ID = " + c.RequestRoomId);
                        continue;
                    }

                    HIS_ALERT alert = new HIS_ALERT();
                    alert.ROOM_ID = c.RequestRoomId;
                    alert.DEPARTMENT_ID = room.DEPARTMENT_ID;
                    alert.TITLE = kv.Key;
                    alert.CONTENT = BuildContent(c);
                    alert.RECEIVE_DEPARTMENT_IDS = room.DEPARTMENT_ID.ToString();
                    alert.RECEIVER_LOGINNAME = null;
                    alert.RECEIVER_USERNAME = null;
                    alert.RECEIVE_TIME = null;
                    alerts.Add(alert);
                }

                //Tao theo lo (1 lan)
                if (IsNotNullOrEmpty(alerts) && !DAOWorker.HisAlertDAO.CreateList(alerts))
                {
                    LogSystem.Warn("Dieu phoi CLS: tao HIS_ALERT (CreateList) that bai." + LogUtil.TraceData("soLuong", alerts.Count));
                }
                foreach (var item in alerts)
                {
                    //Đẩy bản tin realtime tới các thuê bao (khoa xử lý)
                    MOS.PubSub.PubSubProcessor.SendMessage(item);
                }
                
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private HashSet<string> GetExistingTitles(List<string> titles)
        {
            HashSet<string> result = new HashSet<string>();
            try
            {
                if (!IsNotNullOrEmpty(titles))
                {
                    return result;
                }

                //Chia lo 1000 phan tu cho menh de IN
                const int MAX_IN = 1000;
                for (int i = 0; i < titles.Count; i += MAX_IN)
                {
                    List<string> chunk = titles.Skip(i).Take(MAX_IN).ToList();
                    StringBuilder inClause = new StringBuilder();
                    for (int j = 0; j < chunk.Count; j++)
                    {
                        if (j > 0) inClause.Append(",");
                        inClause.Append("N'").Append(EscapeSql(chunk[j])).Append("'");
                    }
                    string sql = "SELECT TITLE FROM HIS_ALERT WHERE (IS_DELETE IS NULL OR IS_DELETE <> 1) AND TITLE IN (" + inClause + ")";
                    List<string> existing = DAOWorker.SqlDAO.GetSql<string>(sql);
                    if (IsNotNullOrEmpty(existing))
                    {
                        foreach (string t in existing)
                        {
                            if (!string.IsNullOrEmpty(t)) result.Add(t);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static string BuildTitle(ClsAlertCandidate c)
        {
            return "Điều phối CLS bệnh nhân " + c.TreatmentCode + " " + c.ServiceReqCode;
        }

        private static string BuildContent(ClsAlertCandidate c)
        {
            return "Điều phối CLS bệnh nhân " + c.PatientName
                + " Mã điều trị " + c.TreatmentCode
                + " y lệnh " + c.ServiceReqCode
                + " có dịch vụ " + c.ServiceNames
                + " có kết quả xét nghiệm vượt ngưỡng";
        }

        private static string EscapeSql(string value)
        {
            return value == null ? string.Empty : value.Replace("'", "''");
        }
    }
}
