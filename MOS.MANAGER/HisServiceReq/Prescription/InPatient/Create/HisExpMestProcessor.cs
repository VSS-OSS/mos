using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest.Common.Create;
using MOS.MANAGER.HisMaterialBean;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.MANAGER.Token;
using MOS.SDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Prescription.InPatient.Create
{
    class HisExpMestProcessor : BusinessBase
    {
        private HisExpMestCreate hisExpMestCreate;

        internal HisExpMestProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisExpMestCreate = new HisExpMestCreate(param);
        }

        internal bool Run(List<HIS_SERVICE_REQ> inStockServiceReqs, List<HIS_SERVICE_REQ> outStockServiceReqs, InPatientPresSDO sdo, Dictionary<long?, List<long>> lstAntibioticNewRegMedicineId, Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegs, ref List<HIS_EXP_MEST> resultData)
        {
            try
            {
                //3.1.1 - Bo qua cac y lenh "don phu" (IS_SUB_PRES, vd chay than KHONG mang ve):
                //khong sinh phieu xuat -> khong tao exp_mest -> khong tru kha dung.
                //(Thuoc van duoc giu tren don duoi dang service_req_mety o HisServiceReqInPatientPresCreate.)
                inStockServiceReqs = IsNotNullOrEmpty(inStockServiceReqs)
                    ? inStockServiceReqs.Where(o => o.IS_SUB_PRES != MOS.UTILITY.Constant.IS_TRUE).ToList()
                    : inStockServiceReqs;

                List<HIS_EXP_MEST> data = new List<HIS_EXP_MEST>();
                List<HIS_SERVICE_REQ> lstStockServiceReq = new List<HIS_SERVICE_REQ>();
                if (IsNotNullOrEmpty(inStockServiceReqs))
                {
                    long? expMestReasonId = null;
                    if (IsNotNullOrEmpty(sdo.Medicines)) expMestReasonId = sdo.Medicines.FirstOrDefault().ExpMestReasonId;
                    else if (IsNotNullOrEmpty(sdo.Materials)) expMestReasonId = sdo.Materials.FirstOrDefault().ExpMestReasonId;
                    long? antibioticRequestId = null;
                    if (lstAntibioticNewRegMedicineId != null && lstAntibioticNewRegMedicineId.Count > 0 && IsNotNullOrEmpty(sdo.Medicines))
                    {
                        List<long?> lstAntibioticRequestId = lstAntibioticNewRegMedicineId.Where(t => t.Value.Any(a => a == sdo.Medicines.FirstOrDefault().MedicineTypeId)).Select(t => t.Key).ToList();
                        long instructionTime = inStockServiceReqs.Select(o => o.INTRUCTION_TIME).FirstOrDefault();
                        if (HisAntibioticRequestCFG.GET_BY_DATE_OPTION == HisAntibioticRequestCFG.GetByDateOption.OPTION1 && inStockServiceReqs.Any(o => o.USE_TIME.HasValue))
                        {
                            instructionTime = inStockServiceReqs.Where(o => o.USE_TIME.HasValue).Select(o => o.USE_TIME).FirstOrDefault().Value;
                        }
                        long instructionDate = instructionTime - instructionTime % 1000000;
                        var lstGroupedAntibioticDate = lstGroupedAntibioticNewRegs.Where(o => lstAntibioticRequestId.Contains(o.Key) && o.Value.Any(v => v.START_DATE <= instructionDate && v.END_DATE >= instructionDate)).Select(o => o.Value).FirstOrDefault();
                        if (IsNotNullOrEmpty(lstGroupedAntibioticDate))
                        {
                            antibioticRequestId = lstGroupedAntibioticDate.Select(o => o.ANTIBIOTIC_REQUEST_ID).OrderByDescending(o => o).FirstOrDefault();
                        }
                    }
                    lstStockServiceReq.AddRange(inStockServiceReqs);
                    //Tao thong tin exp_mest tu thong tin service_req
                    foreach (HIS_SERVICE_REQ sr in inStockServiceReqs)
                    {
                        //lay thong tin kho xuat dua vao execute_room_id cua service_req
                        V_HIS_MEDI_STOCK mediStock = HisMediStockCFG.DATA.Where(o => o.ROOM_ID == sr.EXECUTE_ROOM_ID).FirstOrDefault();
                        HIS_EXP_MEST expMest = new HIS_EXP_MEST();
                        expMest.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST;
                        expMest.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT;
                        expMest.IS_STAR_MARK = sr.IS_STAR_MARK;
                        expMest.SERVICE_REQ_ID = sr.ID;
                        expMest.MEDI_STOCK_ID = mediStock.ID;
                        expMest.IS_HOME_PRES = sr.IS_HOME_PRES;
                        expMest.IS_KIDNEY = sr.IS_KIDNEY;
                        expMest.KIDNEY_SHIFT = sr.KIDNEY_SHIFT; //3.1.2 - luu Ca chay than vao phieu (filter Ca o Tong hop phieu linh + Mps49)
                        expMest.SPECIAL_MEDICINE_TYPE = sr.SPECIAL_MEDICINE_TYPE;
                        expMest.ICD_CODE = sr.ICD_CODE;
                        expMest.ICD_NAME = sr.ICD_NAME;
                        expMest.ICD_SUB_CODE = sr.ICD_SUB_CODE;
                        expMest.ICD_TEXT = sr.ICD_TEXT;
                        expMest.EXP_MEST_REASON_ID = expMestReasonId;
                        expMest.REMEDY_COUNT = sdo.RemedyCount;
                        expMest.ANTIBIOTIC_REQUEST_ID = antibioticRequestId;
                        data.Add(expMest);
                    }
                }
                if (IsNotNullOrEmpty(data) && !this.hisExpMestCreate.CreateList(data, lstStockServiceReq))
                {
                    return false;
                }
                resultData = data;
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
            this.hisExpMestCreate.RollbackData();
        }
    }
}
