using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartment;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisExecuteRoom;
using MOS.MANAGER.HisKskContract;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTestSampleType;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.UTILITY;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.Config.CFG;
using MOS.MANAGER.HisPaanPosition;
using MOS.MANAGER.HisPaanLiquid;

namespace MOS.MANAGER.HisServiceReq.Test
{
    partial class HisServiceReqTestGet : GetBase
    {
        internal HisServiceReqTestGet()
            : base()
        {

        }

        internal HisServiceReqTestGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HisTestServiceReqTDO> GetTdo(long createTimeFrom, long createTimeTo, bool? isSpecimen, string roomTypeCode, string kskContractCode, string executeDepartmentCode, bool? hasContract, long? start, long? limit)
        {
            return this.GetTdo(createTimeFrom, createTimeTo, isSpecimen, null, roomTypeCode, null, kskContractCode, executeDepartmentCode, hasContract, start, limit);
        }

        internal List<HisTestServiceReqTDO> GetTdo(long createTimeFrom, long createTimeTo, bool? isSpecimen, string roomTypeCode)
        {
            return this.GetTdo(createTimeFrom, createTimeTo, isSpecimen, null, roomTypeCode, null, null, null, null);
        }

        internal HisTestServiceReqTDO GetTdo(string serviceReqCode, bool? isSpecimen)
        {
            List<HisTestServiceReqTDO> res = this.GetTdo(null, null, isSpecimen, serviceReqCode, null, null, null, null, null, null, null);
            return IsNotNullOrEmpty(res) ? res[0] : null;
        }

        internal List<HisTestServiceReqTDO> GetTdoByTurnCode(string turnCode, bool? isSpecimen)
        {
            if (String.IsNullOrWhiteSpace(turnCode)) return null;
            return this.GetTdo(null, null, isSpecimen, null, null, turnCode, null, null, null, null, null, null);
        }

        internal List<HisTestServiceReqTDO> GetTdoByTreatmentCode(string treatmentCode, bool? isSpecimen)
        {
            if (String.IsNullOrWhiteSpace(treatmentCode)) return null;
            return this.GetTdo(null, null, isSpecimen, null, null, null, null, null, null, null, null, treatmentCode);
        }

        /// <summary>
        /// Phuc vu cung cap api cho 3rd-party
        /// </summary>
        /// <param name="createTimeFrom"></param>
        /// <param name="createTimeTo"></param>
        /// <returns></returns>
        private List<HisTestServiceReqTDO> GetTdo(long? createTimeFrom, long? createTimeTo, bool? isSpecimen, string serviceReqCode, string roomTypeCode, string turnCode, string kskContractCode, string executeDepartmentCode, bool? hasContract, long? start, long? limit, string treatmentCode = null)
        {
            try
            {
                List<HisTestServiceReqTDO> result = null;
                List<long> roomIds = null;
                if (!string.IsNullOrWhiteSpace(roomTypeCode))
                {
                    roomIds = HisExecuteRoomCFG.DATA.Where(o => o.TEST_TYPE_CODE == roomTypeCode).Select(o => o.ROOM_ID).ToList();
                }

                long? kskContractId = null;
                if (!String.IsNullOrWhiteSpace(kskContractCode))
                {
                    //gan 0 de neu sai ma hop dong thi khong tim duoc du lieu
                    kskContractId = 0;
                    HIS_KSK_CONTRACT kskContract = new HisKskContractGet().GetByCode(kskContractCode);
                    if (IsNotNull(kskContract))
                    {
                        kskContractId = kskContract.ID;
                    }
                }

                long? departmentId = null;
                if (!String.IsNullOrWhiteSpace(executeDepartmentCode))
                {
                    //gan 0 de neu sai ma khoa thi khong tim duoc du lieu
                    departmentId = 0;
                    HIS_DEPARTMENT department = HisDepartmentCFG.DATA.FirstOrDefault(o => o.DEPARTMENT_CODE == executeDepartmentCode);
                    if (IsNotNull(department))
                    {
                        departmentId = department.ID;
                    }
                }

                List<HIS_SERVICE_REQ> hisServiceReqs = this.GetData(createTimeFrom, createTimeTo, serviceReqCode, turnCode, treatmentCode, roomIds, kskContractId, departmentId, hasContract);
                if (!IsNotNullOrEmpty(hisServiceReqs) && !String.IsNullOrWhiteSpace(serviceReqCode))
                {
                    hisServiceReqs = this.GetData(serviceReqCode);
                }

                if (IsNotNullOrEmpty(hisServiceReqs))
                {
                    List<long> serviceReqIds = hisServiceReqs.Select(o => o.ID).ToList();
                    List<long> svReqIds = hisServiceReqs.Where(o => o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL).Select(o => o.ID).ToList();

                    List<HIS_SERE_SERV> vHisSereServs = new HisSereServGet().GetByServiceReqIdsAndIsSpecimen(serviceReqIds, isSpecimen);

                    if (!IsNotNullOrEmpty(vHisSereServs))
                    {
                        if (!isSpecimen.HasValue)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongCoDuLieuChiTiet);
                            return null;
                        }

                        if (isSpecimen.HasValue && isSpecimen.Value)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongCoDuLieuChiTietHoacChuaDuocLayMau);
                            return null;
                        }

