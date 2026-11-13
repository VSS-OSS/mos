using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisDiseaseDetailResult;
using MOS.MANAGER.HisKskGeneral;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReq.Update.Status;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Ksk.KskOfficials
{
    class HisServiceReqKskOfficials : BusinessBase
    {
        private HisServiceReqUpdateFinish hisServiceReqUpdateFinish;
        private HisServiceReqUpdateStart hisServiceReqUpdateStart;
        private HisDhstCreate hisDhstCreate;
        private HisDhstUpdate hisDhstUpdate;
        private HisKskGeneralUpdate hisKskGeneralUpdate;
        private HisKskGeneralCreate hisKskGeneralCreate;
        private HisDiseaseDetailResultCreate hisDiseaseDetailResultCreate;
        private HisDiseaseDetailResultUpdate hisDiseaseDetailResultUpdate;

        // Cac dong bi xoa khi dong bo theo phieu - giu lai de chen lai khi Rollback
        private readonly List<HIS_DISEASE_DETAIL_RESULT> deletedDiseaseDetailResults = new List<HIS_DISEASE_DETAIL_RESULT>();

        internal HisServiceReqKskOfficials()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqKskOfficials(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqUpdateFinish = new HisServiceReqUpdateFinish(param);
            this.hisServiceReqUpdateStart = new HisServiceReqUpdateStart(param);
            this.hisDhstCreate = new HisDhstCreate(param);
            this.hisDhstUpdate = new HisDhstUpdate(param);
            this.hisKskGeneralUpdate = new HisKskGeneralUpdate(param);
            this.hisKskGeneralCreate = new HisKskGeneralCreate(param);
            this.hisDiseaseDetailResultCreate = new HisDiseaseDetailResultCreate(param);
            this.hisDiseaseDetailResultUpdate = new HisDiseaseDetailResultUpdate(param);
        }

        public bool Run(HisServiceReqKskOfficialsSDO data, ref KskOfficialsResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_SERVICE_REQ serviceReq = null;
                WorkPlaceSDO workPlace = null;

                HisServiceReqKskOfficialsCheck checker = new HisServiceReqKskOfficialsCheck(param);
                HisServiceReqCheck reqCheck = new HisServiceReqCheck(param);

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && reqCheck.VerifyId(data.ServiceReqId, ref serviceReq);
                valid = valid && checker.VerifyServiceReq(serviceReq);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                if (valid)
                {
                    HIS_KSK_GENERAL kskGeneral = null;
                    List<HIS_DISEASE_DETAIL_RESULT> diseaseDetailResults = null;

                    if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                    {
                        HIS_SERVICE_REQ serviceReqRaw = null;
                        hisServiceReqUpdateStart.Start(serviceReq, false, ref serviceReqRaw, null, null);
                    }

                    ProcessKskGeneral(data, serviceReq, workPlace, ref kskGeneral);

                    ProcessDhst(data.Dhst, serviceReq.TREATMENT_ID, workPlace, kskGeneral);

                    ProcessDiseaseDetailResults(data.DiseaseDetailResults, kskGeneral, ref diseaseDetailResults);

                    if (data.isFinish && serviceReq.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                    {
                        HIS_SERVICE_REQ serviceReqRaw = null;
                        hisServiceReqUpdateFinish.Finish(serviceReq, false, ref serviceReqRaw, null, null);
                    }

                    resultData = new KskOfficialsResultSDO();
                    resultData.HisKskGeneral = kskGeneral;
                    resultData.HisDhst = data.Dhst;
                    resultData.DiseaseDetailResults = diseaseDetailResults;
                    resultData.HisServiceReq = new HisServiceReqGet().GetViewById(serviceReq.ID);

                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void ProcessKskGeneral(HisServiceReqKskOfficialsSDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, ref HIS_KSK_GENERAL kskGeneral)
        {
            if (IsNotNull(data.KskGeneral))
            {
                data.KskGeneral.SERVICE_REQ_ID = serviceReq.ID;
                //Clear navigation properties de tranh loi EF referential integrity constraint violation
                //khi FK property va navigation object khong dong bo tu client
                data.KskGeneral.HIS_DHST = null;
                data.KskGeneral.HIS_SERVICE_REQ = null;
                data.KskGeneral.HIS_DISEASE_DETAIL_RESULT = null;

                List<HIS_KSK_GENERAL> kskGenerals = new HisKskGeneralGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskGenerals))
                {
                    data.KskGeneral.ID = kskGenerals.First().ID;
                    if (!this.hisKskGeneralUpdate.Update(data.KskGeneral))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
                else if (!this.hisKskGeneralCreate.Create(data.KskGeneral))
                {
                    throw new Exception("Ket thuc nghiep vu");
                }

                kskGeneral = data.KskGeneral;
            }
        }

        private void ProcessDhst(HIS_DHST data, long treatmentId, WorkPlaceSDO workPlace, HIS_KSK_GENERAL kskGeneral)
        {
            if (data != null)
            {
                data.TREATMENT_ID = treatmentId;
                data.EXECUTE_ROOM_ID = workPlace.RoomId;
                data.EXECUTE_DEPARTMENT_ID = workPlace.DepartmentId;
                data.EXECUTE_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXECUTE_LOGINNAME) ? data.EXECUTE_LOGINNAME : Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                data.EXECUTE_USERNAME = !String.IsNullOrWhiteSpace(data.EXECUTE_USERNAME) ? data.EXECUTE_USERNAME : Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                if (data.ID > 0)
                {
                    if (!this.hisDhstUpdate.Update(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
                else
                {
                    if (!this.hisDhstCreate.Create(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }

                if (kskGeneral != null)
                {
                    kskGeneral.DHST_ID = data.ID;
                    //Clear navigation properties de tranh loi EF referential integrity constraint violation
                    //khi FK property (DHST_ID) va navigation object (HIS_DHST.ID) khong dong bo tu client
                    kskGeneral.HIS_DHST = null;
                    kskGeneral.HIS_SERVICE_REQ = null;
                    if (!this.hisKskGeneralUpdate.Update(kskGeneral))
                    {
                        throw new Exception("Cap nhat DHST_ID cho KskGeneral that bai");
                    }
                }
            }
        }

        /// <summary>
        /// Dong bo HIS_DISEASE_DETAIL_RESULT theo KSK_GENERAL_ID (giong HisKskProfileSaveExam):
        /// ID thuoc phieu -> UpdateList; con lai -> CreateList; dong cu cua cac muc (DISEASE_DETAIL_ID) co trong payload
        /// ma khong duoc giu lai -> TruncateList. Dong cua muc khong co trong payload (vd muc do form khac ghi) giu nguyen.
        /// Payload rong -> khong dung gi.
        /// </summary>
        private void ProcessDiseaseDetailResults(List<HIS_DISEASE_DETAIL_RESULT> diseaseDetailResults, HIS_KSK_GENERAL kskGeneral, ref List<HIS_DISEASE_DETAIL_RESULT> resultList)
        {
            if (kskGeneral == null || kskGeneral.ID <= 0 || !IsNotNullOrEmpty(diseaseDetailResults))
            {
                return;
            }

            // Lay dong dang co TRUOC khi tao moi, de dong moi khong lot vao dien can xoa
            List<HIS_DISEASE_DETAIL_RESULT> existing = new HisDiseaseDetailResultGet(param).GetByKskGeneralIds(new List<long> { kskGeneral.ID });
            if (existing == null)
            {
                throw new Exception("Khong lay duoc HIS_DISEASE_DETAIL_RESULT hien co cua KSK_GENERAL_ID = " + kskGeneral.ID);
            }
            List<long> existingIds = existing.Select(o => o.ID).ToList();

            diseaseDetailResults.ForEach(o =>
            {
                o.KSK_GENERAL_ID = kskGeneral.ID;
                o.HIS_KSK_GENERAL = null;
                o.HIS_DISEASE_DETAIL = null;
            });

            // Chi update dong that su thuoc phieu nay; ID la/khong thuoc phieu -> tao moi
            List<HIS_DISEASE_DETAIL_RESULT> toUpdate = diseaseDetailResults.Where(o => o.ID > 0 && existingIds.Contains(o.ID)).ToList();
            List<HIS_DISEASE_DETAIL_RESULT> toCreate = diseaseDetailResults.Except(toUpdate).ToList();
            toCreate.ForEach(o => { o.ID = 0; });

            if (IsNotNullOrEmpty(toUpdate) && !this.hisDiseaseDetailResultUpdate.UpdateList(toUpdate))
            {
                throw new Exception("Cap nhat HIS_DISEASE_DETAIL_RESULT that bai." + LogUtil.TraceData("toUpdate", toUpdate));
            }
            if (IsNotNullOrEmpty(toCreate) && !this.hisDiseaseDetailResultCreate.CreateList(toCreate))
            {
                throw new Exception("Them moi HIS_DISEASE_DETAIL_RESULT that bai." + LogUtil.TraceData("toCreate", toCreate));
            }

            List<long> keepIds = toUpdate.Select(o => o.ID).ToList();
            List<long> payloadDetailIds = diseaseDetailResults.Where(o => o.DISEASE_DETAIL_ID.HasValue).Select(o => o.DISEASE_DETAIL_ID.Value).Distinct().ToList();
            List<HIS_DISEASE_DETAIL_RESULT> toDelete = existing
                .Where(o => !keepIds.Contains(o.ID) && o.DISEASE_DETAIL_ID.HasValue && payloadDetailIds.Contains(o.DISEASE_DETAIL_ID.Value))
                .ToList();
            if (IsNotNullOrEmpty(toDelete))
            {
                if (!DAOWorker.HisDiseaseDetailResultDAO.TruncateList(toDelete))
                {
                    throw new Exception("Xoa dong bo HIS_DISEASE_DETAIL_RESULT that bai." + LogUtil.TraceData("toDelete", toDelete));
                }
                this.deletedDiseaseDetailResults.AddRange(toDelete);
            }

            resultList = diseaseDetailResults;
        }

        private void Rollback()
        {
            try
            {
                // Khoi phuc dong da xoa (giu nguyen ID) truoc, de FK KSK_GENERAL_ID con hop le
                if (IsNotNullOrEmpty(this.deletedDiseaseDetailResults)
                    && !DAOWorker.HisDiseaseDetailResultDAO.CreateList(this.deletedDiseaseDetailResults))
                {
                    LogSystem.Warn("Rollback (re-insert) HIS_DISEASE_DETAIL_RESULT da xoa that bai, can kiem tra lai." + LogUtil.TraceData("deleted", this.deletedDiseaseDetailResults));
                }
                hisDiseaseDetailResultCreate.RollbackData();
                hisDiseaseDetailResultUpdate.RollbackData();

                hisServiceReqUpdateFinish.Rollback();
                hisDhstCreate.RollbackData();
                hisDhstUpdate.RollbackData();
                hisKskGeneralUpdate.RollbackData();
                hisKskGeneralCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
