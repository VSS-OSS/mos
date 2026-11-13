using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryHein.Bhyt.HeinFacilityClass
{
    class HeinFacilityClassStore
    {
        private static readonly Dictionary<string, HeinFacilityClassData> HEIN_FACILITY_CLASS_STORE = new Dictionary<string, HeinFacilityClassData>()
        {
            {HeinFacilityClassCode.BASIC, new HeinFacilityClassData(HeinFacilityClassCode.BASIC, "Cơ bản")},
            {HeinFacilityClassCode.INITIAL, new HeinFacilityClassData(HeinFacilityClassCode.INITIAL, "Ban đầu")},
            {HeinFacilityClassCode.SPECIALIZED, new HeinFacilityClassData(HeinFacilityClassCode.SPECIALIZED, "Chuyên sâu")}
        };

        public static List<HeinFacilityClassData> Get()
        {
            try
            {
                return HEIN_FACILITY_CLASS_STORE.Values.ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        public static HeinFacilityClassData GetByCode(string code)
        {
            try
            {
                return code != null && HEIN_FACILITY_CLASS_STORE.ContainsKey(code) ? HEIN_FACILITY_CLASS_STORE[code] : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        public static bool IsValidCode(string code)
        {
            if (GetByCode(code) == null)
            {
                LogSystem.Error("Ma 'Dung Tuyen' khong hop le");
                return false;
            }
            return true;
        }
    }
}
