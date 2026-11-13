using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisRecordInspectionImp
{
    public partial class HisRecordInspectionImpDAO : EntityBase
    {
        private HisRecordInspectionImpCreate CreateWorker
        {
            get { return (HisRecordInspectionImpCreate)Worker.Get<HisRecordInspectionImpCreate>(); }
        }
        private HisRecordInspectionImpTruncate TruncateWorker
        {
            get { return (HisRecordInspectionImpTruncate)Worker.Get<HisRecordInspectionImpTruncate>(); }
        }
        private HisRecordInspectionImpGet GetWorker
        {
            get { return (HisRecordInspectionImpGet)Worker.Get<HisRecordInspectionImpGet>(); }
        }

        public bool Create(HIS_RECORD_INSPECTION_IMP data)
        {
            try { return CreateWorker.Create(data); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool CreateList(List<HIS_RECORD_INSPECTION_IMP> listData)
        {
            try { return CreateWorker.CreateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool TruncateList(List<HIS_RECORD_INSPECTION_IMP> listData)
        {
            try { return TruncateWorker.TruncateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public List<HIS_RECORD_INSPECTION_IMP> Get(HisRecordInspectionImpSO search, CommonParam param)
        {
            List<HIS_RECORD_INSPECTION_IMP> result = new List<HIS_RECORD_INSPECTION_IMP>();
            try
            {
                result = GetWorker.Get(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public HIS_RECORD_INSPECTION_IMP GetById(long id, HisRecordInspectionImpSO search)
        {
            try { return GetWorker.GetById(id, search); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return null; }
        }
    }
}
