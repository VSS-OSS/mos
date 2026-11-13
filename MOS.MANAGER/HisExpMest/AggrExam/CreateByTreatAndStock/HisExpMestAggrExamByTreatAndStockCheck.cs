using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.UTILITY;

namespace MOS.MANAGER.HisExpMest.AggrExam.ByTreatAndStock
{
    class HisExpMestAggrExamByTreatAndStockCheck : BusinessBase
    {
        private const string EMR_DOCUMENT_COUNT_BY_HIS_CODE = "api/EmrDocument/CountByHisCode";

        internal HisExpMestAggrExamByTreatAndStockCheck()
            : base()
        {
        }

        internal HisExpMestAggrExamByTreatAndStockCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(AggrExamByTreatAndStockSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (string.IsNullOrWhiteSpace(data.TreatmentCode)) throw new ArgumentNullException("data.TreatmentCode");
                if (!IsGreaterThanZero(data.MediStockId)) throw new ArgumentNullException("data.MediStockId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Error(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsValidExpMest(HIS_TREATMENT treatment, long mediStockId, ref List<HIS_EXP_MEST> aggrs)
        {
            bool valid = true;
            try
            {
                HisExpMestFilterQuery filter = new HisExpMestFilterQuery();
                filter.TDL_TREATMENT_ID = treatment.ID;
                //Nếu MOS.HIS_EXP_MEST.AGGR_EXAM_BY_TREATMENT_OPTION = 2 thì xử lý tổng hợp đơn theo hồ sơ. Logic validate, lọc đơn giữ nguyên như cũ , không lọc theo input MediStockId
                if (HisExpMestCFG.AGGR_EXAM_BY_TREATMENT_OPTION != HisExpMestCFG.AggrExamByTreatmentOption.OPTION2)
                {
                    filter.MEDI_STOCK_ID = mediStockId;
                }
                filter.HAS_IS_NOT_TAKEN = false;
                if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                {
                    filter.EXP_MEST_TYPE_IDs = new List<long> { 
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT,
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__PL};
                }
                else
                {
                    filter.EXP_MEST_TYPE_IDs = new List<long> { 
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK,
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK,
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT};
                }

                aggrs = new HisExpMestGet().Get(filter);
                if (!IsNotNullOrEmpty(aggrs))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_KhongCoDonThuoc);
                    return false;
                }
                else
                {
                    if (aggrs.All(o => o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_DonDaDuocPhat);
                        return false;
                    }
                    else if (aggrs.All(o => o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REJECT))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_DonDaTuChoiPhat);
                        return false;
                    }
                    else if (aggrs.All(o => (o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REJECT
                                        || o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_DonDaDuocPhatHoacTuChoiPhat);
                        return false;
                    }

                    List<string> notTaken = aggrs.Where(o => o.IS_NOT_TAKEN == Constant.IS_TRUE).Select(s => s.EXP_MEST_CODE).ToList();
                    if (IsNotNullOrEmpty(notTaken))
                    {
                        string notTakenStr = string.Join(", ", notTaken);
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMest_PhieuXuatDaDuocDanhDauKhongLay, notTakenStr);
                        return false;
                    }

                    List<HIS_EXP_MEST> expMestInTreat = aggrs.Where(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT).ToList();
                    if (IsNotNullOrEmpty(expMestInTreat))
                    {
                        List<long> aggrExpMestIds = expMestInTreat.Where(o => o.AGGR_EXP_MEST_ID.HasValue).Select(s => s.AGGR_EXP_MEST_ID.Value).Distinct().ToList();

                        if (IsNotNullOrEmpty(aggrExpMestIds))
                        {
                            List<long> ids = aggrs.Select(s => s.ID).ToList();
                            List<long> notExists = aggrExpMestIds.Where(o => !ids.Contains(o)).ToList();

                            //Phiếu lĩnh đã tổng hợp cùng hồ sơ khác thì bỏ qua
                            //bỏ chi tiết thuộc phiếu lĩnh khác
                            if (IsNotNullOrEmpty(notExists))
                            {
                                aggrs = aggrs.Where(o => !notExists.Contains(o.AGGR_EXP_MEST_ID ?? 0)).ToList();
                            }

                            //kiểm tra bỏ phiếu lĩnh và phiếu con trạng thái phiếu hoàn thành
                            if (IsNotNullOrEmpty(aggrs))
                            {
                                List<HIS_EXP_MEST> aggrHt = aggrs.Where(o => o.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE && aggrExpMestIds.Contains(o.ID)).ToList();
                                if (IsNotNullOrEmpty(aggrHt))
                                {
                                    List<long> htIds = aggrHt.Select(s => s.ID).ToList();
                                    aggrs = aggrs.Where(o => !htIds.Contains(o.ID)).ToList();
                                    aggrs = aggrs.Where(o => !htIds.Contains(o.AGGR_EXP_MEST_ID ?? 0)).ToList();
                                }
                            }
                        }
                        else
                        {
                            //chỉ tạo phiếu tổng hợp cho 1 loại đơn
                            aggrs = expMestInTreat;
                        }

                        if (!IsNotNullOrEmpty(aggrs))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_KhongCoDonThuoc);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool IsValidTreatmentCode(string treatmentCode, ref HIS_TREATMENT raw)
        {
            bool valid = true;
            try
            {
                if (!String.IsNullOrWhiteSpace(treatmentCode))
                {
                    raw = new HisTreatmentGet().GetByCode(treatmentCode);
                    if (raw == null)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_KhongTimThayThongTinHoSo);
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

        internal bool IsPause(HIS_TREATMENT data)
        {
            bool valid = true;
            try
            {
                //Vien bat cau hinh bo kiem tra dieu kien ket thuc dieu tri tai phong kham
                //thi cho phep cap so thu tu phat thuoc ma khong can ho so da ket thuc kham.
                if (HisExpMestCFG.AGGR_EXAM_SKIP_CHECK_TREATMENT_PAUSE)
                {
                    return true;
                }

                if (!data.IS_PAUSE.HasValue || data.IS_PAUSE.Value != MOS.UTILITY.Constant.IS_TRUE)
                {
                    HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                    filter.TREATMENT_ID = data.ID;
                    filter.IS_MAIN_EXAM = true;
                    var mainReqs = new HisServiceReqGet().Get(filter);

                    V_HIS_EXECUTE_ROOM exeRoom = mainReqs != null ? HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == mainReqs.FirstOrDefault().EXECUTE_ROOM_ID) : null;
                    string exeRoomName = exeRoom != null ? exeRoom.EXECUTE_ROOM_NAME : "";
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_BenhNhanChuaKetThucDieuTriTaiPhongKham, exeRoomName);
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
        /// Kiem tra don thuoc cua ho so da duoc ky so thanh cong hay chua.
        /// Chi chay khi vien bat cau hinh MOS.HIS_EXP_MEST.AGGR_EXAM_BY_TREATMENT.CHECK_PRESCRIPTION_SIGNED = 1.
        ///
        /// Tai lieu ky so cua don thuoc duoc EMR luu kem ma y lenh trong HIS_CODE
        /// (dang "... SERVICE_REQ_CODE:{ma y lenh} ..."), nen tra cuu theo ma y lenh cua tung don.
        /// Don khong co ma y lenh (phieu tong hop do he thong tao, don tao tay) thi bo qua,
        /// tranh chan oan nguoi benh.
        /// </summary>
        internal bool IsPrescriptionSigned(HIS_TREATMENT treatment, List<HIS_EXP_MEST> aggrs)
        {
            bool valid = true;
            try
            {
                if (!HisExpMestCFG.AGGR_EXAM_CHECK_PRESCRIPTION_SIGNED)
                {
                    return true;
                }
                if (treatment == null || !IsNotNullOrEmpty(aggrs))
                {
                    return true;
                }

                List<string> serviceReqCodes = aggrs
                    .Where(o => !String.IsNullOrWhiteSpace(o.TDL_SERVICE_REQ_CODE))
                    .Select(o => o.TDL_SERVICE_REQ_CODE)
                    .Distinct()
                    .ToList();
                if (!IsNotNullOrEmpty(serviceReqCodes))
                {
                    return true;
                }

                foreach (string serviceReqCode in serviceReqCodes)
                {
                    long? signedCount = this.CountSignedDocument(treatment.TREATMENT_CODE, serviceReqCode);
                    if (!signedCount.HasValue)
                    {
                        //Khong hoi duoc EMR (mat ket noi, loi dich vu): khong chan nguoi benh lay so,
                        //chi ghi log de doi soat. Tranh su co EMR lam un u tai quay phat thuoc.
                        LogSystem.Warn(String.Format(
                            "AggrExamByTreatAndStock: khong lay duoc trang thai ky so tu EMR. TREATMENT_CODE={0}, SERVICE_REQ_CODE={1}. Bo qua kiem tra ky so.",
                            treatment.TREATMENT_CODE, serviceReqCode));
                        continue;
                    }
                    if (signedCount.Value <= 0)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_DonThuocChuaDuocKySo);
                        return false;
                    }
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
        /// Dem so tai lieu EMR cua ma y lenh da co nguoi ky va khong bi tu choi ky.
        /// Tra null neu khong goi duoc EMR.
        /// </summary>
        private long? CountSignedDocument(string treatmentCode, string serviceReqCode)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(treatmentCode) || String.IsNullOrWhiteSpace(serviceReqCode))
                {
                    return null;
                }

                EMR.Filter.EmrDocumentCountByHisCodeFilter filter = new EMR.Filter.EmrDocumentCountByHisCodeFilter();
                filter.TreatmentCodeExact = treatmentCode;
                filter.HisCode = String.Format("SERVICE_REQ_CODE:{0}", serviceReqCode);
                filter.HasSigner = true;
                filter.NotReject = true;

                CommonParam emrParam = new CommonParam();
                var apiResult = ApiConsumerManager.ApiConsumerStore.EmrConsumer
                    .Get<ApiResultObject<long?>>(EMR_DOCUMENT_COUNT_BY_HIS_CODE, emrParam, filter);

                if (apiResult == null || !apiResult.Success)
                {
                    return null;
                }
                return apiResult.Data ?? 0;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }
    }
}
