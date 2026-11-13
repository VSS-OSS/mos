using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisKskDriverCar;
using MOS.MANAGER.HisKskGeneral;
using MOS.MANAGER.HisKskOverEighteen;
using MOS.MANAGER.HisKskOther;
using MOS.MANAGER.HisKskPeriodDriver;
using MOS.MANAGER.HisKskUnderEighteen;
using MOS.MANAGER.HisKskUneiVaty;
using MOS.MANAGER.HisPeriodDriverDity;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReq.Update.Status;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisKskOccupational;
using MOS.MANAGER.HisKskUnderSix;
using MOS.MANAGER.HisKskMental;
using MOS.MANAGER.HisKskProDriver;
using MOS.MANAGER.HisKskSync;
using MOS.MANAGER.CodeGenerator.HisKsk;
using MOS.DAO.StagingObject;

namespace MOS.MANAGER.HisServiceReq.Ksk.KskExecute
{
    class HisServiceReqKskExecuteV2 : BusinessBase
    {
        private HisServiceReqUpdateStart hisServiceReqUpdateStart;
        private HisDhstCreate hisDhstCreate;
        private HisDhstUpdate hisDhstUpdate;
        private HisKskGeneralUpdate hisKskGeneralUpdate;
        private HisKskGeneralCreate hisKskGeneralCreate;
        private HisKskDriverCarUpdate hisKskDriverCarUpdate;
        private HisKskDriverCarCreate hisKskDriverCarCreate;
        private HisKskOverEighteenUpdate hisKskOverEighteenUpdate;
        private HisKskOverEighteenCreate hisKskOverEighteenCreate;
        private HisKskPeriodDriverUpdate hisKskPeriodDriverUpdate;
        private HisKskPeriodDriverCreate hisKskPeriodDriverCreate;
        private HisKskUnderEighteenUpdate hisKskUnderEighteenUpdate;
        private HisKskUnderEighteenCreate hisKskUnderEighteenCreate;
        private HisPeriodDriverDityCreate hisPeriodDriverDityCreate;
        private HisKskUneiVatyCreate hisKskUneiVatyCreate;
        private HisKskOtherUpdate hisKskOtherUpdate;
        private HisKskOtherCreate hisKskOtherCreate;
        private HisKskOccupationalUpdate hisKskOccupationalUpdate;
        private HisKskOccupationalCreate hisKskOccupationalCreate;
        private HisKskUnderSixUpdate hisKskUnderSixUpdate;
        private HisKskUnderSixCreate hisKskUnderSixCreate;
        private HisKskMentalUpdate hisKskMentalUpdate;
        private HisKskMentalCreate hisKskMentalCreate;
        private HisKskProDriverUpdate hisKskProDriverUpdate;
        private HisKskProDriverCreate hisKskProDriverCreate;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisKskSyncCreate hisKskSyncCreate;

        // Loai KSK "Lai xe" theo dinh nghia V_HIS_KSK_SYNC (HIS_KSK_DRIVER / HIS_KSK_PERIOD_DRIVER -> KSK_TYPE_ID = 3)
        private const short KSK_TYPE_ID__DRIVER = 3;

        internal HisServiceReqKskExecuteV2()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqKskExecuteV2(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqUpdateStart = new HisServiceReqUpdateStart(param);
            this.hisDhstCreate = new HisDhstCreate(param);
            this.hisDhstUpdate = new HisDhstUpdate(param);
            this.hisKskGeneralUpdate = new HisKskGeneralUpdate(param);
            this.hisKskGeneralCreate = new HisKskGeneralCreate(param);
            this.hisKskDriverCarUpdate = new HisKskDriverCarUpdate(param);
            this.hisKskDriverCarCreate = new HisKskDriverCarCreate(param);
            this.hisKskOtherUpdate = new HisKskOtherUpdate(param);
            this.hisKskOtherCreate = new HisKskOtherCreate(param);
            this.hisKskOverEighteenUpdate = new HisKskOverEighteenUpdate(param);
            this.hisKskOverEighteenCreate = new HisKskOverEighteenCreate(param);
            this.hisKskPeriodDriverUpdate = new HisKskPeriodDriverUpdate(param);
            this.hisKskPeriodDriverCreate = new HisKskPeriodDriverCreate(param);
            this.hisKskUnderEighteenUpdate = new HisKskUnderEighteenUpdate(param);
            this.hisKskUnderEighteenCreate = new HisKskUnderEighteenCreate(param);
            this.hisPeriodDriverDityCreate = new HisPeriodDriverDityCreate(param);
            this.hisKskUneiVatyCreate = new HisKskUneiVatyCreate(param);
            this.hisKskOccupationalUpdate = new HisKskOccupationalUpdate(param);
            this.hisKskOccupationalCreate = new HisKskOccupationalCreate(param);
            this.hisKskUnderSixUpdate = new HisKskUnderSixUpdate(param);
            this.hisKskUnderSixCreate = new HisKskUnderSixCreate(param);
            this.hisKskMentalUpdate = new HisKskMentalUpdate(param);
            this.hisKskMentalCreate = new HisKskMentalCreate(param);
            this.hisKskProDriverUpdate = new HisKskProDriverUpdate(param);
            this.hisKskProDriverCreate = new HisKskProDriverCreate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisKskSyncCreate = new HisKskSyncCreate(param);
        }

