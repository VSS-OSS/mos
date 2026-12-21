using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisAntibioticMicrobi;
using MOS.MANAGER.HisAntibioticOldReg;
using MOS.MANAGER.HisAntibioticNewReg;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.Config;

namespace MOS.MANAGER.HisAntibioticRequest
{
    class HisAntibioticRequestSdo : BusinessBase
    {
        private HisDhstCreate dhstCreate;
        private HisDhstUpdate dhstUpdate;

        private HisAntibioticRequestCreate antibioticRequestCreate;
        private HisAntibioticMicrobiCreate antibioticMicrobiCreate;
        private HisAntibioticOldRegCreate antibioticOldRegCreate;
        private HisAntibioticNewRegCreate antibioticNewRegCreate;

        private HisAntibioticRequestUpdate antibioticRequestUpdate;

        private HisAntibioticMicrobiTruncate antibioticMicrobiTruncate;
        private HisAntibioticOldRegTruncate antibioticOldRegTruncate;
        private HisAntibioticNewRegTruncate antibioticNewRegTruncate;

        private List<HIS_ANTIBIOTIC_MICROBI> oldMicrobis = null;
        private List<HIS_ANTIBIOTIC_OLD_REG> oldOldRegs = null;
        private List<HIS_ANTIBIOTIC_NEW_REG> oldNewRegs = null;
        //PT-55625: cac phieu xuat duoc tu dong gan vao phieu yeu cau (dung de rollback)
        private List<HIS_EXP_MEST> backfilledExpMests = null;

        internal HisAntibioticRequestSdo()
            : base()
        {
            this.Init();
        }

        internal HisAntibioticRequestSdo(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.dhstCreate = new HisDhstCreate(param);
            this.dhstUpdate = new HisDhstUpdate(param);

            this.antibioticRequestCreate = new HisAntibioticRequestCreate(param);
            this.antibioticMicrobiCreate = new HisAntibioticMicrobiCreate(param);
            this.antibioticOldRegCreate = new HisAntibioticOldRegCreate(param);
            this.antibioticNewRegCreate = new HisAntibioticNewRegCreate(param);

            this.antibioticRequestUpdate = new HisAntibioticRequestUpdate(param);

            this.antibioticMicrobiTruncate = new HisAntibioticMicrobiTruncate(param);
            this.antibioticOldRegTruncate = new HisAntibioticOldRegTruncate(param);
            this.antibioticNewRegTruncate = new HisAntibioticNewRegTruncate(param);

            this.oldMicrobis = new List<HIS_ANTIBIOTIC_MICROBI>();
            this.oldOldRegs = new List<HIS_ANTIBIOTIC_OLD_REG>();
            this.oldNewRegs = new List<HIS_ANTIBIOTIC_NEW_REG>();
            this.backfilledExpMests = new List<HIS_EXP_MEST>();
        }

