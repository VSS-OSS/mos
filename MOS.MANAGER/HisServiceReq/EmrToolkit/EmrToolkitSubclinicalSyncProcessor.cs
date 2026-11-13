using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisServiceReq.EmrToolkit.Payload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit
{
    /// <summary>
    /// Day ket qua can lam sang cua MOT phieu len cong EMRToolkit.
    ///
    /// Trang thai ghi vao 3 cot HIS_SERVICE_REQ.EMR_TOOLKIT_* va 3 cot HIS_SERE_SERV.EMR_TOOLKIT_*
    /// bang SQL truc tiep (giong luong 4750 / HOC 3176): cac cot nay khong nam trong EFMODEL nen
    /// luong nghiep vu hien co khong doi chut nao.
    /// Neu CSDL chua duoc bo sung cot -> ghi that bai nhung KHONG lam vo tien trinh.
    /// </summary>
    public class EmrToolkitSubclinicalSyncProcessor : BusinessBase
    {
        /// <summary>Chi canh bao mot lan khi CSDL chua bo sung cot, tranh spam nhat ky</summary>
        private static bool isColumnMissingWarned = false;

        public EmrToolkitSubclinicalSyncProcessor()
            : base()
        {
        }

        /// <summary>
        /// Day mot phieu. Khong nem exception ra ngoai — moi loi deu duoc ghi vao
        /// EMR_TOOLKIT_RESULT = FAIL kem ly do de chu ky sau quet lai.
        /// </summary>
        /// <param name="serviceReq">Phieu can lam sang da hoan thanh</param>
        /// <param name="connection">Thong tin ket noi da parse tu cau hinh</param>
        public void Sync(HIS_SERVICE_REQ serviceReq, EmrToolkitConnectionADO connection)
        {
            try
            {
                if (serviceReq == null || connection == null) return;

                //1. Kiem tra dieu kien day
                string messageValidate = null;
                EmrToolkitPayloadContextADO context = this.BuildContext(serviceReq, connection, ref messageValidate);
                if (context == null)
                {
                    this.UpdateServiceReqResult(serviceReq.ID, EmrToolkitResultOption.FAIL, messageValidate);
                    return;
                }

                //2. Builder theo loai can lam sang cua phieu
                IEmrToolkitPayloadBuilder builder = EmrToolkitPayloadBuilderFactory.Create(serviceReq.SERVICE_REQ_TYPE_ID);
                if (builder == null)
                {
                    this.UpdateServiceReqResult(serviceReq.ID, EmrToolkitResultOption.FAIL,
                        "Chua ho tro day loai can lam sang nay len cong");
                    return;
                }

                //3. Cac dich vu cua phieu
                List<EmrToolkitSereServADO> sereServs = this.GetSereServs(serviceReq.ID);
                if (sereServs.Count == 0)
                {
                    this.UpdateServiceReqResult(serviceReq.ID, EmrToolkitResultOption.FAIL,
                        "Phieu khong co dich vu nao de day");
                    return;
                }

                //4. Day tung dich vu
                LogSystem.Info(string.Format(
                    "EMRTOOLKIT: [BAT DAU] Ma phieu: {0}; ServiceReqId: {1}; So dich vu: {2}",
                    serviceReq.SERVICE_REQ_CODE, serviceReq.ID, sereServs.Count));

                EmrToolkitApiClient apiClient = new EmrToolkitApiClient();
                long branchId = context.Treatment != null ? context.Treatment.BRANCH_ID : 0;
                StringBuilder messageFail = new StringBuilder();
                int successCount = 0;
                int skipCount = 0;

                foreach (EmrToolkitSereServADO sereServ in sereServs)
                {
                    try
                    {
                        //Da day thanh cong va ban ghi tren cong con hieu luc -> khong gui lai
                        if (this.IsStillValid(sereServ))
                        {
                            skipCount++;
                            continue;
                        }

                        string messageBuild = null;
                        object payload = builder.Build(sereServ, context, ref messageBuild);
                        if (payload == null)
                        {
                            LogSystem.Warn(string.Format(
                                "EMRTOOLKIT: [BO QUA] Ma phieu: {0}; SereServId: {1}; Ly do: {2}",
                                serviceReq.SERVICE_REQ_CODE, sereServ.ID, messageBuild));
                            AppendMessage(messageFail, sereServ.ID, messageBuild);
                            continue;
                        }

                        //SoDinhDanhBenhNhan phai trung gia tri da ma hoa trong payload; MaPhieuXN de cong
                        //gop cac dich vu cung phieu thanh 1 phieu in; MaDungChung de RO phuc vu tra cuu
                        EmrToolkitSubmitRequestADO request = new EmrToolkitSubmitRequestADO();
                        request.MaCSKCB = context.MaCskcb;
                        request.SoDinhDanhBenhNhan = context.PatientIdentifier;
                        request.MaPhieuXN = serviceReq.SERVICE_REQ_CODE;
                        request.MaDungChung = GetPayloadServiceCode(payload);
                        request.QCDatChuan = true;

                        EmrToolkitSyncResultADO result = apiClient.Submit(branchId, connection, payload, request,
                            serviceReq.SERVICE_REQ_CODE, sereServ.ID);
                        if (result == null || !result.Success)
                        {
                            AppendMessage(messageFail, sereServ.ID, result != null ? result.Message : "Khong nhan duoc phan hoi tu cong");
                            continue;
                        }

                        this.UpdateSereServRecord(sereServ.ID, result.RecordId, result.ValidUntil);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("EMRTOOLKIT: day dich vu that bai. SereServId: " + sereServ.ID, ex);
                        AppendMessage(messageFail, sereServ.ID, EmrToolkitApiClient.Truncate(ex.Message));
                    }
                }

                //5. Tong ket phieu
                if (messageFail.Length > 0)
                {
                    LogSystem.Error(string.Format(
                        "EMRTOOLKIT: [KET THUC] Ma phieu: {0} that bai. Thanh cong {1}, bo qua {2}. Chi tiet: {3}",
                        serviceReq.SERVICE_REQ_CODE, successCount, skipCount, messageFail.ToString()));
                    this.UpdateServiceReqResult(serviceReq.ID, EmrToolkitResultOption.FAIL, messageFail.ToString());
                }
                else
                {
                    this.UpdateServiceReqResult(serviceReq.ID, EmrToolkitResultOption.SUCCESS, null);
                    LogSystem.Info(string.Format(
                        "EMRTOOLKIT: [KET THUC] Ma phieu: {0} xong. Thanh cong {1} dich vu, bo qua {2} dich vu con hieu luc",
                        serviceReq.SERVICE_REQ_CODE, successCount, skipCount));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("EMRTOOLKIT: day phieu that bai. ServiceReqId: " + (serviceReq != null ? serviceReq.ID : 0), ex);
                if (serviceReq != null)
                {
                    this.UpdateServiceReqResult(serviceReq.ID, EmrToolkitResultOption.FAIL, EmrToolkitApiClient.Truncate(ex.Message));
                }
            }
        }

        #region Chuan bi du lieu

        /// <summary>
        /// Kiem tra dieu kien day va nap mot luot toan bo du lieu chung cua phieu.
        /// Tra null kem ly do khi phieu khong du dieu kien.
        /// </summary>
        private EmrToolkitPayloadContextADO BuildContext(HIS_SERVICE_REQ serviceReq,
            EmrToolkitConnectionADO connection, ref string message)
        {
            try
            {
                if (!serviceReq.FINISH_TIME.HasValue || serviceReq.FINISH_TIME.Value <= 0)
                {
                    message = "Phieu chua co thoi gian tra ket qua";
                    return null;
                }

                HIS_TREATMENT treatment = this.GetTreatment(serviceReq.TREATMENT_ID);
                if (treatment == null)
                {
                    message = "Khong tim thay ho so dieu tri cua phieu";
                    return null;
                }

                //Kiem lai vi trang thai co the doi giua luc quet va luc day
                if (!treatment.OUT_TIME.HasValue || treatment.OUT_TIME.Value <= 0)
                {
                    message = "Ho so dieu tri chua ket thuc";
                    return null;
                }

                string identifier = "";
                if (!string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CMND_NUMBER)) identifier = treatment.TDL_PATIENT_CMND_NUMBER.Trim();
                if (!string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CCCD_NUMBER)) identifier = treatment.TDL_PATIENT_CCCD_NUMBER.Trim();
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    message = "Benh nhan chua co so dinh danh (CCCD/CMND)";
                    return null;
                }

                EmrToolkitPayloadContextADO context = new EmrToolkitPayloadContextADO();
                context.ServiceReq = serviceReq;
                context.Treatment = treatment;
                context.PatientIdentifier = treatment.TDL_PATIENT_CCCD_NUMBER;
                context.MaCskcb = this.GetMaCskcb(treatment.BRANCH_ID, connection);

                V_HIS_SERVICE_REQ view = this.GetServiceReqView(serviceReq.ID);
                if (view != null)
                {
                    context.RequestUsername = view.REQUEST_USERNAME;
                    context.ExecuteUsername = view.EXECUTE_USERNAME;
                }

                context.TeinBySereServId = this.GetTeinBySereServId(serviceReq.ID);
                if (context.TeinBySereServId.Count == 0)
                {
                    message = "Phieu chua co chi so nao co ket qua";
                    return null;
                }

                return context;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                message = EmrToolkitApiClient.Truncate(ex.Message);
                return null;
            }
        }

        /// <summary>Ma CSKCB: cau hinh khai ro thi dung, khong thi lay theo token cua cong</summary>
        private string GetMaCskcb(long branchId, EmrToolkitConnectionADO connection)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(connection.MaCskcb)) return connection.MaCskcb;
                return new EmrToolkitApiClient().TokenMaCskcb(branchId, connection);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private HIS_TREATMENT GetTreatment(long treatmentId)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format("SELECT * FROM HIS_TREATMENT WHERE ID = :{0}",
                    SqlBind.AddP(sqlParams, treatmentId));

                List<HIS_TREATMENT> data = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(sql, sqlParams);
                return data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private V_HIS_SERVICE_REQ GetServiceReqView(long serviceReqId)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format("SELECT * FROM V_HIS_SERVICE_REQ WHERE ID = :{0}",
                    SqlBind.AddP(sqlParams, serviceReqId));

                List<V_HIS_SERVICE_REQ> data = DAOWorker.SqlDAO.GetSql<V_HIS_SERVICE_REQ>(sql, sqlParams);
                return data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>So dinh danh benh nhan: uu tien CCCD, thieu thi CMND</summary>
        private string GetPatientIdentifier(long patientId)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format("SELECT * FROM HIS_PATIENT WHERE ID = :{0}",
                    SqlBind.AddP(sqlParams, patientId));

                List<HIS_PATIENT> data = DAOWorker.SqlDAO.GetSql<HIS_PATIENT>(sql, sqlParams);
                HIS_PATIENT patient = data != null ? data.FirstOrDefault() : null;
                if (patient == null) return null;

                if (!string.IsNullOrWhiteSpace(patient.CCCD_NUMBER)) return patient.CCCD_NUMBER.Trim();
                if (!string.IsNullOrWhiteSpace(patient.CMND_NUMBER)) return patient.CMND_NUMBER.Trim();
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Cac dich vu cua phieu kem trang thai da day len cong</summary>
        private List<EmrToolkitSereServADO> GetSereServs(long serviceReqId)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format(@"SELECT ID, SERVICE_ID, IS_NO_EXECUTE, EMR_TOOLKIT_RECORD_ID, EMR_TOOLKIT_VALID_UNTIL
                       FROM HIS_SERE_SERV
                      WHERE SERVICE_REQ_ID = :{0}
                        AND (IS_DELETE IS NULL OR IS_DELETE <> 1)
                        AND (IS_NO_EXECUTE IS NULL OR IS_NO_EXECUTE <> 1)
                      ORDER BY ID", SqlBind.AddP(sqlParams, serviceReqId));

                List<EmrToolkitSereServADO> data = DAOWorker.SqlDAO.GetSql<EmrToolkitSereServADO>(sql, sqlParams);
                return data ?? new List<EmrToolkitSereServADO>();
            }
            catch (Exception ex)
            {
                this.WarnColumnMissing(ex);
                return new List<EmrToolkitSereServADO>();
            }
        }

        /// <summary>Chi so ket qua cua phieu, nhom theo dich vu. Doc kem COMMON_CODE neu CSDL da co cot</summary>
        private Dictionary<long, List<EmrToolkitSereServTeinADO>> GetTeinBySereServId(long serviceReqId)
        {
            Dictionary<long, List<EmrToolkitSereServTeinADO>> result = new Dictionary<long, List<EmrToolkitSereServTeinADO>>();
            try
            {
                string commonCodeColumn = EmrToolkitColumnUtil.HasTestIndexCommonCode()
                    ? "TI.COMMON_CODE AS COMMON_CODE"
                    : "CAST(NULL AS VARCHAR2(50)) AS COMMON_CODE";

                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format(@"SELECT V.SERE_SERV_ID, V.VALUE, V.TEST_INDEX_CODE, V.TEST_INDEX_NAME,
                              V.TEST_INDEX_UNIT_NAME, V.DESCRIPTION, {1}
                         FROM V_HIS_SERE_SERV_TEIN V
                         JOIN HIS_SERE_SERV SS ON SS.ID = V.SERE_SERV_ID
                         LEFT JOIN HIS_TEST_INDEX TI ON TI.ID = V.TEST_INDEX_ID
                        WHERE SS.SERVICE_REQ_ID = :{0}
                          AND (V.IS_ACTIVE IS NULL OR V.IS_ACTIVE = 1)
                          AND V.VALUE IS NOT NULL
                        ORDER BY V.SERE_SERV_ID, V.NUM_ORDER", SqlBind.AddP(sqlParams, serviceReqId), commonCodeColumn);

                List<EmrToolkitSereServTeinADO> data = DAOWorker.SqlDAO.GetSql<EmrToolkitSereServTeinADO>(sql, sqlParams);
                if (data == null) return result;

                foreach (EmrToolkitSereServTeinADO item in data)
                {
                    if (!result.ContainsKey(item.SERE_SERV_ID))
                    {
                        result[item.SERE_SERV_ID] = new List<EmrToolkitSereServTeinADO>();
                    }
                    result[item.SERE_SERV_ID].Add(item);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Ban ghi tren cong con hieu luc thi khong gui lai — tranh sinh ban ghi trung</summary>
        private bool IsStillValid(EmrToolkitSereServADO sereServ)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sereServ.EMR_TOOLKIT_RECORD_ID)) return false;
                if (!sereServ.EMR_TOOLKIT_VALID_UNTIL.HasValue) return false;

                return sereServ.EMR_TOOLKIT_VALID_UNTIL.Value > Inventec.Common.DateTime.Get.Now().Value;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return false;
            }
        }

        #endregion

        #region Ghi trang thai

        /// <summary>Ghi trang thai day cua phieu — 3 cot khong nam trong EFMODEL nen dung SQL truc tiep</summary>
        private void UpdateServiceReqResult(long serviceReqId, EmrToolkitResultOption resultOption, string message)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format(
                    "UPDATE HIS_SERVICE_REQ SET EMR_TOOLKIT_RESULT = :{0}, EMR_TOOLKIT_DESC = :{1}, EMR_TOOLKIT_TIME = :{2} WHERE ID = :{3}",
                    SqlBind.AddP(sqlParams, (short)resultOption),
                    SqlBind.AddP(sqlParams, EmrToolkitApiClient.Truncate(message)),
                    SqlBind.AddP(sqlParams, Inventec.Common.DateTime.Get.Now().Value),
                    SqlBind.AddP(sqlParams, serviceReqId));

                if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
                {
                    LogSystem.Error("EMRTOOLKIT: cap nhat EMR_TOOLKIT_RESULT cho HIS_SERVICE_REQ that bai. ServiceReqId: " + serviceReqId);
                }
            }
            catch (Exception ex)
            {
                this.WarnColumnMissing(ex);
            }
        }

        /// <summary>Ghi ma ban ghi cong tra ve cho tung dich vu</summary>
        private void UpdateSereServRecord(long sereServId, string recordId, long? validUntil)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format(
                    "UPDATE HIS_SERE_SERV SET EMR_TOOLKIT_RECORD_ID = :{0}, EMR_TOOLKIT_VALID_UNTIL = :{1}, EMR_TOOLKIT_TIME = :{2} WHERE ID = :{3}",
                    SqlBind.AddP(sqlParams, recordId),
                    SqlBind.AddP(sqlParams, validUntil),
                    SqlBind.AddP(sqlParams, Inventec.Common.DateTime.Get.Now().Value),
                    SqlBind.AddP(sqlParams, sereServId));

                if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
                {
                    LogSystem.Error("EMRTOOLKIT: cap nhat EMR_TOOLKIT_RECORD_ID cho HIS_SERE_SERV that bai. SereServId: " + sereServId);
                }
            }
            catch (Exception ex)
            {
                this.WarnColumnMissing(ex);
            }
        }

        /// <summary>ORA-00904 khi CSDL chua bo sung cot -> canh bao mot lan roi im</summary>
        private void WarnColumnMissing(Exception ex)
        {
            try
            {
                if (!isColumnMissingWarned)
                {
                    isColumnMissingWarned = true;
                    LogSystem.Warn("EMRTOOLKIT: khong doc/ghi duoc cot lien thong. Kiem tra CSDL da bo sung EMR_TOOLKIT_RESULT / EMR_TOOLKIT_DESC / EMR_TOOLKIT_TIME cho HIS_SERVICE_REQ va EMR_TOOLKIT_RECORD_ID / EMR_TOOLKIT_VALID_UNTIL / EMR_TOOLKIT_TIME cho HIS_SERE_SERV chua.", ex);
                }
                else
                {
                    LogSystem.Error(ex);
                }
            }
            catch (Exception exx)
            {
                LogSystem.Error(exx);
            }
        }

        /// <summary>Gom ly do that bai cua tung dich vu vao mot chuoi de ghi vao cot mo ta</summary>
        /// <summary>
        /// Ma dich vu de RO kem theo Submit — lay lai tu payload da dung de hai chieu luon khop.
        /// Payload cua loai khac (CDHA, PTTT) chua chac co truong nay nen tra null thay vi ep kieu.
        /// </summary>
        private static string GetPayloadServiceCode(object payload)
        {
            try
            {
                EmrToolkitTestPayloadADO testPayload = payload as EmrToolkitTestPayloadADO;
                return testPayload != null ? testPayload.MaDichVu : null;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return null;
            }
        }

        private static void AppendMessage(StringBuilder builder, long sereServId, string message)
        {
            try
            {
                if (builder.Length > 0) builder.Append("; ");
                builder.Append(sereServId).Append(": ").Append(message ?? "");
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        #endregion
    }
}
