using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskProfile
{
    /// <summary>
    /// Xay dung du lieu tong hop ho so suc khoe ca nhan (QD 831) theo y lenh / ho so dieu tri.
    /// Neo theo SERVICE_REQ_ID / TREATMENT_ID (KHONG neo thang theo benh nhan), tuong tu HisKskSync/GetKskData:
    /// TREATMENT_ID -> cac y lenh (SERVICE_REQ) -> HIS_KSK_GENERAL/HIS_KSK_PROFILE; benh nhan suy tu y lenh.
    /// Tai su dung cac get co san. Xem HisKskProfileController.GetFull.
    /// </summary>
    internal class HisKskProfileGetFull : BusinessBase
    {
        internal HisKskProfileGetFull()
            : base()
        {
        }

        internal HisKskProfileGetFull(CommonParam paramGet)
            : base(paramGet)
        {
        }

        internal HisKskProfileFullSDO Get(HisKskProfileFilterQuery filter)
        {
            try
            {
                HisKskProfileFullSDO result = new HisKskProfileFullSDO();

                // ===================== Gom dieu kien loc dau vao =====================
                List<long> inputServiceReqIds = new List<long>();
                if (filter.SERVICE_REQ_ID.HasValue) inputServiceReqIds.Add(filter.SERVICE_REQ_ID.Value);
                if (IsNotNullOrEmpty(filter.SERVICE_REQ_IDs)) inputServiceReqIds.AddRange(filter.SERVICE_REQ_IDs);

                List<long> inputTreatmentIds = new List<long>();
                if (filter.TREATMENT_ID.HasValue) inputTreatmentIds.Add(filter.TREATMENT_ID.Value);
                if (IsNotNullOrEmpty(filter.TREATMENT_IDs)) inputTreatmentIds.AddRange(filter.TREATMENT_IDs);
                inputTreatmentIds = Distinct(inputTreatmentIds);

                // Khong co dieu kien loc hop le -> tra ve rong (tranh quet toan bang)
                if (!IsNotNullOrEmpty(inputServiceReqIds) && !IsNotNullOrEmpty(inputTreatmentIds))
                {
                    return result;
                }

                // ===================== Quy doi ho so dieu tri -> cac y lenh =====================
                // (HIS_KSK_GENERAL neo theo SERVICE_REQ nen phai di qua HIS_SERVICE_REQ)
                List<long> serviceReqIds = new List<long>(inputServiceReqIds);
                List<HIS_SERVICE_REQ> serviceReqsFromTreatment = null;
                if (IsNotNullOrEmpty(inputTreatmentIds))
                {
                    serviceReqsFromTreatment = new HisServiceReq.HisServiceReqGet(param).GetByTreatmentIds(inputTreatmentIds);
                    if (IsNotNullOrEmpty(serviceReqsFromTreatment))
                    {
                        serviceReqIds.AddRange(serviceReqsFromTreatment.Select(o => o.ID));
                    }
                }
                serviceReqIds = Distinct(serviceReqIds);
                if (!IsNotNullOrEmpty(serviceReqIds))
                {
                    return result;
                }

                // Lay day du HIS_SERVICE_REQ de suy benh nhan + ho so dieu tri.
                // Tranh lay 2 lan: neu CHI loc theo treatment thi tai su dung ket qua GetByTreatmentIds.
                List<HIS_SERVICE_REQ> serviceReqs = IsNotNullOrEmpty(inputServiceReqIds)
                    ? new HisServiceReq.HisServiceReqGet(param).GetByIds(serviceReqIds)
                    : serviceReqsFromTreatment;

                // Tap ho so dieu tri (input + suy ra tu y lenh)
                // Luu y: inputTreatmentIds co the la null (Distinct tra null khi rong) khi client chi loc theo SERVICE_REQ_ID.
                List<long> treatmentIds = inputTreatmentIds != null ? new List<long>(inputTreatmentIds) : new List<long>();
                if (IsNotNullOrEmpty(serviceReqs)) treatmentIds.AddRange(serviceReqs.Select(o => o.TREATMENT_ID));
                treatmentIds = Distinct(treatmentIds);

                // Tap benh nhan (suy tu y lenh, KHONG neo thang PATIENT_ID)
                List<long> patientIds = IsNotNullOrEmpty(serviceReqs)
                    ? Distinct(serviceReqs.Select(o => o.TDL_PATIENT_ID).ToList())
                    : null;

                // ===================== Phan hanh chinh: benh nhan + ho so KSK =====================
                result.PatientInfo = this.BuildPatientInfo(patientIds, serviceReqIds, treatmentIds);

                // ===================== Lich su kham =====================
                result.ExamHistory = this.BuildExams(serviceReqIds);

                // ===================== Tien su tiem chung =====================
                result.Vaccination = this.BuildVaccinations(serviceReqIds);

                // ===================== Moi quan he / tien su gia dinh =====================
                // HIS_KSK_RELATION neo theo ho so KSK (KSK_PROFILE_ID) -> lay theo cac ho so vua tim duoc.
                result.Relations = this.BuildRelations(result.PatientInfo != null ? result.PatientInfo.Profiles : null);

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>Thong tin hanh chinh: benh nhan (suy tu y lenh) + ho so KSK (neo theo y lenh / ho so dieu tri).</summary>
        private HisKskProfilePatientInfoSDO BuildPatientInfo(List<long> patientIds, List<long> serviceReqIds, List<long> treatmentIds)
        {
            HisKskProfilePatientInfoSDO info = new HisKskProfilePatientInfoSDO();

            if (IsNotNullOrEmpty(patientIds))
            {
                List<HIS_PATIENT> patients = new HisPatient.HisPatientGet(param).GetByIds(patientIds);
                if (IsNotNullOrEmpty(patients))
                {
                    info.Patient = patients[0];
                }
            }

            info.Profiles = this.GetProfiles(serviceReqIds, treatmentIds);
            return info;
        }

        /// <summary>
        /// Lay HIS_KSK_PROFILE neo theo SERVICE_REQ_ID hoac TREATMENT_ID.
        /// Dung SO truc tiep de OR 2 dieu kien (FilterQuery mac dinh la AND).
        /// </summary>
        private List<HIS_KSK_PROFILE> GetProfiles(List<long> serviceReqIds, List<long> treatmentIds)
        {
            bool hasSr = IsNotNullOrEmpty(serviceReqIds);
            bool hasTr = IsNotNullOrEmpty(treatmentIds);
            if (!hasSr && !hasTr) return null;

            HisKskProfileSO so = new HisKskProfileSO();
            so.listHisKskProfileExpression.Add(o => o.IS_ACTIVE == 1);
            if (hasSr && hasTr)
            {
                so.listHisKskProfileExpression.Add(o =>
                    (o.SERVICE_REQ_ID.HasValue && serviceReqIds.Contains(o.SERVICE_REQ_ID.Value)) ||
                    (o.TREATMENT_ID.HasValue && treatmentIds.Contains(o.TREATMENT_ID.Value)));
            }
            else if (hasSr)
            {
                so.listHisKskProfileExpression.Add(o => o.SERVICE_REQ_ID.HasValue && serviceReqIds.Contains(o.SERVICE_REQ_ID.Value));
            }
            else
            {
                so.listHisKskProfileExpression.Add(o => o.TREATMENT_ID.HasValue && treatmentIds.Contains(o.TREATMENT_ID.Value));
            }
            return DAOWorker.HisKskProfileDAO.Get(so, param);
        }

        /// <summary>Lich su kham: HIS_KSK_GENERAL theo SERVICE_REQ_IDs + HIS_DHST + checklist HIS_DISEASE_DETAIL_RESULT.</summary>
        private List<HisKskProfileExamSDO> BuildExams(List<long> serviceReqIds)
        {
            List<HIS_KSK_GENERAL> generals = new HisKskGeneral.HisKskGeneralGet(param).Get(new HisKskGeneral.HisKskGeneralFilterQuery { SERVICE_REQ_IDs = serviceReqIds });
            if (!IsNotNullOrEmpty(generals))
            {
                return new List<HisKskProfileExamSDO>();
            }

            // Lich su moi nhat len truoc
            generals = generals.OrderByDescending(o => o.MODIFY_TIME ?? o.CREATE_TIME ?? o.ID).ToList();

            List<long> generalIds = generals.Select(o => o.ID).Distinct().ToList();

            // Sinh ton theo DHST_ID xuat hien tren cac ban ghi KSK general
            List<long> dhstIds = generals.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value).Distinct().ToList();
            List<HIS_DHST> dhsts = null;
            if (dhstIds.Count > 0)
            {
                dhsts = new HisDhst.HisDhstGet(param).Get(new HisDhst.HisDhstFilterQuery { IDs = dhstIds });
            }

            // Checklist ket qua theo KSK_GENERAL_ID
            List<HIS_DISEASE_DETAIL_RESULT> diseaseResults = this.GetDiseaseDetailResults(generalIds);

            List<HisKskProfileExamSDO> exams = new List<HisKskProfileExamSDO>();
            foreach (HIS_KSK_GENERAL general in generals)
            {
                HisKskProfileExamSDO exam = new HisKskProfileExamSDO();
                exam.HisKskGeneral = general;
                if (general.DHST_ID.HasValue && dhsts != null)
                {
                    exam.HisDhst = dhsts.FirstOrDefault(o => o.ID == general.DHST_ID.Value);
                }
                if (diseaseResults != null)
                {
                    exam.HisDiseaseDetailResults = diseaseResults.Where(o => o.KSK_GENERAL_ID.HasValue && o.KSK_GENERAL_ID.Value == general.ID).ToList();
                }
                exams.Add(exam);
            }
            return exams;
        }

        /// <summary>
        /// HIS_DISEASE_DETAIL_RESULT khong co truong loc KSK_GENERAL_ID nen dung SO truc tiep.
        /// Chia lo (&lt;=900) de tranh gioi han IN-list cua Oracle.
        /// </summary>
        private List<HIS_DISEASE_DETAIL_RESULT> GetDiseaseDetailResults(List<long> kskGeneralIds)
        {
            if (!IsNotNullOrEmpty(kskGeneralIds))
            {
                return null;
            }

            const int CHUNK_SIZE = 900;
            List<HIS_DISEASE_DETAIL_RESULT> result = new List<HIS_DISEASE_DETAIL_RESULT>();
            for (int i = 0; i < kskGeneralIds.Count; i += CHUNK_SIZE)
            {
                List<long> chunk = kskGeneralIds.GetRange(i, Math.Min(CHUNK_SIZE, kskGeneralIds.Count - i));
                HisDiseaseDetailResultSO so = new HisDiseaseDetailResultSO();
                so.listHisDiseaseDetailResultExpression.Add(o => o.KSK_GENERAL_ID.HasValue && chunk.Contains(o.KSK_GENERAL_ID.Value));
                List<HIS_DISEASE_DETAIL_RESULT> part = DAOWorker.HisDiseaseDetailResultDAO.Get(so, param);
                if (part != null && part.Count > 0)
                {
                    result.AddRange(part);
                }
            }
            return result;
        }

        /// <summary>Tien su tiem chung: HIS_HEALTH_VACCINATION neo theo cac y lenh (SERVICE_REQ_ID).</summary>
        private List<HIS_HEALTH_VACCINATION> BuildVaccinations(List<long> serviceReqIds)
        {
            if (!IsNotNullOrEmpty(serviceReqIds))
            {
                return new List<HIS_HEALTH_VACCINATION>();
            }
            return new HisHealthVaccination.HisHealthVaccinationGet(param).GetByServiceReqIds(serviceReqIds);
        }

        /// <summary>Moi quan he / tien su gia dinh: HIS_KSK_RELATION neo theo ho so KSK (KSK_PROFILE_ID).</summary>
        private List<HIS_KSK_RELATION> BuildRelations(List<HIS_KSK_PROFILE> profiles)
        {
            if (!IsNotNullOrEmpty(profiles))
            {
                return new List<HIS_KSK_RELATION>();
            }
            List<long> profileIds = profiles.Select(o => o.ID).Distinct().ToList();
            return new HisKskRelation.HisKskRelationGet(param).GetByProfileIds(profileIds);
        }

        private static List<long> Distinct(List<long> ids)
        {
            if (ids == null || ids.Count == 0) return null;
            return ids.Distinct().ToList();
        }
    }
}
