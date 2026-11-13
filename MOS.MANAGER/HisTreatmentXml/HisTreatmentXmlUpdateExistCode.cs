using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatmentXml
{
    partial class HisTreatmentXmlUpdate : BusinessBase
    {
		private List<HIS_TREATMENT_XML> beforeUpdateHisTreatmentXmls = new List<HIS_TREATMENT_XML>();
		
        internal HisTreatmentXmlUpdate()
            : base()
        {

        }

        internal HisTreatmentXmlUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TREATMENT_XML data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentXmlCheck checker = new HisTreatmentXmlCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TREATMENT_XML raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.TREATMENT_XML_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisTreatmentXmlDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentXml_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatmentXml that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisTreatmentXmls.Add(raw);
                    
                    result = true;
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

        internal bool UpdateList(List<HIS_TREATMENT_XML> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTreatmentXmlCheck checker = new HisTreatmentXmlCheck(param);
                List<HIS_TREATMENT_XML> listRaw = new List<HIS_TREATMENT_XML>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.TREATMENT_XML_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisTreatmentXmlDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentXml_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTreatmentXml that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisTreatmentXmls.AddRange(listRaw);
                    result = true;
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
		
		internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisTreatmentXmls))
            {
                if (!DAOWorker.HisTreatmentXmlDAO.UpdateList(this.beforeUpdateHisTreatmentXmls))
                {
                    LogSystem.Warn("Rollback du lieu HisTreatmentXml that bai, can kiem tra lai." + LogUtil.TraceData("HisTreatmentXmls", this.beforeUpdateHisTreatmentXmls));
                }
				this.beforeUpdateHisTreatmentXmls = null;
            }
        }
    }
}
