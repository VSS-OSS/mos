using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisHeinApproval;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Update.PayslipInfo;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Lock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Common.NotTaken
{
    class HisExpMestNotTaken : BusinessBase
    {
        
        private HIS_EXP_MEST beforeUpdate = null;

        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;
        private HisHeinApprovalTruncate hisHeinApprovalTruncate;
        private HisTreatmentLock hisTreatmentLock;
        private HisTreatmentUnlock hisTreatmentUnlock;
        private HisSereServUpdatePayslipInfo hisSereServUpdatePayslipInfo;
        private HisTreatmentLockHein hisTreatmentLockHein;

        internal HisExpMestNotTaken()
            : base()
        {
            this.Init();
        }

        internal HisExpMestNotTaken(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.medicineProcessor = new MedicineProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.hisHeinApprovalTruncate = new HisHeinApprovalTruncate(param);
            this.hisTreatmentLock = new HisTreatmentLock(param);
            this.hisTreatmentUnlock = new HisTreatmentUnlock(param);
            this.hisSereServUpdatePayslipInfo = new HisSereServUpdatePayslipInfo(param);
            this.hisTreatmentLockHein = new HisTreatmentLockHein(param);
        }

        internal bool Run(HisExpMestNotTakenSDO data, ref HIS_EXP_MEST resultData)
        {
            bool result = true;
            try
            {
                bool valid = true;
                HIS_EXP_MEST raw = null;
                List<HIS_EXP_MEST_MEDICINE> medicines = null;
                List<HIS_EXP_MEST_MATERIAL> materials = null;
                HIS_TREATMENT treatment = null;
                HisExpMestCheck commonChecker = new HisExpMestCheck(param);
                HisExpMestNotTakenCheck checker = new HisExpMestNotTakenCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && commonChecker.VerifyId(data.ExpMestId, ref raw);
                valid = valid && commonChecker.IsUnlock(raw);
                valid = valid && checker.IsExpMestSale(raw);
                valid = valid && checker.IsNotFinished(raw);
                valid = valid && checker.IsNotExpoted(raw, ref medicines, ref materials);
                valid = valid && commonChecker.IsUnNotTaken(raw);
                valid = valid && checker.IsExpMestXuatBanAndPKham(raw, medicines, ref treatment);
                if (valid)
                {
                    List<string> sqls = new List<string>();
                    //Dictionary dung chung cho ca list sqls (DAO bind theo vi tri: thu tu cau = thu tu khoa)
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                    this.ProcessExpMest(raw, treatment,data);

                    if (!medicineProcessor.Run(raw, medicines, ref sqls, ref sqlParams))
                    {
                        throw new Exception("medicineProcessor. Ket thuc nghiep vu");
                    }

                    if (!materialProcessor.Run(raw, materials, ref sqls, ref sqlParams))
                    {
                        throw new Exception("materialProcessor. Ket thuc nghiep vu");
                    }

                    //Xu ly sql de duoi cung de tranh rollback du lieu
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    result = true;
                    resultData = raw;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void ProcessExpMest(HIS_EXP_MEST raw, HIS_TREATMENT treatment, HisExpMestNotTakenSDO sdo)
        {
            if (raw != null)
            {
                //Loai la xuat ban
                if (raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN)
                {
                    Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
                    HIS_EXP_MEST before = Mapper.Map<HIS_EXP_MEST>(raw);
                    raw.IS_NOT_TAKEN = Constant.IS_TRUE;
                    if (!DAOWorker.HisExpMestDAO.Update(raw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin hisExpMest that bai." + LogUtil.TraceData("raw", raw));
                    }
                    this.beforeUpdate = before;

                    new EventLogGenerator(EventLog.Enum.HisExpMest_DanhDauPhieuXuatBanBenhNhanKhongLay)
                                .TreatmentCode(raw.TDL_TREATMENT_CODE)
                                .ExpMestCode(raw.EXP_MEST_CODE).Run();
                }
                else if (raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK && raw.TDL_TREATMENT_ID.HasValue) //loai la thuoc/vat tu
                {
                    HIS_TREATMENT hisTreatmentb2 = null;
                    HIS_TREATMENT treatUnLock = null;
                    HIS_TREATMENT treatmentbefore = null;

                    //b1
                    if (treatment != null && treatment.IS_LOCK_HEIN == Constant.IS_TRUE)
                    {
                        if (!this.hisTreatmentLockHein.UnlockHein(raw.TDL_TREATMENT_ID.Value, ref hisTreatmentb2))
                        {
                            throw new Exception("Mo khoa BHYT cho Ho so that bai." + LogUtil.TraceData("hisTreatment", hisTreatmentb2));
                        }
                    }

                    //HIS_TREATMENT treatHeinAppro = null;
                    //if (hisTreatmentb2 != null)
                    //{
                    //    treatHeinAppro = hisTreatmentb2;
                    //}
                    //else
                    //{
                    //    treatHeinAppro = treatment;
                    //}
                    //b2
                    if (treatment != null)
                    {
                        List<HIS_HEIN_APPROVAL> heinApprovals = new HisHeinApprovalGet().GetByTreatmentId(treatment.ID);
                        if (IsNotNullOrEmpty(heinApprovals))
                        {
                            //xóa toàn bộ các bản ghi duyệt BHYT
                            foreach (var approval in heinApprovals)
                            {
                                if (!hisHeinApprovalTruncate.Truncate(approval.ID))
                                {
                                    throw new Exception("Xoa HIS_HEIN_APPROVAL that bai.");
                                }
                            }
                            new EventLogGenerator(EventLog.Enum.HisTreatment_HuyThongTinDuyetBHYT)
                            .TreatmentCode(treatment.TREATMENT_CODE).Run();
                        }
                        if (treatment.IS_ACTIVE == Constant.IS_FALSE)
                        {
                            Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                            treatmentbefore = Mapper.Map<HIS_TREATMENT>(treatment);//X

                            //Xử lý tự động thực hiện mở khóa viện phí hồ sơ điều trị 

                            HisTreatmentLockSDO unLockSdo = new HisTreatmentLockSDO();
                            unLockSdo.TreatmentId = treatment.ID;
                            unLockSdo.FeeLockTime = treatment.FEE_LOCK_TIME ?? 0;
                            unLockSdo.RequestRoomId = sdo.RequestRoomId;
                            if (!this.hisTreatmentUnlock.Run(unLockSdo, ref treatUnLock))
                            {
                                throw new Exception("Mo khoa vien phi Ho so dieu tri that bai." + LogUtil.TraceData("treatUnLock", treatUnLock));
                            }
                        }
                    }

                    //b4
                    //danh dau la don khong lay và tra kha dung
                    Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
                    HIS_EXP_MEST expbefore = Mapper.Map<HIS_EXP_MEST>(raw);
                    raw.IS_NOT_TAKEN = Constant.IS_TRUE;
                    if (!DAOWorker.HisExpMestDAO.Update(raw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin hisExpMest that bai." + LogUtil.TraceData("raw", raw));
                    }
                    this.beforeUpdate = expbefore;

                    HIS_TREATMENT treatb4 = null;
                    if (treatUnLock != null)
                    {
                        treatb4 = treatUnLock;
                    }
                    if (treatmentbefore == null)
                    {
                        Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                        treatmentbefore = Mapper.Map<HIS_TREATMENT>(treatment);
                        treatb4 = treatment;
                    }
                    if (treatb4 != null)
                    {
                        //cập nhật thông tin bảng kê để đánh dấu đơn là “không thực hiện”
                        List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(raw.SERVICE_REQ_ID ?? 0);
                        sereServs.ForEach(o => o.IS_NO_EXECUTE = Constant.IS_TRUE);

                        HisSereServPayslipSDO ssSdo = new HisSereServPayslipSDO();
                        ssSdo.SereServs = sereServs;
                        ssSdo.TreatmentId = treatb4.ID;
                        ssSdo.Field = UpdateField.IS_NO_EXECUTE;
                        List<HIS_SERE_SERV> resultData = null;

                        if (!this.hisSereServUpdatePayslipInfo.Run(ssSdo, treatb4, true, ref resultData, false))
                        {
                            throw new Exception("cập nhật thông tin bảng kê để đánh dấu đơn là “không thực hiện” that bai.");
                        }

                        //nếu X được đánh dấu hồ sơ cũ đã khóa viện phí thì tự động thực hiện khóa viện phí lại hồ sơ.
                        if (treatmentbefore != null && treatmentbefore.IS_ACTIVE == Constant.IS_FALSE)
                        {
                            long? cashierRoomId = null;
                            V_HIS_CASHIER_ROOM cashierRoom = HisCashierRoomCFG.DATA.Where(o => o.ROOM_ID == treatmentbefore.FEE_LOCK_ROOM_ID).FirstOrDefault();
                            if (cashierRoom != null)
                            {
                                cashierRoomId = cashierRoom.ID;
                            }
                            else
                            {
                                V_HIS_ROOM endRoom = HisRoomCFG.DATA.Where(o => o.ID == treatment.END_ROOM_ID).FirstOrDefault();
                                V_HIS_CASHIER_ROOM hisCashierRoom = endRoom != null ? HisCashierRoomCFG.DATA.Where(o => o.BRANCH_ID == endRoom.BRANCH_ID && o.IS_ACTIVE == Constant.IS_TRUE).FirstOrDefault() : null;
                                cashierRoomId = hisCashierRoom != null ? hisCashierRoom.ID : cashierRoomId;
                            }
                            HIS_TREATMENT treatLock = null;
                            HisTreatmentLockSDO lockSdo = new HisTreatmentLockSDO();
                            lockSdo.TreatmentId = treatb4.ID;
                            lockSdo.FeeLockTime = treatmentbefore.FEE_LOCK_TIME ?? 0;
                            lockSdo.RequestRoomId = sdo.RequestRoomId;

                            if (!this.hisTreatmentLock.Run(lockSdo, treatb4, cashierRoomId, ref treatLock, treatmentbefore.FEE_LOCK_ROOM_ID))
                            {
                                throw new Exception("Khoa vien phi Ho so dieu tri that bai." + LogUtil.TraceData("treatLock", treatLock));
                            }
                        }

                        new EventLogGenerator(EventLog.Enum.HisExpMest_DanhDauDonBenhNhanKhongLay)
                            .TreatmentCode(raw.TDL_TREATMENT_CODE)
                            .ExpMestCode(raw.EXP_MEST_CODE).Run();
                    }
                }
            }
        }

        private void Rollback()
        {
            try
            {
                if (this.beforeUpdate != null)
                {
                    if (!DAOWorker.HisExpMestDAO.Update(this.beforeUpdate))
                    {
                        LogSystem.Warn("Rollback exp_mest that bai");
                    }
                }
                this.hisSereServUpdatePayslipInfo.Rollback();
                this.hisTreatmentLockHein.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