        public bool Run(HisServiceReqKskExecuteV2SDO data, ref KskExecuteResultV2SDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_SERVICE_REQ serviceReq = null;
                WorkPlaceSDO workPlace = null;

                HisServiceReqKskExecuteCheck checker = new HisServiceReqKskExecuteCheck(param);
                HisServiceReqCheck reqCheck = new HisServiceReqCheck(param);

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyBusinessDataV2(data);
                valid = valid && reqCheck.VerifyId(data.ServiceReqId, ref serviceReq);
                valid = valid && checker.VerifyServiceReq(serviceReq);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                if (valid)
                {
                    HIS_KSK_OTHER kskOther = null;
                    HIS_KSK_GENERAL kskGeneral = null;
                    HIS_KSK_DRIVER_CAR kskDriverCar = null;
                    HIS_KSK_OVER_EIGHTEEN kskOverEighteen = null;
                    HIS_KSK_PERIOD_DRIVER kskPeriodDriver = null;
                    HIS_KSK_UNDER_EIGHTEEN kskUnderEighteen = null;
                    HIS_KSK_OCCUPATIONAL kskOccupational = null;
                    HIS_KSK_UNDER_SIX kskUnderSix = null;
                    HIS_KSK_MENTAL kskMental = null;
                    HIS_KSK_PRO_DRIVER kskProDriver = null;
                    if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                    {
                        HIS_SERVICE_REQ serviceReqRaw = null;
                        hisServiceReqUpdateStart.Start(serviceReq, false, ref serviceReqRaw, null, null);
                    }

                    // Moc thoi gian cap so thu tu KSK = thoi gian VAO VIEN cua ho so dieu tri
                    // (khong dung thoi gian he thong) -> so dem/reset theo nam vao vien.
                    long? kskCodeTime = this.GetTreatmentInTime(serviceReq);

                    ProcessKskOther(data.HisKskOther, serviceReq, kskCodeTime, ref kskOther);
                    ProcessKskDriverCar(data.HisKskDriverCar, serviceReq, ref kskDriverCar);

                    // QD-BYT 2026: gan loai KSK (client gui top-level) vao ban ghi HIS_KSK_GENERAL truoc khi luu,
                    // de V_HIS_KSK_SYNC phan loai dung va dong HIS_KSK_SYNC JOIN duoc theo (KSK_TYPE_ID, KSK_RECORD_ID).
                    // Loai 3 (lai xe) khong nam o HIS_KSK_GENERAL nen bo qua.
                    if (data.KskTypeId.HasValue && data.KskTypeId.Value != KSK_TYPE_ID__DRIVER
                        && data.KskGeneral != null && data.KskGeneral.HisKskGeneral != null)
                    {
                        data.KskGeneral.HisKskGeneral.KSK_TYPE_ID = data.KskTypeId.Value;
                    }

                    ProcessKskGeneral(data.KskGeneral, serviceReq, workPlace, ref kskGeneral);
                    ProcessKskOverEighteen(data.KskOverEighteen, serviceReq, workPlace, kskCodeTime, ref kskOverEighteen);
                    ProcessKskPeriodDriver(data.KskPeriodDriver, serviceReq, workPlace, ref kskPeriodDriver);
                    ProcessKskUnderEighteen(data.KskUnderEighteen, serviceReq, workPlace, kskCodeTime, ref kskUnderEighteen);
                    ProcessKskUnderSix(data.KskUnderSix, serviceReq, workPlace, kskCodeTime, ref kskUnderSix);
                    ProcessKskMental(data.KskMental, serviceReq, workPlace, kskCodeTime, ref kskMental);
                    ProcessKskProDriver(data.KskProDriver, serviceReq, workPlace, kskCodeTime, ref kskProDriver);

                    ProcessKskOccupational(data, serviceReq, workPlace, ref kskOccupational);

                    ProcessHospitalizationReason(data, serviceReq);

                    // Tao san dong HIS_KSK_SYNC trang thai "Chua dong bo" (=1) sau khi da co ban ghi ket luan.
                    ProcessKskSync(data, serviceReq, kskGeneral, kskPeriodDriver);

                    resultData = new KskExecuteResultV2SDO();
                    resultData.HisKskGeneral = kskGeneral;
                    resultData.HisKskDriverCar = kskDriverCar;
                    resultData.HisKskOverEighteen = kskOverEighteen;
                    resultData.HisKskPeriodDriver = kskPeriodDriver;
                    resultData.HisKskUnderEighteen = kskUnderEighteen;
                    resultData.HisKskOther = kskOther;
                    resultData.KskOccupational = kskOccupational;
                    resultData.KskUnderSix = kskUnderSix;
                    resultData.KskMental = kskMental;
                    resultData.KskProDriver = kskProDriver;

                    resultData.HisServiceReq = new HisServiceReqGet().GetViewById(serviceReq.ID);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Lay thoi gian VAO VIEN (HIS_TREATMENT.IN_TIME) cua ho so dieu tri chua y lenh KSK.
        /// Dung lam moc cap so thu tu KSK (reset theo nam vao vien) thay cho thoi gian he thong.
        /// Khong lay duoc -> tra null, package se lay nam theo SYSDATE.
        /// </summary>
        private long? GetTreatmentInTime(HIS_SERVICE_REQ serviceReq)
        {
            long? result = null;
            try
            {
                HIS_TREATMENT treatment = new MOS.MANAGER.HisTreatment.HisTreatmentGet().GetById(serviceReq.TREATMENT_ID);
                if (treatment != null && treatment.IN_TIME > 0)
                {
                    result = treatment.IN_TIME;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private void ProcessKskUnderSix(KskUnderSix2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, long? kskCodeTime, ref HIS_KSK_UNDER_SIX kskUnderSix)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskUnderSix))
            {
                this.ProcessDhst(data.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                data.HisKskUnderSix.SERVICE_REQ_ID = serviceReq.ID;
                data.HisKskUnderSix.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                data.HisKskUnderSix.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                if (data.HisDhst != null)
                {
                    data.HisKskUnderSix.DHST_ID = data.HisDhst.ID;
                }

                List<HIS_KSK_UNDER_SIX> kskUnderSixs = new HisKskUnderSixGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskUnderSixs))
                {
                    data.HisKskUnderSix.ID = kskUnderSixs.First().ID;
                    // So thu tu KSK: giu ma cu neu da co, chua co thi sinh (update cung sinh)
                    if (!string.IsNullOrWhiteSpace(kskUnderSixs.First().KSK_UNDER_SIX_CODE))
                        data.HisKskUnderSix.KSK_UNDER_SIX_CODE = kskUnderSixs.First().KSK_UNDER_SIX_CODE;
                    else if (string.IsNullOrWhiteSpace(data.HisKskUnderSix.KSK_UNDER_SIX_CODE))
                        data.HisKskUnderSix.KSK_UNDER_SIX_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_UNDER_SIX, kskCodeTime);

                    //Xoa du lieu cu
                    if (!new HisKskUneiVatyTruncate().TruncateByKskUnderEighteenId(kskUnderSixs.First().ID))
                    {
                        throw new Exception("Xoa du lieu cu that bai");
                    }

                    if (!this.hisKskUnderSixUpdate.Update(data.HisKskUnderSix))
                    {
                        throw new Exception("hisKskUnderEighteenUpdate Ket thuc nghiep vu");
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(data.HisKskUnderSix.KSK_UNDER_SIX_CODE))
                    {
                        data.HisKskUnderSix.KSK_UNDER_SIX_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_UNDER_SIX, kskCodeTime);
                    }
                    if (!this.hisKskUnderSixCreate.Create(data.HisKskUnderSix))
                    {
                        throw new Exception("hisKskUnderEighteenCreate Ket thuc nghiep vu");
                    }
                }

                kskUnderSix = data.HisKskUnderSix;
            }
        }

