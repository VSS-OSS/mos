using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using System;

namespace MOS.MANAGER.HisServiceReq
{
    /// <summary>
    /// Canh bao cong no khi luu don thuoc va phieu chi dinh cho ho so thuoc dien thu sau.
    /// Dung chung cho luong chi dinh dich vu va luong ke don.
    /// </summary>
    class PaylaterDebtWarning : BusinessBase
    {
        internal PaylaterDebtWarning()
            : base()
        {
        }

        internal PaylaterDebtWarning(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Kiem tra cong no truoc khi ghi don thuoc hoac phieu chi dinh moi.
        /// Muc canh bao cho biet: dat cau thong bao vao goi tin tra ve NHUNG VAN cho luu (tra ve true).
        /// Muc chan han: bao loi va khong cho luu (tra ve false).
        /// </summary>
        /// <param name="treatmentId">Ma ho so dieu tri</param>
        internal bool Run(long treatmentId)
        {
            try
            {
                HisTreatmentCFG.PaylaterWarningOption option = HisServiceReqCFG.PAYLATER_ON_SAVE_OPTION;
                if (option == HisTreatmentCFG.PaylaterWarningOption.DISABLED)
                {
                    return true;
                }

                if (treatmentId <= 0)
                {
                    return true;
                }

                //So tien con no phai tinh TRUOC khi ghi don thuoc hoac phieu chi dinh moi vao CSDL,
                //de con so canh bao khop con so nguoi dung dang nhin thay tren man hinh.
                decimal unpaid = 0;
                if (!new HisTreatmentGet(param).IsPaylaterDebtOverThreshold(treatmentId, ref unpaid))
                {
                    return true;
                }

                string unpaidText = unpaid.ToString("#,##0", System.Globalization.CultureInfo.InvariantCulture);
                MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_NguoiBenhThuSauConNo, unpaidText);

                //Muc chan han thi khong cho luu, muc canh bao thi van cho luu thanh cong
                return option != HisTreatmentCFG.PaylaterWarningOption.BLOCK;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return true;
            }
        }
    }
}
