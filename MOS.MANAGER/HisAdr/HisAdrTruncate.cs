using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisAdrMedicineType;
using MOS.MANAGER.HisRestRetrType;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAdr
{
    partial class HisAdrTruncate : BusinessBase
    {
        internal HisAdrTruncate()
            : base()
        {

        }

        internal HisAdrTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HisAdrCheck hisAdrCheck = new HisAdrCheck(base.param);
                HisAdrMedicineTypeCheck hisAdrMedicineTypeCheck = new HisAdrMedicineTypeCheck(base.param);
                HIS_ADR data = null;
                List<HIS_ADR_MEDICINE_TYPE> medicineTypes = null;
                if (flag && hisAdrCheck.VerifyId(id, ref data) && hisAdrCheck.IsUnLock(data) && hisAdrCheck.AllowUpdateOrDeleteLoginname(data, ref medicineTypes) && hisAdrMedicineTypeCheck.IsUnLock(medicineTypes))
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    list.Add("DELETE HIS_ADR_MEDICINE_TYPE WHERE ADR_ID = :" + SqlBind.AddP(dictionary, id));
                    list.Add("DELETE HIS_ADR WHERE ID = :" + SqlBind.AddP(dictionary, id));
                    if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        throw new Exception("Xoa HIS_ADR that bai");
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool TruncateList(List<HIS_ADR> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAdrCheck checker = new HisAdrCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && IsNotNull(data) && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
					valid = valid && checker.CheckConstraint(data.ID);
                }
                if (valid)
                {
                    result = DAOWorker.HisAdrDAO.TruncateList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
