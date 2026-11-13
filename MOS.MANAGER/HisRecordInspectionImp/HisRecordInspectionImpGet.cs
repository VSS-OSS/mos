using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRecordInspectionImp
{
    partial class HisRecordInspectionImpGet : BusinessBase
    {
        internal HisRecordInspectionImpGet()
            : base()
        {

        }

        internal HisRecordInspectionImpGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_RECORD_INSPECTION_IMP> Get(HisRecordInspectionImpFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRecordInspectionImpDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Lay danh sach ho so dieu tri da duoc tiep nhan giam dinh (theo khoang thoi diem nhap khau neu co).
        /// Dung CommonParam rieng de khong bi anh huong boi phan trang cua yeu cau goc.
        /// </summary>
        internal List<long> GetTreatmentIds(long? importTimeFrom, long? importTimeTo)
        {
            try
            {
                HisRecordInspectionImpFilterQuery filter = new HisRecordInspectionImpFilterQuery();
                filter.IMPORT_TIME_FROM = importTimeFrom;
                filter.IMPORT_TIME_TO = importTimeTo;

                List<HIS_RECORD_INSPECTION_IMP> datas = DAOWorker.HisRecordInspectionImpDAO.Get(filter.Query(), new CommonParam());
                if (datas == null)
                {
                    return new List<long>();
                }
                return datas.Where(o => o.TREATMENT_ID.HasValue).Select(o => o.TREATMENT_ID.Value).Distinct().ToList();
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
