using Inventec.Common.Logging;
using Inventec.Core;
using MedilinkHL7.SDK;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisCard;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisServiceReq.Pacs.PacsThread;
using MOS.MANAGER.Config.CFG;
using AutoMapper;
using MOS.MANAGER.HisFilmSize;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using Inventec.Common.DateTime;
using MedilinkHL7.Define;
using MOS.LibraryMessage;
using System.Text.RegularExpressions;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsSancy
{
    class PacsSancyProcessor : BusinessBase, IPacsProcessor
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Pacs("PACS Sancy");

        /// <summary>
        /// vCong 62522: lý do (đã gắn nguồn lỗi) của lần gửi/hủy chỉ định gần nhất thất bại.
        /// SendOrder đưa vào param (người dùng gửi lại chỉ định thấy được), các luồng khác chỉ ghi log.
        /// </summary>
        private string lastError;

        internal PacsSancyProcessor()
            : base()
        {
        }

        internal PacsSancyProcessor(CommonParam param)
            : base(param)
        {

        }

        bool IPacsProcessor.SendOrder(PacsOrderData data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                bool? isSuccess = null;
                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == data.ServiceReq.REQUEST_ROOM_ID);
                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == data.ServiceReq.EXECUTE_ROOM_ID);
                V_HIS_TREATMENT_BED_ROOM bedRoom = new HisTreatmentBedRoomGet().GetViewCurrentInByTreatmentId(data.Treatment.ID)?.FirstOrDefault();
                PacsAddress pacsAddress = PacsCFG.PACS_ADDRESS.FirstOrDefault((PacsAddress o) => o.RoomCode == exeRoom.ROOM_CODE && !string.IsNullOrWhiteSpace(o.Address));
                PacsFileAddress pacsFileAddress = PacsCFG.PACS_FILE_ADDRESSES.FirstOrDefault((PacsFileAddress o) => o.RoomCode == exeRoom.ROOM_CODE && !string.IsNullOrWhiteSpace(o.SaveFolder));
                if ((PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE && PacsCFG.CONNECTION_TYPE != PacsConnectionType.API && !IsNotNull(pacsAddress)) || (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE && !IsNotNull(pacsFileAddress)))
                {
                    SetRoomConfigError(exeRoom);
                    LogSystem.Warn($"Phong xu ly ma {exeRoom.ROOM_CODE} khong co cau hinh dia chi server Pacs");
                    return false;
                }
                List<long> list = new List<long>();
                if (IsNotNullOrEmpty(data.Inserts))
                {
                    if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API && PacsCFG.PACS_API_INFO != null && string.IsNullOrWhiteSpace(PacsCFG.PACS_API_INFO.Order))
                    {
                        IntegrationErrorUtil.SetConfigError(base.param, Message.Enum.HisServiceReq_ChuaDuocCauHinhTichHopPacs, PARTNER, "thiếu đường dẫn API gửi chỉ định (trường Order trong khóa cấu hình MOS.PACS.API_INFORMATION)");
                        LogSystem.Warn("Khong co cau hinh Api Order Pacs");
                        return false;
                    }
                    foreach (HIS_SERE_SERV insert in data.Inserts)
                    {
                        if (SendNewOrder(data.Treatment, data.ServiceReq, insert, room, exeRoom, bedRoom, data.KskContract, pacsAddress, pacsFileAddress))
                        {
                            if (!isSuccess.HasValue)
                            {
                                isSuccess = true;
                            }
                            insert.IS_SENT_EXT = 1;
                            list.Add(insert.ID);
                        }
                        else
                        {
                            isSuccess = false;
                            ReportLastError();
                        }
                    }
                }
                if (IsNotNullOrEmpty(data.Deletes))
                {
                    if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API && PacsCFG.PACS_API_INFO != null && string.IsNullOrWhiteSpace(PacsCFG.PACS_API_INFO.Delete))
                    {
                        IntegrationErrorUtil.SetConfigError(base.param, Message.Enum.HisServiceReq_ChuaDuocCauHinhTichHopPacs, PARTNER, "thiếu đường dẫn API hủy chỉ định (trường Delete trong khóa cấu hình MOS.PACS.API_INFORMATION)");
                        LogSystem.Warn("Khong co cau hinh Api Delete Pacs");
                        return false;
                    }
                    foreach (HIS_SERE_SERV delete in data.Deletes)
                    {
                        if (SendDeleteOrder(data.Treatment, data.ServiceReq, delete, room, exeRoom, bedRoom, data.KskContract, pacsAddress, pacsFileAddress))
                        {
                            if (!isSuccess.HasValue)
                            {
                                isSuccess = true;
                            }
                            delete.IS_SENT_EXT = 1;
                            list.Add(delete.ID);
                        }
                        else
                        {
                            isSuccess = false;
                            ReportLastError();
                        }
                    }
                }
                if (IsNotNullOrEmpty(list))
                {
                    string query = "UPDATE HIS_SERE_SERV SET IS_SENT_EXT = 1 WHERE IS_SENT_EXT IS NULL AND %IN_CLAUSE%";
                    query = DAOWorker.SqlDAO.AddInClause(list, query, "ID");
                    sqls.Add(query);
                }
                data.IsSuccess = isSuccess;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                IntegrationErrorUtil.Add(base.param, IntegrationErrorMessage.FromException(ex, PARTNER, null, "Gửi chỉ định " + ((data != null && data.ServiceReq != null) ? (data.ServiceReq.SERVICE_REQ_CODE + " ") : "") + "sang PACS Sancy thất bại"));
                flag = false;
            }
            return flag;
        }

        /// <summary>
        /// vCong 62522: đưa lý do lần gửi gần nhất thất bại (đã gắn nguồn lỗi) vào param trả về máy trạm.
        /// </summary>
        private void ReportLastError()
        {
            if (!String.IsNullOrWhiteSpace(this.lastError))
            {
                IntegrationErrorUtil.Add(param, this.lastError);
            }
        }

        /// <summary>
        /// vCong 62522: phòng xử lý chưa có địa chỉ PACS. Giữ MessageCode cũ, thay câu thường bằng câu có nguồn lỗi + khóa cấu hình.
        /// </summary>
        private void SetRoomConfigError(V_HIS_ROOM exeRoom)
        {
            MOS.LibraryMessage.Message.Enum en = MOS.LibraryMessage.Message.Enum.HisServiceReq_PhongXuLyChuaDuocCauHinhDiaChiPacs;
            string roomName = exeRoom != null ? exeRoom.ROOM_NAME : "";
            MOS.MANAGER.Base.MessageUtil.SetMessage(param, en, roomName);
            string plain = null;
            try
            {
                string template = MOS.MANAGER.Base.MessageUtil.GetMessage(en, param.LanguageCode);
                plain = template != null ? String.Format(template, roomName) : null;
                if (!String.IsNullOrWhiteSpace(plain) && param.Messages != null)
                {
                    param.Messages.Remove(plain);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            string key = PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE ? "MOS.PACS.FILE_ADDRESS" : "MOS.PACS.ADDRESS";
            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.ConfigError(PARTNER, String.Format("{0} (khóa cấu hình {1}, mã phòng {2})",
                !String.IsNullOrWhiteSpace(plain) ? plain.Trim().TrimEnd('.') : "Phòng " + roomName + " chưa được cấu hình địa chỉ hệ thống PACS tích hợp",
                key, exeRoom != null ? exeRoom.ROOM_CODE : "")));
        }

        /// <summary>
        /// vCong 62522: lỗi đã gắn nguồn từ kết quả gọi thư viện MedilinkHL7.
        /// Output.Message là bản tin HL7 HIS gửi đi (không phải lỗi PACS trả về) nên không đưa lên màn hình.
        /// </summary>
        private static string MakeOutputError(Output output, PacsAddress add, string apiPath, string headline)
        {
            if (add == null)
            {
                return IntegrationErrorMessage.ConfigError(PARTNER, headline + ": phòng xử lý chưa được cấu hình địa chỉ hệ thống PACS (khóa cấu hình MOS.PACS.ADDRESS)");
            }
            string path = apiPath;
            if (!String.IsNullOrWhiteSpace(path) && path.IndexOf('?') >= 0)
            {
                path = path.Substring(0, path.IndexOf('?'));
            }
            string target = String.Format("{0}:{1}{2}", add.Address, add.Port, String.IsNullOrWhiteSpace(path) ? "" : " - " + path);
            return IntegrationErrorMessage.FromException(ToIntegrationError(output, target), PARTNER, null, headline);
        }

        private static Exception ToIntegrationError(Output output, string target)
        {
            Exception err = output != null ? output.Error : null;
            if (err == null)
            {
                return IntegrationHttpError.NoResponse(PARTNER, "gửi bản tin HL7 tới " + target);
            }
            string msg = err.Message ?? "";
            if (msg == "host is null" || msg == "port=0" || msg.StartsWith("host is invalid"))
            {
                return new IntegrationException(ErrorSource.Config, PARTNER,
                    String.Format("Địa chỉ/cổng PACS Sancy ({0}) trong khóa cấu hình MOS.PACS.ADDRESS không hợp lệ: {1}", target, msg), err);
            }
            if (msg == "Send false")
            {
                return new IntegrationException(ErrorSource.Connection, PARTNER,
                    String.Format("Không nhận được xác nhận (ACK) từ PACS Sancy ({0}) sau khi gửi bản tin HL7", target), err);
            }
            //thu vien nem Exception("Loi khi goi API: {url}. StatusCode: {ma}") khi PACS tra HTTP loi
            System.Text.RegularExpressions.Match status = System.Text.RegularExpressions.Regex.Match(msg, @"StatusCode:\s*(\d{3})");
            int code;
            if (status.Success && Int32.TryParse(status.Groups[1].Value, out code))
            {
                return IntegrationHttpError.FromStatus(PARTNER, target, code, msg, null);
            }
            return IntegrationHttpError.WrapCall(err, PARTNER, target);
        }

        /// <summary>
        /// vCong 62522: ghi file bản tin vào thư mục chia sẻ thất bại (MOS.UTILITY.FileHandler nuốt exception, chỉ trả false).
        /// </summary>
        private static string MakeFileWriteError(PacsFileAddress fileAdd, string headline)
        {
            return IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER,
                String.Format("{0}: không ghi được file bản tin vào thư mục chia sẻ của PACS (máy {1}, thư mục {2})", headline,
                    fileAdd != null ? fileAdd.Ip : "", fileAdd != null ? fileAdd.SaveFolder : ""),
                "Kiểm tra máy chủ HIS truy cập được thư mục chia sẻ, tài khoản/mật khẩu thư mục trong khóa cấu hình MOS.PACS.FILE_ADDRESS và quyền ghi thư mục; lỗi gốc xem log máy chủ HIS");
        }

        /// <summary>
        /// vCong 62522: exception khi gửi; thiếu cấu hình MOS.PACS.API_INFORMATION (gây NullReference) thì báo đúng là cấu hình.
        /// </summary>
        private static string MakeExceptionError(Exception ex, string headline)
        {
            if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API && PacsCFG.PACS_API_INFO == null)
            {
                return IntegrationErrorMessage.ConfigError(PARTNER, headline + ": chưa khai báo khóa cấu hình MOS.PACS.API_INFORMATION (đường dẫn API của PACS)");
            }
            return IntegrationErrorMessage.FromException(ex, PARTNER, null, headline);
        }

        private bool SendNewOrder(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, V_HIS_ROOM exeRoom, V_HIS_TREATMENT_BED_ROOM bedRoom, V_HIS_KSK_CONTRACT kskContract, PacsAddress add, PacsFileAddress fileAdd)
        {
            string headline = String.Format("Gửi chỉ định {0} sang PACS Sancy thất bại", serviceReq != null ? serviceReq.SERVICE_REQ_CODE : "");
            this.lastError = null;
            try
            {
                HL7PACS pacsData = this.MakeHL7PACS(treatment, serviceReq, room, exeRoom, bedRoom, sereServ, add, kskContract);

                SendSANCY.VersionV2 version = PacsCFG.LIBRARY_HL7_VERSION;

                if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                {
                    string fileName = string.Format("ORM_{0}_{1}_{2}.HL7", serviceReq.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE, DateTime.Now.ToString("yyyyMMddHHmmssfff"));

                    string data = SendSANCY.CreateRequest(pacsData, null, OrderControl.NW, version, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);

                    if (FileHandler.Write(fileAdd.Ip, fileAdd.User, fileAdd.Password, data, fileName, fileAdd.SaveFolder))
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả: Thành công.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        return true;
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả: Thất bại.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        LogSystem.Error("Luu file chi dinh sang he thong PACS that bai. IP: " + fileAdd.Ip + "; SaveFolder: " + fileAdd.SaveFolder + "; pacsData: " + data);
                        this.lastError = MakeFileWriteError(fileAdd, headline);
                        return false;
                    }
                }
                else if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API)
                {
                    Output output = null;
                    if (add != null)
                    {
                        output = new SendSANCY().SendOrderByApi(pacsData, add.Address, add.Port, PacsCFG.PACS_API_INFO.Order, PacsCFG.PACS_API_INFO.Extend, version, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                    }
                    if (output != null && output.Success)
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("Kết quả: Thành công."))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        return true;
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("Kết quả: Thất bại."))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        LogSystem.Warn(String.Format("Gui dich vu cdha sang server Pacs Sancy that bai. Ma: {0}-{1}", serviceReq.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE)
                            + LogUtil.TraceData("\n Output", output));
                        this.lastError = MakeOutputError(output, add, PacsCFG.PACS_API_INFO != null ? PacsCFG.PACS_API_INFO.Order : null, headline);
                        return false;
                    }
                }
                else
                {
                    Output output = null;
                    if (add != null)
                    {
                        output = new SendSANCY().SendOrderToSancy(pacsData, add.Address, add.Port, version, true, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                    }
                    if (output != null && output.Success)
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("Kết quả: Thành công."))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        return true;
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("Kết quả: Thất bại."))
                               .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                               .Run();
                        LogSystem.Warn(String.Format("Gui dich vu cdha sang server Pacs Sancy that bai. Ma: {0}-{1}", serviceReq.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE)
                            + LogUtil.TraceData("\n Output", output));
                        this.lastError = MakeOutputError(output, add, null, headline);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString())).Run();
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.lastError = MakeExceptionError(ex, headline);
                return false;
            }
        }

        private bool SendDeleteOrder(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, V_HIS_ROOM exeRoom, V_HIS_TREATMENT_BED_ROOM bedRoom, V_HIS_KSK_CONTRACT kskContract, PacsAddress add, PacsFileAddress fileAdd)
        {
            string headline = String.Format("Gửi hủy chỉ định {0} sang PACS Sancy thất bại", serviceReq != null ? serviceReq.SERVICE_REQ_CODE : "");
            this.lastError = null;
            try
            {
                HL7PACS pacsData = this.MakeHL7PACS(treatment, serviceReq, room, exeRoom, bedRoom, sereServ, add, kskContract);

                SendSANCY.VersionV2 version = PacsCFG.LIBRARY_HL7_VERSION;

                if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                {
                    string fileName = string.Format("ORM_{0}_{1}_{2}.HL7", serviceReq.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE, DateTime.Now.ToString("yyyyMMddHHmmssfff"));

                    string data = SendSANCY.CreateRequest(pacsData, null, OrderControl.CA, version, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);

                    if (FileHandler.Write(fileAdd.Ip, fileAdd.User, fileAdd.Password, data, fileName, fileAdd.SaveFolder))
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả gửi file Xóa: Thành công.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        return true;
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả gửi file Xóa: Thất bại.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        LogSystem.Error("Luu file chi dinh sang he thong PACS that bai. IP: " + fileAdd.Ip + "; SaveFolder: " + fileAdd.SaveFolder + "; pacsData: " + data);
                        this.lastError = MakeFileWriteError(fileAdd, headline);
                        return false;
                    }
                }

                if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API)
                {
                    string data = SendSANCY.CreateRequest(pacsData, null, OrderControl.CA, version, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                    data = HL7Sender.CreateMLLPMessage(data);
                    Output output = null;
                    if (add != null)
                    {
                        output = new SendSANCY().CallApiMessage(data, add.Address, add.Port, PacsCFG.PACS_API_INFO.Delete, PacsCFG.PACS_API_INFO.Extend, version, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                    }

                    if (output != null && output.Success)
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format(". Kết quả gửi: Thành công."))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        return true;
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format(". Kết quả gửi: Thất bại."))
                        .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
    .Run();
                        LogSystem.Warn(String.Format("Gui Request dich vu cdha sang server Pacs Sancy that bai. Ma: {0}-{1}", serviceReq.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE)
                            + LogUtil.TraceData("\n Output", output));
                        this.lastError = MakeOutputError(output, add, PacsCFG.PACS_API_INFO != null ? PacsCFG.PACS_API_INFO.Delete : null, headline);
                        return false;
                    }
                }
                else
                {
                    Output output = new Output();
                    if (add != null)
                    {
                        output = SendSANCY.SendCancelOrderToSancy(pacsData, add.Address, add.Port);
                    }
                    if (output != null && output.Success)
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format(". Kết quả gửi: Thành công."))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                        return true;
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format(". Kết quả gửi: Thất bại."))
                        .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
    .Run();
                        LogSystem.Warn(String.Format("Gui Cancel dich vu cdha sang server Pacs Sancy that bai. Ma: {0}-{1}", serviceReq.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE)
                            + LogUtil.TraceData("\n Output", output));
                        this.lastError = MakeOutputError(output, add, null, headline);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString())).Run();
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.lastError = MakeExceptionError(ex, headline);
                return false;
            }
        }

        public MedilinkHL7.SDK.HL7PACS MakeHL7PACS(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, V_HIS_ROOM room, V_HIS_ROOM exeRoom, V_HIS_TREATMENT_BED_ROOM bedRoom, HIS_SERE_SERV data, PacsAddress add, V_HIS_KSK_CONTRACT kskContract)
        {
            HL7PACS hl7PACS = new HL7PACS();
            hl7PACS.tenPhanMemHIS = Constant.HIS_CODE__PACS;
            hl7PACS.tenPhanMemPACS = Constant.APP_CODE__SANCY;
            if (PacsCFG.PACS_API_INFO != null && !String.IsNullOrWhiteSpace(PacsCFG.PACS_API_INFO.AppCode))
            {
                hl7PACS.tenPhanMemPACS = PacsCFG.PACS_API_INFO.AppCode;
            }
            hl7PACS.idChiDinh = data.ID;

            hl7PACS.hoTenBenhNhan = EliminateSpecialCharacter(treatment.TDL_PATIENT_NAME) + GetAgeForChild(Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.TDL_PATIENT_DOB).Value, DateTime.Now);
            hl7PACS.gioiTinh = treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE ? MedilinkHL7.Define.AdministrativeSex.F : MedilinkHL7.Define.AdministrativeSex.M;
            hl7PACS.idBenhNhan = PacsCFG.PATIENT_CODE_PREFIX + treatment.TDL_PATIENT_CODE;
            hl7PACS.idDotVaoVien = System.Convert.ToDecimal(treatment.TREATMENT_CODE);
            hl7PACS.diaChiBenhNhan = EliminateSpecialCharacter(treatment.TDL_PATIENT_ADDRESS);
            hl7PACS.ngaySinh = treatment.TDL_PATIENT_DOB.ToString().Substring(0, 8);
            hl7PACS.soVaoVien_STTKham = !String.IsNullOrWhiteSpace(treatment.IN_CODE) ? treatment.IN_CODE : (serviceReq.NUM_ORDER.HasValue ? serviceReq.NUM_ORDER.ToString() : "1");
            hl7PACS.ngayVaoVien = treatment.CLINICAL_IN_TIME.HasValue ? treatment.CLINICAL_IN_TIME.ToString().Substring(0, 8) : treatment.IN_TIME.ToString().Substring(0, 8);
            hl7PACS.maChanDoan = serviceReq.ICD_CODE;
            hl7PACS.chanDoan = EliminateSpecialCharacter(serviceReq.ICD_NAME);
            hl7PACS.noiLamViec = EliminateSpecialCharacter(treatment.TDL_PATIENT_WORK_PLACE);
            hl7PACS.maChanDoanPhu = serviceReq.ICD_SUB_CODE;
            hl7PACS.chanDoanPhu = EliminateSpecialCharacter(serviceReq.ICD_TEXT);

            hl7PACS.doiTuongBenhNhan = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == treatment.TDL_PATIENT_TYPE_ID).PATIENT_TYPE_CODE;

            LoaiBenhNhan loaiBN = treatment.IS_EMERGENCY == Constant.IS_TRUE ? LoaiBenhNhan.E : treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU ? LoaiBenhNhan.I : LoaiBenhNhan.O;
            hl7PACS.loaiBenhNhan = loaiBN;

            hl7PACS.maVienPhiChiDinh = data.TDL_SERVICE_CODE;
            hl7PACS.tenVienPhiChiDinh = data.TDL_SERVICE_NAME;
            hl7PACS.sttLayMau_ChiDinh = serviceReq.NUM_ORDER.HasValue ? serviceReq.NUM_ORDER.ToString() : "1";
            if (PacsCFG.IS_ALLOW_REQUEST_ROOM)
            {
                hl7PACS.tenKhoaPhong = EliminateSpecialCharacter(room.ROOM_NAME) + " - " + EliminateSpecialCharacter(room.DEPARTMENT_NAME);
            }
            else
            {
                hl7PACS.tenKhoaPhong = EliminateSpecialCharacter(room.DEPARTMENT_NAME);
            }
            hl7PACS.phong = bedRoom != null ? bedRoom.BED_ROOM_NAME : "";
            hl7PACS.giuong = bedRoom != null ? bedRoom.BED_NAME : "";
            hl7PACS.modality = data.TDL_PACS_TYPE_CODE;
            hl7PACS.doUuTien = serviceReq.IS_EMERGENCY == Constant.IS_TRUE ? DoUuTien.S : DoUuTien.R;
            hl7PACS.phuongThucDiChuyen = PhuongThucDiChuyen.WALK;
            hl7PACS.thoiGianChiDinh = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReq.INTRUCTION_TIME);

            HIS_EMPLOYEE employee = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == serviceReq.REQUEST_LOGINNAME).FirstOrDefault();
            HIS_DEPARTMENT requestDepartment = HisDepartmentCFG.DATA.Where(o => o.ID == serviceReq.REQUEST_DEPARTMENT_ID).FirstOrDefault();

            if (PacsCFG.REQUEST_USER_INFO_OPTION == PacsRequestUserInfoOption.ACCOUNT_INFO)
            {
                //Set lai gia tri cua truong de truyen vao dung vi tri trong ban tin HL7
                //PV1.8: user name bác sĩ chỉ định
                hl7PACS.maBacSiChiDinh = EliminateSpecialCharacter(serviceReq.REQUEST_LOGINNAME);
                hl7PACS.hoTenBacSiChiDinh = EliminateSpecialCharacter(serviceReq.REQUEST_USERNAME);

                if (PacsCFG.LIBRARY_HL7_VERSION == MedilinkHL7.SDK.SendSANCY.VersionV2.V231)
                {
                    //Set lai gia tri cua truong de truyen vao dung vi tri trong ban tin HL7
                    //ORC12.1: user name bác sĩ chỉ định
                    //ORC12.3: Login của user chỉ định
                    hl7PACS.maBacSiChiDinh = EliminateSpecialCharacter(serviceReq.REQUEST_USERNAME);
                    hl7PACS.hoTenBacSiChiDinh = EliminateSpecialCharacter(serviceReq.REQUEST_LOGINNAME);
                }
            }
            else
            {
                hl7PACS.maBacSiChiDinh = employee != null ? employee.DIPLOMA : null;
            }

            if (PacsCFG.IS_SET_BRANCH_CODE)
            {
                //Truyen sang la CS1 hoac CS2 (thong nhat voi ben tich hop PACS vien Tim)
                hl7PACS.tenCoSo = room.BRANCH_CODE;
                hl7PACS.tenCoSoTiepNhan = exeRoom.BRANCH_CODE;
            }
            else if (PacsCFG.IS_SET_BRANCH_CODE_BY_MEDI_ORG_CODE)
            {
                //PACS cloud gui sang thong tin ma KCBBĐ cua chi nhanh chi dinh
                hl7PACS.tenCoSo = room.HEIN_MEDI_ORG_CODE;
                hl7PACS.tenCoSoTiepNhan = string.Format("CS{0}", exeRoom.HEIN_MEDI_ORG_CODE);
            }

            if (!string.IsNullOrEmpty(serviceReq.TDL_PATIENT_CCCD_NUMBER))
            {
                hl7PACS.CccdNumber = serviceReq.TDL_PATIENT_CCCD_NUMBER;
            }
            else if (!string.IsNullOrEmpty(serviceReq.TDL_PATIENT_CMND_NUMBER))
            {
                hl7PACS.CccdNumber = serviceReq.TDL_PATIENT_CMND_NUMBER;
            }

            if (!string.IsNullOrEmpty(serviceReq.TDL_PATIENT_PHONE))
            {
                hl7PACS.PhoneNumber = serviceReq.TDL_PATIENT_PHONE;
            }
            else if (!string.IsNullOrEmpty(serviceReq.TDL_PATIENT_MOBILE))
            {
                hl7PACS.PhoneNumber = serviceReq.TDL_PATIENT_MOBILE;
            }
            hl7PACS.ServiceReqCode = serviceReq.SERVICE_REQ_CODE;
            hl7PACS.StartTime = serviceReq.START_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReq.START_TIME.Value) : null;
            hl7PACS.AssignNumOrder = data.ASSIGN_NUM_ORDER.HasValue ? data.ASSIGN_NUM_ORDER.ToString() : "";
            hl7PACS.ExecuteLoginname = serviceReq.EXECUTE_LOGINNAME;
            hl7PACS.ExecuteUsername = serviceReq.EXECUTE_USERNAME;
            hl7PACS.PatientTypeCode = HisPatientTypeCFG.DATA.Where(o => o.ID == data.PATIENT_TYPE_ID).FirstOrDefault().PATIENT_TYPE_CODE;

            HIS_SERE_SERV_EXT sse = new HisSereServExtGet().GetBySereServId(data.ID);
            hl7PACS.IntructionNote = sse != null ? sse.INSTRUCTION_NOTE : null;

            HisCardFilterQuery cardFilter = new HisCardFilterQuery();
            cardFilter.PATIENT_ID = serviceReq.TDL_PATIENT_ID;
            cardFilter.IS_ACTIVE = Constant.IS_TRUE;
            cardFilter.HAS_CARD_CODE = true;
            var cards = new HisCardGet().Get(cardFilter);
            if (IsNotNullOrEmpty(cards))
            {
                hl7PACS.SmartCardNumber = cards.OrderByDescending(o => o.ID).FirstOrDefault().CARD_CODE;
            }
            else
            {
                var patient = new HisPatientGet().GetById(serviceReq.TDL_PATIENT_ID);
                hl7PACS.SmartCardNumber = IsNotNull(patient) ? patient.REGISTER_CODE : null;
            }

            hl7PACS.maKhoaPhong = requestDepartment != null ? requestDepartment.DEPARTMENT_CODE : null;
            //Bo sung truyen ma block (HIS_SERVICE_REQ.BLOCK) sang PACS
            hl7PACS.maBlock = serviceReq.BLOCK;
            V_HIS_SERVICE_REQ vHisServieRep = new HisServiceReqGet().GetViewFromTable(serviceReq);
            if (vHisServieRep != null)
            {
                // Kiem tra config de them du lieu ma phong thuc hien va ten phong thuc hien
                if (PacsCFG.PACS_EXCUTE_ROOM_OPTION == 1)
                {
                    hl7PACS.maPhongThucHien = vHisServieRep.EXECUTE_ROOM_CODE;
                    hl7PACS.tenPhongThucHien = vHisServieRep.EXECUTE_ROOM_NAME;
                }
            }

            if (PacsCFG.LIBRARY_HL7_VERSION == MedilinkHL7.SDK.SendSANCY.VersionV2.V231 || (add != null && !String.IsNullOrWhiteSpace(add.CloudInfo)))
            {
                hl7PACS.soTheBHYT = treatment.TDL_HEIN_CARD_NUMBER ?? treatment.TDL_PATIENT_CODE;
            }
            else if (!String.IsNullOrWhiteSpace(treatment.TDL_HEIN_CARD_NUMBER))
            {
                hl7PACS.soTheBHYT = treatment.TDL_HEIN_CARD_NUMBER;
                //treatment.CLINICAL_IN_TIME.HasValue ? treatment.CLINICAL_IN_TIME.ToString().Substring(0, 8) : treatment.IN_TIME.ToString().Substring(0, 8);
            }

            hl7PACS.ngayBatDauCoGiaTriCuaThe = treatment.TDL_HEIN_CARD_FROM_TIME.HasValue ? treatment.TDL_HEIN_CARD_FROM_TIME.Value.ToString().Substring(0, 8) : null;
            hl7PACS.ngayHetHanCuaThe = treatment.TDL_HEIN_CARD_TO_TIME.HasValue ? treatment.TDL_HEIN_CARD_TO_TIME.Value.ToString().Substring(0, 8) : null;
            if (IsNotNull(kskContract))
            {
                hl7PACS.KskContractCode = kskContract.KSK_CONTRACT_CODE;
                hl7PACS.KskCompanyName = kskContract.WORK_PLACE_NAME;
            }

            return hl7PACS;
        }

        public MedilinkHL7.SDK.HL7ResultData MakeHL7ResultData(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, V_HIS_ROOM room, V_HIS_ROOM exeRoom, V_HIS_TREATMENT_BED_ROOM bedRoom, HIS_SERE_SERV data, PacsAddress add, V_HIS_KSK_CONTRACT kskContract, HIS_SERE_SERV_EXT sereServExt)
        {
            HL7ResultData result = new HL7ResultData();
            HL7PACS pacsData = new PacsSancyProcessor(param).MakeHL7PACS(treatment, serviceReq, room, exeRoom, bedRoom, data, add, kskContract);

            Mapper.CreateMap<HL7PACS, HL7ResultData>();
            result = Mapper.Map<HL7ResultData>(pacsData);
            result.Description = sereServExt.DESCRIPTION;
            result.Conclude = sereServExt.CONCLUDE;
            result.BeginTime = sereServExt.BEGIN_TIME;
            result.EndTime = sereServExt.END_TIME;
            result.SubclinicalResultLoginname = sereServExt.SUBCLINICAL_RESULT_LOGINNAME;
            result.SubclinicalResultUsername = sereServExt.SUBCLINICAL_RESULT_USERNAME;
            result.SereServId = sereServExt.SERE_SERV_ID;
            result.NumberOfFilm = sereServExt.NUMBER_OF_FILM;
            if (sereServExt != null && sereServExt.FILM_SIZE_ID.HasValue)
            {
                HIS_FILM_SIZE hisFilmSize = new HisFilmSizeGet().GetById(sereServExt.FILM_SIZE_ID.Value);
                if (hisFilmSize != null)
                {
                    result.FilmSize = hisFilmSize.FILM_SIZE_NAME;
                }
            }
            result.Note = sereServExt.NOTE;
            result.ExecuteUsername = serviceReq.EXECUTE_USERNAME;
            result.ExecuteLoginname = serviceReq.EXECUTE_LOGINNAME;
            result.FinishTime = serviceReq.FINISH_TIME;
            return result;
        }

        public MedilinkHL7.SDK.HL7PACS MakeHL7PACSForADTA08(HIS_PATIENT patient)
        {
            if (patient == null) return null;

            HL7PACS hl7PACS = new HL7PACS();
            hl7PACS.tenPhanMemHIS = Constant.HIS_CODE__PACS;
            hl7PACS.tenPhanMemPACS = Constant.APP_CODE__SANCY;
            hl7PACS.hoTenBenhNhan = EliminateSpecialCharacter(patient.VIR_PATIENT_NAME) + GetAgeForChild(Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(patient.DOB).Value, DateTime.Now);
            hl7PACS.gioiTinh = patient.GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE ? MedilinkHL7.Define.AdministrativeSex.F : MedilinkHL7.Define.AdministrativeSex.M;
            hl7PACS.idBenhNhan = PacsCFG.PATIENT_CODE_PREFIX + patient.PATIENT_CODE;
            hl7PACS.diaChiBenhNhan = EliminateSpecialCharacter(patient.VIR_ADDRESS);
            hl7PACS.ngaySinh = patient.DOB.ToString().Substring(0, 8);
            hl7PACS.noiLamViec = EliminateSpecialCharacter(patient.WORK_PLACE);
            hl7PACS.doUuTien = DoUuTien.R;
            hl7PACS.phuongThucDiChuyen = PhuongThucDiChuyen.WALK;


            if (!string.IsNullOrEmpty(patient.CCCD_NUMBER))
            {
                hl7PACS.CccdNumber = patient.CCCD_NUMBER;
            }
            else if (!string.IsNullOrEmpty(patient.CMND_NUMBER))
            {
                hl7PACS.CccdNumber = patient.CMND_NUMBER;
            }

            if (!string.IsNullOrEmpty(patient.PHONE))
            {
                hl7PACS.PhoneNumber = patient.PHONE;
            }
            else if (!string.IsNullOrEmpty(patient.MOBILE))
            {
                hl7PACS.PhoneNumber = patient.MOBILE;
            }

            HisCardFilterQuery cardFilter = new HisCardFilterQuery();
            cardFilter.PATIENT_ID = patient.ID;
            cardFilter.IS_ACTIVE = Constant.IS_TRUE;
            cardFilter.HAS_CARD_CODE = true;
            var cards = new HisCardGet().Get(cardFilter);
            if (IsNotNullOrEmpty(cards))
            {
                hl7PACS.SmartCardNumber = cards.OrderByDescending(o => o.ID).FirstOrDefault().CARD_CODE;
            }
            else
            {
                hl7PACS.SmartCardNumber = IsNotNull(patient) ? patient.REGISTER_CODE : null;
            }

            List<HIS_TREATMENT> allTreatments = new HisTreatmentGet().GetByPatientId(patient.ID);
            HIS_TREATMENT treatment = IsNotNullOrEmpty(allTreatments) ? allTreatments.OrderByDescending(o => o.ID).FirstOrDefault() : null;
            if (treatment != null)
            {
                if (PacsCFG.LIBRARY_HL7_VERSION == MedilinkHL7.SDK.SendSANCY.VersionV2.V231)
                {
                    hl7PACS.soTheBHYT = treatment.TDL_HEIN_CARD_NUMBER ?? treatment.TDL_PATIENT_CODE;
                }
                hl7PACS.ngayBatDauCoGiaTriCuaThe = patient.TDL_HEIN_CARD_FROM_TIME.HasValue ? patient.TDL_HEIN_CARD_FROM_TIME.Value.ToString().Substring(0, 8) : null;
                hl7PACS.ngayHetHanCuaThe = patient.TDL_HEIN_CARD_TO_TIME.HasValue ? patient.TDL_HEIN_CARD_TO_TIME.Value.ToString().Substring(0, 8) : null;
                hl7PACS.idDotVaoVien = System.Convert.ToDecimal(treatment.TREATMENT_CODE);
                hl7PACS.soVaoVien_STTKham = treatment.IN_CODE;
                hl7PACS.ngayVaoVien = treatment.CLINICAL_IN_TIME.HasValue ? treatment.CLINICAL_IN_TIME.ToString().Substring(0, 8) : treatment.IN_TIME.ToString().Substring(0, 8);
                hl7PACS.doiTuongBenhNhan = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == treatment.TDL_PATIENT_TYPE_ID).PATIENT_TYPE_CODE;

                LoaiBenhNhan loaiBN = treatment.IS_EMERGENCY == Constant.IS_TRUE ? LoaiBenhNhan.E : treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU ? LoaiBenhNhan.I : LoaiBenhNhan.O;
                hl7PACS.loaiBenhNhan = loaiBN;
            }

            return hl7PACS;
        }

        void IPacsProcessor.UpdateStatus(List<PacsOrderData> listData, List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                List<long> list = new List<long>();
                List<long> list2 = new List<long>();
                foreach (PacsOrderData listDatum in listData)
                {
                    if (listDatum.IsSuccess.HasValue && listDatum.IsSuccess.Value)
                    {
                        if (!listDatum.ServiceReq.IS_SENT_EXT.HasValue)
                        {
                            list.Add(listDatum.ServiceReq.ID);
                        }
                        else if (listDatum.ServiceReq.IS_SENT_EXT == 1 && listDatum.ServiceReq.IS_UPDATED_EXT == 1)
                        {
                            list2.Add(listDatum.ServiceReq.ID);
                        }
                    }
                }
                if (IsNotNullOrEmpty(list))
                {
                    string query = "UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1 WHERE %IN_CLAUSE% ";
                    query = DAOWorker.SqlDAO.AddInClause(list, query, "ID");
                    sqls.Add(query);
                }
                if (IsNotNullOrEmpty(list2))
                {
                    string query2 = "UPDATE HIS_SERVICE_REQ SET IS_UPDATED_EXT = NULL WHERE IS_UPDATED_EXT IS NOT NULL AND %IN_CLAUSE% ";
                    query2 = DAOWorker.SqlDAO.AddInClause(list2, query2, "ID");
                    sqls.Add(query2);
                }
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Update Status Pacs that bai sql: " + sqls.ToString());
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static string GetAgeForChild(DateTime from, DateTime to)
        {
            if (from > to) return GetAgeForChild(to, from);

            string tuoi = "";
            try
            {
                string caption__ThangTuoi = "TH";
                string caption__NgayTuoi = "NT";

                TimeSpan diff__hour = (to - from);
                TimeSpan diff__month = (to.Date - from.Date);

                long tongsogiay__hour = diff__hour.Ticks;
                System.DateTime newDate__hour = new System.DateTime(tongsogiay__hour);
                int month__hour = ((newDate__hour.Year - 1) * 12 + newDate__hour.Month - 1);
                if (month__hour == 0)
                {
                    //Neu Bn tren 24 gio va duoi 1 thang tuoi => hien thi "xyz ngay tuoi"
                    tuoi = " " + ((int)diff__month.TotalDays + caption__NgayTuoi);
                }
                else
                {
                    long tongsogiay = diff__month.Ticks;
                    System.DateTime newDate = new System.DateTime(tongsogiay);
                    int month = ((newDate.Year - 1) * 12 + newDate.Month - 1);
                    if (month == 0)
                    {
                        //Neu Bn tren 24 gio va duoi 1 thang tuoi => hien thi "xyz ngay tuoi"
                        tuoi = " " + ((int)diff__month.TotalDays + caption__NgayTuoi);
                    }
                    else
                    {
                        //- Duoi 72 thang tuoi: tinh chinh xac den thang nhu hien tai
                        if (month < 72)
                        {
                            tuoi = " " + (month + caption__ThangTuoi);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                tuoi = "";
            }
            return tuoi;
        }

        private static string EliminateSpecialCharacter(string s)
        {
            if (!string.IsNullOrWhiteSpace(s))
            {
                return s.Replace("|", "").Replace("\r", "").Replace("\n", "");
            }
            return s;
        }

        bool IPacsProcessor.UpdatePatientInfo(HIS_PATIENT patient, ref List<string> messages)
        {
            bool result = true;
            try
            {
                if (IsNotNull(patient))
                {
                    if (PacsCFG.PATIENT_INFO_UPDATE_OPTION == PatientInfoUpdateOption.ADTA08)
                    {
                        HL7PACS pacsData = this.MakeHL7PACSForADTA08(patient);

                        SendSANCY.VersionV2 version = PacsCFG.LIBRARY_HL7_VERSION;

                        if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                        {
                            List<PacsFileAddress> fileAdds = PacsCFG.PACS_FILE_ADDRESSES.Where(o => !String.IsNullOrWhiteSpace(o.SaveFolder) && !String.IsNullOrWhiteSpace(o.Ip)).GroupBy(p => new { p.SaveFolder, p.Ip }).Select(g => g.First()).ToList();
                            if (IsNotNullOrEmpty(fileAdds))
                            {
                                foreach (var fileAdd in fileAdds)
                                {
                                    string fileName = string.Format("ADTA08_{0}_{1}.HL7", patient.PATIENT_CODE, DateTime.Now.ToString("yyyyMMddHHmmssfff"));

                                    string data = SendSANCY.CreatePatientInfo(pacsData, version);

                                    if (FileHandler.Write(fileAdd.Ip, fileAdd.User, fileAdd.Password, data, fileName, fileAdd.SaveFolder))
                                    {
                                        return true;
                                    }
                                    else
                                    {
                                        LogSystem.Error(" File: Tao du lieu HL7 va luu vao folder cua he thong PACS that bai. IP: " + fileAdd.Ip + "; SaveFolder: " + fileAdd.SaveFolder + "; pacsData: " + data);
                                        return false;
                                    }
                                }
                            }
                        }
                        else if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API)
                        {
                            List<PacsAddress> adds = PacsCFG.PACS_ADDRESS.Where(o => !String.IsNullOrWhiteSpace(o.Address)).GroupBy(p => new { p.Address, p.Port }).Select(g => g.First()).ToList();
                            if (IsNotNullOrEmpty(adds))
                            {
                                string patientInfoHl7 = SendSANCY.CreatePatientInfo(pacsData, version);
                                patientInfoHl7 = HL7Sender.CreateMLLPMessage(patientInfoHl7);
                                foreach (var add in adds)
                                {
                                    Output output = new SendSANCY().CallApiMessage(patientInfoHl7, add.Address, add.Port, PacsCFG.PACS_API_INFO.PatientInfo, PacsCFG.PACS_API_INFO.Extend, version, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                                    if (output != null && output.Success)
                                    {
                                        return true;
                                    }
                                    else
                                    {
                                        LogSystem.Warn(String.Format("API: Gui thong tin benh nhan {0} sang he thong PACS Sancy theo thong tin dia chi IP {1} va port {2} that bai.", patient.PATIENT_CODE, add.Address, add.Port)
                                            + LogUtil.TraceData("\n Output", output));
                                        return false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            List<PacsAddress> adds = PacsCFG.PACS_ADDRESS.Where(o => !String.IsNullOrWhiteSpace(o.Address)).GroupBy(p => new { p.Address, p.Port }).Select(g => g.First()).ToList();
                            if (IsNotNullOrEmpty(adds))
                            {
                                foreach (var add in adds)
                                {
                                    Output output = new SendSANCY().SendPatientInfo(pacsData, add.Address, add.Port, version);
                                    if (output != null && output.Success)
                                    {
                                        return true;
                                    }
                                    else
                                    {
                                        LogSystem.Warn(String.Format("TCP/IP: Gui thong tin benh nhan {0} sang he thong PACS Sancy theo thong tin dia chi IP {1} va port {2} that bai.", patient.PATIENT_CODE, add.Address, add.Port)
                                            + LogUtil.TraceData("\n Output", output));
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                        filter.IS_NOT_SENT__OR__UPDATED = false; //lay cac y lenh chua gui sang PACS hoac co cap nhat
                        filter.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                        filter.ALLOW_SEND_PACS = true;
                        filter.NOT_IN_SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN };
                        filter.TDL_PATIENT_ID = patient.ID;
                        List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);

                        if (IsNotNullOrEmpty(serviceReqs))
                        {
                            List<HIS_SERE_SERV> sereServs = new List<HIS_SERE_SERV>();
                            List<long> serviceReqIds = serviceReqs != null ? serviceReqs.Select(o => o.ID).ToList() : null;
                            if (serviceReqIds != null && serviceReqIds.Count > 0)
                            {
                                HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                                ssFilter.HAS_EXECUTE = true;
                                ssFilter.SERVICE_REQ_IDs = serviceReqIds;
                                //voi sancy thi can lay ca cac du lieu da xoa (is_delete = 1)
                                ssFilter.IS_INCLUDE_DELETED = true;
                                sereServs = new HisSereServGet().Get(ssFilter);
                            }

                            List<PacsOrderData> orderData = GetDataProcessor.Prepare(sereServs, serviceReqs);
                            foreach (var data in orderData)
                            {
                                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.REQUEST_ROOM_ID);
                                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.EXECUTE_ROOM_ID);
                                List<V_HIS_TREATMENT_BED_ROOM> treatBedRooms = new HisTreatmentBedRoomGet().GetViewCurrentInByTreatmentId(data.Treatment.ID);
                                V_HIS_TREATMENT_BED_ROOM bedRoom = treatBedRooms != null ? treatBedRooms.FirstOrDefault() : null;

                                PacsAddress add = PacsCFG.PACS_ADDRESS.FirstOrDefault(o => o.RoomCode == exeRoom.ROOM_CODE && !String.IsNullOrWhiteSpace(o.Address));
                                PacsFileAddress fileAdd = PacsCFG.PACS_FILE_ADDRESSES.FirstOrDefault(o => o.RoomCode == exeRoom.ROOM_CODE && !String.IsNullOrWhiteSpace(o.SaveFolder));

                                if ((PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE && PacsCFG.CONNECTION_TYPE != PacsConnectionType.API && !IsNotNull(add)) || (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE && !IsNotNull(fileAdd)))
                                {
                                    this.SetRoomConfigError(exeRoom);
                                    LogSystem.Warn(String.Format("Phong xu ly ma {0} khong co cau hinh dia chi server Pacs", exeRoom.ROOM_CODE));
                                    return false;
                                }

                                if (IsNotNullOrEmpty(data.Availables))
                                {
                                    foreach (HIS_SERE_SERV sereServ in data.Availables)
                                    {
                                        if (sereServ.IS_DELETE == Constant.IS_TRUE)
                                        {
                                            if (!this.SendDeleteOrder(data.Treatment, data.ServiceReq, sereServ, room, exeRoom, bedRoom, data.KskContract, add, fileAdd))
                                            {
                                                Inventec.Common.Logging.LogSystem.Error("Gui chi dinh sang he thong PACS that bai");
                                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sereServ), sereServ));
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (!this.SendNewOrder(data.Treatment, data.ServiceReq, sereServ, room, exeRoom, bedRoom, data.KskContract, add, fileAdd))
                                            {
                                                Inventec.Common.Logging.LogSystem.Error("Gui chi dinh sang he thong PACS that bai");
                                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sereServ), sereServ));
                                                return false;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
