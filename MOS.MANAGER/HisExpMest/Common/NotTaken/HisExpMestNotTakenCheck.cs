using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Common.NotTaken
{
    class HisExpMestNotTakenCheck : BusinessBase
    {
        internal HisExpMestNotTakenCheck()
            : base()
        {

        }

        internal HisExpMestNotTakenCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool IsNotFinished(HIS_EXP_MEST raw)
        {
            bool valid = true;
            try
            {
                if (raw.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuXuatDaThucXuat);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool IsNotExpoted(HIS_EXP_MEST raw, ref List<HIS_EXP_MEST_MEDICINE> medicines, ref List<HIS_EXP_MEST_MATERIAL> materials)
        {
            bool valid = true;
            try
            {
                if (raw.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuXuatDaThucXuat);
                    return false;
                }

                List<HIS_EXP_MEST_MEDICINE> expMedicines = new HisExpMestMedicineGet().GetByExpMestId(raw.ID);
                List<HIS_EXP_MEST_MATERIAL> expMaterials = new HisExpMestMaterialGet().GetByExpMestId(raw.ID);

                if (IsNotNullOrEmpty(expMedicines) && expMedicines.Exists(e => e.IS_EXPORT == Constant.IS_TRUE))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuXuatDaThucXuat);
                    return false;
                }

                if (IsNotNullOrEmpty(expMaterials) && expMaterials.Exists(e => e.IS_EXPORT == Constant.IS_TRUE))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuXuatDaThucXuat);
                    return false;
                }

                medicines = expMedicines;
                materials = expMaterials;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool IsExpMestSale(HIS_EXP_MEST raw)
        {
            bool valid = true;
            try
            {
                if (raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN || raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK)
                {
                    return true;
                }
                else
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_KhongPhaiPhieuXuatBanHoacDonPhongKham, raw.EXP_MEST_CODE);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool IsExpMestXuatBanAndPKham(HIS_EXP_MEST raw, List<HIS_EXP_MEST_MEDICINE> medicines, ref HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                if (raw.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK && raw.TDL_TREATMENT_ID.HasValue)
                {
                    treatment = new HisTreatmentGet().GetById(raw.TDL_TREATMENT_ID.Value);
                    if (treatment != null && treatment.IS_ACTIVE == Constant.IS_FALSE)
                    {
                        string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        if (!HisEmployeeUtil.IsAdmin(loginName))
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_HoSoDieuTriDaDuocKhoaVienPhi);
                            return false;
                        }
                    }
                    if (raw.SERVICE_REQ_ID.HasValue)
                    {
                        List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(raw.SERVICE_REQ_ID.Value);
                        List<HIS_SERE_SERV> bloodSereServs = IsNotNullOrEmpty(sereServs) ? sereServs.Where(o => o.SERVICE_REQ_ID == raw.SERVICE_REQ_ID.Value).ToList() : null;

                        if (IsNotNullOrEmpty(bloodSereServs))
                        {
                            List<long> sereServIds = bloodSereServs.Select(o => o.ID).ToList();
                            List<HIS_SERE_SERV_BILL> sereServBills = new HisSereServBillGet().GetNoCancelBySereServIds(sereServIds);

                            if (IsNotNullOrEmpty(sereServBills) && !HisExpMestCFG.SET_IS_NOT_TAKEN_ALLOW_FOR_PAID_PRESCRIPTION)
                            {
                                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_DonThuocDaDuocThanhToan);
                                return false;
                            }
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
