using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMestMedicine.IsUsed
{
    partial class HisExpMestMedicineUpdateIsUsed : BusinessBase
    {
        internal HisExpMestMedicineUpdateIsUsed()
            : base()
        {

        }

        internal HisExpMestMedicineUpdateIsUsed(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Used(HisExpMestMedicineIsUsedSDO data, ref HIS_EXP_MEST_MEDICINE resultData)
        {
            bool result = false;
            try
            {
                HIS_EXP_MEST_MEDICINE expMestMedicine = null;
                HisExpMestMedicineCheck expMestMedicineCheck = new HisExpMestMedicineCheck(param);
                HisExpMestMedicineUpdateIsUsedCheck checker = new HisExpMestMedicineUpdateIsUsedCheck(param);
                bool valid = true;

                valid = valid && expMestMedicineCheck.VerifyId(data.ExpMestMedicineId, ref expMestMedicine);
                valid = valid && checker.IsExported(expMestMedicine);
                valid = valid && checker.CheckPhaseID(data, expMestMedicine);
                if (valid)
                {
                    //expMestMedicine.IS_USED = Constant.IS_TRUE;
                    expMestMedicine = this.makeDataUsed(data, expMestMedicine);
                    if (DAOWorker.HisExpMestMedicineDAO.Update(expMestMedicine))
                    {
                        result = true;
                        resultData = expMestMedicine;
                    }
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

        private HIS_EXP_MEST_MEDICINE makeDataUsed(HisExpMestMedicineIsUsedSDO data, HIS_EXP_MEST_MEDICINE exp)
        {
            HIS_EXP_MEST_MEDICINE res = exp;
            if (!data.PhaseIsUsed.HasValue)
            {
                if (!String.IsNullOrWhiteSpace(exp.MORNING) && CommonUtil.ParseNumericExpression(exp.MORNING) > 0)
                {
                    res.MORNING_IS_USED = Constant.IS_TRUE;
                }
                if (!String.IsNullOrWhiteSpace(exp.NOON) && CommonUtil.ParseNumericExpression(exp.NOON) > 0)
                {
                    res.NOON_IS_USED = Constant.IS_TRUE;
                }
                if (!String.IsNullOrWhiteSpace(exp.AFTERNOON) && CommonUtil.ParseNumericExpression(exp.AFTERNOON) > 0)
                {
                    res.AFTERNOON_IS_USED = Constant.IS_TRUE;
                }
                if (!String.IsNullOrWhiteSpace(exp.EVENING) && CommonUtil.ParseNumericExpression(exp.EVENING) > 0)
                {
                    res.EVENING_IS_USED = Constant.IS_TRUE;
                }              
                res.IS_USED = Constant.IS_TRUE;
            }
            else
            {
                bool isUsed = true;
                if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_MORNING)
                {
                    res.MORNING_IS_USED = Constant.IS_TRUE;
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.NOON) && CommonUtil.ParseNumericExpression(exp.NOON) > 0 && (!exp.NOON_IS_USED.HasValue || exp.NOON_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.AFTERNOON) && CommonUtil.ParseNumericExpression(exp.AFTERNOON) > 0 && (!exp.AFTERNOON_IS_USED.HasValue || exp.AFTERNOON_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.EVENING) && CommonUtil.ParseNumericExpression(exp.EVENING) > 0 && (!exp.EVENING_IS_USED.HasValue || exp.EVENING_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                }
                else if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_NOON)
                {
                    res.NOON_IS_USED = Constant.IS_TRUE;
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.MORNING) && CommonUtil.ParseNumericExpression(exp.MORNING) > 0 && (!exp.MORNING_IS_USED.HasValue || exp.MORNING_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.AFTERNOON) && CommonUtil.ParseNumericExpression(exp.AFTERNOON) > 0 && (!exp.AFTERNOON_IS_USED.HasValue || exp.AFTERNOON_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.EVENING) && CommonUtil.ParseNumericExpression(exp.EVENING) > 0 && (!exp.EVENING_IS_USED.HasValue || exp.EVENING_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                }
                else if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_AFTERNOON)
                {
                    res.AFTERNOON_IS_USED = Constant.IS_TRUE;
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.MORNING) && CommonUtil.ParseNumericExpression(exp.MORNING) > 0 && (!exp.MORNING_IS_USED.HasValue || exp.MORNING_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.NOON) && CommonUtil.ParseNumericExpression(exp.NOON) > 0 && (!exp.NOON_IS_USED.HasValue || exp.NOON_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.EVENING) && CommonUtil.ParseNumericExpression(exp.EVENING) > 0 && (!exp.EVENING_IS_USED.HasValue || exp.EVENING_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                }
                else if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_EVENING)
                {
                    res.EVENING_IS_USED = Constant.IS_TRUE;
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.MORNING) && CommonUtil.ParseNumericExpression(exp.MORNING) > 0 && (!exp.MORNING_IS_USED.HasValue || exp.MORNING_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.NOON) && CommonUtil.ParseNumericExpression(exp.NOON) > 0 && (!exp.NOON_IS_USED.HasValue || exp.NOON_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                    if (isUsed && !String.IsNullOrWhiteSpace(exp.AFTERNOON) && CommonUtil.ParseNumericExpression(exp.AFTERNOON) > 0 && (!exp.AFTERNOON_IS_USED.HasValue || exp.AFTERNOON_IS_USED != 1))
                    {
                        isUsed = false;
                    }
                }
                if (isUsed) res.IS_USED = Constant.IS_TRUE;                
            }
            if (res.IS_USED.HasValue && res.IS_USED == Constant.IS_TRUE && data.UsedTime.HasValue)
            {
                res.USED_TIME = data.UsedTime;
            }
            else
            {
                res.USED_TIME = null; 
            }
            return res;

        }

        internal bool Unused(HisExpMestMedicineUnUsedSDO data, ref HIS_EXP_MEST_MEDICINE resultData)
        {
            bool result = false;
            try
            {
                HIS_EXP_MEST_MEDICINE expMestMedicine = null;
                HisExpMestMedicineCheck expMestMedicineCheck = new HisExpMestMedicineCheck(param);
                bool valid = true;

                valid = valid && expMestMedicineCheck.VerifyId(data.ExpMestMedicineId, ref expMestMedicine);

                if (valid)
                {
                    expMestMedicine = this.makeDataUnused(data, expMestMedicine);

                    if (DAOWorker.HisExpMestMedicineDAO.Update(expMestMedicine))
                    {
                        result = true;
                        resultData = expMestMedicine;
                    }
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

        private HIS_EXP_MEST_MEDICINE makeDataUnused(HisExpMestMedicineUnUsedSDO data, HIS_EXP_MEST_MEDICINE exp)
        {
            HIS_EXP_MEST_MEDICINE res = exp;
            res.IS_USED = null;
            if (!data.PhaseIsUnUsed.HasValue)
            {
                res.MORNING_IS_USED = null;
                res.NOON_IS_USED = null;
                res.AFTERNOON_IS_USED = null;
                res.EVENING_IS_USED = null;
                res.USED_TIME = null;
            }
            else
            {
                res.MORNING_IS_USED = data.PhaseIsUnUsed == HisExpMestMedicineCFG.PHASE_OPTION_MORNING ? null : res.MORNING_IS_USED;
                res.NOON_IS_USED = data.PhaseIsUnUsed == HisExpMestMedicineCFG.PHASE_OPTION_NOON ? null : res.NOON_IS_USED;
                res.AFTERNOON_IS_USED = data.PhaseIsUnUsed == HisExpMestMedicineCFG.PHASE_OPTION_AFTERNOON ? null : res.AFTERNOON_IS_USED;
                res.EVENING_IS_USED = data.PhaseIsUnUsed == HisExpMestMedicineCFG.PHASE_OPTION_EVENING ? null : res.EVENING_IS_USED;
                if (!res.MORNING_IS_USED.HasValue && !res.NOON_IS_USED.HasValue && !res.AFTERNOON_IS_USED.HasValue && !res.EVENING_IS_USED.HasValue)
                {
                    res.USED_TIME = null;
                }               
            }            
            return res;

        }
    }
}
