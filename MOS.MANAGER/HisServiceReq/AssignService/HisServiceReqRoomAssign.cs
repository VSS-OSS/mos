using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeRoom;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.HisService;
using MOS.MANAGER.HisServiceRoom;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.AssignService
{
    /// <summary>
    /// Xu ly nghiep vu chi dinh phong cho cac yeu cau dich vu
    /// </summary>
    class HisServiceReqRoomAssign : BusinessBase
    {
        #region Cau hinh loai phong tuong ung voi loai dich vu
        private static Dictionary<long, long> SERVICE_REQ_TYPE__ROOM_TYPE = new Dictionary<long, long>(){
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__G, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__BUONG},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__NS, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KHAC, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__SA, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
            {IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PHCN, IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL},
        };
        #endregion

        private List<ServiceReqDetail> serviceReqDetails;
        private List<V_HIS_SERVICE_ROOM> vServiceRooms;
        private List<V_HIS_ROOM_COUNTER_1> roomCounters;
        private List<long> roomIds;
        private List<long> executedRoomIds;
        private long reqRoomId;
        private long reqDepartmentId;
        private long reqBranchId;
        private List<long> intructionTimes;

        private V_HIS_ROOM reqRoom;
        //Danh sach service_id la "che pham mau" (loai XN, nhom BHYT Mau hoac Che pham mau) co ma tui mau (chi co du lieu khi bat SPLIT_BLOOD_SERVICE_BY_BAG)
        private HashSet<long> bloodProductServiceIds = new HashSet<long>();

        internal HisServiceReqRoomAssign(List<V_HIS_SERVICE> services, List<ServiceReqDetailSDO> data, long reqRoomId, long reqDepartmentId, long reqBranchId, List<long> intructionTimes, List<HIS_SERE_SERV> existSerServs)
            : base()
        {
            this.Init(data, services, reqRoomId, reqDepartmentId, reqBranchId, intructionTimes, existSerServs);
        }

        internal HisServiceReqRoomAssign(CommonParam param, List<V_HIS_SERVICE> services, List<ServiceReqDetailSDO> data, long reqRoomId, long reqDepartmentId, long reqBranchId, List<long> intructionTimes, List<HIS_SERE_SERV> existSerServs)
            : base(param)
        {
            this.Init(data, services, reqRoomId, reqDepartmentId, reqBranchId, intructionTimes, existSerServs);
        }

        private void Init(List<ServiceReqDetailSDO> data, List<V_HIS_SERVICE> services, long reqRoomId, long reqDepartmentId, long reqBranchId, List<long> intructionTimes, List<HIS_SERE_SERV> existSerServs)
        {
            if (data != null)
            {
                this.serviceReqDetails = this.ConvertServiceReqDetail(data, services);

                //Buoc loc nay truoc day CHI kiem tra IS_ACTIVE, KHONG kiem tra IS_EXECUTE.
                //=> dong khai bao Dich vu-Phong bo trong IS_EXECUTE van bi tinh la "phong thuc hien duoc dich vu",
                //   khien y lenh bi phan vao phong khong co kha nang thuc hien, dong thoi lam sai ca can bang tai
                //   (phong ko hop le van tham gia dem tai) va gom nhom (phong ko hop le van tinh la phu duoc dich vu).
                //DA TAT (01/08/2026) sau khi do tren du lieu that: benh vien KHONG duy tri co IS_EXECUTE.
                //Co 4382 dong IS_ACTIVE=1 nhung IS_EXECUTE bo trong, trong do co ca cac phong xet nghiem chinh danh.
                //Bat loc nay lam dich vu XNSH0005 tu 11 phong ung vien con 1 => can bang tai het cho de can.
                //Bai hoc: cau kiem tra "dich vu nao mat HET phong" khong du, phai do ca "mat PHAN LON phong".
                //=> Khai bao rac (vd phong khong lien quan khai lam duoc dich vu) phai xu ly bang DU LIEU:
                //   dat HIS_SERVICE_ROOM.IS_ACTIVE = 0 cho dong khai bua, KHONG loc bang IS_EXECUTE.
                //Chi bat lai neu benh vien da dien day du IS_EXECUTE cho toan bo khai bao hop le.
                bool mustBeExecutable = false;

                //Lay du lieu tu cau hinh de tang hieu nang
                this.vServiceRooms =
                    HisServiceRoomCFG.DATA_VIEW != null && serviceReqDetails != null ?
                    HisServiceRoomCFG.DATA_VIEW.Where(o => (!mustBeExecutable || o.IS_EXECUTE == Constant.IS_TRUE)
                        && serviceReqDetails.Where(t => t.ServiceId == o.SERVICE_ID && o.IS_ACTIVE == Constant.IS_TRUE).Any()).ToList() : null;
                roomIds = IsNotNullOrEmpty(this.vServiceRooms) ? this.vServiceRooms.Select(o => o.ROOM_ID).ToList() : null;

                this.reqBranchId = reqBranchId;
                this.reqRoomId = reqRoomId;
                this.reqDepartmentId = reqDepartmentId;
                this.intructionTimes = intructionTimes;
                this.reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == this.reqRoomId);

                //Ton tai dich vu ko duoc nguoi dung chi dinh phong thi moi thuc hien truy van DB de lay room_counter
                if (data.Exists(o => (!o.RoomId.HasValue || o.RoomId.Value <= 0)))
                {
                    var tmpRoomCounter = HisRoomCounterCFG.DATA.Where(o => roomIds != null && roomIds.Contains(o.ID)).ToList();

                    //Sap xep theo thu tu uu tien:
                    //Phòng có thể xử lý cùng lúc nhiều dịch vụ nhất ==> phòng đã từng xử lý các dịch vụ đang chỉ định ==> cùng phòng với phòng người dùng đang đăng nhập ==> cùng khoa ==> cùng chi nhánh ==> số lượng yêu cầu chờ xử lý
                    if (HisServiceReqCFG.ASSIGN_ROOM_BY_EXECUTED_OPTION == HisServiceReqCFG.AssignRoomByExecutedOption.PRIORITIZED_PREVIOUSLY_EXECUTED_ROOM) // Key cho phep uu tien lay theo phong benh nhan da duoc chi dinh dich vu truoc do
                    {
                        this.executedRoomIds = IsNotNullOrEmpty(existSerServs) ? existSerServs.Where(o => services.Select(s => s.ID).Contains(o.SERVICE_ID)).Select(p => p.TDL_EXECUTE_ROOM_ID).ToList() : null;

                        this.roomCounters = this.SortRoomCounters(tmpRoomCounter, true);
                    }
                    else if (HisServiceReqCFG.ASSIGN_ROOM_BY_EXECUTED_OPTION == HisServiceReqCFG.AssignRoomByExecutedOption.EXACTLY_PREVIOUSLY_EXECUTED_ROOM) // Lay phong chinh xac da xu ly truoc do                    
                    {
                        List<V_HIS_SERVICE_ROOM> vNewServiceRooms = new List<V_HIS_SERVICE_ROOM>();
                        List<HIS_SERE_SERV> previouslySS = IsNotNullOrEmpty(existSerServs) ? existSerServs.Where(o => services.Select(s => s.ID).Contains(o.SERVICE_ID)).GroupBy(p => p.SERVICE_ID, (key, g) => g.OrderByDescending(y => y.TDL_INTRUCTION_TIME).First()).ToList() : null;
                        if (IsNotNullOrEmpty(previouslySS))
                        {
                            List<long> executedServiceIds = IsNotNullOrEmpty(previouslySS) ? previouslySS.Select(p => p.SERVICE_ID).ToList() : null;
                            var groups = this.vServiceRooms.GroupBy(g => g.SERVICE_ID);
                            foreach (var g in groups)
                            {
                                if (executedServiceIds.Contains(g.Key))
                                {
                                    HIS_SERE_SERV executedSS = previouslySS.FirstOrDefault(o => o.SERVICE_ID == g.Key);
                                    List<V_HIS_SERVICE_ROOM> executedSVRooms = g.ToList().Where(o => o.ROOM_ID == executedSS.TDL_EXECUTE_ROOM_ID).ToList();
                                    if (IsNotNullOrEmpty(executedSVRooms))
                                        vNewServiceRooms.AddRange(executedSVRooms);
                                    else
                                        vNewServiceRooms.AddRange(g.ToList());
                                }
                                else
                                {
                                    vNewServiceRooms.AddRange(g.ToList());
                                }
                            }

                            this.vServiceRooms = vNewServiceRooms;
                            this.roomIds = IsNotNullOrEmpty(this.vServiceRooms) ? this.vServiceRooms.Select(o => o.ROOM_ID).ToList() : null;
                            this.roomCounters = tmpRoomCounter != null ? tmpRoomCounter.Where(o => this.roomIds != null && this.roomIds.Contains(o.ID)).ToList() : null;

                            //Nhanh nay truoc day KO sap xep (chi loc theo phong da tung thuc hien)
                            //=> voi co che moi phai sap xep, neu ko thi tieu chi "it y lenh cho nhat" ko co tac dung
                            if (this.IsLoadBalanceEnabledForReqRoom())
                            {
                                this.roomCounters = this.SortRoomCounters(this.roomCounters, false);
                            }
                        }
                        else
                        {
                            this.roomCounters = this.SortRoomCounters(tmpRoomCounter, false);
                        }
                    }
                    else
                    {
                        this.roomCounters = this.SortRoomCounters(tmpRoomCounter, false);
                    }
                }
            }
        }

        /// <summary>
        /// Can bang tai CHI ap dung khi phong chi dinh co tick "Gioi han chi dinh phong thuc hien"
        /// (HIS_ROOM.IS_RESTRICT_EXECUTE_ROOM = 1), theo chot voi benh vien:
        /// phong khong tick phai giu nguyen luong cu (FE tu dien phong theo key
        /// HIS.Desktop.Plugins.AssignService.ShowDefaultExecuteRoom; neu gui RoomId = 0
        /// thi di nhanh sort legacy ben duoi). Neu chi xet moi key toan cuc
        /// ASSIGN_ROOM_PRIORITY_OPTION thi phong khong tick cung bi can bang tai:
        /// lan dau tai hoa nhau nen tieu chi phu "cung khoa" chon dung phong cua khoa,
        /// tu lan 2 phong do tai cao hon => nhay sang phong khoa khac.
        /// </summary>
        private bool IsLoadBalanceEnabledForReqRoom()
        {
            return HisServiceReqCFG.IS_ASSIGN_ROOM_BY_LOAD_BALANCE
                && this.reqRoom != null
                && this.reqRoom.IS_RESTRICT_EXECUTE_ROOM == Constant.IS_TRUE;
        }

        /// <summary>
        /// Sap xep danh sach phong ung vien theo thu tu uu tien.
        /// Tach ra 1 cho dung chung vi truoc day 3 nhanh cau hinh cung lap lai 1 khoi sort => sua rat de sot 1 nhanh
        /// </summary>
        /// <param name="source">danh sach room_counter ung vien</param>
        /// <param name="withExecutedRoomPriority">co uu tien phong benh nhan da tung thuc hien dich vu do hay khong</param>
        private List<V_HIS_ROOM_COUNTER_1> SortRoomCounters(List<V_HIS_ROOM_COUNTER_1> source, bool withExecutedRoomPriority)
        {
            if (source == null)
            {
                return null;
            }

            //CO CHE MOI (can bang tai), thu tu uu tien dung theo mo ta cua key
            //MOS.HIS_SERVICE_REQ.ASSIGN_ROOM_PRIORITY_OPTION = 1:
            //cung chi nhanh ==> phong uu tien bat buoc (exro_room: Phong chi dinh - Phong thuc hien)
            //==> phong phu duoc nhieu dich vu nhat trong nhom (de gom 1 phong) ==> IT Y LENH CHO NHAT
            //==> cung phong dang dang nhap ==> cung khoa ==> [phong benh nhan da tung thuc hien]
            //LUU Y: "cung phong/cung khoa" phai nam DUOI can bang tai. Neu dat chung len tren thi moi
            //chi dinh phat ra tu mot phong kham se luon don ve dung nhom phong cung khoa do, va so y lenh
            //cho chi con la tieu chi pha hoa gan nhu khong bao gio toi luot => mat can bang tai.
            if (this.IsLoadBalanceEnabledForReqRoom())
            {
                IOrderedEnumerable<V_HIS_ROOM_COUNTER_1> orderedNew = source
                    .OrderBy(o => (o.BRANCH_ID == this.reqBranchId ? 0 : 1))
                    .ThenBy(o => GetPrioritize(o.ID, this.reqRoomId))
                    .ThenByDescending(o => this.vServiceRooms.Count(c => c.ROOM_ID == o.ID))
                    .ThenBy(o => o.TOTAL_OPEN_TODAY)
                    .ThenBy(o => (o.ID == this.reqRoomId ? 0 : 1))
                    .ThenBy(o => (o.DEPARTMENT_ID == this.reqDepartmentId ? 0 : 1));

                //"Phong benh nhan da tung thuc hien dich vu do" dat SAU can bang tai.
                //De truoc can bang tai thi benh nhan bi ghim vao phong cu du phong do dang dong,
                //va neu lan dau da chon sai phong thi moi lan chi dinh lai deu quay ve dung cai sai do.
                //=> chi dung de PHA HOA khi cac phong co tai bang nhau.
                //Neu BV chot nguoc lai (uu tien ve phong cu hon can bang tai) thi chuyen khoi nay len tren
                //2 dong ThenByDescending/ThenBy o tren.
                if (withExecutedRoomPriority)
                {
                    orderedNew = orderedNew.ThenBy(o => GetPrioritizeByExecutedRoom(this.executedRoomIds, o.EXECUTE_ROOM_ID));
                }

                return orderedNew.ToList();
            }

            //CO CHE CU: giu nguyen thu tu truoc day, so y lenh cho la tieu chi CUOI CUNG
            IOrderedEnumerable<V_HIS_ROOM_COUNTER_1> orderedLegacy = source
                .OrderBy(o => (o.BRANCH_ID == this.reqBranchId ? 0 : 1))
                .ThenByDescending(o => this.vServiceRooms.Count(c => c.ROOM_ID == o.ID));

            if (withExecutedRoomPriority)
            {
                orderedLegacy = orderedLegacy.ThenBy(o => GetPrioritizeByExecutedRoom(this.executedRoomIds, o.EXECUTE_ROOM_ID));
            }

            return orderedLegacy
                .ThenBy(o => GetPrioritize(o.ID, this.reqRoomId))
                .ThenBy(o => (o.ID == this.reqRoomId ? 0 : 1))
                .ThenBy(o => (o.DEPARTMENT_ID == this.reqDepartmentId ? 0 : 1))
                .ThenBy(o => o.TOTAL_OPEN_TODAY)
                .ToList();
        }

        /// <summary>
        /// Co che moi: gom cac dich vu cung loai trong 1 lan chi dinh vao CUNG 1 PHONG, dong thoi can bang tai.
        /// Moi luot chon ra phong phu duoc NHIEU NHAT so dich vu chua phan; bang nhau thi lay phong dung truoc
        /// trong danh sach da sap xep (tuc la phong it y lenh cho nhat sau khi da xet chi nhanh/uu tien).
        /// Neu ko co phong nao phu het thi lay phong phu nhieu nhat roi lap lai cho phan dich vu con du.
        /// </summary>
        private void AssignByLoadBalance(List<RoomAssignData> result, List<ServiceReqDetail> unhandleServices, List<V_HIS_SERVICE_ROOM> serviceRooms, List<V_HIS_ROOM_COUNTER_1> rooms, long serviceReqTypeId, long? patientTypeId, long? exeServiceModuleId, bool isAntibioticResistance, string assignedExecuteLoginName, string assignedExecuteUserName, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, string sampleTypeCode, List<HIS_PATIENT_TYPE_ROOM> patientTypeRooms)
        {
            if (!IsNotNullOrEmpty(rooms) || !IsNotNullOrEmpty(serviceRooms))
            {
                return;
            }

            //Chay 2 luot theo chi nhanh: KHONG duoc vi "phu duoc nhieu dich vu hon" ma day benh nhan
            //sang chi nhanh khac. Luot 1 chi xet phong cung chi nhanh voi nguoi chi dinh; dich vu nao
            //khong phong nao trong chi nhanh lam duoc thi luot 2 moi mo rong ra cac chi nhanh con lai
            //(giu dung hanh vi cu la van phan duoc, thay vi bao loi khong co phong).
            List<V_HIS_ROOM_COUNTER_1> sameBranchRooms = rooms.Where(o => o.BRANCH_ID == this.reqBranchId).ToList();
            if (IsNotNullOrEmpty(sameBranchRooms) && sameBranchRooms.Count < rooms.Count)
            {
                this.AssignByLoadBalanceInRooms(result, unhandleServices, serviceRooms, sameBranchRooms, serviceReqTypeId, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, patientTypeRooms);
            }

            this.AssignByLoadBalanceInRooms(result, unhandleServices, serviceRooms, rooms, serviceReqTypeId, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, patientTypeRooms);
        }

        /// <summary>
        /// Vong gom/chon phong tren MOT danh sach phong ung vien cho san (xem AssignByLoadBalance)
        /// </summary>
        private void AssignByLoadBalanceInRooms(List<RoomAssignData> result, List<ServiceReqDetail> unhandleServices, List<V_HIS_SERVICE_ROOM> serviceRooms, List<V_HIS_ROOM_COUNTER_1> rooms, long serviceReqTypeId, long? patientTypeId, long? exeServiceModuleId, bool isAntibioticResistance, string assignedExecuteLoginName, string assignedExecuteUserName, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, string sampleTypeCode, List<HIS_PATIENT_TYPE_ROOM> patientTypeRooms)
        {
            if (!IsNotNullOrEmpty(rooms))
            {
                return;
            }

            while (unhandleServices.Count > 0)
            {
                V_HIS_ROOM_COUNTER_1 bestRoom = null;
                List<ServiceReqDetail> bestList = null;
                int bestRank = int.MaxValue;

                foreach (V_HIS_ROOM_COUNTER_1 room in rooms)
                {
                    //Cac dich vu chua duoc chi dinh phong ma room nay lam duoc
                    List<ServiceReqDetail> canDoList = unhandleServices
                        .Where(o => (!o.RoomId.HasValue || o.RoomId.Value <= 0) && serviceRooms.Where(t => t.SERVICE_ID == o.ServiceId && t.ROOM_ID == room.ID).Any()).ToList();

                    if (HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE && IsNotNullOrEmpty(patientTypeRooms))
                    {
                        canDoList = canDoList.Where(o => patientTypeRooms.Exists(p => p.PATIENT_TYPE_ID == o.PatientTypeId && serviceRooms.Where(t => t.ROOM_ID == p.ROOM_ID && t.SERVICE_ID == o.ServiceId).Any())).ToList();
                    }

                    if (!IsNotNullOrEmpty(canDoList))
                    {
                        continue;
                    }

                    //"Phong uu tien bat buoc" (exro_room: Phong chi dinh - Phong thuc hien) la y chi cau hinh
                    //cua benh vien nen phai THANG ca do phu va tai, dung theo thu tu mo ta trong key config.
                    //  0 = phong uu tien bat buoc
                    //  1 = cac phong con lai
                    //Neu khong tach bac rieng thi mot phong thuong phu duoc nhieu dich vu hon van chiem cho
                    //phong uu tien bat buoc, vi vong nay chi so canDoList.Count.
                    //Phan dich vu phong uu tien khong lam duoc se do vong lap sau cap cho phong khac.
                    int rank = GetPrioritize(room.ID, this.reqRoomId) == 0 ? 0 : 1;

                    if (rank > bestRank)
                    {
                        continue;
                    }

                    //Bac tot hon thi thay luon; CUNG bac thi chi thay khi phu duoc NHIEU HON
                    //=> phu bang nhau thi giu phong dung truoc, tuc phong it y lenh cho nhat
                    //(rooms da sap xep san: ... => do phu => tai => cung phong => cung khoa)
                    if (rank < bestRank || bestList == null || canDoList.Count > bestList.Count)
                    {
                        bestRoom = room;
                        bestList = canDoList;
                        bestRank = rank;
                    }
                }

                //Ko con phong nao xu ly duoc dich vu con lai => de phan con lai cho buoc canh bao ben ngoai xu ly
                if (bestRoom == null || !IsNotNullOrEmpty(bestList))
                {
                    break;
                }

                this.AddHandledServiceToResult(result, serviceReqTypeId, bestRoom.ID, bestRoom.DEPARTMENT_ID, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, bestList);
                this.RemoveHandledService(unhandleServices, bestList);
            }
        }

        private int GetPrioritizeByExecutedRoom(List<long> executedRoomIds, long? executeRoom)
        {
            int prioritize = 1;
            try
            {
                if (executeRoom.HasValue && IsNotNullOrEmpty(executedRoomIds) && executedRoomIds.Contains(executeRoom.Value))
                {
                    prioritize = 0;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return 1;
            }
            return prioritize;
        }

        private int GetPrioritize(long roomId, long reqRoomId)
        {
            try
            {
                if (IsNotNullOrEmpty(HisExecuteRoomCFG.DATA))
                {
                    V_HIS_EXECUTE_ROOM exeRoom = HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == roomId);
                    V_HIS_BED_ROOM bedRoom = HisBedRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == roomId);
                    int prioritize = 1;
                    if (exeRoom != null || bedRoom != null)
                    {
                        //exeRoom co the null khi phong ung vien la buong benh (chi co trong bed_room, ko co trong execute_room)
                        //=> phai kiem tra null truoc, neu ko se loi null va bi catch nuot, lam buong benh mat luon uu tien theo exro_room
                        //LUU Y: phai so == IS_TRUE, KHONG duoc chi kiem HasValue.
                        //Truoc day chi kiem HasValue nen phong co IS_PRIORITIZE = 0 (khac NULL) cung bi coi la
                        //"phong uu tien" => vua duoc prioritize = 0 sai, vua nhay vao nhanh if nen KHONG bao gio
                        //doc cau hinh Phong chi dinh - Phong thuc hien (exro_room) o nhanh else.
                        //Hau qua: rat nhieu phong cung duoc prioritize = 0 => tieu chi uu tien mat tac dung phan biet,
                        //phong duoc tick uu tien bat buoc bi phong khac (phu duoc nhieu dich vu hon) chiem cho.
                        if (exeRoom != null && exeRoom.IS_PRIORITIZE == Constant.IS_TRUE)
                        {
                            prioritize = 0;
                        }
                        else
                        {
                            V_HIS_EXRO_ROOM exroRoom = HisExroRoomCFG.DATA
                                .FirstOrDefault(o => ((exeRoom != null && o.EXECUTE_ROOM_ID.HasValue && o.EXECUTE_ROOM_ID.Value == exeRoom.ID) || (bedRoom != null && o.BED_ROOM_ID.HasValue && o.BED_ROOM_ID.Value == bedRoom.ID))
                                    && o.ROOM_ID == reqRoomId
                                    && o.IS_PRIORITY_REQUIRE == Constant.IS_TRUE
                                    && o.IS_ACTIVE == Constant.IS_TRUE);
                            if (exroRoom != null)
                            {
                                prioritize = 0;
                            }
                        }
                    }
                    return prioritize;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return 1;
            }
            return 1;
        }

        private List<ServiceReqDetail> ConvertServiceReqDetail(List<ServiceReqDetailSDO> serviceReqDetails, List<V_HIS_SERVICE> services)
        {
            List<ServiceReqDetail> result = null;
            if (IsNotNullOrEmpty(serviceReqDetails))
            {
                Mapper.CreateMap<ServiceReqDetail, ServiceReqDetail>();

                result = new List<ServiceReqDetail>();
                foreach (ServiceReqDetailSDO sdo in serviceReqDetails)
                {
                    V_HIS_SERVICE vHisService = IsNotNullOrEmpty(services) ? services.Where(o => o.ID == sdo.ServiceId).FirstOrDefault() : null;
                    if (vHisService == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuKhongTonTaiTrongCauHinh);
                        throw new Exception("service sau ko co trong cau hinh duoc load san vao RAM cua MOS. NV van hanh kiem tra lai hoac restart MOS de cap nhat lai cau hinh vao RAM. service_id: " + sdo.ServiceId);
                    }
                    ServiceReqDetail serviceReqDetail = new ServiceReqDetail(sdo);
                    serviceReqDetail.ServiceName = vHisService.SERVICE_NAME;
                    serviceReqDetail.IsAntibioticResistance = vHisService.IS_ANTIBIOTIC_RESISTANCE == Constant.IS_TRUE;
                    //Neu dich vu co cau hinh "module xu ly" thi gan theo dich vu, ko thi gan theo loai dich vu
                    serviceReqDetail.ExeServiceModuleId = vHisService.EXE_SERVICE_MODULE_ID.HasValue ? vHisService.EXE_SERVICE_MODULE_ID : vHisService.SETY_EXE_SERVICE_MODULE_ID;
                    serviceReqDetail.IsEnableAssignPrice = vHisService.IS_ENABLE_ASSIGN_PRICE == Constant.IS_TRUE;
                    serviceReqDetail.IsSplitServiceReq = vHisService.IS_SPLIT_SERVICE_REQ == Constant.IS_TRUE;
                    serviceReqDetail.IsSplitService = vHisService.IS_SPLIT_SERVICE == Constant.IS_TRUE;
                    serviceReqDetail.AttachAssignPrintTypeCode = vHisService.ATTACH_ASSIGN_PRINT_TYPE_CODE;
                    serviceReqDetail.ServiceReqTypeId = HisServiceReqTypeMappingCFG.SERVICE_TYPE_SERVICE_REQ_TYPE_MAPPING[vHisService.SERVICE_TYPE_ID];
                    serviceReqDetail.IsNotRequiredComplete = vHisService.IS_NOT_REQUIRED_COMPLETE == Constant.IS_TRUE;
                    serviceReqDetail.IsAutoSplitReq = vHisService.IS_AUTO_SPLIT_REQ == Constant.IS_TRUE;
                    serviceReqDetail.AllowSendPacs = vHisService.ALLOW_SEND_PACS == Constant.IS_TRUE;
                    serviceReqDetail.AssignNumOrder = sdo.AssignNumOrder;
                    serviceReqDetail.IsGuaranteed = sdo.IsGuaranteed;
                    serviceReqDetail.PatientPackageId = sdo.PatientPackageId;
                    //Ma tui mau chi co hieu luc khi bat cau hinh, tat thi bo qua de xu ly nhu cu
                    if (!HisServiceReqCFG.SPLIT_BLOOD_SERVICE_BY_BAG || String.IsNullOrWhiteSpace(serviceReqDetail.BloodBagCode))
                    {
                        serviceReqDetail.BloodBagCode = null;
                    }
                    else if (vHisService.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN
                        && (vHisService.HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU
                            || vHisService.HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CPM))
                    {
                        this.bloodProductServiceIds.Add(vHisService.ID);
                    }
                    if (vHisService.IS_SPLIT_REQ_BY_SAMPLE_TYPE == Constant.IS_TRUE)
                    {
                        if (String.IsNullOrWhiteSpace(serviceReqDetail.SampleTypeCode))
                        {
                            serviceReqDetail.SampleTypeCode = vHisService.SAMPLE_TYPE_CODE;
                        }
                    }
                    else
                    {
                        serviceReqDetail.SampleTypeCode = null;
                    }

                    //Trong truong hop chi dinh dich vu giuong va co chon giuong thi gan phong xu ly chinh la buong ma giuong do thuoc ve
                    if (vHisService.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G && sdo.BedId.HasValue)
                    {
                        HIS_BED bed = HisBedCFG.DATA.Where(o => o.ID == sdo.BedId.Value).FirstOrDefault();
                        if (bed != null)
                        {
                            V_HIS_BED_ROOM bedRoom = HisBedRoomCFG.DATA.Where(o => o.ID == bed.BED_ROOM_ID).FirstOrDefault();
                            if (bedRoom != null)
                            {
                                serviceReqDetail.RoomId = bedRoom.ROOM_ID;
                            }
                        }
                    }
                    result.Add(serviceReqDetail);
                }
            }
            return result;
        }

        /// <summary>
        /// Phan bo ServiceReqDetail vao tung room dua vao thong tin do nguoi dung chi dinh hoac he thong tu dong phan bo
        /// Viec tu dong phan bo duoc dua vao so luong service_req chua duoc xu ly tai cac phong
        /// Neu viec phan bo vao cac phong that bai thi throw exception
        /// </summary>
        /// <param name="serviceReqDetails"></param>
        /// <param name="vHisServices"></param>
        /// <returns></returns>
        internal List<RoomAssignData> RoomAssign()
        {
            List<RoomAssignData> result = null;

            //Chi dinh che pham mau theo tui: cac dong cung ma tui duoc tach rieng, moi tui 1 y lenh.
            //Them vao ket qua SAU khi phan bo cac dong con lai de dong thuong khong bi gop vao y lenh cua tui.
            List<RoomAssignData> bloodBagResult = null;
            if (HisServiceReqCFG.SPLIT_BLOOD_SERVICE_BY_BAG && IsNotNullOrEmpty(this.serviceReqDetails) && this.serviceReqDetails.Exists(o => o.BloodBagCode != null))
            {
                List<ServiceReqDetail> bagDetails = this.serviceReqDetails.Where(o => o.BloodBagCode != null).ToList();
                this.serviceReqDetails = this.serviceReqDetails.Where(o => o.BloodBagCode == null).ToList();
                bloodBagResult = this.ProcessBloodBags(bagDetails);
            }

            if (IsNotNullOrEmpty(this.serviceReqDetails))
            {
                result = new List<RoomAssignData>();
                //Neu co cau hinh tach theo "doi tuong thanh toan" thi group theo doi tuong thanh toan + loai phieu chi dinh
                if (HisServiceReqCFG.SPLIT_BY_PATIENT_TYPE)
                {
                    List<string> messErrors = new List<string>();
                    var groups = this.serviceReqDetails.GroupBy(o => new { o.ServiceReqTypeId, o.PatientTypeId, o.ExeServiceModuleId, o.IsAntibioticResistance, o.AssignedExecuteLoginName, o.AssignedExecuteUserName, o.NumOrderBlockId, o.NumOrderIssueId, o.NumOrder, o.SampleTypeCode });
                    foreach (var group in groups)
                    {
                        long serviceReqTypeId = group.Key.ServiceReqTypeId;
                        List<ServiceReqDetail> unhandleServices = new List<ServiceReqDetail>(group);
                        List<V_HIS_SERVICE_ROOM> assigneServiceRooms = null;
                        List<V_HIS_SERVICE_ROOM> unassigneServiceRooms = null;
                        List<HIS_PATIENT_TYPE_ROOM> patientTypeRooms = null;

                        //Lay ra danh sach "room" co the thuc hien cac service
                        this.GetProcessRoom(unhandleServices, serviceReqTypeId, ref assigneServiceRooms, ref unassigneServiceRooms, ref messErrors, ref patientTypeRooms);

                        this.ProcessAssignedService(result, unhandleServices, assigneServiceRooms, serviceReqTypeId, group.Key.PatientTypeId, group.Key.ExeServiceModuleId, group.Key.IsAntibioticResistance, group.Key.AssignedExecuteLoginName, group.Key.AssignedExecuteUserName, group.Key.NumOrderBlockId, group.Key.NumOrderIssueId, group.Key.NumOrder, group.Key.SampleTypeCode);
                        this.ProcessUnassignedService(result, unhandleServices, unassigneServiceRooms, serviceReqTypeId, group.Key.PatientTypeId, group.Key.ExeServiceModuleId, group.Key.IsAntibioticResistance, group.Key.AssignedExecuteLoginName, group.Key.AssignedExecuteUserName, group.Key.NumOrderBlockId, group.Key.NumOrderIssueId, group.Key.NumOrder, group.Key.SampleTypeCode, patientTypeRooms, messErrors);
                    }
                    if (IsNotNullOrEmpty(messErrors))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongTonTaiPhongXuLyDichVuSau, string.Join(".", messErrors));
                        throw new Exception();
                    }
                }
                //Neu ko co cau hinh tach theo "doi tuong thanh toan" thi chi group theo loai phieu chi dinh
                else
                {
                    List<string> messErrors = new List<string>();
                    var groups = this.serviceReqDetails.GroupBy(o => new { o.ServiceReqTypeId, o.ExeServiceModuleId, o.IsAntibioticResistance, o.AssignedExecuteLoginName, o.AssignedExecuteUserName, o.NumOrderBlockId, o.NumOrderIssueId, o.NumOrder, o.SampleTypeCode });
                    foreach (var group in groups)
                    {
                        long serviceReqTypeId = group.Key.ServiceReqTypeId;
                        long? exeServiceModuleId = group.Key.ExeServiceModuleId;
                        List<ServiceReqDetail> unhandleServices = new List<ServiceReqDetail>(group);
                        List<V_HIS_SERVICE_ROOM> assigneServiceRooms = null;
                        List<V_HIS_SERVICE_ROOM> unassigneServiceRooms = null;
                        List<HIS_PATIENT_TYPE_ROOM> patientTypeRooms = null;

                        //Lay ra danh sach "room" co the thuc hien cac service
                        this.GetProcessRoom(unhandleServices, serviceReqTypeId, ref assigneServiceRooms, ref unassigneServiceRooms, ref messErrors, ref patientTypeRooms);
                        this.ProcessAssignedService(result, unhandleServices, assigneServiceRooms, serviceReqTypeId, null, exeServiceModuleId, group.Key.IsAntibioticResistance, group.Key.AssignedExecuteLoginName, group.Key.AssignedExecuteUserName, group.Key.NumOrderBlockId, group.Key.NumOrderIssueId, group.Key.NumOrder, group.Key.SampleTypeCode);

                        this.ProcessUnassignedService(result, unhandleServices, unassigneServiceRooms, serviceReqTypeId, null, exeServiceModuleId, group.Key.IsAntibioticResistance, group.Key.AssignedExecuteLoginName, group.Key.AssignedExecuteUserName, group.Key.NumOrderBlockId, group.Key.NumOrderIssueId, group.Key.NumOrder, group.Key.SampleTypeCode, patientTypeRooms, messErrors);
                    }
                    if (IsNotNullOrEmpty(messErrors))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongTonTaiPhongXuLyDichVuSau, string.Join(";", messErrors));
                        throw new Exception();
                    }
                }
            }

            if (IsNotNullOrEmpty(bloodBagResult))
            {
                if (result == null)
                {
                    result = new List<RoomAssignData>();
                }
                result.AddRange(bloodBagResult);
            }

            List<RoomAssignData> rs = this.MakeSingleReq(result);
            this.MakeSingleService(rs);
            rs = this.MakeServiceReqMultipleExecute(rs);
            return rs;
        }

        /// <summary>
        /// Chi dinh che pham mau theo tui (cau hinh MOS.HIS_SERVICE_REQ.SPLIT_BLOOD_SERVICE_BY_BAG):
        /// moi "ma tui mau" gom 1 dong che pham mau (so luong 1) va cac xet nghiem cua tui do => 1 y lenh rieng,
        /// cung loai y lenh va cung phong voi dong che pham mau
        /// </summary>
        private List<RoomAssignData> ProcessBloodBags(List<ServiceReqDetail> bagDetails)
        {
            List<RoomAssignData> result = new List<RoomAssignData>();
            foreach (var group in bagDetails.GroupBy(o => o.BloodBagCode))
            {
                List<ServiceReqDetail> details = group.ToList();
                List<ServiceReqDetail> mains = details.Where(o => this.bloodProductServiceIds.Contains(o.ServiceId)).ToList();
                if (mains.Count != 1 || mains[0].Amount != 1)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Tui mau khong hop le: moi tui phai co dung 1 che pham mau so luong 1. BloodBagCode: " + group.Key + LogUtil.TraceData("details", details));
                }
                ServiceReqDetail main = mains[0];
                if (details.Exists(o => o.ServiceReqTypeId != main.ServiceReqTypeId))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Tui mau khong hop le: ton tai dich vu khac loai y lenh voi che pham mau. BloodBagCode: " + group.Key + LogUtil.TraceData("details", details));
                }

                long roomId = 0;
                if (main.RoomId.HasValue && main.RoomId.Value > 0)
                {
                    roomId = main.RoomId.Value;
                }
                else
                {
                    //Chua chon phong: lay phong xu ly duoc toan bo dich vu cua tui, uu tien theo thu tu room_counter
                    List<long> candidateRoomIds = IsNotNullOrEmpty(this.vServiceRooms) ? this.vServiceRooms
                        .Where(o => o.SERVICE_ID == main.ServiceId)
                        .Select(o => o.ROOM_ID).Distinct()
                        .Where(rid => details.All(d => this.vServiceRooms.Exists(t => t.ROOM_ID == rid && t.SERVICE_ID == d.ServiceId)))
                        .ToList() : null;
                    if (!IsNotNullOrEmpty(candidateRoomIds))
                    {
                        this.AddMessageAndThrowException(details, LibraryMessage.Message.Enum.HisServiceReq_KhongTonTaiPhongXuLyDichVuSau);
                    }
                    V_HIS_ROOM_COUNTER_1 counter = IsNotNullOrEmpty(this.roomCounters) ? this.roomCounters.FirstOrDefault(o => candidateRoomIds.Contains(o.ID)) : null;
                    roomId = counter != null ? counter.ID : candidateRoomIds.First();
                }

                List<V_HIS_SERVICE_ROOM> roomServices = IsNotNullOrEmpty(this.vServiceRooms) ? this.vServiceRooms.Where(o => o.ROOM_ID == roomId).ToList() : new List<V_HIS_SERVICE_ROOM>();
                List<ServiceReqDetail> unhandlables = details.Where(o => !roomServices.Exists(t => t.SERVICE_ID == o.ServiceId)).ToList();
                this.AddMessageAndThrowException(unhandlables, LibraryMessage.Message.Enum.HisServiceReq_PhongDuocChiDinhKhongTheXuLyDichVu);

                details.ForEach(o => o.RoomId = roomId);
                RoomAssignData bag = new RoomAssignData(main.ServiceReqTypeId, roomId, roomServices.First().DEPARTMENT_ID, details,
                    HisServiceReqCFG.SPLIT_BY_PATIENT_TYPE ? (long?)main.PatientTypeId : null, main.ExeServiceModuleId, main.IsAntibioticResistance,
                    main.AssignedExecuteLoginName, main.AssignedExecuteUserName, main.NumOrderBlockId, main.NumOrderIssueId, main.NumOrder, main.SampleTypeCode);
                bag.BloodBagCode = group.Key;
                result.Add(bag);
            }
            return result;
        }

        /// <summary>
        /// Xu ly de tach dich vu trong y lenh (dua theo cau hinh trong "loai dich vu" va "dich vu")
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<RoomAssignData> MakeSingleReq(List<RoomAssignData> data)
        {
            if (data != null && data.Count > 0)
            {
                List<RoomAssignData> splitByServiceType = new List<RoomAssignData>();

                Mapper.CreateMap<RoomAssignData, RoomAssignData>();

                //Xu ly de tach moi y lenh chi co 1 dich vu
                foreach (RoomAssignData t in data)
                {
                    //Y lenh cua tui mau giu nguyen, khong tach
                    if (t.BloodBagCode != null)
                    {
                        splitByServiceType.Add(t);
                        continue;
                    }
                    if (t.ServiceReqDetails != null && t.ServiceReqDetails.Count > 1)
                    {
                        // Xử lý đặc biệt cho dịch vụ giường: tách từng dịch vụ giường thành 1 y lệnh riêng
                        if (t.ServiceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__G)
                        {
                            List<ServiceReqDetail> details = t.ServiceReqDetails;
                            for (int i = 0; i < details.Count; i++)
                            {
                                RoomAssignData r = Mapper.Map<RoomAssignData>(t);
                                r.ServiceReqDetails = new List<ServiceReqDetail>() { details[i] };
                                splitByServiceType.Add(r);
                            }
                        }
                        else if (t.ServiceReqDetails.Exists(o => o.IsAutoSplitReq))
                        {
                            List<ServiceReqDetail> details = t.ServiceReqDetails;
                            for (int i = 0; i < details.Count; i++)
                            {
                                RoomAssignData r = Mapper.Map<RoomAssignData>(t);
                                r.ServiceReqDetails = new List<ServiceReqDetail>() { details[i] };
                                splitByServiceType.Add(r);
                            }
                        }
                        else if (t.ServiceReqDetails.Exists(o => o.IsNotRequiredComplete))
                        {
                            var groupByRequiredComplete = t.ServiceReqDetails.GroupBy(o => o.IsNotRequiredComplete);
                            foreach (var groups in groupByRequiredComplete)
                            {
                                RoomAssignData r = Mapper.Map<RoomAssignData>(t);
                                r.ServiceReqDetails = groups.ToList();
                                splitByServiceType.Add(r);
                            }
                        }
                        else
                        {
                            splitByServiceType.Add(t);
                        }
                    }
                    else
                    {
                        splitByServiceType.Add(t);
                    }
                }

                List<RoomAssignData> splitByService = new List<RoomAssignData>();
                splitByService.AddRange(splitByServiceType);

                //Xu ly de tach moi dich vu chi co so luong = 1
                foreach (RoomAssignData t in splitByServiceType)
                {
                    //Y lenh cua tui mau giu nguyen, khong tach
                    if (t.BloodBagCode != null)
                    {
                        continue;
                    }
                    if (t.ServiceReqDetails != null)
                    {
                        List<ServiceReqDetail> toRemoves = new List<ServiceReqDetail>();
                        foreach (ServiceReqDetail d in t.ServiceReqDetails)
                        {
                            //Neu dich vu co cau hinh "tach y lenh" va so luong > 1 va so luong la so nguyen thi xu ly de tach y lenh de moi dv co so luong = 1
                            if (d.IsSplitServiceReq && d.Amount > 1 && (d.Amount % 1) == 0)
                            {
                                int count = (int)d.Amount - 1;
                                d.Amount = 1;

                                //neu trong y lenh co dich vu khac thi tach y lenh moi
                                if (t.ServiceReqDetails.Count > 1 && toRemoves.Count < t.ServiceReqDetails.Count - 1)
                                {
                                    toRemoves.Add(d);
                                    count++;
                                }

                                //tach doi voi so luong 1
                                for (int i = 0; i < count; i++)
                                {
                                    RoomAssignData r = Mapper.Map<RoomAssignData>(t);
                                    r.ServiceReqDetails = new List<ServiceReqDetail>() { d };
                                    splitByService.Add(r);
                                }
                            }
                            else if (d.IsSplitServiceReq && d.Amount == 1 && t.ServiceReqDetails.Count > 1 && toRemoves.Count < t.ServiceReqDetails.Count - 1)//neu dich vu SL 1 va co nhieu dich vu cung phong va co cau hinh tach thi tach ra
                            {
                                RoomAssignData r = Mapper.Map<RoomAssignData>(t);
                                r.ServiceReqDetails = new List<ServiceReqDetail>() { d };
                                splitByService.Add(r);
                                toRemoves.Add(d);
                            }
                        }

                        //bo dich vu ra khoi nhom
                        //khong bo het tat ca
                        if (IsNotNullOrEmpty(toRemoves))
                        {
                            foreach (var item in toRemoves)
                            {
                                t.ServiceReqDetails.Remove(item);
                            }
                        }
                    }
                }
                return splitByService;
            }
            return null;
        }

        /// <summary>
        /// Neu dich vu nao cau hinh tach dich vu va co so luong > 1 thi tach ra nhieu dong
        /// </summary>
        /// <param name="data"></param>
        private void MakeSingleService(List<RoomAssignData> data)
        {
            if (data != null && data.Count > 0)
            {
                foreach (RoomAssignData ad in data)
                {
                    if (ad.ServiceReqDetails != null && ad.ServiceReqDetails.Count > 0)
                    {
                        List<ServiceReqDetail> newList = new List<ServiceReqDetail>();
                        foreach (ServiceReqDetail d in ad.ServiceReqDetails)
                        {
                            if (d.IsSplitService && d.Amount > 1)
                            {
                                decimal remain = d.Amount;

                                Mapper.CreateMap<ServiceReqDetail, ServiceReqDetail>();
                                while (remain > 0)
                                {
                                    ServiceReqDetail s = Mapper.Map<ServiceReqDetail>(d);
                                    s.Amount = remain > 1 ? 1 : remain;

                                    newList.Add(s);
                                    remain = remain - s.Amount;
                            }
                        }
                            else
                            {
                                newList.Add(d);
                            }
                        }
                        ad.ServiceReqDetails = newList;
                    }
                }
            }
        }

        /// <summary>
        /// Xu ly de tach y lenh va dich vu trong y lenh (voi truong hop dich vu co nhieu so luong dich vu MultipleExecute)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private List<RoomAssignData> MakeServiceReqMultipleExecute(List<RoomAssignData> data)
        {
            if (data != null && data.Count > 0)
            {
                List<RoomAssignData> splitBySSMultipleExecute = new List<RoomAssignData>();
                Mapper.CreateMap<RoomAssignData, RoomAssignData>();
                Mapper.CreateMap<ServiceReqDetail, ServiceReqDetail>();
                //Xu ly de tach moi y lenh chi co 1 dich vu
                foreach (RoomAssignData roomAssData in data)
                {
                    if (IsNotNullOrEmpty(roomAssData.ServiceReqDetails) && roomAssData.ServiceReqDetails.Any(o => o.MultipleExecute.HasValue && o.MultipleExecute.Value > 1))
                    {
                        RoomAssignData roomAssignDataNew = Mapper.Map<RoomAssignData>(roomAssData);
                        List<ServiceReqDetail> lstDetail = new List<ServiceReqDetail>();
                        foreach (var item in roomAssData.ServiceReqDetails)
                        {
                            if (item.MultipleExecute.GetValueOrDefault() > 1)
                            {
                                for (int i = 1; i <= item.MultipleExecute.Value; i++)
                                {
                                    ServiceReqDetail detail = Mapper.Map<ServiceReqDetail>(item);
                                    if (i == 1)
                                    {
                                        lstDetail.Add(detail);
                                        continue;
                                    }
                                    RoomAssignData split = Mapper.Map<RoomAssignData>(roomAssData);
                                    detail.Amount = 0;
                                    split.ServiceReqDetails = new List<ServiceReqDetail>() { detail };
                                    splitBySSMultipleExecute.Add(split);
                                }
                                continue;
                            }
                            lstDetail.Add(item);
                        }
                        roomAssignDataNew.ServiceReqDetails = lstDetail;
                        splitBySSMultipleExecute.Insert(0,roomAssignDataNew);
                        continue;
                    }
                    splitBySSMultipleExecute.Add(roomAssData);
                    
                }
                return splitBySSMultipleExecute;
            }
            return null;
        }

        /// <summary>
        /// Xu ly cac dich vu ma nguoi dung chi dinh room
        /// </summary>
        /// <param name="unhandleServices"></param>
        /// <param name="serviceRooms"></param>
        /// <returns></returns>
        private void ProcessAssignedService(List<RoomAssignData> result, List<ServiceReqDetail> unhandleServices, List<V_HIS_SERVICE_ROOM> serviceRooms, long serviceReqTypeId, long? patientTypeId, long? exeServiceModuleId, bool isAntibioticResistance, string assignedExecuteLoginName, string assignedExecuteUserName, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, string sampleTypeCode)
        {
            //Xu ly cac dich vu da duoc nguoi dung chi dinh room
            List<ServiceReqDetail> assignedList = unhandleServices.Where(o => o.RoomId.HasValue && o.RoomId.Value > 0).ToList();

            if (IsNotNullOrEmpty(assignedList))
            {
                //Kiem tra tinh kha thi cua cac ServiceReqDetail (xem room co xu ly duoc dich vu khong)
                List<ServiceReqDetail> unhandlables = assignedList.Where(o => !serviceRooms.Where(t => t.SERVICE_ID == o.ServiceId && t.ROOM_ID == o.RoomId).Any()).ToList();
                this.AddMessageAndThrowException(unhandlables, LibraryMessage.Message.Enum.HisServiceReq_PhongDuocChiDinhKhongTheXuLyDichVu);
                foreach (ServiceReqDetail sdo in assignedList)
                {
                    V_HIS_SERVICE_ROOM room = serviceRooms.Where(o => o.ROOM_ID == sdo.RoomId).FirstOrDefault();
                    this.AddHandledServiceToResult(result, serviceReqTypeId, room.ROOM_ID, room.DEPARTMENT_ID, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, sdo);
                }
                this.RemoveHandledService(unhandleServices, assignedList);
            }
        }

        /// <summary>
        /// Xu ly cac dich vu ma nguoi dung ko chi dinh room ==> he thong tu dong chi dinh room dua vao so luot dang ky o tung phong
        /// </summary>
        /// <param name="result"></param>
        /// <param name="unhandleServices"></param>
        /// <param name="serviceRooms"></param>
        private void ProcessUnassignedService(List<RoomAssignData> result, List<ServiceReqDetail> unhandleServices, List<V_HIS_SERVICE_ROOM> serviceRooms, long serviceReqTypeId, long? patientTypeId, long? exeServiceModuleId, bool isAntibioticResistance, string assignedExecuteLoginName, string assignedExecuteUserName, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, string sampleTypeCode, List<HIS_PATIENT_TYPE_ROOM> patientTypeRooms, List<string> messErrors)
        {
            if (!IsNotNullOrEmpty(unhandleServices))
            {
                return;
            }

            //Lay ra danh sach "room counter" tuong ung, uu tien cung phong, cung chi nhanh, cung khoa truoc
            //va sap xep theo thu tu tong cac request chua duoc xu ly trong ngay
            List<long> roomIds = IsNotNullOrEmpty(serviceRooms) ? serviceRooms.Select(o => o.ROOM_ID).ToList() : null;
            List<V_HIS_ROOM_COUNTER_1> rooms = this.roomCounters
                .Where(o => roomIds != null && roomIds.Contains(o.ID))
                .ToList();

            if (!IsNotNullOrEmpty(rooms) && !HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.LoiDuLieu);
                throw new Exception("Co loi du lieu V_His_Room_Counter. Khong co du lieu tuong ung voi serviceRooms: " + LogUtil.TraceData("serviceRooms", serviceRooms));
            }
            List<ServiceReqDetail> errorAssignedList = new List<ServiceReqDetail>();

            //CO CHE MOI: gom dich vu cung loai vao 1 phong + uu tien phong it y lenh cho nhat.
            //Chay truoc vong duyet phong ben duoi; sau khi chay xong unhandleServices rong nen vong duoi tu thoat.
            //Nghiep vu tach y lenh (MakeSingleReq/MakeSingleService/MakeServiceReqMultipleExecute) van chay sau nhu cu, ko sua.
            if (this.IsLoadBalanceEnabledForReqRoom())
            {
                this.AssignByLoadBalance(result, unhandleServices, serviceRooms, rooms, serviceReqTypeId, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, patientTypeRooms);
            }

            //Duyet danh sach room
            foreach (V_HIS_ROOM_COUNTER_1 room in rooms)
            {
                //neu ko con dich vu nao can chi dinh phong thi break
                if (unhandleServices.Count == 0)
                {
                    break;
                }

                //Lay ra danh sach ServiceReqDetail co the xu ly trong room nay
                //List<long> serviceIdsOfRoom = serviceRooms.Where(o => o.ROOM_ID == room.ID).Select(o => o.SERVICE_ID).ToList();

                //Lay ra danh sach ServiceReqDetail co the duoc xu ly trong room nay va chua duoc chi dinh room (room_id = null)
                List<ServiceReqDetail> unassignedList = unhandleServices
                    .Where(o => (!o.RoomId.HasValue || o.RoomId.Value <= 0) && serviceRooms.Where(t => t.SERVICE_ID == o.ServiceId && t.ROOM_ID == room.ID).Any()).ToList();
                if (HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE)
                {
                    if (IsNotNullOrEmpty(patientTypeRooms))
                    {
                        unassignedList = unassignedList.Where(o => patientTypeRooms.Exists(p => p.PATIENT_TYPE_ID == o.PatientTypeId && serviceRooms.Where(t => t.ROOM_ID == p.ROOM_ID && t.SERVICE_ID == o.ServiceId).Any())).ToList();
                    }
                }
                //Neu khong co dich vu nao co the chi dinh vao room nay thi chuyen sang room tiep theo
                if (IsNotNullOrEmpty(unassignedList))
                {
                    List<ServiceReqDetail> handlables = new List<ServiceReqDetail>();
                    handlables.AddRange(unassignedList);
                    this.AddHandledServiceToResult(result, serviceReqTypeId, room.ID, room.DEPARTMENT_ID, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, handlables);
                    this.RemoveHandledService(unhandleServices, handlables);
                }
            }
            if (HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE && IsNotNullOrEmpty(unhandleServices))
            {
                errorAssignedList.AddRange(unhandleServices);
            }
            if (HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE)
            {
                if (IsNotNullOrEmpty(errorAssignedList))
                {
                    //Sau khi duyet het room ma van ton tai ServiceReqDetail chua duoc xu ly thi canh bao va throw exception
                    //this.AddMessageAndThrowException(errorAssignedList.Distinct().ToList(), LibraryMessage.Message.Enum.HisServiceReq_KhongTonTaiPhongXuLyDichVuSau);
                    List<string> unhandleServiceNames = errorAssignedList.Select(o => o.ServiceName).Distinct().ToList();
                    string extraMess = string.Join("; ", unhandleServiceNames);
                    messErrors.Add(extraMess);
                    return;
                }
            }
            else
            {
                //Sau khi duyet het room ma van ton tai ServiceReqDetail chua duoc xu ly thi canh bao va throw exception
                this.AddMessageAndThrowException(unhandleServices, LibraryMessage.Message.Enum.HisServiceReq_KhongTonTaiPhongXuLyDichVuSau);
            }
        }

        /// <summary>
        /// Remove cac dich vu da duoc xu ly ra khoi danh sach chua xu ly
        /// </summary>
        /// <param name="unhandleServices"></param>
        /// <param name="handleServices"></param>
        private void RemoveHandledService(List<ServiceReqDetail> unhandleServices, List<ServiceReqDetail> handleServices)
        {
            //remove khoi danh sach chua xu ly
            unhandleServices.RemoveAll(x => handleServices.Where(o => o.ServiceId == x.ServiceId).Any());
        }

        /// Xu ly de bo sung cac service da duoc xu ly vao danh sach ket qua
        private void AddHandledServiceToResult(List<RoomAssignData> result, long serviceReqTypeId, long roomId, long departmentId, long? patientTypeId, long? exeServiceModuleId, bool isAntibioticResistance, string assignedExecuteLoginName, string assignedExecuteUserName, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, string sampleTypeCode, ServiceReqDetail dataToAdd)
        {
            this.AddHandledServiceToResult(result, serviceReqTypeId, roomId, departmentId, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode, new List<ServiceReqDetail>() { dataToAdd });
        }

        /// <summary>
        /// Xu ly de bo sung cac service da duoc xu ly vao danh sach ket qua
        /// </summary>
        /// <param name="result"></param>
        /// <param name="roomId"></param>
        /// <param name="departmentId"></param>
        /// <param name="dataToAdd"></param>
        private void AddHandledServiceToResult(List<RoomAssignData> result, long serviceReqTypeId, long roomId, long departmentId, long? patientTypeId, long? exeServiceModuleId, bool isAntibioticResistance, string assignedExecuteLoginName, string assignedExecuteUserName, long? numOrderBlockId, long? numOrderIssueId, long? numOrder, string sampleTypeCode, List<ServiceReqDetail> dataToAdd)
        {
            RoomAssignData added = null;

            //Neu co cau hinh tach theo doi tuong benh nhan
            if (HisServiceReqCFG.SPLIT_BY_PATIENT_TYPE)
            {
                added = result.Where(o => o.RoomId == roomId
                    && o.PatientTypeId == patientTypeId
                    && o.ServiceReqTypeId == serviceReqTypeId
                    && o.ExeServiceModuleId == exeServiceModuleId
                    && o.IsAntibioticResistance == isAntibioticResistance
                    && o.AssignedExecuteLoginName == assignedExecuteLoginName
                    && o.AssignedExecuteUserName == assignedExecuteUserName
                    && o.SampleTypeCode == sampleTypeCode
                    ).FirstOrDefault();
            }
            else
            {
                added = result.Where(o => o.RoomId == roomId
                    && o.ServiceReqTypeId == serviceReqTypeId
                    && o.ExeServiceModuleId == exeServiceModuleId
                    && o.IsAntibioticResistance == isAntibioticResistance
                    && o.AssignedExecuteLoginName == assignedExecuteLoginName
                    && o.AssignedExecuteUserName == assignedExecuteUserName
                    && o.SampleTypeCode == sampleTypeCode
                    ).FirstOrDefault();
            }

            if (added == null)
            {
                added = new RoomAssignData(serviceReqTypeId, roomId, departmentId, dataToAdd, patientTypeId, exeServiceModuleId, isAntibioticResistance, assignedExecuteLoginName, assignedExecuteUserName, numOrderBlockId, numOrderIssueId, numOrder, sampleTypeCode);
                result.Add(added);
            }
            else if (added.ServiceReqDetails == null)
            {
                added.ServiceReqDetails = dataToAdd;
            }
            else
            {
                added.ServiceReqDetails.AddRange(dataToAdd);
            }
        }

        /// <summary>
        /// Bo sung thong bao trong truong hop co dich vu khong the duoc xu ly
        /// </summary>
        /// <param name="unhandlables"></param>
        private void AddMessageAndThrowException(List<ServiceReqDetail> unhandlables, MOS.LibraryMessage.Message.Enum message)
        {
            if (IsNotNullOrEmpty(unhandlables))
            {
                List<string> unhandleServiceNames = unhandlables.Select(o => o.ServiceName).ToList();
                string extraMess = string.Join("; ", unhandleServiceNames);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, message, extraMess);
                throw new Exception();
            }
        }

        /// <summary>
        /// Lay ra danh sach phong co the xu ly duoc dua vao danh sach service_id va service_req_type_id
        /// </summary>
        /// <param name="serviceIds"></param>
        /// <param name="serviceReqTypeId"></param>
        /// <returns></returns>
        private void GetProcessRoom(List<ServiceReqDetail> unhandleServices, long serviceReqTypeId, ref List<V_HIS_SERVICE_ROOM> assigneRooms, ref List<V_HIS_SERVICE_ROOM> unassigneRooms, ref List<string> messErrors, ref List<HIS_PATIENT_TYPE_ROOM> patientTypeRooms)
        {
            List<long> serviceIds = unhandleServices.Where(o => o.ServiceId > 0).Select(o => o.ServiceId).ToList();
            List<long> PatientTypeIds = unhandleServices.Where(o => o.PatientTypeId > 0).Select(o => o.PatientTypeId).ToList();
            List<long> lstRoomId = new List<long>();
            if (HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE)
            {
                HisPatientTypeRoomFilterQuery filter = new HisPatientTypeRoomFilterQuery();
                filter.PATIENT_TYPE_IDs = PatientTypeIds;
                filter.ROOM_IDs = this.roomIds;
                patientTypeRooms = new HisPatientTypeRoomGet().Get(filter);
                if (IsNotNullOrEmpty(patientTypeRooms))
                {
                    lstRoomId = patientTypeRooms.Select(o => o.ROOM_ID).Distinct().ToList();
                }
            }
            else
            {
                lstRoomId = this.roomIds;
            }
            //Lay ra danh sach "room" co the thuc hien cac service
            List<V_HIS_SERVICE_ROOM> assignes = null;
            List<V_HIS_SERVICE_ROOM> unassignes = null;

            if (IsNotNullOrEmpty(HisRoomCFG.DATA) && IsNotNullOrEmpty(this.vServiceRooms) && IsNotNullOrEmpty(serviceIds))
            {
                long? roomTypeId = this.GetProperRoomTypeId(serviceReqTypeId);

                List<long> allowedRoomIds = HisRoomCFG.DATA
                    .Where(o => o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                        && (IsNotNullOrEmpty(lstRoomId) && lstRoomId.Contains(o.ID))
                        && (!roomTypeId.HasValue || roomTypeId.Value == o.ROOM_TYPE_ID)
                        && this.IsActiveDepartment(o.DEPARTMENT_ID)
                        && this.IsAllowTime(o)
                        && this.IsAllowExecuteRoom(o.ID)
                        && this.IsNotPauseAssign(o.ID)
                    ).Select(o => o.ID).ToList();

                //Duyet theo tung dich vu de xem co dich vu nao duoc set uu tien hay khong                    
                foreach (var serviceId in serviceIds)
                {
                    var sRooms = this.vServiceRooms.Where(o => o.SERVICE_ID == serviceId && allowedRoomIds.Contains(o.ROOM_ID)).ToList();
                    if (!IsNotNullOrEmpty(sRooms))
                    {
                        continue;
                    }

                    //Khong lay uu tien danh cho xu ly dich vu duoc client chi dinh phong xu ly
                    if (assignes == null) assignes = new List<V_HIS_SERVICE_ROOM>();
                    assignes.AddRange(sRooms);

                    //Neu co phong duoc uu tien thi chi lay nhung phong uu tien dung cho dich vu tu dong 
                    if (sRooms.Any(a => a.IS_PRIORITY.HasValue && a.IS_PRIORITY.Value == Constant.IS_TRUE))
                    {
                        sRooms = sRooms.Where(o => o.IS_PRIORITY.HasValue && o.IS_PRIORITY.Value == Constant.IS_TRUE).ToList();
                    }
                    if (unassignes == null) unassignes = new List<V_HIS_SERVICE_ROOM>();
                    unassignes.AddRange(sRooms);
                }
            }

            if (HisServiceReqCFG.ASSIGN_ROOM_BY_PATIENT_TYPE)
            {
                if (!IsNotNullOrEmpty(unassignes))
                {
                    List<string> unhandleServiceNames = unhandleServices.Select(o => o.ServiceName).ToList();
                    string extraMess = string.Join("; ", unhandleServiceNames);

                    //string mess = string.Format("Không có phòng xử lý tương ứng với các dịch vụ sau: {0}. Vui lòng xem lại cấu hình phòng xử lý hoặc liên hệ quản trị để được hỗ trợ", extraMess);
                    messErrors.Add(extraMess);
                    return;
                }
            }
            else if (!IsNotNullOrEmpty(unassignes))
            {
                List<string> unhandleServiceNames = unhandleServices.Select(o => o.ServiceName).ToList();
                string extraMess = string.Join("; ", unhandleServiceNames);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongTonTaiPhongXuLyDichVuSau, extraMess);
                throw new Exception();
            }

            assigneRooms = assignes;
            unassigneRooms = unassignes;
        }

        /// <summary>
        /// Lay loai phong xu ly tuong ung voi loai dich vu
        /// </summary>
        /// <param name="serviceTypeId"></param>
        /// <returns></returns>
        private long? GetProperRoomTypeId(long serviceReqTypeId)
        {
            if (SERVICE_REQ_TYPE__ROOM_TYPE.ContainsKey(serviceReqTypeId))
            {
                return SERVICE_REQ_TYPE__ROOM_TYPE[serviceReqTypeId];
            }
            return null;
        }

        private bool IsActiveDepartment(long departmentId)
        {
            return HisDepartmentCFG.DATA != null && HisDepartmentCFG.DATA.Exists(t => t.ID == departmentId && t.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE);
        }

        private bool IsAllowTime(V_HIS_ROOM room)
        {
            try
            {
                if (room.IS_RESTRICT_TIME == Constant.IS_TRUE)
                {
                    List<V_HIS_ROOM_TIME> roomTimes = HisRoomTimeCFG.DATA != null ? HisRoomTimeCFG.DATA.Where(t => t.ROOM_ID == room.ID).ToList() : null;
                    if (IsNotNullOrEmpty(roomTimes))
                    {
                        foreach (long instructionTime in this.intructionTimes)
                        {
                            DateTime dt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(instructionTime).Value;
                            int day = (int)dt.DayOfWeek;
                            int time = Convert.ToInt32(dt.ToString("HHmmss"));
                            if (!roomTimes.Exists(e => e.DAY == (day + 1) && time >= Convert.ToInt32(e.FROM_TIME) && time <= Convert.ToInt32(e.TO_TIME)))
                            {
                                return false;
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsAllowExecuteRoom(long roomId)
        {
            if (this.reqRoom.IS_RESTRICT_EXECUTE_ROOM == Constant.IS_TRUE)
            {
                List<V_HIS_EXRO_ROOM> exroRooms = HisExroRoomCFG.DATA != null ? HisExroRoomCFG.DATA.Where(t => t.ROOM_ID == this.reqRoomId && (t.EXECUTE_ROOM_ROOM_ID == roomId || t.BED_ROOM_ROOM_ID == roomId) && t.IS_ALLOW_REQUEST == Constant.IS_TRUE).ToList() : null;
                return exroRooms != null && exroRooms.Count > 0;
            }
            else
            {
                return true;
            }
        }

        private bool IsNotPauseAssign(long roomId)
        {
            V_HIS_EXECUTE_ROOM executeRoom = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.Where(t => t.ROOM_ID == roomId).FirstOrDefault() : null;
            return executeRoom == null || executeRoom.IS_PAUSE_ENCLITIC != Constant.IS_TRUE;
        }
    }
}
