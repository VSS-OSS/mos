using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.MANAGER.HisServiceReqMety;
using MOS.SDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Prescription.InPatient.Create
{
    class HisServiceReqMetyProcessor : BusinessBase
    {
        private HisServiceReqMetyCreate hisServiceReqMetyCreate;

        internal HisServiceReqMetyProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisServiceReqMetyCreate = new HisServiceReqMetyCreate(param);
        }

        internal bool Run(List<long> instructionTimes, List<PresOutStockMetySDO> serviceReqMeties, List<HIS_SERVICE_REQ> inStockServiceReqs, List<HIS_SERVICE_REQ> outStockServiceReqs, ref List<HIS_SERVICE_REQ_METY> resultData)
        {
            try
            {
                if ((IsNotNullOrEmpty(outStockServiceReqs) || IsNotNullOrEmpty(inStockServiceReqs)) && IsNotNullOrEmpty(serviceReqMeties) && IsNotNullOrEmpty(instructionTimes))
                {
                    List<HIS_SERVICE_REQ_METY> lst = new List<HIS_SERVICE_REQ_METY>();
                    List<HIS_SERVICE_REQ> serviceReqs = new List<HIS_SERVICE_REQ>();
                    if (IsNotNullOrEmpty(outStockServiceReqs))
                    {
                        serviceReqs.AddRange(outStockServiceReqs);
                    }
                    else
                    {
                        foreach (long t in instructionTimes)
                        {
                            //Trong truong hop ke don nhieu ngay va moi ngay lai co chon nhieu kho
                            //--> chi lay don dieu tri dau tien cua tuong ung voi ngay y lenh day de gan thuoc ngoai kho vao
                            HIS_SERVICE_REQ serviceReq = inStockServiceReqs.Where(o => o.INTRUCTION_TIME == t).FirstOrDefault();
                            serviceReqs.Add(serviceReq);
                        }
                    }
                    foreach (HIS_SERVICE_REQ sr in serviceReqs)
                    {
                        List<HIS_SERVICE_REQ_METY> tmp = new List<HIS_SERVICE_REQ_METY>();
                        List<PresOutStockMetySDO> sm = null;

                        if (HisServiceReqCFG.MANY_DAYS_PRESCRIPTION_OPTION == HisServiceReqCFG.ManyDaysPrescriptionOption.BY_PRES)
                        {
                            if (!HisExpMestCFG.IS_SPLIT_STAR_MARK)
                            {
                                sm = serviceReqMeties;
                            }
                            else
                            {
                                if (sr.IS_STAR_MARK == Constant.IS_TRUE)
                                {
                                    sm = serviceReqMeties
                                        .Where(o => o.MedicineTypeId.HasValue
                                            && HisMedicineTypeCFG.STAR_IDs != null
                                            && HisMedicineTypeCFG.STAR_IDs.Contains(o.MedicineTypeId.Value)).ToList();
                                }
                                else
                                {
                                    sm = serviceReqMeties
                                        .Where(o => !o.MedicineTypeId.HasValue
                                            || HisMedicineTypeCFG.STAR_IDs == null
                                            || !HisMedicineTypeCFG.STAR_IDs.Contains(o.MedicineTypeId.Value)).ToList();
                                }
                            }
                        }
                        else
                        {
                            if (!HisExpMestCFG.IS_SPLIT_STAR_MARK)
                            {
                                sm = serviceReqMeties.Where(o => o.InstructionTimes.Contains(sr.INTRUCTION_TIME)).ToList();
                            }
                            else
                            {
                                if (sr.IS_STAR_MARK == Constant.IS_TRUE)
                                {
                                    sm = serviceReqMeties.Where(o => o.InstructionTimes.Contains(sr.INTRUCTION_TIME)
                                            && o.MedicineTypeId.HasValue
                                            && HisMedicineTypeCFG.STAR_IDs != null
                                            && HisMedicineTypeCFG.STAR_IDs.Contains(o.MedicineTypeId.Value)).ToList();
                                }
                                else
                                {
                                    sm = serviceReqMeties
                                        .Where(o => o.InstructionTimes.Contains(sr.INTRUCTION_TIME))
                                        .Where(o => !o.MedicineTypeId.HasValue
                                            || HisMedicineTypeCFG.STAR_IDs == null
                                            || !HisMedicineTypeCFG.STAR_IDs.Contains(o.MedicineTypeId.Value)).ToList();
                                }
                            }
                        }

                        foreach (var sdo in sm)
                        {
                            HIS_SERVICE_REQ_METY srMety = new HIS_SERVICE_REQ_METY();
                            srMety.AMOUNT = sdo.Amount;
                            srMety.MEDICINE_TYPE_ID = sdo.MedicineTypeId;
                            srMety.MEDICINE_TYPE_NAME = sdo.MedicineTypeName;
                            srMety.NUM_ORDER = sdo.NumOrder;
                            srMety.PRICE = sdo.Price;
                            srMety.SERVICE_REQ_ID = sr.ID;
                            srMety.UNIT_NAME = sdo.UnitName;
                            srMety.MEDICINE_USE_FORM_ID = sdo.MedicineUseFormId;
                            srMety.SPEED = sdo.Speed;
                            srMety.USE_TIME_TO = sdo.UseTimeTo;
                            srMety.TUTORIAL = sdo.Tutorial;
                            srMety.NOON = sdo.Noon;
                            srMety.AFTERNOON = sdo.Afternoon;
                            srMety.EVENING = sdo.Evening;
                            srMety.MORNING = sdo.Morning;
                            srMety.HTU_ID = sdo.HtuId;
                            srMety.TDL_TREATMENT_ID = sr.TREATMENT_ID;
                            srMety.PRES_AMOUNT = sdo.PresAmount;
                            srMety.PREVIOUS_USING_COUNT = sdo.PreviousUsingCount;
                            srMety.EXCEED_LIMIT_IN_PRES_REASON = sdo.ExceedLimitInPresReason;
                            srMety.EXCEED_LIMIT_IN_DAY_REASON = sdo.ExceedLimitInDayReason;
                            srMety.ODD_PRES_REASON = sdo.OddPresReason;
                            srMety.EXCEED_LIMIT_IN_TREAT_REASON = sdo.ExceedLimitInTreatmentReason;
                            srMety.HTU_TEXT = sdo.HtuText;
                            if (IsNotNullOrEmpty(sdo.MedicineInfoSdos))
                            {
                                foreach (var item in sdo.MedicineInfoSdos)
                                {
                                    if (!item.IsNoPrescription && item.IntructionTime == sr.INTRUCTION_TIME)
                                    {
                                        srMety.OVER_KIDNEY_REASON = item.OverKidneyReason;
                                        srMety.OVER_RESULT_TEST_REASON = item.OverResultTestReason;
                                    }
                                }
                            }
                            tmp.Add(srMety);
                        }
                        lst.AddRange(tmp);
                    }

                    if (!this.hisServiceReqMetyCreate.CreateList(lst))
                    {
                        return false;
                    }
                    resultData = lst;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return true;
        }

        /// <summary>
        /// 3.1.1 - Tao service_req_mety (IS_SUB_PRES) tu cac dong THUOC cua "don phu" (nhom A: chay than KHONG mang ve).
        /// Muc dich: giu thuoc tren don ma KHONG sinh phieu xuat / KHONG tru kha dung (exp_mest da bi bo qua o HisExpMestProcessor).
        /// Gan moi thuoc vao y lenh cung phong xuat (theo kho) va dung thoi gian y lenh. Mo phong OutPatient MakeMety.
        /// </summary>
        internal bool RunFromMedicines(List<PresMedicineSDO> medicines, List<HIS_SERVICE_REQ> subPresServiceReqs, ref List<HIS_SERVICE_REQ_METY> resultData)
        {
            try
            {
                if (IsNotNullOrEmpty(medicines) && IsNotNullOrEmpty(subPresServiceReqs))
                {
                    List<HIS_MEDICINE_TYPE> medicineTypes = HisMedicineTypeCFG.DATA
                        .Where(o => medicines.Exists(t => t.MedicineTypeId == o.ID)).ToList();

                    List<HIS_SERVICE_REQ_METY> lst = new List<HIS_SERVICE_REQ_METY>();

                    foreach (HIS_SERVICE_REQ sr in subPresServiceReqs)
                    {
                        //Gan thuoc vao y lenh cung phong xuat (theo kho) va dung thoi gian y lenh
                        List<PresMedicineSDO> sm = medicines.Where(m =>
                        {
                            V_HIS_MEDI_STOCK ms = HisMediStockCFG.DATA.Where(s => s.ID == m.MediStockId).FirstOrDefault();
                            bool sameRoom = ms != null && ms.ROOM_ID == sr.EXECUTE_ROOM_ID;
                            bool sameTime = !IsNotNullOrEmpty(m.InstructionTimes) || m.InstructionTimes.Contains(sr.INTRUCTION_TIME);
                            return sameRoom && sameTime;
                        }).ToList();

                        foreach (PresMedicineSDO m in sm)
                        {
                            HIS_MEDICINE_TYPE mt = medicineTypes.Where(o => o.ID == m.MedicineTypeId).FirstOrDefault();
                            HIS_SERVICE_UNIT su = mt != null ? HisServiceUnitCFG.DATA.Where(o => o.ID == mt.TDL_SERVICE_UNIT_ID).FirstOrDefault() : null;

                            HIS_SERVICE_REQ_METY mety = new HIS_SERVICE_REQ_METY();
                            mety.AMOUNT = m.Amount;
                            mety.MEDICINE_TYPE_ID = m.MedicineTypeId;
                            mety.MEDICINE_TYPE_NAME = mt != null ? mt.MEDICINE_TYPE_NAME : null;
                            mety.NUM_ORDER = m.NumOrder;
                            mety.SERVICE_REQ_ID = sr.ID;
                            mety.UNIT_NAME = su != null ? su.SERVICE_UNIT_NAME : null;
                            mety.MEDICINE_USE_FORM_ID = m.MedicineUseFormId;
                            mety.SPEED = m.Speed;
                            mety.TUTORIAL = m.Tutorial;
                            mety.MORNING = m.Morning;
                            mety.NOON = m.Noon;
                            mety.AFTERNOON = m.Afternoon;
                            mety.EVENING = m.Evening;
                            mety.HTU_ID = m.HtuId;
                            mety.HTU_TEXT = m.HtuText;
                            mety.TDL_TREATMENT_ID = sr.TREATMENT_ID;
                            mety.PRES_AMOUNT = m.PresAmount;
                            if (m.NumOfDays.HasValue)
                            {
                                long dayCount = m.NumOfDays.Value == 0 ? 1 : m.NumOfDays.Value;
                                DateTime time = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(sr.USE_TIME > 0 ? sr.USE_TIME.Value : sr.INTRUCTION_TIME).Value;
                                DateTime useTimeTo = time.AddDays(dayCount - 1);
                                mety.USE_TIME_TO = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(useTimeTo);
                            }
                            mety.IS_SUB_PRES = Constant.IS_TRUE;
                            lst.Add(mety);
                        }
                    }

                    if (IsNotNullOrEmpty(lst))
                    {
                        if (!this.hisServiceReqMetyCreate.CreateList(lst))
                        {
                            return false;
                        }
                        if (!IsNotNullOrEmpty(resultData))
                        {
                            resultData = new List<HIS_SERVICE_REQ_METY>();
                        }
                        resultData.AddRange(lst);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        internal void Rollback()
        {
            this.hisServiceReqMetyCreate.RollbackData();
        }
    }
}