                        if (isSpecimen.HasValue && !isSpecimen.Value)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_KhongCoDuLieuChiTietHoacDaDuocLayMau);
                            return null;
                        }
                    }

                    List<long> treatmentIds = vHisSereServs != null ? vHisSereServs
                        .Where(o => o.TDL_TREATMENT_ID.HasValue)
                        .Select(o => o.TDL_TREATMENT_ID.Value).Distinct().ToList() : null;

                    List<V_HIS_TREATMENT_FEE_1> treatments = new HisTreatmentGet().GetFeeView1ByIds(treatmentIds);
                    List<HIS_PATIENT_TYPE_ALTER> patientTypeAlters = new HisPatientTypeAlterGet().GetByTreatmentIds(treatmentIds);

                    //Sinh hieu cua cac ho so (cung cap chieu cao, can nang, huyet ap cho LIS Labconn - viec 62057)
                    //Phieu xet nghiem khong gan DHST_ID nen lay theo cac lan do cua ho so, moi nhat truoc.
                    //Thoi gian do = EXECUTE_TIME, trong thi lay CREATE_TIME: nhap tren may tram de trong o thoi gian do,
                    //sinh hieu luu tu Ki-ot, dang ky truc tuyen, kham suc khoe, phieu khang sinh khong co EXECUTE_TIME
                    //nhung van la lan do co nhap gia tri
                    Dictionary<long, List<HIS_DHST>> dhstDict = new Dictionary<long, List<HIS_DHST>>();
                    if (IsNotNullOrEmpty(treatmentIds))
                    {
                        List<HIS_DHST> dhsts = new HisDhstGet().GetByTreatmentIds(treatmentIds);
                        if (IsNotNullOrEmpty(dhsts))
                        {
                            dhstDict = dhsts
                                .Where(t => t.IS_DELETE != Constant.IS_TRUE)
                                .GroupBy(t => t.TREATMENT_ID)
                                .ToDictionary(g => g.Key, g => g.OrderByDescending(t => t.EXECUTE_TIME ?? t.CREATE_TIME ?? 0).ThenByDescending(t => t.ID).ToList());
                        }
                    }

                    List<long> sereServServiceReqIds = vHisSereServs.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).ToList();
                    List<long> srIds = hisServiceReqs.Where(o => o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL).Select(o => o.ID).ToList();

                    List<HIS_KSK_CONTRACT> kskContracts = null;
                    List<long> kskContractIds = hisServiceReqs.Where(o => o.TDL_KSK_CONTRACT_ID.HasValue).Select(s => s.TDL_KSK_CONTRACT_ID.Value).Distinct().ToList();
                    if (kskContractIds != null && kskContractIds.Count > 0)
                    {
                        kskContracts = new HisKskContractGet().GetByIds(kskContractIds);
                    }

                    List<HIS_PAAN_POSITION> paanPositions = null;
                    List<long> paanPositionIds = hisServiceReqs.Where(o => o.PAAN_POSITION_ID.HasValue).Select(s => s.PAAN_POSITION_ID.Value).Distinct().ToList();
                    if (paanPositionIds != null && paanPositionIds.Count > 0)
                    {
                        paanPositions = new HisPaanPositionGet().GetByIds(paanPositionIds);
                    }

                    List<HIS_PAAN_LIQUID> paanLiquids = null;
                    List<long> paanLiquidIds = hisServiceReqs.Where(o => o.PAAN_LIQUID_ID.HasValue).Select(s => s.PAAN_LIQUID_ID.Value).Distinct().ToList();
                    if (paanLiquidIds != null && paanLiquidIds.Count > 0)
                    {
                        HisPaanLiquidFilterQuery liquidFilter = new HisPaanLiquidFilterQuery();
                        liquidFilter.IDs = paanLiquidIds;
                        paanLiquids = new HisPaanLiquidGet().Get(liquidFilter);
                    }
                    List<long> sereServIds = vHisSereServs.Where(o => svReqIds.Contains(o.SERVICE_REQ_ID ?? 0)).Select(o => o.ID).ToList();

                    // Lay ghi chu chi dinh tung dich vu tu HIS_SERE_SERV_EXT (cung cap cho ben thu 3 - LabConn)
                    Dictionary<long, string> sereServNoteDict = new Dictionary<long, string>();
                    if (IsNotNullOrEmpty(vHisSereServs))
                    {
                        List<long> sereServIdsForNote = vHisSereServs.Select(o => o.ID).ToList();
                        List<HIS_SERE_SERV_EXT> sereServExts = new HisSereServExtGet().GetBySereServIds(sereServIdsForNote);
                        if (IsNotNullOrEmpty(sereServExts))
                        {
                            sereServNoteDict = sereServExts
                                .Where(t => !string.IsNullOrWhiteSpace(t.INSTRUCTION_NOTE))
                                .GroupBy(t => t.SERE_SERV_ID)
                                .ToDictionary(g => g.Key, g => g.First().INSTRUCTION_NOTE);
                        }
                    }

                    List<HIS_SERE_SERV_BILL> bills = new HisSereServBillGet().GetNoCancelBySereServIds(sereServIds);
                    List<HIS_SERE_SERV_DEPOSIT> deposits = new HisSereServDepositGet().GetNoCancelBySereServIds(sereServIds);
                    List<HIS_SERE_SERV_DEBT> depts = new HisSereServDebtGet().GetNoCancelBySereServIds(sereServIds);
                    List<long> sereServDepositIds = deposits != null ? deposits.Select(o => o.ID).ToList() : null;
                    List<HIS_SESE_DEPO_REPAY> repays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(sereServDepositIds);

                    HisPatientTypeAlterGet patientTypeAlterGet = new HisPatientTypeAlterGet();
                    HisTestSampleTypeGet testSampleTypeGet = new HisTestSampleTypeGet();
                    result = new List<HisTestServiceReqTDO>();

                    // Tạo biến đếm A và khởi tạo giá trị là 0
                    int A = 0;

                    // Sắp xếp danh sách y lệnh theo thứ tự BARCODE tăng dần, nếu trùng BARCODE thì xếp theo ID tăng dần
                    hisServiceReqs = hisServiceReqs.OrderBy(sr => sr.BARCODE).ThenBy(sr => sr.ID).ToList();
                    foreach (HIS_SERVICE_REQ sr in hisServiceReqs)
                    {
                        List<HIS_SERE_SERV> ss = vHisSereServs != null ? vHisSereServs.Where(o => o.SERVICE_REQ_ID == sr.ID).ToList() : null;
                        V_HIS_TREATMENT_FEE_1 treat = treatments != null ? treatments.Where(o => o.ID == sr.TREATMENT_ID).FirstOrDefault() : null;

                        //Neu he thong co cau hinh khong cho phep lay cac XN chua du vien phi
                        if (LisCFG.LIS_FORBID_NOT_ENOUGH_FEE && sr.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                        {
                            HIS_SERVICE_REQ req = Mapper.Map<HIS_SERVICE_REQ>(sr);
                            //Neu dich vu ko cho phep bat dau thi bo qua
                            if (IsNotNullOrEmpty(ss) && treat != null && !SendIntegratorCheck.IsAllowSend(treat, req, ss, bills, deposits, repays, depts))
                            {
                                //Chi bo sung message khi tim kiem theo ma
                                if (!string.IsNullOrWhiteSpace(serviceReqCode) || !string.IsNullOrWhiteSpace(turnCode))
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_NoVienPhi);
                                }
                                continue;
                            }
                        }

                        if (IsNotNullOrEmpty(ss) && (sereServServiceReqIds.Contains(sr.ID) || srIds.Contains(sr.ID)))
                        {
                            HIS_PATIENT_TYPE_ALTER patientTypeAlter = patientTypeAlterGet
                                .GetApplied(sr.TREATMENT_ID, sr.INTRUCTION_TIME, patientTypeAlters);
                            HIS_TEST_SAMPLE_TYPE testSampleType = sr.TEST_SAMPLE_TYPE_ID.HasValue ? HisTestSampleTypeCFG.DATA.Where(o => o.ID == sr.TEST_SAMPLE_TYPE_ID.Value).FirstOrDefault() : null;

                            // Tăng biến đếm A lên 1 đơn vị
                            A++;
                            // Nếu A lớn hơn hoặc bằng start thì thêm vào danh sách kết quả
                            if (A >= (start ?? 0))
                            {
                                List<HIS_DHST> treatmentDhsts = dhstDict.ContainsKey(sr.TREATMENT_ID) ? dhstDict[sr.TREATMENT_ID] : null;
                                HisTestServiceReqTDO tdo = this.MakeData(patientTypeAlter, testSampleType, ss, sr, kskContracts, paanPositions, paanLiquids, treat, sereServNoteDict, treatmentDhsts);
                                result.Add(tdo);
                            }

                            // Nếu A lớn hơn hoặc bằng start + limit thì dừng xử lý duyệt
                            if (A >= (((start ?? 0) + (limit ?? int.MaxValue)) - 1))
                            {
                                break;
                            }
                        }
                    }
                    int totalCount = (start.HasValue || limit.HasValue) ? hisServiceReqs.Count : result.Count;
                    param.Count = totalCount;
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

        private List<HIS_SERVICE_REQ> GetData(long? createTimeFrom, long? createTimeTo, string serviceReqCode, string turnCode, string treatmentCode, List<long> executeRoomIds, long? kskContractId, long? departmentId, bool? hasContract)
        {
            HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
            filter.INTRUCTION_DATE_FROM = createTimeFrom.HasValue ? Inventec.Common.DateTime.Get.StartDay(createTimeFrom.Value) : null;
            filter.INTRUCTION_DATE_TO = createTimeTo.HasValue ? Inventec.Common.DateTime.Get.StartDay(createTimeTo.Value) : null;
            filter.TDL_KSK_CONTRACT_ID = kskContractId;
            filter.SERVICE_REQ_STT_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL };
            filter.SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL };

            if (LisLabconnCFG.IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE)
            {
                filter.BARCODE__EXACT = serviceReqCode;
            }
            else
            {
                filter.SERVICE_REQ_CODE__EXACT = serviceReqCode;
            }

            filter.ASSIGN_TURN_CODE__EXACT = turnCode;
            filter.TREATMENT_CODE__EXACT = treatmentCode;
            filter.EXECUTE_ROOM_IDs = executeRoomIds;
            filter.IS_NO_EXECUTE = false;

            filter.INTRUCTION_TIME_FROM = createTimeFrom;
            if (IntegratedSystemCFG.INTRUCTION_TIME_MUST_BE_LESS_THAN_SYSTEM_TIME_OPTION)
            {
                long thoiGianHtai = Inventec.Common.DateTime.Get.Now() ?? 0;
                filter.INTRUCTION_TIME_TO = thoiGianHtai;
            }
            else
            {
                filter.INTRUCTION_TIME_TO = createTimeTo;
            }
            filter.EXECUTE_DEPARTMENT_ID = departmentId;
            filter.HAS_TDL_KSK_CONTRACT_ID = hasContract;

            return new HisServiceReqGet().Get(filter);
        }

        /// <summary>
        /// khong goi neu serviceReqCode null vi se gay ton hieu nang
        /// </summary>
        /// <param name="serviceReqCode"></param>
        /// <returns></returns>
        private List<HIS_SERVICE_REQ> GetData(string serviceReqCode)
        {
            HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
            filter.SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__GPBL };
            filter.IS_NO_EXECUTE = false;

            if (LisLabconnCFG.IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE)
            {
                filter.BARCODE__EXACT = serviceReqCode;
            }
            else
            {
                filter.SERVICE_REQ_CODE__EXACT = serviceReqCode;
            }

            if (IntegratedSystemCFG.INTRUCTION_TIME_MUST_BE_LESS_THAN_SYSTEM_TIME_OPTION)
            {
                long thoiGianHtai = Inventec.Common.DateTime.Get.Now() ?? 0;
                filter.INTRUCTION_TIME_TO = thoiGianHtai;
            }

            return new HisServiceReqGet().Get(filter);
        }

        private HisTestServiceReqTDO MakeData(HIS_PATIENT_TYPE_ALTER patientTypeAlter, HIS_TEST_SAMPLE_TYPE testSampleType, List<HIS_SERE_SERV> vHisSereServs, HIS_SERVICE_REQ o, List<HIS_KSK_CONTRACT> kskContracts, List<HIS_PAAN_POSITION> paanPositions, List<HIS_PAAN_LIQUID> paanLiquids, V_HIS_TREATMENT_FEE_1 treat, Dictionary<long, string> sereServNoteDict, List<HIS_DHST> treatmentDhsts)
        {
            HIS_DEPARTMENT department = HisDepartmentCFG.DATA.Where(t => t.ID == o.REQUEST_DEPARTMENT_ID).FirstOrDefault();
            HIS_DEPARTMENT exeDepart = HisDepartmentCFG.DATA.Where(t => t.ID == o.EXECUTE_DEPARTMENT_ID).FirstOrDefault();

            HisTestServiceReqTDO tdo = new HisTestServiceReqTDO();
            if (patientTypeAlter != null)
            {
                HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.Where(t => t.ID == patientTypeAlter.PATIENT_TYPE_ID).FirstOrDefault();
                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(t => t.ID == patientTypeAlter.TREATMENT_TYPE_ID).FirstOrDefault();
                tdo.PatientTypeName = patientType.PATIENT_TYPE_NAME;
                tdo.PatientTypeCode = patientType.PATIENT_TYPE_CODE;
                tdo.TreatmentTypeCode = treatmentType.TREATMENT_TYPE_CODE;
                tdo.TreatmentTypeName = treatmentType.TREATMENT_TYPE_NAME;
                tdo.HeinCardNumber = patientTypeAlter.HEIN_CARD_NUMBER;
                tdo.HeinMediOrgCode = patientTypeAlter.HEIN_MEDI_ORG_CODE;
                tdo.HeinMediOrgName = patientTypeAlter.HEIN_MEDI_ORG_NAME;
                tdo.HeinCardFromTime = patientTypeAlter.HEIN_CARD_FROM_TIME;
                tdo.HeinCardToTime = patientTypeAlter.HEIN_CARD_TO_TIME;
            }
            V_HIS_ROOM room = HisRoomCFG.DATA.Where(x => x.ID == o.REQUEST_ROOM_ID).FirstOrDefault();
            V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(r => r.ID == o.EXECUTE_ROOM_ID);

            tdo.Address = o.TDL_PATIENT_ADDRESS;
            tdo.DateOfBirth = o.TDL_PATIENT_DOB;
            tdo.Gender = o.TDL_PATIENT_GENDER_NAME;
            tdo.IcdCode = o.ICD_CODE;
            tdo.IcdName = o.ICD_NAME;
            tdo.PatientCode = o.TDL_PATIENT_CODE;
            tdo.PatientName = o.TDL_PATIENT_NAME;
            tdo.SamplingNumOrder = o.CALL_SAMPLE_ORDER;
            tdo.IcdSubCode = o.ICD_SUB_CODE;
            tdo.IcdText = o.ICD_TEXT;
            tdo.Note = o.TDL_INSTRUCTION_NOTE;
            if (LisLabconnCFG.IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE)
            {
                tdo.ServiceReqCode = o.BARCODE;
            }
            else
            {
                tdo.ServiceReqCode = o.SERVICE_REQ_CODE;
            }
            tdo.OriginalServiceReqCode = o.SERVICE_REQ_CODE;
            tdo.CreateTime = o.CREATE_TIME.Value;
            tdo.InstructionTime = o.INTRUCTION_TIME;
            tdo.RequestLoginName = o.REQUEST_LOGINNAME;
            tdo.RequestUserName = o.REQUEST_USERNAME;
            string reqDepartmentCodePrefix = LisLabconnCFG.REQUEST_DEPRTMENT_CODE_PREFIX != null ? LisLabconnCFG.REQUEST_DEPRTMENT_CODE_PREFIX : "";
            string reqRoomCodePrefix = LisLabconnCFG.REQUEST_ROOM_CODE_PREFIX != null ? LisLabconnCFG.REQUEST_ROOM_CODE_PREFIX : "";

            tdo.RequestRoomName = room != null ? room.ROOM_NAME : null;
            tdo.RequestRoomCode = room != null ? reqRoomCodePrefix + room.ROOM_CODE : null;
            tdo.RequestDepartmentCode = reqDepartmentCodePrefix + department.DEPARTMENT_CODE;
            tdo.RequestDepartmentName = department.DEPARTMENT_NAME;
            tdo.TreatmentCode = o.TDL_TREATMENT_CODE;
            tdo.TurnCode = o.ASSIGN_TURN_CODE;
            tdo.ExecuteRoomName = exeRoom != null ? exeRoom.ROOM_NAME : null;
            tdo.ExecuteRoomCode = exeRoom != null ? exeRoom.ROOM_CODE : null;
            tdo.ExecuteDepartmentCode = exeDepart != null ? exeDepart.DEPARTMENT_CODE : null;
            tdo.ExecuteDepartmentName = exeDepart != null ? exeDepart.DEPARTMENT_NAME : null;
            tdo.PhoneNumber = !string.IsNullOrEmpty(o.TDL_PATIENT_MOBILE) ? o.TDL_PATIENT_MOBILE : o.TDL_PATIENT_PHONE;
            tdo.TestSampleTypeCode = IsNotNull(testSampleType) ? testSampleType.TEST_SAMPLE_TYPE_CODE : null;
            tdo.TestSampleTypeName = IsNotNull(testSampleType) ? testSampleType.TEST_SAMPLE_TYPE_NAME : null;
            tdo.CmndNumber = o.TDL_PATIENT_CMND_NUMBER;
            tdo.CccdNumber = o.TDL_PATIENT_CCCD_NUMBER;
            tdo.PassportNumber = o.TDL_PATIENT_PASSPORT_NUMBER;
            tdo.NationalName = o.TDL_PATIENT_NATIONAL_NAME;
            //cap cuu va uu tien -> cap cuu -> uu tien-> thuong
            tdo.Priority = (o.PRIORITY ?? 0) + (o.IS_EMERGENCY == Constant.IS_TRUE ? 2 : 0);
            //Nhận giá trị true khi thỏa mãn đồng thời các điều kiện
            //Y lệnh không ở trạng thái hoàn thành(SERVICE_REQ_STT_ID khác 3(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)  trong HIS_SERVICE_REQ)
            //Hoặc thỏa mãn 1 trong các điều kiện
            //Hồ sơ chưa kết thúc điều trị(IS_PAUSE khác 1)
            //Hồ sơ đã kết thúc điều trị(IS_PAUSE = 1) và y lệnh không bắt buộc hoàn thành(IS_NOT_REQUIRED_COMPLETE = 1)
            //Ngước lại nhận giá trị false.
            tdo.AllowUpdateResult = o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT 
                && (treat.IS_PAUSE != Constant.IS_TRUE || (treat.IS_PAUSE == Constant.IS_TRUE && o.IS_NOT_REQUIRED_COMPLETE == Constant.IS_TRUE)) ? true : false;

            HIS_KSK_CONTRACT kskContract = (o.TDL_KSK_CONTRACT_ID.HasValue && kskContracts != null) ? kskContracts.FirstOrDefault(e => e.ID == o.TDL_KSK_CONTRACT_ID.Value) : null;
            tdo.KskContractCode = IsNotNull(kskContract) ? kskContract.KSK_CONTRACT_CODE : null;

            tdo.OriginalBarcode = o.BARCODE;
            tdo.SampleTime = o.SAMPLE_TIME;
            tdo.SampleLoginName = o.SAMPLER_LOGINNAME;
            tdo.SampleUserName = o.SAMPLER_USERNAME;
            tdo.ReceiveSampleLoginname = o.RECEIVE_SAMPLE_LOGINNAME;
            tdo.ReceiveSampleUsername = o.RECEIVE_SAMPLE_USERNAME;
            tdo.ReceiveSampleTime = o.RECEIVE_SAMPLE_TIME;

            HIS_PAAN_POSITION paanPosition = (o.PAAN_POSITION_ID.HasValue && paanPositions != null) ? paanPositions.FirstOrDefault(e => e.ID == o.PAAN_POSITION_ID.Value) : null;
            tdo.PaanPositionCode = IsNotNull(paanPosition) ? paanPosition.PAAN_POSITION_CODE : null;
            tdo.PaanPositionName = IsNotNull(paanPosition) ? paanPosition.PAAN_POSITION_NAME : null;

            HIS_PAAN_LIQUID paanLiquid = (o.PAAN_LIQUID_ID.HasValue && paanLiquids != null) ? paanLiquids.FirstOrDefault(e => e.ID == o.PAAN_LIQUID_ID.Value) : null;
            tdo.PaanLiquidCode = IsNotNull(paanLiquid) ? paanLiquid.PAAN_LIQUID_CODE : null;
            tdo.PaanLiquidName = IsNotNull(paanLiquid) ? paanLiquid.PAAN_LIQUID_NAME : null;
            tdo.LiquidTime = o.LIQUID_TIME;
            //HIS_TREATMENT treatment = new HisTreatmentGet().GetById(o.TREATMENT_ID);
            if (treat != null)
            {
                tdo.InTime = treat.IN_TIME;
                tdo.ClinicalInTime = treat.CLINICAL_IN_TIME;
                if (treat.IS_PAUSE.HasValue && treat.IS_PAUSE == Constant.IS_TRUE)
                {
                    tdo.IsTreatmentFinish = true;
                }
                else tdo.IsTreatmentFinish = false;
            }

            //Thong tin bo sung cho LIS Labconn (viec 62057): khong co du lieu thi giu "" (khoi tao trong TDO)
            tdo.RelativeName = (treat != null ? treat.TDL_PATIENT_RELATIVE_NAME : null) ?? "";
            tdo.AssignReason = o.DESCRIPTION ?? "";
            if (treatmentDhsts != null)
            {
                //Danh sach da sap xep lan do moi nhat truoc; moi truong lay lan do gan nhat co nhap gia tri cua truong do.
                //Gia tri <= 0 coi nhu chua nhap (cung quy uoc voi kiem tra sinh hieu khi ket thuc dieu tri)
                HIS_DHST heightDhst = treatmentDhsts.FirstOrDefault(t => t.HEIGHT.HasValue && t.HEIGHT.Value > 0);
                HIS_DHST weightDhst = treatmentDhsts.FirstOrDefault(t => t.WEIGHT.HasValue && t.WEIGHT.Value > 0);
                HIS_DHST bloodPressureDhst = treatmentDhsts.FirstOrDefault(t => t.BLOOD_PRESSURE_MAX.HasValue && t.BLOOD_PRESSURE_MAX.Value > 0
                    && t.BLOOD_PRESSURE_MIN.HasValue && t.BLOOD_PRESSURE_MIN.Value > 0);
                if (heightDhst != null)
                {
                    tdo.Height = heightDhst.HEIGHT.Value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
                }
                if (weightDhst != null)
                {
                    tdo.Weight = weightDhst.WEIGHT.Value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
                }
                if (bloodPressureDhst != null)
                {
                    tdo.BloodPressure = string.Format("{0}/{1}", bloodPressureDhst.BLOOD_PRESSURE_MAX.Value, bloodPressureDhst.BLOOD_PRESSURE_MIN.Value);
                }
            }

            tdo.TestServiceTypeList = vHisSereServs
                .Select(s => new HisTestServiceTypeTDO
                {
                    TestServiceTypeCode = s.TDL_SERVICE_CODE,
                    TestServiceTypeName = s.TDL_SERVICE_NAME,
                    IsSpecimen = s.IS_SPECIMEN.HasValue
                        && s.IS_SPECIMEN.Value == MOS.UTILITY.Constant.IS_TRUE,
                    SearchCode = string.Format("{0}-{1}-{2}", s.TDL_TREATMENT_CODE, s.TDL_SERVICE_REQ_CODE, s.ID),
                    Note = sereServNoteDict != null && sereServNoteDict.ContainsKey(s.ID) ? sereServNoteDict[s.ID] : null
                }).ToList();
            return tdo;
        }

        internal HisTestDetailTDO GetDetailBySearchCode(string searchCode)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(searchCode))
                {
                    return null;
                }

                string[] splitData = searchCode.Split('-');

                if (splitData.Length < 3)
                {
                    return null;
                }

                if (String.IsNullOrWhiteSpace(splitData[0]) || String.IsNullOrWhiteSpace(splitData[1]) || String.IsNullOrWhiteSpace(splitData[2]))
                {
                    return null;
                }

                HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                ssFilter.TDL_TREATMENT_CODE_EXACT = splitData[0];
                ssFilter.TDL_SERVICE_REQ_CODE_EXACT = splitData[1];
                ssFilter.ID = long.Parse(splitData[2]);
                ssFilter.HAS_EXECUTE = true;
                List<HIS_SERE_SERV> listSereServ = new HisSereServGet().Get(ssFilter);
                if (IsNotNullOrEmpty(listSereServ))
                {
                    HIS_SERE_SERV sereServ = listSereServ.First();
                    HIS_TREATMENT treatment = new HisTreatmentGet().GetById(sereServ.TDL_TREATMENT_ID ?? 0);
                    HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(sereServ.SERVICE_REQ_ID ?? 0);
                    List<V_HIS_SERE_SERV_TEIN> listSereServTein = new HisSereServTeinGet().GetViewBySereServIds(new List<long> { sereServ.ID });

                    return this.MakeDataDetail(treatment, serviceReq, sereServ, listSereServTein);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        private HisTestDetailTDO MakeDataDetail(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, List<V_HIS_SERE_SERV_TEIN> listSereServTein)
        {

            HisTestDetailTDO tdo = new HisTestDetailTDO();
            if (treatment != null)
            {
                HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.FirstOrDefault(t => t.ID == treatment.TDL_PATIENT_TYPE_ID);
                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.FirstOrDefault(t => t.ID == treatment.TDL_TREATMENT_TYPE_ID);
                tdo.PatientTypeName = patientType.PATIENT_TYPE_NAME;
                tdo.PatientTypeCode = patientType.PATIENT_TYPE_CODE;
                tdo.TreatmentTypeCode = treatmentType.TREATMENT_TYPE_CODE;
                tdo.TreatmentTypeName = treatmentType.TREATMENT_TYPE_NAME;
                tdo.HeinCardNumber = treatment.TDL_HEIN_CARD_NUMBER;
                tdo.HeinMediOrgCode = treatment.TDL_HEIN_MEDI_ORG_CODE;
                tdo.HeinMediOrgName = treatment.TDL_HEIN_MEDI_ORG_NAME;
                tdo.Address = treatment.TDL_PATIENT_ADDRESS;
                tdo.DateOfBirth = treatment.TDL_PATIENT_DOB;
                tdo.Gender = treatment.TDL_PATIENT_GENDER_NAME;
                tdo.PatientCode = treatment.TDL_PATIENT_CODE;
                tdo.PatientName = treatment.TDL_PATIENT_NAME;
                tdo.PhoneNumber = !string.IsNullOrEmpty(treatment.TDL_PATIENT_MOBILE) ? treatment.TDL_PATIENT_MOBILE : treatment.TDL_PATIENT_PHONE;
                tdo.CmndNumber = treatment.TDL_PATIENT_CMND_NUMBER;
                tdo.CccdNumber = treatment.TDL_PATIENT_CCCD_NUMBER;
                tdo.PassportNumber = treatment.TDL_PATIENT_PASSPORT_NUMBER;
                tdo.NationalName = treatment.TDL_PATIENT_NATIONAL_NAME;
                tdo.TreatmentCode = treatment.TREATMENT_CODE;
            }

            if (serviceReq != null)
            {
                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(x => x.ID == serviceReq.REQUEST_ROOM_ID);
                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(r => r.ID == serviceReq.EXECUTE_ROOM_ID);

                string reqDepartmentCodePrefix = LisLabconnCFG.REQUEST_DEPRTMENT_CODE_PREFIX != null ? LisLabconnCFG.REQUEST_DEPRTMENT_CODE_PREFIX : "";
                string reqRoomCodePrefix = LisLabconnCFG.REQUEST_ROOM_CODE_PREFIX != null ? LisLabconnCFG.REQUEST_ROOM_CODE_PREFIX : "";

                if (LisLabconnCFG.IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE)
                {
                    tdo.ServiceReqCode = serviceReq.BARCODE;
                }
                else
                {
                    tdo.ServiceReqCode = serviceReq.SERVICE_REQ_CODE;
                }

                tdo.OriginalServiceReqCode = serviceReq.SERVICE_REQ_CODE;
                tdo.CreateTime = serviceReq.CREATE_TIME.Value;
                tdo.InstructionTime = serviceReq.INTRUCTION_TIME;
                tdo.RequestLoginName = serviceReq.REQUEST_LOGINNAME;
                tdo.RequestUserName = serviceReq.REQUEST_USERNAME;
                tdo.TurnCode = serviceReq.ASSIGN_TURN_CODE;
                //cap cuu va uu tien -> cap cuu -> uu tien-> thuong
                tdo.Priority = (serviceReq.PRIORITY ?? 0) + (serviceReq.IS_EMERGENCY == Constant.IS_TRUE ? 2 : 0);
                tdo.SamplingNumOrder = serviceReq.CALL_SAMPLE_ORDER;
                tdo.IcdCode = serviceReq.ICD_CODE;
                tdo.IcdName = serviceReq.ICD_NAME;
                tdo.ExecuteLoginName = serviceReq.EXECUTE_LOGINNAME;
                tdo.ExecuteUserName = serviceReq.EXECUTE_USERNAME;
                tdo.StartTime = serviceReq.START_TIME;
                tdo.FinishTime = serviceReq.FINISH_TIME;
                tdo.IcdSubCode = serviceReq.ICD_SUB_CODE;
                tdo.IcdText = serviceReq.ICD_TEXT;
                tdo.SampleTime = serviceReq.SAMPLE_TIME;
                tdo.SampleLoginName = serviceReq.SAMPLER_LOGINNAME;
                tdo.SampleUserName = serviceReq.SAMPLER_USERNAME;
                tdo.ReceiveSampleTime = serviceReq.RECEIVE_SAMPLE_TIME;
                tdo.ReceiveSampleLoginname = serviceReq.RECEIVE_SAMPLE_LOGINNAME;
                tdo.ReceiveSampleUsername = serviceReq.RECEIVE_SAMPLE_USERNAME;

                if (room != null)
                {
                    tdo.RequestRoomName = room.ROOM_NAME;
                    tdo.RequestRoomCode = reqRoomCodePrefix + room.ROOM_CODE;
                    tdo.RequestDepartmentCode = reqDepartmentCodePrefix + room.DEPARTMENT_CODE;
                    tdo.RequestDepartmentName = room.DEPARTMENT_NAME;
                }

                if (exeRoom != null)
                {
                    tdo.ExecuteRoomName = exeRoom.ROOM_NAME;
                    tdo.ExecuteRoomCode = exeRoom.ROOM_CODE;
                    tdo.ExecuteDepartmentCode = exeRoom.DEPARTMENT_CODE;
                    tdo.ExecuteDepartmentName = exeRoom.DEPARTMENT_NAME;
                    tdo.ExecuteBranchCode = exeRoom.BRANCH_CODE;
                    tdo.ExecuteBranchName = exeRoom.BRANCH_NAME;
                }

                HIS_TEST_SAMPLE_TYPE testSampleType = serviceReq.TEST_SAMPLE_TYPE_ID.HasValue ? new HisTestSampleTypeGet().GetById(serviceReq.TEST_SAMPLE_TYPE_ID.Value) : null;

                tdo.TestSampleTypeCode = IsNotNull(testSampleType) ? testSampleType.TEST_SAMPLE_TYPE_CODE : null;
                tdo.TestSampleTypeName = IsNotNull(testSampleType) ? testSampleType.TEST_SAMPLE_TYPE_NAME : null;
            }

            tdo.ServiceCode = sereServ.TDL_SERVICE_CODE;
            tdo.ServiceName = sereServ.TDL_SERVICE_NAME;

            if (listSereServTein != null && listSereServTein.Count > 0)
            {
                tdo.TestDatas = new List<HisTestDetailResultTDO>();
                foreach (var ssTein in listSereServTein)
                {
                    HisTestDetailResultTDO detail = new HisTestDetailResultTDO();

                    detail.TestIndexCode = ssTein.TEST_INDEX_CODE;
                    detail.TestIndexName = ssTein.TEST_INDEX_NAME;
                    detail.TestIndexUnitName = ssTein.TEST_INDEX_UNIT_NAME;
                    detail.TestIndexGroupCode = ssTein.TEST_INDEX_GROUP_CODE;
                    detail.TestIndexGroupName = ssTein.TEST_INDEX_GROUP_NAME;
                    detail.MachineCode = ssTein.MACHINE_CODE;
                    detail.MachineName = ssTein.MACHINE_NAME;
                    detail.Value = ssTein.VALUE;
                    detail.ResultCode = ssTein.RESULT_CODE;
                    detail.Description = ssTein.DESCRIPTION;
                    detail.Note = ssTein.NOTE;
                    detail.ResultDescription = ssTein.RESULT_DESCRIPTION;

                    tdo.TestDatas.Add(detail);
                }
            }

            return tdo;
        }
    }
}
