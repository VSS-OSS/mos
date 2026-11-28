using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBillGoods;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisSereNmse;
using MOS.MANAGER.HisSereServ;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Common.Truncate
{
    class HisServiceReqTruncateCheck : BusinessBase
    {
        private const string HAS_CONNECTION_EMR_CFG = "MOS.HAS_CONNECTION_EMR";

        internal HisServiceReqTruncateCheck()
            : base()
        {
        }

        internal HisServiceReqTruncateCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsValidSereServ(HIS_SERVICE_REQ raw, ref List<HIS_SERE_SERV> allSereServsOfTreatment, ref List<HIS_SERE_SERV> sereServsToDelete)
        {
            try
            {
                allSereServsOfTreatment = new HisSereServGet(param).GetByTreatmentId(raw.TREATMENT_ID);
                var deleteSereServs = allSereServsOfTreatment != null ? allSereServsOfTreatment.Where(o => o.SERVICE_REQ_ID == raw.ID).ToList() : null;
                var deleteSereServIds = deleteSereServs != null ? deleteSereServs.Select(o => o.ID).ToList() : null;
                if (IsNotNullOrEmpty(deleteSereServs))
                {
                    HisSereServCheck sereServCheck = new HisSereServCheck(param);
                    bool valid = true;
                    valid = valid && sereServCheck.IsUnLock(deleteSereServs);
                    valid = valid && sereServCheck.HasNoInvoice(deleteSereServs);//Chi cho phep xoa doi voi cac sere_serv chua co invoice
                    valid = valid && this.IsNotBilledSereServ(deleteSereServs);//Chi cho phep xoa doi voi cac sere_serv chua co invoice
                    valid = valid && sereServCheck.HasNoHeinApproval(deleteSereServs); //da duyet ho so Bao hiem thi ko cho phep sua
                    valid = valid && sereServCheck.HasNoDeposit(deleteSereServIds, false);
                    valid = valid && sereServCheck.HasNoDebt(deleteSereServIds);

                    if (valid)
                    {
                        sereServsToDelete = deleteSereServs;
                        return true;
                    }

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsNotBilledSereServ(List<HIS_SERE_SERV> sereServs)
        {
            try
            {
                if (IsNotNullOrEmpty(sereServs))
                {
                    List<HIS_SERE_SERV_BILL> hasBills = new HisSereServBill.HisSereServBillGet().GetNoCancelBySereServIds(sereServs.Select(o => o.ID).ToList());
                    if (IsNotNullOrEmpty(hasBills))
                    {
                        string serviceNames = string.Join(",", sereServs
                            .Where(o => hasBills.Exists(t => t.SERE_SERV_ID == o.ID))
                            .Select(o => o.TDL_SERVICE_NAME)
                            .Distinct()
                            .ToList());
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereServ_DichVuDaThanhToan___PhaiHuyHoaDonTruoc, serviceNames);
                        return false;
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
        /// Chan huy dich vu da nam trong hoa don con hieu luc (QT15).
        /// Phai huy hoa don truoc roi moi huy duoc dich vu.
        /// Chi chay khi khoa MOS.HIS_TREATMENT.PAY_BEFORE_FINISH_OPTION duoc bat.
        /// </summary>
        internal bool IsNotPaidSereServ(List<HIS_SERE_SERV> sereServsToDelete)
        {
            try
            {
                if (!HisTreatmentCFG.IS_PAY_BEFORE_FINISH)
                {
                    return true;
                }

                if (!IsNotNullOrEmpty(sereServsToDelete))
                {
                    return true;
                }

                List<HIS_SERE_SERV> paidSereServs = sereServsToDelete.Where(o => o.INVOICE_ID.HasValue).ToList();
                if (!IsNotNullOrEmpty(paidSereServs))
                {
                    return true;
                }

                string serviceNames = string.Join(", ", paidSereServs.Select(o => o.TDL_SERVICE_NAME).Where(o => !string.IsNullOrWhiteSpace(o)).Distinct());
                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereServ_DichVuDaThanhToan___PhaiHuyHoaDonTruoc, serviceNames);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        internal bool IsValidSereNmse(HIS_SERVICE_REQ raw, ref List<HIS_SERE_NMSE> sereNmsesToDelete)
        {
            try
            {
                HisSereNmseFilterQuery filter = new HisSereNmseFilterQuery();
                filter.SERVICE_REQ_ID = raw.ID;
                sereNmsesToDelete = new HisSereNmseGet(param).Get(filter);

                if (IsNotNullOrEmpty(sereNmsesToDelete))
                {
                    HisBillGoodsFilterQuery billGoodFilter = new HisBillGoodsFilterQuery();
                    billGoodFilter.SERE_NMSE_IDs = sereNmsesToDelete.Select(o => o.ID).ToList();
                    var lstBillGoods = new HisBillGoodsGet(param).Get(billGoodFilter);
                    if (IsNotNullOrEmpty(lstBillGoods))
                    {
                        List<HIS_SERE_NMSE> lstSereNmseExit = sereNmsesToDelete.Where(o => lstBillGoods.Any(t => t.SERE_NMSE_ID == o.ID)).ToList();
                        if (IsNotNullOrEmpty(lstSereNmseExit))
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereNmse_DaTonTaiHoaDonThanhToanTuongUngVoiDichVu, string.Format(",", lstSereNmseExit.Select(o => o.TDL_NONE_MEDI_SERVICE_NAME)));
                            return false;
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

        internal bool IsValidPrescription(HIS_SERVICE_REQ data, ref HIS_EXP_MEST expMest)
        {
            try
            {
                if (HisServiceReqTypeCFG.PRESCRIPTION_TYPE_IDs.Contains(data.SERVICE_REQ_TYPE_ID))
                {
                    expMest = new HisExpMestGet().GetByServiceReqId(data.ID);

                    if (expMest == null && (HisServiceReqCFG.AUTO_CREATE_SALE_EXP_MEST == HisServiceReqCFG.AutoCreateSaleExpMestOption.OPTION_1 || HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE))
                    {
                        var tmp = new HisExpMestGet().GetByPrescriptionId(data.ID);
                        expMest = IsNotNullOrEmpty(tmp) ? tmp[0] : null;
                    }
                    if (expMest != null)
                    {
                        if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_PhieuXuatDonDaThucXuatKhongChoPhepXoa);
                            return false;
                        }

                        if (expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT && expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_PhieuXuatDonDaDuyetKhongChoPhepXoa);
                            return false;
                        }

                        if (expMest.BILL_ID.HasValue)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_PhieuXuatBanTuongUngDaDuocThanhToan, expMest.EXP_MEST_CODE);
                            return false;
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

        internal bool IsAllow(HisServiceReqSDO data, HIS_SERVICE_REQ raw)
        {
            bool valid = true;
            try
            {
                if (raw.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                {
                    string loginName = ResourceTokenManager.GetLoginName();
                    bool isBedServiceReq = raw.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__G;
                    bool hasDeleteBedServiceReqRight = false;
                    if (isBedServiceReq)
                    {
                        var coltrolRole = new AcsAuthorize.AcsAuthorizeGet().GetControlInRoles();
                        hasDeleteBedServiceReqRight = coltrolRole != null && coltrolRole.Exists(o => o.CONTROL_CODE == "HIS000053");
                    }
                    if (string.IsNullOrWhiteSpace(loginName) ||
                        (!loginName.Equals(raw.CREATOR) &&
                        !loginName.Equals(raw.REQUEST_LOGINNAME) &&
                        !HisEmployeeUtil.IsAdmin() &&
                        !hasDeleteBedServiceReqRight))
                    {
                        //Bat cau hinh thi nguoi cung khoa chi dinh duoc xoa y lenh do nguoi khac chi dinh
                        if (string.IsNullOrWhiteSpace(loginName) || !HisServiceReqCFG.ALLOW_DELETE_BY_SAME_REQUEST_DEPARTMENT)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDoNguoiKhacTaoKhongChoPhepXoa);
                            return false;
                        }
                        if (!this.IsAllowDeleteBySameRequestDepartment(data, raw))
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    WorkPlaceSDO workPlace = null;
                    if (!this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace))
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.KhongCoThongTinPhongLamViec);
                        return false;
                    }
                    if (raw.REQUEST_DEPARTMENT_ID != workPlace.DepartmentId)
                    {
                        HIS_DEPARTMENT depart = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == raw.REQUEST_DEPARTMENT_ID);
                        string name = depart != null ? depart.DEPARTMENT_NAME : "";
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisServiceReq_KhoaDangLamViecKhongPhaiKhoaChiDinh, name);
                        return false;
                    }
                }
                if (raw.RATION_SUM_ID.HasValue)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_PhieuChiDinhSuatAnDaDuocDuyet);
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

        /// <summary>
        /// Xoa y lenh do nguoi khac chi dinh: phong dang lam viec phai thuoc khoa chi dinh,
        /// y lenh chua xu ly va chua co van ban da ky so tren EMR
        /// </summary>
        private bool IsAllowDeleteBySameRequestDepartment(HisServiceReqSDO data, HIS_SERVICE_REQ raw)
        {
            WorkPlaceSDO workPlace = null;
            if (!this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace))
            {
                return false;
            }
            if (raw.REQUEST_DEPARTMENT_ID != workPlace.DepartmentId)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDoNguoiKhacTaoKhongChoPhepXoa);
                return false;
            }
            //Ap dung ca don thuoc (IsAllowStatusForDelete bo qua don thuoc)
            if (raw.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChiChoPhepThucHienKhiChuaBatDau);
                return false;
            }
            return this.HasNoSignedEmrDocument(raw);
        }

        /// <summary>
        /// Y lenh khong co van ban EMR (chua xoa) nao da co nguoi ky.
        /// Khong lay duoc van ban tu EMR thi chan, khong cho qua
        /// </summary>
        private bool HasNoSignedEmrDocument(HIS_SERVICE_REQ raw)
        {
            try
            {
                if (ConfigUtil.GetIntConfig(HAS_CONNECTION_EMR_CFG) != 1)
                {
                    return true;
                }

                string tokenCode = ResourceTokenManager.GetTokenCode();
                if (String.IsNullOrWhiteSpace(tokenCode) || String.IsNullOrWhiteSpace(raw.TDL_TREATMENT_CODE))
                {
                    LogSystem.Warn("HasNoSignedEmrDocument: thieu token hoac TDL_TREATMENT_CODE. SERVICE_REQ_CODE: " + raw.SERVICE_REQ_CODE);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongKiemTraDuocVanBanKySo, raw.SERVICE_REQ_CODE);
                    return false;
                }

                CommonParam emrParam = new CommonParam();
                var consumer = ApiConsumerManager.ApiConsumerStore.EmrConsumer;
                consumer.SetTokenCode(tokenCode);
                EMR.Filter.EmrDocumentFilter filter = new EMR.Filter.EmrDocumentFilter();
                filter.TREATMENT_CODE__EXACT = raw.TDL_TREATMENT_CODE;

                var apiResult = consumer.Get<ApiResultObject<List<EMR.EFMODEL.DataModels.EMR_DOCUMENT>>>(EMR.URI.EmrDocument.GET, emrParam, filter);
                if (apiResult == null || !apiResult.Success)
                {
                    LogSystem.Warn("HasNoSignedEmrDocument: goi " + EMR.URI.EmrDocument.GET + " that bai. SERVICE_REQ_CODE: " + raw.SERVICE_REQ_CODE);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongKiemTraDuocVanBanKySo, raw.SERVICE_REQ_CODE);
                    return false;
                }

                if (IsNotNullOrEmpty(apiResult.Data) && apiResult.Data.Exists(o => o.IS_DELETE != 1
                    && !String.IsNullOrWhiteSpace(o.SIGNERS)
                    && IsHisCodeOfServiceReq(o.HIS_CODE, raw.SERVICE_REQ_CODE)))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_YLenhDaKySoKhongChoPhepXoa, raw.SERVICE_REQ_CODE);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongKiemTraDuocVanBanKySo, raw.SERVICE_REQ_CODE);
                return false;
            }
        }

        /// <summary>
        /// HIS_CODE cua van ban chua "SERVICE_REQ_CODE:{ma y lenh}", ky tu ngay sau ma khong phai chu so
        /// (tranh nhan nham y lenh co ma dai hon bat dau bang ma nay)
        /// </summary>
        private static bool IsHisCodeOfServiceReq(string hisCode, string serviceReqCode)
        {
            if (String.IsNullOrWhiteSpace(hisCode) || String.IsNullOrWhiteSpace(serviceReqCode))
            {
                return false;
            }
            string key = "SERVICE_REQ_CODE:" + serviceReqCode;
            int index = hisCode.IndexOf(key, StringComparison.Ordinal);
            while (index >= 0)
            {
                int next = index + key.Length;
                if (next >= hisCode.Length || hisCode[next] < '0' || hisCode[next] > '9')
                {
                    return true;
                }
                index = hisCode.IndexOf(key, next, StringComparison.Ordinal);
            }
            return false;
        }

        internal bool IsAllowStatusForDelete(HIS_SERVICE_REQ raw)
        {
            bool valid = true;
            try
            {
                //Neu voi cac chi dinh ko phai la don thuoc thi ko cho phep xoa neu don thuoc da bat dau
                if (!HisServiceReqTypeCFG.PRESCRIPTION_TYPE_IDs.Contains(raw.SERVICE_REQ_TYPE_ID) && raw.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChiChoPhepThucHienKhiChuaBatDau);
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

        internal bool IsValidServiceFollow(HIS_SERVICE_REQ raw, List<HIS_SERE_SERV> allSereServsOfTreatment, ref List<HIS_SERVICE_REQ> serviceReqFollow, ref List<HIS_SERE_SERV> sereServsToDelete, ref List<HIS_EXP_MEST> listExpMest)
        {
            try
            {
                if (raw.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM)
                {
                    serviceReqFollow = new HisServiceReqGet().GetByParentId(raw.ID);
                    if (IsNotNullOrEmpty(serviceReqFollow))
                    {
                        foreach (var req in serviceReqFollow)
                        {
                            //Y lệnh DVKT đính kèm có trạng thái “Hoàn thành”, “Đang xử lý”
                            if (!IsAllowStatusForDelete(req))
                            {
                                return false;
                            }

                            // lấy ra đơn để xóa
                            HIS_EXP_MEST expMest = null;
                            if (!IsValidPrescription(req, ref expMest))
                            {
                                return false;
                            }

                            if (IsNotNull(expMest))
                            {
                                if (listExpMest == null)
                                {
                                    listExpMest = new List<HIS_EXP_MEST>();
                                }

                                listExpMest.Add(expMest);
                            }
                        }

                        //Y lệnh DVKT đính kèm có các dịch vụ đã được thanh toán hoặc tạm thu dịch vụ hoặc xuất hóa đơn hoặc chốt nợ
                        if (IsNotNullOrEmpty(allSereServsOfTreatment))
                        {
                            List<long> serviceReqIds = serviceReqFollow.Select(s => s.ID).ToList();
                            List<HIS_SERE_SERV> affectList = allSereServsOfTreatment.Where(o => serviceReqIds.Contains(o.SERVICE_REQ_ID ?? 0)).ToList();
                            if (IsNotNullOrEmpty(affectList))
                            {
                                HisSereServCheck checker = new HisSereServCheck(param);
                                List<long> ssIds = affectList.Select(o => o.ID).ToList();
                                if (!checker.HasNoBill(affectList)
                                    || !checker.HasNoInvoice(affectList)
                                    || !checker.HasNoDebt(affectList)
                                    || !checker.HasNoDeposit(ssIds, true))
                                {
                                    return false;
                                }

                                if (!IsNotNullOrEmpty(sereServsToDelete))
                                {
                                    sereServsToDelete = new List<HIS_SERE_SERV>();
                                }

                                sereServsToDelete.AddRange(affectList);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }

            return true;
        }
    }
}
