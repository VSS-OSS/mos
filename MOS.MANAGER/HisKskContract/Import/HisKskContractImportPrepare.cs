using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisKskService;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServicePaty;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.Import
{
    class HisKskContractImportPrepare : BusinessBase
    {
        internal HisKskContractImportPrepare()
            : base()
        {

        }

        internal HisKskContractImportPrepare(CommonParam param)
            : base(param)
        {

        }

        private bool VerifyRequireField(HisKskContractSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.KskContractId <= 0) throw new ArgumentNullException("data.KskContractId");
                if (!IsNotNullOrEmpty(data.KskPatients)) throw new ArgumentNullException("data.KskPatients");
                foreach (HisKskPatientSDO patient in data.KskPatients)
                {
                    if (patient == null) throw new ArgumentNullException("patientSdo");
                    if (patient.Patient == null) throw new ArgumentNullException("patientSdo.Patient");
                    if (patient.KskId <= 0) throw new ArgumentNullException("patientSdo.KskId");
                    if (patient.IntructionTime <= 0) throw new ArgumentNullException("patientSdo.IntructionTime");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool Prepare(HisKskContractSDO data, WorkPlaceSDO workplace, ref List<PrepareData> prepareData)
        {
            try
            {
                bool valid = true;
                HIS_KSK_CONTRACT kskContract = null;
                HisKskContractCheck commonChecker = new HisKskContractCheck(param);
                valid = valid && this.VerifyRequireField(data);
                valid = valid && commonChecker.VerifyId(data.KskContractId, ref kskContract);
                valid = valid && commonChecker.IsUnLock(kskContract);
                valid = valid && this.IsValidContractTime(kskContract);

                if (valid)
                {
                    List<long> kskIds = data.KskPatients.Select(o => o.KskId).Distinct().ToList();
                    List<long> additionKskIds = data.KskPatients.Where(o => o.AdditionKskId.HasValue).Select(o => o.AdditionKskId.Value).Distinct().ToList();

                    List<long> ids = new List<long>();
                    ids.AddRange(kskIds);
                    if (IsNotNullOrEmpty(additionKskIds))
                    {
                        ids.AddRange(additionKskIds);
                    }

                    List<HIS_KSK_SERVICE> kskServices = new HisKskServiceGet().GetByKskIds(ids);

                    Dictionary<string, HIS_PATIENT> patientByHrmCodeDic = new Dictionary<string, HIS_PATIENT>();
                    Dictionary<string, HIS_PATIENT> patientByCodeDic = new Dictionary<string, HIS_PATIENT>();
                    
                    List<string> patientCodes = data.KskPatients
                        .Where(o => !string.IsNullOrWhiteSpace(o.Patient.PATIENT_CODE))
                        .Select(o => o.Patient.PATIENT_CODE)
                        .Distinct()
                        .ToList();

                    if (IsNotNullOrEmpty(patientCodes))
                    {
                        foreach (string patientCode in patientCodes)
                        {
                            HIS_PATIENT patient = new HisPatientGet().GetByCode(patientCode);
                            if (patient != null && !patientByCodeDic.ContainsKey(patientCode))
                            {
                                patientByCodeDic.Add(patientCode, patient);
                            }
                        }
                    }

                    // 57616 - nap truoc du lieu doi chieu trung benh nhan cho ca file import.
                    KskPatientMatcher matcher = new KskPatientMatcher(param);
                    matcher.Prepare(data.KskPatients);
                    Dictionary<string, int> processedRowKeys = new Dictionary<string, int>();

                    int rowIndex = 0;
                    foreach (HisKskPatientSDO sdo in data.KskPatients)
                    {
                        rowIndex++;
                        bool validate = true;

                        List<HIS_KSK_SERVICE> usingKskServices = kskServices != null ? kskServices
                            .Where(o => o.KSK_ID == sdo.KskId
                                || (sdo.AdditionKskId.HasValue && sdo.AdditionServiceIds != null && o.KSK_ID == sdo.AdditionKskId.Value && sdo.AdditionServiceIds.Contains(o.SERVICE_ID)))
                            .ToList() : null;

                        PrepareData prData = new PrepareData();
                        prData.KskServices = usingKskServices;
                        prData.KskContract = kskContract;
                        prData.HisKskPatientSDO = sdo;

                        CommonParam pr = new CommonParam();
                        this.ValidateIntructionTime(pr, kskContract, sdo, ref validate);
                        this.ValidatePatientInfo(pr, sdo, prData, patientByCodeDic, matcher, ref validate);

                        // 57616 - nhieu dong trong cung mot file la cung mot benh nhan:
                        // chi nhan dong dau tien, cac dong con lai chi ghi canh bao (khong lam ca file that bai).
                        if (this.IsDuplicatedInFile(sdo, prData, processedRowKeys, rowIndex))
                        {
                            continue;
                        }

                        this.ValidateTreatmentInfo(kskContract, sdo, workplace, prData, ref validate);
                        this.ValidateRoom(pr, kskServices, sdo, ref validate);
                        this.ValidateServicePaty(pr, kskServices, sdo, workplace, ref validate);

                        if (!validate)
                        {
                            valid = false;
                            sdo.IsError = true;
                            sdo.Descriptions.AddRange(pr.Messages);
                        }
                        else
                        {
                            prepareData.Add(prData);
                        }
                    }
                    return valid;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return false;
        }

        private void ValidatePatientInfo(CommonParam param, HisKskPatientSDO sdo, PrepareData prepareData, Dictionary<string, HIS_PATIENT> patientByCodeDic, KskPatientMatcher matcher, ref bool validate)
        {
            if (!String.IsNullOrWhiteSpace(sdo.Patient.PATIENT_CODE))
            {
                HIS_PATIENT raw = null;
                if (patientByCodeDic.ContainsKey(sdo.Patient.PATIENT_CODE))
                {
                    raw = patientByCodeDic[sdo.Patient.PATIENT_CODE];
                }
                else
                {
                    raw = new HisPatientGet().GetByCode(sdo.Patient.PATIENT_CODE);
                }

                if (raw == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisContract_MaBenhNhanKhongChinhXac);
                    validate = false;
                }
                else
                {
                    this.AttachToExistedPatient(sdo, prepareData, raw, KskPatientMatchType.PATIENT_CODE);
                }
            }
            else
            {
                bool valid = true;
                HisPatientCheck checker = new HisPatientCheck(new CommonParam());
                valid = valid && checker.VerifyRequireField(sdo.Patient);
                valid = valid && checker.ExistsStoreCode(sdo.Patient.PATIENT_STORE_CODE, null);

                if (!valid)
                {
                    List<string> bugCodes = checker.GetBugCodes();
                    List<string> messages = checker.GetMessages();
                    if (IsNotNullOrEmpty(bugCodes))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    }
                    if (IsNotNullOrEmpty(messages))
                    {
                        param.Messages.AddRange(messages);
                    }
                    validate = false;
                    return;
                }

                // 57616 - file import khong nhap ma benh nhan thi tu dong kiem tra trung theo so CCCD.
                HIS_PATIENT matched = null;
                if (matcher.TryMatch(sdo, out matched))
                {
                    this.AttachToExistedPatient(sdo, prepareData, matched, KskPatientMatchType.IDENTIFICATION);
                    return;
                }

                // Khong thoa man dieu kien trung nao - sinh ma benh nhan moi nhu hien tai.
                // Chi canh bao khi thieu CA HAI so giay to - co mot trong hai la doi chieu duoc
                if (KskPatientMatcher.GetIdentificationNumber(sdo.Patient) == null)
                {
                    this.AddWarning(sdo, LibraryMessage.Message.Enum.HisKskContract_ImportThieuCccd);
                }

                sdo.IsNewPatient = true;
                prepareData.Patient = sdo.Patient;
                if (!string.IsNullOrWhiteSpace(sdo.HrmEmployeeCode))
                {
                    prepareData.Patient.HRM_EMPLOYEE_CODE = sdo.HrmEmployeeCode;
                }
            }
        }

        /// <summary>
        /// 57616 - gan dot kham vao benh nhan da co tren he thong: khong sinh ma benh nhan moi,
        /// chi sinh ma dieu tri tuong ung voi dot kham do.
        /// </summary>
        private void AttachToExistedPatient(HisKskPatientSDO sdo, PrepareData prepareData, HIS_PATIENT existed, string matchType)
        {
            prepareData.Patient = existed;

            sdo.IsNewPatient = false;
            sdo.MatchedPatientId = existed.ID;
            sdo.MatchedPatientCode = existed.PATIENT_CODE;
            sdo.MatchedBy = matchType;

            if (!string.IsNullOrWhiteSpace(sdo.HrmEmployeeCode))
            {
                prepareData.Patient.HRM_EMPLOYEE_CODE = sdo.HrmEmployeeCode;
            }

            // Bo sung nhung thong tin hanh chinh benh nhan cu con thieu bang du lieu cua dot kham nay.
            // KHONG ghi de thong tin da co - CCCD la can cu dinh danh uu tien, thong tin khac
            // cua benh nhan cu duoc giu nguyen de tranh mat du lieu.
            this.FillMissingPatientInfo(prepareData.Patient, sdo.Patient);

            if (matchType != KskPatientMatchType.PATIENT_CODE)
            {
                this.AddWarning(sdo, LibraryMessage.Message.Enum.HisKskContract_ImportGanVaoBenhNhanDaCo,
                    existed.PATIENT_CODE, this.GetMatchTypeName(matchType));
            }
        }

        /// <summary>
        /// Chi ghi nhung truong dang de trong tren ho so benh nhan cu.
        /// </summary>
        private void FillMissingPatientInfo(HIS_PATIENT target, HIS_PATIENT source)
        {
            try
            {
                if (target == null || source == null) return;

                if (String.IsNullOrWhiteSpace(target.CCCD_NUMBER) && !String.IsNullOrWhiteSpace(source.CCCD_NUMBER))
                {
                    target.CCCD_NUMBER = source.CCCD_NUMBER;
                }
                if (String.IsNullOrWhiteSpace(target.CMND_NUMBER) && !String.IsNullOrWhiteSpace(source.CMND_NUMBER))
                {
                    target.CMND_NUMBER = source.CMND_NUMBER;
                }
                if (String.IsNullOrWhiteSpace(target.WORK_PLACE) && !String.IsNullOrWhiteSpace(source.WORK_PLACE))
                {
                    target.WORK_PLACE = source.WORK_PLACE;
                }
                if (String.IsNullOrWhiteSpace(target.PHONE) && !String.IsNullOrWhiteSpace(source.PHONE))
                {
                    target.PHONE = source.PHONE;
                }
                if (String.IsNullOrWhiteSpace(target.EMAIL) && !String.IsNullOrWhiteSpace(source.EMAIL))
                {
                    target.EMAIL = source.EMAIL;
                }
                if (String.IsNullOrWhiteSpace(target.ADDRESS) && !String.IsNullOrWhiteSpace(source.ADDRESS))
                {
                    target.ADDRESS = source.ADDRESS;
                }
                if (String.IsNullOrWhiteSpace(target.ETHNIC_CODE) && String.IsNullOrWhiteSpace(target.ETHNIC_NAME) && !String.IsNullOrWhiteSpace(source.ETHNIC_NAME))
                {
                    target.ETHNIC_CODE = source.ETHNIC_CODE;
                    target.ETHNIC_NAME = source.ETHNIC_NAME;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// 57616 - phat hien nhieu dong trong cung mot file la cung mot benh nhan.
        /// Dong dau tien duoc nhan, cac dong sau chi ghi canh bao va bi loai khoi danh sach xu ly.
        /// </summary>
        private bool IsDuplicatedInFile(HisKskPatientSDO sdo, PrepareData prepareData, Dictionary<string, int> processedRowKeys, int rowIndex)
        {
            try
            {
                if (processedRowKeys == null) return false;

                string matchType = null;
                string key = null;

                // Uu tien khoa theo benh nhan da xac dinh duoc - bat duoc ca truong hop
                // mot dong khop theo ma benh nhan nhap tay, mot dong khop theo so CCCD.
                if (prepareData.Patient != null && prepareData.Patient.ID > 0)
                {
                    key = "PATIENT_ID|" + prepareData.Patient.ID.ToString();
                    matchType = sdo.MatchedBy;
                }
                else
                {
                    // Dong khong co so CCCD tra ve null: khong co can cu de khang dinh
                    // hai dong la cung mot nguoi nen khong danh dau trung.
                    key = KskPatientMatcher.BuildFileKey(sdo);
                    matchType = KskPatientMatchType.IDENTIFICATION;
                }

                if (String.IsNullOrWhiteSpace(key)) return false;

                int firstRowIndex = 0;
                if (processedRowKeys.TryGetValue(key, out firstRowIndex))
                {
                    sdo.IsDuplicatedInFile = true;
                    this.AddWarning(sdo, LibraryMessage.Message.Enum.HisKskContract_ImportTrungDongTrongFile,
                        firstRowIndex.ToString(), this.GetMatchTypeName(matchType));
                    return true;
                }

                processedRowKeys.Add(key, rowIndex);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private void AddWarning(HisKskPatientSDO sdo, LibraryMessage.Message.Enum messageEnum, params string[] args)
        {
            try
            {
                if (sdo == null) return;
                if (sdo.Warnings == null) sdo.Warnings = new List<string>();

                string message = MessageUtil.GetMessage(messageEnum, param.LanguageCode);
                if (String.IsNullOrWhiteSpace(message)) return;

                if (args != null && args.Length > 0)
                {
                    message = String.Format(message, args);
                }
                if (!sdo.Warnings.Contains(message))
                {
                    sdo.Warnings.Add(message);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private string GetMatchTypeName(string matchType)
        {
            if (matchType == KskPatientMatchType.IDENTIFICATION) return "CCCD/CMND";
            if (matchType == KskPatientMatchType.PATIENT_CODE) return "Ma benh nhan";
            return "";
        }

        private void ValidateTreatmentInfo(HIS_KSK_CONTRACT contract, HisKskPatientSDO sdo, WorkPlaceSDO workPlace, PrepareData prepareData, ref bool validate)
        {
            //Client khong gui dien dieu tri thi mac dinh la Kham nhu truoc day
            long treatmentTypeId = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM;
            if (sdo.TreatmentTypeId.HasValue)
            {
                if (HisTreatmentTypeCFG.DATA == null || !HisTreatmentTypeCFG.DATA.Exists(o => o.ID == sdo.TreatmentTypeId.Value))
                {
                    sdo.IsError = true;
                    sdo.Descriptions.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe, param.LanguageCode));
                    LogSystem.Warn("Import KSK: TreatmentTypeId khong ton tai: " + sdo.TreatmentTypeId.Value);
                    return;
                }
                treatmentTypeId = sdo.TreatmentTypeId.Value;
            }

            HIS_TREATMENT treat = new HIS_TREATMENT();
            treat.BRANCH_ID = workPlace.BranchId;
            treat.PATIENT_ID = prepareData != null && prepareData.Patient != null ? prepareData.Patient.ID : 0;
            treat.IN_TIME = sdo.IntructionTime;
            treat.KSK_ORDER = sdo.KskOrder;
            treat.HRM_KSK_CODE = sdo.HrmKskCode;
            treat.TDL_KSK_CONTRACT_IS_RESTRICTED = contract.IS_RESTRICTED;

            HIS_PATIENT_TYPE_ALTER pta = new HIS_PATIENT_TYPE_ALTER();
            pta.PATIENT_TYPE_ID = HisPatientTypeCFG.PATIENT_TYPE_ID__KSK;
            pta.TREATMENT_TYPE_ID = treatmentTypeId;
            pta.KSK_CONTRACT_ID = contract.ID;
            pta.LOG_TIME = sdo.IntructionTime;
            pta.EXECUTE_ROOM_ID = workPlace.RoomId;

            HisTreatmentCreate checker = new HisTreatmentCreate(new CommonParam());

            if (!checker.ValidateBeforeCreate(treat, prepareData.Patient, pta, treat.PATIENT_ID <= 0))
            {
                sdo.IsError = true;
                List<string> bugCodes = checker.GetBugCodes();
                List<string> messages = checker.GetMessages();
                if (IsNotNullOrEmpty(bugCodes))
                {
                    sdo.Descriptions.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe, param.LanguageCode));
                }
                if (IsNotNullOrEmpty(messages))
                {
                    sdo.Descriptions.AddRange(messages);
                }
            }
            else
            {
                prepareData.PatientTypeAlter = pta;
                prepareData.Treatment = treat;
            }
        }

        private void ValidateServiceReqInfo(List<HIS_KSK_SERVICE> kskServices, HisKskPatientSDO sdo, WorkPlaceSDO workPlace, ref bool validate)
        {
            bool valid = true;
            HisTreatmentCreate checker = new HisTreatmentCreate(new CommonParam());

            if (!valid)
            {
                sdo.IsError = true;
                List<string> bugCodes = checker.GetBugCodes();
                List<string> messages = checker.GetMessages();
                if (IsNotNullOrEmpty(bugCodes))
                {
                    sdo.Descriptions.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe, param.LanguageCode));
                }
                if (IsNotNullOrEmpty(messages))
                {
                    sdo.Descriptions.AddRange(messages);
                }
            }
        }

        private void ValidateRoom(CommonParam param, List<HIS_KSK_SERVICE> kskServices, HisKskPatientSDO sdo, ref bool validate)
        {
            if (IsNotNullOrEmpty(kskServices))
            {
                List<HIS_KSK_SERVICE> invalids = kskServices.Where(o => HisServiceRoomCFG.DATA_VIEW == null || !HisServiceRoomCFG.DATA_VIEW.Exists(t => t.SERVICE_ID == o.SERVICE_ID && t.ROOM_ID == o.ROOM_ID && o.IS_ACTIVE == Constant.IS_TRUE)).ToList();
                if (IsNotNullOrEmpty(invalids))
                {
                    foreach (HIS_KSK_SERVICE s in invalids)
                    {
                        string serviceName = HisServiceCFG.DATA_VIEW.Where(o => o.ID == s.SERVICE_ID).Select(o => o.SERVICE_NAME).FirstOrDefault();
                        string roomName = HisRoomCFG.DATA.Where(o => o.ID == s.ROOM_ID).Select(o => o.ROOM_NAME).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_DichVuKhongTheThucHienTaiPhong, serviceName, roomName);
                        validate = false;
                    }
                }
            }
            else
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisKskContrack_KhongCoNhomDichVuTuongUng);
                validate = false;
            }
        }

        private void ValidateServicePaty(CommonParam param, List<HIS_KSK_SERVICE> kskServices, HisKskPatientSDO sdo, WorkPlaceSDO workPlace, ref bool validate)
        {
            if (IsNotNullOrEmpty(kskServices))
            {
                foreach (HIS_KSK_SERVICE s in kskServices)
                {
                    //Lay thong tin chinh sach gia duoc ap dung cho sere_serv
                    V_HIS_ROOM executeRoom = HisRoomCFG.DATA.Where(o => o.ID == s.ROOM_ID).FirstOrDefault();

                    V_HIS_SERVICE_PATY appliedServicePaty = new HisServicePatyGet().GetApplied(executeRoom.BRANCH_ID, s.ROOM_ID, workPlace.RoomId, workPlace.DepartmentId, HisServicePatyCFG.DATA, sdo.IntructionTime, sdo.IntructionTime, s.SERVICE_ID, HisPatientTypeCFG.PATIENT_TYPE_ID__KSK);
                    if (appliedServicePaty == null)
                    {
                        HIS_PATIENT_TYPE hisPatientType = HisPatientTypeCFG.DATA.Where(o => o.ID == HisPatientTypeCFG.PATIENT_TYPE_ID__KSK).FirstOrDefault();
                        V_HIS_SERVICE hisService = HisServiceCFG.DATA_VIEW.Where(o => o.ID == s.SERVICE_ID).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServicePaty_KhongTonTaiDuLieuPhuHop, hisService.SERVICE_NAME, hisService.SERVICE_TYPE_CODE, hisPatientType.PATIENT_TYPE_NAME);
                        validate = false;
                    }
                }
            }
        }

        private bool IsValidContractTime(HIS_KSK_CONTRACT kskContract)
        {
            if (kskContract.EXPIRY_DATE.HasValue)
            {
                long date = Convert.ToInt64(DateTime.Now.ToString("yyyyMMdd") + "000000");
                if (date > kskContract.EXPIRY_DATE.Value)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisKskContract_HopDongKSKDaHetHieuLuc);
                    return false;
                }
            }
            return true;
        }

        private void ValidateIntructionTime(CommonParam param, HIS_KSK_CONTRACT kskContract, HisKskPatientSDO data, ref bool validate)
        {
            if (kskContract.EFFECT_DATE.HasValue || kskContract.EXPIRY_DATE.HasValue)
            {
                if (kskContract.EFFECT_DATE.HasValue && kskContract.EFFECT_DATE.Value > data.IntructionTime)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisKskContract_ThoiGianYLenhBeHoiThoiGianHieuLuc);
                    validate = false;
                }

                if (kskContract.EXPIRY_DATE.HasValue && kskContract.EXPIRY_DATE.Value < data.IntructionTime)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisKskContract_ThoiGianYLenhLonHoiThoiGianHetHan);
                    validate = false;
                }
            }
        }
    }
}
