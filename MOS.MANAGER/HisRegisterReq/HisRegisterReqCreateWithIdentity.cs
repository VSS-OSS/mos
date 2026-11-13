using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRegisterReq
{
    /// <summary>
    /// Cap so thu tu tiep don co xac dinh nguoi benh (man Ki-ot).
    /// Luu loai/so dinh danh + JSON va ap gioi han so luot mot nguoi duoc lay trong ngay tren toan vien.
    /// </summary>
    class HisRegisterReqCreateWithIdentity : BusinessBase
    {
        internal HisRegisterReqCreateWithIdentity()
            : base()
        {

        }

        internal HisRegisterReqCreateWithIdentity(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisRegisterReqWithIdentitySDO data, ref HisRegisterReqWithIdentityResultSDO resultData)
        {
            bool result = false;
            try
            {
                HisRegisterReqCreateWithIdentityCheck checker = new HisRegisterReqCreateWithIdentityCheck(param);

                //1. Kiem tra day ton tai va dang hoat dong
                if (!checker.VerifyRegisterGate(data))
                {
                    return false;
                }

                //2. Key tat -> cap so theo dung luong CreateSdo hien co, khong luu dinh danh
                if (!HisRegisterReqCFG.IS_ISSUE_WITH_IDENTITY)
                {
                    return this.IssueWithoutIdentity(data, ref resultData);
                }

                //3. Kiem tra du lieu dinh danh
                if (!checker.VerifyIdentity(data))
                {
                    return false;
                }

                //4. Quy ve mot nguoi: tra ho so benh nhan theo so dinh danh
                long? patientId = this.ResolvePatientId(data);

                //5. Doc gioi han. 0/rong -> khong gioi han, bo qua buoc dem
                long maxPerDay = HisRegisterReqCFG.MAX_NUM_ORDER_PER_PATIENT_PER_DAY;
                long issuedCount = 0;
                if (maxPerDay > 0)
                {
                    //6+7. Dem so ban ghi con hieu luc trong ngay lich hien tai, tren tat ca cac day
                    List<HIS_REGISTER_REQ> issuedReqs = this.GetIssuedInDay(data.IdentityNumber, patientId);
                    if (issuedReqs == null)
                    {
                        return false;
                    }
                    issuedCount = issuedReqs.Count;

                    //8. Du luot -> khong cap so moi, tra ve ban ghi gan nhat trong ngay
                    if (issuedCount >= maxPerDay)
                    {
                        return this.PackLimitReached(issuedReqs, issuedCount, maxPerDay, ref resultData);
                    }
                }

                //9+10. Cap so thu tu tiep theo cua day va ghi dinh danh
                HIS_REGISTER_REQ req = new HIS_REGISTER_REQ();
                req.REGISTER_GATE_ID = data.RegisterGateId;
                req.IDENTITY_TYPE = data.IdentityType;
                req.IDENTITY_NUMBER = data.IdentityNumber;
                req.IDENTITY_JSON = data.IdentityJson;
                if (patientId.HasValue)
                {
                    req.PATIENT_ID = patientId.Value;
                }

                if (!new HisRegisterReqCreate(param).Create(req))
                {
                    return false;
                }

                //11. Tra ve ban ghi vua tao
                resultData = new HisRegisterReqWithIdentityResultSDO();
                resultData.RegisterReq = new HisRegisterReqGet(param).GetViewById(req.ID);
                resultData.IsLimitReached = false;
                //Khong gioi han thi khong chay buoc dem, nen khong co so luot that de bao.
                //Tra 0 thay vi issuedCount+1 de khong dua ra con so bia dat
                resultData.IssuedCount = maxPerDay > 0 ? issuedCount + 1 : 0;
                resultData.MaxPerDay = maxPerDay;
                resultData.PreviousGateName = null;
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Key tat: cap so nhu luong CreateSdo hien co, khong luu 3 truong dinh danh
        /// </summary>
        private bool IssueWithoutIdentity(HisRegisterReqWithIdentitySDO data, ref HisRegisterReqWithIdentityResultSDO resultData)
        {
            HIS_REGISTER_REQ req = new HIS_REGISTER_REQ();
            req.REGISTER_GATE_ID = data.RegisterGateId;

            if (!new HisRegisterReqCreate(param).Create(req))
            {
                return false;
            }

            resultData = new HisRegisterReqWithIdentityResultSDO();
            resultData.RegisterReq = new HisRegisterReqGet(param).GetViewById(req.ID);
            resultData.IsLimitReached = false;
            resultData.IssuedCount = 0;
            resultData.MaxPerDay = 0;
            resultData.PreviousGateName = null;
            return true;
        }

        /// <summary>
        /// Tra ho so nguoi benh theo so dinh danh de lay khoa dem chinh.
        /// Nhieu ho so -> lay ho so co lan tiep don gan nhat. Khong tra ra -> null
        /// </summary>
        private long? ResolvePatientId(HisRegisterReqWithIdentitySDO data)
        {
            try
            {
                List<HIS_PATIENT> patients = null;

                if (HisRegisterReqUtil.IsBhytIdentity(data.IdentityType))
                {
                    List<string> heinCardNumbers = new List<string>() { data.IdentityNumber };

                    //Ma the co the chi nam tren HIS_PATIENT_TYPE_ALTER (ho so tao nhung chua co dot
                    //dieu tri thi TDL_HEIN_CARD_NUMBER con rong) -> phai tra ca hai nguon nhu
                    //HisPatientCheck dang lam, neu khong se bo sot ho so va dem thieu so luot
                    MOS.MANAGER.HisPatientTypeAlter.HisPatientTypeAlterFilterQuery ptaFilter = new MOS.MANAGER.HisPatientTypeAlter.HisPatientTypeAlterFilterQuery();
                    ptaFilter.HEIN_CARD_NUMBER__EXACTs = heinCardNumbers;
                    List<HIS_PATIENT_TYPE_ALTER> ptas = new MOS.MANAGER.HisPatientTypeAlter.HisPatientTypeAlterGet(param).Get(ptaFilter);

                    HisPatientFilterQuery filter = new HisPatientFilterQuery();
                    filter.HEIN_CARD_NUMBER__OR__IDs = new MOS.Filter.HisPatientFilter.HeinCardNumberOrId()
                    {
                        HeinCardNumbers = heinCardNumbers,
                        Ids = (ptas != null && ptas.Count > 0)
                            ? ptas.Select(o => o.TDL_PATIENT_ID).Distinct().ToList()
                            : null
                    };
                    patients = new HisPatientGet(param).Get(filter);
                }
                else
                {
                    //Loai CCCD/VNEID: bo loc IDENTIFICATION_NUMBERs__EXACT doi chieu CA HAI cot
                    //CCCD_NUMBER va CMND_NUMBER nen dung chung cho ca do dai 9 va 12
                    patients = new HisPatientGet(param).GetByIdentificationNumbers(new List<string>() { data.IdentityNumber });
                }

                if (patients == null || patients.Count <= 0)
                {
                    return null;
                }

                if (patients.Count == 1)
                {
                    return patients[0].ID;
                }

                //Nhieu ho so: lay ho so co lan tiep don gan nhat
                return this.ResolveLastestPatientId(patients);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Nhieu ho so cung so dinh danh: chon ho so co dot dieu tri vao vien gan nhat.
        /// Khong ho so nao co dot dieu tri thi lay ho so tao sau cung
        /// </summary>
        private long? ResolveLastestPatientId(List<HIS_PATIENT> patients)
        {
            long? resultPatientId = null;

            //Tra MOT lan cho TAT CA ho so trung so dinh danh, tranh goi DB theo tung ho so (N+1)
            List<long> patientIds = patients.Select(o => o.ID).Distinct().ToList();

            MOS.MANAGER.HisTreatment.HisTreatmentFilterQuery filter = new MOS.MANAGER.HisTreatment.HisTreatmentFilterQuery();
            filter.PATIENT_IDs = patientIds;
            List<HIS_TREATMENT> treatments = new MOS.MANAGER.HisTreatment.HisTreatmentGet(param).Get(filter);

            if (treatments != null && treatments.Count > 0)
            {
                HIS_TREATMENT lastestTreatment = treatments
                    .OrderByDescending(o => o.IN_TIME)
                    .ThenByDescending(o => o.ID)
                    .FirstOrDefault();
                if (lastestTreatment != null)
                {
                    resultPatientId = lastestTreatment.PATIENT_ID;
                }
            }

            //Khong ho so nao co dot dieu tri: lay ho so tao sau cung
            if (!resultPatientId.HasValue)
            {
                HIS_PATIENT lastest = patients.OrderByDescending(o => o.ID).FirstOrDefault();
                resultPatientId = lastest != null ? (long?)lastest.ID : null;
            }

            return resultPatientId;
        }

        /// <summary>
        /// Dem cac ban ghi cap so con hieu luc trong ngay lich hien tai, tren TAT CA cac day.
        /// Thoa mot trong hai: cung ma ho so (khi tra duoc) hoac cung so dinh danh.
        /// Khong dung thiet lap "Dat lai sau 12h" cua day
        /// </summary>
        private List<HIS_REGISTER_REQ> GetIssuedInDay(string identityNumber, long? patientId)
        {
            List<HIS_REGISTER_REQ> result = new List<HIS_REGISTER_REQ>();
            try
            {
                //Moc chu ky: dau ngay lich hien tai den hien tai (spec buoc 6).
                //Loc theo REGISTER_TIME chu KHONG theo REGISTER_DATE: REGISTER_TIME la cot
                //not-null va luon duoc trigger chuan hoa ve 14 so, con REGISTER_DATE chi duoc
                //gan boi ban trigger tu 0247 tro di - DB con ban trigger cu se de NULL va
                //phep dem se truot am tham
                long registerTimeFrom = HisRegisterReqUtil.GetTodayRegisterDate();
                long registerTimeTo = HisRegisterReqUtil.GetCurrentTime();

                //Nhanh 1: theo so dinh danh
                HisRegisterReqFilterQuery byIdentity = new HisRegisterReqFilterQuery();
                byIdentity.REGISTER_TIME_FROM = registerTimeFrom;
                byIdentity.REGISTER_TIME_TO = registerTimeTo;
                byIdentity.IDENTITY_NUMBER__EXACT = identityNumber;
                List<HIS_REGISTER_REQ> reqsByIdentity = new HisRegisterReqGet(param).Get(byIdentity);
                //DAO nuot loi Oracle bang cach tra null. Coi null la "khong co ban ghi" se lam
                //so luot dem duoc bang 0 va cap so vuot gioi han -> phai dung han nghiep vu
                if (reqsByIdentity == null)
                {
                    LogSystem.Warn("Khong doc duoc danh sach cap so theo so dinh danh, huy viec dem so luot.");
                    param.HasException = true;
                    return null;
                }
                result.AddRange(reqsByIdentity);

                //Nhanh 2: theo ma ho so (chi khi tra duoc ho so)
                if (patientId.HasValue)
                {
                    HisRegisterReqFilterQuery byPatient = new HisRegisterReqFilterQuery();
                    byPatient.REGISTER_TIME_FROM = registerTimeFrom;
                    byPatient.REGISTER_TIME_TO = registerTimeTo;
                    byPatient.PATIENT_ID = patientId.Value;
                    List<HIS_REGISTER_REQ> reqsByPatient = new HisRegisterReqGet(param).Get(byPatient);
                    if (reqsByPatient == null)
                    {
                        LogSystem.Warn("Khong doc duoc danh sach cap so theo ma ho so, huy viec dem so luot.");
                        param.HasException = true;
                        return null;
                    }

                    //Gop hai nhanh (ngu nghia HOAC cua spec), loai trung theo ID
                    HashSet<long> existingIds = new HashSet<long>(result.Select(o => o.ID));
                    foreach (HIS_REGISTER_REQ req in reqsByPatient)
                    {
                        if (existingIds.Add(req.ID))
                        {
                            result.Add(req);
                        }
                    }
                }

                //Loai ban ghi da bi huy. Ban ghi sinh tu chuc nang sua so hien tai duoc danh dau
                //bang IS_UPDATE_FROM nen cung khong tinh vao so luot da cap
                return result
                    .Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE
                        && o.IS_UPDATE_FROM != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Da du luot: tra ve ban ghi so da cap gan nhat trong ngay kem ten day cua ban ghi do
        /// </summary>
        private bool PackLimitReached(List<HIS_REGISTER_REQ> issuedReqs, long issuedCount, long maxPerDay, ref HisRegisterReqWithIdentityResultSDO resultData)
        {
            resultData = new HisRegisterReqWithIdentityResultSDO();
            resultData.IsLimitReached = true;
            resultData.IssuedCount = issuedCount;
            resultData.MaxPerDay = maxPerDay;

            HIS_REGISTER_REQ lastest = issuedReqs
                .OrderByDescending(o => o.REGISTER_TIME)
                .ThenByDescending(o => o.ID)
                .FirstOrDefault();

            if (lastest != null)
            {
                V_HIS_REGISTER_REQ view = new HisRegisterReqGet(param).GetViewById(lastest.ID);
                resultData.RegisterReq = view;
                resultData.PreviousGateName = view != null ? view.REGISTER_GATE_NAME : null;
            }

            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRegisterReq_DaLayDuSoLuotTrongNgay,
                maxPerDay.ToString(),
                resultData.PreviousGateName ?? "");

            //Khong cap so moi nhung day KHONG phai loi he thong: van tra ve du lieu cho man Ki-ot
            return true;
        }
    }
}
