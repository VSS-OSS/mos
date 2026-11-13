using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSereServ.Update.PayslipInfo;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.Update.Expend
{
    /// <summary>
    /// 53745 - Them cot hao phi vao man hinh Buong benh.
    /// Tich / bo tich hao phi cho 1 dich vu: kiem tra ho so chua ket thuc, duoc phep hao phi theo danh muc,
    /// khong thuoc goi co dinh, chua phat sinh giao dich, khong dang hao phi tien giuong (khi bo tich);
    /// sau do cap nhat theo dung xu ly cua api/HisSereServ/UpdatePayslipInfo (Field = IS_EXPEND).
    /// </summary>
    internal class HisSereServUpdateExpend : BusinessBase
    {
        internal HisSereServUpdateExpend()
            : base()
        {
        }

        internal HisSereServUpdateExpend(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSereServUpdateExpendSDO data, ref HIS_SERE_SERV resultData)
        {
            bool result = false;
            try
            {
                HIS_SERE_SERV sereServ = null;
                HisSereServUpdateExpendCheck checker = new HisSereServUpdateExpendCheck(param);
                bool valid = true;
                valid = valid && checker.IsValidInput(data);
                valid = valid && checker.VerifySereServ(data.SereServId, ref sereServ);
                if (!valid)
                {
                    return false;
                }

                bool isExpendNow = sereServ.IS_EXPEND == Constant.IS_TRUE;
                if (isExpendNow == data.IsExpend)
                {
                    resultData = sereServ;
                    return true;
                }

                HIS_TREATMENT treatment = null;
                valid = valid && new HisTreatmentCheck(param).VerifyId(sereServ.TDL_TREATMENT_ID.Value, ref treatment);
                valid = valid && new HisTreatmentCheck(param).IsUnpause(treatment);
                valid = valid && checker.IsAllowExpendByCatalog(sereServ);
                valid = valid && checker.IsNotInFixedPackage(sereServ);
                valid = valid && checker.HasNoTransaction(sereServ);
                valid = valid && checker.IsValidBedExpend(sereServ, data.IsExpend);
                if (valid)
                {
                    // Gui dung 4 truong nhu Bang ke thanh toan (frmBordereau tich HP) de UpdatePayslipInfo xu ly y het
                    HIS_SERE_SERV update = new HIS_SERE_SERV();
                    update.ID = sereServ.ID;
                    update.IS_EXPEND = data.IsExpend ? (short?)Constant.IS_TRUE : null;
                    update.PRIMARY_PATIENT_TYPE_ID = sereServ.PRIMARY_PATIENT_TYPE_ID;
                    update.SERVICE_CONDITION_ID = sereServ.SERVICE_CONDITION_ID;

                    HisSereServPayslipSDO payslipSdo = new HisSereServPayslipSDO();
                    payslipSdo.TreatmentId = treatment.ID;
                    payslipSdo.Field = UpdateField.IS_EXPEND;
                    payslipSdo.SereServs = new List<HIS_SERE_SERV>() { update };

                    List<HIS_SERE_SERV> payslipResult = null;
                    if (new HisSereServUpdatePayslipInfo(param).Run(payslipSdo, treatment, false, ref payslipResult))
                    {
                        resultData = payslipResult != null ? payslipResult.FirstOrDefault(o => o.ID == sereServ.ID) : null;
                        if (resultData == null)
                        {
                            resultData = new HisSereServGet().GetById(sereServ.ID);
                        }
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
