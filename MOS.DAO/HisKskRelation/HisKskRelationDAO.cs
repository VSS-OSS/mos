using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Repository;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskRelation
{
    public partial class HisKskRelationDAO : EntityBase
    {
        private HisKskRelationCreate CreateWorker
        {
            get { return (HisKskRelationCreate)Worker.Get<HisKskRelationCreate>(); }
        }
        private HisKskRelationUpdate UpdateWorker
        {
            get { return (HisKskRelationUpdate)Worker.Get<HisKskRelationUpdate>(); }
        }
        private HisKskRelationTruncate TruncateWorker
        {
            get { return (HisKskRelationTruncate)Worker.Get<HisKskRelationTruncate>(); }
        }
        private HisKskRelationGet GetWorker
        {
            get { return (HisKskRelationGet)Worker.Get<HisKskRelationGet>(); }
        }

        public bool Create(HIS_KSK_RELATION data)
        {
            try { return CreateWorker.Create(data); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool CreateList(List<HIS_KSK_RELATION> listData)
        {
            try { return CreateWorker.CreateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool Update(HIS_KSK_RELATION data)
        {
            try { return UpdateWorker.Update(data); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool UpdateList(List<HIS_KSK_RELATION> listData)
        {
            try { return UpdateWorker.UpdateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public bool TruncateList(List<HIS_KSK_RELATION> listData)
        {
            try { return TruncateWorker.TruncateList(listData); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Error(ex); return false; }
        }

        public List<HIS_KSK_RELATION> Get(HisKskRelationSO search, CommonParam param)
        {
            List<HIS_KSK_RELATION> result = new List<HIS_KSK_RELATION>();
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
    }
}
