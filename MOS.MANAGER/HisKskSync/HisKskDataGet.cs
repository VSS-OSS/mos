using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskSync
{
    /// <summary>
    /// Lay du lieu tong hop cua ho so KSK.
    /// Toi uu: cac truy van doc lap chay SONG SONG theo 3 pha (moi DAO Get tu mo AppContext rieng nen an toan).
    ///   Pha 1: 8 bang KSK + y lenh (deu loc theo SERVICE_REQ_IDs).
    ///   Pha 2: HIS_TREATMENT, HIS_DHST, HIS_KSK_UNEI_VATY, HIS_PERIOD_DRIVER_DITY (x2) - phu thuoc ket qua pha 1.
    ///   Pha 3: HIS_KSK_CONTRACT, HIS_VACCINE_TYPE, HIS_DISEASE_TYPE (x2) - phu thuoc ket qua pha 2.
    /// </summary>
    internal class HisKskDataGet : BusinessBase
    {
        internal HisKskDataGet()
            : base()
        {
        }

        internal HisKskDataGet(CommonParam paramGet)
            : base(paramGet)
        {
        }

        internal HisKskDataSDO Get(HisKskDataFilterQuery filter)
        {
            try
            {
                HisKskDataSDO result = new HisKskDataSDO();

                // Gom dieu kien loc dau vao
                List<long> inputServiceReqIds = new List<long>();
                if (filter.SERVICE_REQ_ID.HasValue) inputServiceReqIds.Add(filter.SERVICE_REQ_ID.Value);
                if (IsNotNullOrEmpty(filter.SERVICE_REQ_IDs)) inputServiceReqIds.AddRange(filter.SERVICE_REQ_IDs);

                List<long> inputTreatmentIds = new List<long>();
                if (filter.TREATMENT_ID.HasValue) inputTreatmentIds.Add(filter.TREATMENT_ID.Value);
                if (IsNotNullOrEmpty(filter.TREATMENT_IDs)) inputTreatmentIds.AddRange(filter.TREATMENT_IDs);
                inputTreatmentIds = Distinct(inputTreatmentIds);

                // Neu khong co dieu kien loc hop le -> tra ve rong (tranh quet toan bang)
                if (!IsNotNullOrEmpty(inputServiceReqIds) && !IsNotNullOrEmpty(inputTreatmentIds))
                {
                    return result;
                }

                // Quy doi ho so dieu tri -> cac y lenh (SERVICE_REQ) cua ho so do
                // (HIS_KSK_GENERAL/OCCUPATIONAL khong co TDL_TREATMENT_ID nen phai di qua HIS_SERVICE_REQ)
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
                List<long> srIds = serviceReqIds; // capture cho closure

                // Tranh lay HIS_SERVICE_REQ 2 lan: neu CHI loc theo treatment thi tai su dung ket qua GetByTreatmentIds.
                // Chi phai lay them khi co SERVICE_REQ_ID dau vao (chua chac nam trong tap treatment).
                List<HIS_SERVICE_REQ> serviceReqs = IsNotNullOrEmpty(inputServiceReqIds) ? null : serviceReqsFromTreatment;

                // ===================== PHA 1 (song song) =====================
                // 8 bang KSK chinh (+ y lenh neu chua co)
                List<Task> phase1 = new List<Task>();
                long? srId1 = OneId(srIds);      // != null khi CHI co 1 y lenh -> dung dieu kien "=" (EF cache duoc plan)
                List<long> srIdN = ManyIds(srIds); // != null khi co tu 2 y lenh tro len -> buoc phai dung IN
                phase1.Add(Task.Factory.StartNew(() => result.HisKskGenerals = new HisKskGeneral.HisKskGeneralGet(param).Get(new HisKskGeneral.HisKskGeneralFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskOccupationals = new HisKskOccupational.HisKskOccupationalGet(param).Get(new HisKskOccupational.HisKskOccupationalFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskOverEighteens = new HisKskOverEighteen.HisKskOverEighteenGet(param).Get(new HisKskOverEighteen.HisKskOverEighteenFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskUnderEighteens = new HisKskUnderEighteen.HisKskUnderEighteenGet(param).Get(new HisKskUnderEighteen.HisKskUnderEighteenFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskUnderSixs = new HisKskUnderSix.HisKskUnderSixGet(param).Get(new HisKskUnderSix.HisKskUnderSixFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskMentals = new HisKskMental.HisKskMentalGet(param).Get(new HisKskMental.HisKskMentalFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                // Mau 06 TT 25/2026 - KSK dinh ky nguoi hanh nghe lai xe o to
                phase1.Add(Task.Factory.StartNew(() => result.HisKskProDrivers = new HisKskProDriver.HisKskProDriverGet(param).Get(new HisKskProDriver.HisKskProDriverFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskDriverCars = new HisKskDriverCar.HisKskDriverCarGet(param).Get(new HisKskDriverCar.HisKskDriverCarFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskPeriodDrivers = new HisKskPeriodDriver.HisKskPeriodDriverGet(param).Get(new HisKskPeriodDriver.HisKskPeriodDriverFilterQuery { SERVICE_REQ_ID = srId1, SERVICE_REQ_IDs = srIdN })));
                phase1.Add(Task.Factory.StartNew(() => result.HisKskOthers = this.GetKskOthers(srIds)));
                if (serviceReqs == null)
                {
                    phase1.Add(Task.Factory.StartNew(() => serviceReqs = new HisServiceReq.HisServiceReqGet(param).Get(new HisServiceReq.HisServiceReqFilterQuery { ID = srId1, IDs = srIdN })));
                }
                Task.WaitAll(phase1.ToArray());

                // ===================== Tinh cac tap ID cho pha 2 =====================
                // Luu y: Distinct() tra ve NULL khi danh sach rong -> khong duoc truyen thang vao new List<long>(...)
                List<long> treatmentIds = new List<long>();
                if (IsNotNullOrEmpty(inputTreatmentIds)) treatmentIds.AddRange(inputTreatmentIds);
                if (IsNotNullOrEmpty(serviceReqs)) treatmentIds.AddRange(serviceReqs.Select(o => o.TREATMENT_ID));
                this.AddTdlTreatmentIds(treatmentIds, result);
                treatmentIds = Distinct(treatmentIds);

                List<long> dhstIds = this.CollectDhstIds(result, serviceReqs);
                List<long> under18Ids = IsNotNullOrEmpty(result.HisKskUnderEighteens) ? result.HisKskUnderEighteens.Select(o => o.ID).ToList() : null;
                List<long> over18Ids = IsNotNullOrEmpty(result.HisKskOverEighteens) ? result.HisKskOverEighteens.Select(o => o.ID).ToList() : null;
                List<long> periodDriverIds = IsNotNullOrEmpty(result.HisKskPeriodDrivers) ? result.HisKskPeriodDrivers.Select(o => o.ID).ToList() : null;
                List<long> proDriverIds = IsNotNullOrEmpty(result.HisKskProDrivers) ? result.HisKskProDrivers.Select(o => o.ID).ToList() : null;

                // ===================== PHA 2 (song song) =====================
                List<HIS_PERIOD_DRIVER_DITY> dityOver18 = null;
                List<HIS_PERIOD_DRIVER_DITY> dityDriver = null;
                List<HIS_PERIOD_DRIVER_DITY> dityProDriver = null;
                List<Task> phase2 = new List<Task>();
                if (IsNotNullOrEmpty(treatmentIds))
                    phase2.Add(Task.Factory.StartNew(() => result.HisTreatments = new HisTreatment.HisTreatmentGet(param).Get(new HisTreatment.HisTreatmentFilterQuery { ID = OneId(treatmentIds), IDs = ManyIds(treatmentIds) })));
                if (IsNotNullOrEmpty(dhstIds))
                    phase2.Add(Task.Factory.StartNew(() => result.HisDhsts = new HisDhst.HisDhstGet(param).Get(new HisDhst.HisDhstFilterQuery { ID = OneId(dhstIds), IDs = ManyIds(dhstIds) })));
                if (IsNotNullOrEmpty(under18Ids))
                    phase2.Add(Task.Factory.StartNew(() => result.HisKskUneiVatys = new HisKskUneiVaty.HisKskUneiVatyGet(param).Get(new HisKskUneiVaty.HisKskUneiVatyFilterQuery { KSK_UNDER_EIGHTEEN_ID = OneId(under18Ids), KSK_UNDER_EIGHTEEN_IDs = ManyIds(under18Ids) })));
                if (IsNotNullOrEmpty(over18Ids))
                    phase2.Add(Task.Factory.StartNew(() => dityOver18 = new HisPeriodDriverDity.HisPeriodDriverDityGet(param).Get(new HisPeriodDriverDity.HisPeriodDriverDityFilterQuery { KSK_OVER_EIGHTEEN_ID = OneId(over18Ids), KSK_OVER_EIGHTEEN_IDs = ManyIds(over18Ids) })));
                if (IsNotNullOrEmpty(periodDriverIds))
                    phase2.Add(Task.Factory.StartNew(() => dityDriver = new HisPeriodDriverDity.HisPeriodDriverDityGet(param).Get(new HisPeriodDriverDity.HisPeriodDriverDityFilterQuery { KSK_PERIOD_DRIVER_ID = OneId(periodDriverIds), KSK_PERIOD_DRIVER_IDs = ManyIds(periodDriverIds) })));
                if (IsNotNullOrEmpty(proDriverIds))
                    phase2.Add(Task.Factory.StartNew(() => dityProDriver = new HisPeriodDriverDity.HisPeriodDriverDityGet(param).Get(new HisPeriodDriverDity.HisPeriodDriverDityFilterQuery { KSK_PRO_DRIVER_ID = OneId(proDriverIds), KSK_PRO_DRIVER_IDs = ManyIds(proDriverIds) })));
                if (phase2.Count > 0) Task.WaitAll(phase2.ToArray());
                // Cau tra loi tien su cua tab lai xe va cua Mau 06 cung danh muc benh "KSK lai xe dinh ky".
                dityDriver = UnionById(dityDriver, dityProDriver, o => o.ID);
                result.HisPeriodDriverDitys = UnionById(dityOver18, dityDriver, o => o.ID);

                // ===================== Tinh cac tap ID cho pha 3 =====================
                List<long> contractIds = IsNotNullOrEmpty(result.HisTreatments)
                    ? Distinct(result.HisTreatments.Where(o => o.TDL_KSK_CONTRACT_ID.HasValue).Select(o => o.TDL_KSK_CONTRACT_ID.Value).ToList())
                    : null;
                List<long> vaccineTypeIds = IsNotNullOrEmpty(result.HisKskUneiVatys)
                    ? Distinct(result.HisKskUneiVatys.Select(o => o.VACCINE_TYPE_ID).ToList())
                    : null;
                List<long> diseaseTypeIdsOver18 = IsNotNullOrEmpty(dityOver18)
                    ? Distinct(dityOver18.Select(o => o.DISEASE_TYPE_ID).ToList())
                    : null;
                List<long> diseaseTypeIdsDriver = IsNotNullOrEmpty(dityDriver)
                    ? Distinct(dityDriver.Select(o => o.DISEASE_TYPE_ID).ToList())
                    : null;

                // ===================== PHA 3 (song song) =====================
                List<HIS_DISEASE_TYPE> diseaseOver18 = null;
                List<HIS_DISEASE_TYPE> diseaseDriver = null;
                List<Task> phase3 = new List<Task>();
                if (IsNotNullOrEmpty(contractIds))
                    phase3.Add(Task.Factory.StartNew(() => result.HisKskContracts = new HisKskContract.HisKskContractGet(param).Get(new HisKskContract.HisKskContractFilterQuery { ID = OneId(contractIds), IDs = ManyIds(contractIds) })));
                if (IsNotNullOrEmpty(vaccineTypeIds))
                    phase3.Add(Task.Factory.StartNew(() => result.HisVaccineTypes = new HisVaccineType.HisVaccineTypeGet(param).Get(new HisVaccineType.HisVaccineTypeFilterQuery { IS_ACTIVE = 1, ID = OneId(vaccineTypeIds), IDs = ManyIds(vaccineTypeIds) })));
                if (IsNotNullOrEmpty(diseaseTypeIdsOver18))
                    phase3.Add(Task.Factory.StartNew(() => diseaseOver18 = new HisDiseaseType.HisDiseaseTypeGet(param).Get(new HisDiseaseType.HisDiseaseTypeFilterQuery { IS_ACTIVE = 1, IS_KSK_OVER_EIGHTEEN = 1, ID = OneId(diseaseTypeIdsOver18), IDs = ManyIds(diseaseTypeIdsOver18) })));
                if (IsNotNullOrEmpty(diseaseTypeIdsDriver))
                    phase3.Add(Task.Factory.StartNew(() => diseaseDriver = new HisDiseaseType.HisDiseaseTypeGet(param).Get(new HisDiseaseType.HisDiseaseTypeFilterQuery { IS_ACTIVE = 1, IS_KSK_PERIOD_DRIVER = 1, ID = OneId(diseaseTypeIdsDriver), IDs = ManyIds(diseaseTypeIdsDriver) })));
                if (phase3.Count > 0) Task.WaitAll(phase3.ToArray());
                result.HisDiseaseTypes = UnionById(diseaseOver18, diseaseDriver, o => o.ID);

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>HIS_KSK_OTHER khong co truong loc SERVICE_REQ_IDs nen dung SO truc tiep.</summary>
        private List<HIS_KSK_OTHER> GetKskOthers(List<long> serviceReqIds)
        {
            HisKskOtherSO so = new HisKskOtherSO();
            if (serviceReqIds.Count == 1)
            {
                long id = serviceReqIds[0];
                so.listHisKskOtherExpression.Add(o => o.SERVICE_REQ_ID == id);
            }
            else
            {
                so.listHisKskOtherExpression.Add(o => serviceReqIds.Contains(o.SERVICE_REQ_ID));
            }
            return DAOWorker.HisKskOtherDAO.Get(so, param);
        }

        /// <summary>
        /// Tra ve id duy nhat khi danh sach chi co 1 phan tu, nguoc lai tra null.
        /// Muc dich: dung dieu kien "=" thay cho "IN" khi chi co 1 id.
        /// EF6 KHONG cache query plan cho query chua Enumerable.Contains, nen moi lan goi phai
        /// bien dich lai LINQ -> SQL tren EDMX rat lon cua MOS (hang tram ms/cau).
        /// Dieu kien "=" thi duoc cache, tu lan goi thu 2 tro di gan nhu mien phi.
        /// </summary>
        private static long? OneId(List<long> ids)
        {
            return (ids != null && ids.Count == 1) ? (long?)ids[0] : null;
        }

        /// <summary>Cap doi cua OneId: chi tra danh sach khi that su co tu 2 phan tu tro len.</summary>
        private static List<long> ManyIds(List<long> ids)
        {
            return (ids != null && ids.Count > 1) ? ids : null;
        }

        /// <summary>Gom TDL_TREATMENT_ID tu cac ban ghi KSK co truong nay.</summary>
        private void AddTdlTreatmentIds(List<long> treatmentIds, HisKskDataSDO result)
        {
            if (IsNotNullOrEmpty(result.HisKskOverEighteens)) treatmentIds.AddRange(result.HisKskOverEighteens.Select(o => o.TDL_TREATMENT_ID));
            if (IsNotNullOrEmpty(result.HisKskUnderEighteens)) treatmentIds.AddRange(result.HisKskUnderEighteens.Select(o => o.TDL_TREATMENT_ID));
            if (IsNotNullOrEmpty(result.HisKskUnderSixs)) treatmentIds.AddRange(result.HisKskUnderSixs.Where(o => o.TDL_TREATMENT_ID.HasValue).Select(o => o.TDL_TREATMENT_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskMentals)) treatmentIds.AddRange(result.HisKskMentals.Where(o => o.TDL_TREATMENT_ID.HasValue).Select(o => o.TDL_TREATMENT_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskProDrivers)) treatmentIds.AddRange(result.HisKskProDrivers.Where(o => o.TDL_TREATMENT_ID.HasValue).Select(o => o.TDL_TREATMENT_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskDriverCars)) treatmentIds.AddRange(result.HisKskDriverCars.Select(o => o.TDL_TREATMENT_ID));
            if (IsNotNullOrEmpty(result.HisKskPeriodDrivers)) treatmentIds.AddRange(result.HisKskPeriodDrivers.Select(o => o.TDL_TREATMENT_ID));
            if (IsNotNullOrEmpty(result.HisKskOthers)) treatmentIds.AddRange(result.HisKskOthers.Select(o => o.TDL_TREATMENT_ID));
        }

        /// <summary>Gom DHST_ID tu 5 ban ghi KSK co DHST_ID + y lenh.</summary>
        private List<long> CollectDhstIds(HisKskDataSDO result, List<HIS_SERVICE_REQ> serviceReqs)
        {
            List<long> dhstIds = new List<long>();
            if (IsNotNullOrEmpty(result.HisKskGenerals)) dhstIds.AddRange(result.HisKskGenerals.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskOccupationals)) dhstIds.AddRange(result.HisKskOccupationals.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskOverEighteens)) dhstIds.AddRange(result.HisKskOverEighteens.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskUnderEighteens)) dhstIds.AddRange(result.HisKskUnderEighteens.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskUnderSixs)) dhstIds.AddRange(result.HisKskUnderSixs.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskMentals)) dhstIds.AddRange(result.HisKskMentals.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(result.HisKskProDrivers)) dhstIds.AddRange(result.HisKskProDrivers.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            if (IsNotNullOrEmpty(serviceReqs)) dhstIds.AddRange(serviceReqs.Where(o => o.DHST_ID.HasValue).Select(o => o.DHST_ID.Value));
            return Distinct(dhstIds);
        }

        private static List<long> Distinct(List<long> ids)
        {
            if (ids == null || ids.Count == 0) return null;
            return ids.Distinct().ToList();
        }

        private static List<T> UnionById<T>(List<T> a, List<T> b, Func<T, long> keySelector)
        {
            bool hasA = a != null && a.Count > 0;
            bool hasB = b != null && b.Count > 0;
            if (!hasA && !hasB) return null;
            if (!hasB) return a;
            if (!hasA) return b;

            List<T> merged = new List<T>(a);
            HashSet<long> keys = new HashSet<long>(a.Select(keySelector));
            foreach (T item in b)
            {
                if (keys.Add(keySelector(item)))
                {
                    merged.Add(item);
                }
            }
            return merged;
        }
    }
}
