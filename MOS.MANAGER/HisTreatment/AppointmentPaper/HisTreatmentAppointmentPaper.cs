using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq;
using MOS.UTILITY;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.AppointmentPaper
{
    /// <summary>
    /// TN-439: Rang buoc chi 1 giay hen trong 1 dot kham (MOS.HIS_TREATMENT.APPOINTMENT.ONLY_ONE_PER_TREATMENT).
    /// - "Phong da hen" cua ho so:
    ///   + phong thuc hien cua y lenh kham chua xoa dang co ngay hen (HIS_SERVICE_REQ.APPOINTMENT_TIME);
    ///   + khong co y lenh nhu vay ma ho so co ngay hen (HIS_TREATMENT.APPOINTMENT_TIME) thi la phong ket thuc (END_ROOM_ID);
    ///   + con lai: ho so chua hen.
    /// - So giay hen (HIS_TREATMENT.APPOINTMENT_PAPER_CODE) cap qua PKG_TREATMENT_APPT_PAPER_CODE.PRO_GET,
    ///   moi ho so toi da mot so; MOS tu ghi so vao ho so trong giao dich luu cua minh.
    /// </summary>
    class HisTreatmentAppointmentPaper : BusinessBase
    {
        internal HisTreatmentAppointmentPaper()
            : base()
        {
        }

        internal HisTreatmentAppointmentPaper(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Y lenh kham chua xoa dang co ngay hen cua ho so (lay y lenh tao som nhat neu co nhieu)
        /// </summary>
        internal static HIS_SERVICE_REQ GetAppointedExam(List<HIS_SERVICE_REQ> serviceReqs)
        {
            if (serviceReqs == null)
            {
                return null;
            }
            return serviceReqs
                .Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH
                    && o.IS_DELETE != Constant.IS_TRUE
                    && o.APPOINTMENT_TIME.HasValue)
                .OrderBy(o => o.ID)
                .FirstOrDefault();
        }

        /// <summary>
        /// Phong da hen cua ho so. Tra ve null neu ho so chua hen.
        /// </summary>
        internal static long? GetAppointedRoomId(HIS_TREATMENT treatment, List<HIS_SERVICE_REQ> serviceReqs, ref HIS_SERVICE_REQ appointedExam, ref long? appointmentTime)
        {
            appointedExam = GetAppointedExam(serviceReqs);
            if (appointedExam != null)
            {
                appointmentTime = appointedExam.APPOINTMENT_TIME;
                return appointedExam.EXECUTE_ROOM_ID;
            }
            if (treatment != null && treatment.APPOINTMENT_TIME.HasValue && treatment.END_ROOM_ID.HasValue)
            {
                appointmentTime = treatment.APPOINTMENT_TIME;
                return treatment.END_ROOM_ID;
            }
            return null;
        }

        /// <summary>
        /// Lay danh sach y lenh cua ho so de xet phong da hen
        /// </summary>
        internal List<HIS_SERVICE_REQ> GetServiceReqs(long treatmentId)
        {
            return new HisServiceReqGet().GetByTreatmentId(treatmentId);
        }

        /// <summary>
        /// Luu xu ly kham co ngay hen: chi phong chua hen hoac chinh phong da hen moi duoc luu.
        /// </summary>
        /// <param name="treatment">Ho so</param>
        /// <param name="serviceReq">Y lenh kham dang luu</param>
        /// <param name="hasAppointment">Lan luu nay co ghi ngay hen len y lenh kham</param>
        internal bool IsValidExamAppointment(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, bool hasAppointment)
        {
            bool valid = true;
            try
            {
                if (!HisTreatmentCFG.IS_APPOINTMENT_ONLY_ONE_PER_TREATMENT || !hasAppointment || treatment == null || serviceReq == null)
                {
                    return true;
                }

                HIS_SERVICE_REQ appointedExam = null;
                long? appointmentTime = null;
                long? appointedRoomId = GetAppointedRoomId(treatment, this.GetServiceReqs(treatment.ID), ref appointedExam, ref appointmentTime);
                if (appointedRoomId.HasValue && appointedRoomId.Value != serviceReq.EXECUTE_ROOM_ID)
                {
                    this.SetMessageAppointedOtherRoom(appointedRoomId.Value, appointmentTime);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// Ket thuc dieu tri: phong ket thuc khac phong da hen thi giu lan hen da co
        /// (ngay hen, phong hen lay theo y lenh cua phong da hen), khong dung ngay hen may tram gui len.
        /// Chi ap dung voi loai ket thuc co luu hen o ho so (Hen kham, Ra vien, Xin ra vien).
        /// </summary>
        internal void KeepAppointedInfoForFinish(MOS.SDO.HisTreatmentFinishSDO data, HIS_TREATMENT treatment, long finishRoomId)
        {
            try
            {
                if (!HisTreatmentCFG.IS_APPOINTMENT_ONLY_ONE_PER_TREATMENT || data == null || treatment == null)
                {
                    return;
                }
                if (data.TreatmentEndTypeId != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__HEN
                    && data.TreatmentEndTypeId != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__RAVIEN
                    && data.TreatmentEndTypeId != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__XINRAVIEN)
                {
                    return;
                }

                //Chi xet theo y lenh kham: ho so dang ket thuc nen chua co phong ket thuc cu de xet
                HIS_SERVICE_REQ appointedExam = GetAppointedExam(this.GetServiceReqs(treatment.ID));
                if (appointedExam == null || appointedExam.EXECUTE_ROOM_ID == finishRoomId)
                {
                    return;
                }

                LogSystem.Info(String.Format("TN-439: Phong ket thuc {0} khac phong da hen {1}, ho so {2} giu lan hen cua y lenh {3}. Ngay hen may tram gui: {4}",
                    finishRoomId, appointedExam.EXECUTE_ROOM_ID, treatment.TREATMENT_CODE, appointedExam.SERVICE_REQ_CODE, data.AppointmentTime));

                data.AppointmentTime = appointedExam.APPOINTMENT_TIME;
                data.AppointmentPeriodId = null;
                data.AppointmentExamRoomIds = new List<long>()
                {
                    appointedExam.APPOINTMENT_EXAM_ROOM_ID ?? appointedExam.EXECUTE_ROOM_ID
                };
                //STT kham may tram da giu theo ngay hen cua phong ket thuc, khong con dung
                data.NumOrderBlockId = null;
                data.NumOrderIssueId = null;
                data.NumOrder = null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Cap so giay hen cho ho so neu bat cau hinh va ho so chua co so.
        /// Tra ve true neu vua cap so moi.
        /// </summary>
        internal bool IssueIfNeeded(HIS_TREATMENT treatment)
        {
            if (!HisTreatmentCFG.IS_APPOINTMENT_ONLY_ONE_PER_TREATMENT || treatment == null
                || !String.IsNullOrWhiteSpace(treatment.APPOINTMENT_PAPER_CODE))
            {
                return false;
            }

            string code = GetNextCode(Inventec.Common.DateTime.Get.Now().Value);
            if (String.IsNullOrWhiteSpace(code))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_CapSoGiayHenThatBai);
                throw new Exception("Cap so giay hen that bai. TreatmentCode: " + treatment.TREATMENT_CODE);
            }
            treatment.APPOINTMENT_PAPER_CODE = code;
            return true;
        }

        private void SetMessageAppointedOtherRoom(long appointedRoomId, long? appointmentTime)
        {
            V_HIS_ROOM room = HisRoomCFG.DATA != null ? HisRoomCFG.DATA.FirstOrDefault(o => o.ID == appointedRoomId) : null;
            string roomName = room != null ? room.ROOM_NAME : appointedRoomId.ToString();
            string timeStr = appointmentTime.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToDateString(appointmentTime.Value) : "";
            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaHenKhamOPhongKhac, roomName, timeStr);
        }

        /// <summary>
        /// Goi PKG_TREATMENT_APPT_PAPER_CODE.PRO_GET. Tra ve null neu loi.
        /// </summary>
        private static string GetNextCode(long time)
        {
            string result = null;
            string storedSql = "PKG_TREATMENT_APPT_PAPER_CODE.PRO_GET";
            try
            {
                //Tham so duoc gan theo vi tri, thu tu phai dung thu tu khai bao cua thu tuc
                OracleParameter timePar = new OracleParameter("P_TIME", OracleDbType.Int64)
                {
                    Direction = ParameterDirection.Input,
                    Value = time
                };
                OracleParameter codePar = new OracleParameter("P_APPOINTMENT_PAPER_CODE", OracleDbType.Varchar2, 50)
                {
                    Direction = ParameterDirection.Output
                };

                object resultHolder = null;
                if (DAOWorker.SqlDAO.ExecuteStored(OutputHandler, ref resultHolder, storedSql, timePar, codePar))
                {
                    result = (string)resultHolder;
                }
                else
                {
                    LogSystem.Error("Goi " + storedSql + " that bai. Time: " + time);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        private static void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                //P_APPOINTMENT_PAPER_CODE la tham so cuoi cung
                OracleParameter outputParam = parameters != null && parameters.Length > 0 ? parameters[parameters.Length - 1] : null;
                if (outputParam != null && outputParam.Value != null && outputParam.Value != DBNull.Value)
                {
                    string raw = outputParam.Value.ToString();
                    if (!String.IsNullOrWhiteSpace(raw) && !Constant.DB_NULL_STR.Equals(raw))
                    {
                        resultHolder = raw;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
