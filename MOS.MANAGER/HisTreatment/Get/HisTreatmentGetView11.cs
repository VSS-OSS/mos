using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.Filter;
using MOS.SDO;
using AutoMapper;
using MOS.MANAGER.Config;

namespace MOS.MANAGER.HisTreatment
{
    partial class HisTreatmentGet : GetBase
    {
        internal List<V_HIS_TREATMENT_11> GetView11(HisTreatmentView11FilterQuery filter)
        {
            try
            {
                AppendRecordInspectionImpCondition(filter);
                return DAOWorker.HisTreatmentDAO.GetView11(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Bo sung dieu kien loc theo danh sach tiep nhan giam dinh (HIS_RECORD_INSPECTION_IMP).
        /// Man giam dinh hien co khong truyen tham so nao trong nhom nay nen khong phat sinh truy van, hanh vi giu nguyen.
        /// </summary>
        private void AppendRecordInspectionImpCondition(HisTreatmentView11FilterQuery filter)
        {
            if (!filter.HAS_RECORD_INSPECTION_IMP.HasValue && !filter.IMPORT_TIME_FROM.HasValue && !filter.IMPORT_TIME_TO.HasValue)
            {
                return;
            }

            List<long> treatmentIds = new HisRecordInspectionImp.HisRecordInspectionImpGet(param).GetTreatmentIds(filter.IMPORT_TIME_FROM, filter.IMPORT_TIME_TO);
            if (treatmentIds == null)
            {
                //Khong doc duoc danh sach tiep nhan: bao loi thay vi tra ve ket qua rong gay hieu nham
                throw new Exception("Lay danh sach ho so da tiep nhan giam dinh that bai.");
            }
            //Chi truyen khoang thoi diem nhap khau (khong truyen HAS_RECORD_INSPECTION_IMP) duoc hieu la "co tiep nhan trong khoang do"
            filter.SetRecordInspectionImpCondition(treatmentIds, !filter.HAS_RECORD_INSPECTION_IMP.HasValue || filter.HAS_RECORD_INSPECTION_IMP.Value);
        }

        internal V_HIS_TREATMENT_11 GetView11ById(long id)
        {
            try
            {
                return GetView11ById(id, new HisTreatmentView11FilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TREATMENT_11 GetView11ById(long id, HisTreatmentView11FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentDAO.GetView11ById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
