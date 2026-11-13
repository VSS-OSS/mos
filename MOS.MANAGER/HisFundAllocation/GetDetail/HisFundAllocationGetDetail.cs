using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Du lieu man phan bo cua ho so: phien ban hien hanh va cac dong chi phi kem gia tri phan bo (api/HisFundAllocation/GetDetail)
    /// </summary>
    class HisFundAllocationGetDetail : BusinessBase
    {
        internal HisFundAllocationGetDetail()
            : base()
        {
        }

        internal HisFundAllocationGetDetail(CommonParam param)
            : base(param)
        {
        }

        internal HisFundAllocationDetailSDO Run(long treatmentId)
        {
            HisFundAllocationDetailSDO result = null;
            try
            {
                HIS_TREATMENT treatment = null;
                if (!new HisTreatmentCheck(param).VerifyId(treatmentId, ref treatment))
                {
                    return null;
                }

                List<V_HIS_SERE_SERV_5> sereServs = HisFundAllocationUtil.GetSereServs(treatmentId);
                Dictionary<long, V_HIS_SERE_SERV_5> dicSereServ = sereServs.GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
                List<V_HIS_SERE_SERV_5> costLines = sereServs.Where(HisFundAllocationUtil.IsCostLine).ToList();

                V_HIS_FUND_ALLOCATION current = HisFundAllocationUtil.GetCurrent(treatmentId);
                List<HIS_FUND_ALLOCATION_DT> details = current != null ? HisFundAllocationUtil.GetDetails(current.ID) : new List<HIS_FUND_ALLOCATION_DT>();
                Dictionary<long, HIS_FUND_ALLOCATION_DT> dicDetail = details.GroupBy(o => o.SERE_SERV_ID).ToDictionary(g => g.Key, g => g.First());

                List<HisFundAllocationLineSDO> lines = new List<HisFundAllocationLineSDO>();
                foreach (V_HIS_SERE_SERV_5 s in costLines.OrderBy(o => o.TDL_INTRUCTION_TIME).ThenBy(o => o.ID))
                {
                    HisFundAllocationLineSDO line = this.MakeLine(s, dicSereServ);
                    line.CurrentAmount = s.AMOUNT;
                    line.CurrentTotalPrice = s.VIR_TOTAL_PATIENT_PRICE ?? 0;

                    HIS_FUND_ALLOCATION_DT dt = null;
                    if (!dicDetail.TryGetValue(s.ID, out dt))
                    {
                        this.SetAllPatient(line);
                        line.ChangeType = current == null ? HisFundAllocationUtil.CHANGE_TYPE__KHONG_DOI : HisFundAllocationUtil.CHANGE_TYPE__DONG_MOI;
                    }
                    else if (dt.AMOUNT == line.CurrentAmount && dt.TOTAL_PRICE == line.CurrentTotalPrice)
                    {
                        this.SetSaved(line, dt);
                        line.ChangeType = HisFundAllocationUtil.CHANGE_TYPE__KHONG_DOI;
                    }
                    else
                    {
                        this.SetAllPatient(line);
                        line.OldFundAmount = dt.FUND_AMOUNT;
                        line.OldFundTotalPrice = dt.FUND_TOTAL_PRICE;
                        line.ChangeType = HisFundAllocationUtil.CHANGE_TYPE__DONG_THAY_DOI;
                    }
                    lines.Add(line);
                }

                HashSet<long> costIds = new HashSet<long>(costLines.Select(o => o.ID));
                foreach (HIS_FUND_ALLOCATION_DT dt in details.Where(o => !costIds.Contains(o.SERE_SERV_ID)))
                {
                    V_HIS_SERE_SERV_5 s = null;
                    dicSereServ.TryGetValue(dt.SERE_SERV_ID, out s);
                    HisFundAllocationLineSDO line = s != null ? this.MakeLine(s, dicSereServ) : new HisFundAllocationLineSDO { SERE_SERV_ID = dt.SERE_SERV_ID };
                    line.CurrentAmount = dt.AMOUNT;
                    line.CurrentTotalPrice = dt.TOTAL_PRICE;
                    this.SetSaved(line, dt);
                    line.ChangeType = HisFundAllocationUtil.CHANGE_TYPE__DONG_KHONG_CON;
                    lines.Add(line);
                }

                result = new HisFundAllocationDetailSDO();
                result.Allocation = current;
                result.Lines = lines;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private HisFundAllocationLineSDO MakeLine(V_HIS_SERE_SERV_5 s, Dictionary<long, V_HIS_SERE_SERV_5> dicSereServ)
        {
            HisFundAllocationLineSDO line = new HisFundAllocationLineSDO();
            line.SERE_SERV_ID = s.ID;
            line.TDL_SERVICE_CODE = s.TDL_SERVICE_CODE;
            line.TDL_SERVICE_NAME = s.TDL_SERVICE_NAME;
            line.SERVICE_TYPE_NAME = s.SERVICE_TYPE_NAME;
            line.SERVICE_UNIT_NAME = s.SERVICE_UNIT_NAME;
            line.REQUEST_ROOM_NAME = s.REQUEST_ROOM_NAME;
            line.TDL_INTRUCTION_TIME = s.TDL_INTRUCTION_TIME;
            line.PARENT_ID = s.PARENT_ID;
            line.IS_OUT_PARENT_FEE = s.IS_OUT_PARENT_FEE;
            line.PACKAGE_ID = s.PACKAGE_ID;
            line.IsInPackage = HisFundAllocationUtil.IsInPackage(s, dicSereServ);
            return line;
        }

        private void SetAllPatient(HisFundAllocationLineSDO line)
        {
            line.FUND_AMOUNT = 0;
            line.FUND_PRICE = 0;
            line.FUND_TOTAL_PRICE = 0;
            line.PATIENT_AMOUNT = line.CurrentAmount;
            line.PATIENT_TOTAL_PRICE = line.CurrentTotalPrice;
            line.PATIENT_PRICE = HisFundAllocationUtil.Divide(line.CurrentTotalPrice, line.CurrentAmount);
        }

        private void SetSaved(HisFundAllocationLineSDO line, HIS_FUND_ALLOCATION_DT dt)
        {
            line.FUND_AMOUNT = dt.FUND_AMOUNT;
            line.FUND_PRICE = dt.FUND_PRICE ?? 0;
            line.FUND_TOTAL_PRICE = dt.FUND_TOTAL_PRICE;
            line.PATIENT_AMOUNT = dt.PATIENT_AMOUNT;
            line.PATIENT_PRICE = dt.PATIENT_PRICE ?? 0;
            line.PATIENT_TOTAL_PRICE = dt.PATIENT_TOTAL_PRICE;
        }
    }
}
