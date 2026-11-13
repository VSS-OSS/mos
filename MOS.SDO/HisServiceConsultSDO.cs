using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisServiceConsultSDO
    {
        public HIS_SERVICE_CONSULT Consult { get; set; }
        public List<HIS_CONSULT_PACKAGE> Packages { get; set; }
    }
}
