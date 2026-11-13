using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRecordInspectionImp
{
    partial class HisRecordInspectionImpCheck : BusinessBase
    {
        /// <summary>
        /// Do dai toi da cua ten file nguon (theo do dai cot HIS_RECORD_INSPECTION_IMP.FILE_NAME)
        /// </summary>
        internal const int MAX_FILE_NAME_LENGTH = 255;

        /// <summary>
        /// So ho so kiem tra ton tai trong mot lan truy van (Oracle gioi han 1000 phan tu trong menh de IN)
        /// </summary>
        private const int MAX_IN_CLAUSE_SIZE = 1000;

        internal HisRecordInspectionImpCheck()
            : base()
        {

        }

        internal HisRecordInspectionImpCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        /// <summary>
        /// Kiem tra cac truong bat buoc cua mot ban ghi tiep nhan giam dinh
        /// </summary>
        internal bool VerifyRequireField(HIS_RECORD_INSPECTION_IMP data)
        {
            bool valid = true;
            try
            {
                if (data == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRecordInspectionImp_ThieuThongTinHoSoDieuTri);
                    return false;
                }
                if (!data.TREATMENT_ID.HasValue || data.TREATMENT_ID.Value <= 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRecordInspectionImp_ThieuThongTinHoSoDieuTri);
                    valid = false;
                }
                if (!String.IsNullOrEmpty(data.FILE_NAME) && data.FILE_NAME.Length > MAX_FILE_NAME_LENGTH)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRecordInspectionImp_TenFileVuotQuaDoDaiChoPhep);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra tat ca ho so dieu tri duoc yeu cau giam dinh deu ton tai va chua bi xoa
        /// </summary>
        internal bool VerifyTreatmentIds(List<long> treatmentIds)
        {
            bool valid = true;
            try
            {
                if (!IsNotNullOrEmpty(treatmentIds))
                {
                    return true;
                }

                List<long> distinctIds = treatmentIds.Distinct().ToList();
                List<long> foundIds = new List<long>();
                for (int i = 0; i < distinctIds.Count; i += MAX_IN_CLAUSE_SIZE)
                {
                    HisTreatment.HisTreatmentFilterQuery filter = new HisTreatment.HisTreatmentFilterQuery();
                    filter.IDs = distinctIds.GetRange(i, Math.Min(MAX_IN_CLAUSE_SIZE, distinctIds.Count - i));
                    List<HIS_TREATMENT> datas = new HisTreatment.HisTreatmentGet(new CommonParam()).Get(filter);
                    if (datas == null)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRecordInspectionImp_KhongTimThayHoSoDieuTri);
                        return false;
                    }
                    foundIds.AddRange(datas.Where(o => !o.IS_DELETE.HasValue || o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE).Select(o => o.ID));
                }

                if (foundIds.Count != distinctIds.Count)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRecordInspectionImp_KhongTimThayHoSoDieuTri);
                    Logging("Ton tai ho so dieu tri khong hop le." + LogUtil.TraceData("treatmentIds", distinctIds.Where(o => !foundIds.Contains(o)).ToList()), LogType.Error);
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
