using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisDiseaseDetailResult;
using MOS.MANAGER.HisHealthVaccination;
using MOS.MANAGER.HisKskGeneral;
using MOS.MANAGER.HisKskRelation;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskProfile
{
    /// <summary>
    /// Luu gop MOT lan kham KSK: HIS_KSK_GENERAL + HIS_DHST + HIS_DISEASE_DETAIL_RESULT + HIS_HEALTH_VACCINATION
    /// + ho so HIS_KSK_PROFILE (client gui) + moi quan he HIS_KSK_RELATION.
    /// HIS_KSK_GENERAL la TUY CHON: neu client khong gui thi van luu tiem chung + ho so (anchor SERVICE_REQ_ID
    /// suy tu HIS_KSK_PROFILE / vaccination); rieng HIS_DISEASE_DETAIL_RESULT van yeu cau co HIS_KSK_GENERAL.
    /// Upsert theo ID (ID > 0 -> Update, nguoc lai -> Create). Input va Output cung la HisKskProfileExamSDO
    /// (dung bundle ma HisKskProfileController.GetFull tra ve trong ExamHistory), sau khi luu se co ID sinh ra.
    /// KHONG co transaction DB thuc su: dung compensating rollback dung convention he thong
    /// (moi helper tu nho ban ghi da ghi, khi loi thi Rollback() hoan tac).
    /// Thu tu ghi: DHST truoc -> lay DHST_ID -> HIS_KSK_GENERAL (neu co) -> lay KSK_GENERAL_ID -> HIS_DISEASE_DETAIL_RESULT.
    /// Xem HisKskProfileController.SaveExam.
    /// </summary>
    internal class HisKskProfileSaveExam : BusinessBase
    {
        private HisDhstCreate hisDhstCreate;
        private HisDhstUpdate hisDhstUpdate;
        private HisKskGeneralCreate hisKskGeneralCreate;
        private HisKskGeneralUpdate hisKskGeneralUpdate;
        private HisDiseaseDetailResultCreate hisDiseaseDetailResultCreate;
        private HisDiseaseDetailResultUpdate hisDiseaseDetailResultUpdate;
        private HisHealthVaccinationCreate hisHealthVaccinationCreate;
        private HisHealthVaccinationUpdate hisHealthVaccinationUpdate;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisKskProfileCreate hisKskProfileCreate;
        private HisKskProfileUpdate hisKskProfileUpdate;
        private HisKskRelationCreate hisKskRelationCreate;
        private HisKskRelationUpdate hisKskRelationUpdate;

        // Cac dong con bi XOA khi dong bo (full-sync) danh sach con theo payload - giu lai de re-insert khi Rollback.
        private readonly List<HIS_DISEASE_DETAIL_RESULT> deletedDiseaseDetailResults = new List<HIS_DISEASE_DETAIL_RESULT>();
        private readonly List<HIS_HEALTH_VACCINATION> deletedHealthVaccinations = new List<HIS_HEALTH_VACCINATION>();
        private readonly List<HIS_KSK_RELATION> deletedRelations = new List<HIS_KSK_RELATION>();

        internal HisKskProfileSaveExam()
            : base()
        {
            this.Init();
        }

        internal HisKskProfileSaveExam(CommonParam paramSave)
            : base(paramSave)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisDhstCreate = new HisDhstCreate(param);
            this.hisDhstUpdate = new HisDhstUpdate(param);
            this.hisKskGeneralCreate = new HisKskGeneralCreate(param);
            this.hisKskGeneralUpdate = new HisKskGeneralUpdate(param);
            this.hisDiseaseDetailResultCreate = new HisDiseaseDetailResultCreate(param);
            this.hisDiseaseDetailResultUpdate = new HisDiseaseDetailResultUpdate(param);
            this.hisHealthVaccinationCreate = new HisHealthVaccinationCreate(param);
            this.hisHealthVaccinationUpdate = new HisHealthVaccinationUpdate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisKskProfileCreate = new HisKskProfileCreate(param);
            this.hisKskProfileUpdate = new HisKskProfileUpdate(param);
            this.hisKskRelationCreate = new HisKskRelationCreate(param);
            this.hisKskRelationUpdate = new HisKskRelationUpdate(param);
        }

        internal HisKskProfileExamSDO Save(HisKskProfileExamSDO data)
        {
            try
            {
                if (!IsNotNull(data))
                {
                    return null;
                }

                // Anchor y lenh (SERVICE_REQ_ID) cua lan luu. CHO PHEP luu khi client KHONG gui HIS_KSK_GENERAL
                // (chi luu tiem chung + ho so): uu tien HIS_KSK_GENERAL -> HIS_KSK_PROFILE -> danh sach tiem chung.
                long? anchorServiceReqId = this.ResolveAnchorServiceReqId(data.HisKskGeneral, data.HisKskProfile, data.HisHealthVaccinations);

                // 1) HIS_DHST truoc de lay DHST_ID (co the null neu client khong gui)
                this.ProcessDhst(data.HisDhst);

                // 2) HIS_KSK_GENERAL - chi khi client gui; wire DHST_ID roi upsert theo ID
                this.ProcessKskGeneral(data.HisKskGeneral, data.HisDhst);

                // 3) HIS_DISEASE_DETAIL_RESULT - wire KSK_GENERAL_ID roi upsert theo ID (yeu cau co HIS_KSK_GENERAL)
                this.ProcessDiseaseDetailResults(data.HisDiseaseDetailResults, data.HisKskGeneral);

                // 4) HIS_HEALTH_VACCINATION - neo theo anchor SERVICE_REQ_ID roi upsert theo ID
                this.ProcessHealthVaccinations(data.HisHealthVaccinations, anchorServiceReqId, data.HisDhst);

                // 5) Du lieu neo theo ho so KSK (HIS_KSK_PROFILE): ho so + INTRUCTION_NOTE + moi quan he (HIS_KSK_RELATION).
                //    Resolve ho so KSK MOT lan (uu tien ho so client gui, neu khong thi ensure theo TDL_PATIENT_CODE)
                //    roi tai su dung cho ca note lan relation. Gan lai vao SDO de tra ID da sinh.
                HIS_KSK_PROFILE savedProfile = this.ProcessProfileData(data.IntructionNote, data.HisKskRelations, data.HisKskProfile, anchorServiceReqId);
                if (savedProfile != null)
                {
                    data.HisKskProfile = savedProfile;
                }

                return data;
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>Upsert HIS_DHST theo ID. Sau khi ghi, data.ID la ID da sinh (dung cho DHST_ID).</summary>
        private void ProcessDhst(HIS_DHST data)
        {
            if (data == null)
            {
                return;
            }
            if (data.ID > 0)
            {
                if (!this.hisDhstUpdate.Update(data))
                {
                    throw new Exception("Cap nhat HIS_DHST that bai." + LogUtil.TraceData("HisDhst", data));
                }
            }
            else
            {
                if (!this.hisDhstCreate.Create(data))
                {
                    throw new Exception("Them moi HIS_DHST that bai." + LogUtil.TraceData("HisDhst", data));
                }
            }
        }

        /// <summary>
        /// Upsert HIS_KSK_GENERAL; wire DHST_ID tu ban ghi DHST da luu (neu co). Bo qua neu client khong gui general.
        /// HIS_KSK_GENERAL UNIQUE theo SERVICE_REQ_ID (HIS_KSK_GENERAL_UK1) nen KHONG tin ID client gui:
        /// neu client gui ID &lt;= 0 nhung y lenh DA co ban ghi general thi resolve theo SERVICE_REQ_ID roi chuyen sang Update
        /// (tranh Create trung -> ORA-00001), giu bat bien "1 general / 1 y lenh".
        /// </summary>
        private void ProcessKskGeneral(HIS_KSK_GENERAL data, HIS_DHST dhst)
        {
            // Client co the KHONG gui HIS_KSK_GENERAL (chi luu tiem chung + ho so) -> bo qua.
            if (data == null)
            {
                return;
            }
            if (dhst != null)
            {
                data.DHST_ID = dhst.ID;
            }

            // Clear navigation properties de tranh loi EF referential integrity constraint violation
            // khi FK property va navigation object khong dong bo tu client.
            data.HIS_DHST = null;
            data.HIS_SERVICE_REQ = null;
            data.HIS_DISEASE_DETAIL_RESULT = null;

            // Resolve theo SERVICE_REQ_ID (khoa duy nhat) khi client khong gui ID: da co -> Update dung ban ghi do,
            // chua co -> Create. Tranh dung UK1 khi luu lai lan 2 (client gui ID=0). Audit (CREATOR/CREATE_TIME/APP_CREATOR)
            // duoc DenyUpdateDecorator bao ve khi Update nen khong bi client-null ghi de.
            if (data.ID <= 0 && data.SERVICE_REQ_ID > 0)
            {
                List<HIS_KSK_GENERAL> found = new HisKskGeneralGet(param).GetByServiceReqId(data.SERVICE_REQ_ID);
                HIS_KSK_GENERAL existing = IsNotNullOrEmpty(found) ? found[0] : null;
                if (existing != null)
                {
                    data.ID = existing.ID;
                    data.SERVICE_REQ_ID = existing.SERVICE_REQ_ID; // giu neo goc
                    if (string.IsNullOrWhiteSpace(data.KSK_GENERAL_CODE))
                    {
                        data.KSK_GENERAL_CODE = existing.KSK_GENERAL_CODE; // giu ma backend neu client khong gui
                    }
                }
            }

            if (data.ID > 0)
            {
                if (!this.hisKskGeneralUpdate.Update(data))
                {
                    throw new Exception("Cap nhat HIS_KSK_GENERAL that bai." + LogUtil.TraceData("HisKskGeneral", data));
                }
            }
            else
            {
                if (!this.hisKskGeneralCreate.Create(data))
                {
                    throw new Exception("Them moi HIS_KSK_GENERAL that bai." + LogUtil.TraceData("HisKskGeneral", data));
                }
            }
        }

        /// <summary>
        /// Dong bo (full-sync) danh sach HIS_DISEASE_DETAIL_RESULT theo KSK_GENERAL_ID: upsert theo ID
        /// (ID > 0 -> UpdateList, ID &lt;= 0 -> CreateList) va XOA cac dong cu cua general khong con trong payload
        /// (vd muc checklist truoc da tich nay bo tich/bo khoi payload) -> tranh dong cu ket lai IS_CHECK=1.
        /// CHI dong bo khi payload non-empty (giu an toan cho luu tung phan: payload rong -> khong dung gi).
        /// </summary>
        private void ProcessDiseaseDetailResults(List<HIS_DISEASE_DETAIL_RESULT> listData, HIS_KSK_GENERAL kskGeneral)
        {
            if (!IsNotNullOrEmpty(listData))
            {
                return;
            }
            if (kskGeneral == null || kskGeneral.ID <= 0)
            {
                throw new Exception("Thieu KSK_GENERAL_ID de luu HIS_DISEASE_DETAIL_RESULT.");
            }

            // Tap dong dang co (active) cua general - lay TRUOC khi Create de dong moi (chua sinh ID) khong lot vao dien can xoa.
            List<HIS_DISEASE_DETAIL_RESULT> existing = new HisDiseaseDetailResultGet(param).GetByKskGeneralIds(new List<long> { kskGeneral.ID });

            listData.ForEach(o => { o.KSK_GENERAL_ID = kskGeneral.ID; });

            List<HIS_DISEASE_DETAIL_RESULT> toUpdate = listData.Where(o => o.ID > 0).ToList();
            List<HIS_DISEASE_DETAIL_RESULT> toCreate = listData.Where(o => o.ID <= 0).ToList();

            if (IsNotNullOrEmpty(toUpdate))
            {
                if (!this.hisDiseaseDetailResultUpdate.UpdateList(toUpdate))
                {
                    throw new Exception("Cap nhat HIS_DISEASE_DETAIL_RESULT that bai." + LogUtil.TraceData("toUpdate", toUpdate));
                }
            }
            if (IsNotNullOrEmpty(toCreate))
            {
                if (!this.hisDiseaseDetailResultCreate.CreateList(toCreate))
                {
                    throw new Exception("Them moi HIS_DISEASE_DETAIL_RESULT that bai." + LogUtil.TraceData("toCreate", toCreate));
                }
            }

            // Dong bo: xoa cac dong cu KHONG con trong payload (theo ID). Payload gui ID=0 -> xoa het dong cu roi tao lai (thay the ca bo).
            List<long> keepIds = toUpdate.Select(o => o.ID).ToList();
            List<HIS_DISEASE_DETAIL_RESULT> toDelete = IsNotNullOrEmpty(existing)
                ? existing.Where(o => !keepIds.Contains(o.ID)).ToList()
                : null;
            if (IsNotNullOrEmpty(toDelete))
            {
                if (!DAOWorker.HisDiseaseDetailResultDAO.TruncateList(toDelete))
                {
                    throw new Exception("Xoa dong bo HIS_DISEASE_DETAIL_RESULT that bai." + LogUtil.TraceData("toDelete", toDelete));
                }
                this.deletedDiseaseDetailResults.AddRange(toDelete);
            }
        }

        /// <summary>
        /// Dong bo (full-sync) danh sach HIS_HEALTH_VACCINATION theo anchor SERVICE_REQ_ID cua lan luu
        /// (uu tien HisKskGeneral, fallback HisKskProfile/vaccination - xem ResolveAnchorServiceReqId).
        /// Upsert theo ID (ID > 0 -> UpdateList, ID &lt;= 0 -> CreateList) va XOA cac dong cu cua anchor khong con trong payload.
        /// Cung set TREATMENT_ID tu HisDhst (neu co). Neu anchor khong resolve duoc thi GIU nguyen SERVICE_REQ_ID client gui
        /// va KHONG dong bo xoa (tranh xoa mat neo khi khong co general). CHI dong bo khi payload non-empty.
        /// </summary>
        private void ProcessHealthVaccinations(List<HIS_HEALTH_VACCINATION> listData, long? anchorServiceReqId, HIS_DHST dhst)
        {
            if (!IsNotNullOrEmpty(listData))
            {
                return;
            }

            long? treatmentId = null;
            if (dhst != null)
            {
                treatmentId = dhst.TREATMENT_ID;
            }

            // Tap dong dang co (active) cua anchor SERVICE_REQ_ID - chi dong bo xoa khi resolve duoc anchor.
            List<HIS_HEALTH_VACCINATION> existing = (anchorServiceReqId.HasValue && anchorServiceReqId.Value > 0)
                ? new HisHealthVaccinationGet(param).GetByServiceReqIds(new List<long> { anchorServiceReqId.Value })
                : null;

            listData.ForEach(o =>
            {
                // Neo theo anchor SERVICE_REQ_ID; neu khong resolve duoc thi giu nguyen gia tri client gui.
                if (anchorServiceReqId.HasValue)
                {
                    o.SERVICE_REQ_ID = anchorServiceReqId;
                }
                if (treatmentId.HasValue)
                {
                    o.TREATMENT_ID = treatmentId;
                }
                // Clear navigation properties de tranh loi EF referential integrity constraint violation
                o.HIS_TREATMENT = null;
                o.HIS_SERVICE_REQ = null;
                o.HIS_PATIENT = null;
            });

            List<HIS_HEALTH_VACCINATION> toUpdate = listData.Where(o => o.ID > 0).ToList();
            List<HIS_HEALTH_VACCINATION> toCreate = listData.Where(o => o.ID <= 0).ToList();

            if (IsNotNullOrEmpty(toUpdate))
            {
                if (!this.hisHealthVaccinationUpdate.UpdateList(toUpdate))
                {
                    throw new Exception("Cap nhat HIS_HEALTH_VACCINATION that bai." + LogUtil.TraceData("toUpdate", toUpdate));
                }
            }
            if (IsNotNullOrEmpty(toCreate))
            {
                if (!this.hisHealthVaccinationCreate.CreateList(toCreate))
                {
                    throw new Exception("Them moi HIS_HEALTH_VACCINATION that bai." + LogUtil.TraceData("toCreate", toCreate));
                }
            }

            // Dong bo: xoa cac dong cu KHONG con trong payload (theo ID) - chi khi resolve duoc anchor.
            List<long> keepIds = toUpdate.Select(o => o.ID).ToList();
            List<HIS_HEALTH_VACCINATION> toDelete = IsNotNullOrEmpty(existing)
                ? existing.Where(o => !keepIds.Contains(o.ID)).ToList()
                : null;
            if (IsNotNullOrEmpty(toDelete))
            {
                if (!DAOWorker.HisHealthVaccinationDAO.TruncateList(toDelete))
                {
                    throw new Exception("Xoa dong bo HIS_HEALTH_VACCINATION that bai." + LogUtil.TraceData("toDelete", toDelete));
                }
                this.deletedHealthVaccinations.AddRange(toDelete);
            }
        }

        /// <summary>
        /// Xu ly du lieu neo theo ho so KSK cua benh nhan: ho so (HIS_KSK_PROFILE) + ghi chu chi dan (INTRUCTION_NOTE) + moi quan he (HIS_KSK_RELATION).
        /// Resolve ho so KSK MOT lan roi tai su dung cho ca 3 phan (tra ve ho so da luu, hoac null neu khong co gi/khong neo duoc):
        /// (a) note != null -> HIS_SERVICE_REQ.TDL_INSTRUCTION_NOTE + HIS_KSK_PROFILE.INTRUCTION_NOTE (note == "" = xoa noi dung).
        /// (b) ho so: uu tien inputProfile client gui (upsert theo ID / ma BN); neu khong gui thi ensure theo TDL_PATIENT_CODE.
        /// (c) relations co du lieu -> upsert HIS_KSK_RELATION, neo KSK_PROFILE_ID vao ho so.
        /// Neu KHONG co gi de xu ly (note == null, khong inputProfile, relations rong) -> bo qua, KHONG tao ho so.
        /// </summary>
        private HIS_KSK_PROFILE ProcessProfileData(string note, List<HIS_KSK_RELATION> relations, HIS_KSK_PROFILE inputProfile, long? anchorServiceReqId)
        {
            bool hasNote = note != null;
            bool hasRelations = IsNotNullOrEmpty(relations);
            bool hasProfile = inputProfile != null;
            if (!hasNote && !hasRelations && !hasProfile)
            {
                return null;
            }
            if (!anchorServiceReqId.HasValue || anchorServiceReqId.Value <= 0)
            {
                // Khong co y lenh hop le de neo/suy benh nhan -> tra lai inputProfile nguyen trang (neu co) de khong nuot du lieu.
                return inputProfile;
            }
            long serviceReqId = anchorServiceReqId.Value;

            // Nap FULL row HIS_SERVICE_REQ (BAT BUOC: BridgeDAO.Update set EntityState.Modified -> ghi lai moi cot).
            HIS_SERVICE_REQ serviceReq = null;
            if (!new HisServiceReqCheck(param).VerifyId(serviceReqId, ref serviceReq) || serviceReq == null)
            {
                throw new Exception("Khong tim thay HIS_SERVICE_REQ de luu du lieu ho so KSK. serviceReqId=" + serviceReqId);
            }

            // (a) HIS_SERVICE_REQ.TDL_INSTRUCTION_NOTE (chi khi co note; update nhe, verifyTreatment=false, co rollback qua 'old')
            if (hasNote)
            {
                Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                HIS_SERVICE_REQ oldServiceReq = Mapper.Map<HIS_SERVICE_REQ>(serviceReq);
                serviceReq.TDL_INSTRUCTION_NOTE = note;
                if (!this.hisServiceReqUpdate.Update(serviceReq, oldServiceReq, false))
                {
                    throw new Exception("Cap nhat TDL_INSTRUCTION_NOTE cho HIS_SERVICE_REQ that bai. serviceReqId=" + serviceReqId);
                }
            }

            // (b) Resolve ho so KSK: uu tien inputProfile client gui, neu khong thi ensure theo ma BN. set INTRUCTION_NOTE neu co note.
            HIS_KSK_PROFILE profile = hasProfile
                ? this.UpsertProfile(inputProfile, serviceReq, hasNote ? note : null)
                : this.EnsureProfile(serviceReq, hasNote ? note : null);
            if (profile == null)
            {
                // Khong co ma BN -> profile unique theo ma BN nen khong neo duoc; bo qua phan relation.
                return null;
            }

            // (c) HIS_KSK_RELATION - neo KSK_PROFILE_ID roi upsert theo ID.
            if (hasRelations)
            {
                this.ProcessRelations(relations, profile.ID);
            }
            return profile;
        }

        /// <summary>
        /// Upsert ho so KSK client gui (HIS_KSK_PROFILE), giu bat bien "1 ho so / 1 ma BN".
        /// Ho so xac dinh theo MA BN cua y lenh (khoa duy nhat) - KHONG tin ID client gui (tranh ghi de/hijack ho so BN khac).
        /// - Da co ho so (active): Update dung ban ghi do; vi BridgeDAO.Update ghi lai MOI cot nen EP giu tu ban ghi hien co
        ///   identity/neo (PATIENT_ID/TDL_PATIENT_CODE/SERVICE_REQ_ID/TREATMENT_ID), trang thai (IS_ACTIVE/IS_DELETE),
        ///   audit (CREATE_*), va cot backend/dong bo skss (PROFILE_STATUS/LAST_*/SYNC_*/TRANSACTION_CODE); client chi sua noi dung nghiep vu.
        /// - Chua co ho so: Create moi, neo tu y lenh, bo qua ID client gui.
        /// Tra null neu y lenh thieu ma BN (dong hanh vi voi EnsureProfile).
        /// </summary>
        private HIS_KSK_PROFILE UpsertProfile(HIS_KSK_PROFILE profile, HIS_SERVICE_REQ serviceReq, string noteOrNull)
        {
            string patientCode = serviceReq.TDL_PATIENT_CODE;
            if (string.IsNullOrWhiteSpace(patientCode))
            {
                // Khong co ma BN -> profile unique theo ma BN nen khong neo duoc; bo qua (dong hanh vi voi EnsureProfile).
                return null;
            }

            if (noteOrNull != null)
            {
                profile.INTRUCTION_NOTE = noteOrNull;
            }

            // Clear navigation properties de tranh loi EF referential integrity constraint violation.
            profile.HIS_TREATMENT = null;
            profile.HIS_SERVICE_REQ = null;
            profile.HIS_PATIENT = null;
            profile.HIS_KSK_RELATION = null; // relations xu ly rieng qua ProcessRelations

            // Xac dinh ho so hien co theo MA BN (khoa duy nhat), KHONG theo ID client gui
            // -> tranh 1 ID cu/nham ghi de ho so BN khac; giu bat bien "1 ho so / 1 ma BN".
            HIS_KSK_PROFILE existing = this.FindProfileByPatientCode(patientCode);

            if (existing != null)
            {
                // BridgeDAO.Update ghi lai MOI cot -> EP cac cot KHONG thuoc quyen sua cua man hinh kham
                // tu ban ghi hien co (neu khong, cac cot client gui thieu se bi null): identity/neo, trang thai,
                // audit, va cac cot backend/dong bo skss quan ly. Client chi sua noi dung nghiep vu (gui full object tu GetFull).
                profile.ID = existing.ID;
                profile.PATIENT_ID = existing.PATIENT_ID;
                profile.TDL_PATIENT_CODE = existing.TDL_PATIENT_CODE;
                profile.SERVICE_REQ_ID = existing.SERVICE_REQ_ID;   // giu neo goc -> GetFull cua lan kham cu van tra ve ho so
                profile.TREATMENT_ID = existing.TREATMENT_ID;
                profile.IS_ACTIVE = existing.IS_ACTIVE;             // tranh IS_ACTIVE=null lam ho so bien mat khoi GetFull / khoa update
                profile.IS_DELETE = existing.IS_DELETE;
                profile.CREATE_TIME = existing.CREATE_TIME;
                profile.CREATOR = existing.CREATOR;
                profile.APP_CREATOR = existing.APP_CREATOR;
                profile.PROFILE_STATUS = existing.PROFILE_STATUS;
                profile.LAST_KSK_GENERAL_ID = existing.LAST_KSK_GENERAL_ID;
                profile.LAST_EXAM_TIME = existing.LAST_EXAM_TIME;
                profile.LAST_UPDATE_PROFILE_TIME = existing.LAST_UPDATE_PROFILE_TIME;
                profile.SYNC_ID = existing.SYNC_ID;                 // trang thai dong bo skss.tkyt.vn do job quan ly
                profile.SYNC_RESULT_TYPE = existing.SYNC_RESULT_TYPE;
                profile.SYNC_TIME = existing.SYNC_TIME;
                profile.SYNC_FAILD_REASON = existing.SYNC_FAILD_REASON;
                profile.TRANSACTION_CODE = existing.TRANSACTION_CODE;

                if (!this.hisKskProfileUpdate.Update(profile))
                {
                    throw new Exception("Cap nhat HIS_KSK_PROFILE (client gui) that bai." + LogUtil.TraceData("HisKskProfile", profile));
                }
                return profile;
            }

            // Chua co ho so cho ma BN -> tao moi; neo tu y lenh; bo qua ID client gui (stale/foreign).
            profile.ID = 0;
            profile.PATIENT_ID = serviceReq.TDL_PATIENT_ID;
            profile.TDL_PATIENT_CODE = patientCode;
            profile.SERVICE_REQ_ID = serviceReq.ID;
            profile.TREATMENT_ID = serviceReq.TREATMENT_ID;
            if (!this.hisKskProfileCreate.Create(profile))
            {
                throw new Exception("Them moi HIS_KSK_PROFILE (client gui) that bai." + LogUtil.TraceData("HisKskProfile", profile));
            }
            return profile;
        }

        /// <summary>
        /// Ensure HIS_KSK_PROFILE theo TDL_PATIENT_CODE (unique theo ma BN, khong theo service_req):
        /// co thi (set INTRUCTION_NOTE khi noteOrNull != null roi) Update va tra ve; chua co thi Create moi
        /// (neo PATIENT_ID/ma BN/SERVICE_REQ_ID/TREATMENT_ID tu HIS_SERVICE_REQ). Tra null neu thieu ma BN.
        /// </summary>
        private HIS_KSK_PROFILE EnsureProfile(HIS_SERVICE_REQ serviceReq, string noteOrNull)
        {
            string patientCode = serviceReq.TDL_PATIENT_CODE;
            if (string.IsNullOrWhiteSpace(patientCode))
            {
                return null;
            }

            HIS_KSK_PROFILE profile = this.FindProfileByPatientCode(patientCode);

            if (profile != null)
            {
                if (noteOrNull != null)
                {
                    profile.INTRUCTION_NOTE = noteOrNull;
                    if (!this.hisKskProfileUpdate.Update(profile))
                    {
                        throw new Exception("Cap nhat HIS_KSK_PROFILE that bai." + LogUtil.TraceData("patientCode", patientCode));
                    }
                }
                return profile;
            }

            HIS_KSK_PROFILE newProfile = new HIS_KSK_PROFILE();
            newProfile.PATIENT_ID = serviceReq.TDL_PATIENT_ID;
            newProfile.TDL_PATIENT_CODE = patientCode;
            newProfile.SERVICE_REQ_ID = serviceReq.ID;
            newProfile.TREATMENT_ID = serviceReq.TREATMENT_ID;
            if (noteOrNull != null)
            {
                newProfile.INTRUCTION_NOTE = noteOrNull;
            }
            if (!this.hisKskProfileCreate.Create(newProfile))
            {
                throw new Exception("Them moi HIS_KSK_PROFILE that bai." + LogUtil.TraceData("patientCode", patientCode));
            }
            return newProfile;
        }

        /// <summary>Tim ho so KSK dang HOAT DONG theo ma benh nhan (unique theo ma BN, IS_ACTIVE=1 - dong bo voi read path GetFull); tra null neu chua co.</summary>
        private HIS_KSK_PROFILE FindProfileByPatientCode(string patientCode)
        {
            if (string.IsNullOrWhiteSpace(patientCode))
            {
                return null;
            }
            List<HIS_KSK_PROFILE> profiles = new HisKskProfileGet(param).Get(new HisKskProfileFilterQuery { TDL_PATIENT_CODE__EXACT = patientCode, IS_ACTIVE = 1 });
            return IsNotNullOrEmpty(profiles) ? profiles[0] : null;
        }

        /// <summary>
        /// Dong bo (full-sync) danh sach HIS_KSK_RELATION theo KSK_PROFILE_ID: upsert theo ID
        /// (ID > 0 -> UpdateList, ID &lt;= 0 -> CreateList) va XOA cac dong cu cua ho so khong con trong payload.
        /// CHI dong bo khi payload non-empty (payload rong -> khong dung gi, giu an toan cho luu tung phan).
        /// </summary>
        private void ProcessRelations(List<HIS_KSK_RELATION> relations, long kskProfileId)
        {
            if (!IsNotNullOrEmpty(relations))
            {
                return;
            }

            // Tap dong dang co (active) cua ho so - lay TRUOC khi Create de dong moi (chua sinh ID) khong lot vao dien can xoa.
            List<HIS_KSK_RELATION> existing = new HisKskRelationGet(param).GetByProfileIds(new List<long> { kskProfileId });

            relations.ForEach(o =>
            {
                o.KSK_PROFILE_ID = kskProfileId;
                // Clear navigation property de tranh loi EF referential integrity constraint violation
                o.HIS_KSK_PROFILE = null;
            });

            List<HIS_KSK_RELATION> toUpdate = relations.Where(o => o.ID > 0).ToList();
            List<HIS_KSK_RELATION> toCreate = relations.Where(o => o.ID <= 0).ToList();

            if (IsNotNullOrEmpty(toUpdate))
            {
                if (!this.hisKskRelationUpdate.UpdateList(toUpdate))
                {
                    throw new Exception("Cap nhat HIS_KSK_RELATION that bai." + LogUtil.TraceData("toUpdate", toUpdate));
                }
            }
            if (IsNotNullOrEmpty(toCreate))
            {
                if (!this.hisKskRelationCreate.CreateList(toCreate))
                {
                    throw new Exception("Them moi HIS_KSK_RELATION that bai." + LogUtil.TraceData("toCreate", toCreate));
                }
            }

            // Dong bo: xoa cac dong cu KHONG con trong payload (theo ID).
            List<long> keepIds = toUpdate.Select(o => o.ID).ToList();
            List<HIS_KSK_RELATION> toDelete = IsNotNullOrEmpty(existing)
                ? existing.Where(o => !keepIds.Contains(o.ID)).ToList()
                : null;
            if (IsNotNullOrEmpty(toDelete))
            {
                if (!DAOWorker.HisKskRelationDAO.TruncateList(toDelete))
                {
                    throw new Exception("Xoa dong bo HIS_KSK_RELATION that bai." + LogUtil.TraceData("toDelete", toDelete));
                }
                this.deletedRelations.AddRange(toDelete);
            }
        }

        /// <summary>
        /// Suy anchor SERVICE_REQ_ID cua lan luu de neo tiem chung / ho so khi client KHONG gui HIS_KSK_GENERAL.
        /// Thu tu uu tien: HIS_KSK_GENERAL (neo goc cua lan kham) -> HIS_KSK_PROFILE -> ban ghi tiem chung dau tien co SERVICE_REQ_ID.
        /// Tra null neu khong nguon nao cung cap (khi do khong neo/luu duoc ho so, chi upsert tiem chung theo gia tri client gui).
        /// </summary>
        private long? ResolveAnchorServiceReqId(HIS_KSK_GENERAL general, HIS_KSK_PROFILE profile, List<HIS_HEALTH_VACCINATION> vaccinations)
        {
            if (general != null && general.SERVICE_REQ_ID > 0)
            {
                return general.SERVICE_REQ_ID;
            }
            if (profile != null && profile.SERVICE_REQ_ID.HasValue && profile.SERVICE_REQ_ID.Value > 0)
            {
                return profile.SERVICE_REQ_ID;
            }
            if (IsNotNullOrEmpty(vaccinations))
            {
                HIS_HEALTH_VACCINATION v = vaccinations.FirstOrDefault(o => o.SERVICE_REQ_ID.HasValue && o.SERVICE_REQ_ID.Value > 0);
                if (v != null)
                {
                    return v.SERVICE_REQ_ID;
                }
            }
            return null;
        }

        /// <summary>Compensating rollback: hoan tac cac ban ghi da ghi o cac bang lien quan khi co loi.</summary>
        private void Rollback()
        {
            try
            {
                // Khoi phuc (re-insert, giu nguyen ID) cac dong con da bi XOA khi dong bo - lam TRUOC khi hoan tac create/update cha
                // de con tro FK (KSK_GENERAL_ID/SERVICE_REQ_ID/KSK_PROFILE_ID) van con hop le luc chen lai.
                this.RollbackDeleted();

                this.hisKskRelationUpdate.RollbackData();
                this.hisKskRelationCreate.RollbackData();
                this.hisKskProfileUpdate.RollbackData();
                this.hisKskProfileCreate.RollbackData();
                this.hisServiceReqUpdate.RollbackData();
                this.hisHealthVaccinationCreate.RollbackData();
                this.hisHealthVaccinationUpdate.RollbackData();
                this.hisDiseaseDetailResultCreate.RollbackData();
                this.hisDiseaseDetailResultUpdate.RollbackData();
                this.hisKskGeneralCreate.RollbackData();
                this.hisKskGeneralUpdate.RollbackData();
                this.hisDhstCreate.RollbackData();
                this.hisDhstUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Khoi phuc cac dong con da bi hard-delete khi dong bo (full-sync): chen lai giu nguyen ID
        /// (trigger BEFORE INSERT chi cap ID moi khi ID null/0). Loi khi chen lai chi Warn (best-effort, dang o luong rollback).
        /// </summary>
        private void RollbackDeleted()
        {
            if (IsNotNullOrEmpty(this.deletedDiseaseDetailResults))
            {
                if (!DAOWorker.HisDiseaseDetailResultDAO.CreateList(this.deletedDiseaseDetailResults))
                {
                    LogSystem.Warn("Rollback (re-insert) HIS_DISEASE_DETAIL_RESULT da xoa that bai, can kiem tra lai." + LogUtil.TraceData("deleted", this.deletedDiseaseDetailResults));
                }
            }
            if (IsNotNullOrEmpty(this.deletedHealthVaccinations))
            {
                if (!DAOWorker.HisHealthVaccinationDAO.CreateList(this.deletedHealthVaccinations))
                {
                    LogSystem.Warn("Rollback (re-insert) HIS_HEALTH_VACCINATION da xoa that bai, can kiem tra lai." + LogUtil.TraceData("deleted", this.deletedHealthVaccinations));
                }
            }
            if (IsNotNullOrEmpty(this.deletedRelations))
            {
                if (!DAOWorker.HisKskRelationDAO.CreateList(this.deletedRelations))
                {
                    LogSystem.Warn("Rollback (re-insert) HIS_KSK_RELATION da xoa that bai, can kiem tra lai." + LogUtil.TraceData("deleted", this.deletedRelations));
                }
            }
        }
    }
}
