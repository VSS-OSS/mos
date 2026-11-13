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
using MOS.MANAGER.HisGender;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.Exam.Register.Dkk;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisServiceReq;
using SDA.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using MOS.MANAGER.License;
using MOS.TDO;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.QrPayment.GenerateImg;
using System.IO;
using Inventec.Common.QRCoder;
using System.Drawing;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;

namespace MOS.MANAGER.KioskRegister
{
    class CheckStatusPayment : BusinessBase
    {
        public CheckStatusPayment()
            : base()
        {

        }

        public CheckStatusPayment(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> Run(string SO_PHIEU, string MA_HO_SO)
        {
            TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> result = new TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                if (valid)
                {
                    var transReq = new HisTransReqGet(param).GetByCode(SO_PHIEU);
                    if (transReq == null)
                    {
                        return MakeDataResultFail("03");
                    }

                    return MakeDataResult(transReq);
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return MakeDataResultFail("999");
            }
        }

        private TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> MakeDataResultFail(string code)
        {
            TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> res = new TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT>();
            res.code = code;
            res.message = String.Join(",", param.Messages);
            return res;
        }

        private TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> MakeDataResult(HIS_TRANS_REQ transReq)
        {
            try
            {
                TDO.KioskResultTDO<TDO.KIOSK_STATUSPAYMENT_RESULT> result = new KioskResultTDO<KIOSK_STATUSPAYMENT_RESULT>();
                result.code = KioskStatusCode.GetCode(KioskStatus.SUCCESSFUL);
                result.message = KioskStatusCode.GetEnumDescription(KioskStatus.SUCCESSFUL);
                result.data = new TDO.KIOSK_STATUSPAYMENT_RESULT();
                result.data.MA_HO_SO = transReq.TDL_TREATMENT_CODE;
                result.data.SO_PHIEU = transReq.TRANS_REQ_CODE;
                result.data.SO_TIEN = transReq.AMOUNT;
                
                    if (transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST) result.data.TRANG_THAI = "Chưa thanh toán";
                    else if (transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED) result.data.TRANG_THAI = "Đã thanh toán";
                    else if (transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED) result.data.TRANG_THAI = "Yêu cầu thanh toán thất bại";
                    else if (transReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL) result.data.TRANG_THAI = "Yêu cầu thanh toán đã bị hủy";
                
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }


}
