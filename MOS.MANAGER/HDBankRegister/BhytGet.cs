using His.Bhyt.InsuranceExpertise;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.Config.CFG;
using MOS.MANAGER.KioskRegister;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HDBankRegister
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
                His.Bhyt.InsuranceExpertise.ApiInsuranceExpertise apiInsuranceExpertise = new His.Bhyt.InsuranceExpertise.ApiInsuranceExpertise();
                //apiInsuranceExpertise.ApiEgw = BhytCFG.CHECK_HEIN_CARD_BHXH__API;
                His.Bhyt.InsuranceExpertise.LDO.CheckHistoryLDO checkHistoryLDO = new His.Bhyt.InsuranceExpertise.LDO.CheckHistoryLDO();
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
                His.Bhyt.InsuranceExpertise.LDO.ResultHistoryLDO data = await apiInsuranceExpertise.CheckHistory(BhytCFG.CHECK_HEIN_CARD_BHXH__USERNAME, BhytCFG.CHECK_HEIN_CARD_BHXH__PASS, BhytCFG.CHECK_HEIN_CARD_BHXH__ADDRESS, checkHistoryLDO, null);
                if (IsNotNull(data) && data.success)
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
                    result.data.TEN_KQ = data.message;
                    result.data.TIEP_NHAN_BHYT = 1;
                    //1. Đúng tuyến 2. Trái tuyến 3. Thông tuyến
                    //Có mã ĐKKCBBD thuộc mã khai báo trong chi nhánh thì sẽ là đúng tuyến
                    //Còn lại sẽ là trái tuyến
                    //Thông tuyến bổ sung sau
                    if (HisBranchCFG.DATA.Exists(o => (!String.IsNullOrWhiteSpace(o.ACCEPT_HEIN_MEDI_ORG_CODE) && o.ACCEPT_HEIN_MEDI_ORG_CODE.Contains(result.data.MA_DKBD))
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
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        static int TextToNumber(string ge)
        {
            return (ge == "Nữ") ? 0 : 1;
        }
    }
}