        internal bool Run(HisAntibioticRequestSDO data, ref HisAntibioticRequestResultSDO resultData)
        {
            bool result = false;
            try
            {
                WorkPlaceSDO workPlace = null;
                HIS_EXP_MEST expMest = null;
                HIS_DHST dhst = null;
                HIS_ANTIBIOTIC_REQUEST antibioticRequest = null;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HisAntibioticRequestCheck checker = new HisAntibioticRequestCheck(param);

                bool valid = true;
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && this.HasWorkPlaceInfo(data.WorkingRoomId, ref workPlace);
                valid = valid && checker.IsValidRequest(data.AntibioticMicrobis, data.AntibioticRequest);
                valid = valid && checker.IsValidExpMestId(data.ExpMestId, workPlace, loginname, data.AntibioticRequest.ID, ref expMest);
                valid = valid && checker.IsValidUpdate(data.AntibioticRequest, workPlace, loginname, ref antibioticRequest);
                valid = valid && checker.IsValidNotStartDateOrUseDay(data.AntibioticNewRegs);
                if (valid)
                {
                    if (data.AntibioticRequest.ID == 0)
                    {
                        this.ProcessCreateDHST(data.Temperature, data.Weight, data.Height, expMest.TDL_TREATMENT_ID.Value, data.WorkingRoomId, ref dhst);
                        this.ProcessCreateAntibioticRequest(data, workPlace, loginname, username, dhst.ID, expMest.TDL_TREATMENT_ID.Value, ref antibioticRequest);
                        if (IsNotNullOrEmpty(data.AntibioticMicrobis))
                        {
                            this.ProcessCreateAntibioticMicrobis(data.AntibioticMicrobis, antibioticRequest.ID);
                        }
                        if (IsNotNullOrEmpty(data.AntibioticOldRegs))
                        {
                            this.ProcessCreateAntibioticOldRegs(data.AntibioticOldRegs, antibioticRequest.ID);
                        }
                        if (IsNotNullOrEmpty(data.AntibioticNewRegs))
                        {
                            this.ProcessCreateAntibioticNewRegs(data.AntibioticNewRegs, antibioticRequest.ID);
                        }
                        //PT-55625: gan phieu theo dung pham vi ngay dieu tri khai tren phieu.
                        //Don dang mo form co the la don cua ngay khac (danh sach hoi tao phieu khong theo thu tu ngay),
                        //nen khong gan mu vao don do nua.
                        int assignedCount = this.ProcessBackfillExpMestInRange(antibioticRequest.ID, expMest.TDL_TREATMENT_ID.Value, data.AntibioticNewRegs, loginname);
                        if (assignedCount == 0)
                        {
                            //Khong co don nao nam trong pham vi ngay cua phieu -> gan tam don dang mo form
                            //de phieu khong bi mo coi (phieu khong co don se khong duyet duoc).
                            this.ProcessExpMest(expMest, antibioticRequest.ID);
                        }
                    }
                    if (data.AntibioticRequest.ID > 0)
                    {
                        if (IsNotNull(antibioticRequest))
                        {
                            this.ProcessUpdateDHST(antibioticRequest.DHST_ID, antibioticRequest.TREATMENT_ID, data.Temperature, data.Weight, data.Height, data.WorkingRoomId, ref dhst);
                            this.ProcessUpdateAntibioticRequest(data.AntibioticRequest, antibioticRequest);
                            this.ProcessUpdateAntibioticMicrobis(data.AntibioticMicrobis, antibioticRequest.ID);
                            this.ProcessUpdateAntibioticOldRegs(data.AntibioticOldRegs, antibioticRequest.ID);
                            this.ProcessUpdateAntibioticNewRegs(data.AntibioticNewRegs, antibioticRequest.ID);

                            //PT-55625: bac si mo rong dot dieu tri tren phieu da co -> gan them cac don nam trong pham vi moi
                            this.ProcessBackfillExpMestInRange(antibioticRequest.ID, antibioticRequest.TREATMENT_ID, data.AntibioticNewRegs, loginname);
                        }
                    }

                    result = true;
                    resultData = new HisAntibioticRequestResultSDO();
                    HisAntibioticRequestViewFilterQuery filter = new HisAntibioticRequestViewFilterQuery();
                    filter.ID = antibioticRequest.ID;
                    resultData.AntibioticRequest = new HisAntibioticRequestGet().GetView(filter).FirstOrDefault();
                    resultData.AntibioticMicrobis = data.AntibioticMicrobis;
                    resultData.AntibioticOldRegs = data.AntibioticOldRegs;
                    HisAntibioticNewRegViewFilterQuery newRegFilter = new HisAntibioticNewRegViewFilterQuery();
                    newRegFilter.IDs = data.AntibioticNewRegs.Select(s => s.ID).ToList();
                    resultData.AntibioticNewRegs = new HisAntibioticNewRegGet().GetView(newRegFilter);
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessUpdateAntibioticRequest(HIS_ANTIBIOTIC_REQUEST newData, HIS_ANTIBIOTIC_REQUEST oldData)
        {
            if (IsNotNull(newData) && IsNotNull(oldData))
            {
                newData.DHST_ID = oldData.DHST_ID;
                newData.REQUEST_DEPARTMENT_ID = oldData.REQUEST_DEPARTMENT_ID;
                //TKT-1233: phieu binh thuong giu nguyen REQUEST_TIME nhu cu.
                //Phieu da luu REQUEST_TIME = 0 (khong hien o man Duoc duyet) thi nhan gia tri moi may tram gui.
                if (oldData.REQUEST_TIME > 0)
                {
                    newData.REQUEST_TIME = oldData.REQUEST_TIME;
                }
                else if (newData.REQUEST_TIME <= 0)
                {
                    //May tram van gui 0 (ban cu): lay thoi gian tao phieu, neu khong co thi lay gio may chu
                    newData.REQUEST_TIME = (oldData.CREATE_TIME.HasValue && oldData.CREATE_TIME.Value > 0)
                        ? oldData.CREATE_TIME.Value
                        : Inventec.Common.DateTime.Get.Now().Value;
                }
                newData.REQUEST_LOGINNAME = oldData.REQUEST_LOGINNAME;
                newData.REQUEST_USERNAME = oldData.REQUEST_USERNAME;
                newData.ANTIBIOTIC_REQUEST_STT = Constant.IS_TRUE;
                newData.TREATMENT_ID = oldData.TREATMENT_ID;
                if (!this.antibioticRequestUpdate.Update(newData))
                {
                    throw new Exception("Cap nhat HIS_ANTIBIOTIC_REQUEST that bai .Rollback du lieu");
                }
            }
        }

        private void ProcessUpdateAntibioticNewRegs(List<HIS_ANTIBIOTIC_NEW_REG> antibioticNewRegs, long antibioticRequestId)
        {
            HisAntibioticNewRegFilterQuery filter = new HisAntibioticNewRegFilterQuery();
            filter.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
            var oldAntibioticNewReg = new HisAntibioticNewRegGet().Get(filter);
            this.oldNewRegs.AddRange(oldAntibioticNewReg);
            if (IsNotNullOrEmpty(oldAntibioticNewReg))
            {
                if (!this.antibioticNewRegTruncate.TruncateList(oldAntibioticNewReg))
                {
                    throw new Exception("Xoa du lieu cu HIS_ANTIBIOTIC_NEW_REG that bai .Rollback du lieu");
                }
            }
            if (IsNotNullOrEmpty(antibioticNewRegs))
            {
                foreach (var item in antibioticNewRegs)
                {
                    item.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
                    //PT-55625: tinh lai END_DATE thay vi tin vao gia tri client gui len
                    this.SetEndDate(item);
                }
                if (!this.antibioticNewRegCreate.CreateList(antibioticNewRegs))
                {
                    throw new Exception("Cap nhat du lieu HIS_ANTIBIOTIC_NEW_REG that bai .Rollback du lieu");
                }
            }
        }

        private void ProcessUpdateAntibioticOldRegs(List<HIS_ANTIBIOTIC_OLD_REG> antibioticOldRegs, long antibioticRequestId)
        {
            HisAntibioticOldRegFilterQuery filter = new HisAntibioticOldRegFilterQuery();
            filter.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
            var oldAntibioticOldReg = new HisAntibioticOldRegGet().Get(filter);
            this.oldOldRegs.AddRange(oldAntibioticOldReg);
            if (IsNotNullOrEmpty(oldAntibioticOldReg))
            {
                if (!this.antibioticOldRegTruncate.TruncateList(oldAntibioticOldReg))
                {
                    throw new Exception("Xoa du lieu cu HIS_ANTIBIOTIC_OLD_REG that bai .Rollback du lieu");
                }
            }
            if (IsNotNullOrEmpty(antibioticOldRegs))
            {
                antibioticOldRegs.ForEach(o => o.ANTIBIOTIC_REQUEST_ID = antibioticRequestId);
                if (!this.antibioticOldRegCreate.CreateList(antibioticOldRegs))
                {
                    throw new Exception("Cap nhat du lieu HIS_ANTIBIOTIC_OLD_REG that bai .Rollback du lieu");
                }
            }
        }

        private void ProcessUpdateAntibioticMicrobis(List<HIS_ANTIBIOTIC_MICROBI> antibioticMicrobis, long antibioticRequestId)
        {
            HisAntibioticMicrobiFilterQuery filter = new HisAntibioticMicrobiFilterQuery();
            filter.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
            var oldAntibioticMicrobis = new HisAntibioticMicrobiGet().Get(filter);
            this.oldMicrobis.AddRange(oldAntibioticMicrobis);
            if (IsNotNullOrEmpty(oldAntibioticMicrobis))
            {
                if (!this.antibioticMicrobiTruncate.TruncateList(oldAntibioticMicrobis))
                {
                    throw new Exception("Xoa du lieu cu HIS_ANTIBIOTIC_MICROBI that bai .Rollback du lieu");
                }
            }
            if (IsNotNullOrEmpty(antibioticMicrobis))
            {
                antibioticMicrobis.ForEach(o => o.ANTIBIOTIC_REQUEST_ID = antibioticRequestId);
                if (!this.antibioticMicrobiCreate.CreateList(antibioticMicrobis))
                {
                    throw new Exception("Cap nhat du lieu HIS_ANTIBIOTIC_MICROBI that bai .Rollback du lieu");
                }
            }
        }

        private void ProcessUpdateDHST(long dhstId, long treatmentId, decimal? temperature, decimal? weight, decimal? height, long workingRoomId, ref HIS_DHST dhst)
        {
            dhst = new HisDhstGet().GetById(dhstId);
            if (IsNotNull(dhst))
            {
                dhst.TEMPERATURE = temperature;
                dhst.WEIGHT = weight;
                dhst.HEIGHT = height;
                if (!this.dhstUpdate.Update(dhst))
                {
                    throw new Exception("Cap nhat His Dhst that bai .Rollback du lieu");
                }
            }
            else
            {
                this.ProcessCreateDHST(temperature, weight, height, treatmentId, workingRoomId, ref dhst);
            }
        }

        private void ProcessCreateDHST(decimal? temperature, decimal? weight, decimal? height, long treatmentId, long workingRoomId, ref HIS_DHST dhst)
        {
            dhst = new HIS_DHST();
            dhst.TEMPERATURE = temperature;
            dhst.WEIGHT = weight;
            dhst.HEIGHT = height;
            dhst.TREATMENT_ID = treatmentId;
            dhst.EXECUTE_ROOM_ID = workingRoomId;
            if (!this.dhstCreate.Create(dhst))
            {
                throw new Exception("Tao moi His Dhst that bai .Rollback du lieu");
            }
        }

        private void ProcessCreateAntibioticRequest(HisAntibioticRequestSDO data, WorkPlaceSDO workPlace, string loginname, string username, long dhstId, long treatmentId, ref HIS_ANTIBIOTIC_REQUEST antibioticRequest)
        {
            Mapper.CreateMap<HIS_ANTIBIOTIC_REQUEST, HIS_ANTIBIOTIC_REQUEST>();
            antibioticRequest = Mapper.Map<HIS_ANTIBIOTIC_REQUEST>(data.AntibioticRequest);
            antibioticRequest.DHST_ID = dhstId;
            antibioticRequest.REQUEST_DEPARTMENT_ID = workPlace.DepartmentId;
            //TKT-1233: may tram gui REQUEST_TIME trong (0) thi gan gio may chu,
            //tranh phieu luu REQUEST_TIME = 0 khong hien o man Duoc duyet (loc theo REQUEST_TIME)
            if (antibioticRequest.REQUEST_TIME <= 0)
            {
                antibioticRequest.REQUEST_TIME = Inventec.Common.DateTime.Get.Now().Value;
            }
            antibioticRequest.REQUEST_LOGINNAME = loginname;
            antibioticRequest.REQUEST_USERNAME = username;
            antibioticRequest.ANTIBIOTIC_REQUEST_STT = Constant.IS_TRUE;
            antibioticRequest.TREATMENT_ID = treatmentId;
            if (!this.antibioticRequestCreate.Create(antibioticRequest))
            {
                throw new Exception("Tao moi yeu cau su dung khang sinh that bai .Rollback du lieu");
            }
        }

        private void ProcessExpMest(HIS_EXP_MEST expMest, long antibioticRequestId)
        {
            expMest.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
            if (!DAOWorker.HisExpMestDAO.Update(expMest))
            {
                throw new Exception("Cap nhat HIS_EXP_MEST that bai .Rollback du lieu");
            }
        }

        private void ProcessCreateAntibioticNewRegs(List<HIS_ANTIBIOTIC_NEW_REG> antibioticNewRegs, long antibioticRequestId)
        {
            foreach (var item in antibioticNewRegs)
            {
                item.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
                this.SetEndDate(item);
            }
            if (!this.antibioticNewRegCreate.CreateList(antibioticNewRegs))
            {
                throw new Exception("Tao moi HIS_ANTIBIOTIC_NEW_REG that bai .Rollback du lieu");
            }
        }

        /// <summary>
        /// Tinh ngay ket thuc dot dieu tri cua mot hoat chat tren phieu: END_DATE = START_DATE + USE_DAY - 1.
        /// Chi ap dung khi quan ly phieu theo dot dieu tri (POLICY_OPTION = 2).
        /// </summary>
        private void SetEndDate(HIS_ANTIBIOTIC_NEW_REG antibioticNewReg)
        {
            if (HisAntibioticRequestCFG.POLICY_OPTION != HisAntibioticRequestCFG.PolicyOption.OPTION2) return;
            if (!antibioticNewReg.START_DATE.HasValue || !antibioticNewReg.USE_DAY.HasValue) return;

            DateTime startTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(antibioticNewReg.START_DATE.Value).Value;
            DateTime endDate = startTime.AddDays((int)antibioticNewReg.USE_DAY - 1);
            antibioticNewReg.END_DATE = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(endDate);
        }

        /// <summary>
        /// PT-55625 - Gan phieu yeu cau su dung khang sinh cho cac don thuoc THEO NGAY:
        /// moi don cua cung dot dieu tri co ngay nam trong pham vi [START_DATE, END_DATE] khai tren phieu
        /// deu duoc gan vao phieu do. Nho vay bac si nhap phieu tu ngay 07 thi phieu gan dung don ngay 07,
        /// khong phu thuoc vao don nao dang mo form.
        /// Nguyen tac: chi gan khi phieu phu TOAN BO hoat chat can phe duyet co trong don,
        /// neu khong se lam mat canh bao cua hoat chat chua duoc yeu cau.
        /// </summary>
        /// <returns>So don thuoc da duoc gan vao phieu</returns>
        private int ProcessBackfillExpMestInRange(long antibioticRequestId, long treatmentId, List<HIS_ANTIBIOTIC_NEW_REG> antibioticNewRegs, string loginname)
        {
            int assignedCount = 0;

            //Chi ap dung cho cau hinh quan ly phieu theo tung dot dieu tri
            if (HisAntibioticRequestCFG.POLICY_OPTION != HisAntibioticRequestCFG.PolicyOption.OPTION2) return assignedCount;
            if (!IsNotNullOrEmpty(antibioticNewRegs)) return assignedCount;

            //Pham vi ngay dieu tri cua tung hoat chat tren phieu
            Dictionary<long, List<HIS_ANTIBIOTIC_NEW_REG>> rangeByAcin = antibioticNewRegs
                .Where(o => o.START_DATE.HasValue && o.END_DATE.HasValue)
                .GroupBy(o => o.ACTIVE_INGREDIENT_ID)
                .ToDictionary(o => o.Key, o => o.ToList());
            if (rangeByAcin.Count == 0) return assignedCount;

            //Khong loc ngay o tang DB: khi GET_BY_DATE = 1 thi tieu chi ngay cua tung don la
            //USE_TIME neu co, nguoc lai la INTRUCTION_TIME - dung nhu HisExpMestProcessor khi ke don.
            //Loc theo ho so dieu tri roi doi chieu ngay trong bo nho de khong lech tieu chi.
            HisExpMestFilterQuery filter = new HisExpMestFilterQuery();
            filter.TDL_TREATMENT_ID = treatmentId;
            List<HIS_EXP_MEST> expMests = new HisExpMestGet(param).Get(filter);
            if (!IsNotNullOrEmpty(expMests)) return assignedCount;

            List<HIS_EXP_MEST> candidates = expMests
                .Where(o => !o.ANTIBIOTIC_REQUEST_ID.HasValue
                    && o.IS_USING_APPROVAL_REQUIRED == Constant.IS_TRUE
                    && o.REQ_LOGINNAME == loginname
                    && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE
                    && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                    && o.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REJECT)
                .ToList();
            if (!IsNotNullOrEmpty(candidates)) return assignedCount;

            HisExpMestMedicineFilterQuery medicineFilter = new HisExpMestMedicineFilterQuery();
            medicineFilter.EXP_MEST_IDs = candidates.Select(o => o.ID).ToList();
            List<HIS_EXP_MEST_MEDICINE> expMestMedicines = new HisExpMestMedicineGet().Get(medicineFilter);
            if (!IsNotNullOrEmpty(expMestMedicines)) return assignedCount;

            bool byUseTime = HisAntibioticRequestCFG.GET_BY_DATE_OPTION == HisAntibioticRequestCFG.GetByDateOption.OPTION1;

            foreach (var expMest in candidates)
            {
                //Ngay cua don: cat bo gio phut giay de doi chieu voi pham vi ngay dieu tri
                long? presTime = byUseTime && expMest.TDL_USE_TIME.HasValue ? expMest.TDL_USE_TIME : expMest.TDL_INTRUCTION_TIME;
                if (!presTime.HasValue) continue;
                long presDate = presTime.Value - presTime.Value % 1000000;

                //Danh sach hoat chat "can phe duyet" co trong don
                List<long> medicineTypeIds = expMestMedicines
                    .Where(o => o.EXP_MEST_ID == expMest.ID && o.TDL_MEDICINE_TYPE_ID.HasValue)
                    .Select(o => o.TDL_MEDICINE_TYPE_ID.Value).Distinct().ToList();
                if (!IsNotNullOrEmpty(medicineTypeIds)) continue;

                List<long> activeIngredientIds = HisMedicineTypeAcinCFG.APPROVAL_REQUIRED != null
                    ? HisMedicineTypeAcinCFG.APPROVAL_REQUIRED.Where(o => medicineTypeIds.Contains(o.MEDICINE_TYPE_ID)).Select(o => o.ACTIVE_INGREDIENT_ID).Distinct().ToList()
                    : null;
                if (!IsNotNullOrEmpty(activeIngredientIds)) continue;

                //Phieu phai phu toan bo hoat chat can phe duyet cua don, tai dung ngay cua don
                bool isCovered = activeIngredientIds.All(o => rangeByAcin.ContainsKey(o)
                    && rangeByAcin[o].Any(t => t.START_DATE.Value <= presDate && t.END_DATE.Value >= presDate));
                if (!isCovered) continue;

                expMest.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
                if (!DAOWorker.HisExpMestDAO.Update(expMest))
                {
                    throw new Exception("Cap nhat HIS_EXP_MEST that bai .Rollback du lieu");
                }
                this.backfilledExpMests.Add(expMest);
                assignedCount++;
            }

            LogSystem.Info("PT-55625. Da gan phieu yeu cau su dung khang sinh theo pham vi ngay dieu tri."
                + Inventec.Common.Logging.LogUtil.TraceData("antibioticRequestId", antibioticRequestId)
                + Inventec.Common.Logging.LogUtil.TraceData("assignedCount", assignedCount)
                + Inventec.Common.Logging.LogUtil.TraceData("expMestIds", this.backfilledExpMests.Select(o => o.ID).ToList()));

            return assignedCount;
        }

        private void ProcessCreateAntibioticOldRegs(List<HIS_ANTIBIOTIC_OLD_REG> antibioticOldRegs, long antibioticRequestId)
        {
            antibioticOldRegs.ForEach(o => o.ANTIBIOTIC_REQUEST_ID = antibioticRequestId);
            if (!this.antibioticOldRegCreate.CreateList(antibioticOldRegs))
            {
                throw new Exception("Tao moi HIS_ANTIBIOTIC_OLD_REG that bai .Rollback du lieu");
            }
        }

        private void ProcessCreateAntibioticMicrobis(List<HIS_ANTIBIOTIC_MICROBI> antibioticMicrobis, long antibioticRequestId)
        {
            antibioticMicrobis.ForEach(o => o.ANTIBIOTIC_REQUEST_ID = antibioticRequestId);
            if (!this.antibioticMicrobiCreate.CreateList(antibioticMicrobis))
            {
                throw new Exception("Tao moi HIS_ANTIBIOTIC_MICROBI that bai .Rollback du lieu");
            }
        }

        internal void Rollback()
        {
            this.dhstCreate.RollbackData();
            this.antibioticRequestCreate.RollbackData();
            this.antibioticRequestUpdate.RollbackData();
            if (IsNotNullOrEmpty(this.oldMicrobis))
            {
                if (!DAOWorker.HisAntibioticMicrobiDAO.CreateList(this.oldMicrobis))
                {
                    LogSystem.Warn("Rollback du lieu HisAntibioticMicrobi that bai, can kiem tra lai.");
                }
                this.oldMicrobis = null;
            }
            if (IsNotNullOrEmpty(this.oldNewRegs))
            {
                if (!DAOWorker.HisAntibioticNewRegDAO.CreateList(this.oldNewRegs))
                {
                    LogSystem.Warn("Rollback du lieu HisAntibioticNewReg that bai, can kiem tra lai.");
                }
                this.oldNewRegs = null;
            }
            if (IsNotNullOrEmpty(this.oldOldRegs))
            {
                if (!DAOWorker.HisAntibioticOldRegDAO.CreateList(this.oldOldRegs))
                {
                    LogSystem.Warn("Rollback du lieu HisAntibioticOldRegDAO that bai, can kiem tra lai.");
                }
                this.oldOldRegs = null;
            }
            this.antibioticNewRegCreate.RollbackData();
            this.antibioticOldRegCreate.RollbackData();
            this.antibioticMicrobiCreate.RollbackData();
            //PT-55625: go lien ket phieu yeu cau khoi cac don da duoc tu dong gan
            if (IsNotNullOrEmpty(this.backfilledExpMests))
            {
                foreach (var expMest in this.backfilledExpMests)
                {
                    expMest.ANTIBIOTIC_REQUEST_ID = null;
                    if (!DAOWorker.HisExpMestDAO.Update(expMest))
                    {
                        LogSystem.Warn("Rollback lien ket phieu yeu cau su dung khang sinh tren HIS_EXP_MEST that bai, can kiem tra lai. ID = " + expMest.ID);
                    }
                }
                this.backfilledExpMests = null;
            }
        }
    }
}
