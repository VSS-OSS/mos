using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatientPackageDt;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPatientPackage.UpdateSdo
{
    class HisPatientPackageUpdateSdo : BusinessBase
    {
        private HisPatientPackageUpdate hisPatientPackageUpdate;
        private HisPatientPackageDtCreate hisPatientPackageDtCreate;
        private HisPatientPackageDtUpdate hisPatientPackageDtUpdate;
        private HisPatientPackageDtTruncate hisPatientPackageDtTruncate;

        private HIS_PATIENT_PACKAGE recentPatientPackage;

        internal HisPatientPackageUpdateSdo()
            : base()
        {
            this.Init();
        }

        internal HisPatientPackageUpdateSdo(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisPatientPackageUpdate = new HisPatientPackageUpdate(param);
            this.hisPatientPackageDtCreate = new HisPatientPackageDtCreate(param);
            this.hisPatientPackageDtUpdate = new HisPatientPackageDtUpdate(param);
            this.hisPatientPackageDtTruncate = new HisPatientPackageDtTruncate(param);
        }

        internal bool Run(PatientPackageUpdateSDO data, ref PatientPackageResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.PatientPackage);
                valid = valid && IsGreaterThanZero(data.PatientPackage.ID);

                List<HIS_PATIENT_PACKAGE_DT> rawUpdates = new List<HIS_PATIENT_PACKAGE_DT>();
                List<HIS_PATIENT_PACKAGE_DT> rawDeletes = new List<HIS_PATIENT_PACKAGE_DT>();

                valid = valid && this.LoadAndValidateDts(data, ref rawUpdates, ref rawDeletes);

                if (valid)
                {
                    this.ProcessPatientPackage(data);
                    this.ProcessDeleteDts(data);
                    this.ProcessUpdateDts(data);
                    this.ProcessCreateDts(data);

                    this.PassResult(ref resultData);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private bool LoadAndValidateDts(PatientPackageUpdateSDO data, ref List<HIS_PATIENT_PACKAGE_DT> rawUpdates, ref List<HIS_PATIENT_PACKAGE_DT> rawDeletes)
        {
            bool valid = true;
            HisPatientPackageDtCheck dtChecker = new HisPatientPackageDtCheck(param);

            if (IsNotNullOrEmpty(data.PatientPackageDtUpdates))
            {
                List<long> ids = data.PatientPackageDtUpdates.Select(o => o.ID).ToList();
                valid = valid && dtChecker.VerifyIds(ids, rawUpdates);
                if (valid && !this.CheckSamePackage(rawUpdates, data.PatientPackage.ID))
                {
                    valid = false;
                }
                if (valid && !this.CheckUpdateAmount(data.PatientPackageDtUpdates, rawUpdates))
                {
                    valid = false;
                }
            }

            if (valid && IsNotNullOrEmpty(data.PatientPackageDtDeletes))
            {
                List<long> ids = data.PatientPackageDtDeletes.Select(o => o.ID).ToList();
                valid = valid && dtChecker.VerifyIds(ids, rawDeletes);
                if (valid && !this.CheckSamePackage(rawDeletes, data.PatientPackage.ID))
                {
                    valid = false;
                }
                if (valid && !this.CheckDeleteNotPaid(rawDeletes))
                {
                    valid = false;
                }
            }

            return valid;
        }

        private bool CheckSamePackage(List<HIS_PATIENT_PACKAGE_DT> rawDts, long patientPackageId)
        {
            if (rawDts == null || rawDts.Count == 0) return true;
            foreach (var raw in rawDts)
            {
                if (raw.PATIENT_PACKAGE_ID != patientPackageId)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatientPackageDt_ChiTietKhongThuocGoiDaChon);
                    Logging("Chi tiet khong thuoc goi da chon." + LogUtil.TraceData("rawDt", raw) + LogUtil.TraceData("patientPackageId", patientPackageId), LogType.Error);
                    return false;
                }
            }
            return true;
        }

        private bool CheckDeleteNotPaid(List<HIS_PATIENT_PACKAGE_DT> rawDeletes)
        {
            foreach (var raw in rawDeletes)
            {
                if (raw.AMOUNT_PREPAID > 0 || raw.AMOUNT_PREPAID_USED > 0 || raw.AMOUNT_USED > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatientPackageDt_KhongChoXoaDoDaCoThanhToan);
                    Logging("Chi tiet da co thanh toan/su dung khong duoc xoa." + LogUtil.TraceData("rawDt", raw), LogType.Error);
                    return false;
                }
            }
            return true;
        }

        private bool CheckUpdateAmount(List<HIS_PATIENT_PACKAGE_DT> updates, List<HIS_PATIENT_PACKAGE_DT> raws)
        {
            foreach (var update in updates)
            {
                HIS_PATIENT_PACKAGE_DT raw = raws.FirstOrDefault(o => o.ID == update.ID);
                if (raw == null) continue;
                if (update.AMOUNT < raw.AMOUNT_PREPAID || update.AMOUNT < raw.AMOUNT_USED)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatientPackageDt_SoLuongSuaItHonSoLuongDaThanhToanHoacDaSuDung);
                    Logging("So luong sua khong hop le." + LogUtil.TraceData("update", update) + LogUtil.TraceData("raw", raw), LogType.Error);
                    return false;
                }
            }
            return true;
        }

        private void ProcessPatientPackage(PatientPackageUpdateSDO data)
        {
            if (!this.hisPatientPackageUpdate.Update(data.PatientPackage))
            {
                throw new Exception("hisPatientPackageUpdate. Cap nhat goi benh nhan that bai." + LogUtil.TraceData("PatientPackage", data.PatientPackage));
            }
            this.recentPatientPackage = data.PatientPackage;
        }

        private void ProcessDeleteDts(PatientPackageUpdateSDO data)
        {
            if (IsNotNullOrEmpty(data.PatientPackageDtDeletes))
            {
                if (!this.hisPatientPackageDtTruncate.TruncateList(data.PatientPackageDtDeletes))
                {
                    throw new Exception("hisPatientPackageDtTruncate. Xoa chi tiet goi benh nhan that bai." + LogUtil.TraceData("PatientPackageDtDeletes", data.PatientPackageDtDeletes));
                }
            }
        }

        private void ProcessUpdateDts(PatientPackageUpdateSDO data)
        {
            if (IsNotNullOrEmpty(data.PatientPackageDtUpdates))
            {
                if (!this.hisPatientPackageDtUpdate.UpdateList(data.PatientPackageDtUpdates))
                {
                    throw new Exception("hisPatientPackageDtUpdate. Cap nhat chi tiet goi benh nhan that bai." + LogUtil.TraceData("PatientPackageDtUpdates", data.PatientPackageDtUpdates));
                }
            }
        }

        private void ProcessCreateDts(PatientPackageUpdateSDO data)
        {
            if (IsNotNullOrEmpty(data.PatientPackageDtCreates))
            {
                foreach (var dt in data.PatientPackageDtCreates)
                {
                    dt.PATIENT_PACKAGE_ID = this.recentPatientPackage.ID;
                }
                if (!this.hisPatientPackageDtCreate.CreateList(data.PatientPackageDtCreates))
                {
                    throw new Exception("hisPatientPackageDtCreate. Tao chi tiet goi benh nhan that bai." + LogUtil.TraceData("PatientPackageDtCreates", data.PatientPackageDtCreates));
                }
            }
        }

        private void PassResult(ref PatientPackageResultSDO resultData)
        {
            resultData = new PatientPackageResultSDO();
            resultData.PatientPackage = this.recentPatientPackage;

            HisPatientPackageDtFilterQuery filter = new HisPatientPackageDtFilterQuery();
            filter.PATIENT_PACKAGE_ID = this.recentPatientPackage.ID;
            resultData.PatientPackageDts = new HisPatientPackageDtGet().Get(filter);
        }

        private void Rollback()
        {
            try
            {
                this.hisPatientPackageDtCreate.RollbackData();
                this.hisPatientPackageDtUpdate.RollbackData();
                this.hisPatientPackageUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
