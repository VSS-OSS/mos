using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisBedRoomGetForEmrResultSDO
    {
        public string BedRoomCode { get; set; }
        public string BedRoomName { get; set; }
        public List<Bed> Beds { get; set; }

        public HisBedRoomGetForEmrResultSDO(HIS_BED_ROOM bedroom, List<HIS_BED> beds)
        {

            this.BedRoomCode = bedroom.BED_ROOM_CODE;
            this.BedRoomName = bedroom.BED_ROOM_NAME;
            this.Beds = new List<Bed>();
            if (beds != null && beds.Count > 0)
            {
                foreach (var item in beds)
                {
                    Bed bed = new Bed(item);
                    this.Beds.Add(bed);
                }
            }
        }
    }

    public class Bed
    {
        public string BedCode { get; set; }
        public string BedName { get; set; }
        public Bed(HIS_BED bed)
        {
            this.BedCode = bed.BED_CODE;
            this.BedName = bed.BED_NAME;
        }
    }
}
