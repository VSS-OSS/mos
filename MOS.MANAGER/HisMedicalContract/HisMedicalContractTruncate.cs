using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMediContractMaty;
using MOS.MANAGER.HisMediContractMety;
using MOS.MANAGER.HisRestRetrType;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMedicalContract
{
    partial class HisMedicalContractTruncate : BusinessBase
    {
        internal HisMedicalContractTruncate()
            : base()
        {

        }

        internal HisMedicalContractTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HisMedicalContractCheck hisMedicalContractCheck = new HisMedicalContractCheck(base.param);
                HIS_MEDICAL_CONTRACT data = null;
                flag = flag && hisMedicalContractCheck.VerifyId(id, ref data) && hisMedicalContractCheck.IsUnLock(data) && hisMedicalContractCheck.CheckConstraint(id);
                if (flag)
                {
                    List<HIS_MEDI_CONTRACT_MATY> byMedicalContractId = new HisMediContractMatyGet().GetByMedicalContractId(id);
                    List<HIS_MEDI_CONTRACT_METY> byMedicalContractId2 = new HisMediContractMetyGet().GetByMedicalContractId(id);
                    if (flag && new HisMediContractMatyCheck(base.param).IsUnLock(byMedicalContractId) && new HisMediContractMetyCheck(base.param).IsUnLock(byMedicalContractId2))
                    {
                        List<string> list = new List<string>();
                        Dictionary<string, object> dictionary = new Dictionary<string, object>();
                        if (data.BID_ID.HasValue)
                        {
                            if (IsNotNullOrEmpty(byMedicalContractId))
                            {
                                foreach (HIS_MEDI_CONTRACT_MATY item in byMedicalContractId)
                                {
                                    if (item.BID_MATERIAL_TYPE_ID.HasValue)
                                    {
                                        list.Add("UPDATE HIS_BID_MATERIAL_TYPE SET TDL_CONTRACT_AMOUNT = NVL(TDL_CONTRACT_AMOUNT, 0) - :" + SqlBind.AddP(dictionary, item.AMOUNT) + " WHERE ID = :" + SqlBind.AddP(dictionary, item.BID_MATERIAL_TYPE_ID.Value));
                                    }
                                }
                            }
                            if (IsNotNullOrEmpty(byMedicalContractId2))
                            {
                                foreach (HIS_MEDI_CONTRACT_METY item2 in byMedicalContractId2)
                                {
                                    if (item2.BID_MEDICINE_TYPE_ID.HasValue)
                                    {
                                        list.Add("UPDATE HIS_BID_MEDICINE_TYPE SET TDL_CONTRACT_AMOUNT = NVL(TDL_CONTRACT_AMOUNT, 0) - :" + SqlBind.AddP(dictionary, item2.AMOUNT) + " WHERE ID = :" + SqlBind.AddP(dictionary, item2.BID_MEDICINE_TYPE_ID.Value));
                                    }
                                }
                            }
                        }
                        list.Add("DELETE HIS_MEDI_CONTRACT_MATY WHERE MEDICAL_CONTRACT_ID = :" + SqlBind.AddP(dictionary, data.ID));
                        list.Add("DELETE HIS_MEDI_CONTRACT_METY WHERE MEDICAL_CONTRACT_ID = :" + SqlBind.AddP(dictionary, data.ID));
                        list.Add("DELETE HIS_MEDICAL_CONTRACT WHERE ID = :" + SqlBind.AddP(dictionary, data.ID));
                        if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                        {
                            throw new Exception("Xoa hop dong duoc that bai. Sqls: " + list.ToString());
                        }
                        result = true;
                    }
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

        internal bool TruncateList(List<HIS_MEDICAL_CONTRACT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMedicalContractCheck checker = new HisMedicalContractCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && IsNotNull(data) && IsGreaterThanZero(data.ID);
                    valid = valid && checker.IsUnLock(data.ID);
                    valid = valid && checker.CheckConstraint(data.ID);
                }
                if (valid)
                {
                    result = DAOWorker.HisMedicalContractDAO.TruncateList(listData);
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
