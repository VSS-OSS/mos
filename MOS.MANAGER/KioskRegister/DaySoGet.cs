using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.KioskRegister
{
    /// <summary>
    /// Lay danh sach day sinh so thu tu tiep don kha dung cho cay Ki-ot.
    /// Chi tra ve cac day dang hoat dong, con trong khung gio cap so
    /// va chua vuot gioi han hang cho.
    /// </summary>
    class DaySoGet : BusinessBase
    {
        internal DaySoGet()
            : base()
        {

        }

        internal DaySoGet(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<List<TDO.KIOSK_DAYSO>> Get(string MA_KHOA)
        {
            TDO.KioskResultTDO<List<TDO.KIOSK_DAYSO>> result = new TDO.KioskResultTDO<List<TDO.KIOSK_DAYSO>>();
            try
            {
                long? departmentId = null;
                if (!String.IsNullOrWhiteSpace(MA_KHOA))
                {
                    HIS_DEPARTMENT department = HisDepartmentCFG.DATA.FirstOrDefault(o => o.DEPARTMENT_CODE == MA_KHOA);
                    if (department == null)
                    {
                        result.code = "004";
                        result.message = "Mã khoa không tồn tại";
                        return result;
                    }
                    departmentId = department.ID;
                }

                List<HIS_REGISTER_GATE> gates = KioskRegisterUtil.GetAvailableGates(departmentId);
                DateTime now = DateTime.Now;

                result.code = "000";
                result.message = "success";
                result.data = new List<TDO.KIOSK_DAYSO>();

                if (!IsNotNullOrEmpty(gates))
                {
                    return result;
                }

                //So dang cho va so dang goi doc tren cac ban ghi cap so trong chu ky hien tai cua tung day
                Dictionary<long, DaySoCounter> counters = KioskRegisterUtil.GetCounters(gates.Select(o => o.ID).ToList(), now);

                foreach (HIS_REGISTER_GATE gate in gates.OrderBy(o => o.PRIORITY ?? 9999999999).ThenBy(t => t.REGISTER_GATE_NAME))
                {
                    DaySoCounter counter = counters != null && counters.ContainsKey(gate.ID) ? counters[gate.ID] : null;

                    TDO.KIOSK_DAYSO item = new TDO.KIOSK_DAYSO();
                    item.MA_DAY = gate.REGISTER_GATE_CODE;
                    item.TEN_DAY = gate.REGISTER_GATE_NAME;
                    item.DIA_CHI = gate.ADDRESS;
                    item.STT_HIEN_TAI = counter != null ? counter.CurrentIssuedNumber : 0;
                    item.STT_DANG_GOI = counter != null ? counter.CurrentCalledNumber : 0;
                    item.SO_DANG_CHO = counter != null ? counter.WaitingCount : 0;
                    result.data.Add(item);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
            return result;
        }
    }
}
