using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisServiceReq.Prescription.PresReserve;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Prescription.OutPatient.Update
{
    class HisServiceReqOutPatientPresUpdateCheck: BusinessBase
    {
        internal HisServiceReqOutPatientPresUpdateCheck()
            : base()
        {
        }

        internal HisServiceReqOutPatientPresUpdateCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsNotPaidSaleExpMest(OutPatientPresSDO data, HIS_SERVICE_REQ serviceReq, ref HIS_EXP_MEST saleExpMest)
        {
            bool valid = true;
            try
            {
                //Trong truong hop co tu dong tao phieu xuat ban thi check xem phieu xuat ban da duoc thanh toan chua
                if ((HisServiceReqCFG.AUTO_CREATE_SALE_EXP_MEST == HisServiceReqCFG.AutoCreateSaleExpMestOption.OPTION_1 || HisServiceReqCFG.AUTO_CREATE_SALE_EXP_MEST == HisServiceReqCFG.AutoCreateSaleExpMestOption.OPTION_2) && (IsNotNullOrEmpty(data.ServiceReqMeties) || IsNotNullOrEmpty(data.ServiceReqMaties)))
                {
                    List<HIS_EXP_MEST> exps = new HisExpMestGet().GetByPrescriptionId(serviceReq.ID);
                    saleExpMest = IsNotNullOrEmpty(exps) ? exps[0] : null;
                    if (saleExpMest != null && saleExpMest.BILL_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_PhieuXuatBanTuongUngDaDuocThanhToan, saleExpMest.EXP_MEST_CODE);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Viec 57209 - MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST = 3 (giu cho kha dung nha thuoc), voi don ngoai kho:
        /// - Nha thuoc da tao phieu xuat ban theo don thi khong cho sua
        /// - Client ko gui nha thuoc thi lay lai nha thuoc theo phong xu ly cua don cu, de giu nguyen nha thuoc va giu cho lai dung kho
        /// </summary>
        internal bool IsValidPresReserve(OutPatientPresSDO data, HIS_SERVICE_REQ serviceReq, HIS_EXP_MEST expMest)
        {
            bool valid = true;
            try
            {
                if (HisServiceReqCFG.IS_RESERVE_DRUG_STORE_AVAILABLE
                    && serviceReq != null
                    && serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK
                    && expMest == null) //don ngoai kho (ko co phieu xuat trong kho)
                {
                    List<HIS_EXP_MEST> exps = new HisExpMestGet().GetByPrescriptionId(serviceReq.ID);
                    if (IsNotNullOrEmpty(exps))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TonTaiPhieuXuatBan, string.Join(",", exps.Select(o => o.EXP_MEST_CODE)));
                        return false;
                    }

                    if (!data.DrugStoreId.HasValue && (IsNotNullOrEmpty(data.ServiceReqMeties) || IsNotNullOrEmpty(data.ServiceReqMaties)))
                    {
                        V_HIS_MEDI_STOCK drugStore = HisServiceReqPresReserveUtil.GetDrugStoreByRoomId(serviceReq.EXECUTE_ROOM_ID);
                        if (drugStore != null)
                        {
                            data.DrugStoreId = drugStore.ID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
