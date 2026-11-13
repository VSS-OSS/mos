using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXml
{
    partial class HisTreatmentXmlCreate : BusinessBase
    {
		private List<HIS_TREATMENT_XML> recentHisTreatmentXmls = new List<HIS_TREATMENT_XML>();
		
        internal HisTreatmentXmlCreate()
            : base()
        {

        }

        internal HisTreatmentXmlCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TREATMENT_XML data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentXmlCheck checker = new HisTreatmentXmlCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.TREATMENT_XML_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisTreatmentXmlDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentXml_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTreatmentXml that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisTreatmentXmls.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisTreatmentXmls))
            {
                if (!DAOWorker.HisTreatmentXmlDAO.TruncateList(this.recentHisTreatmentXmls))
                {
                    LogSystem.Warn("Rollback du lieu HisTreatmentXml that bai, can kiem tra lai." + LogUtil.TraceData("recentHisTreatmentXmls", this.recentHisTreatmentXmls));
                }
				this.recentHisTreatmentXmls = null;
            }
        }
    }
}
