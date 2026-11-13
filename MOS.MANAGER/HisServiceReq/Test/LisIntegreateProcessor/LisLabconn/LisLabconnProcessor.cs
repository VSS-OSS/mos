using MOS.UTILITY;
using MOS.TDO;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.Test.SendResultToLabconn;
using MOS.MANAGER.HisServiceReq.Test.LisIntegrateThread;

using Inventec.Core;
using Inventec.Common.Logging;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor.LisLabconn
{
    class LisLabconnProcessor : BusinessBase, ILisProcessor
    {
        internal LisLabconnProcessor()
            : base()
        {
        }

        internal LisLabconnProcessor(CommonParam param)
            : base(param)
        {
        }

        public bool RequestOrder(OrderData data, ref List<string> messages)
        {
            return true;
        }


        public bool DeleteOrder(OrderData data, ref List<string> messages)
        {
            return true;
        }

        public bool UpdatePatientInfo(HIS_PATIENT patient, ref List<string> messages)
        {
            bool result = false;
            try
            {
                LogSystem.Info("Batdau goi api gui thong tin hanh chinh");
                if (IsNotNull(patient))
                {
                    List<HIS_SERVICE_REQ> serviceReqs = null;
                    List<long> executeRoomIds = DataPrepare.GetExecuteRoomId();
                    LogSystem.Info(LogUtil.TraceData("Data executeRoomIds query by exe_room_code send to Labconn:", executeRoomIds));
                    if (IsNotNullOrEmpty(executeRoomIds))
                    {
                        HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                        filter.TDL_PATIENT_ID = patient.ID;
                        filter.EXECUTE_ROOM_IDs = executeRoomIds;
                        filter.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                        filter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN;
                        filter.IS_NOT_SENT__OR__UPDATED = false;

                        serviceReqs = new HisServiceReqGet().Get(filter);
                    }

                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        var data = serviceReqs.GroupBy(o => o.ASSIGN_TURN_CODE);
                        LogSystem.Info(LogUtil.TraceData("data after group by TDL_PATIENT_CODE ASSIGN_TURN_CODE:", data));
                        if (data != null)
                        {
                            foreach (var item in data)
                            {
                                UpdatePatientInfoTDO tdo = new UpdatePatientInfoTDO();
                                tdo.MaHoSo = item.First().ASSIGN_TURN_CODE;
                                tdo.NgayChiDinh = (item.First().INTRUCTION_DATE / 1000000).ToString();
                                tdo.SoBH = item.First().TDL_HEIN_CARD_NUMBER;
                                tdo.MaBN = item.First().TDL_PATIENT_CODE;
                                tdo.HoTen = item.First().TDL_PATIENT_NAME;
                                tdo.NamSinh = long.Parse(item.First().TDL_PATIENT_DOB.ToString().Substring(0, 4));
                                if (item.First().TDL_PATIENT_GENDER_ID.HasValue && item.First().TDL_PATIENT_GENDER_ID.Value == 1)
                                {
                                    tdo.GioiTinh = "F";
                                }
                                else if (item.First().TDL_PATIENT_GENDER_ID.HasValue && item.First().TDL_PATIENT_GENDER_ID.Value == 2)
                                {
                                    tdo.GioiTinh = "M";
                                }
                                else
                                {
                                    tdo.GioiTinh = "O";
                                }
                                tdo.DiaChi = item.First().TDL_PATIENT_ADDRESS;
                                tdo.ChanDoan = item.First().ICD_NAME;
                                tdo.CapCuu = item.First().IS_EMERGENCY == Constant.IS_TRUE ? true : false;

                                LogSystem.Debug(LogUtil.TraceData("Data tdo send to Labconn:", tdo));

                                UpdatePatientInfoV2TDO tdov2 = new UpdatePatientInfoV2TDO();
                                tdov2.Address = patient.VIR_ADDRESS;
                                tdov2.CitizenIdentity = patient.CCCD_NUMBER;
                                tdov2.DateOfBirth = patient.DOB.ToString();
                                tdov2.Email = patient.EMAIL;
                                tdov2.InsureNumber = item.Last().TDL_HEIN_CARD_NUMBER;
                                tdov2.Nationality = patient.NATIONAL_NAME;
                                tdov2.PatientId = patient.PATIENT_CODE;
                                tdov2.PatientName = patient.VIR_PATIENT_NAME;
                                tdov2.PhoneNumber = patient.PHONE;
                                tdov2.Sex = patient.GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE ? "M" : "F";
                                //Lấy ra tất cả các nhóm phòng có phiên bản giá trị 2(Version =2).
                                List<string> lstUrlAddress = LisCFG.LIS_ADDRESSES.Where(o => !string.IsNullOrWhiteSpace(o.Url) && o.Version == (int)LisCFG.LisIntegerateVersion.V2).Select(o => o.Url).Distinct().ToList();
                                LogSystem.Info(LogUtil.TraceData("Data url server send to Labconn:", lstUrlAddress));
                                foreach (var url in lstUrlAddress)
                                {
                                    SendDataToLabconnProcessor v2Sender = new SendDataToLabconnProcessor();
                                    if (v2Sender.SendPatiInfoV2ToLabconn(tdov2, url))
                                    {
                                        LogSystem.Info("Gui sang labconn thanh cong");
                                        result = true;
                                    }
                                    else
                                    {
                                        //vCong 62522: ly do that bai (da gan nguon loi) cua Labconn
                                        IntegrationErrorUtil.Add(param, v2Sender.LastError);
                                    }
                                }

                                V_HIS_EXECUTE_ROOM executeRooom = HisExecuteRoomCFG.DATA.FirstOrDefault(o => o.ROOM_ID == item.First().EXECUTE_ROOM_ID);
                                var urlAddress = executeRooom != null ? LisCFG.LIS_ADDRESSES.FirstOrDefault(o => o.RoomCode == executeRooom.EXECUTE_ROOM_CODE && o.Version != (int)LisCFG.LisIntegerateVersion.V2) : null;
                                if (urlAddress != null && !string.IsNullOrWhiteSpace(urlAddress.Url))
                                {
                                    SendDataToLabconnProcessor v1Sender = new SendDataToLabconnProcessor();
                                    if (v1Sender.SendPatiInfoToLabconn(tdo, urlAddress.Url))
                                    {
                                        LogSystem.Info("Gui sang labconn thanh cong");
                                        result = true;
                                    }
                                    else
                                    {
                                        //vCong 62522: ly do that bai (da gan nguon loi) cua Labconn
                                        IntegrationErrorUtil.Add(param, v1Sender.LastError);
                                    }
                                }
                                else
                                {
                                    LogSystem.Error("Gui yeu cau sang LisLabconn khong lay duoc thong tin dia chi server");
                                }
                            }
                        }
                    }
                }
                LogSystem.Info("Kethuc goi api gui thong tin hanh chinh");
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
            }
            return result;
        }
    }
}
