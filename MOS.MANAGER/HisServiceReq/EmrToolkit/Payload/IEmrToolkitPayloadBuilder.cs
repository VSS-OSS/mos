using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit.Payload
{
    /// <summary>
    /// Du lieu chung cua mot phieu, dung lai cho moi dich vu trong phieu do —
    /// tranh truy van lai trong vong lap.
    /// </summary>
    public class EmrToolkitPayloadContextADO
    {
        /// <summary>Phieu can lam sang dang day</summary>
        public HIS_SERVICE_REQ ServiceReq { get; set; }

        /// <summary>Ho so dieu tri cua phieu</summary>
        public HIS_TREATMENT Treatment { get; set; }

        /// <summary>So dinh danh benh nhan: CCCD, thieu thi CMND</summary>
        public string PatientIdentifier { get; set; }

        /// <summary>Ten nguoi chi dinh (khong phai loginname)</summary>
        public string RequestUsername { get; set; }

        /// <summary>Ten nguoi thuc hien</summary>
        public string ExecuteUsername { get; set; }

        /// <summary>Ma CSKCB gui len cong</summary>
        public string MaCskcb { get; set; }

        /// <summary>Chi so ket qua cua phieu, nhom san theo SERE_SERV_ID</summary>
        public Dictionary<long, List<EmrToolkitSereServTeinADO>> TeinBySereServId { get; set; }

        public EmrToolkitPayloadContextADO()
        {
            this.TeinBySereServId = new Dictionary<long, List<EmrToolkitSereServTeinADO>>();
        }
    }

    /// <summary>
    /// Dung payload gui cong cho MOT dich vu can lam sang.
    /// Moi loai can lam sang co mot builder rieng vi cau truc payload khac nhau
    /// (xet nghiem co DanhSachThamSo; chan doan hinh anh se la mo ta + ket luan + anh).
    /// </summary>
    public interface IEmrToolkitPayloadBuilder
    {
        /// <summary>
        /// Tra ve payload gui len api/EMR/MaHoaJson, hoac null kem ly do khi dich vu
        /// khong du dieu kien gui (vi du khong con chi so nao co ket qua).
        /// </summary>
        /// <param name="sereServ">Dich vu can day</param>
        /// <param name="context">Du lieu chung cua phieu</param>
        /// <param name="message">Ly do bo qua khi tra ve null</param>
        object Build(EmrToolkitSereServADO sereServ, EmrToolkitPayloadContextADO context, ref string message);
    }
}