        /// <summary>
        /// Tab "Ksk tam than" (Mau 04, TT 25/2026/TT-BYT) -> HIS_KSK_MENTAL, 1 y lenh - 1 ban ghi.
        /// Chi chay khi client gui nhanh KskMental (client cu khong gui -> bo qua, khong phat sinh truy van).
        /// Ket luan (bac si kham, ngay ket luan) di qua nhanh KskGeneral nhu cac tab khac.
        /// Khong tao HIS_KSK_SYNC: Mau 04 khong thuoc danh muc loai mau QD 1551.
        /// </summary>
        private void ProcessKskMental(KskMental2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, long? kskCodeTime, ref HIS_KSK_MENTAL kskMental)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskMental))
            {
                this.ProcessDhst(data.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                data.HisKskMental.SERVICE_REQ_ID = serviceReq.ID;
                data.HisKskMental.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                data.HisKskMental.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                if (data.HisDhst != null)
                {
                    data.HisKskMental.DHST_ID = data.HisDhst.ID;
                }

                List<HIS_KSK_MENTAL> kskMentals = new HisKskMentalGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskMentals))
                {
                    HIS_KSK_MENTAL old = kskMentals.First();
                    data.HisKskMental.ID = old.ID;
                    // So giay: giu so cu neu da co, chua co thi sinh
                    if (!string.IsNullOrWhiteSpace(old.KSK_MENTAL_CODE))
                        data.HisKskMental.KSK_MENTAL_CODE = old.KSK_MENTAL_CODE;
                    else if (string.IsNullOrWhiteSpace(data.HisKskMental.KSK_MENTAL_CODE))
                        data.HisKskMental.KSK_MENTAL_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_MENTAL, kskCodeTime);

                    if (!this.hisKskMentalUpdate.Update(data.HisKskMental))
                    {
                        throw new Exception("hisKskMentalUpdate Ket thuc nghiep vu");
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(data.HisKskMental.KSK_MENTAL_CODE))
                    {
                        data.HisKskMental.KSK_MENTAL_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_MENTAL, kskCodeTime);
                    }
                    if (!this.hisKskMentalCreate.Create(data.HisKskMental))
                    {
                        throw new Exception("hisKskMentalCreate Ket thuc nghiep vu");
                    }
                }

                kskMental = data.HisKskMental;
            }
        }

        /// <summary>
        /// Tab "Ksk dinh ky lai xe o to" (Mau 06, TT 25/2026/TT-BYT) -> HIS_KSK_PRO_DRIVER, 1 y lenh - 1 ban ghi.
        /// Chi chay khi client gui nhanh KskProDriver (client cu khong gui -> bo qua, khong phat sinh truy van).
        /// 21 cau tien su ban than -> HIS_PERIOD_DRIVER_DITY theo KSK_PRO_DRIVER_ID: xoa het roi tao lai
        /// (cung cach tab "Ksk lai xe"). Ket luan (nguoi ket luan, ngay ket luan) di qua nhanh KskGeneral.
        /// Khong tao HIS_KSK_SYNC: cong lien thong chua co mau phieu tuong ung Mau 06.
        /// </summary>
        private void ProcessKskProDriver(KskProDriver2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, long? kskCodeTime, ref HIS_KSK_PRO_DRIVER kskProDriver)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskProDriver))
            {
                this.ProcessDhst(data.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                data.HisKskProDriver.SERVICE_REQ_ID = serviceReq.ID;
                data.HisKskProDriver.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                data.HisKskProDriver.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                if (data.HisDhst != null)
                {
                    data.HisKskProDriver.DHST_ID = data.HisDhst.ID;
                }

                // Bang dung chung Mau 5 (TT 36/2024, KSK_FORM_TYPE = 5) va Mau 6 (KSK_FORM_TYPE = 6 hoac NULL):
                // moi y lenh co toi da 1 ban ghi cho moi loai mau.
                short formType = GetKskProDriverFormType(data.HisKskProDriver);
                List<HIS_KSK_PRO_DRIVER> kskProDrivers = new HisKskProDriverGet().GetByServiceReqId(serviceReq.ID);
                HIS_KSK_PRO_DRIVER old = IsNotNullOrEmpty(kskProDrivers)
                    ? kskProDrivers.FirstOrDefault(o => GetKskProDriverFormType(o) == formType)
                    : null;
                if (old != null)
                {
                    data.HisKskProDriver.ID = old.ID;
                    // So giay: giu so cu neu da co, chua co thi sinh
                    if (!string.IsNullOrWhiteSpace(old.KSK_PRO_DRIVER_CODE))
                        data.HisKskProDriver.KSK_PRO_DRIVER_CODE = old.KSK_PRO_DRIVER_CODE;
                    else if (string.IsNullOrWhiteSpace(data.HisKskProDriver.KSK_PRO_DRIVER_CODE))
                        data.HisKskProDriver.KSK_PRO_DRIVER_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_PRO_DRIVER, kskCodeTime);

                    //Xoa cau tra loi tien su cu cua giay
                    if (!new HisPeriodDriverDityTruncate().TruncateByKskProDriverId(old.ID))
                    {
                        throw new Exception("Xoa du lieu tien su cu (Mau 06) that bai");
                    }

                    if (!this.hisKskProDriverUpdate.Update(data.HisKskProDriver))
                    {
                        throw new Exception("hisKskProDriverUpdate Ket thuc nghiep vu");
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(data.HisKskProDriver.KSK_PRO_DRIVER_CODE))
                    {
                        data.HisKskProDriver.KSK_PRO_DRIVER_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_PRO_DRIVER, kskCodeTime);
                    }
                    if (!this.hisKskProDriverCreate.Create(data.HisKskProDriver))
                    {
                        throw new Exception("hisKskProDriverCreate Ket thuc nghiep vu");
                    }
                }

                if (IsNotNullOrEmpty(data.HisPeriodDriverDitys))
                {
                    long kskProDriverId = data.HisKskProDriver.ID;
                    // Reset ID va lien ket cu (de phong client gui len) — chi gan vao giay Mau 06 nay.
                    data.HisPeriodDriverDitys.ForEach(o =>
                    {
                        o.ID = 0;
                        o.KSK_PRO_DRIVER_ID = kskProDriverId;
                        o.KSK_PERIOD_DRIVER_ID = null;
                        o.KSK_OVER_EIGHTEEN_ID = null;
                    });
                    if (!this.hisPeriodDriverDityCreate.CreateList(data.HisPeriodDriverDitys))
                    {
                        throw new Exception("hisPeriodDriverDityCreate (Mau 06) Ket thuc nghiep vu");
                    }
                }

                kskProDriver = data.HisKskProDriver;
            }
        }

        /// <summary>Loai mau giay cua ban ghi HIS_KSK_PRO_DRIVER: 5 = Mau 5; con lai (6 hoac NULL) = Mau 6.</summary>
        private static short GetKskProDriverFormType(HIS_KSK_PRO_DRIVER d)
        {
            return (d != null && d.KSK_FORM_TYPE == 5) ? (short)5 : (short)6;
        }

        private void ProcessKskOccupational(HisServiceReqKskExecuteV2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, ref HIS_KSK_OCCUPATIONAL kskOccupational)
        {
            if (IsNotNull(data.KskOccupationalV2))
            {
                this.ProcessDhst(data.KskOccupationalV2.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                List<HIS_KSK_OCCUPATIONAL> KskOccupationals = new HisKskOccupationalGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(KskOccupationals))
                {
                    HIS_KSK_OCCUPATIONAL update = KskOccupationals.FirstOrDefault();
                    data.KskOccupationalV2.HisKskOccupational.ID = update.ID;
                    data.KskOccupationalV2.HisKskOccupational.SERVICE_REQ_ID = serviceReq.ID;

                    if (data.KskOccupationalV2.HisDhst != null)
                    {
                        data.KskOccupationalV2.HisKskOccupational.DHST_ID = data.KskOccupationalV2.HisDhst.ID;
                    }

                    if (!this.hisKskOccupationalUpdate.Update(data.KskOccupationalV2.HisKskOccupational))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }

                    kskOccupational = data.KskOccupationalV2.HisKskOccupational;
                }
                else
                {
                    data.KskOccupationalV2.HisKskOccupational.SERVICE_REQ_ID = serviceReq.ID;
                    if (data.KskOccupationalV2.HisDhst != null)
                    {
                        data.KskOccupationalV2.HisKskOccupational.DHST_ID = data.KskOccupationalV2.HisDhst.ID;
                    }

                    if (!this.hisKskOccupationalCreate.Create(data.KskOccupationalV2.HisKskOccupational))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }

                    kskOccupational = data.KskOccupationalV2.HisKskOccupational;
                }
            }
        }

        private void ProcessKskOther(HIS_KSK_OTHER data, HIS_SERVICE_REQ serviceReq, long? kskCodeTime, ref HIS_KSK_OTHER kskOther)
        {
            if (IsNotNull(data))
            {
                data.SERVICE_REQ_ID = serviceReq.ID;
                data.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                data.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                List<HIS_KSK_OTHER> kskOthers = new HisKskOtherGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskOthers))
                {
                    data.ID = kskOthers.First().ID;
                    // So thu tu KSK: giu ma cu neu da co, chua co thi sinh (update cung sinh)
                    if (!string.IsNullOrWhiteSpace(kskOthers.First().KSK_OTHER_CODE))
                        data.KSK_OTHER_CODE = kskOthers.First().KSK_OTHER_CODE;
                    else if (string.IsNullOrWhiteSpace(data.KSK_OTHER_CODE))
                        data.KSK_OTHER_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_OTHER, kskCodeTime);
                    if (!this.hisKskOtherUpdate.Update(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(data.KSK_OTHER_CODE))
                    {
                        data.KSK_OTHER_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_OTHER, kskCodeTime);
                    }
                    if (!this.hisKskOtherCreate.Create(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }

                kskOther = data;
            }
        }

        private void ProcessKskDriverCar(HIS_KSK_DRIVER_CAR data, HIS_SERVICE_REQ serviceReq, ref HIS_KSK_DRIVER_CAR kskDriverCar)
        {
            if (IsNotNull(data))
            {
                data.SERVICE_REQ_ID = serviceReq.ID;
                data.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                data.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                List<HIS_KSK_DRIVER_CAR> kskDriverCars = new HisKskDriverCarGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskDriverCars))
                {
                    data.ID = kskDriverCars.First().ID;
                    if (!this.hisKskDriverCarUpdate.Update(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
                else if (!this.hisKskDriverCarCreate.Create(data))
                {
                    throw new Exception("Ket thuc nghiep vu");
                }

                kskDriverCar = data;
            }
        }

        private void ProcessKskOverEighteen(KskOverEighteenV2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, long? kskCodeTime, ref HIS_KSK_OVER_EIGHTEEN kskOverEighteen)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskOverEighteen))
            {
                this.ProcessDhst(data.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                data.HisKskOverEighteen.SERVICE_REQ_ID = serviceReq.ID;
                data.HisKskOverEighteen.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;
                data.HisKskOverEighteen.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;

                if (data.HisDhst != null)
                {
                    data.HisKskOverEighteen.DHST_ID = data.HisDhst.ID;
                }

                if (IsNotNullOrEmpty(data.HisPeriodDriverDitys))
                {
                    data.HisPeriodDriverDitys.ForEach(o => o.KSK_OVER_EIGHTEEN_ID = 0);//reset ID (de phong client gui len ID dan den loi)
                    data.HisKskOverEighteen.HIS_PERIOD_DRIVER_DITY = data.HisPeriodDriverDitys;
                }
                List<HIS_KSK_OVER_EIGHTEEN> kskOverEighteens = new HisKskOverEighteenGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskOverEighteens))
                {
                    data.HisKskOverEighteen.ID = kskOverEighteens.First().ID;
                    // So thu tu KSK: giu ma cu neu da co, chua co thi sinh (update cung sinh)
                    if (!string.IsNullOrWhiteSpace(kskOverEighteens.First().KSK_OVER_EIGHTEEN_CODE))
                        data.HisKskOverEighteen.KSK_OVER_EIGHTEEN_CODE = kskOverEighteens.First().KSK_OVER_EIGHTEEN_CODE;
                    else if (string.IsNullOrWhiteSpace(data.HisKskOverEighteen.KSK_OVER_EIGHTEEN_CODE))
                        data.HisKskOverEighteen.KSK_OVER_EIGHTEEN_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_OVER_EIGHTEEN, kskCodeTime);
                    data.HisKskOverEighteen.HIS_PERIOD_DRIVER_DITY = null;

                    //Xoa du lieu cu
                    if (!new HisPeriodDriverDityTruncate().TruncateByKskOverEighteenId(kskOverEighteens.First().ID))
                    {
                        throw new Exception("Xoa du lieu cu that bai");
                    }
                    if (!this.hisKskOverEighteenUpdate.Update(data.HisKskOverEighteen))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                    if (IsNotNullOrEmpty(data.HisPeriodDriverDitys))
                    {
                        data.HisPeriodDriverDitys.ForEach(o => o.KSK_OVER_EIGHTEEN_ID = kskOverEighteens.First().ID);
                        if (!this.hisPeriodDriverDityCreate.CreateList(data.HisPeriodDriverDitys))
                        {
                            throw new Exception("hisPeriodDriverDityCreate Ket thuc nghiep vu");
                        }
                    }
                }
                else
                {
                    // Sinh so thu tu KSK (7 so, reset theo nam) khi TAO MOI - giu nguyen khi Update
                    if (string.IsNullOrWhiteSpace(data.HisKskOverEighteen.KSK_OVER_EIGHTEEN_CODE))
                    {
                        data.HisKskOverEighteen.KSK_OVER_EIGHTEEN_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_OVER_EIGHTEEN, kskCodeTime);
                    }
                    if (!this.hisKskOverEighteenCreate.Create(data.HisKskOverEighteen))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }

                kskOverEighteen = data.HisKskOverEighteen;
            }
        }

        private void ProcessKskPeriodDriver(KskPeriodDriverV2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, ref HIS_KSK_PERIOD_DRIVER kskPeriodDriver)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskPeriodDriver))
            {
                data.HisKskPeriodDriver.SERVICE_REQ_ID = serviceReq.ID;
                data.HisKskPeriodDriver.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;
                data.HisKskPeriodDriver.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;

                if (IsNotNullOrEmpty(data.HisPeriodDriverDitys))
                {
                    data.HisPeriodDriverDitys.ForEach(o => o.KSK_PERIOD_DRIVER_ID = 0);//reset ID (de phong client gui len ID dan den loi)
                    data.HisKskPeriodDriver.HIS_PERIOD_DRIVER_DITY = data.HisPeriodDriverDitys;
                }

                List<HIS_KSK_PERIOD_DRIVER> kskPeriodDrivers = new HisKskPeriodDriverGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskPeriodDrivers))
                {
                    data.HisKskPeriodDriver.ID = kskPeriodDrivers.First().ID;
                    data.HisKskPeriodDriver.HIS_PERIOD_DRIVER_DITY = null;

                    //Xoa du lieu cu
                    if (!new HisPeriodDriverDityTruncate().TruncateByKskPeriodDriverId(kskPeriodDrivers.First().ID))
                    {
                        throw new Exception("Xoa du lieu cu that bai");
                    }

                    if (!this.hisKskPeriodDriverUpdate.Update(data.HisKskPeriodDriver))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }

                    if (IsNotNullOrEmpty(data.HisPeriodDriverDitys))
                    {
                        data.HisPeriodDriverDitys.ForEach(o => o.KSK_PERIOD_DRIVER_ID = kskPeriodDrivers.First().ID);
                        if (!this.hisPeriodDriverDityCreate.CreateList(data.HisPeriodDriverDitys))
                        {
                            throw new Exception("hisPeriodDriverDityCreate Ket thuc nghiep vu");
                        }
                    }
                }
                else if (!this.hisKskPeriodDriverCreate.Create(data.HisKskPeriodDriver))
                {
                    throw new Exception("hisKskPeriodDriverCreate Ket thuc nghiep vu");
                }

                kskPeriodDriver = new HisKskPeriodDriverGet().GetById(data.HisKskPeriodDriver.ID);
            }
        }

        private void ProcessKskUnderEighteen(KskUnderEighteenV2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, long? kskCodeTime, ref HIS_KSK_UNDER_EIGHTEEN kskUnderEighteen)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskUnderEighteen))
            {
                this.ProcessDhst(data.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                data.HisKskUnderEighteen.SERVICE_REQ_ID = serviceReq.ID;
                data.HisKskUnderEighteen.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                data.HisKskUnderEighteen.TDL_PATIENT_ID = serviceReq.TDL_PATIENT_ID;

                if (data.HisDhst != null)
                {
                    data.HisKskUnderEighteen.DHST_ID = data.HisDhst.ID;
                }

                if (IsNotNullOrEmpty(data.HisKskUneiVatys))
                {
                    data.HisKskUneiVatys.ForEach(o => o.KSK_UNDER_EIGHTEEN_ID = 0);//reset ID (de phong client gui len ID dan den loi)
                    data.HisKskUnderEighteen.HIS_KSK_UNEI_VATY = data.HisKskUneiVatys;
                }

                List<HIS_KSK_UNDER_EIGHTEEN> kskUnderEighteens = new HisKskUnderEighteenGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskUnderEighteens))
                {
                    data.HisKskUnderEighteen.ID = kskUnderEighteens.First().ID;
                    // So thu tu KSK: giu ma cu neu da co, chua co thi sinh (update cung sinh)
                    if (!string.IsNullOrWhiteSpace(kskUnderEighteens.First().KSK_UNDER_EIGHTEEN_CODE))
                        data.HisKskUnderEighteen.KSK_UNDER_EIGHTEEN_CODE = kskUnderEighteens.First().KSK_UNDER_EIGHTEEN_CODE;
                    else if (string.IsNullOrWhiteSpace(data.HisKskUnderEighteen.KSK_UNDER_EIGHTEEN_CODE))
                        data.HisKskUnderEighteen.KSK_UNDER_EIGHTEEN_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_UNDER_EIGHTEEN, kskCodeTime);
                    data.HisKskUnderEighteen.HIS_KSK_UNEI_VATY = null;

                    //Xoa du lieu cu
                    if (!new HisKskUneiVatyTruncate().TruncateByKskUnderEighteenId(kskUnderEighteens.First().ID))
                    {
                        throw new Exception("Xoa du lieu cu that bai");
                    }

                    if (!this.hisKskUnderEighteenUpdate.Update(data.HisKskUnderEighteen))
                    {
                        throw new Exception("hisKskUnderEighteenUpdate Ket thuc nghiep vu");
                    }


                    if (IsNotNullOrEmpty(data.HisKskUneiVatys))
                    {
                        data.HisKskUneiVatys.ForEach(o => o.KSK_UNDER_EIGHTEEN_ID = kskUnderEighteens.First().ID);
                        if (!this.hisKskUneiVatyCreate.CreateList(data.HisKskUneiVatys))
                        {
                            throw new Exception("hisKskUneiVatyCreate Ket thuc nghiep vu");
                        }
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(data.HisKskUnderEighteen.KSK_UNDER_EIGHTEEN_CODE))
                    {
                        data.HisKskUnderEighteen.KSK_UNDER_EIGHTEEN_CODE = KskCodeGenerator.GetNext(KskCodeGenerator.TYPE_UNDER_EIGHTEEN, kskCodeTime);
                    }
                    if (!this.hisKskUnderEighteenCreate.Create(data.HisKskUnderEighteen))
                    {
                        throw new Exception("hisKskUnderEighteenCreate Ket thuc nghiep vu");
                    }
                }

                kskUnderEighteen = data.HisKskUnderEighteen;
            }
        }

        private void ProcessKskGeneral(KskGeneralV2SDO data, HIS_SERVICE_REQ serviceReq, WorkPlaceSDO workPlace, ref HIS_KSK_GENERAL kskGeneral)
        {
            if (IsNotNull(data) && IsNotNull(data.HisKskGeneral))
            {
                this.ProcessDhst(data.HisDhst, serviceReq.TREATMENT_ID, workPlace);

                data.HisKskGeneral.SERVICE_REQ_ID = serviceReq.ID;

                if (data.HisDhst != null)
                {
                    data.HisKskGeneral.DHST_ID = data.HisDhst.ID;
                }

                List<HIS_KSK_GENERAL> kskGenerals = new HisKskGeneralGet().GetByServiceReqId(serviceReq.ID);
                if (IsNotNullOrEmpty(kskGenerals))
                {
                    data.HisKskGeneral.ID = kskGenerals.First().ID;
                    if (!this.hisKskGeneralUpdate.Update(data.HisKskGeneral))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
                else if (!this.hisKskGeneralCreate.Create(data.HisKskGeneral))
                {
                    throw new Exception("Ket thuc nghiep vu");
                }

                kskGeneral = data.HisKskGeneral;
            }
        }

        /// <summary>
        /// Cap nhat HIS_SERVICE_REQ.HOSPITALIZATION_REASON = LyDoKham cho record co ID = ServiceReqId.
        /// Chi cap nhat khi LyDoKham != null; neu null thi giu nguyen gia tri hien co.
        /// </summary>
        private void ProcessHospitalizationReason(HisServiceReqKskExecuteV2SDO data, HIS_SERVICE_REQ serviceReq)
        {
            if (data.HospitalizationReason != null)
            {
                HIS_SERVICE_REQ before = Mapper.Map<HIS_SERVICE_REQ>(serviceReq);
                serviceReq.HOSPITALIZATION_REASON = data.HospitalizationReason;
                if (!this.hisServiceReqUpdate.Update(serviceReq, before, false))
                {
                    throw new Exception("Cap nhat HOSPITALIZATION_REASON that bai. Ket thuc nghiep vu");
                }
            }
        }

        /// <summary>
        /// Tao san 1 dong HIS_KSK_SYNC trang thai "Chua dong bo" (SYNC_RESULT_TYPE=1) khi ket luan KSK,
        /// de ho so hien dung khi FE loc theo trang thai dong bo (chua co dong sync -> view tra null, khong khop filter =1).
        /// - Chi tao khi client gui KskTypeId.
        /// - KSK_RECORD_ID lay theo dinh nghia V_HIS_KSK_SYNC: loai 3 (lai xe) -> HIS_KSK_PERIOD_DRIVER;
        ///   con lai (1,2,6-17) -> HIS_KSK_GENERAL.
        /// - Neu da co dong (KSK_TYPE_ID, KSK_RECORD_ID) thi GIU NGUYEN (khong ghi de trang thai da day).
        /// Backend KHONG goi cong - chi tao trang thai chua dong bo.
        /// </summary>
        private void ProcessKskSync(HisServiceReqKskExecuteV2SDO data, HIS_SERVICE_REQ serviceReq,
            HIS_KSK_GENERAL kskGeneral, HIS_KSK_PERIOD_DRIVER kskPeriodDriver)
        {
            // Nhom tong quat (1,2,6-17) -> HIS_KSK_GENERAL. Loai lay tu chinh ban ghi (client gui trong
            // KskGeneral.HisKskGeneral.KSK_TYPE_ID, vd 2 = Nguoi >=18); fallback ve KskTypeId top-level neu ban ghi chua gan.
            if (kskGeneral != null && kskGeneral.ID > 0)
            {
                short? kskTypeId = (kskGeneral.KSK_TYPE_ID.HasValue && kskGeneral.KSK_TYPE_ID.Value > 0)
                    ? kskGeneral.KSK_TYPE_ID
                    : data.KskTypeId;
                if (kskTypeId.HasValue && kskTypeId.Value > 0 && kskTypeId.Value != KSK_TYPE_ID__DRIVER)
                {
                    EnsureNotSyncedRecord(kskTypeId.Value, kskGeneral.ID, serviceReq);
                }
                else
                {
                    // Khong xac dinh duoc loai -> khong tao (tranh dong sync khong JOIN duoc voi view: view doc theo G.KSK_TYPE_ID).
                    LogSystem.Warn(string.Format(
                        "ProcessKskSync: HIS_KSK_GENERAL ID={0} chua gan KSK_TYPE_ID hop le -> bo qua tao HIS_KSK_SYNC (ServiceReqId={1})",
                        kskGeneral.ID, serviceReq.ID));
                }
            }

            // Lai xe (loai 3) -> HIS_KSK_PERIOD_DRIVER
            if (kskPeriodDriver != null && kskPeriodDriver.ID > 0)
            {
                EnsureNotSyncedRecord(KSK_TYPE_ID__DRIVER, kskPeriodDriver.ID, serviceReq);
            }
        }

        /// <summary>
        /// Upsert theo huong "tao neu chua co": neu chua co dong HIS_KSK_SYNC active theo (KSK_TYPE_ID, KSK_RECORD_ID)
        /// thi tao moi trang thai "Chua dong bo" (=1); neu da co thi GIU NGUYEN (khong ghi de trang thai da day).
        /// </summary>
        private void EnsureNotSyncedRecord(short kskTypeId, long kskRecordId, HIS_SERVICE_REQ serviceReq)
        {
            if (ExistsKskSync(kskTypeId, kskRecordId))
            {
                return;
            }

            HIS_KSK_SYNC syncData = new HIS_KSK_SYNC();
            syncData.KSK_TYPE_ID = kskTypeId;
            syncData.KSK_RECORD_ID = kskRecordId;
            syncData.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
            syncData.TDL_SERVICE_REQ_ID = serviceReq.ID;
            syncData.SYNC_RESULT_TYPE = HisKskSyncManager.SYNC_RESULT__NOT_SYNCED; // 1: Chua dong bo
            syncData.IS_ACTIVE = 1;
            syncData.IS_DELETE = 0;

            if (!this.hisKskSyncCreate.Create(syncData))
            {
                throw new Exception("Tao HIS_KSK_SYNC that bai. Ket thuc nghiep vu");
            }
        }

        /// <summary>Kiem tra da ton tai dong HIS_KSK_SYNC dang active theo (KSK_TYPE_ID, KSK_RECORD_ID).</summary>
        private bool ExistsKskSync(short kskTypeId, long kskRecordId)
        {
            HisKskSyncSO so = new HisKskSyncSO();
            so.listHisKskSyncExpression.Add(o => o.KSK_TYPE_ID == kskTypeId && o.KSK_RECORD_ID == kskRecordId && o.IS_ACTIVE == 1);
            List<HIS_KSK_SYNC> list = DAOWorker.HisKskSyncDAO.Get(so, param);
            return list != null && list.Count > 0;
        }

        private void ProcessDhst(HIS_DHST data, long treatmentId, WorkPlaceSDO workPlace)
        {
            if (data != null)
            {
                data.TREATMENT_ID = treatmentId;
                data.EXECUTE_ROOM_ID = workPlace.RoomId;
                data.EXECUTE_DEPARTMENT_ID = workPlace.DepartmentId;
                data.EXECUTE_LOGINNAME = !String.IsNullOrWhiteSpace(data.EXECUTE_LOGINNAME) ? data.EXECUTE_LOGINNAME : Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                data.EXECUTE_USERNAME = !String.IsNullOrWhiteSpace(data.EXECUTE_USERNAME) ? data.EXECUTE_USERNAME : Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();

                if (data.ID > 0)
                {
                    if (!this.hisDhstUpdate.Update(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
                else
                {
                    if (!this.hisDhstCreate.Create(data))
                    {
                        throw new Exception("Ket thuc nghiep vu");
                    }
                }
            }
        }

        private void Rollback()
        {
            try
            {
                hisDhstCreate.RollbackData();
                hisDhstUpdate.RollbackData();
                hisKskGeneralUpdate.RollbackData();
                hisKskGeneralCreate.RollbackData();
                hisKskDriverCarUpdate.RollbackData();
                hisKskDriverCarCreate.RollbackData();
                hisKskOverEighteenUpdate.RollbackData();
                hisKskOverEighteenCreate.RollbackData();
                hisKskPeriodDriverUpdate.RollbackData();
                hisKskPeriodDriverCreate.RollbackData();
                hisKskUnderEighteenUpdate.RollbackData();
                hisKskUnderEighteenCreate.RollbackData();
                hisKskMentalUpdate.RollbackData();
                hisKskMentalCreate.RollbackData();
                hisKskProDriverUpdate.RollbackData();
                hisKskProDriverCreate.RollbackData();
                hisServiceReqUpdate.RollbackData();
                hisKskSyncCreate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
