using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Exam
{
    class HisServiceReqExamCheck : BusinessBase
    {
        internal HisServiceReqExamCheck()
            : base()
        {

        }

        internal HisServiceReqExamCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        internal bool IsNotExceedLimit(List<RoomAssignData> data, long treatmentId, long treatmentTypeId, long instructionTime)
        {
            List<long> examRoomIds = IsNotNullOrEmpty(data) ? data
                .Where(o => o.ServiceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                .Select(o => o.RoomId).ToList() : null;
            return this.IsNotExceedLimit(examRoomIds, treatmentId, treatmentTypeId, instructionTime);
        }

        internal bool IsNotExceedLimit(List<HIS_SERVICE_REQ> data, long treatmentId, long treatmentTypeId, long instructionTime)
        {
            List<long> examRoomIds = IsNotNullOrEmpty(data) ? data
                .Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                .Select(o => o.EXECUTE_ROOM_ID).ToList() : null;
            return this.IsNotExceedLimit(examRoomIds, treatmentId, treatmentTypeId, instructionTime);
        }

        internal bool IsNotExceedLimit(long roomId, long treatmentId, long treatmentTypeId, long instructionTime)
        {
            return this.IsNotExceedLimit(new List<long>() { roomId }, treatmentId, treatmentTypeId, instructionTime);
        }

        internal bool IsNotExceedLimit(List<long> examRoomIds, long treatmentId, long treatmentTypeId, long instructionTime)
        {
            try
            {
                //Chi kiem tra neu co cau hinh kiem tra gioi han va doi tuong BN la kham
                if (HisServiceReqCFG.CHECK_EXAM_ROOM_LIMIT
                    && treatmentTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                    && IsNotNullOrEmpty(examRoomIds))
                {
                    foreach (long roomId in examRoomIds)
                    {
                        V_HIS_EXECUTE_ROOM room = HisExecuteRoomCFG.DATA.Where(o => o.ROOM_ID == roomId).FirstOrDefault();

                        if (room != null && room.MAX_REQUEST_BY_DAY.HasValue)
                        {
                            string sql = "SELECT COUNT(1) FROM "
                                + "(SELECT DISTINCT TREATMENT_ID "
                                + " FROM HIS_SERVICE_REQ REQ "
                                + " WHERE EXECUTE_ROOM_ID = :param1 "
                                + " AND INTRUCTION_DATE = :param2 "
                                + " AND TREATMENT_TYPE_ID = :param4 "
                                + " AND TREATMENT_ID <> :param5)";
                            long? startTime = Inventec.Common.DateTime.Get.StartDay(instructionTime);
                            long number = DAOWorker.SqlDAO.GetSqlSingle<long>(sql, roomId, startTime.Value, IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM, treatmentId);
                        
                            if (room.MAX_REQUEST_BY_DAY.Value <= number)
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_PhongKhamVuotQuaSoLuongKhamTrongNgay, room.EXECUTE_ROOM_NAME, room.MAX_REQUEST_BY_DAY.Value.ToString());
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

        /// <summary>
        /// Kiem tra cac dich vu duoc danh dau "Chan nhap vien" da hoan thanh hay chua,
        /// truoc khi ghi nhan xu tri nhap vien tai nghiep vu xu ly kham.
        /// Chi ap dung khi ho so o dien dieu tri "Kham" va co bat cau hinh
        /// MOS.HIS_TREATMENT.MUST_FINISH_SERVICE_FOR_HOSPITALIZE
        /// </summary>
        /// <param name="data"></param>
        /// <param name="serviceReq">phieu kham dang xu tri</param>
        /// <param name="treatment"></param>
        /// <returns></returns>
        internal bool IsFinishedServiceForHospitalize(HisServiceReqExamUpdateSDO data, HIS_SERVICE_REQ serviceReq, HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                //Chi kiem tra khi co thong tin xu tri nhap vien va ho so dang o dien dieu tri "Kham"
                if (data == null || data.HospitalizeSDO == null || serviceReq == null || treatment == null
                    || treatment.TDL_TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM)
                {
                    return true;
                }

                //Khac 1 thi bo qua hoan toan buoc kiem tra nay
                if (!HisTreatmentCFG.MUST_FINISH_SERVICE_FOR_HOSPITALIZE)
                {
                    return true;
                }

                //Danh muc dich vu co co "Chan nhap vien" = bat. Neu rong thi khong truy van them
                List<V_HIS_SERVICE> blockServices = HisServiceCFG.BLOCK_HOSPITALIZE_DATA_VIEW;
                if (!IsNotNullOrEmpty(blockServices))
                {
                    return true;
                }

                //Cac y lenh duoc chi dinh tu chinh phieu kham dang xu tri.
                //Loai y lenh danh dau khong thuc hien (HAS_EXECUTE), y lenh da huy/xoa (mac dinh cua Get)
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.PARENT_ID = serviceReq.ID;
                filter.HAS_EXECUTE = true;
                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);

                //Loai y lenh da o trang thai Hoan thanh
                List<long> checkingReqIds = IsNotNullOrEmpty(serviceReqs) ? serviceReqs
                    .Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                    .Select(o => o.ID)
                    .ToList() : null;
                if (!IsNotNullOrEmpty(checkingReqIds))
                {
                    return true;
                }

                //Doi chieu dich vu trong cac y lenh con lai voi danh muc dich vu "Chan nhap vien".
                //Co "Chan nhap vien" duoc uu tien hon co "Khong bat buoc hoan thanh"
                //nen khong loai tru theo IS_NOT_REQUIRED_COMPLETE
                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqIdsAndHasExecute(checkingReqIds);
                List<long> blockServiceIds = blockServices.Select(o => o.ID).ToList();
                List<long> violatedServiceIds = IsNotNullOrEmpty(sereServs) ? sereServs
                    //Loai o MUC TUNG DICH VU (doc lap voi co cua y lenh), du 3 kenh mien tru:
                    //1. Da huy/xoa: IS_DELETE = 1 hoac SERVICE_REQ_ID = NULL
                    //   -> da bi loai duoi DB boi HisSereServSO_Full.Init() (IS_INCLUDE_DELETED mac dinh false)
                    //2. Da danh dau khong thuc hien: IS_NO_EXECUTE = 1
                    //   -> da bi loai duoi DB boi GetByServiceReqIdsAndHasExecute (filter HAS_EXECUTE)
                    //3. Phong thuc hien da "Xac nhan khong thuc hien": IS_CONFIRM_NO_EXCUTE = 1
                    //4. Bac sy chi dinh da "Dong y cho phep khong thuc hien": IS_ACCEPTING_NO_EXECUTE = 1
                    //   (api/HisSereServ/AcceptNoExecute - day la thao tac thuc te tai phong kham,
                    //    IS_NO_EXECUTE chi duoc chot sau do tai buoc bang ke/thanh toan)
                    //   -> ca 2 co deu chua co field o tang filter nen loc tai day
                    .Where(o => o.IS_CONFIRM_NO_EXCUTE != MOS.UTILITY.Constant.IS_TRUE
                        && o.IS_ACCEPTING_NO_EXECUTE != MOS.UTILITY.Constant.IS_TRUE)
                    .Where(o => blockServiceIds.Contains(o.SERVICE_ID))
                    .Select(o => o.SERVICE_ID)
                    .Distinct()
                    .ToList() : null;

                if (IsNotNullOrEmpty(violatedServiceIds))
                {
                    string serviceNames = string.Join(", ", blockServices
                        .Where(o => violatedServiceIds.Contains(o.ID))
                        .Select(o => string.Format("{0} - {1}", o.SERVICE_CODE, o.SERVICE_NAME))
                        .Distinct()
                        .ToList());
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_CacDichVuChanNhapVienChuaHoanThanh, serviceNames);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsAllowedUser()
        {
            bool valid = true;
            try
            {
                if (HisServiceReqCFG.EXAM_USER_MUST_HAS_DIPLOMA)
                {
                    HIS_EMPLOYEE employee = HisEmployeeUtil.GetEmployee();
                    if (employee == null || string.IsNullOrWhiteSpace(employee.DIPLOMA))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanKhongCoThongTinChungChiHanhNghe);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
