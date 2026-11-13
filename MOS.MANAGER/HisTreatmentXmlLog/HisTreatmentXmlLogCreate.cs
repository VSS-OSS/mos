using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXmlLog
{
    partial class HisTreatmentXmlLogCreate : BusinessBase
    {
        private List<HIS_TREATMENT_XML_LOG> recentHisTreatmentXmlLogs = new List<HIS_TREATMENT_XML_LOG>();

        internal HisTreatmentXmlLogCreate()
            : base()
        {

        }

        internal HisTreatmentXmlLogCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_TREATMENT_XML_LOG data)
        {
            bool result = false;
            try
            {
                if (data == null)
                {
                    return false;
                }
                if (!DAOWorker.HisTreatmentXmlLogDAO.Create(data))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentXmlLog_ThemMoiThatBai);
                    throw new Exception("Them moi thong tin HisTreatmentXmlLog that bai." + LogUtil.TraceData("data", data));
                }
                this.recentHisTreatmentXmlLogs.Add(data);
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool CreateList(List<HIS_TREATMENT_XML_LOG> listData)
        {
            bool result = false;
            try
            {
                if (!IsNotNullOrEmpty(listData))
                {
                    return false;
                }
                if (!DAOWorker.HisTreatmentXmlLogDAO.CreateList(listData))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTreatmentXmlLog_ThemMoiThatBai);
                    throw new Exception("Them moi thong tin HisTreatmentXmlLog that bai." + LogUtil.TraceData("listData", listData));
                }
                this.recentHisTreatmentXmlLogs.AddRange(listData);
                result = true;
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
