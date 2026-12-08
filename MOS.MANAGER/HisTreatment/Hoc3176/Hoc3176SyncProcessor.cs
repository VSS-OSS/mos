using AutoMapper;
using His.Bhyt.ExportXml;
using His.Bhyt.ExportXml.Base;
using Inventec.Common.Logging;
using MOS.DAO;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisIcd;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.Hoc3176
{
    /// <summary>
    /// Dong bo ban tin trang thai KCB (check-in) len Trung tam dieu hanh y te theo QD 3176.
    ///
    /// CHI MOT KHOA DE BAT: MOS.HOC_3176.IS_AUTO_SYNC_CHECKIN = 1 (kem khoa ket noi da dung chung
    /// voi lien thong Kham suc khoe). KHONG doi vien phai khai thu muc luu tep, KHONG doi vien phai
    /// bat cau hinh xuat XML check-in cua luong cong giam dinh -> huong dan cai dat cho vien chi con
    /// 2 dong cau hinh.
    ///
    /// Nguon ban tin, theo thu tu uu tien:
    ///   1. Ban tin ma luong cong giam dinh VUA dung trong cung lan tiep don (LastCheckInBytes) —
    ///      mien phi, da ky HSM, va dam bao 2 cong nhan DUNG MOT ban tin.
    ///   2. Vien khong bat luong cong giam dinh -> tu dung ban tin trong bo nho (khong ghi tep,
    ///      khong can thu muc). Ban tin dung CUNG thu vien CreateXmlMain nen dinh dang giong het.
    ///
    /// Trang thai ghi vao 3 cot HOC_CHECKIN_RESULT / _DESC / _TIME bang SQL truc tiep (giong luong
    /// 4750 va VLG): KHONG dua vao EFMODEL de tranh sua edmx cua bang HIS_TREATMENT.
    /// </summary>
    public class Hoc3176SyncProcessor : BusinessBase
    {
        /// <summary>Bat khi CSDL chua duoc bo sung 3 cot HOC_CHECKIN_* -> chi canh bao mot lan, tranh spam nhat ky</summary>
        private static bool isColumnMissingWarned = false;

        /// <summary>Da ghi nhat ky "cong tac dang tat" chua -> chi ghi MOT lan moi vong doi tien trinh</summary>
        private static bool isDisabledLogged = false;

        /// <summary>
        /// Goi ngay sau HisTreatmentAutoExportXmlProcessor.Run() o luong tiep don / bat dau kham.
        /// Chay trong thread nen cua tiep don -> loi da duoc co lap, KHONG nem ra ngoai.
        /// </summary>
        /// <param name="bytesFromXmlFlow">
        /// Ban tin luong cong giam dinh vua dung (LastCheckInBytes). Truyen null khi luong do khong
        /// chay -> processor tu dung ban tin rieng.
        /// </param>
        public void SyncCheckIn(HIS_TREATMENT treatment, HIS_BRANCH branch, HIS_PATIENT_TYPE_ALTER pta,
            HIS_SERVICE_REQ exam, byte[] bytesFromXmlFlow)
        {
            try
            {
                if (treatment == null) return;

                Hoc3176ConnectionADO connection = null;
                if (!this.IsEnable(treatment, ref connection))
                {
                    return;
                }

                if (!this.IsHeinTreatment(treatment))
                {
                    return;
                }

                byte[] xmlBytes = bytesFromXmlFlow;
                bool reuse = xmlBytes != null && xmlBytes.Length > 0;
                if (!reuse)
                {
                    //Luong cong giam dinh khong chay (vien khong bat, hoac ho so khong thuoc dien cua
                    //luong do) -> tu dung ban tin, KHONG ghi tep nen khong can khai thu muc luu
                    xmlBytes = this.BuildCheckInXml(treatment, branch, pta, exam);
                }

                LogSystem.Info(string.Format("HOC 3176: chuan bi gui check-in. Ma dieu tri: {0}; nguon ban tin: {1}; kich thuoc: {2} byte",
                    treatment.TREATMENT_CODE,
                    reuse ? "dung lai cua luong cong giam dinh" : "tu dung trong bo nho",
                    xmlBytes != null ? xmlBytes.Length : 0));

                if (xmlBytes == null || xmlBytes.Length == 0)
                {
                    //Khong dung duoc ban tin -> KHONG ghi trang thai loi (khong co gi de gui lai),
                    //chi ghi nhat ky de tra khi can. Ly do cu the da duoc BuildCheckInXml ghi.
                    LogSystem.Info("HOC 3176: khong co ban tin check-in de gui, bo qua. Ma dieu tri: " + treatment.TREATMENT_CODE);
                    return;
                }

                this.Send(treatment, connection, xmlBytes);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gui lai cho tien trinh quet: uu tien tai lai tep tren FSS (dung ban tin goc da gui cong
        /// giam dinh); vien khong luu tep thi dung lai ban tin.
        /// </summary>
        public void SyncCheckInForRetry(HIS_TREATMENT treatment)
        {
            try
            {
                if (treatment == null) return;

                Hoc3176ConnectionADO connection = null;
                if (!this.IsEnable(treatment, ref connection))
                {
                    return;
                }

                if (!this.IsHeinTreatment(treatment))
                {
                    return;
                }

                byte[] xmlBytes = null;

                if (!string.IsNullOrWhiteSpace(treatment.XML_CHECKIN_URL))
                {
                    try
                    {
                        using (MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(treatment.XML_CHECKIN_URL))
                        {
                            if (stream != null)
                            {
                                stream.Seek(0, SeekOrigin.Begin);
                                xmlBytes = stream.ToArray();
                            }
                        }
                    }
                    catch (Exception exFss)
                    {
                        LogSystem.Warn("HOC 3176: tai tep XML check-in tu FSS that bai, se dung lai ban tin. Ma dieu tri: " + treatment.TREATMENT_CODE, exFss);
                    }
                }

                if (xmlBytes == null || xmlBytes.Length == 0)
                {
                    //Khong co tep (vien khong bat luu tep) -> dung lai ban tin de gui.
                    //LUU Y: noi dung co the khac lan dau neu du lieu ho so da doi trong thoi gian cho.
                    HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
                    HIS_PATIENT_TYPE_ALTER pta = new HisPatientTypeAlterGet().GetLastByTreatmentId(treatment.ID);
                    HIS_SERVICE_REQ exam = this.GetExamServiceReq(treatment.ID);
                    xmlBytes = this.BuildCheckInXml(treatment, branch, pta, exam);
                }

                if (xmlBytes == null || xmlBytes.Length == 0)
                {
                    //vCong 62522: loi dung ban tin tren HIS (ly do cu the da ghi nhat ky), khong phai loi cong
                    this.UpdateResult(treatment.ID, Hoc3176ResultOption.FAIL, IntegrationErrorMessage.ToShort(
                        IntegrationErrorMessage.SoftwareError(Hoc3176ApiClient.PARTNER, "Không dựng được bản tin check-in để gửi lại (xem nhật ký máy chủ HIS)", null), Hoc3176ApiClient.DESC_MAX_BYTES));
                    return;
                }

                this.Send(treatment, connection, xmlBytes);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Dung ban tin trang thai KCB trong bo nho bang CHINH thu vien cua luong cong giam dinh
        /// (CreateXmlMain.RunQd130CheckInPlus) -> dinh dang giong het, khong tu anh xa lai 26 chi tieu.
        /// KHONG ghi tep, KHONG can khoa thu muc.
        /// </summary>
        private byte[] BuildCheckInXml(HIS_TREATMENT treatment, HIS_BRANCH branch, HIS_PATIENT_TYPE_ALTER pta, HIS_SERVICE_REQ exam)
        {
            try
            {
                if (branch == null)
                {
                    LogSystem.Warn("HOC 3176: khong xac dinh duoc chi nhanh cua ho so, bo qua. Ma dieu tri: " + treatment.TREATMENT_CODE);
                    return null;
                }

                if (exam == null)
                {
                    //Diem goi o luong TIEP DON khong co san y lenh trong tay -> tu truy van.
                    //Luong tiep don dung rollback bu tru (khong phai giao dich CSDL) nen y lenh vua tao
                    //DA ghi xuong, thread nen doc duoc.
                    exam = this.GetExamServiceReq(treatment.ID);
                }

                if (exam == null)
                {
                    //Ban tin bam theo y lenh (MA_DICH_VU / MA_THUOC / MA_VAT_TU / NGAY_YL) nen ho so
                    //chua co y lenh nao thi khong co gi de bao
                    LogSystem.Info("HOC 3176: ho so chua co y lenh, chua dung ban tin check-in. Ma dieu tri: " + treatment.TREATMENT_CODE);
                    return null;
                }

                InputADO ado = new InputADO();
                ado.Treatment = new HisTreatmentGet().GetView3ById(treatment.ID);
                ado.Branch = branch;
                ado.ExamServiceReq = exam;
                ado.TotalIcdData = new HisIcdGet().Get(new HisIcdFilterQuery());
                ado.ListSereServ = new HisSereServGet().GetView2ByTreatmentId(treatment.ID);
                ado.ListHeinMediOrg = HisMediOrgCFG.GetDataContainingCode(pta != null ? pta.HEIN_MEDI_ORG_CODE : null);

                Mapper.CreateMap<HIS_PATIENT_TYPE_ALTER, V_HIS_PATIENT_TYPE_ALTER>();
                ado.PatientTypeAlter = Mapper.Map<V_HIS_PATIENT_TYPE_ALTER>(pta);

                string messageError = "";
                string fileName = "";
                CreateXmlMain xmlCreator = new CreateXmlMain(ado);

                using (MemoryStream stream = xmlCreator.RunQd130CheckInPlus(ref messageError, ref fileName))
                {
                    if (stream == null)
                    {
                        LogSystem.Warn(string.Format("HOC 3176: dung ban tin check-in that bai. Ma dieu tri: {0}. Ly do: {1}",
                            treatment.TREATMENT_CODE, string.IsNullOrWhiteSpace(messageError) ? "(khong co mo ta)" : messageError));
                        return null;
                    }
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Chi ho so co THE BHYT moi dung duoc ban tin trang thai KCB: bo 26 chi tieu bam vao du lieu the
        /// (ma the, ma noi dang ky ban dau, gia tri the, ma doi tuong KCB) va thu vien dung ban tin CHAN
        /// ngay khi thieu ma co so KCB ban dau (CreateXmlMain.CheckCheckIn).
        ///
        /// Chan tu day thay vi de thu vien nem ngoai le: moi ca thu phi se sinh 2 dong ERROR trong nhat ky,
        /// tiep don dong thi rat ban. Day KHONG phai loi -> chi ghi Info, KHONG danh dau trang thai that bai
        /// (khong co gi de gui lai).
        ///
        /// Dung ma co so KCB ban dau lam dau hieu "co the BHYT" nen KHONG can them khoa cau hinh loc doi tuong.
        /// </summary>
        private bool IsHeinTreatment(HIS_TREATMENT treatment)
        {
            if (string.IsNullOrWhiteSpace(treatment.TDL_HEIN_MEDI_ORG_CODE))
            {
                LogSystem.Info("HOC 3176: ho so khong co the BHYT (thieu ma co so KCB ban dau), khong thuoc dien gui check-in. Ma dieu tri: " + treatment.TREATMENT_CODE);
                return false;
            }
            return true;
        }

        /// <summary>Lay mot y lenh cua ho so de dung ban tin (giong cach luong xuat XML check-in bang tay lam)</summary>
        private HIS_SERVICE_REQ GetExamServiceReq(long treatmentId)
        {
            try
            {
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.TREATMENT_IDs = new List<long>() { treatmentId };
                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);
                if (serviceReqs == null || serviceReqs.Count == 0) return null;

                //Uu tien y lenh KHAM (dung cach luong xuat XML check-in cua cong giam dinh lam),
                //khong co thi lay y lenh dau tien
                HIS_SERVICE_REQ exam = serviceReqs
                    .FirstOrDefault(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH);
                return exam != null ? exam : serviceReqs.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private void Send(HIS_TREATMENT treatment, Hoc3176ConnectionADO connection, byte[] xmlBytes)
        {
            try
            {
                Hoc3176SyncResultADO result = new Hoc3176ApiClient()
                    .SendCheckIn(treatment.BRANCH_ID, connection, xmlBytes, treatment.TREATMENT_CODE);

                if (result == null)
                {
                    this.UpdateResult(treatment.ID, Hoc3176ResultOption.FAIL, IntegrationErrorMessage.ToShort(
                        IntegrationErrorMessage.NoResponse(Hoc3176ApiClient.PARTNER, "gửi bản tin check-in"), Hoc3176ApiClient.DESC_MAX_BYTES));
                    return;
                }

                if (result.Success)
                {
                    //Luu MA GIAO DICH thay vi de trong: day la moc duy nhat de doi soat voi doi tac
                    //khi cong bao "khong nhan duoc ho so nay".
                    string description = !string.IsNullOrWhiteSpace(result.TransactionCode)
                        ? result.TransactionCode
                        : result.Message;
                    LogSystem.Info(string.Format("HOC 3176: check-in THANH CONG. Ma dieu tri: {0}; ma giao dich: {1}",
                        treatment.TREATMENT_CODE, result.TransactionCode));
                    this.UpdateResult(treatment.ID, Hoc3176ResultOption.SUCCESS, description);
                }
                else
                {
                    LogSystem.Warn(string.Format("HOC 3176: check-in THAT BAI. Ma dieu tri: {0}; ly do: {1}",
                        treatment.TREATMENT_CODE, result.Message));
                    this.UpdateResult(treatment.ID, Hoc3176ResultOption.FAIL, result.Message);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.UpdateResult(treatment.ID, Hoc3176ResultOption.FAIL, IntegrationErrorMessage.ToShort(
                    IntegrationErrorMessage.FromException(ex, Hoc3176ApiClient.PARTNER, null, Hoc3176ApiClient.HEADLINE_SEND), Hoc3176ApiClient.DESC_MAX_BYTES));
            }
        }

        /// <summary>
        /// Hai dieu kien, ca hai deu la cau hinh: cong tac bat/tat + khoa ket noi cua chi nhanh.
        /// Vien khong bat -> khong co gi thay doi so voi hien tai.
        /// </summary>
        private bool IsEnable(HIS_TREATMENT treatment, ref Hoc3176ConnectionADO connection)
        {
            if (!HisHoc3176CFG.IS_AUTO_SYNC_CHECKIN)
            {
                //Ghi DUNG MOT LAN moi vong doi tien trinh: du de phan biet "cong tac tat" voi
                //"chua goi den day" khi do loi, ma khong lam ngap nhat ky.
                if (!isDisabledLogged)
                {
                    isDisabledLogged = true;
                    LogSystem.Info("HOC 3176: cong tac MOS.HOC_3176.IS_AUTO_SYNC_CHECKIN dang TAT (hoac chua co ban ghi cau hinh) -> bo qua dong bo check-in. Dong nay chi ghi mot lan cho moi lan khoi dong tien trinh.");
                }
                return false;
            }

            connection = Hoc3176ConnectionADO.Parse(HisHoc3176CFG.ConnectionInfo(treatment.BRANCH_ID));
            if (connection == null)
            {
                LogSystem.Info("HOC 3176: da bat MOS.HOC_3176.IS_AUTO_SYNC_CHECKIN nhung chi nhanh chua co khoa MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO hop le, bo qua");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Ghi trang thai bang SQL truc tiep (giong luong 4750/VLG): 3 cot HOC_CHECKIN_* khong nam
        /// trong EFMODEL nen luong nghiep vu hien co khong doi chut nao.
        /// Neu CSDL chua duoc bo sung 3 cot -> ghi that bai nhung KHONG lam vo luong tiep don.
        /// </summary>
        private void UpdateResult(long treatmentId, Hoc3176ResultOption resultOption, string message)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = string.Format("UPDATE HIS_TREATMENT SET HOC_CHECKIN_RESULT = :{0}, HOC_CHECKIN_DESC = :{1}, HOC_CHECKIN_TIME = :{2} WHERE ID = :{3}",
                    SqlBind.AddP(sqlParams, (short)resultOption),
                    //vCong 62522: mo ta loi tieng Viet co dau -> cat theo byte cua cot HOC_CHECKIN_DESC (VARCHAR2(2000)), 900 ky tu co the vuot 2000 byte
                    SqlBind.AddP(sqlParams, IntegrationErrorMessage.TruncateUtf8(Hoc3176ApiClient.Truncate(message), Hoc3176ApiClient.DESC_MAX_BYTES)),
                    SqlBind.AddP(sqlParams, Inventec.Common.DateTime.Get.Now().Value),
                    SqlBind.AddP(sqlParams, treatmentId));

                if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
                {
                    LogSystem.Error("HOC 3176: cap nhat HOC_CHECKIN_RESULT cho HIS_TREATMENT that bai. TreatmentId: " + treatmentId);
                }
            }
            catch (Exception ex)
            {
                //ORA-00904 khi CSDL chua bo sung 3 cot HOC_CHECKIN_* -> canh bao mot lan roi im
                if (!isColumnMissingWarned)
                {
                    isColumnMissingWarned = true;
                    LogSystem.Warn("HOC 3176: khong ghi duoc trang thai. Kiem tra CSDL da bo sung 3 cot HOC_CHECKIN_RESULT / HOC_CHECKIN_DESC / HOC_CHECKIN_TIME cho bang HIS_TREATMENT chua.", ex);
                }
                else
                {
                    LogSystem.Error(ex);
                }
            }
        }
    }
}
