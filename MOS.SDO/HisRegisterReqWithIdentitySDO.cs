using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu dau vao cua nghiep vu cap so thu tu tiep don co xac dinh nguoi benh (man Ki-ot)
    /// </summary>
    public class HisRegisterReqWithIdentitySDO
    {
        /// <summary>
        /// Ma day sinh so thu tu nguoi benh chon
        /// </summary>
        public long RegisterGateId { get; set; }

        /// <summary>
        /// Loai dinh danh: CCCD / VNEID / BHYT
        /// </summary>
        public string IdentityType { get; set; }

        /// <summary>
        /// So CCCD/CMND hoac ma the BHYT
        /// </summary>
        public string IdentityNumber { get; set; }

        /// <summary>
        /// Chuoi JSON chuan hoa thong tin doc duoc tai buoc lay so
        /// </summary>
        public string IdentityJson { get; set; }
    }
}
