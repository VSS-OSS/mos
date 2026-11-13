using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.AssignService
{
    /// <summary>
    /// Tra ve phong xu ly DU KIEN cho cac dich vu dang duoc chon tren man hinh chi dinh,
    /// de client hien ngay luc bac si tick chon dich vu thay vi phai cho bam Luu.
    ///
    /// Dung DUNG khoi nghiep vu phan phong cua luong chi dinh that (HisServiceReqRoomAssign)
    /// nen ket qua hien tren man hinh va ket qua luc luu la cung mot nghiep vu, khong lech nhau.
    /// Chi DOC: khong tao y lenh, khong ghi gi vao DB, khong tru bo dem y lenh cho.
    /// </summary>
    class HisServiceReqSuggestRoom : BusinessBase
    {
        internal HisServiceReqSuggestRoom()
            : base()
        {
        }

        internal HisServiceReqSuggestRoom(CommonParam param)
            : base(param)
        {
        }

        internal List<SuggestRoomResultSDO> Run(SuggestRoomSDO data)
        {
            List<SuggestRoomResultSDO> result = null;
            try
            {
                if (data == null || !IsNotNullOrEmpty(data.ServiceReqDetails))
                {
                    return null;
                }

                List<long> intructionTimes = this.GetIntructionTimes(data);
                if (!IsNotNullOrEmpty(intructionTimes))
                {
                    LogSystem.Warn("GetSuggestRoom: thieu thoi diem chi dinh.");
                    return null;
                }

                //Lay danh sach V_HIS_SERVICE tuong ung.
                //KHONG dung HisServiceReqCheck.IsValidData: ham do kiem tra toan bo nghiep vu chi dinh
                //(gia, doi tuong, so luong...) va quet ca danh muc dich vu bang vong lap long
                //(DATA_VIEW.Where + Exists) nen rat cham - do thuc te tren client cho thay
                //co lan mat gan 12 giay, treo luon luong UI. API nay chi la buoc HOI TRUOC de hien
                //phong len man hinh, khong tao du lieu, nen khong can validate nghiep vu:
                //loc truc tiep bang HashSet cho O(n).
                HashSet<long> serviceIds = new HashSet<long>();
                foreach (ServiceReqDetailSDO detail in data.ServiceReqDetails)
                {
                    if (detail != null && detail.ServiceId > 0)
                    {
                        serviceIds.Add(detail.ServiceId);
                    }
                }

                List<V_HIS_SERVICE> services = HisServiceCFG.DATA_VIEW != null
                    ? HisServiceCFG.DATA_VIEW.Where(o => serviceIds.Contains(o.ID)).ToList()
                    : null;
                if (!IsNotNullOrEmpty(services))
                {
                    LogSystem.Warn("GetSuggestRoom: khong tim thay dich vu tuong ung. " + LogUtil.TraceData("serviceIds", serviceIds.ToList()));
                    return null;
                }

                long reqRoomId = 0;
                long reqDepartmentId = 0;
                long reqBranchId = 0;
                if (!this.GetRequestRoomInfo(data, ref reqRoomId, ref reqDepartmentId, ref reqBranchId))
                {
                    return null;
                }

                //Khong truyen existSerServs: day la buoc hoi truoc, chua co y lenh nao duoc tao.
                //Rieng cau hinh "uu tien phong benh nhan da tung thuc hien" se khong co du lieu de xet,
                //nen ket qua co the lech mot bac uu tien so voi luc luu neu benh vien bat cau hinh do.
                HisServiceReqRoomAssign roomAssigner = new HisServiceReqRoomAssign(
                    param,
                    services,
                    data.ServiceReqDetails,
                    reqRoomId,
                    reqDepartmentId,
                    reqBranchId,
                    intructionTimes,
                    null);

                List<RoomAssignData> assignedRooms = roomAssigner.RoomAssign();
                if (!IsNotNullOrEmpty(assignedRooms))
                {
                    return null;
                }

                result = this.ToResult(assignedRooms);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// InstructionTimes co thi lay, khong thi lui ve InstructionTime don le
        /// </summary>
        private List<long> GetIntructionTimes(SuggestRoomSDO data)
        {
            if (IsNotNullOrEmpty(data.InstructionTimes))
            {
                return data.InstructionTimes;
            }
            if (data.InstructionTime > 0)
            {
                return new List<long> { data.InstructionTime };
            }
            return null;
        }

        /// <summary>
        /// Xac dinh phong/khoa/chi nhanh chi dinh. Giu dung thu tu uu tien cua luong chi dinh that
        /// (HisServiceReqAssignServiceCreate): mac dinh lay theo phong lam viec cua token,
        /// chi lay theo RequestRoomId khi client yeu cau tuong minh.
        /// </summary>
        private bool GetRequestRoomInfo(SuggestRoomSDO data, ref long reqRoomId, ref long reqDepartmentId, ref long reqBranchId)
        {
            if (!data.ManualRequestRoomId)
            {
                WorkPlaceSDO workPlace = null;
                if (this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace) && workPlace != null)
                {
                    reqRoomId = workPlace.RoomId;
                    reqDepartmentId = workPlace.DepartmentId;
                    reqBranchId = workPlace.BranchId;
                    return true;
                }
            }

            V_HIS_ROOM room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.RequestRoomId) : null;
            if (room == null)
            {
                LogSystem.Warn("GetSuggestRoom: request_room_id ko hop le. RequestRoomId=" + data.RequestRoomId);
                return false;
            }
            reqRoomId = room.ID;
            reqDepartmentId = room.DEPARTMENT_ID;
            reqBranchId = room.BRANCH_ID;
            return true;
        }

        /// <summary>
        /// Phang hoa ket qua phan phong thanh cap dich vu - phong de client map vao tung dong tren grid
        /// </summary>
        private List<SuggestRoomResultSDO> ToResult(List<RoomAssignData> assignedRooms)
        {
            List<SuggestRoomResultSDO> result = new List<SuggestRoomResultSDO>();
            foreach (RoomAssignData assignData in assignedRooms)
            {
                if (assignData == null || !IsNotNullOrEmpty(assignData.ServiceReqDetails))
                {
                    continue;
                }

                V_HIS_ROOM room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.FirstOrDefault(o => o.ID == assignData.RoomId) : null;
                foreach (ServiceReqDetail detail in assignData.ServiceReqDetails)
                {
                    if (detail == null)
                    {
                        continue;
                    }
                    //Mot dich vu chi xuat hien 1 lan trong ket qua; neu bi tach ra nhieu y lenh
                    //(tach dich vu / nhieu lan thuc hien) thi cac ban ghi tach ra deu cung phong.
                    if (result.Exists(o => o.ServiceId == detail.ServiceId))
                    {
                        continue;
                    }
                    result.Add(new SuggestRoomResultSDO
                    {
                        ServiceId = detail.ServiceId,
                        RoomId = assignData.RoomId,
                        DepartmentId = assignData.DepartmentId,
                        RoomCode = room != null ? room.ROOM_CODE : null,
                        RoomName = room != null ? room.ROOM_NAME : null
                    });
                }
            }
            return result;
        }
    }
}
