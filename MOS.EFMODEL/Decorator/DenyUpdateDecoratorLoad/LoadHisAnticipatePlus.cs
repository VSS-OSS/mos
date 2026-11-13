using MOS.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace MOS.EFMODEL.Decorator
{
    public partial class DenyUpdateDecorator
    {
        private static void LoadHisAnticipate()
        {
            List<string> pies = new List<string>();
            pies.Add("CREATOR");
            pies.Add("APP_CREATOR");
            pies.Add("CREATE_TIME");
            pies.Add("ANTICIPATE_CODE");
            //cac cot quy trinh cung ung chi ghi qua api cung ung (SupplySave/SupplySubmit/...)
            pies.Add("SUPPLY_STT");
            pies.Add("SUPPLY_PERIOD");
            pies.Add("IS_NEED_PHARMACY_CONFIRM");
            pies.Add("SUBMIT_TIME");
            pies.Add("SUBMIT_LOGINNAME");
            pies.Add("SUBMIT_USERNAME");
            pies.Add("PHARMACY_CONFIRM_TIME");
            pies.Add("PHARMACY_CONFIRM_LOGINNAME");
            pies.Add("PHARMACY_CONFIRM_USERNAME");
            pies.Add("SUPPLY_APPROVE_TIME");
            pies.Add("SUPPLY_APPROVE_LOGINNAME");
            pies.Add("SUPPLY_APPROVE_USERNAME");
            pies.Add("RETURN_TIME");
            pies.Add("RETURN_LOGINNAME");
            pies.Add("RETURN_USERNAME");
            pies.Add("RETURN_REASON");
            properties[typeof(HIS_ANTICIPATE)] = pies;
        }
    }
}
