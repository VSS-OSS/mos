using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisMediRecord;
using MOS.MANAGER.HisProgram;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
using MOS.MANAGER.HisTransaction;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.Unfinish
{
    class HisTreatmentUnfinishCheck : BusinessBase
    {
        internal HisTreatmentUnfinishCheck()
            : base()
        {
        }

        internal HisTreatmentUnfinishCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsNotStored(HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                if (treatment.MEDI_RECORD_ID.HasValue)
                {
                    HIS_MEDI_RECORD mediRecord = new HisMediRecordGet().GetById(treatment.MEDI_RECORD_ID.Value);
                    if (mediRecord != null && mediRecord.IS_NOT_STORED != Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BenhAnDaLuuTru, mediRecord.STORE_CODE);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool HasNoTreatmentDebt(long treatmentId)
        {
            bool valid = true;
            try
            {
                HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                filter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO;
                filter.DEBT_TYPE = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION.DEBT_TYPE__TREAT;
                filter.IS_CANCEL = false;

                List<HIS_TRANSACTION> transactions = new HisTransactionGet().Get(filter);
                if (IsNotNullOrEmpty(transactions))
                {
                    List<string> transactionCodes = transactions.Select(o => o.TRANSACTION_CODE).ToList();
                    string transactionCodeStr = string.Join(",", transactionCodes);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuocChotNo, transactionCodeStr);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool IsAllow(long? treatmentTypeId)
        {
            bool valid = true;
            try
            {
                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == treatmentTypeId).FirstOrDefault();
                if (treatmentType != null && treatmentType.IS_NOT_ALLOW_UNPAUSE == Constant.IS_TRUE && !HisEmployeeUtil.IsAdmin())
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChiChoPhepQuanTriHeThongMo, treatmentType.TREATMENT_TYPE_NAME);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// Viec 58903: ho so kham co don nha thuoc hoac don mua ngoai thi phong kham tu mo lai duoc,
        /// khong can Duoc xac nhan. Don kho ngoai tru da chuyen xuong kho van do Duoc kiem soat.
        /// isOpenedWithoutConfirm = true khi ho so duoc mo lai trong luc chua co Duoc xac nhan,
        /// de ben goi ghi IS_CONFIRM_UNFINISH = 0.
        /// </summary>
        internal bool IsMustConfirmWhenUnlock(HIS_TREATMENT treatment, ref bool isOpenedWithoutConfirm)
        {
            bool valid = true;
            try
            {
                if (HisTreatmentCFG.MUST_CONFIRM_WHEN_UNFINISH && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM && (!treatment.IS_CONFIRM_UNFINISH.HasValue || treatment.IS_CONFIRM_UNFINISH != Constant.IS_TRUE))
                {
                    HisExpMestFilterQuery expFilter = new HisExpMestFilterQuery();
                    expFilter.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK;
                    expFilter.EXP_MEST_STT_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DRAFT, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE};
                    expFilter.TDL_TREATMENT_ID = treatment.ID;
                    List<HIS_EXP_MEST> expMests = new HisExpMestGet().Get(expFilter);
                    if (expMests != null && expMests.Count > 0)
                    {
                        //58903: chi phieu tong hop o kho ngoai tru moi can Duoc xac nhan
                        List<long> businessStockIds = this.GetBusinessMediStockIds();
                        List<HIS_EXP_MEST> outPatientAggrs = expMests.Where(o => !businessStockIds.Contains(o.MEDI_STOCK_ID)).ToList();
                        if (outPatientAggrs.Count > 0)
                        {
                            if (!this.HasPharmacyOrOutsidePrescription(treatment, businessStockIds))
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoCanBoPhanDuocXacNhanMoKhoa);
                                return false;
                            }
                            isOpenedWithoutConfirm = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// Viec 58903: danh sach id kho nha thuoc (HIS_MEDI_STOCK.IS_BUSINESS = 1)
        /// </summary>
        private List<long> GetBusinessMediStockIds()
        {
            List<long> result = new List<long>();
            try
            {
                if (HisMediStockCFG.DATA != null)
                {
                    result = HisMediStockCFG.DATA.Where(o => o.IS_BUSINESS == Constant.IS_TRUE).Select(o => o.ID).ToList();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Viec 58903: ho so co it nhat mot don nha thuoc hoac mot don mua ngoai hay khong.
        /// Don mua ngoai: co dong HIS_SERVICE_REQ_METY hoac HIS_SERVICE_REQ_MATY cua ho so.
        /// Don nha thuoc: co phieu xuat loai DPK o kho nha thuoc cua ho so.
        /// </summary>
        private bool HasPharmacyOrOutsidePrescription(HIS_TREATMENT treatment, List<long> businessStockIds)
        {
            bool result = false;
            try
            {
                HisServiceReqMetyFilterQuery metyFilter = new HisServiceReqMetyFilterQuery();
                metyFilter.TDL_TREATMENT_ID = treatment.ID;
                List<HIS_SERVICE_REQ_METY> meties = new HisServiceReqMetyGet().Get(metyFilter);
                if (IsNotNullOrEmpty(meties))
                {
                    return true;
                }

                HisServiceReqMatyFilterQuery matyFilter = new HisServiceReqMatyFilterQuery();
                matyFilter.TDL_TREATMENT_ID = treatment.ID;
                List<HIS_SERVICE_REQ_MATY> maties = new HisServiceReqMatyGet().Get(matyFilter);
                if (IsNotNullOrEmpty(maties))
                {
                    return true;
                }

                if (IsNotNullOrEmpty(businessStockIds))
                {
                    HisExpMestFilterQuery presFilter = new HisExpMestFilterQuery();
                    presFilter.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK;
                    presFilter.TDL_TREATMENT_ID = treatment.ID;
                    presFilter.MEDI_STOCK_IDs = businessStockIds;
                    List<HIS_EXP_MEST> pharmacyPres = new HisExpMestGet().Get(presFilter);
                    result = IsNotNullOrEmpty(pharmacyPres);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
