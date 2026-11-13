using ACS.EFMODEL.DataModels;
using ACS.Filter;
using MOS.MANAGER.AcsUser;
using MOS.MANAGER.Sda;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class SdaCFG
    {
        private static List<SDA_PROVINCE> provinces;
        public static List<SDA_PROVINCE> PROVINCE_DATA
        {
            get
            {
                if (provinces == null)
                {
                    provinces = new SdaProvinceGet().Get(new SdaProvinceFilter());
                }
                return provinces;
            }
        }

        private static List<SDA_DISTRICT> districts;
        public static List<SDA_DISTRICT> DISTRICT_DATA
        {
            get
            {
                if (districts == null)
                {
                    districts = new SdaDistrictGet().Get(new SdaDistrictFilter());
                }
                return districts;
            }
        }

        private static List<SDA_COMMUNE> communes;
        public static List<SDA_COMMUNE> COMMUNE_DATA
        {
            get
            {
                if (communes == null)
                {
                    communes = new SdaCommuneGet().Get(new SdaCommuneFilter());
                }
                return communes;
            }
        }

        private static List<SDA_NATIONAL> nationals;
        public static List<SDA_NATIONAL> NATIONAL_DATA
        {
            get
            {
                if (nationals == null)
                {
                    nationals = new SdaNationalGet().Get(new SdaNationalFilter());
                }
                return nationals;
            }
        }

        private static List<SDA_ETHNIC> ethnics;
        public static List<SDA_ETHNIC> ETHNIC_DATA
        {
            get
            {
                if (ethnics == null)
                {
                    ethnics = new SdaEthnicGet().Get(new SdaEthnicFilter());
                }
                return ethnics;
            }
        }

        public static void Reload()
        {
            provinces = new SdaProvinceGet().Get(new SdaProvinceFilter());
            districts = new SdaDistrictGet().Get(new SdaDistrictFilter());
            communes = new SdaCommuneGet().Get(new SdaCommuneFilter());
            nationals = new SdaNationalGet().Get(new SdaNationalFilter());

        }
    }
}
