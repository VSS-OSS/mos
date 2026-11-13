using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// SDO k?t qu? cho API UpdatePresInApprove
    /// </summary>
    public class UpdatePresInApproveResultSDO
    {
        /// <summary>
        /// Thông tin phi?u xu?t sau khi c?p nh?t
        /// </summary>
        public HIS_EXP_MEST ExpMest { get; set; }

        /// <summary>
        /// Danh sách thu?c sau khi c?p nh?t
        /// </summary>
        public List<HIS_EXP_MEST_MEDICINE> ExpMedicines { get; set; }

        /// <summary>
        /// Danh sách v?t t? sau khi c?p nh?t
        /// </summary>
        public List<HIS_EXP_MEST_MATERIAL> ExpMaterials { get; set; }

        /// <summary>
        /// Danh sách sere_serv sau khi c?p nh?t
        /// </summary>
        public List<HIS_SERE_SERV> SereServs { get; set; }
    }
}
