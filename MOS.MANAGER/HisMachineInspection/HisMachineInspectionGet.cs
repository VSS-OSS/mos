using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMachineInspection
{
    partial class HisMachineInspectionGet : BusinessBase
    {
        internal HisMachineInspectionGet()
            : base()
        {

        }

        internal HisMachineInspectionGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_MACHINE_INSPECTION> Get(HisMachineInspectionFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMachineInspectionDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MACHINE_INSPECTION GetById(long id)
        {
            try
            {
                return GetById(id, new HisMachineInspectionFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MACHINE_INSPECTION GetById(long id, HisMachineInspectionFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMachineInspectionDAO.GetById(id, filter.Query());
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
