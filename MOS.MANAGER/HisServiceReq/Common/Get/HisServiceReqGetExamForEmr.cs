using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisSereServ;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq
{
    partial class HisServiceReqGet : GetBase
    {
        internal List<HisServiceReqExamForEmrTDO> GetExamForEmr(HisServiceReqExamForEmrFilter filter)
        {
            List<HisServiceReqExamForEmrTDO> result = null;
            try
            {
                if (filter.TREATMENT_ID.HasValue || !String.IsNullOrWhiteSpace(filter.TREATMENT_CODE__EXACT))
                {
                    long treatmentId = 0;

                    if (!String.IsNullOrWhiteSpace(filter.TREATMENT_CODE__EXACT))
                    {
                        treatmentId = DAOWorker.SqlDAO.GetSqlSingle<long>("SELECT ID FROM HIS_TREATMENT WHERE TREATMENT_CODE = :param1", filter.TREATMENT_CODE__EXACT);
                    }
                    else
                    {
                        treatmentId = filter.TREATMENT_ID.Value;
                    }

                    if (treatmentId > 0)
                    {
                        result = new List<HisServiceReqExamForEmrTDO>();

                        HisServiceReqViewFilterQuery reqFilter = new HisServiceReqViewFilterQuery();
                        reqFilter.TREATMENT_ID = treatmentId;
                        reqFilter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;

                        List<V_HIS_SERVICE_REQ> lstServiceReq = this.GetView(reqFilter);

                        if (!IsNotNullOrEmpty(lstServiceReq))
                        {
                            return result;
                        }

                        lstServiceReq = lstServiceReq.OrderBy(o => o.INTRUCTION_TIME).ThenBy(o => o.ID).ToList();

                        List<long> dhstIds = lstServiceReq.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value).Distinct().ToList();
                        List<HIS_DHST> lstDhst = null;
                        if (IsNotNullOrEmpty(dhstIds))
                        {
                            HisDhstFilterQuery dhstFilter = new HisDhstFilterQuery();
                            dhstFilter.IDs = dhstIds;
                            lstDhst = new HisDhstGet().Get(dhstFilter);
                        }

                        HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                        ssFilter.SERVICE_REQ_IDs = lstServiceReq.Select(o => o.ID).ToList();
                        List<HIS_SERE_SERV> lstSereServ = new HisSereServGet().Get(ssFilter);

                        foreach (V_HIS_SERVICE_REQ req in lstServiceReq)
                        {
                            HisServiceReqExamForEmrTDO tdo = new HisServiceReqExamForEmrTDO();

                            tdo.ServiceReqId = req.ID;
                            tdo.ServiceReqCode = req.SERVICE_REQ_CODE;
                            HIS_SERE_SERV sereServ = lstSereServ != null ? lstSereServ.FirstOrDefault(o => o.SERVICE_REQ_ID == req.ID) : null;
                            tdo.TenDichVuKham = sereServ != null ? sereServ.TDL_SERVICE_NAME : null;
                            tdo.ThoiGianYLenh = req.INTRUCTION_TIME;
                            tdo.ThoiGianKetThucKham = req.EXAM_END_TIME;
                            tdo.MaPhongKham = req.EXECUTE_ROOM_CODE;
                            tdo.TenPhongKham = req.EXECUTE_ROOM_NAME;
                            tdo.MaKhoa = req.EXECUTE_DEPARTMENT_CODE;
                            tdo.TenKhoa = req.EXECUTE_DEPARTMENT_NAME;
                            tdo.BacSyKham = req.EXECUTE_USERNAME;
                            tdo.TrangThai = req.SERVICE_REQ_STT_ID;
                            tdo.LaCongKhamChinh = req.IS_MAIN_EXAM == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;

                            tdo.LyDoKham = req.HOSPITALIZATION_REASON;
                            tdo.QuaTrinhBenhLy = req.PATHOLOGICAL_PROCESS;
                            tdo.TienSuBanThan = req.PATHOLOGICAL_HISTORY;
                            tdo.TienSuGiaDinh = req.PATHOLOGICAL_HISTORY_FAMILY;
                            tdo.TienSuDiUng = req.HISTORY_ALLERGY;

                            tdo.KhamToanThan = req.FULL_EXAM;
                            tdo.KhamBoPhan = req.PART_EXAM;
                            tdo.KhamTuanHoan = req.PART_EXAM_CIRCULATION;
                            tdo.KhamHoHap = req.PART_EXAM_RESPIRATORY;
                            tdo.KhamTieuHoa = req.PART_EXAM_DIGESTION;
                            tdo.KhamThanTietNieu = req.PART_EXAM_KIDNEY_UROLOGY;
                            tdo.KhamThanKinh = req.PART_EXAM_NEUROLOGICAL;
                            tdo.KhamCoXuongKhop = req.PART_EXAM_MUSCLE_BONE;
                            tdo.KhamTaiMuiHong = !String.IsNullOrEmpty(req.PART_EXAM_ENT) ? req.PART_EXAM_ENT
                                : String.Join(" ", new[] { req.PART_EXAM_EAR, req.PART_EXAM_NOSE, req.PART_EXAM_THROAT }.Where(o => !String.IsNullOrEmpty(o)));
                            tdo.KhamRangHamMat = req.PART_EXAM_STOMATOLOGY;
                            tdo.KhamMat = req.PART_EXAM_EYE;
                            tdo.KhamNoiTiet = req.PART_EXAM_OEND;
                            tdo.KhamTamThan = req.PART_EXAM_MENTAL;
                            tdo.KhamDinhDuong = req.PART_EXAM_NUTRITION;
                            tdo.KhamVanDong = req.PART_EXAM_MOTION;
                            tdo.KhamSanPhuKhoa = req.PART_EXAM_OBSTETRIC;
                            tdo.KhamDaLieu = req.PART_EXAM_DERMATOLOGY;

                            tdo.TomTatKetQuaCLS = req.SUBCLINICAL;
                            tdo.ChanDoanSoBo = req.PROVISIONAL_DIAGNOSIS;
                            tdo.CdChinhMa = req.ICD_CODE;
                            tdo.CdChinhTen = req.ICD_NAME;
                            tdo.CdPhuMa = req.ICD_SUB_CODE;
                            tdo.CdPhuTen = req.ICD_TEXT;
                            tdo.PhuongPhapDieuTri = req.TREATMENT_INSTRUCTION;
                            tdo.HuongDieuTri = req.NEXT_TREATMENT_INSTRUCTION;
                            tdo.ChuY = req.NOTE;

                            HIS_DHST dhst = (req.DHST_ID.HasValue && lstDhst != null) ? lstDhst.FirstOrDefault(o => o.ID == req.DHST_ID.Value) : null;
                            if (dhst != null)
                            {
                                HisExamDhstForEmrTDO dhstTdo = new HisExamDhstForEmrTDO();
                                dhstTdo.ThoiGianDo = dhst.EXECUTE_TIME;
                                dhstTdo.Mach = dhst.PULSE;
                                dhstTdo.NhietDo = dhst.TEMPERATURE;
                                dhstTdo.HuyetApMax = dhst.BLOOD_PRESSURE_MAX;
                                dhstTdo.HuyetApMin = dhst.BLOOD_PRESSURE_MIN;
                                dhstTdo.NhipTho = dhst.BREATH_RATE;
                                dhstTdo.CanNang = dhst.WEIGHT;
                                dhstTdo.ChieuCao = dhst.HEIGHT;
                                dhstTdo.BMI = dhst.VIR_BMI;
                                // SPO2 luu ty le 0-1, tra ve don vi %
                                dhstTdo.SPO2 = dhst.SPO2.HasValue ? dhst.SPO2.Value * 100 : (decimal?)null;
                                dhstTdo.O2 = dhst.O2;
                                dhstTdo.FIO2 = dhst.FIO2;
                                dhstTdo.GCS = dhst.GCS;
                                dhstTdo.AVPU = dhst.AVPU;
                                dhstTdo.VongNguc = dhst.CHEST;
                                dhstTdo.VongBung = dhst.BELLY;
                                tdo.Dhst = dhstTdo;
                            }

                            result.Add(tdo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
