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
    partial class HisServiceReqGet : GetBase
    {
        private const long WARNING_OVER_THRESHOLD = 3;
        //Nguoi tao mac dinh cho ban tin HIS_ALERT sinh tu chuc nang Dieu phoi CLS
        private const string ALERT_CREATOR = "CLS";

        /// <summary>
        /// Tạo bản tin cảnh báo HIS_ALERT cho các y lệnh có chỉ số xét nghiệm vượt ngưỡng (WARNING = 3)
        /// mà chưa có hướng giải quyết và người xử lý. Bản tin gửi tới khoa của phòng xử lý (REQUEST_ROOM_ID).
        /// Gom toàn bộ câu lệnh INSERT thành 1 danh sách và chạy 1 lần (thay vì chạy từng phần trong vòng lặp).
        /// Chống trùng bằng NOT EXISTS theo TITLE ngay trong SQL; ID do trigger HIS_ALERT_SEQ tự sinh.
        /// Bước này chạy độc lập, không làm thay đổi cấu trúc dữ liệu trả về cho giao diện.
        /// </summary>
        private void CreateAlertForServiceReqCLS(List<HisServiceReqGetServiceReqCLSSDO> data, long requestRoomId)
        {
            try
            {
                if (data == null || data.Count == 0)
                {
                    return;
                }

                //Chỉ tạo cảnh báo cho y lệnh vượt ngưỡng và chưa được xử lý
                List<HisServiceReqGetServiceReqCLSSDO> warnings = data
                    .Where(o => o.WARNING.HasValue && o.WARNING.Value == WARNING_OVER_THRESHOLD)
                    .Where(o => string.IsNullOrWhiteSpace(o.SOLUTION_DES) && string.IsNullOrWhiteSpace(o.VIEW_LOGINNAME))
                    .ToList();
                if (warnings.Count == 0)
                {
                    return;
                }

                //Xác định khoa nhận: từ REQUEST_ROOM_ID truy ra DEPARTMENT_ID của phòng
                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == requestRoomId);
                if (room == null)
                {
                    LogSystem.Warn("Dieu phoi CLS: khong xac dinh duoc phong xu ly REQUEST_ROOM_ID = " + requestRoomId);
                    return;
                }
                long departmentId = room.DEPARTMENT_ID;

                //Thoi gian tao dang long theo dung chuan he thong (khop precision cot CREATE_TIME)
                long createTime = Inventec.Common.DateTime.Get.Now() ?? 0;

                //Gom toan bo cau lenh INSERT
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (HisServiceReqGetServiceReqCLSSDO item in warnings)
                {
                    string title = "Điều phối CLS bệnh nhân " + item.TREATMENT_CODE + " " + item.SERVICE_REQ_CODE;
                    string content = "Điều phối CLS bệnh nhân " + item.PATIENT_NAME
                        + " Mã điều trị " + item.TREATMENT_CODE
                        + " y lệnh " + item.SERVICE_REQ_CODE
                        + " có dịch vụ " + item.SERVICE_NAMES
                        + " có kết quả xét nghiệm vượt ngưỡng";

                    //INSERT ... SELECT ... FROM DUAL WHERE NOT EXISTS: chi tao khi chua ton tai ban tin trung TITLE
                    //Moi placeholder bind theo thu tu xuat hien (DAO khong BindByName) nen AddP lap lai cho gia tri dung nhieu lan
                    string sql = "INSERT INTO HIS_ALERT (ROOM_ID, DEPARTMENT_ID, TITLE, CONTENT, RECEIVE_DEPARTMENT_IDS, IS_ACTIVE, IS_DELETE, CREATE_TIME, CREATOR) "
                        + "SELECT :" + SqlBind.AddP(sqlParams, requestRoomId)
                        + ", :" + SqlBind.AddP(sqlParams, departmentId)
                        + ", :" + SqlBind.AddP(sqlParams, title)
                        + ", :" + SqlBind.AddP(sqlParams, content)
                        + ", :" + SqlBind.AddP(sqlParams, departmentId.ToString())
                        + ", 1, 0, :" + SqlBind.AddP(sqlParams, createTime)
                        + ", :" + SqlBind.AddP(sqlParams, ALERT_CREATOR) + " FROM DUAL "
                        + "WHERE NOT EXISTS (SELECT 1 FROM HIS_ALERT AL WHERE AL.TITLE = :" + SqlBind.AddP(sqlParams, title)
                        + " AND (AL.IS_DELETE IS NULL OR AL.IS_DELETE <> 1))";

                    sqls.Add(sql);
                }

                //Chay 1 lan (duoc boc trong BEGIN ... END;)
                if (sqls.Count > 0 && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Dieu phoi CLS: tao HIS_ALERT (batch) that bai." + LogUtil.TraceData("soLuong", sqls.Count));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
