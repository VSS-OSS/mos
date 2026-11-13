using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class UpdatePresInApproveSDO
    {
        public List<long> ExpMestIds { get; set; }
        public long WorkingRoomId { get; set; }
        public List<ExpMestMedicineUpdateSDO> MedicineUpdates { get; set; }
        public List<ExpMestMaterialUpdateSDO> MaterialUpdates { get; set; }
        public List<long> DeleteMedicineIds { get; set; }
        public List<long> DeleteMaterialIds { get; set; }
        public List<long> DeleteServiceReqIds { get; set; }
    }

    public class ExpMestMedicineUpdateSDO
    {
        public long ExpMestMedicineId { get; set; }
        public decimal AmountAdd { get; set; }
    }

    public class ExpMestMaterialUpdateSDO
    {
        public long ExpMestMaterialId { get; set; }
        public decimal AmountAdd { get; set; }
    }

    public class UpdatePresInApproveResultSDO
    {
        public List<HIS_EXP_MEST> ExpMests { get; set; }
        public List<HIS_EXP_MEST_MEDICINE> ExpMedicines { get; set; }
        public List<HIS_EXP_MEST_MATERIAL> ExpMaterials { get; set; }
        public List<HIS_SERE_SERV> SereServs { get; set; }
    }
}
