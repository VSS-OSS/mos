using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExecuteRole;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisService;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.UTILITY;

namespace MOS.MANAGER.HisServiceReq.Load
{
    class AssignServiceLoad : BusinessBase
    {
        internal AssignServiceLoad()
            : base()
        {
            this.Init();
        }

        internal AssignServiceLoad(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Run(AssignServiceLoadSDO data, ref AssignServiceLoadResultSDO resultData)
        {
            bool result = false;
            if (data.TreatmentId == 0)
                return false;
            try
            {
                //    Chức năng chỉ định dịch vụ hiện khi mở chức năng đáng sử lý nhiều api và thuật toán sử lý dữ liệu dài, cần cải thiện khả năng sử lý khi mở chức năng.
                //Những api hiện có thể tối ưu gồm
                //+ api/HisCashierRoom/GetView (hiện đang lấy all ko có điều kiện filter)
                //+ api/HisTreatmentBedRoom/GetView (hiện tại đang lấy theo treatmentId đc chuyền vào)
                //+ api/HisPatient/Get (hiện đang lấy HIS_PATIENT theo patient_id từ treatmentID đc chuyền vào)
                //+ /api/HisSereServ/Get (lấy các dịch vụ theo hồ sơ treatmentId)
                //+ api/HisService/GetView (lấy dịch vụ theo sere_serv lấy dc từ api trên)
                //+ api/HisAppointmentServ/Get (lấy các HIS_APPOINTMENT_SERV theo treatment trường hợp ko có currentSereServ và currentSereServInEkip )
                //+ api/HisTracking/Get (lấy HIS_TRACKING theo treatmentId và DEPARTMENT_ID từ v_his_room )
                //+ api/HisTreatment/GetFeeView (lấy V_HIS_TREATMENT_FEE theo treatmentId)
                //+ api/HisDHST/Get (lấy DHST treo treatmentId)

                V_HIS_TREATMENT_FEE VTreatmentFee = this.GetVTreatmentFee(data.TreatmentId);
                if (VTreatmentFee == null) return false;
                List<V_HIS_TREATMENT_BED_ROOM> lstVHisTreatmentBedRooms = this.GetVTreatmentBedRoom(data.TreatmentId);
                HIS_PATIENT patient = this.GetPatient(VTreatmentFee.PATIENT_ID);
                List<HIS_SERE_SERV> lstHisSereServ = this.GetListSereServByTreatmentId(data.TreatmentId);
                List<HIS_TRACKING> lstHisTracking = this.GetTracking(data.TreatmentId, data.DepartmentId);
                
                resultData = new AssignServiceLoadResultSDO();
                resultData.VTreatmentFee = VTreatmentFee;
                resultData.LstVTreatmentBedRooms = lstVHisTreatmentBedRooms;
                resultData.Patient = patient;
                resultData.LstSereServs = lstHisSereServ;
                resultData.LstVService = IsNotNullOrEmpty(lstHisSereServ) ? HisServiceCFG.DATA_VIEW.Where(o => lstHisSereServ.Select(s => s.SERVICE_ID).Distinct().ToList().Contains(o.ID)).ToList() : null;
                resultData.LstTracking = lstHisTracking;

                resultData.LstVCashierRooms = HisCashierRoomCFG.DATA;

                
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        private List<HIS_SERE_SERV> GetListSereServByTreatmentId(long treatmentId)
        {
            List<HIS_SERE_SERV> lstSereServ = null;
            try
            {
                StringBuilder sereServSql = new StringBuilder("SELECT * FROM HIS_SERE_SERV ");
                sereServSql.AppendLine("WHERE 1 = 1 ");
                sereServSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                sereServSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                sereServSql.AppendFormat("AND TDL_TREATMENT_ID = {0} ", treatmentId);
                lstSereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sereServSql.ToString());

                return lstSereServ;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private HIS_PATIENT GetPatient(long patientId)
        {
            List<HIS_PATIENT> lstPatient = null;
            try
            {
                StringBuilder patientSql = new StringBuilder("SELECT * FROM HIS_PATIENT ");
                patientSql.AppendLine("WHERE 1 = 1 ");
                patientSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                patientSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                patientSql.AppendFormat("AND ID = {0} ", patientId);
                lstPatient = DAOWorker.SqlDAO.GetSql<HIS_PATIENT>(patientSql.ToString());
                if (lstPatient == null) return null;

                return lstPatient.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private List<HIS_TRACKING> GetTracking(long treatmentId,long? departmentId)
        {
            List<HIS_TRACKING> lstTrackings = null;
            try
            {
                StringBuilder trackingSql = new StringBuilder("SELECT * FROM HIS_TRACKING ");
                trackingSql.AppendLine("WHERE 1 = 1 ");
                trackingSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                trackingSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                trackingSql.AppendFormat("AND TREATMENT_ID = {0} ", treatmentId);
                if (departmentId.HasValue)
                {
                    trackingSql.AppendFormat("AND DEPARTMENT_ID IS NOT NULL AND DEPARTMENT_ID = {0} ", departmentId.Value);
                }
                lstTrackings = DAOWorker.SqlDAO.GetSql<HIS_TRACKING>(trackingSql.ToString());

                return lstTrackings;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }


        private V_HIS_TREATMENT_FEE GetVTreatmentFee(long treatmentId)
        {
            List<V_HIS_TREATMENT_FEE> VTreatmentFee = null;
            try
            {
                StringBuilder vTreatmentFeeSql = new StringBuilder("SELECT * FROM V_HIS_TREATMENT_FEE ");
                vTreatmentFeeSql.AppendLine("WHERE 1 = 1 ");
                vTreatmentFeeSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                vTreatmentFeeSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                vTreatmentFeeSql.AppendFormat("AND ID = {0} ",treatmentId);
                VTreatmentFee = DAOWorker.SqlDAO.GetSql<V_HIS_TREATMENT_FEE>(vTreatmentFeeSql.ToString());
                if (VTreatmentFee == null) return null;

                return VTreatmentFee.FirstOrDefault();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private List<V_HIS_TREATMENT_BED_ROOM> GetVTreatmentBedRoom(long treatmentId)
        {
            List<V_HIS_TREATMENT_BED_ROOM> LstTreatmentBedRoom = null;
            try
            {
                StringBuilder vTreatmentFeeSql = new StringBuilder("SELECT * FROM V_HIS_TREATMENT_BED_ROOM ");
                vTreatmentFeeSql.AppendLine("WHERE 1 = 1 ");
                vTreatmentFeeSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                vTreatmentFeeSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                vTreatmentFeeSql.AppendFormat("AND TREATMENT_ID = {0} ", treatmentId);
                LstTreatmentBedRoom = DAOWorker.SqlDAO.GetSql<V_HIS_TREATMENT_BED_ROOM>(vTreatmentFeeSql.ToString());

                return LstTreatmentBedRoom;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
