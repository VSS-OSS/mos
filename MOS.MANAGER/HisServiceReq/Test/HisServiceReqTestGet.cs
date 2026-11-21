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
using Inventec.Common.DateTime;
using MOS.Filter;
using MOS.LibraryMessage;
using System.Globalization;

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
                List<HisTestServiceReqTDO> list = null;
                List<long> executeRoomIds = null;
                if (!string.IsNullOrWhiteSpace(roomTypeCode))
                {
                    executeRoomIds = (from o in HisExecuteRoomCFG.DATA
                        where o.TEST_TYPE_CODE == roomTypeCode
                        select o.ROOM_ID).ToList();
                }
                long? kskContractId = null;
                if (!string.IsNullOrWhiteSpace(kskContractCode))
                {
                    kskContractId = 0L;
                    HIS_KSK_CONTRACT byCode = new HisKskContractGet().GetByCode(kskContractCode);
                    if (IsNotNull(byCode))
                    {
                        kskContractId = byCode.ID;
                    }
                }
                long? departmentId = null;
                if (!string.IsNullOrWhiteSpace(executeDepartmentCode))
                {
                    departmentId = 0L;
                    HIS_DEPARTMENT hIS_DEPARTMENT = HisDepartmentCFG.DATA.FirstOrDefault((HIS_DEPARTMENT o) => o.DEPARTMENT_CODE == executeDepartmentCode);
                    if (IsNotNull(hIS_DEPARTMENT))
                    {
                        departmentId = hIS_DEPARTMENT.ID;
                    }
                }
                List<HIS_SERVICE_REQ> data = GetData(createTimeFrom, createTimeTo, serviceReqCode, turnCode, treatmentCode, executeRoomIds, kskContractId, departmentId, hasContract);
                if (!IsNotNullOrEmpty(data) && !string.IsNullOrWhiteSpace(serviceReqCode))
                {
                    data = GetData(serviceReqCode);
                }
                if (IsNotNullOrEmpty(data))
                {
                    List<long> serviceReqIds = data.Select((HIS_SERVICE_REQ o) => o.ID).ToList();
                    List<long> svReqIds = (from o in data
                        where o.SERVICE_REQ_STT_ID == 1
                        select o.ID).ToList();
                    List<HIS_SERE_SERV> byServiceReqIdsAndIsSpecimen = new HisSereServGet().GetByServiceReqIdsAndIsSpecimen(serviceReqIds, isSpecimen);
                    if (!IsNotNullOrEmpty(byServiceReqIdsAndIsSpecimen))
                    {
                        if (!isSpecimen.HasValue)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisServiceReq_KhongCoDuLieuChiTiet);
                            return null;
                        }
                        if (isSpecimen.HasValue && isSpecimen.Value)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisServiceReq_KhongCoDuLieuChiTietHoacChuaDuocLayMau);
                            return null;
                        }
                        if (isSpecimen.HasValue && !isSpecimen.Value)
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisServiceReq_KhongCoDuLieuChiTietHoacDaDuocLayMau);
                            return null;
                        }
                    }
                    List<long> list2 = byServiceReqIdsAndIsSpecimen?.Where((HIS_SERE_SERV o) => o.TDL_TREATMENT_ID.HasValue).Select((HIS_SERE_SERV o) => o.TDL_TREATMENT_ID.Value).Distinct()
                        .ToList();
                    List<V_HIS_TREATMENT_FEE_1> feeView1ByIds = new HisTreatmentGet().GetFeeView1ByIds(list2);
                    List<HIS_PATIENT_TYPE_ALTER> byTreatmentIds = new HisPatientTypeAlterGet().GetByTreatmentIds(list2);
                    Dictionary<long, List<HIS_DHST>> dictionary = new Dictionary<long, List<HIS_DHST>>();
                    if (IsNotNullOrEmpty(list2))
                    {
                        List<HIS_DHST> byTreatmentIds2 = new HisDhstGet().GetByTreatmentIds(list2);
                        if (IsNotNullOrEmpty(byTreatmentIds2))
                        {
                            dictionary = (from t in byTreatmentIds2
                                where t.IS_DELETE != 1
                                group t by t.TREATMENT_ID).ToDictionary((IGrouping<long, HIS_DHST> g) => g.Key, (IGrouping<long, HIS_DHST> g) => (from t in g
                                orderby t.EXECUTE_TIME ?? t.CREATE_TIME.GetValueOrDefault() descending, t.ID descending
                                select t).ToList());
                        }
                    }
                    List<long> list3 = (from o in byServiceReqIdsAndIsSpecimen
                        where o.SERVICE_REQ_ID.HasValue
                        select o.SERVICE_REQ_ID.Value).ToList();
                    List<long> list4 = (from o in data
                        where o.SERVICE_REQ_STT_ID == 2
                        select o.ID).ToList();
                    List<HIS_KSK_CONTRACT> kskContracts = null;
                    List<long> list5 = (from s in data
                        where s.TDL_KSK_CONTRACT_ID.HasValue
                        select s.TDL_KSK_CONTRACT_ID.Value).Distinct().ToList();
                    if (list5 != null && list5.Count > 0)
                    {
                        kskContracts = new HisKskContractGet().GetByIds(list5);
                    }
                    List<HIS_PAAN_POSITION> paanPositions = null;
                    List<long> list6 = (from s in data
                        where s.PAAN_POSITION_ID.HasValue
                        select s.PAAN_POSITION_ID.Value).Distinct().ToList();
                    if (list6 != null && list6.Count > 0)
                    {
                        paanPositions = new HisPaanPositionGet().GetByIds(list6);
                    }
                    List<HIS_PAAN_LIQUID> paanLiquids = null;
                    List<long> list7 = (from s in data
                        where s.PAAN_LIQUID_ID.HasValue
                        select s.PAAN_LIQUID_ID.Value).Distinct().ToList();
                    if (list7 != null && list7.Count > 0)
                    {
                        HisPaanLiquidFilterQuery hisPaanLiquidFilterQuery = new HisPaanLiquidFilterQuery();
                        hisPaanLiquidFilterQuery.IDs = list7;
                        paanLiquids = new HisPaanLiquidGet().Get(hisPaanLiquidFilterQuery);
                    }
                    List<long> sereServIds = (from o in byServiceReqIdsAndIsSpecimen
                        where svReqIds.Contains(o.SERVICE_REQ_ID.GetValueOrDefault())
                        select o.ID).ToList();
                    Dictionary<long, string> sereServNoteDict = new Dictionary<long, string>();
                    if (IsNotNullOrEmpty(byServiceReqIdsAndIsSpecimen))
                    {
                        List<long> sereServIds2 = byServiceReqIdsAndIsSpecimen.Select((HIS_SERE_SERV o) => o.ID).ToList();
                        List<HIS_SERE_SERV_EXT> bySereServIds = new HisSereServExtGet().GetBySereServIds(sereServIds2);
                        if (IsNotNullOrEmpty(bySereServIds))
                        {
                            sereServNoteDict = (from t in bySereServIds
                                where !string.IsNullOrWhiteSpace(t.INSTRUCTION_NOTE)
                                group t by t.SERE_SERV_ID).ToDictionary((IGrouping<long, HIS_SERE_SERV_EXT> g) => g.Key, (IGrouping<long, HIS_SERE_SERV_EXT> g) => g.First().INSTRUCTION_NOTE);
                        }
                    }
                    List<HIS_SERE_SERV_BILL> noCancelBySereServIds = new HisSereServBillGet().GetNoCancelBySereServIds(sereServIds);
                    List<HIS_SERE_SERV_DEPOSIT> noCancelBySereServIds2 = new HisSereServDepositGet().GetNoCancelBySereServIds(sereServIds);
                    List<HIS_SERE_SERV_DEBT> noCancelBySereServIds3 = new HisSereServDebtGet().GetNoCancelBySereServIds(sereServIds);
                    List<long> sereServDepositIds = noCancelBySereServIds2?.Select((HIS_SERE_SERV_DEPOSIT o) => o.ID).ToList();
                    List<HIS_SESE_DEPO_REPAY> noCancelBySereServDepositIds = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(sereServDepositIds);
                    HisPatientTypeAlterGet hisPatientTypeAlterGet = new HisPatientTypeAlterGet();
                    HisTestSampleTypeGet hisTestSampleTypeGet = new HisTestSampleTypeGet();
                    list = new List<HisTestServiceReqTDO>();
                    int num = 0;
                    data = (from hIS_SERVICE_REQ in data
                        orderby hIS_SERVICE_REQ.BARCODE, hIS_SERVICE_REQ.ID
                        select hIS_SERVICE_REQ).ToList();
                    foreach (HIS_SERVICE_REQ sr in data)
                    {
                        List<HIS_SERE_SERV> list8 = byServiceReqIdsAndIsSpecimen?.Where((HIS_SERE_SERV o) => o.SERVICE_REQ_ID == sr.ID).ToList();
                        V_HIS_TREATMENT_FEE_1 v_HIS_TREATMENT_FEE_ = feeView1ByIds?.Where((V_HIS_TREATMENT_FEE_1 o) => o.ID == sr.TREATMENT_ID).FirstOrDefault();
                        if (LisCFG.LIS_FORBID_NOT_ENOUGH_FEE && sr.SERVICE_REQ_STT_ID == 1)
                        {
                            HIS_SERVICE_REQ sr2 = Mapper.Map<HIS_SERVICE_REQ>(sr);
                            if (IsNotNullOrEmpty(list8) && v_HIS_TREATMENT_FEE_ != null && !SendIntegratorCheck.IsAllowSend(v_HIS_TREATMENT_FEE_, sr2, list8, noCancelBySereServIds, noCancelBySereServIds2, noCancelBySereServDepositIds, noCancelBySereServIds3))
                            {
                                if (!string.IsNullOrWhiteSpace(serviceReqCode) || !string.IsNullOrWhiteSpace(turnCode))
                                {
                                    MessageUtil.SetMessage(base.param, Message.Enum.HisServiceReq_NoVienPhi);
                                }
                                continue;
                            }
                        }
                        if (IsNotNullOrEmpty(list8) && (list3.Contains(sr.ID) || list4.Contains(sr.ID)))
                        {
                            HIS_PATIENT_TYPE_ALTER applied = hisPatientTypeAlterGet.GetApplied(sr.TREATMENT_ID, sr.INTRUCTION_TIME, byTreatmentIds);
                            HIS_TEST_SAMPLE_TYPE testSampleType = (sr.TEST_SAMPLE_TYPE_ID.HasValue ? HisTestSampleTypeCFG.DATA.Where((HIS_TEST_SAMPLE_TYPE o) => o.ID == sr.TEST_SAMPLE_TYPE_ID.Value).FirstOrDefault() : null);
                            num++;
                            if (num >= start.GetValueOrDefault())
                            {
                                List<HIS_DHST> treatmentDhsts = (dictionary.ContainsKey(sr.TREATMENT_ID) ? dictionary[sr.TREATMENT_ID] : null);
                                HisTestServiceReqTDO item = MakeData(applied, testSampleType, list8, sr, kskContracts, paanPositions, paanLiquids, v_HIS_TREATMENT_FEE_, sereServNoteDict, treatmentDhsts);
                                list.Add(item);
                            }
                            if (num >= start.GetValueOrDefault() + (limit ?? int.MaxValue) - 1)
                            {
                                break;
                            }
                        }
                    }
                    int value = ((start.HasValue || limit.HasValue) ? data.Count : list.Count);
                    base.param.Count = value;
                }
                return list;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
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
            HIS_DEPARTMENT hIS_DEPARTMENT = HisDepartmentCFG.DATA.Where((HIS_DEPARTMENT t) => t.ID == o.REQUEST_DEPARTMENT_ID).FirstOrDefault();
            HIS_DEPARTMENT hIS_DEPARTMENT2 = HisDepartmentCFG.DATA.Where((HIS_DEPARTMENT t) => t.ID == o.EXECUTE_DEPARTMENT_ID).FirstOrDefault();
            HisTestServiceReqTDO hisTestServiceReqTDO = new HisTestServiceReqTDO();
            if (patientTypeAlter != null)
            {
                HIS_PATIENT_TYPE hIS_PATIENT_TYPE = HisPatientTypeCFG.DATA.Where((HIS_PATIENT_TYPE t) => t.ID == patientTypeAlter.PATIENT_TYPE_ID).FirstOrDefault();
                HIS_TREATMENT_TYPE hIS_TREATMENT_TYPE = HisTreatmentTypeCFG.DATA.Where((HIS_TREATMENT_TYPE t) => t.ID == patientTypeAlter.TREATMENT_TYPE_ID).FirstOrDefault();
                hisTestServiceReqTDO.PatientTypeName = hIS_PATIENT_TYPE.PATIENT_TYPE_NAME;
                hisTestServiceReqTDO.PatientTypeCode = hIS_PATIENT_TYPE.PATIENT_TYPE_CODE;
                hisTestServiceReqTDO.TreatmentTypeCode = hIS_TREATMENT_TYPE.TREATMENT_TYPE_CODE;
                hisTestServiceReqTDO.TreatmentTypeName = hIS_TREATMENT_TYPE.TREATMENT_TYPE_NAME;
                hisTestServiceReqTDO.HeinCardNumber = patientTypeAlter.HEIN_CARD_NUMBER;
                hisTestServiceReqTDO.HeinMediOrgCode = patientTypeAlter.HEIN_MEDI_ORG_CODE;
                hisTestServiceReqTDO.HeinMediOrgName = patientTypeAlter.HEIN_MEDI_ORG_NAME;
                hisTestServiceReqTDO.HeinCardFromTime = patientTypeAlter.HEIN_CARD_FROM_TIME;
                hisTestServiceReqTDO.HeinCardToTime = patientTypeAlter.HEIN_CARD_TO_TIME;
            }
            V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.Where((V_HIS_ROOM x) => x.ID == o.REQUEST_ROOM_ID).FirstOrDefault();
            V_HIS_ROOM v_HIS_ROOM2 = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM r) => r.ID == o.EXECUTE_ROOM_ID);
            hisTestServiceReqTDO.Address = o.TDL_PATIENT_ADDRESS;
            hisTestServiceReqTDO.DateOfBirth = o.TDL_PATIENT_DOB;
            hisTestServiceReqTDO.Gender = o.TDL_PATIENT_GENDER_NAME;
            hisTestServiceReqTDO.IcdCode = o.ICD_CODE;
            hisTestServiceReqTDO.IcdName = o.ICD_NAME;
            hisTestServiceReqTDO.PatientCode = o.TDL_PATIENT_CODE;
            hisTestServiceReqTDO.PatientName = o.TDL_PATIENT_NAME;
            hisTestServiceReqTDO.SamplingNumOrder = o.CALL_SAMPLE_ORDER;
            hisTestServiceReqTDO.IcdSubCode = o.ICD_SUB_CODE;
            hisTestServiceReqTDO.IcdText = o.ICD_TEXT;
            hisTestServiceReqTDO.Note = o.TDL_INSTRUCTION_NOTE;
            if (LisLabconnCFG.IS_USING_SID_INSTEAD_OF_SERVICE_REQ_CODE)
            {
                hisTestServiceReqTDO.ServiceReqCode = o.BARCODE;
            }
            else
            {
                hisTestServiceReqTDO.ServiceReqCode = o.SERVICE_REQ_CODE;
            }
            hisTestServiceReqTDO.OriginalServiceReqCode = o.SERVICE_REQ_CODE;
            hisTestServiceReqTDO.CreateTime = o.CREATE_TIME.Value;
            hisTestServiceReqTDO.InstructionTime = o.INTRUCTION_TIME;
            hisTestServiceReqTDO.RequestLoginName = o.REQUEST_LOGINNAME;
            hisTestServiceReqTDO.RequestUserName = o.REQUEST_USERNAME;
            string text = ((LisLabconnCFG.REQUEST_DEPRTMENT_CODE_PREFIX != null) ? LisLabconnCFG.REQUEST_DEPRTMENT_CODE_PREFIX : "");
            string text2 = ((LisLabconnCFG.REQUEST_ROOM_CODE_PREFIX != null) ? LisLabconnCFG.REQUEST_ROOM_CODE_PREFIX : "");
            hisTestServiceReqTDO.RequestRoomName = v_HIS_ROOM?.ROOM_NAME;
            hisTestServiceReqTDO.RequestRoomCode = ((v_HIS_ROOM != null) ? (text2 + v_HIS_ROOM.ROOM_CODE) : null);
            hisTestServiceReqTDO.RequestDepartmentCode = text + hIS_DEPARTMENT.DEPARTMENT_CODE;
            hisTestServiceReqTDO.RequestDepartmentName = hIS_DEPARTMENT.DEPARTMENT_NAME;
            hisTestServiceReqTDO.TreatmentCode = o.TDL_TREATMENT_CODE;
            hisTestServiceReqTDO.TurnCode = o.ASSIGN_TURN_CODE;
            hisTestServiceReqTDO.ExecuteRoomName = v_HIS_ROOM2?.ROOM_NAME;
            hisTestServiceReqTDO.ExecuteRoomCode = v_HIS_ROOM2?.ROOM_CODE;
            hisTestServiceReqTDO.ExecuteDepartmentCode = hIS_DEPARTMENT2?.DEPARTMENT_CODE;
            hisTestServiceReqTDO.ExecuteDepartmentName = hIS_DEPARTMENT2?.DEPARTMENT_NAME;
            hisTestServiceReqTDO.PhoneNumber = ((!string.IsNullOrEmpty(o.TDL_PATIENT_MOBILE)) ? o.TDL_PATIENT_MOBILE : o.TDL_PATIENT_PHONE);
            hisTestServiceReqTDO.TestSampleTypeCode = (IsNotNull(testSampleType) ? testSampleType.TEST_SAMPLE_TYPE_CODE : null);
            hisTestServiceReqTDO.TestSampleTypeName = (IsNotNull(testSampleType) ? testSampleType.TEST_SAMPLE_TYPE_NAME : null);
            hisTestServiceReqTDO.CmndNumber = o.TDL_PATIENT_CMND_NUMBER;
            hisTestServiceReqTDO.CccdNumber = o.TDL_PATIENT_CCCD_NUMBER;
            hisTestServiceReqTDO.PassportNumber = o.TDL_PATIENT_PASSPORT_NUMBER;
            hisTestServiceReqTDO.NationalName = o.TDL_PATIENT_NATIONAL_NAME;
            hisTestServiceReqTDO.Priority = o.PRIORITY.GetValueOrDefault() + ((o.IS_EMERGENCY == 1) ? 2 : 0);
            hisTestServiceReqTDO.AllowUpdateResult = ((o.SERVICE_REQ_STT_ID != 3 && (treat.IS_PAUSE != 1 || (treat.IS_PAUSE == 1 && o.IS_NOT_REQUIRED_COMPLETE == 1))) ? true : false);
            HIS_KSK_CONTRACT hIS_KSK_CONTRACT = ((o.TDL_KSK_CONTRACT_ID.HasValue && kskContracts != null) ? kskContracts.FirstOrDefault((HIS_KSK_CONTRACT e) => e.ID == o.TDL_KSK_CONTRACT_ID.Value) : null);
            hisTestServiceReqTDO.KskContractCode = (IsNotNull(hIS_KSK_CONTRACT) ? hIS_KSK_CONTRACT.KSK_CONTRACT_CODE : null);
            hisTestServiceReqTDO.OriginalBarcode = o.BARCODE;
            hisTestServiceReqTDO.SampleTime = o.SAMPLE_TIME;
            hisTestServiceReqTDO.SampleLoginName = o.SAMPLER_LOGINNAME;
            hisTestServiceReqTDO.SampleUserName = o.SAMPLER_USERNAME;
            hisTestServiceReqTDO.ReceiveSampleLoginname = o.RECEIVE_SAMPLE_LOGINNAME;
            hisTestServiceReqTDO.ReceiveSampleUsername = o.RECEIVE_SAMPLE_USERNAME;
            hisTestServiceReqTDO.ReceiveSampleTime = o.RECEIVE_SAMPLE_TIME;
            HIS_PAAN_POSITION hIS_PAAN_POSITION = ((o.PAAN_POSITION_ID.HasValue && paanPositions != null) ? paanPositions.FirstOrDefault((HIS_PAAN_POSITION e) => e.ID == o.PAAN_POSITION_ID.Value) : null);
            hisTestServiceReqTDO.PaanPositionCode = (IsNotNull(hIS_PAAN_POSITION) ? hIS_PAAN_POSITION.PAAN_POSITION_CODE : null);
            hisTestServiceReqTDO.PaanPositionName = (IsNotNull(hIS_PAAN_POSITION) ? hIS_PAAN_POSITION.PAAN_POSITION_NAME : null);
            HIS_PAAN_LIQUID hIS_PAAN_LIQUID = ((o.PAAN_LIQUID_ID.HasValue && paanLiquids != null) ? paanLiquids.FirstOrDefault((HIS_PAAN_LIQUID e) => e.ID == o.PAAN_LIQUID_ID.Value) : null);
            hisTestServiceReqTDO.PaanLiquidCode = (IsNotNull(hIS_PAAN_LIQUID) ? hIS_PAAN_LIQUID.PAAN_LIQUID_CODE : null);
            hisTestServiceReqTDO.PaanLiquidName = (IsNotNull(hIS_PAAN_LIQUID) ? hIS_PAAN_LIQUID.PAAN_LIQUID_NAME : null);
            hisTestServiceReqTDO.LiquidTime = o.LIQUID_TIME;
            if (treat != null)
            {
                hisTestServiceReqTDO.InTime = treat.IN_TIME;
                hisTestServiceReqTDO.ClinicalInTime = treat.CLINICAL_IN_TIME;
                if (treat.IS_PAUSE.HasValue && treat.IS_PAUSE == 1)
                {
                    hisTestServiceReqTDO.IsTreatmentFinish = true;
                }
                else
                {
                    hisTestServiceReqTDO.IsTreatmentFinish = false;
                }
            }
            hisTestServiceReqTDO.RelativeName = treat?.TDL_PATIENT_RELATIVE_NAME ?? "";
            hisTestServiceReqTDO.AssignReason = o.DESCRIPTION ?? "";
            if (treatmentDhsts != null)
            {
                HIS_DHST hIS_DHST = treatmentDhsts.FirstOrDefault((HIS_DHST t) => t.HEIGHT.HasValue && t.HEIGHT.Value > 0m);
                HIS_DHST hIS_DHST2 = treatmentDhsts.FirstOrDefault((HIS_DHST t) => t.WEIGHT.HasValue && t.WEIGHT.Value > 0m);
                HIS_DHST hIS_DHST3 = treatmentDhsts.FirstOrDefault((HIS_DHST t) => t.BLOOD_PRESSURE_MAX.HasValue && t.BLOOD_PRESSURE_MAX.Value > 0 && t.BLOOD_PRESSURE_MIN.HasValue && t.BLOOD_PRESSURE_MIN.Value > 0);
                if (hIS_DHST != null)
                {
                    hisTestServiceReqTDO.Height = hIS_DHST.HEIGHT.Value.ToString("0.####", CultureInfo.InvariantCulture);
                }
                if (hIS_DHST2 != null)
                {
                    hisTestServiceReqTDO.Weight = hIS_DHST2.WEIGHT.Value.ToString("0.####", CultureInfo.InvariantCulture);
                }
                if (hIS_DHST3 != null)
                {
                    hisTestServiceReqTDO.BloodPressure = $"{hIS_DHST3.BLOOD_PRESSURE_MAX.Value}/{hIS_DHST3.BLOOD_PRESSURE_MIN.Value}";
                }
            }
            hisTestServiceReqTDO.TestServiceTypeList = vHisSereServs.Select((HIS_SERE_SERV s) => new HisTestServiceTypeTDO
            {
                TestServiceTypeCode = s.TDL_SERVICE_CODE,
                TestServiceTypeName = s.TDL_SERVICE_NAME,
                IsSpecimen = (s.IS_SPECIMEN.HasValue && s.IS_SPECIMEN.Value == 1),
                SearchCode = $"{s.TDL_TREATMENT_CODE}-{s.TDL_SERVICE_REQ_CODE}-{s.ID}",
                Note = ((sereServNoteDict != null && sereServNoteDict.ContainsKey(s.ID)) ? sereServNoteDict[s.ID] : null)
            }).ToList();
            return hisTestServiceReqTDO;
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
