using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMestRoom;
using MOS.MANAGER.HisPatientType;
using MOS.MANAGER.HisPatientTypeAllow;
using SDA.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Config
{
    class HisMaterialTypeCFG
    {
        private static List<HIS_MATERIAL_TYPE> data;
        public static List<HIS_MATERIAL_TYPE> DATA
        {
            get
            {
                if (data == null)
                {
                    data = new HisMaterialTypeGet().Get(new HisMaterialTypeFilterQuery());
                }
                return data;
            }
        }

        private static List<V_HIS_MATERIAL_TYPE> dataView;
        public static List<V_HIS_MATERIAL_TYPE> DATAVIEW
        {
            get
            {
                if (dataView == null)
                {
                    dataView = new HisMaterialTypeGet().GetView(new HisMaterialTypeViewFilterQuery());
                }
                return dataView;
            }
        }
        public static bool IsStent(long materialTypeId)
        {
            bool result = false;
            if (HisMaterialTypeCFG.DATA != null && HisMaterialTypeCFG.DATA.Count > 0)
            {
                result = HisMaterialTypeCFG.DATA.Exists(o => o.ID == materialTypeId && o.IS_STENT == MOS.UTILITY.Constant.IS_TRUE);
            }
            return result;
        }

        public static bool IsIdentityManagement(long materialTypeId)
        {
            bool result = false;
            if (HisMaterialTypeCFG.DATA != null && HisMaterialTypeCFG.DATA.Count > 0)
            {
                result = HisMaterialTypeCFG.DATA.Exists(o => o.ID == materialTypeId && o.IS_IDENTITY_MANAGEMENT == MOS.UTILITY.Constant.IS_TRUE);
            }
            return result;
        }

        public static bool IsStentByServiceId(long serviceId)
        {
            bool result = false;
            if (HisMaterialTypeCFG.DATA != null && HisMaterialTypeCFG.DATA.Count > 0)
            {
                result = HisMaterialTypeCFG.DATA.Exists(o => o.SERVICE_ID == serviceId && o.IS_STENT == MOS.UTILITY.Constant.IS_TRUE);
            }
            return result;
        }

        public static void Reload()
        {
            var tmp = new HisMaterialTypeGet().Get(new HisMaterialTypeFilterQuery());
            data = tmp;

            var tmpView = new HisMaterialTypeGet().GetView(new HisMaterialTypeViewFilterQuery());
            dataView = tmpView;
        }
    }
}
