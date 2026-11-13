using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MOS.TDO;
using MOS.MANAGER.HisRoom;
using MOS.MANAGER.Config;
using MOS.EFMODEL.DataModels;
using MOS.UTILITY;
namespace MOS.MANAGER.KioskRegister
{
    class PhongKhamCounterGet : BusinessBase
    {
        public PhongKhamCounterGet()
            : base()
        {

        }

        public PhongKhamCounterGet(CommonParam param)
            : base(param)
        {

        }

        internal KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>> Get(string MA_KHOA)
        {
            KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>> result = null;
            try
            {
                HIS_DEPARTMENT department = null;
                if (!string.IsNullOrWhiteSpace(MA_KHOA))
                {
                     department = HisDepartmentCFG.DATA.FirstOrDefault(o => o.DEPARTMENT_CODE == MA_KHOA);
                }


                HisRoomCounterLViewFilterQuery filter = new HisRoomCounterLViewFilterQuery();
                filter.DEPARTMENT_ID = department != null ? (long?)department.ID : null;
                filter.IS_EXAM = true;
                filter.IS_USE_KIOSK = true;
                filter.IS_ACTIVE = Constant.IS_TRUE;
                List<L_HIS_ROOM_COUNTER> lstRoomCounter = DAOWorker.HisRoomDAO.GetCounterLView(filter.Query(), param);
                result = MakeResult(lstRoomCounter);

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = new KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>>();
                result.code = "000";
                result.message = "success";
                return result;
            }
        }

        private KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>> MakeResult(List<L_HIS_ROOM_COUNTER> lstRoomCounter)
        {
            KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>> result = new KioskResultTDO<List<KIOSK_PHONGKHAM_COUNTER_RESULT>>();
            try
            {
                result.code = "000";
                result.message = "success";
                result.data = new List<KIOSK_PHONGKHAM_COUNTER_RESULT>();

                if (!IsNotNullOrEmpty(lstRoomCounter))
                    return result;
                foreach (var item in lstRoomCounter)
                {
                    HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == item.BRANCH_ID);
                    HIS_DEPARTMENT department = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == item.DEPARTMENT_ID);

                    KIOSK_PHONGKHAM_COUNTER_RESULT data = new KIOSK_PHONGKHAM_COUNTER_RESULT();
                    data.ID_PHONG_KHAM = item.EXECUTE_ROOM_CODE;
                    data.MA_PHONG_KHAM = item.EXECUTE_ROOM_CODE;
                    data.TEN_PHONG_KHAM = item.EXECUTE_ROOM_NAME;
                    data.MA_KHOA = department.DEPARTMENT_CODE;
                    data.TEN_KHOA = department.DEPARTMENT_NAME;
                    data.MA_CHI_NHANH = branch.BRANCH_CODE;
                    data.TEN_CHI_NHANH = branch.BRANCH_NAME;
                    data.SO_CHO_KHAM = item.TOTAL_WAIT_TODAY_SERVICE_REQ;
                    data.SO_BN_MOI = item.TOTAL_NEW_SERVICE_REQ;
                    data.SO_DA_KHAM = item.TOTAL_END_SERVICE_REQ;
                    data.TONG_SO_KHAM_HOM_NAY = item.TOTAL_TODAY_SERVICE_REQ;
                    data.STT_HIEN_TAI = item.MAX_NUM_ORDER;
                    data.TRANG_THAI_PHONG = item.IS_ACTIVE;
                    data.DANG_TAM_NGUNG = item.IS_PAUSE_ENCLITIC;
                    result.data.Add(data);
                }

                return result;
            }
            catch (Exception ex)
            {

                LogSystem.Error(ex);
                param.HasException = true;
                return result;
            }
        }
    }
}
