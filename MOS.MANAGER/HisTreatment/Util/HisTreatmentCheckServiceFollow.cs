using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.Base;
using Inventec.Core;
using MOS.SDO;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.HisSereServ;

namespace MOS.MANAGER.HisTreatment.Util
{
    public class HisTreatmentCheckServiceFollow : BusinessBase
    {
        internal HisTreatmentCheckServiceFollow() : base()
        {}

        internal HisTreatmentCheckServiceFollow(CommonParam param) : base(param)
        {}

        internal bool Run(long TreatmentId)
        {
            bool result = false;
            try
            {
                List<V_HIS_SERVICE_FOLLOW> checkService = DAOWorker.SqlDAO.GetSql<V_HIS_SERVICE_FOLLOW>("Select * from V_HIS_SERVICE_FOLLOW where CHECK_FOLLOW_WHEN_OUT = 1");
                if (checkService == null || checkService.Count == 0) 
                {
                    return true;
                }

                var filter = new MOS.MANAGER.HisSereServ.HisSereServFilterQuery
                {
                    TREATMENT_ID = TreatmentId
                };
                var resultObj = new HisSereServManager().Get(filter);
                var allServicesTreatment = resultObj.Data;
                if (allServicesTreatment == null)
                {
                    return true;
                }
                List<long> allService = new List<long>
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__PT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN, 
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA
                };

                List<V_HIS_SERVICE_FOLLOW> listServiceFollow = new List<V_HIS_SERVICE_FOLLOW>();
                foreach (var service in allServicesTreatment)
                {
                    if (service.PARENT_ID == null && allService.Contains(service.TDL_SERVICE_TYPE_ID))
                    {
                        var browseService = checkService.Where(o => o.SERVICE_ID == service.SERVICE_ID).ToList();
                        if (browseService == null || browseService.Count == 0) continue;
                        foreach (var browse in browseService)
                        {
                            var matchedServices = allServicesTreatment.Where(s => s.PARENT_ID == service.ID && s.SERVICE_ID == browse.FOLLOW_ID).ToList();
                            if (matchedServices == null || matchedServices.Count == 0)
                            {
                                listServiceFollow.Add(browse);
                            }
                            else
                            {
                                decimal actualAmount = matchedServices.Sum(s => s.AMOUNT);
                                if (actualAmount < browse.AMOUNT)
                                {
                                    listServiceFollow.Add(browse);
                                }
                            }
                        }
                    }
                }
                if (listServiceFollow.Count > 0)
                {
                    var groupByService = listServiceFollow.GroupBy(x => x.SERVICE_ID);
                    List<string> warnings = new List<string>();
                    foreach (var group in groupByService)
                    {
                        string serviceName = group.First().SERVICE_NAME;
                        List<string> followItems = new List<string>();
                        foreach (var item in group)
                        {
                            followItems.Add(string.Format("[{0}] {1}", item.AMOUNT, item.FOLLOW_NAME));
                        }                        
                        MessageUtil.SetMessage(this.param, LibraryMessage.Message.Enum.HisServiceFollow_ThongBaoDichVuDikem, serviceName, string.Join(", ", followItems));
                    }
                    return false;
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
