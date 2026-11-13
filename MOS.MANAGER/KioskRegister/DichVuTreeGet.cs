using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartment;
using MOS.MANAGER.HisPatientType;
using MOS.MANAGER.HisPatientTypeRoom;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.HisRoomGroup;
using MOS.MANAGER.HisServicePaty;
using MOS.MANAGER.HisServiceRoom;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.KioskRegister
{
    class DichVuTreeGet : BusinessBase
    {
        public DichVuTreeGet()
            : base()
        {

        }

        public DichVuTreeGet(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>> Get()
        {
            List<V_HIS_SERVICE_PATY> lstHisServicePaty = null;
            try
            {
                List<TDO.KIOSKLOAIKHAM> data = new List<TDO.KIOSKLOAIKHAM>();
                TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>> result = new TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>>();

                List<HIS_PATIENT_TYPE> lstHisPatientType = HisPatientTypeCFG.DATA.Where(o => o.IS_ACTIVE == Constant.IS_TRUE && (o.ID == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT || o.ID == HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE || (o.IS_NOT_USE_FOR_PATIENT != Constant.IS_TRUE && o.IS_NOT_FOR_KIOSK != Constant.IS_TRUE && o.IS_NOT_USE_FOR_PAYMENT != Constant.IS_TRUE))).ToList();

                if (lstHisPatientType != null && lstHisPatientType.Count > 0)
                {
                    long dateTimeNow = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).Value;
                    lstHisServicePaty = HisServicePatyCFG.DATA.Where(o => o.IS_ACTIVE == Constant.IS_TRUE && o.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH && lstHisPatientType.Any(p => p.ID == o.PATIENT_TYPE_ID) && (!o.TO_TIME.HasValue || !o.TREATMENT_TO_TIME.HasValue || (o.TO_TIME.HasValue && o.TO_TIME >= dateTimeNow) || (o.TREATMENT_TO_TIME.HasValue && o.TREATMENT_TO_TIME >= dateTimeNow))).ToList();

                    List<V_HIS_SERVICE> serviceDatas = HisServiceCFG.DATA_VIEW.Where(o => o.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH
                    && o.IS_ACTIVE == Constant.IS_TRUE
                    && o.IS_LEAF == Constant.IS_TRUE).ToList();

                    List<V_HIS_ROOM> lstHisRoom = HisRoomCFG.DATA.Where(o => o.IS_ACTIVE == Constant.IS_TRUE && o.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL && o.IS_USE_KIOSK == Constant.IS_TRUE && o.IS_EXAM == Constant.IS_TRUE).ToList();

                    List<HIS_PATIENT_TYPE_ROOM> lstHisPatientTypeRoom = new List<HIS_PATIENT_TYPE_ROOM>();
                    lstHisPatientTypeRoom = GetHisPatientTypeRoom(lstHisPatientType);

                    List<V_HIS_SERVICE_ROOM> lstHisServiceRoom = new List<V_HIS_SERVICE_ROOM>();
                    if (IsNotNullOrEmpty(lstHisServicePaty))
                        lstHisServiceRoom = HisServiceRoomCFG.DATA_VIEW.Where(o => serviceDatas.Any(s => s.ID == o.SERVICE_ID) && lstHisRoom.Any(s => s.ID == o.ROOM_ID) && lstHisServicePaty.Any(s => s.SERVICE_ID == o.SERVICE_ID)).ToList();
                    else
                        lstHisServiceRoom = HisServiceRoomCFG.DATA_VIEW.Where(o => serviceDatas.Any(s => s.ID == o.SERVICE_ID) && lstHisRoom.Any(s => s.ID == o.ROOM_ID)).ToList();

                    List<HIS_ROOM_GROUP> lstHisRoomGroup = GetNhomPhongKham();

                    data = MakeThongTin(lstHisPatientType, lstHisServicePaty, lstHisServiceRoom, lstHisRoomGroup, lstHisRoom, lstHisPatientTypeRoom);
                }

                if (IsNotNull(data))
                {
                    result.code = "000";
                    result.message = "success";
                    result.data = data;
                }
                else
                {
                    result = new TDO.KioskResultTDO<List<TDO.KIOSKLOAIKHAM>>();
                    result.code = "404";
                    result.message = "Không tìm thấy";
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

        //Lay danh sach phong kham
        private List<HIS_PATIENT_TYPE_ROOM> GetHisPatientTypeRoom(List<HIS_PATIENT_TYPE> lstPatientType)
        {
            List<HIS_PATIENT_TYPE_ROOM> data = new List<HIS_PATIENT_TYPE_ROOM>();
            try
            {
                if (lstPatientType != null && lstPatientType.Count > 0)
                {
                    HisPatientTypeRoomFilterQuery filter = new HisPatientTypeRoomFilterQuery();
                    filter.IS_ACTIVE = 1;
                    data = new HisPatientTypeRoomGet(param).Get(filter);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return data;
        }

        private List<HIS_ROOM_GROUP> GetNhomPhongKham()
        {
            List<HIS_ROOM_GROUP> data = new List<HIS_ROOM_GROUP>();
            try
            {
                HisRoomGroupFilterQuery filter = new HisRoomGroupFilterQuery();
                filter.IS_ACTIVE = 1;

                data = new HisRoomGroupGet(param).Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return data;
        }

        private List<TDO.KIOSKLOAIKHAM> MakeThongTin(List<HIS_PATIENT_TYPE> lstHisPatientType, List<V_HIS_SERVICE_PATY> lstHisServicePaty, List<V_HIS_SERVICE_ROOM> lstHisServiceRoom, List<HIS_ROOM_GROUP> lstHisRoomGroup, List<V_HIS_ROOM> lstHisRoom, List<HIS_PATIENT_TYPE_ROOM> lstHisPatientTypeRoom)
        {
            List<V_HIS_SERVICE_ROOM> lstHisServiceRoomDe = null;
            List<TDO.KIOSKLOAIKHAM> lstLoaiKham = new List<TDO.KIOSKLOAIKHAM>();
            List<V_HIS_SERVICE_PATY> lstDanhSachDonGiaDichVu = new List<V_HIS_SERVICE_PATY>();
            try
            {
                if (lstHisPatientType != null && lstHisPatientType.Count > 0)
                {
                    foreach (var item in lstHisPatientType)
                    {
                        TDO.KIOSKLOAIKHAM loaiKham = new TDO.KIOSKLOAIKHAM();
                        loaiKham.ID_LOAI_KHAM = item.PATIENT_TYPE_CODE.ToString();
                        loaiKham.TEN_LOAI_KHAM = item.PATIENT_TYPE_NAME;

                        if (lstHisServicePaty != null && lstHisServicePaty.Count > 0)
                        {
                            lstDanhSachDonGiaDichVu = lstHisServicePaty.Where(o => o.PATIENT_TYPE_ID == item.ID).ToList();
                            V_HIS_SERVICE_PATY service = lstDanhSachDonGiaDichVu.OrderByDescending(o => o.ID).FirstOrDefault();
                            loaiKham.DON_GIA_LOAI_KHAM = IsNotNull(service) ? service.PRICE : 0;
                        }
                        loaiKham.KHOA = new List<TDO.KIOSKKHOA>();
                        if (IsNotNullOrEmpty(lstHisRoom))
                        {
                            List<long> lstDepartmentId = lstHisRoom.Select(o => o.DEPARTMENT_ID).Distinct().ToList();
                            foreach (var de in lstDepartmentId)
                            {
                                //Lay danh sach ID phong  trong khoa va doi tuong
                                List<long> lstRoomID = lstHisRoom.Where(o => o.DEPARTMENT_ID == de).Select(o => o.ID).Distinct().ToList();
                                if (IsNotNullOrEmpty(lstHisPatientTypeRoom))
                                {
                                    //lay nhung phong khong duoc thiet lap doi tuong va nhung phong duoc thiet lap va co 
                                    lstRoomID = lstRoomID.Where(x => !lstHisPatientTypeRoom.Any(a => a.ROOM_ID == x) || (lstHisPatientTypeRoom.Any(a => a.ROOM_ID == x) && lstHisPatientTypeRoom.Any(a => a.ROOM_ID == x && a.PATIENT_TYPE_ID == item.ID))).ToList();
                                }
                                //lay thong tin khoa theo phong bat ky
                                V_HIS_ROOM room = lstHisRoom.Where(o => o.DEPARTMENT_ID == de).FirstOrDefault();
                                lstHisServiceRoomDe = new List<V_HIS_SERVICE_ROOM>();
                                lstHisServiceRoomDe = lstHisServiceRoom.Where(o => o.DEPARTMENT_ID == de && lstRoomID.Contains(o.ROOM_ID)).ToList();
                                if (IsNotNullOrEmpty(lstHisServiceRoomDe))
                                {
                                    List<long> lstServiceID = lstHisServiceRoomDe.Select(o => o.SERVICE_ID).ToList();
                                    List<V_HIS_SERVICE_PATY> lstServicePaty = lstDanhSachDonGiaDichVu.Where(o => lstServiceID.Contains(o.SERVICE_ID) && o.PRICE > 0).ToList();
                                    if (IsNotNullOrEmpty(lstServicePaty))
                                    {
                                        TDO.KIOSKKHOA kh = new TDO.KIOSKKHOA();
                                        kh.ID_KHOA = room.DEPARTMENT_CODE;
                                        kh.MA_KHOA = room.DEPARTMENT_CODE;
                                        kh.TEN_KHOA = room.DEPARTMENT_NAME;
                                        kh.MA_KHU_VUC = room.BRANCH_CODE;
                                        kh.TEN_KHU_VUC = room.BRANCH_NAME;
                                        kh.PHONG_KHAM = new List<TDO.KIOSKPHONGKHAM>();
                                        //danh sach phong trong khoa
                                        foreach (var roomID in lstRoomID)
                                        {
                                            V_HIS_ROOM roomInDe = lstHisRoom.Where(o => o.ID == roomID).FirstOrDefault();
                                            if (IsNotNull(roomInDe))
                                            {
                                                TDO.KIOSKPHONGKHAM pk = new TDO.KIOSKPHONGKHAM();
                                                pk.ID_LOAI_KHAM = item.PATIENT_TYPE_CODE;
                                                pk.ID_PHONG_KHAM = roomInDe.ROOM_CODE;
                                                pk.MA_KHOA = room.DEPARTMENT_CODE;
                                                pk.TEN_PHONG_KHAM = roomInDe.ROOM_NAME;
                                                if (IsNotNullOrEmpty(lstHisRoomGroup))
                                                {
                                                    HIS_ROOM_GROUP group = new HIS_ROOM_GROUP();
                                                    group = lstHisRoomGroup.Where(o => o.ID == roomInDe.ROOM_GROUP_ID).FirstOrDefault();
                                                    pk.MA_NHOM_PHONG_KHAM = group != null ? group.ROOM_GROUP_CODE : null;
                                                    pk.ID_NHOM_PHONG_KHAM = group != null ? group.ROOM_GROUP_CODE : null;
                                                    pk.TEN_NHOM_PHONG_KHAM = group != null ? group.ROOM_GROUP_NAME : null;
                                                }
                                                List<V_HIS_SERVICE_ROOM> lstServiceInRoom = lstHisServiceRoomDe.Where(o => o.ROOM_ID == roomID).ToList();
                                                //lay danh sach dich vu trong cac phong thuoc khoa
                                                if (IsNotNullOrEmpty(lstServiceInRoom))
                                                {
                                                    pk.DICH_VU = new List<TDO.KIOSKDICHVU>();
                                                    foreach (var sroom in lstServiceInRoom)
                                                    {
                                                        V_HIS_SERVICE_PATY service = new V_HIS_SERVICE_PATY();
                                                        service = lstServicePaty.Where(o => o.SERVICE_ID == sroom.SERVICE_ID).FirstOrDefault();
                                                        if (service != null && service.PRICE > 0)
                                                        {
                                                            TDO.KIOSKDICHVU dv = new TDO.KIOSKDICHVU();
                                                            dv.MA_DICH_VU = service.SERVICE_CODE;
                                                            dv.TEN_DICH_VU = service.SERVICE_NAME;
                                                            dv.DON_GIA_BHYT = item.ID == 1 && service != null ? service.PRICE : 0;
                                                            dv.DON_GIA_PHONG_KHAM = item.ID != 1 && service != null ? service.PRICE : 0;
                                                            dv.DON_GIA_THU_THEM = 0;
                                                            pk.DICH_VU.Add(dv);
                                                        }
                                                    }
                                                    if (IsNotNullOrEmpty(pk.DICH_VU)) kh.PHONG_KHAM.Add(pk);
                                                }
                                            }
                                        }
                                        if (IsNotNullOrEmpty(kh.PHONG_KHAM)) loaiKham.KHOA.Add(kh);
                                    }

                                }
                            }
                        }
                        lstLoaiKham.Add(loaiKham);

                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return lstLoaiKham;
        }
    }
}
