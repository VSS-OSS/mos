using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisServiceReq.Exam.Register.Kiosk.Epayment.Deposit;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatment.ReceptionNumOrder;

namespace MOS.MANAGER.HisServiceReq.Exam.Register.Kiosk
{
    /// <summary>
    /// Dang ky kham tren cay kiosk
    /// </summary>
    class HisServiceReqExamRegisterKiosk : BusinessBase
    {
        private HisServiceReqExamRegister hisServiceReqExamRegister;
        private HisDhstCreate hisDhstCreate;

        internal HisServiceReqExamRegisterKiosk()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqExamRegisterKiosk(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqExamRegister = new HisServiceReqExamRegister(param);
            this.hisDhstCreate = new HisDhstCreate(param);
        }

        /// <summary>
        /// Dang ky kham tren cay kiosk
        /// </summary>
        /// <param name="tdo"></param>
        /// <param name="resultData"></param>
        /// <returns></returns>
        internal bool Run(HisExamRegisterKioskSDO tdo, ref HisServiceReqExamRegisterResultSDO resultData)
        {
            bool result = false;
            try
            {
                HisServiceReqExamRegisterSDO registerSdo = new DataPreparer(param).ToRegisterKioskSdo(tdo);
                HIS_TREATMENT treatment = null;
                WorkPlaceSDO workPlace = null;
                //Kiem tuoi dat truoc cac kiem tra khac cua ki-ot
                result = new KioskUnderAgeChecker(param).IsAllowRegister(tdo, registerSdo);
                result = result && this.hisServiceReqExamRegister.Create(registerSdo, false, true, ref resultData, ref treatment, ref workPlace);

                //Luu chieu cao/can nang vao HIS_DHST neu client gui len
                //DHST la thong tin phu — neu loi thi chi log warning, khong fail ca luong dang ky
                if (result && treatment != null && (tdo.Height.HasValue || tdo.Weight.HasValue))
                {
                    try
                    {
                        HIS_DHST dhst = new HIS_DHST();
                        dhst.TREATMENT_ID = treatment.ID;
                        dhst.EXECUTE_ROOM_ID = tdo.RequestRoomId;
                        dhst.HEIGHT = tdo.Height;
                        dhst.WEIGHT = tdo.Weight;
                        if (!this.hisDhstCreate.Create(dhst))
                        {
                            LogSystem.Warn("Tao HIS_DHST (chieu cao/can nang) that bai khi dang ky kham qua kiosk. TreatmentId=" + treatment.ID);
                        }
                    }
                    catch (Exception exDhst)
                    {
                        LogSystem.Warn("Exception khi tao HIS_DHST qua kiosk: " + exDhst.Message);
                    }
                }

                //Cap so thu tu tiep don theo phong tiep don dang lam viec. Phai cap truoc buoc tam thu qua the
                //(tru tien that), that bai thi rollback toan bo tiep don (ca DHST vua tao) va khong thanh toan
                if (result)
                {
                    HIS_TREATMENT receptionTreatment = resultData != null && resultData.HisPatientProfile != null && resultData.HisPatientProfile.HisTreatment != null ? resultData.HisPatientProfile.HisTreatment : treatment;
                    if (!new HisTreatmentReceptionNumOrderIssue(param).Run(receptionTreatment, tdo.RequestRoomId))
                    {
                        this.hisDhstCreate.RollbackData();
                        this.hisServiceReqExamRegister.RollbackData();
                        resultData = null;
                        result = false;
                    }
                }

                if (result && resultData != null && IsNotNullOrEmpty(resultData.SereServs) && tdo.CardSDO != null && !string.IsNullOrWhiteSpace(tdo.CardSDO.ServiceCode))
                {
                    HIS_TRANSACTION transaction = null;
                    List<HIS_SERE_SERV_DEPOSIT> sereServDeposits = null;

                    //Xu ly thanh toan va tao giao dich tam thu
                    new KioskEpaymentDepositProcessor(param).Run(tdo.RequestRoomId, tdo.CardSDO.ServiceCode, treatment, resultData.SereServs, resultData.ServiceReqs, ref transaction, ref sereServDeposits);

                    //Neu co du lieu giao dich tao ra thi cap nhat vao ket qua de tra ve font-end
                    if (transaction != null)
                    {
                        resultData.SereServDeposits = sereServDeposits;
                        resultData.DepositedSereServs = resultData.SereServs;

                        if (transaction != null)
                        {
                            V_HIS_TRANSACTION tran = new HisTransactionGet().GetViewById(transaction.ID);
                            resultData.Transactions = new List<V_HIS_TRANSACTION>() { tran };
                        }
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
