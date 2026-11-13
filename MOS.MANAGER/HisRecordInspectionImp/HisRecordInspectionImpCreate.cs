using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisRecordInspectionImp
{
    partial class HisRecordInspectionImpCreate : BusinessBase
    {
        private List<HIS_RECORD_INSPECTION_IMP> recentHisRecordInspectionImps = new List<HIS_RECORD_INSPECTION_IMP>();

        internal HisRecordInspectionImpCreate()
            : base()
        {

        }

        internal HisRecordInspectionImpCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool CreateList(List<HIS_RECORD_INSPECTION_IMP> listData)
        {
            bool result = false;
            try
            {
                if (!IsNotNullOrEmpty(listData))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisRecordInspectionImp_ChuaChonFileDanhSachHoSoCanGiamDinh);
                    return false;
                }

                bool valid = true;
                HisRecordInspectionImpCheck checker = new HisRecordInspectionImpCheck(param);
                foreach (var data in listData)
                {
                    valid = checker.VerifyRequireField(data) && valid;
                }
                if (!valid)
                {
                    return false;
                }
                if (!checker.VerifyTreatmentIds(listData.Select(o => o.TREATMENT_ID.Value).ToList()))
                {
                    return false;
                }

                //Dong nao khong co thoi diem nhap khau thi lay theo thoi diem xu ly yeu cau, de ca lo cung mot moc thoi gian dot
                foreach (var data in listData)
                {
                    if (!data.IMPORT_TIME.HasValue)
                    {
                        data.IMPORT_TIME = param.Now;
                    }
                }

                if (!DAOWorker.HisRecordInspectionImpDAO.CreateList(listData))
                {
                    throw new Exception("Them moi thong tin HisRecordInspectionImp that bai." + LogUtil.TraceData("listData", listData));
                }
                this.recentHisRecordInspectionImps.AddRange(listData);
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisRecordInspectionImps))
            {
                if (!DAOWorker.HisRecordInspectionImpDAO.TruncateList(this.recentHisRecordInspectionImps))
                {
                    LogSystem.Warn("Rollback du lieu HisRecordInspectionImp that bai, can kiem tra lai." + LogUtil.TraceData("recentHisRecordInspectionImps", this.recentHisRecordInspectionImps));
                }
                this.recentHisRecordInspectionImps = null;
            }
        }
    }
}
