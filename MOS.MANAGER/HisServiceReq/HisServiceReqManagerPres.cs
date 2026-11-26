using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisServiceReq.CheckPharmacology;
using MOS.MANAGER.HisServiceReq.Prescription.Blood;
using MOS.MANAGER.HisServiceReq.Prescription.Blood.Update;
using MOS.MANAGER.HisServiceReq.Prescription.InPatient.Create;
using MOS.MANAGER.HisServiceReq.Prescription.InPatient.Update;
using MOS.MANAGER.HisServiceReq.Prescription.OutPatient;
using MOS.MANAGER.HisServiceReq.Prescription.OutPatient.Create;
using MOS.MANAGER.HisServiceReq.Prescription.OutPatient.Update;
using MOS.MANAGER.HisServiceReq.Prescription.Subclinical.Create;
using MOS.MANAGER.HisServiceReq.Prescription.Subclinical.CreateByConfig;
using MOS.MANAGER.HisServiceReq.Prescription.Subclinical.Update;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq
{
    public partial class HisServiceReqManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<OutPatientPresResultSDO> OutPatientPresCreate(List<OutPatientPresSDO> listData)
        {
            ApiResultObject<OutPatientPresResultSDO> result = new ApiResultObject<OutPatientPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(listData);
                //QT16 - ho so da co hoa don thanh toan thi phai co xac nhan moi duoc ke them
                if (valid && listData != null && listData.Count > 0)
                {
                    MOS.MANAGER.HisTreatment.PayBeforeFinish.PayBeforeFinishUtil payBeforeFinishUtil = new MOS.MANAGER.HisTreatment.PayBeforeFinish.PayBeforeFinishUtil(param);
                    foreach (OutPatientPresSDO presData in listData)
                    {
                        if (presData == null)
                        {
                            continue;
                        }

                        if (!payBeforeFinishUtil.IsConfirmedAddAfterBill(presData.TreatmentId, presData.IsConfirmAddAfterBill))
                        {
                            valid = false;
                            break;
                        }
                    }
                }

                OutPatientPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqOutPatientPresCreateList(param).Run(listData, ref resultData);
                }
                if (resultData != null && listData != null)
                {
                    //Viec 61363: cap so phieu bang ke cho ho so BHYT khi bac si ke don ngoai tru lan dau.
                    //Mot lan goi co the ke don cho nhieu ho so: cap cho tung ho so khac nhau.
                    //Cap so that bai khong anh huong ket qua ke don
                    foreach (long treatmentId in listData.Where(o => o != null).Select(o => o.TreatmentId).Distinct())
                    {
                        new MOS.MANAGER.HisTreatment.ExamOrder.HisTreatmentExamOrderIssue(param).Run(treatmentId, true);
                    }
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<OutPatientPresResultSDO> OutPatientPresCreate(OutPatientPresSDO data)
        {
            return this.OutPatientPresCreate(new List<OutPatientPresSDO>() { data });
        }

        [Logger]
        public ApiResultObject<OutPatientPresResultSDO> OutPatientPresUpdate(OutPatientPresSDO data)
        {
            ApiResultObject<OutPatientPresResultSDO> result = new ApiResultObject<OutPatientPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                OutPatientPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqOutPatientPresUpdate(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<InPatientPresResultSDO> InPatientPresCreate(InPatientPresSDO data)
        {
            ApiResultObject<InPatientPresResultSDO> result = new ApiResultObject<InPatientPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                //QT16 - ho so da co hoa don thanh toan thi phai co xac nhan moi duoc ke them
                valid = valid && new MOS.MANAGER.HisTreatment.PayBeforeFinish.PayBeforeFinishUtil(param).IsConfirmedAddAfterBill(data.TreatmentId, data.IsConfirmAddAfterBill);
                InPatientPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqInPatientPresCreateList(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<SubclinicalPresResultSDO> ExpPresCreateByConfig(ExpendPresSDO data)
        {
            ApiResultObject<SubclinicalPresResultSDO> result = new ApiResultObject<SubclinicalPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                SubclinicalPresResultSDO resultData = null;
                if (valid)
                {
                    new ExpendPresCreateByConfig(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<InPatientPresResultSDO> InPatientPresUpdate(InPatientPresSDO data)
        {
            ApiResultObject<InPatientPresResultSDO> result = new ApiResultObject<InPatientPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                InPatientPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqInPatientPresUpdate(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<SubclinicalPresResultSDO> SubclinicalPresCreate(SubclinicalPresSDO data)
        {
            ApiResultObject<SubclinicalPresResultSDO> result = new ApiResultObject<SubclinicalPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                SubclinicalPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqSubclinicalPresCreate(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<SubclinicalPresResultSDO> SubclinicalPresUpdate(SubclinicalPresSDO data)
        {
            ApiResultObject<SubclinicalPresResultSDO> result = new ApiResultObject<SubclinicalPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                SubclinicalPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqSubclinicalPresUpdate(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<List<PatientBloodPresResultSDO>> BloodPresCreate(PatientBloodPresSDO data)
        {
            ApiResultObject <List<PatientBloodPresResultSDO>> result = new ApiResultObject<List<PatientBloodPresResultSDO>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<PatientBloodPresResultSDO> resultData = null;
                if (valid)
                {
                    new HisServiceReqBloodPresCreateList(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<PatientBloodPresResultSDO> BloodPresUpdate(PatientBloodPresSDO data)
        {
            ApiResultObject<PatientBloodPresResultSDO> result = new ApiResultObject<PatientBloodPresResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PatientBloodPresResultSDO resultData = null;
                if (valid)
                {
                    new HisServiceReqBloodPresUpdate(param).Update(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Kiem tra danh sach loai thuoc cung don (ke ca thuoc da ke don trong ho so dieu tri)
        /// co trung nhom tieu duoc ly hay khong
        /// true = hop le (khong trung), false = ton tai thuoc trung nhom tieu duoc ly
        /// </summary>
        [Logger]
        public ApiResultObject<bool> CheckPharmacology(HisServiceReqCheckPharmacologySDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool resultData = false;
                if (valid)
                {
                    resultData = new CheckPharmacologyProcessor(param).Run(data);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
