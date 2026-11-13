using MOS.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace MOS.EFMODEL.Decorator
{
    public partial class DenyUpdateDecorator
    {
        private static void LoadHisSeseBillRepay()
        {
            List<string> pies = new List<string>();
            pies.Add("CREATOR");
            pies.Add("APP_CREATOR");
            pies.Add("CREATE_TIME");
            pies.Add("SERE_SERV_BILL_ID");//ko cho sua
            pies.Add("REPAY_ID");//ko cho sua
            pies.Add("AMOUNT");//ko cho sua
            pies.Add("TDL_BILL_ID");//ko cho sua
            pies.Add("TDL_SERE_SERV_ID");//ko cho sua
            pies.Add("TDL_TREATMENT_ID");//ko cho sua
            pies.Add("TDL_SERVICE_REQ_ID");//ko cho sua
            pies.Add("TDL_SERVICE_TYPE_ID");//ko cho sua
            properties[typeof(HIS_SESE_BILL_REPAY)] = pies;
        }
    }
}
