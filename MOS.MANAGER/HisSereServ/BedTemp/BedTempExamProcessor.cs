using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Ke cong kham thay tien giuong theo BB 2885 muc 1, 2 (muc B.3.0.4).
    /// Dung khi dot dieu tri <= 4 gio (T = 0) hoac benh nhan vao thang khoa cap cuu duoi 4 gio.
    ///
    /// Dong cong kham duoc danh dau IS_AUTO_BED_FEE_EXAM = 1 tren phan mo rong
    /// de nghiep vu mo lai ho so xet lai duoc (muc B.3.1.5)
    /// </summary>
    class BedTempExamProcessor : BusinessBase
    {
        private HisServiceReqCreate hisServiceReqCreate;
        private HisSereServCreate hisSereServCreate;
        private HisSereServExtCreate hisSereServExtCreate;

        internal BedTempExamProcessor()
            : base()
        {
            this.Init();
        }

        internal BedTempExamProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqCreate = new HisServiceReqCreate(param);
            this.hisSereServCreate = new HisSereServCreate(param);
            this.hisSereServExtCreate = new HisSereServExtCreate(param);
        }

        /// <summary>
        /// Ke 1 cong kham cho khoa chi dinh.
        /// Tra ve true neu ke thanh cong hoac khong can ke; false neu ke that bai
        /// </summary>
        /// <param name="treatment">Ho so dieu tri</param>
        /// <param name="departmentId">Khoa duoc ke cong kham (khoa dau tien cua dot, hoac khoa cap cuu)</param>
        /// <param name="instructionTime">Gio y lenh = gio vao dieu tri noi tru</param>
        /// <param name="result">Ket qua de ghi canh bao</param>
        internal bool Run(HIS_TREATMENT treatment, long departmentId, long instructionTime, BedTempAllocateResult result)
        {
            try
            {
                string examServiceCode = HisSereServCFG.BED_TEMP_EXAM_SERVICE_CODE;
                if (string.IsNullOrWhiteSpace(examServiceCode))
                {
                    result.MissingExamServiceConfig = true;
                    result.AddWarning("Chua cau hinh dich vu kham dung thay tien giuong");
                    return true;
                }

                V_HIS_SERVICE examService = HisServiceCFG.DATA_VIEW != null
                    ? HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.SERVICE_CODE == examServiceCode)
                    : null;
                if (examService == null)
                {
                    result.MissingExamServiceConfig = true;
                    result.AddWarning(string.Format("Khong tim thay dich vu kham co ma {0} trong danh muc", examServiceCode));
                    return true;
                }

                //Doi tuong thanh toan dang ap dung tai thoi diem y lenh
                List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet(param).GetByTreatmentId(treatment.ID);
                HIS_PATIENT_TYPE_ALTER pta = new HisPatientTypeAlterGet(param).GetApplied(treatment.ID, instructionTime, ptas);
                if (pta == null)
                {
                    result.AddWarning("Khong xac dinh duoc doi tuong thanh toan de ke cong kham thay tien giuong");
                    return true;
                }

                //Phong lam viec cua khoa duoc ke cong kham
                long? roomId = this.GetRoomId(departmentId);
                if (!roomId.HasValue)
                {
                    result.AddWarning(string.Format("Khoa duoc ke cong kham (ma {0}) khong co phong lam viec", departmentId));
                    return true;
                }

                HIS_SERVICE_REQ serviceReq = this.MakeServiceReq(treatment, pta, departmentId, roomId.Value, instructionTime);
                if (!this.hisServiceReqCreate.CreateList(new List<HIS_SERVICE_REQ>() { serviceReq }, treatment))
                {
                    LogSystem.Warn("Tao y lenh cong kham thay tien giuong that bai");
                    return false;
                }

                HIS_SERE_SERV sereServ = new HIS_SERE_SERV();
                sereServ.SERVICE_ID = examService.ID;
                sereServ.AMOUNT = 1;
                sereServ.PATIENT_TYPE_ID = pta.PATIENT_TYPE_ID;
                sereServ.SERVICE_REQ_ID = serviceReq.ID;

                HisSereServUtil.SetTdl(sereServ, serviceReq);

                HisSereServSetPrice priceAdder = new HisSereServSetPrice(param, treatment, null, null);
                if (!priceAdder.AddPrice(sereServ, sereServ.TDL_INTRUCTION_TIME, sereServ.TDL_EXECUTE_BRANCH_ID,
                    sereServ.TDL_REQUEST_ROOM_ID, sereServ.TDL_REQUEST_DEPARTMENT_ID, sereServ.TDL_EXECUTE_ROOM_ID))
                {
                    LogSystem.Warn("Tinh gia cong kham thay tien giuong that bai");
                    return false;
                }

                if (!this.hisSereServCreate.CreateList(new List<HIS_SERE_SERV>() { sereServ },
                    new List<HIS_SERVICE_REQ>() { serviceReq }, false))
                {
                    LogSystem.Warn("Tao dong dich vu cong kham thay tien giuong that bai");
                    return false;
                }

                //Danh dau la cong kham tu ke de nghiep vu mo lai ho so xet lai duoc
                HIS_SERE_SERV_EXT ext = new HIS_SERE_SERV_EXT();
                ext.SERE_SERV_ID = sereServ.ID;
                ext.IS_AUTO_BED_FEE_EXAM = Constant.IS_TRUE;
                ext.BED_CALC_NOTE = "Cong kham do he thong ke thay tien giuong (dot dieu tri duoi 4 gio)";
                ext.TDL_TREATMENT_ID = treatment.ID;
                ext.TDL_SERVICE_REQ_ID = serviceReq.ID;

                if (!this.hisSereServExtCreate.Create(ext))
                {
                    LogSystem.Warn("Danh dau cong kham tu ke that bai");
                    return false;
                }

                result.ExamServiceAction = string.Format("Da ke cong kham {0}", examService.SERVICE_NAME);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Lay mot phong lam viec cua khoa de lam phong chi dinh / thuc hien cong kham
        /// </summary>
        private long? GetRoomId(long departmentId)
        {
            if (HisRoomCFG.DATA == null)
            {
                return null;
            }

            V_HIS_ROOM room = HisRoomCFG.DATA
                .Where(o => o.DEPARTMENT_ID == departmentId)
                .OrderBy(o => o.ID)
                .FirstOrDefault();

            return room != null ? (long?)room.ID : null;
        }

        private HIS_SERVICE_REQ MakeServiceReq(HIS_TREATMENT treatment, HIS_PATIENT_TYPE_ALTER pta,
            long departmentId, long roomId, long instructionTime)
        {
            HIS_SERVICE_REQ serviceReq = new HIS_SERVICE_REQ();
            serviceReq.REQUEST_ROOM_ID = roomId;
            serviceReq.REQUEST_DEPARTMENT_ID = departmentId;
            serviceReq.EXECUTE_ROOM_ID = roomId;
            serviceReq.EXECUTE_DEPARTMENT_ID = departmentId;
            serviceReq.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
            serviceReq.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
            serviceReq.INTRUCTION_TIME = instructionTime;
            serviceReq.TREATMENT_ID = treatment.ID;
            serviceReq.TDL_PATIENT_ID = treatment.PATIENT_ID;
            serviceReq.TREATMENT_TYPE_ID = pta.TREATMENT_TYPE_ID;
            serviceReq.TDL_KSK_CONTRACT_ID = pta.KSK_CONTRACT_ID;

            //ICD lay mac dinh trong ho so
            serviceReq.ICD_CODE = treatment.ICD_CODE;
            serviceReq.ICD_NAME = treatment.ICD_NAME;
            serviceReq.ICD_TEXT = treatment.ICD_TEXT;
            serviceReq.ICD_CAUSE_CODE = treatment.ICD_CAUSE_CODE;
            serviceReq.ICD_CAUSE_NAME = treatment.ICD_CAUSE_NAME;

            //Ho so chua co cong kham nao nen day la cong kham chinh
            serviceReq.IS_MAIN_EXAM = Constant.IS_TRUE;

            HIS_SERVICE_TYPE examType = HisServiceTypeCFG.DATA != null
                ? HisServiceTypeCFG.DATA.FirstOrDefault(o => o.ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH)
                : null;
            if (examType != null)
            {
                serviceReq.EXE_SERVICE_MODULE_ID = examType.EXE_SERVICE_MODULE_ID;
            }

            return serviceReq;
        }

        /// <summary>
        /// Hoan tac theo thu tu NGUOC voi luc tao
        /// </summary>
        internal void RollbackData()
        {
            if (IsNotNull(this.hisSereServExtCreate))
            {
                this.hisSereServExtCreate.RollbackData();
            }
            if (IsNotNull(this.hisSereServCreate))
            {
                this.hisSereServCreate.RollbackData();
            }
            if (IsNotNull(this.hisServiceReqCreate))
            {
                this.hisServiceReqCreate.RollbackData();
            }
        }
    }
}
