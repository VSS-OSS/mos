using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.Config.CFG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.KioskRegister
{
    class BhytGet : BusinessBase
    {
        public BhytGet()
            : base()
        {

        }

        public BhytGet(CommonParam param)
            : base(param)
        {

        }

        internal async Task<TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>> Get(string SO_GTTT, string LOAI_GTTT, string HO_TEN, string NGAY_SINH, string GIOI_TINH)
        {
            TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN> result = new TDO.KioskResultTDO<TDO.KIOSKTHONGTINBENHNHAN>();
            try
            {
                CommonParam param = new CommonParam();
                ApiInsuranceExpertise apiInsuranceExpertise = new ApiInsuranceExpertise();
                //apiInsuranceExpertise.ApiEgw = BhytCFG.CHECK_HEIN_CARD_BHXH__API;
                CheckHistoryLDO checkHistoryLDO = new CheckHistoryLDO();
                checkHistoryLDO.maThe = SO_GTTT.Replace("-", "").Replace("_", "");
                checkHistoryLDO.ngaySinh = NGAY_SINH;
                checkHistoryLDO.hoTen = HO_TEN;
                if (!String.IsNullOrWhiteSpace(BhytCFG.CHECK_HEIN_CARD_BHXH__OFFICERNAME) || !String.IsNullOrWhiteSpace(BhytCFG.CHECK_HEIN_CARD_BHXH__CCCDOFFICER))
                {
                    checkHistoryLDO.hoTenCb = BhytCFG.CHECK_HEIN_CARD_BHXH__OFFICERNAME;
                    checkHistoryLDO.cccdCb = BhytCFG.CHECK_HEIN_CARD_BHXH__CCCDOFFICER;
                }
                else
                {
                    checkHistoryLDO.hoTenCb = BhytCFG.CHECK_HEIN_CARD_BHXH__hoTenCb;
                    checkHistoryLDO.cccdCb = BhytCFG.CHECK_HEIN_CARD_BHXH__cccdCb;
                }
                ResultHistoryLDO data = await apiInsuranceExpertise.CheckHistory(BhytCFG.CHECK_HEIN_CARD_BHXH__API, BhytCFG.CHECK_HEIN_CARD_BHXH__USERNAME, BhytCFG.CHECK_HEIN_CARD_BHXH__PASS, BhytCFG.CHECK_HEIN_CARD_BHXH__ADDRESS, checkHistoryLDO, BhytCFG.CHECK_HEIN_CARD_BHXH__ADDRESS__OPTION);

                //vCong 62522: loi ket noi / dang nhap / cong tra loi (da phan loai nguon) dua vao param tra ve ki-ot.
                //Luu y: bien "param" trong ham nay la bien cuc bo, param cua API la this.param
                string bhxhError = apiInsuranceExpertise.ErrorMessage;
                if (!String.IsNullOrWhiteSpace(bhxhError))
                {
                    IntegrationErrorUtil.Add(this.param, bhxhError);
                }

                //if (data == null)
                //{
                //    data = await apiInsuranceExpertise.CheckHistory(BhytCFG.CHECK_HEIN_HISTORY_KCB, BhytCFG.CHECK_HEIN_CARD_BHXH__USERNAME, BhytCFG.CHECK_HEIN_CARD_BHXH__PASS, BhytCFG.CHECK_HEIN_CARD_BHXH__ADDRESS, checkHistoryLDO, BhytCFG.CHECK_HEIN_CARD_BHXH__ADDRESS__OPTION);
                //}
                if (IsNotNull(data))
                {
                    result.code = "000";
                    result.data = new TDO.KIOSKTHONGTINBENHNHAN();
                    result.data.HO_TEN = data.hoTen;
                    if (!String.IsNullOrWhiteSpace(data.maThe))
                    {
                        result.data.MA_THE_BHYT = data.maThe;
                        result.data.MA_DKBD = data.maDKBD;
                        result.data.GT_THE_TU = data.gtTheTu;
                        result.data.GT_THE_DEN = data.gtTheDen;
                    }
                    else if (!String.IsNullOrWhiteSpace(data.maTheMoi))
                    {
                        result.data.MA_THE_BHYT = data.maTheMoi;
                        result.data.MA_DKBD = data.maDKBDMoi;
                        result.data.GT_THE_TU = data.gtTheTuMoi;
                        result.data.GT_THE_DEN = data.gtTheDenMoi;
                    }

                    result.data.DIA_CHI = data.diaChi;
                    result.data.NGAY_SINH = data.ngaySinh;
                    result.data.GIOI_TINH = TextToNumber(data.gioiTinh);
                    result.data.MA_KQ = data.maKetQua;
                    result.data.TEN_KQ = MOS.MANAGER.Base.IntegrationError.IntegrationErrorMessage.ToShort(data.message, 1000);//vCong 62522: ki-ot hien cho benh nhan, bo phan "Lien he" (ban day du o param/log)
                    result.data.TIEP_NHAN_BHYT = 1;
                    //1. Đúng tuyến 2. Trái tuyến 3. Thông tuyến
                    //Có mã ĐKKCBBD thuộc mã khai báo trong chi nhánh thì sẽ là đúng tuyến
                    //Còn lại sẽ là trái tuyến
                    //Thông tuyến bổ sung sau
                    if (!string.IsNullOrWhiteSpace(result.data.MA_DKBD) && HisBranchCFG.DATA.Exists(o => (!String.IsNullOrWhiteSpace(o.ACCEPT_HEIN_MEDI_ORG_CODE) && o.ACCEPT_HEIN_MEDI_ORG_CODE.Contains(result.data.MA_DKBD))
                        || o.HEIN_MEDI_ORG_CODE == result.data.MA_DKBD
                        || (!String.IsNullOrWhiteSpace(o.SYS_MEDI_ORG_CODE) && o.SYS_MEDI_ORG_CODE.Contains(result.data.MA_DKBD))))
                    {
                        result.data.PHAN_TUYEN = 1;
                    }
                    else
                    {
                        result.data.PHAN_TUYEN = 2;
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => checkHistoryLDO), checkHistoryLDO));
                    if (!String.IsNullOrWhiteSpace(bhxhError))
                    {
                        result.message = MOS.MANAGER.Base.IntegrationError.IntegrationErrorMessage.ToShort(bhxhError, 1000);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
                //vCong 62522: loi khi goi cong (vd khong ket noi duoc cong tra cuu the cua Can Tho) truoc day khong bao gi
                IntegrationErrorUtil.Add(this.param, IntegrationErrorMessage.FromException(ex, IntegrationPartner.Bhxh, null, "Tra cứu thẻ BHYT trên cổng giám định BHXH thất bại"));
            }

            return result;
        }

        static int TextToNumber(string ge)
        {
            return (ge == "Nữ") ? 0 : 1;
        }
    }
}
