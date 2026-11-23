using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMestMedicine
{
    class HisExpMestMedicineDecreaseBcsReqAmount : BusinessBase
    {
        Dictionary<long, decimal> dicDecrease;
        internal HisExpMestMedicineDecreaseBcsReqAmount()
            : base()
        {

        }

        internal HisExpMestMedicineDecreaseBcsReqAmount(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(Dictionary<long, decimal> dicData)
        {
            bool result = false;
            try
            {
                if (dicData != null && dicData.Count > 0)
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    foreach (KeyValuePair<long, decimal> dicDatum in dicData)
                    {
                        list.Add("UPDATE HIS_EXP_MEST_MEDICINE SET BCS_REQ_AMOUNT = NVL(BCS_REQ_AMOUNT,0) - :" + SqlBind.AddP(dictionary, dicDatum.Value) + " WHERE ID = :" + SqlBind.AddP(dictionary, dicDatum.Key));
                    }
                    if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        LogSystem.Warn("giam so luong BCS_REQ_AMOUNT that bai. Sql:" + string.Join("; ", list));
                        return false;
                    }
                    result = true;
                    dicDecrease = dicData;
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

        internal void RollbackData()
        {
            if (dicDecrease == null || dicDecrease.Count <= 0)
            {
                return;
            }
            List<string> list = new List<string>();
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            foreach (KeyValuePair<long, decimal> item in dicDecrease)
            {
                list.Add("UPDATE HIS_EXP_MEST_MEDICINE SET BCS_REQ_AMOUNT = NVL(BCS_REQ_AMOUNT,0) + :" + SqlBind.AddP(dictionary, item.Value) + " WHERE ID = :" + SqlBind.AddP(dictionary, item.Key));
            }
            if (!DAOWorker.SqlDAO.Execute(list, dictionary))
            {
                LogSystem.Warn("Rollback giam so luong BCS_REQ_AMOUNT that bai. Sql:" + string.Join("; ", list));
            }
            dicDecrease = null;
        }
    }
}
