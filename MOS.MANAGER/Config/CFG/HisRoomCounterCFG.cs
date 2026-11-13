using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisRoom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    public class HisRoomCounterCFG
    {
        private static Object thisLock = new Object();

        private static List<V_HIS_ROOM_COUNTER_1> data;
        public static List<V_HIS_ROOM_COUNTER_1> DATA
        {
            get
            {
                if (data == null)
                {
                    data = new HisRoomGet().GetCounter1View(new HisRoomCounter1ViewFilterQuery());
                }
                return data;
            }
        }

        public static void ResfeshCounter()
        {
            Reload();
        }

        //Tang so luong count theo cac service_req vua duoc them vao
        public static void AddCount(List<HIS_SERVICE_REQ> newServiceReqs)
        {
            if (newServiceReqs != null && newServiceReqs.Count > 0)
            {
                //lock de dam bao ko co 2 thread cung chay doan code nay cung 1 thoi diem
                lock (thisLock)
                {
                    if (DATA != null)
                    {
                        foreach (HIS_SERVICE_REQ sr in newServiceReqs)
                        {
                            V_HIS_ROOM_COUNTER_1 counter = DATA.Where(o => o.ID == sr.EXECUTE_ROOM_ID).FirstOrDefault();
                            if (counter != null)
                            {
                                counter.TOTAL_OPEN_TODAY = counter.TOTAL_OPEN_TODAY.HasValue ? counter.TOTAL_OPEN_TODAY.Value + 1 : 1;
                            }
                        }
                    }
                }
            }
        }

        //Giam so luong count khi y lenh ROI trang thai cho (ket thuc / xoa / chuyen sang phong khac)
        //Truoc day chi co AddCount nen bo dem chi tang, ko bao gio giam => so lieu thanh rac.
        //Voi co che phan phong theo can bang tai thi bo dem la tieu chi CHINH nen bat buoc phai co chieu giam.
        public static void SubtractCount(List<HIS_SERVICE_REQ> serviceReqs)
        {
            if (serviceReqs != null && serviceReqs.Count > 0)
            {
                lock (thisLock)
                {
                    if (DATA != null)
                    {
                        foreach (HIS_SERVICE_REQ sr in serviceReqs)
                        {
                            SubtractByRoomId(sr.EXECUTE_ROOM_ID);
                        }
                    }
                }
            }
        }

        //Tang bo dem cho 1 phong (dung khi bo ket thuc y lenh hoac chuyen y lenh sang phong moi)
        public static void AddCountByRoomId(long? executeRoomId)
        {
            if (!executeRoomId.HasValue || executeRoomId.Value <= 0)
            {
                return;
            }
            lock (thisLock)
            {
                if (DATA != null)
                {
                    V_HIS_ROOM_COUNTER_1 counter = DATA.Where(o => o.ID == executeRoomId.Value).FirstOrDefault();
                    if (counter != null)
                    {
                        counter.TOTAL_OPEN_TODAY = counter.TOTAL_OPEN_TODAY.HasValue ? counter.TOTAL_OPEN_TODAY.Value + 1 : 1;
                    }
                }
            }
        }

        //Giam bo dem cho 1 phong (dung khi chuyen y lenh ra khoi phong cu)
        public static void SubtractCountByRoomId(long? executeRoomId)
        {
            lock (thisLock)
            {
                if (DATA != null)
                {
                    SubtractByRoomId(executeRoomId);
                }
            }
        }

        //Ko tu lock, nguoi goi phai lock san
        private static void SubtractByRoomId(long? executeRoomId)
        {
            if (!executeRoomId.HasValue || executeRoomId.Value <= 0)
            {
                return;
            }
            V_HIS_ROOM_COUNTER_1 counter = DATA.Where(o => o.ID == executeRoomId.Value).FirstOrDefault();
            if (counter != null)
            {
                //ko cho am, tranh truong hop tru 2 lan hoac tru y lenh cua ngay khac
                counter.TOTAL_OPEN_TODAY = counter.TOTAL_OPEN_TODAY.HasValue && counter.TOTAL_OPEN_TODAY.Value > 0
                    ? counter.TOTAL_OPEN_TODAY.Value - 1
                    : 0;
            }
        }

        public static void Reload()
        {
            var tmp = new HisRoomGet().GetCounter1View(new HisRoomCounter1ViewFilterQuery());
            data = tmp;
        }
    }
}
