using AutoMapper;
using Hl7.FhirPath.Sprache;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisFilmSize;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq.Prescription.Subclinical.CreateByConfig;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReq.Update.Status;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsUpdateResult
{
    class PacsServiceReqUpdateResult : BusinessBase
    {
        private HisServiceReqUpdateStart startServiceReq;
        private HisServiceReqUpdateUnfinish finishServiceReq;
        private HisSereServExtUpdate updateSSExt;
        private HisSereServExtCreate createSSExt;
        private HisServiceReqUpdateFinish hisServiceReqUpdateFinish;
        private HisFilmSizeCreate hisFilmSizeCreate;

        internal PacsServiceReqUpdateResult()
            : base()
        {
            this.Init();
        }

        internal PacsServiceReqUpdateResult(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.startServiceReq = new HisServiceReqUpdateStart(param);
            this.finishServiceReq = new HisServiceReqUpdateUnfinish(param);
            this.updateSSExt = new HisSereServExtUpdate(param);
            this.createSSExt = new HisSereServExtCreate(param);
            this.hisServiceReqUpdateFinish = new HisServiceReqUpdateFinish(param);
            this.hisFilmSizeCreate = new HisFilmSizeCreate(param);
        }

        internal bool Run(HisPacsResultTDO data)
        {
            bool result = false;

            try
            {
                HIS_TREATMENT treatment = null;
                HIS_SERVICE_REQ serviceReq = null;
                HIS_SERE_SERV sereServ = null;
                HIS_SERE_SERV_EXT ssExt = null;

                PacsServiceReqUpdateResultCheck checker = new PacsServiceReqUpdateResultCheck(param);
                HisSereServCheck commonChecker = new HisSereServCheck(param);

                bool valid = true;
                valid = valid && checker.IsValidAccessionNumber(data, ref sereServ, ref ssExt, ref serviceReq, ref treatment);
                valid = valid && commonChecker.HasExecute(sereServ);
                valid = valid && checker.IsValidCanCel(data.IsCancel, data.EndTime, treatment);
                if (valid)
                {
                    if (data.IsCancel)
                    {
                        if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                        {
                            HIS_SERVICE_REQ resultData = null;
                            if (!finishServiceReq.Run(serviceReq.ID, ref resultData))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                                throw new Exception("Ket thuc y lenh that bai." + LogUtil.TraceData("serviceReq", serviceReq));
                            }
                        }
                        if (ssExt != null)
                        {
                            ssExt.SUBCLINICAL_PRES_LOGINNAME = null;
                            ssExt.SUBCLINICAL_PRES_USERNAME = null;
                            ssExt.BEGIN_TIME = null;
                            ssExt.END_TIME = null;
                            ssExt.CONCLUDE = null;
                            ssExt.DESCRIPTION = null;
                            ssExt.NOTE = null;
                            ssExt.SUBCLINICAL_RESULT_LOGINNAME = null;
                            ssExt.SUBCLINICAL_RESULT_USERNAME = null;
                            ssExt.MACHINE_CODE = null;
                            ssExt.MACHINE_ID = null;
                            ssExt.NUMBER_OF_FILM = null;
                            ssExt.FILM_SIZE_ID = null;
                            ssExt.JSON_FORM_ID = null;
                            if (!this.updateSSExt.Update(ssExt, false))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_CapNhatThatBai);
                                throw new Exception("Cap nhat thong tin dich vu SSEXT ve null that bai." + LogUtil.TraceData("ssExt", ssExt));
                            }
                        }
                    }
                    else
                    {
                        if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                        {
                            serviceReq.START_TIME = data.BeginTime;
                            serviceReq.EXECUTE_LOGINNAME = data.ExecuteLoginname;
                            serviceReq.EXECUTE_USERNAME = data.ExecuteUsername;
                            HIS_SERVICE_REQ resultData = null;
                            if (!this.startServiceReq.StartWithTime(serviceReq, ref resultData))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                                throw new Exception("Bat dau y lenh that bai." + LogUtil.TraceData("serviceReq", serviceReq));
                            }
                        }

                        if (ssExt != null)
                        {
                            //HIS da co thi khong nhan lai cua PACS (tranh PACS nhap lai sai roi cap nhat nguoc vao HIS).
                            //xet tung truong mot; CONCLUDE/DESCRIPTION van de PACS lam chu.
                            //Rieng hai moc thoi gian phu thuoc cau hinh MOS.PACS.SERVICE_TIME.OPTION (viec 55784).
                            //Mac dinh (khong cau hinh) la PACS lam chu, vi api/HisPacsServiceReq/Start da tu ghi
                            //BEGIN_TIME = gio he thong nen neu de HIS lam chu thi gio chup that cua PACS
                            //khong bao gio vao duoc. Dat 1 moi giu gia tri HIS (hanh vi viec 3061-51474).
                            if (PacsCFG.SERVICE_TIME_OPTION == PacsServiceTimeOption.TAKE_FROM_PACS)
                            {
                                //PACS khong gui truong nao thi van giu truong do cua HIS
                                ssExt.BEGIN_TIME = data.BeginTime.HasValue ? data.BeginTime : ssExt.BEGIN_TIME;
                                ssExt.END_TIME = data.EndTime.HasValue ? data.EndTime : ssExt.END_TIME;
                                ssExt.NOTE = !String.IsNullOrWhiteSpace(data.Note) ? data.Note : ssExt.NOTE;
                            }
                            else
                            {
                                ssExt.BEGIN_TIME = ssExt.BEGIN_TIME.HasValue ? ssExt.BEGIN_TIME : data.BeginTime;
                                ssExt.END_TIME = ssExt.END_TIME.HasValue ? ssExt.END_TIME : data.EndTime;
                                ssExt.NOTE = !String.IsNullOrWhiteSpace(ssExt.NOTE) ? ssExt.NOTE : data.Note;
                            }
                            //Thoi gian ket thuc thuc hien (OBR.8) luu rieng, khong chiu anh huong cua SERVICE_TIME_OPTION:
                            //PACS gui hop le thi lay gia tri moi nhat, khong gui thi giu nguyen
                            if (data.PacsEndTime.HasValue) ssExt.PACS_END_TIME = data.PacsEndTime;
                            ssExt.CONCLUDE = data.Conclude;
                            ssExt.DESCRIPTION = data.Description;
                            ssExt.SUBCLINICAL_RESULT_LOGINNAME = data.TechnicianLoginname;
                            ssExt.SUBCLINICAL_RESULT_USERNAME = data.TechnicianUsername;
                            ssExt.NUMBER_OF_FILM = data.NumberOfFilm;
                            ssExt.JSON_FORM_ID = data.LinkView;
                            var machine = HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == data.MachineCode);
                            if (machine != null)
                            {
                                ssExt.MACHINE_CODE = data.MachineCode;
                                ssExt.MACHINE_ID = machine.ID;
                            }
                            if (!string.IsNullOrWhiteSpace(data.FilmSize))
                            {
                                HisFilmSizeFilterQuery filter = new HisFilmSizeFilterQuery();
                                filter.FILM_SIZE_NAME = data.FilmSize;
                                List<HIS_FILM_SIZE> lstHisFilmSize = new HisFilmSizeGet().Get(filter);
                                if (IsNotNullOrEmpty(lstHisFilmSize))
                                {
                                    ssExt.FILM_SIZE_ID = lstHisFilmSize.First().ID;
                                }
                                else
                                {
                                    HIS_FILM_SIZE HisFilmSize = new HIS_FILM_SIZE();
                                    HisFilmSize.FILM_SIZE_NAME = data.FilmSize;
                                    if (!this.hisFilmSizeCreate.Create(HisFilmSize))
                                    {
                                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFilmSize_ThemMoiThatBai);
                                        throw new Exception("Them moi thong tin HisFilmSize that bai." + LogUtil.TraceData("data", data));
                                    }
                                    if (HisFilmSize != null)
                                    {
                                        ssExt.FILM_SIZE_ID = HisFilmSize.ID;
                                    }
                                }
                            }

                            HisSereServExtUtil.SetTdl(ssExt, sereServ);

                            if (!this.updateSSExt.Update(ssExt, false))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_CapNhatThatBai);
                                throw new Exception("Cap nhat thong tin dich vu SSEXT ve null that bai." + LogUtil.TraceData("ssExt", ssExt));
                            }
                        }
                        else
                        {
                            HIS_SERE_SERV_EXT newExt = new HIS_SERE_SERV_EXT();
                            newExt.SERE_SERV_ID = sereServ.ID;
                            newExt.BEGIN_TIME = data.BeginTime;
                            newExt.PACS_END_TIME = data.PacsEndTime;
                            newExt.END_TIME = data.EndTime;
                            newExt.CONCLUDE = data.Conclude;
                            newExt.DESCRIPTION = data.Description;
                            newExt.NOTE = data.Note;
                            newExt.SUBCLINICAL_RESULT_LOGINNAME = data.TechnicianLoginname;
                            newExt.SUBCLINICAL_RESULT_USERNAME = data.TechnicianUsername;
                            newExt.NUMBER_OF_FILM = data.NumberOfFilm;
                            newExt.JSON_FORM_ID = data.LinkView;
                            var machine = HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == data.MachineCode);
                            if (machine != null)
                            {
                                newExt.MACHINE_CODE = data.MachineCode;
                                newExt.MACHINE_ID = machine.ID;
                            }
                            if (!string.IsNullOrWhiteSpace(data.FilmSize))
                            {
                                HisFilmSizeFilterQuery filter = new HisFilmSizeFilterQuery();
                                filter.FILM_SIZE_NAME = data.FilmSize;
                                List<HIS_FILM_SIZE> lstHisFilmSize = new HisFilmSizeGet().Get(filter);
                                if (IsNotNullOrEmpty(lstHisFilmSize))
                                {
                                    newExt.FILM_SIZE_ID = lstHisFilmSize.First().ID;
                                }
                                else
                                {
                                    HIS_FILM_SIZE HisFilmSize = new HIS_FILM_SIZE();
                                    HisFilmSize.FILM_SIZE_NAME = data.FilmSize;
                                    if (!this.hisFilmSizeCreate.Create(HisFilmSize))
                                    {
                                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisFilmSize_ThemMoiThatBai);
                                        throw new Exception("Them moi thong tin HisFilmSize that bai." + LogUtil.TraceData("data", data));
                                    }
                                    if (HisFilmSize != null)
                                    {
                                        newExt.FILM_SIZE_ID = HisFilmSize.ID;
                                    }
                                }
                            }
                            HisSereServExtUtil.SetTdl(newExt, sereServ);

                            if (!this.createSSExt.Create(newExt))
                            {
                                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_ThemMoiThatBai);
                                throw new Exception("Cap nhat thong tin dich vu SSEXT ve null that bai." + LogUtil.TraceData("newExt", newExt));
                            }
                        }

                        List<HIS_SERE_SERV> allSS = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                        List<HIS_SERE_SERV_EXT> allSSExt = new HisSereServExtGet().GetByServiceReqId(serviceReq.ID);
                        List<HIS_SERE_SERV_EXT> allSSExtHasResult = IsNotNullOrEmpty(allSSExt) ? allSSExt.Where(o => o.END_TIME.HasValue).ToList() : null;

                        var extSereServIds = IsNotNullOrEmpty(allSSExtHasResult) ? new List<long>(allSSExtHasResult.Select(x => x.SERE_SERV_ID)) : null;

                        if (IsNotNullOrEmpty(allSS) && IsNotNullOrEmpty(allSSExtHasResult) && allSS.All(ss => extSereServIds.Contains(ss.ID)))
                        {
                            if (serviceReq.START_TIME > data.FinishTime)
                            {
                                string startStr = "";
                                if (serviceReq.START_TIME.HasValue)
                                {
                                    startStr = DateTime.ParseExact(serviceReq.START_TIME.Value.ToString(), "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture).ToString("dd/MM/yyyy HH:mm:ss");
                                }

                                string finishStr = "";
                                if (data.FinishTime.HasValue)
                                {
                                    finishStr = DateTime.ParseExact(data.FinishTime.Value.ToString(), "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture).ToString("dd/MM/yyyy HH:mm:ss");
                                }
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPacsServiceReq_ThoiGianBatDauNhoHonThoiGianKetThuc, startStr, finishStr);
                                return false;
                            }
                            var machine = !string.IsNullOrWhiteSpace(data.MachineCode) ? HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_CODE == data.MachineCode) : null;
                            if (machine != null && (!serviceReq.MACHINE_ID.HasValue || serviceReq.MACHINE_ID != machine.ID))
                            {
                                string machineName = serviceReq.MACHINE_NAMES;
                                var distinctMachineNames = !string.IsNullOrWhiteSpace(machineName) ? machineName.Split(new[] { ",", ";", "|" }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() : new List<string>();
                                distinctMachineNames.Add(machine.MACHINE_NAME);
                                distinctMachineNames = distinctMachineNames.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                                machineName = string.Join("; ", distinctMachineNames);
                                //cap nhat ke ID may
                                string sql = "UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = :param1, MACHINE_ID = :param2, MACHINE_NAMES = :param3 WHERE ID = :param4";
                                if (!DAOWorker.SqlDAO.Execute(sql, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT, machine.ID, machineName, serviceReq.ID))
                                {
                                    throw new Exception("Cap nhat trang thai y lenh ve hoan thanh that bai");
                                }
                            }
                            else
                            {
                                string sql = "UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = :param1 WHERE ID = :param2";
                                //cap nhat ke ID may
                                if (!DAOWorker.SqlDAO.Execute(sql, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT, serviceReq.ID))
                                {
                                    throw new Exception("Cap nhat trang thai y lenh ve hoan thanh that bai");
                                }
                            }
                            HIS_SERVICE_REQ serviceReqResult = new HIS_SERVICE_REQ();
                            hisServiceReqUpdateFinish = new HisServiceReqUpdateFinish();
                            long? finishTime = data.FinishTime;
                            if (!finishTime.HasValue)
                            {
                                finishTime = allSSExt.OrderByDescending(o => o.END_TIME).FirstOrDefault().END_TIME;
                            }
                            serviceReq.FINISH_TIME = finishTime;
                            serviceReq.EXECUTE_LOGINNAME = data.ExecuteLoginname;
                            serviceReq.EXECUTE_USERNAME = data.ExecuteUsername;
                            if (!hisServiceReqUpdateFinish.FinishWithTime(serviceReq, ref serviceReqResult))
                            {
                                Inventec.Common.Logging.LogSystem.Error("ket thu dich vu that bai");
                                Inventec.Common.Logging.LogAction.Error("ket thu dich vu that bai");
                            }

                            // ========== TU DONG KE TIEU HAO KHI PACS TRA KET QUA ==========
                            // Sau khi auto-finish thanh cong, kiem tra va ke tieu hao neu co cau hinh
                            // Consumption failure KHONG rollback PACS result
                            try
                            {
                                this.ProcessAutoExpendPres(serviceReq);
                            }
                            catch (Exception exExpend)
                            {
                                Inventec.Common.Logging.LogSystem.Error("Auto expend pres failed but PACS result saved. ServiceReqId: " + serviceReq.ID);
                                Inventec.Common.Logging.LogSystem.Error(exExpend);
                            }
                            // ========== KET THUC TU DONG KE TIEU HAO ==========
                        }
                    }
                    HIS_SERE_SERV_EXT ext = new HIS_SERE_SERV_EXT();
                    if (ssExt != null)
                    {
                        ext = ssExt;
                    }
                    else
                    {
                        HIS_SERE_SERV_EXT allSSExt = new HisSereServExtGet().GetBySereServId(sereServ.ID);
                        ext = allSSExt;
                    }
                    HisSereServExtUtil.Log(serviceReq, sereServ, ext);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }

        private void Rollback()
        {
            this.createSSExt.RollbackData();
            this.updateSSExt.RollbackData();
            this.startServiceReq.RollbackData();
            this.finishServiceReq.RollbackData();
            this.hisServiceReqUpdateFinish.Rollback();
            this.hisFilmSizeCreate.RollbackData();
        }

        /// <summary>
        /// Tu dong ke tieu hao sau khi PACS auto-finish.
        /// Chi ke khi phong co cau hinh kho tieu hao mac dinh (DEFAULT_EXPEND_MEDI_STOCK_ID)
        /// va dich vu co cau hinh tieu hao (HIS_SERVICE_METY / HIS_SERVICE_MATY).
        /// That bai chi log warning, khong anh huong ket qua PACS.
        /// </summary>
        private void ProcessAutoExpendPres(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                // 1. Lookup execute room config tu cache
                // SERVICE_REQ.EXECUTE_ROOM_ID chinh la HIS_ROOM.ID
                var executeRoom = HisExecuteRoomCFG.DATA != null ? HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == serviceReq.EXECUTE_ROOM_ID) : null;
                
                // 2. Kiem tra phong co cau hinh kho tieu hao mac dinh khong
                if (executeRoom == null || !executeRoom.DEFAULT_EXPEND_MEDI_STOCK_ID.HasValue)
                {
                    return; // Khong cau hinh -> bo qua, khong log (day la truong hop binh thuong)
                }

                long mediStockId = executeRoom.DEFAULT_EXPEND_MEDI_STOCK_ID.Value;
                long requestRoomId = serviceReq.EXECUTE_ROOM_ID;

                // 3. Tao SDO va goi logic ke tieu hao
                ExpendPresSDO expendData = new ExpendPresSDO();
                expendData.RequestRoomId = requestRoomId;
                expendData.MediStockId = mediStockId;
                expendData.ServiceReqId = serviceReq.ID;
                expendData.IsNotCheckWorkPlace = true;
                expendData.RequestDepartmentId = executeRoom.DEPARTMENT_ID;
                // SereServId = null -> ke cho tat ca dich vu trong y lenh

                SubclinicalPresResultSDO resultData = null;
                CommonParam expendParam = new CommonParam();
                bool success = new ExpendPresCreateByConfig(expendParam).Run(expendData, ref resultData);

                if (!success)
                {
                    Inventec.Common.Logging.LogSystem.Warn("Auto expend pres returned false. ServiceReqId: " + serviceReq.ID+ ". Messages: " + expendParam.GetMessage());
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Info("Auto expend pres succeeded. ServiceReqId: " + serviceReq.ID);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
