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
using Inventec.Common.BankQrCode;
using Inventec.Common.BankQrCode.ADO;
using MOS.MANAGER.Vietinbank;
using MOS.MANAGER.HisTransReq.BIDV;
using System.Globalization;

namespace MOS.MANAGER.KioskRegister
{
    partial class DangKyKCB : BusinessBase
    {
        public DangKyKCB()
            : base()
        {

        }

        public DangKyKCB(CommonParam param)
            : base(param)
        {

        }

        internal TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA> Run(TDO.KIOSKDANGKYKCB dangky)
        {
            TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA> result = new TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA>();
            HisExamRegisterDkkSDO hisExamRegisterDkkSDO = new HisExamRegisterDkkSDO();
            try
            {
                bool valid = true;
                HIS_GENDER gender = null;
                HIS_PATIENT_TYPE patientType = null;
                HIS_PATIENT patient = null;
                V_HIS_ROOM hisRoom = null;
                KioskRegisterCheck check = new KioskRegisterCheck(param);
                VerifyLicenseCheck checkLiciense = new VerifyLicenseCheck(param);
                string qrCode = null;
                string transReqCode = null;
                string treatmentCode = null;
                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(dangky);
                valid = valid && check.VerifyDoiTuong(dangky, ref patientType);
                valid = valid && check.VerifyGioiTinh(dangky, ref gender);
                valid = valid && check.VerifyRoom(dangky, ref hisRoom);
                valid = valid && check.VerifyThongTinBenhNhan(dangky, patientType, gender, ref patient);
                if (patient != null && !new HisPatientGet().KioskGetPreviousDebtTreatment(patient.ID, ref treatmentCode))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Kiosk_BenhNhanConNoVienPhi, treatmentCode);
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return MakeDataResultFail();
                }
                if (valid)
                {
                    hisExamRegisterDkkSDO = MakeDataDangKyKham(dangky, gender, hisRoom, patientType, patient);
                    HisServiceReqExamRegisterResultSDO resultDKK = new HisServiceReqExamRegisterResultSDO();
                    if (!new HisServiceReqExamRegisterDkk(param).Run(hisExamRegisterDkkSDO, false, ref resultDKK))
                    {
                        return MakeDataResultFail();
                    }
                    //xử lý tạo qr

                    //kết thúc xử lý tạo qr
                    this.QrGenerate(resultDKK, ref qrCode, ref transReqCode);
                    //trả kết quả
                    MakeDataResult(dangky, resultDKK, qrCode, transReqCode, ref result);
                    return result;
                }
                else
                {
                    return MakeDataResultFail();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        private void QrGenerate(HisServiceReqExamRegisterResultSDO resultDKK, ref string qrCode, ref string transReqCode)
        {
            try
            {
                if (resultDKK != null && resultDKK.HisPatientProfile != null && resultDKK.HisPatientProfile.HisTreatment != null)
                {
                    HisTransReqFilterQuery filter = new HisTransReqFilterQuery();
                    filter.TREATMENT_ID = resultDKK.HisPatientProfile.HisTreatment.ID;
                    List<HIS_TRANS_REQ> lstTransReq = new HisTransReqGet().Get(filter);
                    if (IsNotNullOrEmpty(lstTransReq))
                    {
                        HIS_TRANS_REQ transReq = lstTransReq.Where(o => o.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE && o.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST).FirstOrDefault();
                        if (transReq != null)
                        {
                            transReqCode = transReq.TRANS_REQ_CODE;
                            var vHisRoom = HisRoomCFG.DATA.Where(o => o.ID == transReq.REQUEST_ROOM_ID).FirstOrDefault();
                            if (vHisRoom != null && !string.IsNullOrWhiteSpace(vHisRoom.QR_CONFIG_JSON))
                            {
                                QR_CONFIG_SDO qrConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<QR_CONFIG_SDO>(vHisRoom.QR_CONFIG_JSON);
                                if (qrConfig != null)
                                {
                                    string bank = qrConfig.BANK.Trim();
                                    if (bank == BankUtil.BANK_BIDV_STR && !string.IsNullOrWhiteSpace(qrConfig.VALUE))
                                    {
                                        if (!string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientId)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientSecret)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GenQRUrl)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GetTokenUrl)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_JWEEncryptKey)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPass)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPath)
                                            //|| string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PublicCertPath)
                        && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_CERTIFICATE))
                                        {
                                            Inventec.Common.Logging.LogSystem.Info("GenQR BIDV moi, goi api");
                                            this.QrGenerateBIDV(qrConfig, transReq, ref qrCode);
                                        }
                                        else if (!string.IsNullOrWhiteSpace(BIDVUtil.BIDVSecretKey))
                                        {
                                            Inventec.Common.Logging.LogSystem.Info("GenQR BIDV dong");
                                            this.QrGenerateBIDV(transReq, qrConfig, ref qrCode);
                                        }
                                    }
                                    else if ((bank == BankUtil.BANK_MBB_STR || bank == BankUtil.BANK_VCB_STR || bank == BankUtil.BANK_CTG_STR) && !string.IsNullOrWhiteSpace(qrConfig.VALUE))
                                    {
                                        this.QrGenerateMBB_VCB_CTG(qrConfig, transReq, ref qrCode);
                                    }
                                    else if ((bank == BankUtil.BANK_LPBank_STR || bank == BankUtil.BANK_PVCB_STR || bank == BankUtil.BANK_Vietinbank_STR) && !string.IsNullOrWhiteSpace(qrConfig.VALUE))
                                    {
                                        this.QrGenerateLPBank_PVCB_Vietinbank(transReq, qrConfig, ref qrCode);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void QrGenerateBIDV(HIS_TRANS_REQ data, QR_CONFIG_SDO qrConfig, ref string qrCode)
        {
            try
            {
                BankQrCodeInputADO inputData = new BankQrCodeInputADO();
                inputData.Amount = data.AMOUNT;
                inputData.TransactionCode = data.TRANS_REQ_CODE;
                inputData.SystemConfig = qrConfig.VALUE;
                inputData.Purpose = data.TDL_TREATMENT_CODE;
                BankQrCodeProcessor bankQrCode = new BankQrCodeProcessor(inputData);
                ProvinceType bankType = ProvinceType.BIDV;
                ResultQrCode qrData = bankQrCode.GetQrCode(bankType);
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData.Data, QRCodeGenerator.ECCLevel.Q);
                BitmapByteQRCode qrCodeByte = new BitmapByteQRCode(qrCodeData);
                byte[] qrCodeImage = qrCodeByte.GetGraphic(20);
                using (var ms = new MemoryStream(qrCodeImage))
                {
                    QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                    qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void QrGenerateLPBank_PVCB_Vietinbank(HIS_TRANS_REQ data, QR_CONFIG_SDO qrConfig, ref string qrCode)
        {
            try
            {
                BankQrCodeInputADO inputData = new BankQrCodeInputADO();
                inputData.Amount = data.AMOUNT;
                inputData.TransactionCode = data.TRANS_REQ_CODE;
                inputData.SystemConfig = qrConfig.VALUE;
                inputData.Purpose = data.TDL_TREATMENT_CODE;
                BankQrCodeProcessor bankQrCode = new BankQrCodeProcessor(inputData);

                ProvinceType bankType = ProvinceType.LPBANK;
                if (qrConfig.BANK == "LPBank")
                {
                    bankType = ProvinceType.LPBANK;
                }
                else if (qrConfig.BANK == "PVCB")
                {
                    bankType = ProvinceType.PVCB;
                }
                else
                {
                    bankType = ProvinceType.VIETINBANK;
                }

                ResultQrCode qrData = bankQrCode.GetQrCode(bankType);
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData.Data, QRCodeGenerator.ECCLevel.Q);
                BitmapByteQRCode qrCodeByte = new BitmapByteQRCode(qrCodeData);
                byte[] qrCodeImage = qrCodeByte.GetGraphic(20);
                using (var ms = new MemoryStream(qrCodeImage))
                {
                    QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                    qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void QrGenerateMBB_VCB_CTG(QR_CONFIG_SDO qrConfig, HIS_TRANS_REQ transReq, ref string qrCode)
        {
            try
            {
                QrPaymentGenerateTDO tdo = new QrPaymentGenerateTDO();
                tdo.TransReqId = transReq.ID;
                tdo.Bank = qrConfig.BANK;
                tdo.BankConfig = qrConfig.VALUE;
                HIS_TRANS_REQ resultData = null;
                if (!new QrPaymentGenerate(param).Run(tdo, false, ref resultData))
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR MBB_VCB_CTG that bai TransReqId: " + transReq.ID + "" + qrConfig.BANK);
                    return;
                }
                if (resultData != null)
                {
                    ResultQrCode qrData = new ResultQrCode() { Data = resultData.QR_TEXT };
                    QRCodeGenerator qrGenerator = new QRCodeGenerator();
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData.Data, QRCodeGenerator.ECCLevel.Q);
                    BitmapByteQRCode qrCodeBitmap = new BitmapByteQRCode(qrCodeData);
                    byte[] qrCodeImage = qrCodeBitmap.GetGraphic(20);
                    using (var ms = new MemoryStream(qrCodeImage))
                    {
                        QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                        qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void QrGenerateBIDV(QR_CONFIG_SDO qrConfig, HIS_TRANS_REQ transReq, ref string qrCode)
        {
            try
            {
                QrPaymentGenerateTDO tdo = new QrPaymentGenerateTDO();
                tdo.TransReqId = transReq.ID;
                tdo.Bank = qrConfig.BANK;
                tdo.BankConfig = qrConfig.VALUE;
                QrPaymentGenerateResultTDO resultData = null;
                if (!new QrPaymentGenerateImg(param).Run(tdo, false, ref resultData))
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR BIDV that bai TransReqId: " + transReq.ID + "" + qrConfig.BANK);
                    return;
                }
                if (resultData != null && !string.IsNullOrWhiteSpace(resultData.ImgQrBase64))
                {
                    var imgByte = Convert.FromBase64String(ConvertString(resultData.ImgQrBase64));
                    using (var ms = new MemoryStream(imgByte))
                    {
                        QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                        qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private string ConvertString(string imgBase64)
        {
            try
            {
                int n = imgBase64.Length % 4;
                if (n > 0)
                {
                    for (int i = 0; i < (4 - n); i++)
                    {
                        imgBase64 += "=";
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return imgBase64;
        }

        private TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA> MakeDataResultFail()
        {
            TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA> res = new TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA>();
            res.code = "999";
            res.message = String.Join(",", param.Messages);
            return res;
        }

        private void MakeDataResult(TDO.KIOSKDANGKYKCB dangky, HisServiceReqExamRegisterResultSDO resultDKK, string qrCode, string transReqCode, ref TDO.KioskResultTDO<TDO.KIOSKDANGKYKCBKETQUA> result)
        {
            try
            {
                result.code = "000";
                result.message = "Đăng ký khám thành công";
                result.data = new TDO.KIOSKDANGKYKCBKETQUA();
                AutoMapper.Mapper.CreateMap<TDO.KIOSKTHONGTINBENHNHAN, TDO.KIOSKTHONGTINBENHNHAN>();
                result.data.THONG_TIN_BENH_NHAN = new TDO.KIOSKTHONGTINBENHNHAN();
                result.data.THONG_TIN_BENH_NHAN = AutoMapper.Mapper.Map<TDO.KIOSKTHONGTINBENHNHAN>(dangky.THONG_TIN_BENH_NHAN);
                result.data.THONG_TIN_BENH_NHAN.ID_BN = resultDKK.HisPatientProfile.HisPatient.PATIENT_CODE;
                result.data.THONG_TIN_BENH_NHAN.MA_BN = resultDKK.HisPatientProfile.HisPatient.PATIENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN = new TDO.KIOSKTHONGTINTIEPNHAN();
                result.data.THONG_TIN_TIEP_NHAN.ID_LK = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN.MA_LK = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                //result.data.THONG_TIN_TIEP_NHAN.MA_VV = resultDKK.HisPatientProfile.HisTreatment.TREATMENT_CODE;
                result.data.THONG_TIN_TIEP_NHAN.NGAY_RA = resultDKK.HisPatientProfile.HisTreatment.OUT_TIME != null ? resultDKK.HisPatientProfile.HisTreatment.OUT_TIME.ToString().Substring(0, 12) : "";
                result.data.THONG_TIN_TIEP_NHAN.NGAY_VAO = resultDKK.HisPatientProfile.HisTreatment.IN_TIME.ToString().Substring(0, 12);
                result.data.THONG_TIN_TIEP_NHAN.NGAY_VAO_NOI_TRU = resultDKK.HisPatientProfile.HisTreatment.CLINICAL_IN_TIME != null ? resultDKK.HisPatientProfile.HisTreatment.CLINICAL_IN_TIME.ToString().Substring(0, 12) : "";

                //Tu thong tin kham chinh lay ra THONG_TIN_DANG_KY
                V_HIS_SERVICE_REQ serviceReq = resultDKK.ServiceReqs != null && resultDKK.ServiceReqs.Count > 0 ? resultDKK.ServiceReqs.Where(o => o.IS_MAIN_EXAM.HasValue && o.IS_MAIN_EXAM == 1).FirstOrDefault() ?? resultDKK.ServiceReqs.Where(o => !o.IS_MAIN_EXAM.HasValue || o.IS_MAIN_EXAM != 1).FirstOrDefault() : null;
                if (serviceReq != null)
                {
                    result.data.THONG_TIN_TIEP_NHAN.TRANG_THAI_LK = serviceReq.SERVICE_REQ_STT_ID;
                    result.data.THONG_TIN_TIEP_NHAN.STT_LK = serviceReq.NUM_ORDER.Value;

                    result.data.THONG_TIN_DANG_KY = new TDO.KIOSKTHONGTINDANGKY();
                    result.data.THONG_TIN_DANG_KY.ID_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                    result.data.THONG_TIN_DANG_KY.MA_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                    //result.data.THONG_TIN_DANG_KY.TEN_DANG_KY
                    result.data.THONG_TIN_DANG_KY.MO_TA_DANG_KY = serviceReq.DESCRIPTION;
                    DateTime? INTRUCTION_DATE = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(serviceReq.INTRUCTION_DATE);
                    result.data.THONG_TIN_DANG_KY.NGAY_DANG_KY = INTRUCTION_DATE.HasValue ? INTRUCTION_DATE.Value.ToString("yyyy-MM-dd") : null;
                    result.data.THONG_TIN_DANG_KY.TRANG_THAI_DANG_KY = serviceReq.SERVICE_REQ_STT_ID;
                }

                if (serviceReq != null && resultDKK.SereServs != null && resultDKK.SereServs.Count > 0)
                {
                    result.data.THONG_TIN_DANG_KY.DON_GIA_DANG_KY = resultDKK.SereServs.Sum(o => o.PRICE);
                    result.data.THONG_TIN_DANG_KY.CHI_TIET_DANG_KY = new List<TDO.KIOSKCHITIETDANGKY>();
                    foreach (var item in resultDKK.SereServs)
                    {
                        TDO.KIOSKCHITIETDANGKY ct = new TDO.KIOSKCHITIETDANGKY();
                        ct.ID_DANG_KY = serviceReq.SERVICE_REQ_CODE;
                        ct.ID_CHI_TIET_DK = item.TDL_SERVICE_REQ_CODE;
                        V_HIS_ROOM vRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == item.TDL_EXECUTE_ROOM_ID);
                        ct.ID_PHONG_KHAM = item.TDL_SERVICE_CODE;
                        ct.TEN_PHONG_KHAM = item.TDL_SERVICE_NAME;
                        if (vRoom != null) ct.DIACHI_PHONG_KHAM = vRoom.ADDRESS;
                        ct.LOAI_DICH_VU = item.SERVICE_TYPE_NAME;
                        ct.DON_VI = item.SERVICE_UNIT_NAME;
                        ct.SO_LUONG = item.AMOUNT;
                        ct.DVT = item.SERVICE_UNIT_NAME;
                        ct.DON_GIA = item.PRICE;
                        ct.BN_THU_SAU = serviceReq.IS_NOT_REQUIRE_FEE;
                        if (resultDKK.ServiceReqs != null && resultDKK.ServiceReqs.Count > 0)
                        {
                            ct.TRANG_THAI = resultDKK.ServiceReqs.Where(o => o.ID == item.SERVICE_REQ_ID).FirstOrDefault().SERVICE_REQ_STT_ID;
                        }
                        result.data.THONG_TIN_DANG_KY.CHI_TIET_DANG_KY.Add(ct);
                    }
                }

                result.data.THONG_TIN_THANH_TOAN = new KIOSKTHONGTINTHANHTOAN(qrCode, transReqCode);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private HisExamRegisterDkkSDO MakeDataDangKyKham(TDO.KIOSKDANGKYKCB dangky, HIS_GENDER gender, V_HIS_ROOM hisRoom, HIS_PATIENT_TYPE patientType, HIS_PATIENT patient)
        {
            try
            {
                V_HIS_SERVICE_ROOM sRoom = new V_HIS_SERVICE_ROOM();
                HisExamRegisterDkkSDO hisExamRegisterDkkSDO = new HisExamRegisterDkkSDO();
                hisExamRegisterDkkSDO.Address = dangky.THONG_TIN_BENH_NHAN.DIA_CHI;
                hisExamRegisterDkkSDO.BhytAddress = dangky.THONG_TIN_BENH_NHAN.DIA_CHI;
                hisExamRegisterDkkSDO.BhytNumber = dangky.THONG_TIN_BENH_NHAN.MA_THE_BHYT;
                hisExamRegisterDkkSDO.BhytFromTime = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.GT_THE_TU) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.GT_THE_TU)) : null;
                hisExamRegisterDkkSDO.BhytToTime = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.GT_THE_DEN) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.GT_THE_DEN)) : null;
                hisExamRegisterDkkSDO.CccdNumber = dangky.THONG_TIN_BENH_NHAN.SO_GTTT;
                hisExamRegisterDkkSDO.CccdPlace = dangky.THONG_TIN_BENH_NHAN.NOI_CAP_GTTT;
                hisExamRegisterDkkSDO.CccdDate = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.NGAY_CAP_GTTT) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.NGAY_CAP_GTTT)) : null;
                if (!String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MAXA_CU_TRU))
                {
                    SDA_COMMUNE commune = SdaCFG.COMMUNE_DATA.Where(o => o.COMMUNE_CODE == dangky.THONG_TIN_BENH_NHAN.MAXA_CU_TRU && o.IS_ACTIVE == 1 && o.IS_DELETE == 0).FirstOrDefault();
                    hisExamRegisterDkkSDO.CommuneCode = IsNotNull(commune) ? commune.COMMUNE_CODE : null;
                    hisExamRegisterDkkSDO.CommuneName = IsNotNull(commune) ? commune.COMMUNE_NAME : null;
                }
                if (!String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MAHUYEN_CU_TRU))
                {
                    SDA_DISTRICT district = SdaCFG.DISTRICT_DATA.Where(o => o.DISTRICT_CODE == dangky.THONG_TIN_BENH_NHAN.MAHUYEN_CU_TRU && o.IS_ACTIVE == 1 && o.IS_DELETE == 0).FirstOrDefault();
                    hisExamRegisterDkkSDO.DistrictCode = IsNotNull(district) ? district.DISTRICT_CODE : null;
                    hisExamRegisterDkkSDO.DistrictName = IsNotNull(district) ? district.DISTRICT_NAME : null;
                }
                if (!String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MATINH_CUTRU))
                {
                    SDA_PROVINCE province = SdaCFG.PROVINCE_DATA.Where(o => o.PROVINCE_CODE == dangky.THONG_TIN_BENH_NHAN.MATINH_CUTRU && o.IS_ACTIVE == 1 && o.IS_DELETE == 0).FirstOrDefault();
                    hisExamRegisterDkkSDO.ProvinceCode = IsNotNull(province) ? province.PROVINCE_CODE : null;
                    hisExamRegisterDkkSDO.ProvinceName = IsNotNull(province) ? province.PROVINCE_NAME : null;
                }

                hisExamRegisterDkkSDO.Dob = !String.IsNullOrEmpty(dangky.THONG_TIN_BENH_NHAN.NGAY_SINH) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Parse(dangky.THONG_TIN_BENH_NHAN.NGAY_SINH)).Value : 0;
                hisExamRegisterDkkSDO.Email = dangky.THONG_TIN_BENH_NHAN.EMAIL;
                hisExamRegisterDkkSDO.EthnicCode = dangky.THONG_TIN_BENH_NHAN.MA_DANTOC;
                hisExamRegisterDkkSDO.FirstName = dangky.THONG_TIN_BENH_NHAN.TEN_BN;
                hisExamRegisterDkkSDO.GenderCode = IsNotNull(gender) ? gender.GENDER_CODE : null;

                if (hisExamRegisterDkkSDO.Dob.ToString().Length == 4)
                {
                    hisExamRegisterDkkSDO.IsHasNotDayDob = 1;
                }
                hisExamRegisterDkkSDO.LastName = dangky.THONG_TIN_BENH_NHAN.HO_BN;
                hisExamRegisterDkkSDO.MediOrgCode = dangky.THONG_TIN_BENH_NHAN.MA_DKBD;
                hisExamRegisterDkkSDO.LiveCode = !String.IsNullOrWhiteSpace(dangky.THONG_TIN_BENH_NHAN.MA_KHUVUC) ? dangky.THONG_TIN_BENH_NHAN.MA_KHUVUC.Trim().ToUpper() : null;
                hisExamRegisterDkkSDO.PatientId = IsNotNull(patient) ? patient.ID : 0;
                hisExamRegisterDkkSDO.PatientTypeCode = IsNotNull(patientType) ? patientType.PATIENT_TYPE_CODE : null;
                hisExamRegisterDkkSDO.Phone = dangky.THONG_TIN_BENH_NHAN.DIEN_THOAI;

                hisExamRegisterDkkSDO.RelativeName = dangky.THONG_TIN_BENH_NHAN.HO_TEN_NGUOI_NHA;
                hisExamRegisterDkkSDO.RelativeType = dangky.THONG_TIN_BENH_NHAN.QUAN_HE_NGUOI_NHA;
                hisExamRegisterDkkSDO.RelativeAddress = dangky.THONG_TIN_BENH_NHAN.DIA_CHI_NGUOI_NHA;
                hisExamRegisterDkkSDO.RelativePhone = dangky.THONG_TIN_BENH_NHAN.DIEN_THOAI_NGUOI_NHA;
                hisExamRegisterDkkSDO.RelativeCmndNumber = dangky.THONG_TIN_BENH_NHAN.CCCD_NGUOI_NHA;

                hisExamRegisterDkkSDO.Weight = dangky.THONG_TIN_BENH_NHAN.CS_CAN_NANG;
                hisExamRegisterDkkSDO.Height = dangky.THONG_TIN_BENH_NHAN.CS_CHIEU_CAO;
                hisExamRegisterDkkSDO.Temperature = dangky.THONG_TIN_BENH_NHAN.CS_NHIET_DO;

                long? registerDate = dangky.THONG_TIN_BENH_NHAN.NGAY_VAO.HasValue ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(dangky.THONG_TIN_BENH_NHAN.NGAY_VAO) : null;
                if (registerDate.HasValue)
                {
                    hisExamRegisterDkkSDO.RegisterDate = registerDate.Value;
                }
                hisExamRegisterDkkSDO.RegisterReason = dangky.THONG_TIN_BENH_NHAN.LY_DO_VNT;
                hisExamRegisterDkkSDO.RoomCode = dangky.THONG_TIN_DICH_VU.ID_PHONG_KHAM;
                hisExamRegisterDkkSDO.RequestRoomId = IsNotNull(hisRoom) ? hisRoom.ID : 0;
                hisExamRegisterDkkSDO.ServiceCode = dangky.THONG_TIN_DICH_VU.MA_DICH_VU;
                //Tu thong tin khoa va dich vu lay thong tin phong
                hisExamRegisterDkkSDO.MpsNationalCode = dangky.THONG_TIN_BENH_NHAN.MA_QUOCTICH;
                hisExamRegisterDkkSDO.CareerCode = dangky.THONG_TIN_BENH_NHAN.MA_NGHE_NGHIEP;

                hisExamRegisterDkkSDO.IsPriority = dangky.BN_UU_TIEN.HasValue && dangky.BN_UU_TIEN.Value == 1 ? true : false;
                hisExamRegisterDkkSDO.IsNotRequireFee = dangky.BN_THU_SAU.HasValue && dangky.BN_THU_SAU.Value == 1 ? true : false;
                hisExamRegisterDkkSDO.IsRegisterByApp = dangky.DANG_KY_QUA_APP.HasValue && dangky.DANG_KY_QUA_APP.Value == 1;
                hisExamRegisterDkkSDO.IsChronic = dangky.BN_MAN_TINH.HasValue && dangky.BN_MAN_TINH.Value == 1;
                hisExamRegisterDkkSDO.IsTuberculosis = dangky.BN_LAO.HasValue && dangky.BN_LAO.Value == 1;
                hisExamRegisterDkkSDO.IsHiv = dangky.BN_HIV.HasValue && dangky.BN_HIV.Value == 1;
                hisExamRegisterDkkSDO.IsCapd = dangky.BN_CAPD.HasValue && dangky.BN_CAPD.Value == 1;
                return hisExamRegisterDkkSDO;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }


}
